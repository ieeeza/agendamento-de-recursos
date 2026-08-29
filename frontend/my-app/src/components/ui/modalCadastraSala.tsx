import { useCadastrarSala } from "@/hooks/reactQuery/Salas/useCadastrarSala";
import { CloseModal } from "@/types/components/componentes";
import { NovaSala } from "@/types/salas/sala";
import { useState } from "react";
import { DoorOpen, FileText, School, X } from "lucide-react";

export default function ModalCadastraSala({ onClose }: Readonly<CloseModal>) {
  const cadastrarSala = useCadastrarSala();

  const [novaSala, setNovaSala] = useState<NovaSala>({
    salaName: "",
    salaDescription: "",
  });

  const [messageError, setMessageError] = useState<string | null>(null);
  const [messageSucesso, setMessageSucesso] = useState<string | null>(null);
  const [loading, setLoading] = useState<boolean>(false);

  function limparMensagens() {
    setNovaSala({ salaName: "", salaDescription: "" });
    setMessageError(null);
    setMessageSucesso(null);
  }

  function fecharModal() {
    if (loading) return;
    limparMensagens();
    onClose();
  }

  async function lidarCriarNovaSala() {
    setMessageError(null);
    setMessageSucesso(null);

    if (!novaSala.salaName.trim()) {
      setMessageError("Informe o nome da sala.");
      return;
    }

    setLoading(true);

    try {
      const response = await cadastrarSala.mutateAsync({ sala: novaSala });

      if (response.sucesso) {
        setMessageSucesso("Sala criada com sucesso!");
        setTimeout(() => {
          fecharModal();
        }, 1500);
      } else {
        setMessageError(response.mensagem || "Erro ao criar sala. Tente novamente.");
      }
    } catch (error) {
      setMessageError("Erro ao criar sala. Tente novamente.");
      console.error("Erro ao criar sala:", error);
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 backdrop-blur-sm p-4">
      <div className="w-full max-w-xl overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-2xl">
        <div className="flex items-start justify-between gap-4 border-b border-slate-100 px-5 py-4 sm:px-6">
          <div className="flex items-center gap-3">
            <div className="flex h-11 w-11 items-center justify-center rounded-xl bg-blue-100 text-blue-600">
              <School size={20} />
            </div>

            <div>
              <h2 className="text-lg font-semibold text-slate-900 sm:text-xl">Nova sala</h2>
              <p className="text-sm text-slate-500">Cadastre uma nova sala no sistema</p>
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
            <label className="mb-2 block text-sm font-medium text-slate-700">Nome da sala</label>
            <div className="relative">
              <DoorOpen
                size={18}
                className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
              />
              <input
                className="w-full rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100 disabled:cursor-not-allowed disabled:bg-slate-100"
                type="text"
                placeholder="Ex: Laboratório 02"
                value={novaSala.salaName}
                onChange={(e) => setNovaSala({ ...novaSala, salaName: e.target.value })}
                disabled={loading}
              />
            </div>
          </div>

          <div>
            <label className="mb-2 block text-sm font-medium text-slate-700">Descrição da sala</label>
            <div className="relative">
              <FileText
                size={18}
                className="pointer-events-none absolute left-3 top-4 text-slate-400"
              />
              <textarea
                className="min-h-28 w-full resize-none rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100 disabled:cursor-not-allowed disabled:bg-slate-100"
                placeholder="Digite uma descrição da sala"
                value={novaSala.salaDescription}
                onChange={(e) => setNovaSala({ ...novaSala, salaDescription: e.target.value })}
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
            onClick={lidarCriarNovaSala}
            disabled={loading}
          >
            {loading ? "Criando..." : "Criar sala"}
          </button>
        </div>
      </div>
    </div>
  );
}
