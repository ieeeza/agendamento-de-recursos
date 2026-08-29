export interface NotebooksType {
  patrimonio: string;
  model: string;
  observacao: string;
  disponivel: boolean;
}

export interface AgendamentoNotebook {
  funcionarioName: string;
  notebookPatrimonio: string;
  data: string;
  dataEntrega: string | null;
  descricao: string;
  horarioInicio: string | null;
  horarioTermino: string | null;
  ativo: boolean;
  diaTodo: boolean;
}

export interface AgendamentoNotebookResponse {
  id: number;
  funcionarioName: string;
  notebookPatrimonio: string;
  data: string;
  dataEntrega: string | null;
  descricao: string;
  horarioInicio: string | null;
  horarioTermino: string | null;
  ativo: boolean;
  diaTodo: boolean;
}
