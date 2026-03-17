export type TipoFormulario = 'Cliente' | 'Proveedor' | 'Colaboradores' | 'Accionistas';
export type TipoPersona = 'Natural' | 'Jurídica';
export type EstadoFormulario =
  | 'Guardado'
  | 'RevisiónDM'
  | 'RevisiónCompliance'
  | 'Aprobado'
  | 'Rechazado'
  | 'Corregido';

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

export interface CrearFormularioRequest {
  idTipoFormulario: number;
  idTipoPersona: number;
  documento: string;
  idTipoDocumento: number;
}
