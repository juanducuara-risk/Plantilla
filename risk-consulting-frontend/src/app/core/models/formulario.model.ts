export type TipoFormulario = 'Cliente' | 'Proveedor' | 'Colaboradores' | 'Accionistas';
export type TipoPersona = 'Natural' | 'Jurídica';
export type EstadoFormulario =
  | 'Guardado'
  | 'RevisionDM'
  | 'Aprobado'
  | 'RevisionContraparte'
  | 'Vencido'
  | 'Corregido'
  | 'RevisionCompliance'
  | 'Rechazado'
  | 'EsperaFirma';

export interface FormularioSummary {
  readonly idFormulario: number;
  readonly tipoFormulario: TipoFormulario;
  readonly tipoPersona: TipoPersona;
  readonly estado: EstadoFormulario;
  readonly documento: string;
  readonly tipoDocumento: string;
  readonly nombreCompleto: string;
  readonly fechaCreacion: string;
  readonly fechaUltimaModificacion: string;
}

export interface FormularioDetalle extends FormularioSummary {
  readonly esEditable: boolean;
  readonly personaNatural: PersonaNatural | null;
  readonly personaJuridica: PersonaJuridica | null;
  readonly informacionFinanciera: InformacionFinanciera | null;
  readonly informacionPep: InformacionPep | null;
  readonly accionistas: Accionista[];
  readonly declaraciones: DeclaracionFormulario[];
  readonly motivoRechazo: string | null;
}

export interface PersonaNatural {
  readonly primerNombre: string;
  readonly segundoNombre: string | null;
  readonly primerApellido: string;
  readonly segundoApellido: string | null;
  readonly nombreCompleto: string;
  readonly fechaNacimiento: string;
  readonly email: string | null;
  readonly telefono: string | null;
}

export interface PersonaJuridica {
  readonly razonSocial: string;
  readonly nombreComercial: string | null;
  readonly email: string | null;
  readonly telefono: string | null;
}

export interface InformacionFinanciera {
  readonly idInfoFinanciera: number;
  readonly ingresosMensuales: number | null;
  readonly egresosMensuales: number | null;
  readonly totalActivos: number | null;
  readonly totalPasivos: number | null;
  readonly patrimonio: number | null;
  readonly actividadEconomica: string | null;
  readonly fuenteIngresos: string | null;
  readonly realizaOperacionesMonedaExtranjera: boolean;
  readonly monedaExtranjera: string | null;
  readonly montoOperacionesME: number | null;
  readonly realizaOperacionesEfectivo: boolean;
  readonly montoOperacionesEfectivo: number | null;
}

export interface FamiliarPep {
  readonly idFamiliarPep: number;
  readonly nombreCompleto: string;
  readonly documento: string;
  readonly parentesco: string;
  readonly cargoPep: string | null;
}

export interface InformacionPep {
  readonly idInfoPep: number;
  readonly esPep: boolean;
  readonly cargoPep: string | null;
  readonly entidadPep: string | null;
  readonly tieneFamiliaresPep: boolean;
  readonly familiares: FamiliarPep[];
}

export interface Accionista {
  readonly idAccionista: number;
  readonly nombreCompleto: string;
  readonly documento: string;
  readonly idTipoDocumento: number;
  readonly porcentajeParticipacion: number;
  readonly esRepresentanteLegal: boolean;
  readonly cargo: string | null;
}

export interface DeclaracionFormulario {
  readonly idDeclaracionFormulario: number;
  readonly idTipoDeclaracion: number;
  readonly nombre: string;
  readonly descripcion: string;
  readonly aceptada: boolean;
  readonly fechaAceptacion: string | null;
}

export interface FormulariosPaginadosResult {
  items: FormularioSummary[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

export interface HistorialEstado {
  estadoAnterior: string | null;
  estadoNuevo: string;
  estadoLabel: string;
  observacion: string | null;
  idUsuario: number;
  fechaCambio: string;
}

export interface CrearFormularioRequest {
  idTipoFormulario: number;
  idTipoPersona: number;
  documento: string;
  idTipoDocumento: number;
}

export interface AutoGuardarRequest {
  personaNatural?: {
    primerNombre?: string | null;
    segundoNombre?: string | null;
    primerApellido?: string | null;
    segundoApellido?: string | null;
    fechaNacimiento?: string | null;
    email?: string | null;
    telefono?: string | null;
  };
  personaJuridica?: {
    razonSocial?: string | null;
    nombreComercial?: string | null;
    email?: string | null;
    telefono?: string | null;
  };
  informacionFinanciera?: {
    ingresosMensuales?: number | null;
    egresosMensuales?: number | null;
    totalActivos?: number | null;
    totalPasivos?: number | null;
    patrimonio?: number | null;
    actividadEconomica?: string | null;
    fuenteIngresos?: string | null;
    realizaOperacionesMonedaExtranjera?: boolean | null;
    monedaExtranjera?: string | null;
    montoOperacionesME?: number | null;
    realizaOperacionesEfectivo?: boolean | null;
    montoOperacionesEfectivo?: number | null;
  };
  informacionPep?: {
    esPep?: boolean | null;
    cargoPep?: string | null;
    entidadPep?: string | null;
    tieneFamiliaresPep?: boolean | null;
  };
}
