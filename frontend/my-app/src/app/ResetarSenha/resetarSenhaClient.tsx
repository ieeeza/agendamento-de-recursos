"use client";

import AppLoader from "@/components/images/logo";
import { useResetarSenhaUsuario } from "@/hooks/reactQuery/Funcionarios/useResetarSenhaUsuario";
import { useSearchParams, useRouter } from "next/navigation";
import { useEffect, useState } from "react";

export default function ResetarSenhaClient() {
  const router = useRouter();
  const searchParams = useSearchParams();

  const [resetCredentials] = useState(() => ({
    email: searchParams.get("email"),
    token: searchParams.get("token"),
  }));
  const { email, token } = resetCredentials;
  const resetarSenhaUsuario = useResetarSenhaUsuario();

  const [senha1, setSenha1] = useState("");
  const [senha2, setSenha2] = useState("");
  const [apiResponse, setApiResponse] = useState<string>("");
  const [loading, setLoading] = useState<boolean>(false);

  useEffect(() => {
    if (email || token) {
      globalThis.history.replaceState(null, "", globalThis.location.pathname);
    }
  }, [email, token]);

  function validarFormulario(): boolean {
    if (senha1 === "" || senha2 === "") {
      setApiResponse("Preencha todos os campos");
      return false;
    } else if (senha1.length < 8) {
      setApiResponse("A senha deve ter no mínimo 8 caracteres");
      return false;
    } else if (senha1 !== senha2) {
      setApiResponse("As senhas não coincidem");
      return false;
    }
    return true;
  }

  async function lidarResetarSenha(): Promise<void> {
    if (!email || !token) {
      setApiResponse("Link inválido ou expirado.");
      return;
    }

    if (!validarFormulario()) {
      setApiResponse("As senhas devem coincidir e ter no mínimo 8 caracteres");
      return;
    }

    setLoading(true);

    try {
      const response = await resetarSenhaUsuario.mutateAsync({ email, novaSenha: senha1, token });
      if (response.sucesso) {
        setApiResponse("Senha resetada com sucesso! Você já pode fechar esta aba.");
      } else {
        setApiResponse(response.mensagem || "Erro ao resetar senha. Tente novamente.");
      }
    } catch (error) {
      setApiResponse("Erro ao resetar senha. Tente novamente.");
      console.error("Erro ao resetar senha:", error);
    } finally {
      setLoading(false);
    }
  }

  function limparMensagens() {
    setApiResponse("");
  }

  return (
    <div className="relative min-h-screen flex items-center justify-center bg-linear-to-br from-white via-gray-50 to-gray-100 p-6">
      <div className="w-full max-w-md bg-white/80 backdrop-blur-lg rounded-2xl shadow-xl p-8 flex flex-col gap-6 transition-all">
        <h1 className="text-2xl font-bold text-gray-800 text-center">🔒 Nova Senha</h1>

        <div className="flex flex-col gap-4 w-full">
          <div className="flex flex-col gap-2">
            <p className="font-semibold text-gray-700">Nova senha:</p>
            <input
              type="password"
              value={senha1}
              onChange={(e) => setSenha1(e.target.value)}
              onFocus={limparMensagens}
              placeholder="Digite sua nova senha"
              className="w-full px-4 py-3 rounded-lg bg-gray-100 text-gray-800 placeholder-gray-500 focus:outline-none focus:ring-2 focus:ring-indigo-400"
            />
          </div>

          <div className="flex flex-col gap-2">
            <p className="font-semibold text-gray-700">Confirme a senha:</p>
            <input
              type="password"
              value={senha2}
              onChange={(e) => setSenha2(e.target.value)}
              onFocus={limparMensagens}
              placeholder="Confirme sua nova senha"
              className="w-full px-4 py-3 rounded-lg bg-gray-100 text-gray-800 placeholder-gray-500 focus:outline-none focus:ring-2 focus:ring-indigo-400"
            />
          </div>

          {apiResponse ? (
            <p className={`text-center font-semibold text-sm ${apiResponse.includes("sucesso") ? "text-green-600" : "text-red-600"}`}>
              {apiResponse}
            </p>
          ) : null}

          <button
            type="button"
            onClick={lidarResetarSenha}
            disabled={loading}
            className="w-full py-3 bg-linear-to-r from-green-500 to-green-700 text-white font-semibold rounded-lg shadow-md hover:opacity-90 transition-all"
          >
            Resetar senha
          </button>
          <button
            type="button"
            onClick={() => router.push("/")}
            className="w-full py-3 bg-linear-to-r from-blue-500 to-blue-700 text-white font-semibold rounded-lg shadow-md hover:opacity-90 transition-all"
          >
            Ir para login
          </button>
        </div>
      </div>

      {loading && <AppLoader />}
    </div>
  );
}
