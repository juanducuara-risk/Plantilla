import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import {
  AutoGuardarRequest,
  CrearFormularioRequest,
  FormularioDetalle,
  FormularioSummary,
  HistorialEstado,
} from '../models/formulario.model';

@Injectable({ providedIn: 'root' })
export class FormularioService {
  private readonly http = inject(HttpClient);
  private readonly api  = `${environment.apiUrl}/api/v1/formularios`;

  getFormularios(page = 1, pageSize = 10, idEstado?: number): Observable<ApiResponse<FormularioSummary[]>> {
    let url = `${this.api}?page=${page}&pageSize=${pageSize}`;
    if (idEstado != null) url += `&idEstadoFiltro=${idEstado}`;
    return this.http.get<ApiResponse<FormularioSummary[]>>(url);
  }

  getFormulario(id: number): Observable<ApiResponse<FormularioDetalle>> {
    return this.http.get<ApiResponse<FormularioDetalle>>(`${this.api}/${id}`);
  }

  crearFormulario(request: CrearFormularioRequest): Observable<ApiResponse<FormularioSummary>> {
    return this.http.post<ApiResponse<FormularioSummary>>(this.api, request);
  }

  autoGuardar(id: number, datos: Partial<AutoGuardarRequest>): Observable<ApiResponse<FormularioSummary>> {
    return this.http.patch<ApiResponse<FormularioSummary>>(`${this.api}/${id}/auto-guardar`, datos);
  }

  enviarARevision(id: number): Observable<ApiResponse<FormularioSummary>> {
    return this.http.patch<ApiResponse<FormularioSummary>>(`${this.api}/${id}/enviar-revision`, {});
  }

  aprobar(id: number): Observable<ApiResponse<FormularioSummary>> {
    return this.http.patch<ApiResponse<FormularioSummary>>(`${this.api}/${id}/aprobar`, {});
  }

  rechazar(id: number, motivoRechazo: string): Observable<ApiResponse<FormularioSummary>> {
    return this.http.patch<ApiResponse<FormularioSummary>>(`${this.api}/${id}/rechazar`, { motivoRechazo });
  }

  devolverAContraparte(id: number, observacionDevolucion: string): Observable<ApiResponse<FormularioSummary>> {
    return this.http.patch<ApiResponse<FormularioSummary>>(`${this.api}/${id}/devolver-contraparte`, { observacionDevolucion });
  }

  corregir(id: number): Observable<ApiResponse<FormularioSummary>> {
    return this.http.patch<ApiResponse<FormularioSummary>>(`${this.api}/${id}/corregir`, {});
  }

  getHistorial(id: number): Observable<ApiResponse<HistorialEstado[]>> {
    return this.http.get<ApiResponse<HistorialEstado[]>>(`${this.api}/${id}/historial`);
  }
}
