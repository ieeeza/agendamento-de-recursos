"use client";

import { ResponseApiType } from "@/types/api/response";
import { AgendamentoNotebookResponse, AgendamentoNotebook, NotebooksType } from "@/types/notebooks/notebook";
import { API_BASE_URL } from "./url";
import { authFetch } from "./authFetchApiCall";

const endpoints = {
  notebooksAtivos: () => `${API_BASE_URL}/api/Notebooks`,
  notebooksCadastrar: () => `${API_BASE_URL}/api/Notebooks/cadastrar`,
  NotebooksApagar: (patrimonio: string) => `${API_BASE_URL}/api/Notebooks/apagar?patrimonio=${encodeURIComponent(patrimonio)}`,
  notebooksDisponiveisAgendamentosDia: (data: string, inicio: string, fim: string) =>
    `${API_BASE_URL}/api/Notebooks/disponivel/dia-unico?data=${data}&horarioInicio=${inicio}&horarioFim=${fim}`,
  notebooksDisponivelDataSomente: (date: string, dataEntrega: string) =>
    `${API_BASE_URL}/api/Notebooks/disponivel/varios-dias?data=${date}&dataEntrega=${dataEntrega}`,
  mudarEstadoNotebook: (patrimonio: string, disponivel: boolean) =>
    `${API_BASE_URL}/api/Notebooks/estado?patrimonio=${encodeURIComponent(patrimonio)}&disponivel=${disponivel}`,

  notebooksAgendar: () => `${API_BASE_URL}/api/CriarAgendamentosNotebooks/agendar`,
  
  notebooksAgendamentosData: (data: string) => `${API_BASE_URL}/api/agendamentoNotebooks/ativos/${data}`,
  buscarNotebooksAgendadosAtivos: (input: string) => `${API_BASE_URL}/api/agendamentoNotebooks/funcionario/ativos/${input}`,
  deletarAgendamentoNotebook: (id: number, email: string) => `${API_BASE_URL}/api/agendamentoNotebooks/deletar/${email}/${id}`,
  deletarAgendamentoNotebookAdministrador: (id: number, admin: string) =>
    `${API_BASE_URL}/api/agendamentoNotebooks/deletar/${id}?admin=${admin}`,
};  

export async function BuscarNotebooks(): Promise<ResponseApiType<NotebooksType[]>> {
  const url = endpoints.notebooksAtivos();
  const response = await authFetch(url, {
    method: "GET",
    headers: {
      "Content-Type": "application/json",
    },
  });
  try {
    if (response.status >= 200 && response.status < 300) {
      const responseData: ResponseApiType<NotebooksType[]> = await response.json();
      return responseData;
    }
    throw new Error(`Erro na requisição: ${response.status} - ${response.statusText}`);
  } catch (error) {
    console.error("Erro ao buscar notebooks:", error);
    throw error;
  }
}

export async function CadastrarNotebooks(notebook: NotebooksType): Promise<ResponseApiType<null>> {
  const url = endpoints.notebooksCadastrar();
  const response = await authFetch(url, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(notebook),
  });
  try {
    if (response.status >= 200 && response.status < 300) {
      const responseData: ResponseApiType<null> = await response.json();
      return responseData;
    }
    throw new Error(`Erro na requisição: ${response.status} - ${response.statusText}`);
  } catch (error) {
    console.error("Erro ao cadastrar notebook:", error);
    throw error;
  }
}

export async function DeletarNotebooks(patrimonio: string): Promise<ResponseApiType<null>> {
  const url = endpoints.NotebooksApagar(patrimonio);
  const response = await authFetch(url, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
  });
  try {
    if (response.status >= 200 && response.status < 300) {
      const responseData: ResponseApiType<null> = await response.json();
      return responseData;
    }
    throw new Error(`Erro na requisição: ${response.status} - ${response.statusText}`);
  } catch (error) {
    console.error("Erro ao deletar notebook:", error);
    throw error;
  }
}

export async function BuscarNotebooksDisponiveisDia(
  data: string,
  inicio: string,
  fim: string,
): Promise<ResponseApiType<NotebooksType[]>> {
  const url = endpoints.notebooksDisponiveisAgendamentosDia(data, inicio, fim);
  const response = await authFetch(url, {
    method: "GET",
    headers: {
      "Content-Type": "application/json",
    },
  });
  try {
    if (response.status >= 200 && response.status < 300) {
      const responseData: ResponseApiType<NotebooksType[]> = await response.json();
      return responseData;
    }
    throw new Error(`Erro na requisição: ${response.status} - ${response.statusText}`);
  } catch (error) {
    console.error("Erro ao buscar notebooks:", error);
    throw error;
  }
}

