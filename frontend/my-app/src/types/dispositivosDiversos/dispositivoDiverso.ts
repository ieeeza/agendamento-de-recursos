export interface DispositivoDiverso {
  id: number;
  patrimonio: string;
  nome: string;
  tipo: string;
  descricao: string;
  ativo: boolean;
  dataCriacao?: string;
  dataAlteracao?: string;
}

export interface DispositivoDiversoRequest {
  patrimonio: string;
  nome: string;
  tipo: string;
  descricao: string;
  ativo: boolean;
}

export interface AgendamentoDispositivoDiverso {
  emailFuncionario: string;
  patrimonio: string;
  nome: string;
  data: string;
  horarioInicio: string;
  horarioFim: string;
  descricao: string;
  ativo: boolean;
}

export interface AgendamentoDispositivoDiversoResponse extends AgendamentoDispositivoDiverso {
  id: number;
}
