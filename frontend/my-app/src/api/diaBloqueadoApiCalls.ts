import { ResponseApiType } from "@/types/api/response";
import { DiaBloqueado, NovoDiaBloqueado } from "@/types/bloqueios/diaBloqueado";
import { API_BASE_URL } from "./url";
import { authFetch } from "./authFetchApiCall";

const endpoints = {
  diaBloqueado: () => `${API_BASE_URL}/api/DiaBloqueado`,
  cadastrarDiaBloqueado: () => `${API_BASE_URL}/api/DiaBloqueado`,
  deletarDiaBloqueado: (email: string, id: string) => `${API_BASE_URL}/api/DiaBloqueado/deletar/${email}/${id}`,
  inativarDiaBloqueado: (email: string, id: string) => `${API_BASE_URL}/api/DiaBloqueado/inativar/${email}/${id}`,
};

export async function BuscarDiasBloqueados(): Promise<ResponseApiType<DiaBloqueado[]>> {
  const url = endpoints.diaBloqueado();
  const response = await authFetch(url, {
    method: "GET",
    headers: {
      "Content-Type": "application/json"
    },
  });
  try {
    if (response.status >= 200 && response.status < 300) {
      const responseData: ResponseApiType<DiaBloqueado[]> = await response.json();
      return responseData;
    }
    throw new Error(`Erro na requisição: ${response.status} - ${response.statusText}`);
  } catch (error) {
    console.error("Erro ao buscar dias bloqueados:", error);
    throw error;
  }
}

export async function CadastrarDiaBloqueado(diaBloqueado: NovoDiaBloqueado): Promise<ResponseApiType<null>> {
  const url = endpoints.cadastrarDiaBloqueado();
  const response = await authFetch(url, {
    method: "POST",
    headers: {
      "Content-Type": "application/json"
    },
    body: JSON.stringify(diaBloqueado),
  });
  try {
    if (response.status >= 200 && response.status < 300) {
      const responseData: ResponseApiType<null> = await response.json();
      return responseData;
    }
    throw new Error(`Erro na requisição: ${response.status} - ${response.statusText}`);
  } catch (error) {
    console.error("Erro ao cadastrar dia bloqueado:", error);
    throw error;
  }
}

export async function DeletarDiaBloqueado(email: string, id: string): Promise<ResponseApiType<null>> {
  const url = endpoints.deletarDiaBloqueado(email, id);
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
    console.error("Erro ao deletar dia bloqueado:", error);
    throw error;
  }
}

export async function InativarDiaBloqueado(email: string, id: string): Promise<ResponseApiType<null>> {
  const url = endpoints.inativarDiaBloqueado(email, id);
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
    console.error("Erro ao inativar dia bloqueado:", error);
    throw error;
  }
}