export async function BuscarNotebooksDisponiveisData(
  data: string,
  dataEntrega: string,
): Promise<ResponseApiType<NotebooksType[]>> {
  const url = endpoints.notebooksDisponivelDataSomente(data, dataEntrega);
  const response = await authFetch(url, {
    method: "GET",
    headers: {
      "Content-Type": "application/json",
    },
  });
  try {
    if (response.status >= 200 && response.status < 300) {
      const responseData: ResponseApiType<NotebooksType[]> = await response.json();
      return responseData;
    }
    throw new Error(`Erro na requisição: ${response.status} - ${response.statusText}`);
  } catch (error) {
    console.error("Erro ao buscar notebooks:", error);
    throw error;
  }
}

export async function BuscarAgendamentosNotebooksData(
  data: string,
): Promise<ResponseApiType<AgendamentoNotebookResponse[]>> {
  const url = endpoints.notebooksAgendamentosData(data);
  const response = await authFetch(url, {
    method: "GET",
    headers: {
      "Content-Type": "application/json",
    },
  });
  try {
    if (response.status >= 200 && response.status < 300) {
      const responseData: ResponseApiType<AgendamentoNotebookResponse[]> = await response.json();
      return responseData;
    }
    throw new Error(`Erro na requisição: ${response.status} - ${response.statusText}`);
  } catch (error) {
    console.error("Erro ao buscar agendamentos de notebooks:", error);
    throw error;
  }
}

export async function AgendarNotebooks(agendamento: AgendamentoNotebook[]): Promise<ResponseApiType<null>> {
  const url = endpoints.notebooksAgendar();
  const response = await authFetch(url, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(agendamento),
  });
  try {
    if (response.status >= 200 && response.status < 300) {
      const responseData: ResponseApiType<null> = await response.json();
      return responseData;
    }
    throw new Error(`Erro na requisição: ${response.status} - ${response.statusText}`);
  } catch (error) {
    console.error("Erro ao agendar notebook:", error);
    throw error;
  }
}

export async function BuscarNotebooksAgendadosAtivos(
  input: string,
): Promise<ResponseApiType<AgendamentoNotebookResponse[]>> {
  const url = endpoints.buscarNotebooksAgendadosAtivos(input);
  const response = await authFetch(url, {
    method: "GET",
    headers: {
      "Content-Type": "application/json",
    },
  });
  try {
    if (response.status >= 200 && response.status < 300) {
      const responseData: ResponseApiType<AgendamentoNotebookResponse[]> = await response.json();
      return responseData;
    }
    throw new Error(`Erro na requisição: ${response.status} - ${response.statusText}`);
  } catch (error) {
    console.error("Erro ao buscar agendamentos de notebooks:", error);
    throw error;
  }
}

export async function DeletarAgendamentoNotebook(id: number, email: string): Promise<ResponseApiType<null>> {
  const url = endpoints.deletarAgendamentoNotebook(id, email);
  const response = await authFetch(url, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
  });
  try {
    if (response.status >= 200 && response.status < 300) {
      const responseData: ResponseApiType<null> = await response.json();
      return responseData;
    }
    throw new Error(`Erro na requisição: ${response.status} - ${response.statusText}`);
  } catch (error) {
    console.error("Erro ao deletar agendamento de notebook:", error);
    throw error;
  }
}

export async function DeletarAgendamentoNotebookAdministrador(id: number, admin: string): Promise<ResponseApiType<null>> {
  const url = endpoints.deletarAgendamentoNotebookAdministrador(id, admin);
  const response = await authFetch(url, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
  });
  try {
    if (response.status >= 200 && response.status < 300) {
      const responseData: ResponseApiType<null> = await response.json();
      return responseData;
    }
    throw new Error(`Erro na requisição: ${response.status} - ${response.statusText}`);
  } catch (error) {
    console.error("Erro ao deletar agendamento de notebook:", error);
    throw error;
  }
}

export async function MudarEstadoNotebook(patrimonio: string, disponivel: boolean): Promise<ResponseApiType<null>> {
  const url = endpoints.mudarEstadoNotebook(patrimonio, disponivel);
  const response = await authFetch(url, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
  });
  try {
    if (response.status >= 200 && response.status < 300) {
      const responseData: ResponseApiType<null> = await response.json();
      return responseData;
    }
    throw new Error(`Erro na requisição: ${response.status} - ${response.statusText}`);
  } catch (error) {
    console.error("Erro ao mudar estado do notebook:", error);
    throw error;
  }
}
