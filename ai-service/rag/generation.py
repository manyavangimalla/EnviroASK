"""
LLM generation: build prompt with retrieved chunks and produce answer.
Uses OpenAI GPT-4o primary, Anthropic Claude fallback.
"""
import os

from langchain_openai import ChatOpenAI
from langchain_anthropic import ChatAnthropic
from langchain.schema import HumanMessage, SystemMessage

PRIMARY_MODEL = "gpt-4o"
FALLBACK_MODEL = "claude-3-5-sonnet-20241022"

SYSTEM_PROMPT = """You are an expert environmental scientist assistant. Answer the user's question based ONLY on the provided document excerpts. 
If the excerpts do not contain enough information, say so. Always cite which passage supports your answer. Be concise and precise."""


def _build_prompt(question: str, chunks: list[dict]) -> str:
    context = "\n\n---\n\n".join(
        f"[Chunk {c['chunk_index']}] {c['text']}" for c in chunks
    )
    return f"""Document excerpts:

{context}

---

Question: {question}

Answer (cite the relevant passage):"""


def generate_answer(question: str, chunks: list[dict]) -> tuple[str, list[dict]]:
    """Generate an answer using retrieved chunks. Returns (answer, citations)."""
    openai_key = os.environ.get("OPENAI_API_KEY")
    anthropic_key = os.environ.get("ANTHROPIC_API_KEY")

    llm = None
    if openai_key:
        try:
            llm = ChatOpenAI(model=PRIMARY_MODEL, temperature=0, api_key=openai_key)
        except Exception:
            pass
    if llm is None and anthropic_key:
        llm = ChatAnthropic(model=FALLBACK_MODEL, temperature=0, api_key=anthropic_key)
    if llm is None:
        return "No LLM API key configured. Set OPENAI_API_KEY or ANTHROPIC_API_KEY.", []

    prompt = _build_prompt(question, chunks)
    messages = [
        SystemMessage(content=SYSTEM_PROMPT),
        HumanMessage(content=prompt),
    ]

    response = llm.invoke(messages)
    answer = response.content if hasattr(response, "content") else str(response)

    # Use provided chunks as citations
    citations = chunks

    return answer, citations
