export interface LoginRequest {
  usuarioOIdentificacion: string;
  password: string;
}

export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  accessTokenExpira: string;
  perfil: UsuarioPerfil;
}

export interface UsuarioPerfil {
  idUsuario: number;
  nombreCompleto: string;
  email: string;
  rol: RolUsuario;
  esUsuarioInterno: boolean;
}

export type RolUsuario =
  | 'Administrador'
  | 'VerificadorDM'
  | 'VerificadorCompliance'
  | 'UsuarioExterno';
