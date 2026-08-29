"use client";

import { JSX, useEffect, useState } from "react";
import { AgendamentoNotebook, NotebooksType, AgendamentoNotebookResponse } from "@/types/notebooks/notebook";
import { useRouter } from "next/navigation";
import { useUserContext } from "@/context/userContext";
import AppLoader from "../images/logo";
import ModalCriarInteresseAgendamentoNotebook from "../ui/modalCriarInteresseAgendamentoNotebook";
import { useAgendarNotebooksDia } from "@/hooks/reactQuery/notebooks/useAgendarNotebooksDia";
import { useBuscarAgendamentosNotebooksData } from "@/hooks/reactQuery/notebooks/useBuscarAgendamentosNotebooksData";
import { useBuscarNotebooksDisponiveisData } from "@/hooks/reactQuery/notebooks/useBuscarNotebooksDisponiveisData";
import { useBuscarNotebooksDisponiveisDia } from "@/hooks/reactQuery/notebooks/useBuscarNotebooksDisponiveisDia";
import { DataAtualEntrada, FormatDate, formatName, FormatTime } from "@/utils/formatFunctions";
import { toast } from "react-toastify";
import {
  validarAgendamentosNotebooks,
  validarBuscaAgendamentosNotebooksData,
  validarBuscaNotebooksDisponiveis,
} from "@/Validation/agendamentoNotebooksValidation";

