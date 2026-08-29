"use client";

import { useUserContext } from "@/context/userContext";
import { useCriarAlerta } from "@/hooks/reactQuery/Alertas/useCriarAlerta";
import { NovoAlerta } from "@/types/alertas/alerta";
import { CloseModal } from "@/types/components/componentes";
import { useCallback, useEffect, useState } from "react";
import { BellRing, FileText, Type, X } from "lucide-react";

export default function CriarAlertaModal({ onClose }: Readonly<CloseModal>) {
  const { email } = useUserContext();
  const criarAlerta = useCriarAlerta();

  const [alerta, setAlerta] = useState<NovoAlerta>({
    titulo: "",
    mensagem: "",
    criadoPor: "",
  });
  const [messageError, setMessageError] = useState<string>("");

  const limparMensagens = useCallback(() => {
    setAlerta({
      titulo: "",
      mensagem: "",
      criadoPor: "",
    });
    setMessageError("");
  }, []);

  const fecharModal = useCallback(() => {
    if (criarAlerta.isPending) return;
    limparMensagens();
    onClose();
  }, [onClose, limparMensagens, criarAlerta.isPending]);

  function verificarCampos(): boolean {
    if (alerta.titulo.trim() === "" || alerta.mensagem.trim() === "") {
      setMessageError("Preencha todos os campos obrigatórios.");
      return false;
    }

    return true;
  }

  async function lidarCriarAlerta() {
    setMessageError("");

    if (!verificarCampos()) return;

    if (!email) {
      setMessageError("Erro ao identificar usuário. Faça login novamente.");
      return;
    }

    const novoAlerta: NovoAlerta = {
      titulo: alerta.titulo,
      mensagem: alerta.mensagem,
      criadoPor: email,
    };

    criarAlerta.mutate(
      {
        alerta: novoAlerta,
      },
      {
        onError: () => {
          setMessageError("Erro ao criar alerta. Tente novamente.");
        },
      },
    );
  }

  useEffect(() => {
    if (criarAlerta.isSuccess) {
      fecharModal();
    }
  }, [criarAlerta.isSuccess, fecharModal]);

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 backdrop-blur-sm p-4">
      <div className="w-full max-w-xl overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-2xl">
        <div className="flex items-start justify-between gap-4 border-b border-slate-100 px-5 py-4 sm:px-6">
          <div className="flex items-center gap-3">
            <div className="flex h-11 w-11 items-center justify-center rounded-xl bg-blue-100 text-blue-600">
              <BellRing size={20} />
            </div>

            <div>
              <h2 className="text-lg font-semibold text-slate-900 sm:text-xl">Novo alerta</h2>
              <p className="text-sm text-slate-500">Crie um comunicado para exibir aos usuários do sistema</p>
            </div>
          </div>

          <button
            title="Fechar"
            type="button"
            onClick={fecharModal}
            disabled={criarAlerta.isPending}
            className="rounded-lg p-2 text-slate-500 transition hover:bg-slate-100 hover:text-slate-700 disabled:cursor-not-allowed disabled:opacity-50"
          >
            <X size={18} />
          </button>
        </div>

        <div className="space-y-4 px-5 py-5 sm:px-6 sm:py-6">
          <div>
            <label className="mb-2 block text-sm font-medium text-slate-700">Título do alerta</label>
            <div className="relative">
              <Type
                size={18}
                className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
              />
              <input
                className="w-full rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100 disabled:cursor-not-allowed disabled:bg-slate-100"
                type="text"
                placeholder="Ex: Manutenção no sistema"
                value={alerta.titulo}
                onChange={(e) => setAlerta({ ...alerta, titulo: e.target.value })}
                disabled={criarAlerta.isPending}
              />
            </div>
          </div>

          <div>
            <label className="mb-2 block text-sm font-medium text-slate-700">Mensagem do alerta</label>
            <div className="relative">
              <FileText
                size={18}
                className="pointer-events-none absolute left-3 top-4 text-slate-400"
              />
              <textarea
                className="min-h-32 w-full resize-none rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100 disabled:cursor-not-allowed disabled:bg-slate-100"
                placeholder="Digite a mensagem que será exibida aos usuários"
                value={alerta.mensagem}
                onChange={(e) => setAlerta({ ...alerta, mensagem: e.target.value })}
                disabled={criarAlerta.isPending}
              />
            </div>
          </div>

          {messageError ? (
            <div className="rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm font-medium text-red-700">{messageError}</div>
          ) : null}
        </div>

        <div className="flex flex-col-reverse gap-3 border-t border-slate-100 px-5 py-4 sm:flex-row sm:justify-end sm:px-6">
          <button
            className="w-full rounded-xl bg-blue-600 px-4 py-2.5 text-sm font-medium text-white transition hover:bg-blue-700 disabled:cursor-not-allowed disabled:opacity-70 sm:w-auto"
            type="button"
            onClick={lidarCriarAlerta}
            disabled={criarAlerta.isPending}
          >
            {criarAlerta.isPending ? "Criando..." : "Criar alerta"}
          </button>
        </div>
      </div>
    </div>
  );
}
