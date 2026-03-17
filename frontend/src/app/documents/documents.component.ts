import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { MatToolbarModule, MatToolbar } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { MatListModule } from '@angular/material/list';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ApiService, DocumentDto } from '../shared/services/api.service';

@Component({
  selector: 'app-documents',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    MatToolbarModule,
    MatButtonModule,
    MatIconModule,
    MatCardModule,
    MatListModule,
    MatProgressSpinnerModule,
  ],
  template: `
    <mat-toolbar color="primary">
      <span>EnviroAsk</span>
    </mat-toolbar>
    <div class="container">
      <h1>My Documents</h1>
      <div class="upload-area">
        <input #fileInput type="file" accept=".pdf" (change)="onFileSelected($event)" style="display: none">
        <button mat-flat-button color="primary" (click)="fileInput.click()" [disabled]="uploading">
          {{ uploading ? 'Uploading...' : 'Upload PDF' }}
        </button>
      </div>
      @if (loading) {
        <mat-spinner diameter="40"></mat-spinner>
      } @else if (documents.length === 0) {
        <p class="empty">No documents yet. Upload a PDF to get started.</p>
      } @else {
        <mat-card>
          <mat-list>
            @for (doc of documents; track doc.id) {
              <mat-list-item>
                <span matListItemTitle>{{ doc.fileName }}</span>
                <span matListItemLine>
                  {{ doc.fileSizeBytes / 1024 | number:'1.0-0' }} KB
                  {{ doc.isIndexed ? '✓ indexed' : 'indexing...' }}
                </span>
                <button mat-icon-button matListItemMeta (click)="openChat(doc)">
                  <mat-icon>chat</mat-icon>
                </button>
                <button mat-icon-button matListItemMeta (click)="deleteDoc(doc)">
                  <mat-icon>delete</mat-icon>
                </button>
              </mat-list-item>
            }
          </mat-list>
        </mat-card>
      }
    </div>
  `,
  styles: [`
    .container { padding: 2rem; max-width: 800px; margin: 0 auto; }
    .upload-area { margin: 1.5rem 0; }
    .empty { color: #666; }
    mat-list-item { height: auto !important; padding: 0.5rem 0; }
  `],
})
export class DocumentsComponent implements OnInit {
  documents: DocumentDto[] = [];
  loading = true;
  uploading = false;

  constructor(
    private api: ApiService,
    private router: Router,
  ) {}

  ngOnInit() {
    this.loadDocuments();
  }

  loadDocuments() {
    this.loading = true;
    this.api.getDocuments().subscribe({
      next: docs => { this.documents = docs; this.loading = false; },
      error: () => { this.loading = false; },
    });
  }

  onFileSelected(event: Event) {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file || !file.name.toLowerCase().endsWith('.pdf')) return;
    this.uploading = true;
    this.api.uploadDocument(file).subscribe({
      next: () => { this.loadDocuments(); this.uploading = false; input.value = ''; },
      error: () => { this.uploading = false; },
    });
  }

  openChat(doc: DocumentDto) {
    this.router.navigate(['/chat', doc.id], { queryParams: { name: doc.fileName } });
  }

  deleteDoc(doc: DocumentDto) {
    if (!confirm('Delete this document?')) return;
    this.api.deleteDocument(doc.id).subscribe({
      next: () => this.loadDocuments(),
    });
  }
}
