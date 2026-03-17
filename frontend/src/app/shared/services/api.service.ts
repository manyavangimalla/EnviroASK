import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface DocumentDto {
  id: string;
  fileName: string;
  fileSizeBytes: number;
  uploadedAt: string;
  isIndexed: boolean;
}

export interface QueryRequest {
  question: string;
  documentId: string;
}

export interface SourceCitation {
  text: string;
  chunkIndex: number;
  score: number;
}

export interface QueryResponse {
  answer: string;
  citations: SourceCitation[];
}

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly api = `${environment.apiUrl || ''}/api`;

  constructor(private http: HttpClient) {}

  getDocuments(): Observable<DocumentDto[]> {
    return this.http.get<DocumentDto[]>(`${this.api}/documents`);
  }

  uploadDocument(file: File): Observable<DocumentDto> {
    const form = new FormData();
    form.append('file', file);
    return this.http.post<DocumentDto>(`${this.api}/documents/upload`, form);
  }

  deleteDocument(id: string): Observable<void> {
    return this.http.delete<void>(`${this.api}/documents/${id}`);
  }

  query(question: string, documentId: string): Observable<QueryResponse> {
    return this.http.post<QueryResponse>(`${this.api}/query`, { question, documentId });
  }
}
