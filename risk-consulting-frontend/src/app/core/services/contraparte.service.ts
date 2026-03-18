import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { Contraparte, ContrapartesPaginadasResult, EditarContraparteRequest, ResetearPasswordRequest } from '../models/contraparte.model';

@Injectable({ providedIn: 'root' })
export class ContraparteService {
  private readonly http = inject(HttpClient);
  private readonly api  = `${environment.apiUrl}/api/v1/contrapartes`;

  getContrapartes(page = 1, pageSize = 10, filtro?: string): Observable<ApiResponse<ContrapartesPaginadasResult>> {
    let url = `${this.api}?page=${page}&pageSize=${pageSize}`;
    if (filtro) url += `&filtro=${encodeURIComponent(filtro)}`;
    return this.http.get<ApiResponse<ContrapartesPaginadasResult>>(url);
  }

  editar(id: number, request: EditarContraparteRequest): Observable<ApiResponse<Contraparte>> {
    return this.http.put<ApiResponse<Contraparte>>(`${this.api}/${id}`, request);
  }

  toggleActivo(id: number): Observable<void> {
    return this.http.put<void>(`${this.api}/${id}/toggle-activo`, {});
  }

  resetearPassword(id: number, request: ResetearPasswordRequest): Observable<void> {
    return this.http.put<void>(`${this.api}/${id}/resetear-password`, request);
  }
}
