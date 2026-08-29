import { ResponseApiType } from "@/types/api/response";
import { API_BASE_URL } from "./url";
import { AdicionarFuncioarioFuncaoType, FuncionarioFuncoesType } from "@/types/funcionarios/funcionarioFuncoes";
import { authFetch } from "./authFetchApiCall";

const endpoints = {
  listarTodosOsFuncionariosComFuncoes: () => `${API_BASE_URL}/api/FuncionarioFuncoes`,
  buscarFuncaoFuncionario: (funcionarioEmail: string) => `${API_BASE_URL}/api/FuncionarioFuncoes/${funcionarioEmail}`,
  listarTodosOsFuncionariosPelaFuncao: (funcaoNome: string) => `${API_BASE_URL}/api/FuncionarioFuncoes/funcoes/${funcaoNome}`,
  adicionarFuncaoAoFuncionario: () => `${API_BASE_URL}/api/FuncionarioFuncoes/adicionar`,
  removerFuncaoDoFuncionario: (funcionarioEmail: string, funcaoNome: string) =>
    `${API_BASE_URL}/api/FuncionarioFuncoes/remover?funcionarioEmail=${funcionarioEmail}&funcaoId=${funcaoNome}`,
};

export async function listarTodosOsFuncionariosComFuncoes(): Promise<ResponseApiType<FuncionarioFuncoesType[]>> {
  const url = endpoints.listarTodosOsFuncionariosComFuncoes();
  
  const response = await authFetch(url, {
    method: "GET",
    headers: {
      "Content-Type": "application/json",
    },
  });

  const responseData: ResponseApiType<FuncionarioFuncoesType[]> = await response.json();
  return responseData;
}

export async function listarTodosOsFuncionariosPelaFuncao(
  funcaoNome: string,
): Promise<ResponseApiType<FuncionarioFuncoesType[]>> {
  const url = endpoints.listarTodosOsFuncionariosPelaFuncao(funcaoNome);

  const response = await authFetch(url, {
    method: "GET",
    headers: {
      "Content-Type": "application/json",
    },
  });
  
  const responseData: ResponseApiType<FuncionarioFuncoesType[]> = await response.json();
  return responseData;
}

export async function buscarFuncaoFuncionario(funcionarioEmail: string): Promise<ResponseApiType<FuncionarioFuncoesType[]>> {
  const url = endpoints.buscarFuncaoFuncionario(funcionarioEmail);
  const response = await authFetch(url, {
    method: "GET",
    headers: {
      "Content-Type": "application/json",
    },
  });
  const responseData: ResponseApiType<FuncionarioFuncoesType[]> = await response.json();
  return responseData;
}

export async function adicionarFuncaoAoFuncionario(
  dados: AdicionarFuncioarioFuncaoType,
): Promise<ResponseApiType<FuncionarioFuncoesType>> {
  const url = endpoints.adicionarFuncaoAoFuncionario();
  const response = await authFetch(url, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(dados),
  });
  const responseData: ResponseApiType<FuncionarioFuncoesType> = await response.json();
  return responseData;
}

export async function removerFuncaoDoFuncionario(
  funcionarioEmail: string,
  funcaoNome: string,
): Promise<ResponseApiType<void>> {
  const url = endpoints.removerFuncaoDoFuncionario(funcionarioEmail, funcaoNome);
  const response = await authFetch(url, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
  });
  const responseData: ResponseApiType<void> = await response.json();
  return responseData;
}
