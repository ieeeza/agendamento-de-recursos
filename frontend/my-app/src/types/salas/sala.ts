export interface ResultadoAgendamentosSala {
  criados: AgendamentoResponse[];
  conflitados: AgendamentoResponse[];
}

export interface ResultadoAgendamentosSalaFuncao {
  criados: AgendamentoResponse[];
  conflitados: AgendamentoResponse[];
  conflitosDeHorarios: AgendamentoResponse[];
}

export interface NovaSala {
  salaName: string;
  salaDescription: string;
}

export interface Sala {
  id: number;
  salaName: string;
  salaDescription: string;
  dataCriacao: Date;
  dataAlteracao: Date;
}

export interface AgendamentoSala {
  SalaName: string;
  funcionarioName: string;
  data: string;
  descricao: string;
  horarioInicio: string;
  horarioTermino: string;
  ativo: boolean;
  som: boolean;
}

export interface AgendamentoResponse {
  id: number;
  salaName: string;
  funcionarioName: string;
  data: string;
  descricao: string;
  horarioInicio: string;
  horarioTermino: string;
  ativo: boolean;
  som: boolean;
}
