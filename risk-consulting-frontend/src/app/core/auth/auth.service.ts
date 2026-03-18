import { computed, inject, Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { map, Observable, tap } from 'rxjs';

import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { AuthResponse, LoginRequest, UsuarioPerfil } from '../models/auth.model';

const TOKEN_KEY         = 'rc_access_token';
const REFRESH_TOKEN_KEY = 'rc_refresh_token';
const PERFIL_KEY        = 'rc_perfil';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http   = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly api    = `${environment.apiUrl}/api/v1/auth`;

  // ── Estado reactivo ───────────────────────────────────────────────────────

  readonly currentUser     = signal<UsuarioPerfil | null>(null);

  readonly isAuthenticated = computed(() => this.currentUser() !== null);
  readonly currentRol      = computed(() => this.currentUser()?.rol ?? null);

  // ── Métodos públicos ──────────────────────────────────────────────────────

  login(request: LoginRequest): Observable<AuthResponse> {
    return this.http
      .post<ApiResponse<AuthResponse>>(`${this.api}/login`, request)
      .pipe(
        map(response => {
          if (!response.success || !response.data) {
            throw new Error(response.error?.message ?? 'Error de autenticación');
          }
          this.guardarSesion(response.data);
          return response.data;
        }),
        tap({ error: () => this.limpiarSesion() }),
      );
  }

  logout(): void {
    const token = this.getAccessToken();
    if (token) {
      this.http
        .post(`${this.api}/logout`, {}, {
          headers: { Authorization: `Bearer ${token}` },
        })
        .subscribe({ error: () => {} });
    }
    this.limpiarSesion();
    void this.router.navigate(['/auth/login']);
  }

  refreshToken(): Observable<AuthResponse> {
    const accessTokenExpirado = this.getAccessToken();
    const refreshToken        = this.getRefreshToken();

    return this.http
      .post<ApiResponse<AuthResponse>>(`${this.api}/refresh`, {
        accessTokenExpirado,
        refreshToken,
      })
      .pipe(
        map(response => {
          if (!response.success || !response.data) {
            throw new Error(response.error?.message ?? 'Error al renovar sesión');
          }
          this.guardarSesion(response.data);
          return response.data;
        }),
      );
  }

  getAccessToken(): string | null {
    return localStorage.getItem(TOKEN_KEY);
  }

  getRefreshToken(): string | null {
    return localStorage.getItem(REFRESH_TOKEN_KEY);
  }

  cargarUsuarioDesdeStorage(): void {
    const perfilRaw = localStorage.getItem(PERFIL_KEY);
    if (!perfilRaw) return;

    try {
      const perfil = JSON.parse(perfilRaw) as UsuarioPerfil;
      this.currentUser.set(perfil);
    } catch {
      this.limpiarSesion();
    }
  }

  // ── Helpers privados ──────────────────────────────────────────────────────

  private guardarSesion(auth: AuthResponse): void {
    localStorage.setItem(TOKEN_KEY,         auth.accessToken);
    localStorage.setItem(REFRESH_TOKEN_KEY, auth.refreshToken);
    localStorage.setItem(PERFIL_KEY,        JSON.stringify(auth.perfil));
    this.currentUser.set(auth.perfil);
  }

  private limpiarSesion(): void {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(REFRESH_TOKEN_KEY);
    localStorage.removeItem(PERFIL_KEY);
    this.currentUser.set(null);
  }
}
