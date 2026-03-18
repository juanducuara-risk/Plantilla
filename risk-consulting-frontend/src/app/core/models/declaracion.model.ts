export interface TipoDeclaracion {
  idTipoDeclaracion: number;
  titulo: string;
  descripcion: string;
  esObligatoria: boolean;
  activa: boolean;
  orden: number;
}

export interface CrearDeclaracionRequest {
  titulo: string;
  descripcion: string;
  esObligatoria: boolean;
  orden: number;
}

export interface EditarDeclaracionRequest {
  titulo: string;
  descripcion: string;
  esObligatoria: boolean;
  activa: boolean;
  orden: number;
}
