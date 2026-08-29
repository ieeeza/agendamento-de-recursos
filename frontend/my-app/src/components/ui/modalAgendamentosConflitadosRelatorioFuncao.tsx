import { ModalAgendamentosConflitadosRelatorioFuncaoProps } from "@/types/components/componentes";
import { FormatDate, FormatTime } from "@/utils/formatFunctions";
import { AlertTriangle, CalendarDays, Clock, DoorOpen, Info, X } from "lucide-react";

export default function ModalAgendamentosConflitadosRelatorioFuncao({
  agendamentosConflitados,
  onClose,
}: Readonly<ModalAgendamentosConflitadosRelatorioFuncaoProps>) {
  return (
    <div className="fixed inset-0 z-80 flex items-center justify-center bg-black/50 p-4 backdrop-blur-sm">
      <div className="w-full max-w-lg overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-2xl">
        <div className="flex items-start justify-between gap-3 border-b border-slate-100 px-5 py-4">
          <div className="flex items-center gap-3">
            <div className="flex h-10 w-10 items-center justify-center rounded-xl bg-amber-100 text-amber-600">
              <AlertTriangle size={20} />
            </div>

            <div>
              <h2 className="text-base font-semibold text-slate-900">Agendamentos com pendências</h2>

              <p className="text-sm text-slate-500">Alguns conflitos não podem ser resolvidos por este usuário.</p>
            </div>
          </div>

          <button
            type="button"
            title="Fechar"
            onClick={onClose}
            className="rounded-lg p-2 text-slate-500 transition hover:bg-slate-100 hover:text-slate-700"
          >
            <X size={17} />
          </button>
        </div>

        <div className="px-5 py-4">
          <div className="rounded-xl border border-amber-200 bg-amber-50 px-4 py-3">
            <div className="flex gap-2">
              <Info
                size={17}
                className="mt-0.5 shrink-0 text-amber-600"
              />

              <p className="text-sm leading-6 text-amber-800">
                Os agendamentos abaixo deram conflito, porém não podem ser cancelados automaticamente pelo funcionário encarregado. A
                resolução deve ser feita por um administrador ou depende de informações adicionais.
              </p>
            </div>
          </div>

          <div className="mt-4 max-h-72 space-y-2 overflow-y-auto pr-1">
            {agendamentosConflitados.length > 0 ? (
              agendamentosConflitados.map((agendamento, index) => {
                return (
                  <div
                    key={agendamento.id ?? `${agendamento.salaName}-${agendamento.data}-${index}`}
                    className="rounded-xl border border-slate-200 bg-slate-50 p-3"
                  >
                    <div className="mb-2 flex items-center justify-between gap-3">
                      <div className="flex min-w-0 items-center gap-2 text-sm font-semibold text-slate-800">
                        <DoorOpen
                          size={16}
                          className="shrink-0 text-slate-400"
                        />
                        <span className="truncate">{agendamento.salaName ?? "Sala não informada"}</span>
                      </div>

                      <span className="rounded-full bg-amber-100 px-2.5 py-1 text-xs font-medium text-amber-700">Pendente</span>
                    </div>

                    <div className="grid grid-cols-1 gap-2 text-xs text-slate-600 sm:grid-cols-2">
                      <div className="flex items-center gap-2">
                        <CalendarDays
                          size={14}
                          className="text-slate-400"
                        />
                        <span>{FormatDate(agendamento.data) ?? "Data não informada"}</span>
                      </div>

                      <div className="flex items-center gap-2">
                        <Clock
                          size={14}
                          className="text-slate-400"
                        />
                        <span>
                          {FormatTime(agendamento.horarioInicio ?? "--:--")} até {FormatTime(agendamento.horarioTermino ?? "--:--")}
                        </span>
                      </div>
                    </div>

                    {agendamento.funcionarioName ? (
                      <p className="mt-2 text-xs text-slate-500">
                        Funcionário: <span className="font-medium text-slate-700">{agendamento.funcionarioName}</span>
                      </p>
                    ) : null}

                    {agendamento.descricao ? (
                      <p className="mt-2 line-clamp-2 text-xs text-slate-500">Descrição: {agendamento.descricao}</p>
                    ) : null}
                  </div>
                );
              })
            ) : (
              <div className="rounded-xl border border-dashed border-slate-300 bg-slate-50 px-4 py-6 text-center">
                <p className="text-sm font-medium text-slate-700">Nenhum agendamento para exibir</p>

                <p className="mt-1 text-xs text-slate-500">Não há conflitos pendentes no momento.</p>
              </div>
            )}
          </div>
        </div>

        <div className="flex justify-end border-t border-slate-100 px-5 py-4">
          <button
            type="button"
            onClick={onClose}
            className="rounded-xl bg-slate-900 px-4 py-2.5 text-sm font-medium text-white transition hover:bg-slate-800"
          >
            Entendi
          </button>
        </div>
      </div>
    </div>
  );
}
