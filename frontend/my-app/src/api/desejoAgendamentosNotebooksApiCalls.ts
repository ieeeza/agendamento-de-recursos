import { API_BASE_URL } from "./url";
import { ResponseApiType } from "@/types/api/response";
import { AgendamentoDesejosNotebooksType } from "@/types/agendamentos/desejosNotebooks";
import { authFetch } from "./authFetchApiCall";

const endpoints = {
  criarDesejoAgendamentoNotebook: () => `${API_BASE_URL}/api/AgendamentosNotebooksDesejado/agendar`,
};

export async function CriarDesejoAgendamentoNotebook(
  agendamento: AgendamentoDesejosNotebooksType[]
): Promise<ResponseApiType<null>> {
  const url = endpoints.criarDesejoAgendamentoNotebook();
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

    const responseData: ResponseApiType<null> = await response.json();
    throw new Error(`${responseData.mensagem}`);
  } catch (error) {
    console.error("Erro ao cadastrar desejo de agendamento de sala:", error);
    throw error;
  }
}
