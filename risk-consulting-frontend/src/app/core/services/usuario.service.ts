import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { CrearUsuarioRequest, UsuariosPaginadosResult, UsuarioSummary } from '../models/usuario.model';

@Injectable({ providedIn: 'root' })
export class UsuarioService {
  private readonly http = inject(HttpClient);
  private readonly api  = `${environment.apiUrl}/api/v1/usuarios`;

  getUsuarios(page = 1, pageSize = 10, filtro?: string): Observable<ApiResponse<UsuariosPaginadosResult>> {
    let url = `${this.api}?page=${page}&pageSize=${pageSize}`;
    if (filtro) url += `&filtro=${encodeURIComponent(filtro)}`;
    return this.http.get<ApiResponse<UsuariosPaginadosResult>>(url);
  }

  crear(request: CrearUsuarioRequest): Observable<ApiResponse<UsuarioSummary>> {
    return this.http.post<ApiResponse<UsuarioSummary>>(this.api, request);
  }

  toggleActivo(id: number): Observable<void> {
    return this.http.put<void>(`${this.api}/${id}/toggle-activo`, {});
  }
}
