"""Basic tests for the AI service."""
from fastapi.testclient import TestClient

from main import app

client = TestClient(app)


def test_health():
    r = client.get("/health")
    assert r.status_code == 200
    assert r.json() == {"status": "ok"}


def test_query_empty_question():
    r = client.post("/query", json={"question": "", "document_id": "test-id"})
    assert r.status_code == 422 or r.status_code == 400
