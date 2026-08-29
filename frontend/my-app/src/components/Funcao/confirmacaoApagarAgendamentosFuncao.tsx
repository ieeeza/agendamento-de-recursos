import { useUserContext } from "@/context/userContext";
import { useAgendarSala } from "@/hooks/reactQuery/Salas/useAgendarSala";
import { useDeletarAgendamentosSalasFuncao } from "@/hooks/reactQuery/Salas/useDeletarAgendamentosSalasFuncao";
import { ConfirmacaoApagarAgendamentosFuncaoProps } from "@/types/components/componentes";
import { FormatDate, FormatTime } from "@/utils/formatFunctions";
import { AlertTriangle, CalendarDays, CircleUserRound, Clock, DoorOpen } from "lucide-react";
import { useState } from "react";
import { toast } from "react-toastify";

export default function ConfirmacaoApagarAgendamentosFuncao({
  agendamentosConflitados,
  onClose,
}: Readonly<ConfirmacaoApagarAgendamentosFuncaoProps>) {
  const { email } = useUserContext();

  const [loading, setLoading] = useState(false);

  const deletarAgendamentosConflitados = useDeletarAgendamentosSalasFuncao();
  const agendarSalas = useAgendarSala();

  if (!open) return null;

  async function lidarCancelarAgendamentosConflitados() {
    setLoading(true);

    const agendamentos = agendamentosConflitados.map((agendamento) => ({
      id: agendamento.id,
      SalaName: agendamento.salaName,
      funcionarioName: agendamento.funcionarioName,
      data: agendamento.data,
      horarioInicio: agendamento.horarioInicio,
      horarioTermino: agendamento.horarioTermino,
      descricao: agendamento.descricao,
      ativo: agendamento.ativo,
      som: agendamento.som,
    }));

    const response = await deletarAgendamentosConflitados.mutateAsync({
      emailFuncionario: email || "",
      agendamentosConflitados: agendamentos,
    });

    if (response.sucesso) {
      const agendamentosCriar = agendamentosConflitados.map((agendamento) => ({
        SalaName: agendamento.salaName,
        funcionarioName: agendamento.funcionarioName,
        data: agendamento.data,
        horarioInicio: agendamento.horarioInicio,
        horarioTermino: agendamento.horarioTermino,
        descricao: agendamento.descricao,
        ativo: agendamento.ativo,
        som: agendamento.som,
      }));

      const agendarResponse = await agendarSalas.mutateAsync({ listaDeAgendamentos: agendamentosCriar });
      if (agendarResponse.sucesso) {
        toast.success("Agendamento realizado com sucesso, os agendamentos conflitantes foram cancelados.");
        setLoading(false);
        onClose();
      }
    }
  }

  return (
    <div className="fixed inset-0 z-60 flex items-center justify-center bg-black/40 p-4 backdrop-blur-sm">
      <div className="w-full max-w-md overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-2xl">
        <div className="flex items-start justify-between gap-3 border-b border-slate-100 px-5 py-4">
          <div className="flex items-center gap-3">
            <div className="flex h-10 w-10 items-center justify-center rounded-xl bg-red-100 text-red-600">
              <AlertTriangle size={20} />
            </div>

            <div>
              <h2 className="text-base font-semibold text-slate-900">Conflitos encontrados</h2>

              <p className="text-sm text-slate-500">Alguns agendamentos já ocupam esse período.</p>
            </div>
          </div>
        </div>

        <div className="px-5 py-4">
          <p className="text-sm leading-6 text-slate-700">
            Os seguintes agendamentos deram conflito. Deseja cancelá-los e fazer o novo agendamento? O Funcionário será notificado sobre o
            cancelamento.
          </p>

          <div className="mt-4 max-h-56 space-y-2 overflow-y-auto pr-1">
            {agendamentosConflitados.map((agendamento) => (
              <div
                key={agendamento.id}
                className="rounded-xl border border-red-100 bg-red-50/70 p-3"
              >
                <div className="mb-2 flex items-center gap-2 text-sm font-semibold text-red-800">
                  <DoorOpen size={16} />
                  <span>{agendamento.salaName}</span>
                </div>

                <div className="flex flex-col gap-1 text-xs text-slate-600">
                  <div className="flex items-center gap-2">
                    <CircleUserRound
                      size={14}
                      className="text-slate-400"
                    />
                    <span className="font-medium text-slate-900">{agendamento.funcionarioName}</span>
                  </div>

                  <div className="flex items-center gap-2">
                    <CalendarDays
                      size={14}
                      className="text-slate-400"
                    />
                    <span>{FormatDate(agendamento.data)}</span>
                  </div>

                  <div className="flex items-center gap-2">
                    <Clock
                      size={14}
                      className="text-slate-400"
                    />
                    <span>
                      {FormatTime(agendamento.horarioInicio) ?? "--:--"} até {FormatTime(agendamento.horarioTermino) ?? "--:--"}
                    </span>
                  </div>
                </div>

                {agendamento.descricao ? <p className="mt-2 line-clamp-2 text-xs text-slate-500">{agendamento.descricao}</p> : null}
              </div>
            ))}
          </div>
        </div>

        <div className="flex flex-col-reverse gap-3 border-t border-slate-100 px-5 py-4 sm:flex-row sm:justify-end">
          <button
            type="button"
            disabled={loading}
            onClick={onClose}
            className="w-full rounded-xl border border-slate-300 bg-white px-4 py-2.5 text-sm font-medium text-slate-700 transition hover:bg-slate-50 disabled:cursor-not-allowed disabled:opacity-70 sm:w-auto"
          >
            Não
          </button>

          <button
            type="button"
            onClick={lidarCancelarAgendamentosConflitados}
            disabled={loading}
            className="w-full rounded-xl bg-red-600 px-4 py-2.5 text-sm font-medium text-white transition hover:bg-red-700 disabled:cursor-not-allowed disabled:opacity-70 sm:w-auto"
          >
            {loading ? "Cancelando..." : "Sim, cancelar e agendar"}
          </button>
        </div>
      </div>
    </div>
  );
}
