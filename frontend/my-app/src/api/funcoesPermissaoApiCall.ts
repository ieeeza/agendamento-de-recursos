import { FuncaoPermissaoSalaType } from "@/types/funcoes/funcaoPermissaoSala";
import { API_BASE_URL } from "./url";
import { ResponseApiType } from "@/types/api/response";
import { authFetch } from "./authFetchApiCall";

const endpoints = {
  criarPermissao: () => `${API_BASE_URL}/api/FuncionarioFuncaoSalaPermissao/criar`,
  buscarPermissoesFuncionario: (funcaoId: string) => `${API_BASE_URL}/api/FuncionarioFuncaoSalaPermissao/${funcaoId}`,
};

export async function criarPermissao(criarPermissaoData: FuncaoPermissaoSalaType): Promise<ResponseApiType<FuncaoPermissaoSalaType>> { 
  const url = endpoints.criarPermissao();
  const response = await authFetch(url, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(criarPermissaoData),
  });
  const responseData: ResponseApiType<FuncaoPermissaoSalaType> = await response.json();
  return responseData;
}

export async function buscarPermissoesFuncionario(funcaoId: string): Promise<ResponseApiType<FuncaoPermissaoSalaType[]>> {
  const url = endpoints.buscarPermissoesFuncionario(funcaoId);
  const response = await authFetch(url, {
    method: "GET",
    headers: {
      "Content-Type": "application/json",
    },
  });
  const responseData: ResponseApiType<FuncaoPermissaoSalaType[]> = await response.json();
  return responseData;
}