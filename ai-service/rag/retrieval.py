"""
Vector search: retrieve relevant document chunks from ChromaDB.
"""
import os

from langchain_openai import OpenAIEmbeddings
from langchain_community.vectorstores import Chroma

PERSIST_DIR = os.environ.get("CHROMA_PERSIST_DIR", "./data/chroma")
COLLECTION_PREFIX = "enviroask"


def retrieve_chunks(document_id: str, question: str, top_k: int = 5) -> list[dict]:
    """Retrieve top-k most relevant chunks for the question."""
    collection_name = f"{COLLECTION_PREFIX}_{document_id}"
    persist_path = os.path.join(PERSIST_DIR, collection_name)

    if not os.path.isdir(persist_path):
        return []

    embeddings = OpenAIEmbeddings(
        model="text-embedding-3-small",
        openai_api_key=os.environ.get("OPENAI_API_KEY", ""),
    )

    chroma = Chroma(
        collection_name=collection_name,
        embedding_function=embeddings,
        persist_directory=persist_path,
    )

    docs = chroma.similarity_search_with_relevance_scores(query=question, k=top_k)

    return [
        {
            "text": d.page_content,
            "chunk_index": i,
            "score": float(score) if score is not None else 0.0,
        }
        for i, (d, score) in enumerate(docs)
    ]
