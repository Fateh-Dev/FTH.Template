import { Injectable, signal, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ENVIRONMENT, Environment } from '../../../environments/environment';

/**
 * Typed replacement for the legacy `api-client.js`.
 * Per-feature API surfaces (auth.api.ts, employees.api.ts, ...) build on this.
 *
 * NOTE: This service is not yet wired into app.config.ts. It is scaffolded
 * for the future migration off the legacy renderer (see ROADMAP.md).
 */
@Injectable({ providedIn: 'root' })
export class ApiClient {
  private readonly http = inject(HttpClient);
  private readonly env = inject(ENVIRONMENT) as Environment;

  readonly pendingRequests = signal(0);

  get<T>(path: string): Observable<T> {
    return this.http.get<T>(`${this.env.apiUrl}${path}`);
  }

  post<T>(path: string, body: unknown): Observable<T> {
    return this.http.post<T>(`${this.env.apiUrl}${path}`, body);
  }

  put<T>(path: string, body: unknown): Observable<T> {
    return this.http.put<T>(`${this.env.apiUrl}${path}`, body);
  }

  delete<T>(path: string): Observable<T> {
    return this.http.delete<T>(`${this.env.apiUrl}${path}`);
  }
}
