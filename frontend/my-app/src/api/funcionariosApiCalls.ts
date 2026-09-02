import { ResponseApiType } from "@/types/api/response";
import { FuncionarioAtualizando, FuncionarioReturn, UsuarioTypeResponse } from "@/types/usuarios/usuario";
import { API_BASE_URL } from "./url";
import { authFetch } from "./authFetchApiCall";

const endpoints = {
  login: () => `${API_BASE_URL}/api/Funcionario/login`,
  sessaoAtual: () => `${API_BASE_URL}/api/Funcionario/session`,
  funcionarioCadastrar: () => `${API_BASE_URL}/api/Funcionario/cadastrar`,
  funcionarioEditar: (email: string) => `${API_BASE_URL}/api/Funcionario/atualizar/funcionario/${email}`,
  funcionarioBuscar: (email: string, admin: string) => `${API_BASE_URL}/api/Funcionario/email?email=${email}&admin=${admin}`,
  funcionarioResetSenha: () => `${API_BASE_URL}/api/Funcionario/password/reset`,
  funcionarioEnviarToken: (email: string) => `${API_BASE_URL}/api/Funcionario/password/tokenSend/${email}`,
  funcionarioVerificarIntegridadeToken: (email: string, token6: string) =>
    `${API_BASE_URL}/api/Funcionario/verificar-integridade/${email}/${token6}`,
  funcionarioReenviarToken: () => `${API_BASE_URL}/api/Funcionario/verificar-integridade/reenviar`,
};

export async function login(
  email: string,
  senha: string,
  manterConectado: boolean,
): Promise<ResponseApiType<UsuarioTypeResponse>> {
  const url = endpoints.login();
  const response = await fetch(url, {
    method: "POST",
    credentials: "include",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify({ name: email, password: senha, manterConectado }),
  });

  const responseData: ResponseApiType<UsuarioTypeResponse> = await response.json();
  return responseData;
}

export async function buscarSessaoAtual(): Promise<ResponseApiType<UsuarioTypeResponse> | null> {
  const url = endpoints.sessaoAtual();
  const response = await fetch(url, {
    method: "GET",
    credentials: "include",
    headers: {
      "Content-Type": "application/json",
    },
  });

  if (!response.ok) {
    return null;
  }

  const responseData: ResponseApiType<UsuarioTypeResponse> = await response.json();
  return responseData;
}

export async function cadastrarFuncionario(email: string, senha: string): Promise<ResponseApiType<null>> {
  const url = endpoints.funcionarioCadastrar();
  const response = await fetch(url, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify({ email: email, password: senha, adm: false }),
  });

  const responseData: ResponseApiType<null> = await response.json();
  return responseData;
}

export async function verificarTokenFuncionario(email: string, token6: string): Promise<ResponseApiType<UsuarioTypeResponse>> {
  const url = endpoints.funcionarioVerificarIntegridadeToken(email, token6);
  const response = await fetch(url, {
    method: "GET",
    credentials: "include",
    headers: {
      "Content-Type": "application/json",
    },
  });
  const responseData: ResponseApiType<UsuarioTypeResponse> = await response.json();
  return responseData;
}

export async function reenviarTokenFuncionario(email: string): Promise<ResponseApiType<null>> {
  const url = endpoints.funcionarioReenviarToken();
  const response = await fetch(url, {
    method: "POST",
    credentials: "include",
    headers: {
      "Content-Type": "application/json",
    },
    body: `"${email}"`,
  });
  const responseData: ResponseApiType<null> = await response.json();
  return responseData;
}

export async function AtualizarFuncionario(
  funcionarioAtualizado: FuncionarioAtualizando,
  email: string,
): Promise<ResponseApiType<null>> {
  const url = endpoints.funcionarioEditar(email);
  const response = await authFetch(url, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(funcionarioAtualizado),
  });
  try {
    if (response.status >= 200 && response.status < 300) {
      const responseData: ResponseApiType<null> = await response.json();
      return responseData;
    }
    throw new Error(`Erro na requisição`);
  } catch (error) {
    console.error("Erro ao atualizar funcionário:", error);
    throw error;
  }
}

export async function BuscarFuncionario(email: string, admin: string): Promise<ResponseApiType<FuncionarioReturn>> {
  const url = endpoints.funcionarioBuscar(email, admin);
  const response = await authFetch(url, {
    method: "GET",
    headers: {
      "Content-Type": "application/json",
    },
  });
  try {
    if (response.status >= 200 && response.status < 300) {
      const responseData: ResponseApiType<FuncionarioReturn> = await response.json();
      return responseData;
    }
    throw new Error(`Erro na requisição: ${response.status} - ${response.statusText}`);
  } catch (error) {
    console.error("Erro ao buscar funcionário:", error);
    throw error;
  }
}

export async function ResetarSenhaUsuario(email: string, novaSenha: string, tokenServer: string): Promise<ResponseApiType<string>> {
  const url = endpoints.funcionarioResetSenha();
  const response = await fetch(url, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify({ Name: email, Token: tokenServer, Password: novaSenha }),
  });
  try {
    if (response.status >= 200 && response.status < 300) {
      const responseData: ResponseApiType<string> = await response.json();
      return responseData;
    }
    throw new Error(`Erro na requisição: ${response.status} - ${response.statusText}`);
  } catch (error) {
    console.error("Erro ao resetar senha:", error);
    throw error;
  }
}

export async function EnviarToken(email: string): Promise<ResponseApiType<null>> {
  const url = endpoints.funcionarioEnviarToken(email);
  const response = await fetch(url, {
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
    console.error("Erro ao enviar token:", error);
    throw error;
  }
}
