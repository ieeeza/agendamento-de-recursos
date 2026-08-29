export interface UsuarioType {
  email: string;
  senha: string;
}

export interface FuncionarioReturn {
  id: number;
  name: string;
  isAdmin: boolean;
  emailVerified: boolean;
  ativo: boolean;
  dataCriacao: string;
  dataAlteracao: string;
}

export interface UsuarioTypeResponse {
  id: number;
  name: string;
  isAdmin: boolean;
}

export interface UsuarioCadastrarType {
  email: string;
  confirmaEmail: string;
  senha: string;
  confirmarSenha: string;
  isAdmin: boolean;
}

export interface FuncionarioAtualizando {
  isAdmin: boolean;
  ativo: boolean;
  admin: string;
}
