import { Injectable, signal, computed, Inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { ENVIRONMENT, Environment } from '../../../environments/environment';

export interface LoginRequest {
  username: string;
  password: string;
}

export interface TokenResponse {
  accessToken: string;
  expiresIn: number;
}

const TOKEN_STORAGE_KEY = 'templateapp.access_token';

/**
 * Single source of truth for the authenticated session.
 *
 * NOTE: This service is not yet wired into app.config.ts. It is scaffolded
 * for the future migration off the legacy renderer (see ROADMAP.md). The
 * legacy `api-client.js` remains the active API surface until the
 * feature components are migrated to TypeScript.
 */
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly _accessToken = signal<string | null>(this.readStoredToken());
  private readonly _locked = signal(false);

  readonly accessToken = this._accessToken.asReadonly();
  readonly isAuthenticated = computed(() => this._accessToken() !== null && !this._locked());
  readonly isLocked = this._locked.asReadonly();

  constructor(
    private readonly http: HttpClient,
    private readonly router: Router,
    @Inject(ENVIRONMENT) private readonly env: Environment,
  ) {}

  login(credentials: LoginRequest): Observable<TokenResponse> {
    return this.http
      .post<TokenResponse>(`${this.env.apiUrl}/api/auth/login`, credentials)
      .pipe(tap((res) => this.storeToken(res.accessToken)));
  }

  unlock(password: string): Observable<TokenResponse> {
    return this.http
      .post<TokenResponse>(`${this.env.apiUrl}/api/auth/unlock`, { password })
      .pipe(tap((res) => { this.storeToken(res.accessToken); this._locked.set(false); }));
  }

  lock(): void {
    this._locked.set(true);
    void this.router.navigate(['/lock']);
  }

  clear(): void {
    this._accessToken.set(null);
    sessionStorage.removeItem(TOKEN_STORAGE_KEY);
  }

  logout(): void {
    this.clear();
    this._locked.set(false);
    void this.router.navigate(['/login']);
  }

  private storeToken(token: string): void {
    sessionStorage.setItem(TOKEN_STORAGE_KEY, token);
    this._accessToken.set(token);
  }

  private readStoredToken(): string | null {
    return sessionStorage.getItem(TOKEN_STORAGE_KEY);
  }
}
