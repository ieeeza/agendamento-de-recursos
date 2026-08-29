import { ResponseApiType } from "@/types/api/response";
import {
  AgendamentoDispositivoDiverso,
  AgendamentoDispositivoDiversoResponse,
  DispositivoDiverso,
  DispositivoDiversoRequest,
} from "@/types/dispositivosDiversos/dispositivoDiverso";
import { API_BASE_URL } from "./url";
import { authFetch } from "./authFetchApiCall";

const endpoints = {
  dispositivos: () => `${API_BASE_URL}/api/DispositivosDiversos`,
  dispositivosDisponiveis: (data: string, inicio: string, fim: string) =>
    `${API_BASE_URL}/api/DispositivosDiversos/disponivel?data=${data}&horarioInicio=${inicio}&horarioFim=${fim}`,
  cadastrarDispositivo: () => `${API_BASE_URL}/api/DispositivosDiversos/create`,
  atualizarDispositivo: (id: number) => `${API_BASE_URL}/api/DispositivosDiversos/update/${id}`,
  deletarDispositivo: (id: number) => `${API_BASE_URL}/api/DispositivosDiversos/delete?id=${id}`,

  agendarDispositivos: () => `${API_BASE_URL}/api/CriarAgendamentosDispositivosDiversos/agendar`,
  agendamentosData: (data: string) => `${API_BASE_URL}/api/AgendamentosDispositivosDiversos/ativos/${data}`,
  buscarAgendamentosAtivos: (input: string) => `${API_BASE_URL}/api/AgendamentosDispositivosDiversos/funcionario/ativos/${input}`,
  deletarAgendamento: (id: number, email: string) => `${API_BASE_URL}/api/AgendamentosDispositivosDiversos/deletar/${email}/${id}`,
  deletarAgendamentoAdministrador: (id: number, admin: string) =>
    `${API_BASE_URL}/api/AgendamentosDispositivosDiversos/deletar/${id}?admin=${admin}`,
};

async function parseResponse<T>(response: Response, erro: string): Promise<ResponseApiType<T>> {
  try {
    if (response.status >= 200 && response.status < 300) {
      const responseData: ResponseApiType<T> = await response.json();
      return responseData;
    }

    throw new Error(`Erro na requisição: ${response.status} - ${response.statusText}`);
  } catch (error) {
    console.error(erro, error);
    throw error;
  }
}

export async function BuscarDispositivosDiversos(): Promise<ResponseApiType<DispositivoDiverso[]>> {
  const response = await authFetch(endpoints.dispositivos(), {
    method: "GET",
    headers: { "Content-Type": "application/json" },
  });

  return parseResponse<DispositivoDiverso[]>(response, "Erro ao buscar dispositivos diversos:");
}

export async function BuscarDispositivosDiversosDisponiveis(
  data: string,
  inicio: string,
  fim: string,
): Promise<ResponseApiType<DispositivoDiverso[]>> {
  const response = await authFetch(endpoints.dispositivosDisponiveis(data, inicio, fim), {
    method: "GET",
    headers: { "Content-Type": "application/json" },
  });

  return parseResponse<DispositivoDiverso[]>(response, "Erro ao buscar dispositivos diversos disponíveis:");
}

export async function CadastrarDispositivoDiverso(dispositivo: DispositivoDiversoRequest): Promise<ResponseApiType<DispositivoDiverso>> {
  const response = await authFetch(endpoints.cadastrarDispositivo(), {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(dispositivo),
  });

  return parseResponse<DispositivoDiverso>(response, "Erro ao cadastrar dispositivo diverso:");
}

export async function AtualizarDispositivoDiverso(
  id: number,
  dispositivo: DispositivoDiversoRequest,
): Promise<ResponseApiType<DispositivoDiverso>> {
  const response = await authFetch(endpoints.atualizarDispositivo(id), {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(dispositivo),
  });

  return parseResponse<DispositivoDiverso>(response, "Erro ao atualizar dispositivo diverso:");
}

export async function DeletarDispositivoDiverso(id: number): Promise<ResponseApiType<boolean>> {
  const response = await authFetch(endpoints.deletarDispositivo(id), {
    method: "POST",
    headers: { "Content-Type": "application/json" },
  });

  return parseResponse<boolean>(response, "Erro ao deletar dispositivo diverso:");
}

export async function AgendarDispositivosDiversos(
  agendamentos: AgendamentoDispositivoDiverso[],
): Promise<ResponseApiType<AgendamentoDispositivoDiversoResponse[]>> {
  const response = await authFetch(endpoints.agendarDispositivos(), {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(agendamentos),
  });

  return parseResponse<AgendamentoDispositivoDiversoResponse[]>(response, "Erro ao agendar dispositivos diversos:");
}

export async function BuscarAgendamentosDispositivosDiversosData(
  data: string,
): Promise<ResponseApiType<AgendamentoDispositivoDiversoResponse[]>> {
  const response = await authFetch(endpoints.agendamentosData(data), {
    method: "GET",
    headers: { "Content-Type": "application/json" },
  });

  return parseResponse<AgendamentoDispositivoDiversoResponse[]>(response, "Erro ao buscar agendamentos de dispositivos diversos:");
}

export async function BuscarAgendamentosDispositivosDiversosAtivos(
  input: string,
): Promise<ResponseApiType<AgendamentoDispositivoDiversoResponse[]>> {
  const response = await authFetch(endpoints.buscarAgendamentosAtivos(input), {
    method: "GET",
    headers: { "Content-Type": "application/json" },
  });

  return parseResponse<AgendamentoDispositivoDiversoResponse[]>(response, "Erro ao buscar agendamentos de dispositivos diversos:");
}

export async function DeletarAgendamentoDispositivoDiverso(id: number, email: string): Promise<ResponseApiType<null>> {
  const response = await authFetch(endpoints.deletarAgendamento(id, email), {
    method: "POST",
    headers: { "Content-Type": "application/json" },
  });

  return parseResponse<null>(response, "Erro ao deletar agendamento de dispositivo diverso:");
}

export async function DeletarAgendamentoDispositivoDiversoAdministrador(
  id: number,
  admin: string,
): Promise<ResponseApiType<null>> {
  const response = await authFetch(endpoints.deletarAgendamentoAdministrador(id, admin), {
    method: "POST",
    headers: { "Content-Type": "application/json" },
  });

  return parseResponse<null>(response, "Erro ao deletar agendamento de dispositivo diverso como administrador:");
}
