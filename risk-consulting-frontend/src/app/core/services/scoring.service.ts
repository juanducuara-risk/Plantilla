import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { CalcularScoringRequest, ScoringResult } from '../models/scoring.model';

@Injectable({ providedIn: 'root' })
export class ScoringService {
  private readonly http = inject(HttpClient);
  private readonly api  = `${environment.apiUrl}/api/v1/scoring`;

  calcular(idFormulario: number, request: CalcularScoringRequest): Observable<ApiResponse<ScoringResult>> {
    return this.http.post<ApiResponse<ScoringResult>>(`${this.api}/${idFormulario}/calcular`, request);
  }

  getReportePdfUrl(idFormulario: number): string {
    return `${this.api}/${idFormulario}/reporte-pdf`;
  }

  descargarPdf(idFormulario: number): Observable<Blob> {
    return this.http.get(`${this.api}/${idFormulario}/reporte-pdf`, { responseType: 'blob' });
  }
}
