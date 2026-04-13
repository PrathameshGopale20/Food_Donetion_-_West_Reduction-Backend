import { Injectable } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { ApiService } from './api';
import { SessionService } from './session';
import { AuthResponse, LoginRequest, RegisterRequest } from '../models/auth.models';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  constructor(
    private readonly api: ApiService,
    private readonly session: SessionService
  ) {}

  login(dto: LoginRequest): Observable<AuthResponse> {
    console.log('[Auth] Login request payload:', { email: dto.email });
    return this.api.post<AuthResponse>('/api/auth/login', dto).pipe(
      tap((res) => {
        console.log('[Auth] Login response:', res);
        this.session.setSession(res.token, res.role, res.userId);
      })
    );
  }

  register(dto: RegisterRequest): Observable<AuthResponse> {
    console.log('[Auth] Register request payload:', { email: dto.email, role: dto.role });
    return this.api.post<AuthResponse>('/api/auth/register', dto).pipe(
      tap((res) => {
        console.log('[Auth] Register response:', res);
        this.session.setSession(res.token, res.role, res.userId);
      })
    );
  }

  logout() {
    this.session.clear();
  }
}
