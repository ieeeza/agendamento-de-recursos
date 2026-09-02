import { ResponseApiType } from "@/types/api/response";
import { API_BASE_URL } from "./url";
import { CriarFuncaoType, DadosFuncaoType, FuncaoType } from "@/types/funcoes/funcao";
import { authFetch } from "./authFetchApiCall";

const endpoints = {
  ListarTodasAsFuncoes: () => `${API_BASE_URL}/api/Funcoes`,
  BuscarFuncaoPorNome: (nome: string) => `${API_BASE_URL}/api/Funcoes/${nome}`,
  BuscarDadosFuncao: (funcaoNome: string) => `${API_BASE_URL}/api/Funcoes/dados/${funcaoNome}`,
  criarFuncao: () => `${API_BASE_URL}/api/Funcoes/criar`,
  atualizarFuncao: (nome: string) => `${API_BASE_URL}/api/Funcoes/atualizar/${nome}`,
  deletarFuncao: (id: number) => `${API_BASE_URL}/api/Funcoes/deletar/${id}`,
};

export async function listarTodasAsFuncoes(): Promise<ResponseApiType<FuncaoType[]>> {
  const url = endpoints.ListarTodasAsFuncoes();
  const response = await authFetch(url, {
    method: "GET",
    headers: {
      "Content-Type": "application/json",
    },
  });
  const responseData: ResponseApiType<FuncaoType[]> = await response.json();
  return responseData;
}

export async function buscarFuncaoPorNome(nome: string): Promise<ResponseApiType<FuncaoType>> {
  const url = endpoints.BuscarFuncaoPorNome(nome);
  const response = await authFetch(url, {
    method: "GET",
    headers: {
      "Content-Type": "application/json",
    },
  });
  const responseData: ResponseApiType<FuncaoType> = await response.json();
  return responseData;
}

export async function buscarDadosFuncao(funcaoNome: string): Promise<ResponseApiType<DadosFuncaoType>> {
  const url = endpoints.BuscarDadosFuncao(funcaoNome);
  const response = await authFetch(url, {
    method: "GET",
    headers: {
      "Content-Type": "application/json",
    },
  });
  const responseData: ResponseApiType<DadosFuncaoType> = await response.json();
  return responseData;
}

export async function criarFuncao(funcao: CriarFuncaoType): Promise<ResponseApiType<CriarFuncaoType>> {
  const url = endpoints.criarFuncao();
  const response = await authFetch(url, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(funcao),
  });
  const responseData: ResponseApiType<CriarFuncaoType> = await response.json();
  return responseData;
}

export async function atualizarFuncao(nome: string, funcao: FuncaoType): Promise<ResponseApiType<FuncaoType>> {
  const url = endpoints.atualizarFuncao(nome);
  const response = await authFetch(url, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(funcao),
  });
  const responseData: ResponseApiType<FuncaoType> = await response.json();
  return responseData;
}

export async function deletarFuncao(id: number): Promise<ResponseApiType<void>> {
  const url = endpoints.deletarFuncao(id);
  const response = await authFetch(url, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
  });
  const responseData: ResponseApiType<void> = await response.json();
  return responseData;
}
