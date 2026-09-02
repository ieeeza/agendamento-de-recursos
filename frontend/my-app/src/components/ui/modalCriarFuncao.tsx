import { useState } from "react";
import { FileText, Layers, ShieldCheck, X } from "lucide-react";
import { CriarFuncaoType, ModuloFuncao, NivelFuncao } from "@/types/funcoes/funcao";
import { ModalOpen } from "@/types/components/componentes";
import { useCriarFuncao } from "@/hooks/reactQuery/Funcoes/criarFuncao";

export default function CriarFuncaoModal({ open, onClose }: Readonly<ModalOpen>) {
  const [messageError, setMessageError] = useState<string>("");
  const [messageSucesso, setMessageSucesso] = useState<string>("");
  const [loading, setLoading] = useState<boolean>(false);
  const [novaFuncao, setNovaFuncao] = useState<CriarFuncaoType>({
    nome: "",
    descricao: "",
    nivel: "Normal",
    modulo: "Normal",
  });

  const criarFuncao = useCriarFuncao();

  if (!open) return null;

  async function lidarCriarFuncao() {
    setLoading(true);
    setMessageError("");
    setMessageSucesso("");

    if (!novaFuncao.nome || !novaFuncao.descricao || !novaFuncao.modulo) {
      setMessageError("Preencha todos os campos para criar a função");
      setLoading(false);
      return;
    }

    try {
      const response = await criarFuncao.mutateAsync({ funcao: novaFuncao });
      if (response.sucesso) {
        setMessageSucesso(response.mensagem);
        setNovaFuncao({ nome: "", descricao: "", nivel: "Normal", modulo: "Normal" });
      } else {
        setMessageError(response.mensagem);
      }
    } catch (error) {
      setMessageError(error instanceof Error ? error.message : "Erro ao criar função");
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-4 backdrop-blur-sm">
      <div className="w-full max-w-xl overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-2xl">
        <div className="flex items-start justify-between gap-4 border-b border-slate-100 px-5 py-4 sm:px-6">
          <div className="flex items-center gap-3">
            <div className="flex h-11 w-11 items-center justify-center rounded-xl bg-blue-100 text-blue-600">
              <ShieldCheck size={20} />
            </div>

            <div>
              <h2 className="text-lg font-semibold text-slate-900 sm:text-xl">Nova função</h2>
              <p className="text-sm text-slate-500">Cadastre uma nova função de acesso no sistema</p>
            </div>
          </div>

          <button
            title="Fechar"
            type="button"
            onClick={onClose}
            disabled={loading}
            className="rounded-lg p-2 text-slate-500 transition hover:bg-slate-100 hover:text-slate-700 disabled:cursor-not-allowed disabled:opacity-50"
          >
            <X size={18} />
          </button>
        </div>

        <div className="space-y-4 px-5 py-5 sm:px-6 sm:py-6">
          <div>
            <p className="mb-2 block text-sm font-medium text-slate-700">Nome da função</p>

            <div className="relative">
              <ShieldCheck
                size={18}
                className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
              />

              <input
                className="w-full rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100 disabled:cursor-not-allowed disabled:bg-slate-100"
                type="text"
                placeholder="Ex: Informática"
                value={novaFuncao.nome}
                onChange={(e) =>
                  setNovaFuncao({
                    ...novaFuncao,
                    nome: e.target.value,
                  })
                }
                disabled={loading}
              />
            </div>
          </div>

          <div>
            <p className="mb-2 block text-sm font-medium text-slate-700">Descrição da função</p>

            <div className="relative">
              <FileText
                size={18}
                className="pointer-events-none absolute left-3 top-4 text-slate-400"
              />

              <textarea
                className="min-h-28 w-full resize-none rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100 disabled:cursor-not-allowed disabled:bg-slate-100"
                placeholder="Digite uma descrição para essa função"
                value={novaFuncao.descricao}
                onChange={(e) =>
                  setNovaFuncao({
                    ...novaFuncao,
                    descricao: e.target.value,
                  })
                }
                disabled={loading}
              />
            </div>
          </div>

          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
            <div>
              <p className="mb-2 block text-sm font-medium text-slate-700">Módulo</p>

              <div className="relative">
                <Layers
                  size={18}
                  className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
                />

                <select
                  title="Nova função"
                  className="w-full appearance-none rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100 disabled:cursor-not-allowed disabled:bg-slate-100"
                  value={novaFuncao.modulo}
                  onChange={(e) =>
                    setNovaFuncao({
                      ...novaFuncao,
                      modulo: e.target.value as ModuloFuncao,
                    })
                  }
                  disabled={loading}
                >
                  <option value="">Selecione um módulo</option>
                  <option value="Normal">Normal</option>
                  <option value="Salas">Salas</option>
                </select>
              </div>
            </div>

            <div>
              <p className="mb-2 block text-sm font-medium text-slate-700">Nível</p>

              <div className="relative">
                <ShieldCheck
                  size={18}
                  className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
                />

                <select
                  title="Nível de acesso da função"
                  className="w-full appearance-none rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100 disabled:cursor-not-allowed disabled:bg-slate-100"
                  value={novaFuncao.nivel}
                  onChange={(e) =>
                    setNovaFuncao({
                      ...novaFuncao,
                      nivel: e.target.value as NivelFuncao,
                    })
                  }
                  disabled={loading}
                >
                  <option value="Normal">Normal</option>
                  <option value="Elevada">Elevada</option>
                </select>
              </div>
            </div>
          </div>

          {messageError ? (
            <div className="rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm font-medium text-red-700">{messageError}</div>
          ) : null}

          {messageSucesso ? (
            <div className="rounded-xl border border-green-200 bg-green-50 px-4 py-3 text-sm font-medium text-green-700">
              {messageSucesso}
            </div>
          ) : null}
        </div>

        <div className="flex flex-col-reverse gap-3 border-t border-slate-100 px-5 py-4 sm:flex-row sm:justify-end sm:px-6">
          <button
            className="w-full rounded-xl border border-slate-300 bg-white px-4 py-2.5 text-sm font-medium text-slate-700 transition hover:bg-slate-50 disabled:cursor-not-allowed disabled:opacity-70 sm:w-auto"
            type="button"
            onClick={onClose}
            disabled={loading}
          >
            Cancelar
          </button>

          <button
            className="w-full rounded-xl bg-blue-600 px-4 py-2.5 text-sm font-medium text-white transition hover:bg-blue-700 disabled:cursor-not-allowed disabled:opacity-70 sm:w-auto"
            type="button"
            onClick={lidarCriarFuncao}
            disabled={loading}
          >
            {loading ? "Criando..." : "Criar função"}
          </button>
        </div>
      </div>
    </div>
  );
}
