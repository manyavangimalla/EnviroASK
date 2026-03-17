import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatCardModule } from '@angular/material/card';
import { ApiService, SourceCitation } from '../shared/services/api.service';

interface Message {
  role: 'user' | 'assistant';
  content: string;
  citations?: SourceCitation[];
}

@Component({
  selector: 'app-chat',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    ReactiveFormsModule,
    MatToolbarModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatCardModule,
  ],
  template: `
    <mat-toolbar color="primary">
      <a mat-icon-button routerLink="/documents"><mat-icon>arrow_back</mat-icon></a>
      <span>Q&A: {{ docName() || 'Document' }}</span>
    </mat-toolbar>
    <div class="chat-container">
      <div class="messages">
        @for (msg of messages(); track $index) {
          <div class="message" [class.user]="msg.role === 'user'" [class.assistant]="msg.role === 'assistant'">
            <mat-card>
              <mat-card-content>{{ msg.content }}</mat-card-content>
              @if (msg.citations && msg.citations.length) {
                <mat-card-footer>
                  <details>
                    <summary>Sources</summary>
                    @for (c of msg.citations; track $index) {
                      <p class="citation">{{ c.text }}</p>
                    }
                  </details>
                </mat-card-footer>
              }
            </mat-card>
          </div>
        }
      </div>
      <form class="input-row" (ngSubmit)="send()">
        <mat-form-field appearance="outline" class="full-width">
          <mat-label>Ask a question about this document</mat-label>
          <input matInput [formControl]="question" placeholder="e.g. What are the key findings?">
        </mat-form-field>
        <button mat-fab color="primary" type="submit" [disabled]="!question.value?.trim() || loading()">
          <mat-icon>send</mat-icon>
        </button>
      </form>
    </div>
  `,
  styles: [`
    .chat-container { display: flex; flex-direction: column; height: calc(100vh - 64px); max-width: 800px; margin: 0 auto; padding: 1rem; }
    .messages { flex: 1; overflow-y: auto; display: flex; flex-direction: column; gap: 1rem; }
    .message.user mat-card { background: #e3f2fd; margin-left: 2rem; }
    .message.assistant mat-card { background: #f5f5f5; margin-right: 2rem; }
    .input-row { display: flex; gap: 0.5rem; align-items: center; margin-top: 1rem; }
    .full-width { flex: 1; }
    .citation { font-size: 0.85rem; color: #666; margin: 0.25rem 0; padding-left: 1rem; border-left: 3px solid #1976d2; }
  `],
})
export class ChatComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private api = inject(ApiService);

  question = new FormControl('');
  messages = signal<Message[]>([]);
  loading = signal(false);
  docId = '';
  docName = signal('');

  ngOnInit() {
    this.docId = this.route.snapshot.paramMap.get('id') ?? '';
    this.docName.set(this.route.snapshot.queryParamMap.get('name') ?? '');
  }

  send() {
    const q = this.question.value?.trim();
    if (!q || !this.docId) return;
    this.messages.update(m => [...m, { role: 'user', content: q }]);
    this.question.setValue('');
    this.loading.set(true);
    this.api.query(q, this.docId).subscribe({
      next: res => {
        this.messages.update(m => [...m, {
          role: 'assistant',
          content: res.answer,
          citations: res.citations,
        }]);
        this.loading.set(false);
      },
      error: () => this.loading.set(false),
    });
  }
}
