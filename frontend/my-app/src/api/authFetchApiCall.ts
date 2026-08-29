import { refreshToken } from "./refreshTokenApiCalls";
import { toast } from "react-toastify";

function createRequestInit(init: RequestInit): RequestInit {
  return {
    ...init,
    credentials: "include",
    headers: new Headers(init.headers),
  };
}

export async function authFetch(input: RequestInfo | URL, init: RequestInit = {}): Promise<Response> {
  const response = await fetch(input, createRequestInit(init));

  if (response.status !== 401) {
    return response;
  }

  const refreshSuccess = await refreshToken();

  if (!refreshSuccess) {
    toast.error("Sessão expirada. Redirecionando para a página de login.");
    globalThis.location.href = "/";
    throw new Error("Sessão expirada.");
  }

  return fetch(input, createRequestInit(init));
}
