import { API_BASE_URL } from "./url";
import { authFetch } from "./authFetchApiCall";
import { ResponseApiType } from "@/types/api/response";
import { AgendamentoDesejosSalas } from "@/types/agendamentos/desejosSalas";

export const endpoints = {
  criarDesejoAgendamento: () => `${API_BASE_URL}/api/AgendamentosSalaDesejado`,
};

export async function CriarDesejoAgendamento(agendamento: AgendamentoDesejosSalas): Promise<ResponseApiType<null>> {
  const url = endpoints.criarDesejoAgendamento();
  const response = await authFetch(url, {
    method: "POST",
    headers: {
      "Content-Type": "application/json"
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
    console.error("Erro ao cadastrar desejo de agendamento de sala:", error);
    throw error;
  }
}
