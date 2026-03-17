import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', redirectTo: 'documents', pathMatch: 'full' },
  { path: 'documents', loadComponent: () => import('./documents/documents.component').then(m => m.DocumentsComponent) },
  { path: 'chat/:id', loadComponent: () => import('./chat/chat.component').then(m => m.ChatComponent) },
  { path: '**', redirectTo: 'documents' },
];
