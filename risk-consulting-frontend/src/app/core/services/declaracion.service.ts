import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { TipoDeclaracion, CrearDeclaracionRequest, EditarDeclaracionRequest } from '../models/declaracion.model';

@Injectable({ providedIn: 'root' })
export class DeclaracionService {
  private readonly http = inject(HttpClient);
  private readonly api  = `${environment.apiUrl}/api/v1/declaraciones`;

  getDeclaraciones(): Observable<ApiResponse<TipoDeclaracion[]>> {
    return this.http.get<ApiResponse<TipoDeclaracion[]>>(this.api);
  }

  crear(request: CrearDeclaracionRequest): Observable<ApiResponse<TipoDeclaracion>> {
    return this.http.post<ApiResponse<TipoDeclaracion>>(this.api, request);
  }

  editar(id: number, request: EditarDeclaracionRequest): Observable<ApiResponse<TipoDeclaracion>> {
    return this.http.put<ApiResponse<TipoDeclaracion>>(`${this.api}/${id}`, request);
  }

  aceptarDeclaraciones(idFormulario: number, idsDeclaraciones: number[]): Observable<void> {
    return this.http.post<void>(
      `${this.api}/formulario/${idFormulario}/aceptar`,
      { idsDeclaraciones },
    );
  }
}
