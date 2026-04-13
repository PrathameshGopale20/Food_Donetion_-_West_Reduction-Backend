import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class ApiService {
  constructor(private readonly http: HttpClient) {}

  /** Dev override: set localStorage bb_api_base e.g. https://localhost:7046 */
  resolveBaseUrl(): string {
    try {
      const fromStorage = localStorage.getItem('bb_api_base')?.trim();
      if (fromStorage) {
        return fromStorage.replace(/\/$/, '');
      }
    } catch {
      /* ignore */
    }
    return environment.apiBaseUrl.replace(/\/$/, '');
  }

  get<T>(path: string, params?: HttpParams): Observable<T> {
    return this.http.get<T>(this.url(path), { params }).pipe(catchError((e) => this.handleError(e)));
  }

  post<T>(path: string, body: unknown, params?: HttpParams): Observable<T> {
    return this.http.post<T>(this.url(path), body, { params }).pipe(catchError((e) => this.handleError(e)));
  }

  put<T>(path: string, body: unknown, params?: HttpParams): Observable<T> {
    return this.http.put<T>(this.url(path), body, { params }).pipe(catchError((e) => this.handleError(e)));
  }

  private url(path: string): string {
    if (!path.startsWith('/')) {
      path = `/${path}`;
    }
    return `${this.resolveBaseUrl()}${path}`;
  }

  private handleError(err: HttpErrorResponse) {
    const base = this.resolveBaseUrl();
    let message = 'Request failed';
    if (err.status === 0) {
      message = `Cannot reach API at ${base}. Start the API (dotnet run - default profile: https port 7046). Open ${base}/api/health (plain text: API is running). Trust dev cert: dotnet dev-certs https --trust. HTTP profile: localStorage.setItem('bb_api_base','http://localhost:5231') then reload.`;
    } else if (err.error && typeof err.error === 'object' && 'message' in err.error) {
      message = String((err.error as any).message);
    } else if (typeof err.error === 'string' && err.error.length > 0) {
      message = err.error;
    } else if (err.message) {
      message = err.message;
    }
    return throwError(() => new Error(message));
  }
}
