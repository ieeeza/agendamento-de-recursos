import { useUserContext } from "@/context/userContext";
import { useCadastrarDiaBloqueado } from "@/hooks/reactQuery/DiasBloqueados/useCadastrarDiaBloqueado";
import { CloseModal } from "@/types/components/componentes";
import { NovoDiaBloqueado } from "@/types/bloqueios/diaBloqueado";
import { useState } from "react";
import { Building2, CalendarDays, FileText, Lock, X } from "lucide-react";
import { useBuscarSalasAtivas } from "@/hooks/reactQuery/Salas/buscarSalasAtivas";

export default function ModalCriarBloqueio({ onClose }: Readonly<CloseModal>) {
  const { email } = useUserContext();
  const cadastrarDiaBloqueado = useCadastrarDiaBloqueado();

  const [messageError, setMessageError] = useState<string>("");
  const [messageSucesso, setMessageSucesso] = useState<string>("");
  const [loading, setLoading] = useState<boolean>(false);

  const [diaBloqueado, setDiaBloqueado] = useState<NovoDiaBloqueado>({
    nomeSala: "",
    data: "",
    dataFim: "",
    motivo: "",
    criadoPor: "",
  });

  const { salas } = useBuscarSalasAtivas();

  function limparMensagens() {
    setDiaBloqueado({
      nomeSala: "",
      data: "",
      dataFim: "",
      motivo: "",
      criadoPor: "",
    });
    setMessageError("");
    setMessageSucesso("");
  }

  function fecharModal() {
    if (loading) return;
    limparMensagens();
    onClose();
  }

  function verificarCampos(): boolean {
    if (!diaBloqueado.nomeSala.trim()) {
      setMessageError("O campo 'Nome da sala' é obrigatório.");
      return false;
    }

    if (diaBloqueado.motivo.trim() === "" || diaBloqueado.data.trim() === "") {
      setMessageError("Preencha os campos obrigatórios.");
      return false;
    }

    if (diaBloqueado.dataFim && diaBloqueado.dataFim < diaBloqueado.data) {
      setMessageError("A data final não pode ser menor que a data inicial.");
      return false;
    }

    return true;
  }

  async function lidarCriarBloqueio(): Promise<void> {
    setMessageError("");
    setMessageSucesso("");

    if (!verificarCampos()) return;

    if (!email) {
      setMessageError("Erro ao identificar usuário. Faça login novamente.");
      return;
    }

    const novoDiaBloqueado: NovoDiaBloqueado = {
      nomeSala: diaBloqueado.nomeSala,
      data: diaBloqueado.data,
      dataFim: diaBloqueado.dataFim,
      motivo: diaBloqueado.motivo,
      criadoPor: email,
    };

    setLoading(true);

    try {
      const response = await cadastrarDiaBloqueado.mutateAsync({ diaBloqueado: novoDiaBloqueado });

      if (response.sucesso) {
        setMessageSucesso("Bloqueio criado com sucesso!");
        setTimeout(() => {
          fecharModal();
        }, 1500);
      } else {
        setMessageError(response.mensagem || "Erro ao criar bloqueio.");
      }
    } catch (error) {
      console.error("Erro ao criar bloqueio:", error);
      setMessageError("Erro ao criar bloqueio. Tente novamente mais tarde.");
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 backdrop-blur-sm p-4">
      <div className="w-full max-w-2xl overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-2xl">
        <div className="flex items-start justify-between gap-4 border-b border-slate-100 px-5 py-4 sm:px-6">
          <div className="flex items-center gap-3">
            <div className="flex h-11 w-11 items-center justify-center rounded-xl bg-blue-100 text-blue-600">
              <Lock size={20} />
            </div>

            <div>
              <h2 className="text-lg font-semibold text-slate-900 sm:text-xl">Novo bloqueio</h2>
              <p className="text-sm text-slate-500">Cadastre um período de bloqueio para impedir agendamentos</p>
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
            <p className="mb-2 block text-sm font-medium text-slate-700">Sala</p>

            <div className="relative">
              <Building2
                size={18}
                className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
              />

              <select
                title="salas ativas"
                className="w-full appearance-none rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100 disabled:cursor-not-allowed disabled:bg-slate-100"
                value={diaBloqueado.nomeSala || ""}
                onChange={(e) => setDiaBloqueado({ ...diaBloqueado, nomeSala: e.target.value })}
                disabled={loading}
              >
                <option value="">Selecione uma sala</option>
                <option value="tudo">Todas as salas, notebooks e dispositivos</option>
                <option value="todas">Todas as salas</option>
                <option value="notebooks">Somente notebooks</option>
                <option value="dispositivos">Somente dispositivos</option>

                {salas.map((sala) => (
                  <option
                    key={sala.id}
                    value={sala.salaName}
                  >
                    {sala.salaName}
                  </option>
                ))}
              </select>
            </div>
          </div>

          <div>
            <p className="mb-2 block text-sm font-medium text-slate-700">Motivo do bloqueio</p>
            <div className="relative">
              <FileText
                size={18}
                className="pointer-events-none absolute left-3 top-4 text-slate-400"
              />
              <textarea
                className="min-h-28 w-full resize-none rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100 disabled:cursor-not-allowed disabled:bg-slate-100"
                placeholder="Digite o motivo do bloqueio"
                value={diaBloqueado.motivo}
                onChange={(e) => setDiaBloqueado({ ...diaBloqueado, motivo: e.target.value })}
                disabled={loading}
              />
            </div>
          </div>

          <div className="grid gap-4 sm:grid-cols-2">
            <div>
              <p className="mb-2 block text-sm font-medium text-slate-700">Data inicial</p>
              <div className="relative">
                <CalendarDays
                  size={18}
                  className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
                />
                <input
                  title="Data inicial"
                  className="w-full rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100 disabled:cursor-not-allowed disabled:bg-slate-100"
                  type="date"
                  value={diaBloqueado.data}
                  onChange={(e) => setDiaBloqueado({ ...diaBloqueado, data: e.target.value })}
                  disabled={loading}
                />
              </div>
            </div>

            <div>
              <p className="mb-2 block text-sm font-medium text-slate-700">Data final</p>
              <div className="relative">
                <CalendarDays
                  size={18}
                  className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
                />
                <input
                  title="Data final"
                  className="w-full rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100 disabled:cursor-not-allowed disabled:bg-slate-100"
                  type="date"
                  value={diaBloqueado.dataFim ?? ""}
                  onChange={(e) =>
                    setDiaBloqueado({
                      ...diaBloqueado,
                      dataFim: e.target.value,
                    })
                  }
                  disabled={loading}
                />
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
            className="w-full rounded-xl bg-blue-600 px-4 py-2.5 text-sm font-medium text-white transition hover:bg-blue-700 disabled:cursor-not-allowed disabled:opacity-70 sm:w-auto"
            type="button"
            onClick={lidarCriarBloqueio}
            disabled={loading}
          >
            {loading ? "Criando..." : "Criar bloqueio"}
          </button>
        </div>
      </div>
    </div>
  );
}
