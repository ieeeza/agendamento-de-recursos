"use client";

import { useEffect, useState } from "react";
import { CalendarDays, Check, Clock3, FileText, Info, Laptop, X } from "lucide-react";
import { ModalCriarInteresseAgendamentoNotebookType } from "@/types/components/componentes";
import { useUserContext } from "@/context/userContext";
import { FormatDate } from "@/utils/formatFunctions";
import { useBuscarNotebooksNoSistema } from "@/hooks/reactQuery/notebooks/useBuscarNotebooksNoSistema";
import { useCriarDesejoAgendamentoNotebook } from "@/hooks/reactQuery/AgendamentosDesejoNotebook/useCriarDesejoAgendamentoNotebook";
import { AgendamentoDesejosNotebooksType } from "@/types/agendamentos/desejosNotebooks";
import { toast } from "react-toastify";

export default function ModalCriarInteresseAgendamentoNotebook({
  onClose,
  data,
  horarioInicio,
  horarioFim,
  descricao,
}: Readonly<ModalCriarInteresseAgendamentoNotebookType>) {
  const { email } = useUserContext();

  const [notebooksSelecionados, setNotebooksSelecionados] = useState<string[]>([]);
  const [messageError, setMessageError] = useState<string>("");

  const { notebooksAtivos, isLoading, isError } = useBuscarNotebooksNoSistema();

  useEffect(() => {
    if (!email) {
      toast.error("Informações de autenticação ausentes. Faça login novamente.");
      onClose();
    }
  }, [email, onClose]);

  function alternarNotebook(patrimonio: string) {
    setMessageError("");

    setNotebooksSelecionados((notebooksAtuais) =>
      notebooksAtuais.includes(patrimonio) ? notebooksAtuais.filter((item) => item !== patrimonio) : [...notebooksAtuais, patrimonio],
    );
  }

  function validarFormulario(): boolean {
    if (!data || !horarioInicio || !horarioFim || !descricao.trim()) {
      setMessageError("Preencha todos os campos obrigatórios.");
      return false;
    }

    if (horarioFim <= horarioInicio) {
      setMessageError("O horário final precisa ser maior que o horário inicial.");
      return false;
    }

    if (notebooksSelecionados.length === 0) {
      setMessageError("Selecione pelo menos um notebook.");
      return false;
    }

    return true;
  }

  const criarInteresseAgendamentos = useCriarDesejoAgendamentoNotebook();

  function lidarConfirmarInteresse() {
    setMessageError("");

    if (!validarFormulario()) return;

    const agendamentos: AgendamentoDesejosNotebooksType[] = notebooksSelecionados.map((patrimonio) => ({
      funcionarioName: email || "",
      notebookPatrimonio: patrimonio,
      data: data,
      descricao: descricao,
      horarioInicio: horarioInicio,
      horarioTermino: horarioFim,
      ativo: true,
      diaTodo: false,
    }));

    criarInteresseAgendamentos.mutate({ agendamentos });

    onClose();
  }

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 backdrop-blur-sm p-4">
      <div className="flex max-h-[92vh] w-full max-w-3xl flex-col overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-2xl">
        <div className="flex items-start justify-between gap-4 border-b border-slate-100 px-5 py-4 sm:px-6">
          <div className="flex items-center gap-3">
            <div className="flex h-11 w-11 items-center justify-center rounded-xl bg-blue-100 text-blue-600">
              <Laptop size={20} />
            </div>

            <div>
              <h2 className="text-lg font-semibold text-slate-900 sm:text-xl">Interesse de agendamento</h2>
              <p className="text-sm text-slate-500">Registre interesse em um horário já reservado</p>
            </div>
          </div>

          <button
            title="Fechar"
            type="button"
            onClick={onClose}
            className="rounded-lg p-2 text-slate-500 transition hover:bg-slate-100 hover:text-slate-700"
          >
            <X size={18} />
          </button>
        </div>

        <div className="space-y-5 overflow-y-auto px-5 py-5 sm:px-6 sm:py-6">
          <div className="grid gap-4 md:grid-cols-3">
            <div>
              <p className="mb-2 block text-sm font-medium text-slate-700">Data</p>

              <div className="relative">
                <CalendarDays
                  size={18}
                  className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
                />
                <p
                  className="w-full rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm text-slate-800 
                  outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100"
                >
                  {FormatDate(data)}
                </p>
              </div>
            </div>

            <div>
              <p className="mb-2 block text-sm font-medium text-slate-700">Início</p>

              <div className="relative">
                <Clock3
                  size={18}
                  className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
                />

                <p
                  className="w-full rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm
                   text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100"
                >
                  {horarioInicio}
                </p>
              </div>
            </div>

            <div>
              <p className="mb-2 block text-sm font-medium text-slate-700">Fim</p>

              <div className="relative">
                <Clock3
                  size={18}
                  className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
                />

                <p
                  className="w-full rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm
                   text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100"
                >
                  {horarioFim}
                </p>
              </div>
            </div>
          </div>

          <div>
            <p className="mb-2 block text-sm font-medium text-slate-700">Descrição</p>

            <div className="relative">
              <FileText
                size={18}
                className="pointer-events-none absolute left-3 top-4 text-slate-400"
              />
              <p
                className="min-h-32 w-full rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm
                 text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100"
              >
                {descricao}
              </p>
            </div>
          </div>

          <div className="rounded-2xl border border-slate-200 bg-slate-50 p-4">
            <div className="mb-4 flex items-center justify-between gap-3">
              <div>
                <h3 className="text-sm font-semibold text-slate-800">Notebooks</h3>
                <p className="text-xs text-slate-500">Selecione os notebooks desejados para este interesse</p>
              </div>

              <span className="rounded-full bg-blue-100 px-3 py-1 text-xs font-semibold text-blue-700">
                {notebooksSelecionados.length} selecionado(s)
              </span>
            </div>

            <div className="grid gap-3 sm:grid-cols-2">
              {isLoading ? <p className="text-sm text-slate-500">Carregando notebooks...</p> : null}

              {isError ? <p className="text-sm text-red-500">Erro ao carregar notebooks</p> : null}

              {notebooksAtivos?.map((notebook) => {
                const selecionado = notebooksSelecionados.includes(notebook.patrimonio);

                return (
                  <button
                    key={notebook.patrimonio}
                    type="button"
                    onClick={() => alternarNotebook(notebook.patrimonio)}
                    className={[
                      "flex items-start gap-3 rounded-xl border p-4 text-left transition",
                      selecionado ? "border-blue-300 bg-blue-50" : "border-slate-200 bg-white hover:border-blue-200 hover:bg-blue-50/40",
                    ].join(" ")}
                  >
                    <div
                      className={[
                        "mt-0.5 flex h-5 w-5 shrink-0 items-center justify-center rounded-md border",
                        selecionado ? "border-blue-600 bg-blue-600 text-white" : "border-slate-300 bg-white text-transparent",
                      ].join(" ")}
                    >
                      <Check size={14} />
                    </div>

                    <div>
                      <p className="text-sm font-semibold text-slate-800">{notebook.patrimonio}</p>
                      <p className="text-xs text-slate-600">{notebook.model}</p>

                      {notebook.observacao ? <p className="mt-1 text-xs text-slate-500">{notebook.observacao}</p> : null}
                    </div>
                  </button>
                );
              })}
            </div>
          </div>

          <div className="rounded-2xl border border-blue-200 bg-blue-50 px-4 py-3">
            <div className="flex gap-3">
              <Info className="mt-0.5 h-5 w-5 shrink-0 text-blue-600" />

              <div>
                <p className="text-sm font-semibold text-blue-800">Como funciona o interesse?</p>
                <p className="mt-1 text-sm leading-6 text-blue-700">
                  Caso o agendamento original seja cancelado, o sistema poderá identificar seu interesse e criar um novo agendamento
                  automaticamente no seu nome, enviando uma notificação.
                </p>
              </div>
            </div>
          </div>

          {messageError ? (
            <div className="rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm font-medium text-red-700">{messageError}</div>
          ) : null}
        </div>

        <div className="flex flex-col-reverse gap-3 border-t border-slate-100 px-5 py-4 sm:flex-row sm:justify-end sm:px-6">
          <button
            type="button"
            onClick={lidarConfirmarInteresse}
            className="w-full rounded-xl bg-blue-600 px-4 py-2.5 text-sm font-medium text-white transition hover:bg-blue-700 sm:w-auto"
          >
            Confirmar interesse
          </button>
        </div>
      </div>
    </div>
  );
}
