export interface UsuarioSummary {
  idUsuario: number;
  nombreCompleto: string;
  email: string;
  usuario: string;
  rol: string;
  activo: boolean;
  fechaCreacion: string;
}

export interface UsuariosPaginadosResult {
  items: UsuarioSummary[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

export interface CrearUsuarioRequest {
  nombreCompleto: string;
  email: string;
  usuario: string;
  password: string;
  idRol: number;
}
