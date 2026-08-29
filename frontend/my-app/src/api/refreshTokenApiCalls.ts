import { API_BASE_URL } from "./url";

const endpoints = {
  refreshToken: `${API_BASE_URL}/api/RefreshToken/refresh`,
  logout: `${API_BASE_URL}/api/RefreshToken/logout`,
};

function limparDadosLocaisAutenticacao() {
  localStorage.removeItem("token");
  localStorage.removeItem("accessToken");
  localStorage.removeItem("refreshToken");
  localStorage.removeItem("expiresIn");
  localStorage.removeItem("userId");
  localStorage.removeItem("userName");
  localStorage.removeItem("userAdm");
  localStorage.removeItem("email");
}

export async function refreshToken(): Promise<boolean> {
  try {
    const response = await fetch(endpoints.refreshToken, {
      method: "POST",
      credentials: "include",
    });

    return response.ok;
  } catch (error) {
    console.error("Erro ao renovar token:", error);
    return false;
  }
}

export async function logout(): Promise<void> {
  try {
    await fetch(endpoints.logout, {
      method: "POST",
      credentials: "include",
    });
  } catch (error) {
    console.error("Erro ao encerrar sessão:", error);
  } finally {
    limparDadosLocaisAutenticacao();
  }
}
