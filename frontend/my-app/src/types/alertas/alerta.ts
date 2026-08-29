export interface Alerta { 
  id: number;
  titulo: string;
  mensagem: string;
  criadoPor: string;
  criadoEm: string;
}

export interface NovoAlerta { 
  titulo: string;
  mensagem: string;
  criadoPor: string;
}

export interface DeletarAlertaParams {
  email: string;
  id: number;
}
