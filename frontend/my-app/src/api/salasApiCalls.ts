import { ResponseApiType } from "@/types/api/response";
import { AgendamentoSala, AgendamentoResponse, Sala, NovaSala, ResultadoAgendamentosSala, ResultadoAgendamentosSalaFuncao } from "@/types/salas/sala";
import { API_BASE_URL } from "./url";
import { authFetch } from "./authFetchApiCall";
import { AgendamentoSalasFuncaoType } from "@/types/agendamentos/agendamentosSalasFuncaoType";

const endpoints = {
  sala: () => `${API_BASE_URL}/api/Sala`,
  cadastrarSala: () => `${API_BASE_URL}/api/Sala/cadastra`,
  buscarAgendamentosSalasFuncionario: (input: string) => `${API_BASE_URL}/api/Agendamentos/funcionario/ativos/${input}`,
  buscarAgendamentosAtivosSalaData: (sala: string, date: string) => `${API_BASE_URL}/api/Agendamentos/sala/ativos/${sala}/${date}`,

  deletarAgendamentoSala: (id: number, email: string) => `${API_BASE_URL}/api/Agendamentos/deletar/${email}/${id}`,
  deletarAgendamentoSalaAdministrador: (id: number, admin: string) => `${API_BASE_URL}/api/Agendamentos/deletar/${id}?admin=${admin}`,
  deletarSalas: (sala: string) => `${API_BASE_URL}/api/Sala/deletar/${sala}`,
  deletarAgendamentosFuncao: (emailFuncionario: string) => `${API_BASE_URL}/api/Agendamentos/deletar/funcao?email=${emailFuncionario}`,

  agendarSala: () => `${API_BASE_URL}/api/CriarAgendamento/agendar`,
  agendarSalaFuncao: () => `${API_BASE_URL}/api/CriarAgendamento/funcao/agendar`,
};

export async function BuscarSalas(): Promise<ResponseApiType<Sala[]>> {
  const url = endpoints.sala();
  const response = await authFetch(url, {
    method: "GET",
    headers: {
      "Content-Type": "application/json",
      credential: "include",
    },
  });

  try {
    if (response.status >= 200 && response.status < 300) {
      const responseData: ResponseApiType<Sala[]> = await response.json();
      return responseData;
    }
    throw new Error(`Erro na requisição: ${response.status} - ${response.statusText}`);
  } catch (error) {
    console.error("Erro ao buscar salas:", error);
    throw error;
  }
}

export async function CadastrarSalas(sala: NovaSala): Promise<ResponseApiType<null>> {
  const url = endpoints.cadastrarSala();
  const response = await authFetch(url, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      credential: "include",
    },
    body: JSON.stringify(sala),
  });

  try {
    if (response.status >= 200 && response.status < 300) {
      const responseData: ResponseApiType<null> = await response.json();
      return responseData;
    }
    throw new Error(`Erro na requisição: ${response.status} - ${response.statusText}`);
  } catch (error) {
    console.error("Erro ao cadastrar sala:", error);
    throw error;
  }
}

export async function DeletarSalas(sala: string): Promise<ResponseApiType<null>> {
  const url = endpoints.deletarSalas(sala);
  const response = await authFetch(url, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      credential: "include",
    },
  });
  try {
    if (response.status >= 200 && response.status < 300) {
      const responseData: ResponseApiType<null> = await response.json();
      return responseData;
    }
    throw new Error(`Erro na requisição: ${response.status} - ${response.statusText}`);
  } catch (error) {
    console.error("Erro ao deletar sala:", error);
    throw error;
  }
}

export async function BuscarAgendamentosSala(sala: string, date: string): Promise<ResponseApiType<AgendamentoResponse[]>> {
  const url = endpoints.buscarAgendamentosAtivosSalaData(sala, date);
  const response = await authFetch(url, {
    method: "GET",
    headers: {
      "Content-Type": "application/json",
    },
  });

  try {
    if (response.status >= 200 && response.status < 300) {
      const responseData: ResponseApiType<AgendamentoResponse[]> = await response.json();
      return responseData;
    }
    throw new Error(`Erro na requisição: ${response.status} - ${response.statusText}`);
  } catch (error) {
    console.error("Erro ao buscar salas:", error);
    throw error;
  }
}

export async function AgendarSala(listaDeAgendamentos: AgendamentoSala[]): Promise<ResponseApiType<ResultadoAgendamentosSala>> {
  const url = endpoints.agendarSala();
  const response = await authFetch(url, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(listaDeAgendamentos),
  });

  try {
    if (response.status >= 200 && response.status < 300) {
      const responseData: ResponseApiType<ResultadoAgendamentosSala> = await response.json();
      return responseData;
    }
    throw new Error(`Erro na requisição: ${response.status} - ${response.statusText}`);
  } catch (error) {
    console.error("Erro ao agendar sala:", error);
    throw error;
  }
}

export async function AgendarSalaFuncao(dadosAgendamento: AgendamentoSalasFuncaoType): Promise<ResponseApiType<ResultadoAgendamentosSalaFuncao>> {
  const url = endpoints.agendarSalaFuncao();
  const response = await authFetch(url, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(dadosAgendamento),
  });
  const responseData: ResponseApiType<ResultadoAgendamentosSalaFuncao> = await response.json();
  return responseData;
}

export async function BuscarAgendamentosSalasFuncionario(input: string): Promise<ResponseApiType<AgendamentoResponse[]>> {
  const url = endpoints.buscarAgendamentosSalasFuncionario(input);
  const response = await authFetch(url, {
    method: "GET",
    headers: {
      "Content-Type": "application/json",
    },
  });
  try {
    if (response.status >= 200 && response.status < 300) {
      const responseData: ResponseApiType<AgendamentoResponse[]> = await response.json();
      return responseData;
    }
    throw new Error(`${response.status}`);
  } catch (error) {
    console.error("Erro ao buscar agendamentos de salas do funcionário:", error);
    throw error;
  }
}

export async function DeletarAgendamentoSala(id: number, email: string): Promise<ResponseApiType<null>> {
  const url = endpoints.deletarAgendamentoSala(id, email);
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
    console.error("Erro ao deletar agendamento de sala:", error);
    throw error;
  }
}

export async function DeletarAgendamentosSalaAdministrador(id: number, admin: string): Promise<ResponseApiType<null>> {
  const url = endpoints.deletarAgendamentoSalaAdministrador(id, admin);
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
    console.error("Erro ao deletar agendamento de sala como administrador:", error);
    throw error;
  }
}

export async function DeletarAgendamentosFuncao(
  emailFuncionario: string,
  agendamentosConflitados: AgendamentoSala[],
): Promise<ResponseApiType<string>> {
  const url = endpoints.deletarAgendamentosFuncao(emailFuncionario);
  const response = await authFetch(url, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(agendamentosConflitados),
  });
  const responseData: ResponseApiType<string> = await response.json();
  return responseData;
}
