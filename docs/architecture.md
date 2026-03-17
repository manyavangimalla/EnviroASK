# EnviroAsk Architecture

## System Diagram

```
User Browser (Angular SPA)
        |
        | HTTP + JWT
        v
ASP.NET Core API  (port 5000)
   |           |
   | stores    | calls
   v           v
PostgreSQL    Python AI Service  (port 8000)
              |        |
              |        | LLM API calls
              v        v
           ChromaDB   OpenAI / Anthropic
          (vectors)
```

## Request Flow: Q&A Query

1. User types a question in the Angular chat component
2. Angular sends `POST /api/query` with question + document ID (JWT in header)
3. .NET API validates JWT, authorizes user owns document, forwards to AI service
4. Python AI service embeds question, searches ChromaDB for top 5 relevant chunks
5. LangChain builds prompt: system instructions + retrieved chunks + user question
6. LLM (GPT-4o or Claude) returns answer grounded in document chunks
7. Answer + source citations stream back through .NET API to Angular — displayed in chat UI

## Components

- **Frontend**: Angular 17+ SPA with auth, document upload, and chat UI
- **Backend**: ASP.NET Core 8 API with JWT auth, document management, and query proxy
- **AI Service**: Python FastAPI with LangChain RAG (ingestion, retrieval, generation)
- **PostgreSQL**: User and document metadata
- **ChromaDB**: Vector store for document embeddings
