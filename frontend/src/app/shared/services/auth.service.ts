import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap } from 'rxjs/operators';
import { environment } from '../../../environments/environment';

export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
  user: { id: string; email: string; displayName: string };
}

export interface User {
  id: string;
  email: string;
  displayName: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly api = `${environment.apiUrl}/api/auth`;
  readonly user = signal<User | null>(null);
  readonly token = signal<string | null>(null);

  constructor(
    private http: HttpClient,
    private router: Router,
  ) {
    const stored = localStorage.getItem('auth');
    if (stored) {
      const { token, user } = JSON.parse(stored);
      this.token.set(token);
      this.user.set(user);
    }
  }

  login(email: string, password: string) {
    return this.http.post<AuthResponse>(`${this.api}/login`, { email, password }).pipe(
      tap(res => this.setSession(res)),
    );
  }

  register(email: string, password: string, displayName: string) {
    return this.http.post<AuthResponse>(`${this.api}/register`, { email, password, displayName }).pipe(
      tap(res => this.setSession(res)),
    );
  }

  logout() {
    this.token.set(null);
    this.user.set(null);
    localStorage.removeItem('auth');
    this.router.navigate(['/documents']);
  }

  private setSession(res: AuthResponse) {
    this.token.set(res.accessToken);
    this.user.set(res.user);
    localStorage.setItem('auth', JSON.stringify({
      token: res.accessToken,
      user: res.user,
    }));
  }

  getToken(): string | null {
    return this.token();
  }
}
