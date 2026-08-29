import { CloseModal } from "@/types/components/componentes";
import { ResponseApiType } from "@/types/api/response";
import { NotebooksType } from "@/types/notebooks/notebook";
import { useState } from "react";
import { Laptop, Package, StickyNote, X } from "lucide-react";
import { useCadastrarNotebook } from "@/hooks/reactQuery/notebooks/useCadastrarNotebook";

export default function ModalCriarNotebook({ onClose }: Readonly<CloseModal>) {
  const cadastrarNotebook = useCadastrarNotebook();

  const [novoNotebook, setNovoNotebook] = useState<NotebooksType>({
    patrimonio: "",
    observacao: "",
    model: "",
    disponivel: true,
  });

  const [messageError, setMessageError] = useState<string | null>(null);
  const [messageSucesso, setMessageSucesso] = useState<string | null>(null);
  const [loading, setLoading] = useState<boolean>(false);

  async function lidarCriaNovoNotebook() {
    setMessageError(null);
    setMessageSucesso(null);
    setLoading(true);

    try {
      const response: ResponseApiType<null> = await cadastrarNotebook.mutateAsync({ notebook: novoNotebook });

      if (response.sucesso) {
        setMessageSucesso("Notebook criado com sucesso!");
        setNovoNotebook({
          patrimonio: "",
          observacao: "",
          model: "",
          disponivel: true,
        });
      } else {
        setMessageError(response.mensagem || "Erro ao criar notebook. Tente novamente.");
      }
    } catch (error) {
      setMessageError("Erro ao criar notebook. Tente novamente.");
      console.error("Erro ao criar notebook:", error);
    } finally {
      setLoading(false);
    }
  }

  function limparMensagens() {
    setNovoNotebook({
      observacao: "",
      model: "",
      patrimonio: "",
      disponivel: true,
    });
    setMessageError(null);
    setMessageSucesso(null);
  }

  function fecharModal() {
    if (loading) return;
    limparMensagens();
    onClose();
  }

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 backdrop-blur-sm p-4">
      <div className="w-full max-w-xl overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-2xl">
        <div className="flex items-start justify-between gap-4 border-b border-slate-100 px-5 py-4 sm:px-6">
          <div className="flex items-center gap-3">
            <div className="flex h-11 w-11 items-center justify-center rounded-xl bg-blue-100 text-blue-600">
              <Laptop size={20} />
            </div>

            <div>
              <h2 className="text-lg font-semibold text-slate-900 sm:text-xl">Novo notebook</h2>
              <p className="text-sm text-slate-500">Cadastre um novo notebook no sistema</p>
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

        <div className="space-y-4 px-5 py-5 sm:px-6 sm:py-6">
          <div>
            <p className="mb-2 block text-sm font-medium text-slate-700">Patrimônio</p>
            <div className="relative">
              <Package
                size={18}
                className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
              />
              <input
                className="w-full rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100 disabled:cursor-not-allowed disabled:bg-slate-100"
                type="text"
                placeholder="Ex: NB-1024"
                value={novoNotebook.patrimonio}
                onChange={(e) => setNovoNotebook({ ...novoNotebook, patrimonio: e.target.value })}
                disabled={loading}
              />
            </div>
          </div>

          <div>
            <p className="mb-2 block text-sm font-medium text-slate-700">Modelo</p>
            <div className="relative">
              <Laptop
                size={18}
                className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
              />
              <input
                className="w-full rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100 disabled:cursor-not-allowed disabled:bg-slate-100"
                type="text"
                placeholder="Ex: Dell Latitude 5420"
                value={novoNotebook.model}
                onChange={(e) => setNovoNotebook({ ...novoNotebook, model: e.target.value })}
                disabled={loading}
              />
            </div>
          </div>

          <div>
            <p className="mb-2 block text-sm font-medium text-slate-700">Observação</p>
            <div className="relative">
              <StickyNote
                size={18}
                className="pointer-events-none absolute left-3 top-4 text-slate-400"
              />
              <textarea
                className="min-h-28 w-full resize-none rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100 disabled:cursor-not-allowed disabled:bg-slate-100"
                placeholder="Digite uma observação sobre o notebook"
                value={novoNotebook.observacao}
                onChange={(e) => setNovoNotebook({ ...novoNotebook, observacao: e.target.value })}
                disabled={loading}
              />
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
            className="w-full rounded-xl bg-blue-600 px-4 py-2.5 text-sm font-medium text-white transition hover:bg-blue-700 disabled:cursor-not-allowed disabled:opacity-70 sm:w-auto"
            type="button"
            onClick={lidarCriaNovoNotebook}
            disabled={loading}
          >
            {loading ? "Criando..." : "Criar notebook"}
          </button>
        </div>
      </div>
    </div>
  );
}
