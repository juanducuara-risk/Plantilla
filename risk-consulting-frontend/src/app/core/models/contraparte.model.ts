export interface Contraparte {
  idUsuarioExterno: number;
  identificacion: string;
  nombres: string;
  apellidos: string;
  email: string;
  tipoPersona: string;
  tipoDocumento: string;
  activo: boolean;
  fechaCreacion: string;
}

export interface ContrapartesPaginadasResult {
  items: Contraparte[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

export interface EditarContraparteRequest {
  nombres: string;
  apellidos: string;
  email: string;
}

export interface ResetearPasswordRequest {
  nuevaPassword: string;
}
