export interface ScoringDimension {
  sagrilaft: number; // 1-4
  ptee: number;      // 1-4
}

export interface CalcularScoringRequest {
  mesesMercado: number;
  nacionalidad: ScoringDimension;
  analisisPEP: ScoringDimension;
  listasInternacionales: ScoringDimension;
  prensaNegativa: ScoringDimension;
  actividadEconomica: ScoringDimension;
  tipoSociedad: ScoringDimension;
  ciudad: ScoringDimension;
}

export interface FactorRiesgo {
  nombre: string;
  puntaje: number;
  descripcion: string;
}

export interface ScoringResult {
  idFormulario: number;
  puntajeTotal: number;
  nivelRiesgo: 'BAJO' | 'MEDIO' | 'ALTO' | 'MUY_ALTO';
  totalSAGRILAFT: number;
  totalPTEE: number;
  factores: FactorRiesgo[];
  fechaCalculo: string;
}
