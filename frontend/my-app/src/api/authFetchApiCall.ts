import { refreshToken } from "./refreshTokenApiCalls";
import { toast } from "react-toastify";

let refreshInFlight: Promise<boolean> | null = null;

function refreshOnce(): Promise<boolean> {
  if (!refreshInFlight) {
    refreshInFlight = refreshToken().finally(() => {
      refreshInFlight = null;
    });
  }

  return refreshInFlight;
}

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

  const refreshSuccess = await refreshOnce();

  if (!refreshSuccess) {
    toast.error("Sessão expirada. Redirecionando para a página de login.");
    globalThis.location.href = "/";
    throw new Error("Sessão expirada.");
  }

  return fetch(input, createRequestInit(init));
}
