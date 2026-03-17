# EnviroASK

EnviroASK is an end-to-end application for asking questions about environmental documents using a retrieval-augmented generation (RAG) pipeline. It includes:

- **Frontend**: Angular SPA for authentication, document upload, and conversational Q&A.
- **Backend API**: ASP.NET Core Web API for auth, document management, and query orchestration.
- **AI Service**: Python service that handles ingestion, retrieval, and answer generation.
- **Infrastructure**: Docker and `docker-compose` for local containerized development.

---

## Features

- **User authentication** (register / login / JWT-based guard in the frontend).
- **Document upload & management** with metadata stored in the backend.
- **Question answering** over your uploaded documents via a RAG pipeline.
- **REST APIs** for documents and query handling.
- **Containerized services** for backend, frontend, and AI service.

---

## Project Structure

```txt
EnviroAsk/
├─ ai-service/                 # Python RAG / AI service
│  ├─ main.py
│  ├─ rag/
│  │  ├─ ingestion.py
│  │  ├─ retrieval.py
│  │  └─ generation.py
│  └─ requirements.txt
├─ backend/                    # ASP.NET Core backend
│  ├─ EnviroAsk.API/
│  └─ EnviroAsk.Tests/
├─ frontend/                   # Angular frontend
│  ├─ src/
│  │  ├─ app/
│  │  └─ environments/
├─ docker-compose.yml          # Orchestrates all services
└─ README.md

Prerequisites
Docker and Docker Compose
Or, for manual runs:
.NET SDK (for EnviroAsk.API)
Node.js + npm (for Angular frontend)
Python 3.10+ (for AI service)
Running with Docker
From the project root:

#docker-compose up --build

This will:
Build and run the backend API
Build and run the Angular frontend
Build and run the AI service
Then open the frontend in your browser, typically at:

http://localhost:4200   # or the port defined in docker-compose/frontend Dockerfile
(Adjust the URL if you’ve changed ports.)

Running Services Locally (Without Docker)
1. Backend API (ASP.NET Core)
cd backend/EnviroAsk.API
dotnet restore
dotnet ef database update  # if using EF migrations and a local DB
dotnet run
The API will start on the port configured in appsettings.json / launchSettings.json (e.g. https://localhost:5001).

2. AI Service (Python)
cd ai-service
python -m venv .venv
source .venv/bin/activate      # Windows: .venv\Scripts\activate
pip install -r requirements.txt
python main.py
The AI service will start on the port defined in main.py (e.g. http://localhost:8000).

3. Frontend (Angular)
cd frontend
npm install
npm run start
The app will usually be available at:

http://localhost:4200
Key Endpoints (High-Level)
Note: Exact routes may differ; check the controllers in backend/EnviroAsk.API.

Auth

POST /api/auth/register
POST /api/auth/login
Documents

GET /api/documents
POST /api/documents (upload)
GET /api/documents/{id}
Query

POST /api/query – send a question, get an answer based on your documents.
Frontend Overview
Some important Angular pieces in frontend/src/app:

app.routes.ts – defines application routes (auth, documents, chat, etc.).
chat.component.ts – main chat/Q&A experience.
documents.component.ts – document management UI.
auth.guard.ts – route guard protecting authenticated routes.
auth.service.ts, api.service.ts – wrappers around backend APIs and auth.
AI Service Overview
The AI service in ai-service/ is organized roughly as:

ingestion.py – logic for ingesting and indexing documents.
retrieval.py – retrieves relevant chunks for a given query.
generation.py – uses LLMs to generate answers given retrieved context.
main.py – exposes HTTP endpoints for the backend to call.
Testing
Backend Tests
cd backend/EnviroAsk.Tests
dotnet test
AI Service Tests
cd ai-service
pytest
(If pytest isn’t installed, add it to requirements.txt and install.)

Contributing
Fork the repo.
Create a feature branch:
git checkout -b feature/my-change
Commit your changes with clear messages.
Open a pull request against master.