export default function Notebooks() {
  const router = useRouter();

  const { email, adm } = useUserContext();
  const buscarAgendamentosNotebooksData = useBuscarAgendamentosNotebooksData();
  const buscarNotebooksDisponiveisDia = useBuscarNotebooksDisponiveisDia();
  const buscarNotebooksDisponiveisData = useBuscarNotebooksDisponiveisData();
  const agendarNotebooks = useAgendarNotebooksDia();

  const [agendamentoNotebook, setAgendamentoNotebook] = useState<AgendamentoNotebook>({
    funcionarioName: "",
    notebookPatrimonio: "",
    data: "",
    dataEntrega: "",
    descricao: "",
    horarioInicio: "",
    horarioTermino: "",
    ativo: true,
    diaTodo: false,
  });

  const [buscado, setBuscado] = useState<boolean>(false);
  const [loading, setLoading] = useState<boolean>(false);
  const [apiResponse, setApiResponse] = useState<string>("");
  const [mensagemError, setMensagemError] = useState<string>("");
  const [agendarVariosDias, setAgendarVariosDias] = useState<boolean>(false);
  const [notebooksDisponiveis, setNotebooksDisponiveis] = useState<NotebooksType[]>([]);
  const [notebooksSelecionados, setNotebooksSelecionados] = useState<string[]>([]);
  const [notebooksAgendandosData, setNotebooksAgendandosData] = useState<AgendamentoNotebookResponse[]>([]);
  const [alertVariosDias, setAlertVariosDias] = useState<boolean>(false);
  const [modalCriarInteresseAgendamento, setModalCriarInteresseAgendamento] = useState<boolean>(false);
  const [disponibilidadeBuscada, setDisponibilidadeBuscada] = useState<boolean>(false);

  useEffect(() => {
    if (!email) {
      if (email === null) return;

      toast.error("Acesso negado. Faça login para ter acesso a essa pagina.");
      router.push("/");
    }
  }, [email, router]);

  useEffect(() => {
    const today = DataAtualEntrada();
    setAgendamentoNotebook((agendamentoNotebook: AgendamentoNotebook) => ({ ...agendamentoNotebook, data: today }));
  }, []);

  function limparVariaveis(): void {
    setNotebooksDisponiveis([]);
    setNotebooksSelecionados([]);
    setApiResponse("");
    setMensagemError("");
    setDisponibilidadeBuscada(false);
  }

  async function buscarNotebooksAgendamentosData(): Promise<void> {
    setLoading(true);
    setNotebooksAgendandosData([]);
    try {
      const response = await buscarAgendamentosNotebooksData.mutateAsync({ data: agendamentoNotebook.data });
      if (response.sucesso) {
        const notebooksSeguidos =
          response.dados?.sort((a, b) => {
            if (a.horarioInicio == null && b.horarioInicio == null) return 0;
            if (a.horarioInicio == null) return 1;
            if (b.horarioInicio == null) return -1;
            return a.horarioInicio.localeCompare(b.horarioInicio);
          }) || [];

        setNotebooksAgendandosData(notebooksSeguidos);
        setBuscado(true);
      } else {
        setNotebooksAgendandosData([]);
        setBuscado(true);
        setApiResponse(response.mensagem || "Erro ao buscar agendamentos de notebooks.");
      }
    } finally {
      setLoading(false);
    }
  }

  async function lidarBuscarNotebooksDisponiveisDia(): Promise<void> {
    limparVariaveis();

    const validacao = validarBuscaNotebooksDisponiveis(agendamentoNotebook, false);
    if (!validacao.valido) {
      setMensagemError(validacao.mensagem);
      return;
    }

    setLoading(true);

    try {
      const response = await buscarNotebooksDisponiveisDia.mutateAsync({
        data: agendamentoNotebook.data,
        inicio: agendamentoNotebook.horarioInicio ?? "",
        fim: agendamentoNotebook.horarioTermino ?? "",
      });

      if (response.sucesso) {
        setApiResponse(response.mensagem);
        setNotebooksDisponiveis(response.dados || []);
        setBuscado(true);
        setDisponibilidadeBuscada(true);
      } else {
        setMensagemError(response.mensagem || "Erro ao buscar notebooks disponíveis para o dia.");
        setBuscado(true);
        setDisponibilidadeBuscada(true);
      }
    } finally {
      setLoading(false);
    }
  }

  async function lidarBuscarNotebooksDisponiveisData(): Promise<void> {
    limparVariaveis();

    const validacao = validarBuscaNotebooksDisponiveis(agendamentoNotebook, true);
    if (!validacao.valido) {
      setMensagemError(validacao.mensagem);
      return;
    }

    setLoading(true);

    try {
      const response = await buscarNotebooksDisponiveisData.mutateAsync({
        data: agendamentoNotebook.data,
        dataEntrega: agendamentoNotebook.dataEntrega ?? "",
      });
      if (response.sucesso) {
        setApiResponse(response.mensagem);
        setNotebooksDisponiveis(response.dados || []);
        setBuscado(true);
        setDisponibilidadeBuscada(true);
      } else {
        setMensagemError(response.mensagem || "Erro ao buscar notebooks disponíveis para o dia.");
        setBuscado(true);
        setDisponibilidadeBuscada(true);
      }
    } finally {
      setLoading(false);
    }
  }

  async function lidarBuscarNotebooks(): Promise<void> {
    const validacaoData = validarBuscaAgendamentosNotebooksData(agendamentoNotebook);
    if (!validacaoData.valido) {
      limparVariaveis();
      setMensagemError(validacaoData.mensagem);
      return;
    }

    await buscarNotebooksAgendamentosData();

    if (agendarVariosDias && !agendamentoNotebook.dataEntrega) {
      return;
    }

    if (agendarVariosDias) {
      await lidarBuscarNotebooksDisponiveisData();
      return;
    }

    if (agendamentoNotebook.horarioInicio && agendamentoNotebook.horarioTermino) {
      await lidarBuscarNotebooksDisponiveisDia();
      return;
    }

    if (agendamentoNotebook.horarioInicio || agendamentoNotebook.horarioTermino) {
      setMensagemError("Preencha início e término para buscar notebooks disponíveis nesse horário.");
    }
  }

  async function lidarAgendarNotebooks(): Promise<void> {
    if (!email) {
      toast.error("Erro: Email do usuário não encontrado.");
      return;
    }

    const agendamentos: AgendamentoNotebook[] = notebooksSelecionados.map((patrimonio) => ({
      funcionarioName: email,
      notebookPatrimonio: patrimonio,
      data: agendamentoNotebook.data,
      dataEntrega: agendamentoNotebook.dataEntrega || null,
      descricao: agendamentoNotebook.descricao,
      horarioInicio: agendarVariosDias ? null : agendamentoNotebook.horarioInicio || null,
      horarioTermino: agendarVariosDias ? null : agendamentoNotebook.horarioTermino || null,
      ativo: true,
      diaTodo: agendarVariosDias,
    }));

    const validacao = validarAgendamentosNotebooks(agendamentos);
    if (!validacao.valido) {
      setMensagemError(validacao.mensagem);
      return;
    }

    setLoading(true);

    try {
      const response = await agendarNotebooks.mutateAsync({ agendamentos });

      if (response.sucesso) {
        setMensagemError("");
        setApiResponse(response.mensagem);
        setNotebooksSelecionados([]);
        await buscarNotebooksAgendamentosData();
      } else {
        setMensagemError(response.mensagem || "Erro ao agendar notebook.");
      }
    } catch (error) {
      console.error("Erro ao agendar notebook:", error);
      setMensagemError("Erro ao agendar notebook.");
    } finally {
      setLoading(false);
    }
  }

  function lidarAbrirModalCriarInteresseAgendamento(): void {
    if (agendamentoNotebook.data === "") {
      toast.warn("Por favor, preencha a data do agendamento antes de criar um interesse.");
      return;
    }

    if (agendamentoNotebook.descricao === "") {
      toast.warn("Por favor, preencha a descrição do agendamento.");
      return;
    }

    if (!agendamentoNotebook.horarioInicio && !agendamentoNotebook.horarioTermino) {
      toast.warn("Por favor, preencha o horário de início do agendamento e o horário de término.");
      return;
    }

    setModalCriarInteresseAgendamento(true);
  }
  const modalAlertaAgendarVariosDias: JSX.Element = (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
      <div className="bg-white rounded-2xl shadow-2xl max-w-lg w-full p-6 md:p-8 relative animate-fadeIn">
        <div className="text-center mb-4">
          <h1 className="text-2xl md:text-3xl font-bold text-blue-700 mb-1">INSTRUÇÕES DE AGENDAMENTO</h1>
          <h2 className="text-xl font-semibold text-red-600 mb-3">ATENÇÃO!</h2>
          <p className="text-gray-700">Leia atentamente as instruções abaixo antes de prosseguir com o agendamento:</p>
        </div>

        <p className="text-red-600 font-semibold text-center bg-red-50 border border-red-200 rounded-lg p-3 mb-4">
          ⚠️ A opção de reserva por vários dias é destinada somente para uso externo do colégio!
        </p>

        <div className="space-y-2 text-gray-700">
          <p>1 - Se você deseja reservar notebooks para uso interno, desmarque a opção de reserva por vários dias.</p>
          <p>2 - Ao reservar por vários dias, o horário de início e fim não será utilizado.</p>
          <p>3 - Certifique-se de que a data de entrega esteja correta.</p>
          <p>
            4 - Você deve buscar o notebook agendado antes das <strong>16:00</strong> do dia do agendamento.
          </p>
          <p>
            5 - O notebook deverá ser entregue às <strong>07:00</strong> do dia de entrega.
          </p>
          <p>
            6 - Verifique se o notebook selecionado <strong>NÃO</strong> tem um agendamento ativo para entrega após as 16:00.
          </p>
        </div>

        <div className="mt-6 flex justify-center">
          <button
            className="bg-blue-600 hover:bg-blue-700 text-white font-semibold px-6 py-2 rounded-lg shadow-md transition-all duration-200"
            type="button"
            onClick={() => setAlertVariosDias(false)}
          >
            Fechar
          </button>
        </div>
      </div>
    </div>
  );

  return (
    <div className="min-h-screen bg-gray-100">
      {alertVariosDias ? modalAlertaAgendarVariosDias : null}

      <div className="w-full">
        <section className="bg-white shadow-sm ring-1 ring-black/5 overflow-hidden">
          <div className="bg-linear-to-r from-blue-500 to-indigo-600 px-4 sm:px-6 py-4">
            <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-3">
              <div className="text-white">
                <p className="text-sm opacity-90">Filtros</p>
                <p className="font-semibold text-base sm:text-lg">Encontre notebooks disponíveis</p>
              </div>

              <label className="inline-flex items-center gap-2 rounded-xl bg-white/10 px-3 py-2 text-white ring-1 ring-white/15">
                <input
                  className="accent-green-500 cursor-pointer"
                  type="checkbox"
                  title="Agendar por vários dias"
                  checked={agendarVariosDias}
                  onChange={() => {
                    setAgendarVariosDias(!agendarVariosDias);
                    setAlertVariosDias(!agendarVariosDias);
                  }}
                />
                <span className="text-sm font-semibold">Agendar por vários dias</span>
              </label>
            </div>
          </div>

          <div className="px-4 sm:px-6 py-5">
            <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
              <div className="flex flex-col gap-2">
                <p className="text-sm font-semibold text-gray-800">📅 Data</p>
                <input
                  className="w-full bg-white border border-gray-300 rounded-xl px-3 py-2 text-center shadow-sm
                           focus:ring-2 focus:ring-blue-400 focus:outline-none"
                  type="date"
                  title="Data do agendamento"
                  value={agendamentoNotebook.data}
                  onChange={(e) => setAgendamentoNotebook({ ...agendamentoNotebook, data: e.target.value })}
                />
              </div>

              {agendarVariosDias ? (
                <div className="flex flex-col gap-2">
                  <p className="text-sm font-semibold text-gray-800">📦 Data de entrega</p>
                  <input
                    className="w-full bg-white border border-gray-300 rounded-xl px-3 py-2 text-center shadow-sm
                             focus:ring-2 focus:ring-blue-400 focus:outline-none"
                    type="date"
                    title="Data de entrega"
                    value={agendamentoNotebook.dataEntrega ?? ""}
                    onChange={(e) => setAgendamentoNotebook({ ...agendamentoNotebook, dataEntrega: e.target.value })}
                  />
                </div>
              ) : (
                <>
                  <div className="flex flex-col gap-2">
                    <p className="text-sm font-semibold text-gray-800">⏰ Início</p>
                    <input
                      className="w-full bg-white border border-gray-300 rounded-xl px-3 py-2 text-center shadow-sm
                           focus:ring-2 focus:ring-blue-400 focus:outline-none"
                      type="time"
                      title="Horário de início"
                      value={agendamentoNotebook.horarioInicio ?? ""}
                      onChange={(e) =>
                        setAgendamentoNotebook({
                          ...agendamentoNotebook,
                          horarioInicio: e.target.value,
                        })
                      }
                    />
                  </div>

                  <div className="flex flex-col gap-2">
                    <p className="text-sm font-semibold text-gray-800">⏰ Término</p>
                    <input
                      className="w-full bg-white border border-gray-300 rounded-xl px-3 py-2 text-center shadow-sm
                           focus:ring-2 focus:ring-blue-400 focus:outline-none"
                      type="time"
                      title="Horário de término"
                      value={agendamentoNotebook.horarioTermino ?? ""}
                      onChange={(e) =>
                        setAgendamentoNotebook({
                          ...agendamentoNotebook,
                          horarioTermino: e.target.value,
                        })
                      }
                    />
                  </div>
                </>
              )}
            </div>

            <div className="mt-5 flex flex-col sm:flex-row gap-3 sm:items-center sm:justify-end">
              <button
                className="inline-flex items-center justify-center gap-2 rounded-xl px-5 py-2.5 font-semibold
                bg-green-500 text-white shadow-sm hover:bg-green-600 active:scale-[0.99]
                  transition disabled:opacity-60 disabled:cursor-not-allowed"
                type="button"
                onClick={lidarBuscarNotebooks}
                disabled={loading}
              >
                🔍 Buscar
              </button>
            </div>
          </div>
        </section>

        {mensagemError && (
          <div className="mt-4 rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-red-700 font-semibold">{mensagemError}</div>
        )}
        {apiResponse && (
          <div className="mt-4 rounded-xl border border-blue-200 bg-blue-50 px-4 py-3 text-blue-700 font-semibold">{apiResponse}</div>
        )}

        {buscado && (
          <section className="mt-6 grid grid-cols-1 lg:grid-cols-12 gap-6">
            {disponibilidadeBuscada && (
              <div className="lg:col-span-7">
                <div className="rounded-2xl bg-white shadow-sm ring-1 ring-black/5 overflow-hidden">
                  <div className="px-4 sm:px-6 py-4 border-b border-gray-200 flex items-center justify-between">
                    <div>
                      <p className="text-sm text-gray-500">Disponibilidade</p>
                      <h2 className="text-lg sm:text-xl font-bold text-gray-900">💻 Notebooks disponíveis</h2>
                    </div>
                    <span className="text-xs font-semibold text-gray-600 bg-gray-100 rounded-full px-3 py-1">
                      {notebooksDisponiveis.length} encontrados
                    </span>
                  </div>

                  <div className="p-4 sm:p-6">
                    {notebooksDisponiveis.length > 0 ? (
                      <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                        {notebooksDisponiveis.map((notebook) => (
                          <div
                            key={notebook.patrimonio}
                            className="rounded-2xl border border-gray-200 bg-linear-to-r from-indigo-50 to-indigo-100
                                   p-4 shadow-sm hover:shadow-md transition"
                          >
                            <div className="flex items-start justify-between gap-3">
                              <div className="min-w-0">
                                <p className="text-sm text-gray-600">Patrimônio</p>
                                <p className="text-lg font-bold text-indigo-700 truncate">{notebook.patrimonio}</p>
                              </div>

                              <label className="inline-flex items-center gap-2 rounded-xl bg-white/60 px-3 py-2 border border-indigo-200 cursor-pointer">
                                <input
                                  type="checkbox"
                                  className="w-5 h-5 accent-indigo-600 rounded-md cursor-pointer"
                                  title="Selecionar notebook"
                                  onChange={(e) => {
                                    if (e.target.checked) {
                                      setNotebooksSelecionados([...notebooksSelecionados, notebook.patrimonio]);
                                    } else {
                                      setNotebooksSelecionados(notebooksSelecionados.filter((p) => p !== notebook.patrimonio));
                                    }
                                  }}
                                />
                                <span className="text-sm font-semibold text-gray-800">Selecionar</span>
                              </label>
                            </div>

                            <div className="mt-3">
                              <p className="text-xs font-semibold text-gray-600">Observação</p>
                              <p className="text-sm text-gray-800">{notebook.observacao || "Nenhuma"}</p>
                            </div>
                          </div>
                        ))}
                      </div>
                    ) : (
                      <div className="rounded-xl bg-gray-50 border border-gray-200 p-4 text-gray-700 font-semibold">
                        Não há notebooks disponíveis para o período especificado!
                      </div>
                    )}

                    <div className="mt-6 border-t border-gray-200 pt-5">
                      <p className="text-sm font-semibold text-gray-800">📝 Descrição do agendamento</p>

                      <textarea
                        className="mt-2 w-full h-28 border border-gray-300 rounded-2xl p-3 resize-none shadow-sm
                               focus:ring-2 focus:ring-blue-400 focus:outline-none"
                        placeholder="Ex: Aula, laboratório, reunião, responsável..."
                        value={agendamentoNotebook.descricao}
                        onChange={(e) =>
                          setAgendamentoNotebook({
                            ...agendamentoNotebook,
                            descricao: e.target.value,
                          })
                        }
                      />

                      <div className="mt-4 flex flex-col sm:flex-row gap-3 sm:items-center sm:justify-end">
                        {agendarVariosDias ? null : (
                          <button
                            className="inline-flex items-center justify-center gap-2 rounded-xl px-5 py-2.5 font-bold
                                 bg-yellow-500 text-white shadow-sm hover:bg-yellow-600 active:scale-[0.99]
                                 transition disabled:opacity-60 disabled:cursor-not-allowed"
                            type="button"
                            onClick={() => {
                              lidarAbrirModalCriarInteresseAgendamento();
                            }}
                            disabled={loading}
                          >
                            Criar interesse de agendamento
                          </button>
                        )}

                        <button
                          className="inline-flex items-center justify-center gap-2 rounded-xl px-5 py-2.5 font-bold
                                 bg-green-500 text-white shadow-sm hover:bg-green-600 active:scale-[0.99]
                                 transition disabled:opacity-60 disabled:cursor-not-allowed"
                          type="button"
                          onClick={lidarAgendarNotebooks}
                          disabled={loading}
                        >
                          ✅ Agendar
                        </button>
                      </div>
                    </div>
                  </div>
                </div>
              </div>
            )}

            <div className={disponibilidadeBuscada ? "lg:col-span-5" : "lg:col-span-12"}>
              <div className="rounded-2xl bg-white shadow-sm ring-1 ring-black/5 overflow-hidden">
                <div className="px-4 sm:px-6 py-4 border-b border-gray-200">
                  <p className="text-sm text-gray-500">Agenda do dia</p>
                  <h2 className="text-lg sm:text-xl font-bold text-gray-900">📑 Agendados para a data</h2>
                </div>

                <div className="p-4 sm:p-6 max-h-[70vh] overflow-y-auto">
                  {notebooksAgendandosData.length > 0 ? (
                    <div className="flex flex-col gap-3">
                      {notebooksAgendandosData.map((notebook) => (
                        <div
                          key={notebook.id}
                          className="rounded-2xl border border-gray-200 bg-white p-4 shadow-sm"
                        >
                          <div className="flex items-start justify-between gap-3">
                            <div className="min-w-0">
                              {adm && <p className="text-xs font-bold text-gray-400">ID: {notebook.id}</p>}

                              <p className="text-sm text-gray-600">Patrimônio</p>
                              <p className="text-base font-bold text-indigo-700">💻 {notebook.notebookPatrimonio}</p>

                              <p className="mt-2 text-sm text-gray-700">
                                👤 <span className="font-semibold">Agendado por:</span> {formatName(notebook.funcionarioName)}
                              </p>
                            </div>

                            <div className="shrink-0 rounded-xl bg-gray-50 border border-gray-200 px-3 py-2 text-xs font-bold text-gray-700">
                              {notebook.dataEntrega ? (
                                <div className="flex flex-col gap-1">
                                  <span className="text-gray-500">Período</span>
                                  <span className="text-green-600">{FormatDate(notebook.data)}</span>
                                  <span className="text-red-500">{FormatDate(notebook.dataEntrega)}</span>
                                </div>
                              ) : (
                                <div className="flex flex-col gap-1">
                                  <span className="text-gray-500">Horário</span>
                                  <span className="text-green-600">{FormatTime(notebook.horarioInicio)}</span>
                                  <span className="text-red-500">{FormatTime(notebook.horarioTermino)}</span>
                                </div>
                              )}
                            </div>
                          </div>

                          <div className="mt-3">
                            <p className="text-xs font-semibold text-gray-500">Descrição</p>
                            <p className="text-sm text-gray-800">📝 {notebook.descricao}</p>
                          </div>
                        </div>
                      ))}
                    </div>
                  ) : (
                    <div className="rounded-xl bg-gray-50 border border-gray-200 p-4 text-gray-700 font-semibold">
                      Nenhum agendamento encontrado para a data selecionada.
                    </div>
                  )}
                </div>
              </div>
            </div>
          </section>
        )}
      </div>

      {modalCriarInteresseAgendamento && (
        <ModalCriarInteresseAgendamentoNotebook
          open={modalCriarInteresseAgendamento}
          onClose={() => setModalCriarInteresseAgendamento(false)}
          data={agendamentoNotebook.data}
          horarioInicio={agendamentoNotebook.horarioInicio ?? ""}
          horarioFim={agendamentoNotebook.horarioTermino ?? ""}
          descricao={agendamentoNotebook.descricao ?? ""}
        />
      )}
      {(loading || agendarNotebooks.isPending) && <AppLoader />}
    </div>
  );
}
