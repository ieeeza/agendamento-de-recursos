"use client";

import { CloseModal } from "@/types/components/componentes";
import { ResponseApiType } from "@/types/api/response";
import { useState } from "react";
import { KeyRound, Mail, X } from "lucide-react";
import AppLoader from "../images/logo";
import { useEnviarTokenResetSenha } from "@/hooks/reactQuery/Funcionarios/useEnviarTokenResetSenha";
import { toast } from "react-toastify";
import { EMAIL_PLACEHOLDER } from "@/config/app";

export default function ModalResetSenha({ onClose }: Readonly<CloseModal>) {
  const enviarTokenResetSenha = useEnviarTokenResetSenha();

  const [email, setEmail] = useState<string>("");
  const [loading, setLoading] = useState<boolean>(false);

  async function lidarEnviarToken() {
    if (!email.trim()) {
      toast.warn("Digite um e-mail para continuar.");
      return;
    }

    setLoading(true);

    try {
      const response: ResponseApiType<null> = await enviarTokenResetSenha.mutateAsync({ email });

      if (response.sucesso) {
        toast.success("Link de redefinição enviado com sucesso! Verifique seu e-mail.");
        onClose();
      } else {
        toast.error(response.mensagem || "Erro ao enviar link de redefinição.");
      }
    } finally {
      setLoading(false);
    }
  }

  function fecharModal() {
    if (loading) return;
    onClose();
  }

  return (
    <>
      <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/45 backdrop-blur-sm px-4 py-6">
        <div className="w-full max-w-md overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-2xl">
          <div className="flex items-start justify-between gap-4 border-b border-slate-100 px-5 py-4 sm:px-6">
            <div className="flex items-center gap-3">
              <div className="flex h-11 w-11 items-center justify-center rounded-xl bg-blue-100 text-blue-600">
                <KeyRound size={20} />
              </div>

              <div>
                <h2 className="text-lg font-semibold text-slate-900 sm:text-xl">Redefinir senha</h2>
                <p className="text-sm text-slate-500">Informe o e-mail para receber o link de redefinição</p>
              </div>
            </div>

            <button
              title="Fechar"
              type="button"
              onClick={fecharModal}
              disabled={loading}
              className="rounded-lg p-2 text-slate-500 transition hover:bg-slate-100 hover:text-slate-700 disabled:cursor-not-allowed disabled:opacity-50"
            >
              <X size={18} />
            </button>
          </div>

          <div className="px-5 py-5 sm:px-6 sm:py-6">
            <p className="mb-2 block text-sm font-medium text-slate-700">E-mail do funcionário</p>

            <div className="relative">
              <Mail
                size={18}
                className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
              />
              <input
                type="email"
                placeholder={EMAIL_PLACEHOLDER}
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                disabled={loading}
                className="w-full rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100 disabled:cursor-not-allowed disabled:bg-slate-100"
              />
            </div>

            <div className="mt-5 flex flex-col-reverse gap-3 sm:flex-row sm:justify-end">
              <button
                type="button"
                onClick={fecharModal}
                disabled={loading}
                className="w-full rounded-xl border border-slate-300 px-4 py-2.5 text-sm font-medium text-slate-700 transition hover:bg-slate-50 disabled:cursor-not-allowed disabled:opacity-50 sm:w-auto"
              >
                Cancelar
              </button>

              <button
                type="button"
                onClick={lidarEnviarToken}
                disabled={loading}
                className="w-full rounded-xl bg-blue-600 px-4 py-2.5 text-sm font-medium text-white transition hover:bg-blue-700 disabled:cursor-not-allowed disabled:opacity-70 sm:w-auto"
              >
                {loading ? "Enviando..." : "Enviar link"}
              </button>
            </div>
          </div>
        </div>
      </div>

      {loading && <AppLoader />}
    </>
  );
}
