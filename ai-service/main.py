"""
EnviroAsk AI Service - FastAPI RAG microservice for document Q&A.
"""
from fastapi import FastAPI, UploadFile, File, Form, HTTPException
from fastapi.middleware.cors import CORSMiddleware
from pydantic import BaseModel
import os

from rag.ingestion import ingest_document
from rag.retrieval import retrieve_chunks
from rag.generation import generate_answer

app = FastAPI(title="EnviroAsk AI Service", version="1.0.0")

app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)


class QueryRequest(BaseModel):
    question: str
    document_id: str


class SourceCitation(BaseModel):
    text: str
    chunk_index: int
    score: float


class QueryResponse(BaseModel):
    answer: str
    citations: list[SourceCitation]


@app.post("/ingest")
async def ingest(file: UploadFile = File(...), document_id: str = Form(...)):
    """Ingest a PDF document: chunk, embed, and store in ChromaDB."""
    if not file.filename or not file.filename.lower().endswith(".pdf"):
        raise HTTPException(400, "PDF file required")
    try:
        content = await file.read()
        ingest_document(document_id=document_id, pdf_bytes=content, filename=file.filename)
        return {"status": "ok", "document_id": document_id}
    except Exception as e:
        raise HTTPException(500, str(e))


@app.post("/query", response_model=QueryResponse)
async def query(req: QueryRequest):
    """Retrieve relevant chunks and generate an answer with citations."""
    if not req.question.strip():
        raise HTTPException(400, "question required")
    try:
        chunks = retrieve_chunks(document_id=req.document_id, question=req.question, top_k=5)
        if not chunks:
            return QueryResponse(
                answer="No relevant content found in the document. Please upload and index the document first.",
                citations=[],
            )
        answer, citations = generate_answer(question=req.question, chunks=chunks)
        return QueryResponse(
            answer=answer,
            citations=[
                SourceCitation(text=c["text"], chunk_index=c["chunk_index"], score=c["score"])
                for c in citations
            ],
        )
    except Exception as e:
        raise HTTPException(500, str(e))


@app.get("/health")
def health():
    return {"status": "ok"}
