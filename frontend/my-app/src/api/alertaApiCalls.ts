import { Alerta, NovoAlerta } from "@/types/alertas/alerta";
import { ResponseApiType } from "@/types/api/response";
import { API_BASE_URL } from "./url";
import { authFetch } from "./authFetchApiCall";

const endpoints = {
  alerta: () => `${API_BASE_URL}/api/Alerta/buscar`,
  criarAlerta: () => `${API_BASE_URL}/api/Alerta/criar`,
  deletarAlerta: (email: string, id: number) => `${API_BASE_URL}/api/Alerta/deletar/${email}/${id}`,
};

export async function BuscarAlertas(): Promise<Alerta[]> {
  const url = endpoints.alerta();
  const response = await fetch(url, {
    method: "GET",
    headers: {
      "Content-Type": "application/json",
    },
  });
  try {
    if (response.status >= 200 && response.status < 300) {
      const responseData: ResponseApiType<Alerta[]> = await response.json();
      return responseData.dados ?? [];
    }
    throw new Error(`Erro na requisição: ${response.status} - ${response.statusText}`);
  } catch (error) {
    console.error("Erro ao buscar alertas:", error);
    throw error;
  }
}

export async function CriarAlerta(alerta: NovoAlerta): Promise<ResponseApiType<Alerta>> {
  const url = endpoints.criarAlerta();
  const response = await authFetch(url, {
    method: "POST",
    headers: {
      "Content-Type": "application/json"
    },
    body: JSON.stringify(alerta),
  });
  try {
    if (response.status >= 200 && response.status < 300) {
      const responseData: ResponseApiType<Alerta> = await response.json();
      return responseData;
    }
    throw new Error(`Erro na requisição: ${response.status} - ${response.statusText}`);
  } catch (error) {
    console.error("Erro ao criar alerta:", error);
    throw error;
  }
}

export async function DeletarAlerta(email: string, id: number): Promise<ResponseApiType<null>> {
  const url = endpoints.deletarAlerta(email, id);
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
    console.error("Erro ao deletar alerta:", error);
    throw error;
  }
}

