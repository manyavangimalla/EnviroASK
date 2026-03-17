"""
PDF ingestion: chunking, embedding, and storing in ChromaDB.
"""
import os
import tempfile
import uuid

from langchain_community.document_loaders import PyPDFLoader
from langchain.text_splitter import RecursiveCharacterTextSplitter
from langchain_openai import OpenAIEmbeddings
from langchain_community.vectorstores import Chroma

PERSIST_DIR = os.environ.get("CHROMA_PERSIST_DIR", "./data/chroma")
COLLECTION_PREFIX = "enviroask"
CHUNK_SIZE = 1000
CHUNK_OVERLAP = 200


def ingest_document(document_id: str, pdf_bytes: bytes, filename: str) -> None:
    """Load PDF, chunk, embed, and store in ChromaDB."""
    with tempfile.NamedTemporaryFile(suffix=".pdf", delete=False) as f:
        f.write(pdf_bytes)
        path = f.name
    try:
        loader = PyPDFLoader(file_path=path)
        pages = loader.load()
    finally:
        os.unlink(path)

    if not pages:
        raise ValueError("No content extracted from PDF")

    text_splitter = RecursiveCharacterTextSplitter(
        chunk_size=CHUNK_SIZE,
        chunk_overlap=CHUNK_OVERLAP,
        length_function=len,
    )
    splits = text_splitter.split_documents(pages)

    embeddings = OpenAIEmbeddings(
        model="text-embedding-3-small",
        openai_api_key=os.environ.get("OPENAI_API_KEY", ""),
    )

    collection_name = f"{COLLECTION_PREFIX}_{document_id}"
    persist_path = os.path.join(PERSIST_DIR, collection_name)
    os.makedirs(persist_path, exist_ok=True)

    chroma = Chroma.from_documents(
        documents=splits,
        embedding=embeddings,
        collection_name=collection_name,
        persist_directory=persist_path,
        ids=[str(uuid.uuid4()) for _ in splits],
    )
    chroma.persist()
