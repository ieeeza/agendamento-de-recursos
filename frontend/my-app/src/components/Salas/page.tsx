"use client";

import { JSX, useEffect, useState } from "react";
import { AgendamentoSala, AgendamentoResponse, Sala } from "@/types/salas/sala";
import { useRouter } from "next/navigation";
import { useUserContext } from "@/context/userContext";
import { Volume2, Trash2, List } from "lucide-react";
import { toast } from "react-toastify";
import AppLoader from "../images/logo";
import { useCriarDesejoAgendamentosSalas } from "@/hooks/reactQuery/desejoAgendamentosSalas/useCriarDesejoAgendamentosSala";
import { AgendamentoDesejosSalas } from "@/types/agendamentos/desejosSalas";
import { useAgendarSala } from "@/hooks/reactQuery/Salas/useAgendarSala";
import { useBuscarAgendamentosSala } from "@/hooks/reactQuery/Salas/useBuscarAgendamentosSala";
import { useBuscarSalasAtivas } from "@/hooks/reactQuery/Salas/buscarSalasAtivas";
import { DataAtualEntrada, FormatDate, formatName, FormatTime, timer } from "@/utils/formatFunctions";
import {
  validarAgendamentoSala,
  validarBuscaAgendamentosSala,
  validarListaAgendamentosSala,
} from "@/Validation/agendamentoSalasValidation";

export default function Salas() {
  const router = useRouter();

  const { email, adm } = useUserContext();
  const { salas } = useBuscarSalasAtivas();
  const buscarAgendamentosSala = useBuscarAgendamentosSala();

  const [date, setDate] = useState<string>("");
  const [apiResponse, setApiResponse] = useState<string>("");
  const [apiBuscaResponse, setApiBuscaResponse] = useState<string>("");
  const [mensagemError, setMensagemError] = useState<string>("");
  const [salasAgendadasDia, setSalasAgendadasDia] = useState<AgendamentoResponse[]>();
  const [salasCadastradas, setSalasCadastradas] = useState<Sala[]>([]);
  const [listaDeAgendamentos, setListaDeAgendamentos] = useState<AgendamentoSala[]>([]);
  const [listaDeAgendamentosConflitados, setListaDeAgendamentosConflitados] = useState<AgendamentoResponse[]>([]);
  const [buscado, setBuscado] = useState<boolean>(false);
  const [loading, setLoading] = useState<boolean>(false);
  const [agendamento, setAgendamento] = useState<AgendamentoSala>({
    SalaName: "",
    funcionarioName: email || "",
    data: "",
    descricao: "",
    horarioInicio: "",
    horarioTermino: "",
    ativo: true,
    som: false,
  });
  const [alertaSomSala, setAlertaSomSala] = useState<boolean>(false);
  const [openSideBarAgendamentos, setOpenSideBarAgendamentos] = useState<boolean>(false);
  const [visible, setVisible] = useState<boolean>(false);

  useEffect(() => {
    if (email === null) return;

    if (!email) {
      toast.error("Acesso negado. Faça login para ter acesso a essa pagina.");
      router.push("/");
    }
  }, [email, router]);

  useEffect(() => {
    const today = DataAtualEntrada();
    setDate(today);
    setAgendamento((agendamento: AgendamentoSala) => ({ ...agendamento, data: today }));
  }, []);

  useEffect(() => {
    if (!email) return;

    setAgendamento((agendamentoAtual) => ({ ...agendamentoAtual, funcionarioName: email }));
  }, [email]);

  useEffect(() => {
    setSalasCadastradas(salas);
  }, [salas]);

  async function lidarBuscarAgendamentosSala(): Promise<void> {
    setMensagemError("");

    const validacao = validarBuscaAgendamentosSala(agendamento);
    if (!validacao.valido) {
      setMensagemError(validacao.mensagem);
      return;
    }

    setLoading(true);

    try {
      const response = await buscarAgendamentosSala.mutateAsync({ sala: agendamento.SalaName, data: agendamento.data });
      if (response.sucesso) {
        const salasOrdenadas = response.dados?.sort((a, b) => a.horarioInicio.localeCompare(b.horarioInicio)) || [];
        setApiBuscaResponse(response.mensagem);
        setSalasAgendadasDia(salasOrdenadas);
        setBuscado(true);
      } else {
        setApiBuscaResponse(response.mensagem);
      }
    } finally {
      setLoading(false);
    }
  }

  async function adicionarAgendamentoLista(agendamento: AgendamentoSala): Promise<void> {
    setMensagemError("");

    const validacao = validarAgendamentoSala(agendamento, listaDeAgendamentos);
    if (!validacao.valido) {
      setMensagemError(validacao.mensagem);
      return;
    }

    setListaDeAgendamentos((prevList) => [...prevList, agendamento]);

    toast.success("Agendamento adicionado à lista! Você pode adicionar mais ou clicar no icone na parte inferior direita da tela para finalizar.");
    setApiBuscaResponse(
      "Agendamento adicionado à lista! Você pode adicionar mais ou clicar no icone na parte inferior direita da tela para finalizar.",
    );
    await timer(1000);
    setAgendamento({
      SalaName: agendamento.SalaName,
      funcionarioName: email || "",
      data: date,
      descricao: "",
      horarioInicio: "",
      horarioTermino: "",
      ativo: true,
      som: false,
    });
  }

  const { mutate, isPending } = useAgendarSala();

  function lidarAgendamento() {
    const validacao = validarListaAgendamentosSala(listaDeAgendamentos);
    if (!validacao.valido) {
      setMensagemError(validacao.mensagem);
      return;
    }

    mutate(
      { listaDeAgendamentos },
      {
        onSuccess: (response) => {
          if (response.sucesso && response.dados) {
            setApiResponse(response.mensagem);
            lidarBuscarAgendamentosSala();
            setListaDeAgendamentosConflitados(response.dados.conflitados);
            setListaDeAgendamentos([]);
          }
        },
        onError: (error) => {
          setApiResponse(`${error.message}`);
        },
      },
    );
  }

  function removerAgendamentoLista(agendamento: AgendamentoSala): void {
    setListaDeAgendamentos((prevList) => prevList.filter((item) => item !== agendamento));
  }

  const criarDesejoAgendamento = useCriarDesejoAgendamentosSalas();

  function lidarCriarDesejoAgendamento(agendamento: AgendamentoResponse): void {
    const novoAgendamento: AgendamentoDesejosSalas = {
      funcionarioName: agendamento.funcionarioName,
      sala: agendamento.salaName,
      data: agendamento.data,
      descricao: agendamento.descricao,
      inicio: agendamento.horarioInicio,
      fim: agendamento.horarioTermino,
      ativo: true,
      som: agendamento.som,
    };

    criarDesejoAgendamento.mutate({ agendamento: novoAgendamento });
  }

  function sideBar(): void {
    if (openSideBarAgendamentos) {
      setVisible(false);
      setTimeout(() => setOpenSideBarAgendamentos(false), 300);
    } else {
      setOpenSideBarAgendamentos(true);
      setVisible(true);
    }
  }

  const somModal: JSX.Element = (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-2 sm:p-4">
      <div className="bg-white rounded-2xl shadow-2xl w-full max-w-md max-h-[85vh] sm:max-h-[90vh] p-5 sm:p-8 relative overflow-y-auto animate-fadeIn">
        <div className="text-center mb-4">
          <div className="flex justify-center mb-2">
            <Volume2 className="text-blue-600 w-8 h-8 sm:w-10 sm:h-10" />
          </div>
          <h1 className="text-xl sm:text-3xl font-bold text-blue-700 mb-1">ACOMPANHAMENTO DE SOM</h1>
          <h2 className="text-lg sm:text-xl font-semibold text-gray-700 mb-3">INFORMAÇÃO IMPORTANTE</h2>
          <p className="text-gray-700 text-sm sm:text-base">Leia atentamente as instruções abaixo antes de prosseguir com o agendamento:</p>
        </div>

        <p className="text-blue-700 font-semibold text-center bg-blue-50 border border-blue-200 rounded-lg p-3 mb-4 text-sm sm:text-base">
          🔊 Será enviado um e-mail automático ao responsável de som externo para que ele fique ciente da demanda.
        </p>

        <div className="space-y-2 text-gray-700 text-sm sm:text-base">
          <p>1 - Utilize este recurso apenas quando for realmente necessário o suporte de som externo.</p>
          <p>
            2 - A demanda deve ser <strong>descrita claramente</strong> no campo de <strong>descrição do agendamento</strong>.
          </p>
          <p>3 - Certifique-se de revisar os detalhes da sala e o horário antes de confirmar o agendamento.</p>
          <p>
            4 - O não cumprimento dessas diretrizes pode resultar em <strong>não atendimento</strong> da solicitação de som.
          </p>
          <p>5 - Em caso de dúvidas, entre em contato com a equipe de TI.</p>
          <p>6 - Caso haja necessidade de alteração no agendamento, favor comunicar com antecedência.</p>
        </div>

        <div className="mt-6 flex justify-center">
          <button
            type="button"
            onClick={() => setAlertaSomSala(false)}
            className="bg-blue-600 hover:bg-blue-700 text-white font-semibold px-6 py-2 rounded-lg shadow-md transition-all duration-200 text-sm sm:text-base"
          >
            Entendido
          </button>
        </div>
      </div>
    </div>
  );

  const sideBarAgendamentos: JSX.Element = (
    <div>
      <div
        className={`fixed inset-0 z-48 bg-black/40 transition-opacity ${visible ? "opacity-100" : "pointer-events-none opacity-0"}`}
        onClick={sideBar}
        aria-hidden="true"
      />

      <div
        className={`fixed top-0 right-0 z-49 h-full w-full sm:w-105 bg-white shadow-2xl overflow-y-auto
        transform transition-transform duration-300 ease-out
        ${visible ? "translate-x-0" : "translate-x-full"}
      `}
      >
        <div className="flex items-center h-[10vh] justify-between px-5 py-4 border-b border-gray-200 bg-linear-to-r from-indigo-600 to-blue-600 text-white">
          <div className="min-w-0">
            <p className="text-xs opacity-90">Painel</p>
            <h2 className="text-lg font-bold truncate">Lista de agendamentos</h2>
          </div>

          <button
            type="button"
            onClick={sideBar}
            className="rounded-xl p-2 hover:bg-white/10 focus:outline-none focus:ring-2 focus:ring-white/40"
            aria-label="Fechar"
            title="Fechar"
          >
            ✕
          </button>
        </div>

        <div className="h-[90vh] flex flex-col">
          {apiResponse && (
            <div className="mt-3 rounded-xl border border-blue-200 bg-blue-50 px-4 py-3 text-blue-700 font-semibold">{apiResponse}</div>
          )}

          <div className="overflow-y-auto h-[80vh] px-5 py-4">
            {listaDeAgendamentos.length === 0 ? (
              <div className="rounded-2xl border border-gray-200 bg-gray-50 p-4 text-gray-600">
                <p className="font-semibold">Nenhum agendamento na lista.</p>
                <p className="text-sm mt-1">Adicione um agendamento no formulário para ele aparecer aqui.</p>
              </div>
            ) : (
              <div className="flex flex-col gap-3">
                {listaDeAgendamentos.map((agendamento, index) => (
                  <div
                    key={index + 1}
                    className="rounded-2xl border border-gray-200 bg-white p-4 shadow-sm hover:shadow-md transition"
                  >
                    <div className="flex items-start justify-between gap-3">
                      <div className="min-w-0">
                        <p className="text-xs font-semibold text-gray-500">Sala</p>
                        <p className="text-base font-bold text-indigo-700 truncate">{agendamento.SalaName}</p>

                        <div className="mt-2 flex items-center gap-2 text-sm font-semibold">
                          <span className="rounded-lg bg-green-50 text-green-700 border border-green-200 px-2 py-1">
                            {agendamento.horarioInicio}
                          </span>
                          <span className="text-gray-400">—</span>
                          <span className="rounded-lg bg-red-50 text-red-700 border border-red-200 px-2 py-1">
                            {agendamento.horarioTermino}
                          </span>
                          <span className="text-gray-400">—</span>
                          <span className="text-gray-500">Data: {FormatDate(agendamento.data)}</span>
                        </div>

                        <p className="mt-3 text-sm text-gray-700 wrap-break-word">📝 {agendamento.descricao}</p>
                      </div>

                      <button
                        className="shrink-0 rounded-xl border border-gray-200 bg-gray-50 p-2.5
                                 hover:bg-red-50 hover:border-red-200 transition cursor-pointer"
                        type="button"
                        title="Remover"
                        onClick={() => removerAgendamentoLista(agendamento)}
                      >
                        <Trash2 className="w-5 h-5 text-gray-700" />
                      </button>
                    </div>
                  </div>
                ))}
              </div>
            )}

            {listaDeAgendamentosConflitados.length > 0 && (
              <div className="mt-6 rounded-2xl border border-red-200 bg-red-50 p-4">
                <div className="flex items-center justify-between mb-3">
                  <h3 className="text-red-700 font-bold">⚠️ Agendamentos conflitados</h3>
                  <span className="text-xs font-bold text-red-700 bg-red-100 rounded-full px-3 py-1">
                    {listaDeAgendamentosConflitados.length}
                  </span>
                </div>

                <div className="flex flex-col gap-2">
                  {listaDeAgendamentosConflitados.map((agendamento, index) => (
                    <div
                      key={index + 1}
                      className="rounded-xl border border-red-200 bg-white p-3"
                    >
                      <p className="font-bold text-gray-900">{agendamento.salaName}</p>
                      <p className="text-sm font-semibold text-gray-700 mt-1">
                        Horário: {FormatTime(agendamento.horarioInicio)} - {FormatTime(agendamento.horarioTermino)} | Data:{" "}
                        {FormatDate(agendamento.data)}
                      </p>
                      <p className="text-sm text-gray-700 mt-1 wrap-break-word">📝 {agendamento.descricao}</p>
                      <button
                        type="button"
                        className="w-full mt-2 inline-flex items-center justify-center gap-2 rounded-xl px-4 py-2 font-semibold
                                 bg-yellow-600 text-white shadow-sm hover:bg-yellow-700 active:scale-[0.99]
                                 transition"
                        onClick={() => {
                          const confirmado = globalThis.confirm(
                            "Criar interesse em um agendamento nâo quer dizer que você irá conseguir o horário, mas aumenta as chances de conseguir ele caso o horário fique disponível! Deseja criar um interesse para esse agendamento?",
                          );
                          if (confirmado) lidarCriarDesejoAgendamento(agendamento);
                        }}
                      >
                        Criar interesse de agendamento
                      </button>
                    </div>
                  ))}
                </div>
              </div>
            )}
          </div>

          <div className="px-5 py-4 border-t border-gray-200 bg-white">
            <button
              className="w-full inline-flex items-center justify-center gap-2 rounded-xl px-5 py-3 font-bold
                       bg-green-500 text-white shadow-sm hover:bg-green-600 active:scale-[0.99]
                       transition disabled:opacity-60 disabled:cursor-not-allowed"
              type="button"
              disabled={listaDeAgendamentos.length === 0 || isPending}
              onClick={lidarAgendamento}
            >
              ✅ AGENDAR SALAS
            </button>

            {listaDeAgendamentos.length === 0 && (
              <p className="mt-2 text-xs text-gray-500 text-center">Adicione pelo menos 1 item na lista para agendar.</p>
            )}
          </div>
        </div>
      </div>
    </div>
  );

  return (
    <div className="page-container">
      <div className="w-full">
        <section className="bg-white shadow-sm ring-1 ring-black/5 overflow-hidden">
          <div className="bg-linear-to-r from-blue-500 to-indigo-600 px-4 sm:px-6 py-4">
            <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-3">
              <div className="text-white">
                <p className="text-sm opacity-90">Filtros</p>
                <p className="font-semibold text-base sm:text-lg">Buscar disponibilidade de sala</p>
              </div>

              <button
                className="inline-flex items-center justify-center gap-2 rounded-xl px-5 py-2.5 font-semibold
                         bg-green-500 text-white shadow-sm hover:bg-green-600 active:scale-[0.99]
                         transition disabled:opacity-60 disabled:cursor-not-allowed"
                type="button"
                onClick={() => lidarBuscarAgendamentosSala()}
              >
                🔍 Buscar
              </button>
            </div>
          </div>

          <div className="px-4 sm:px-6 py-5">
            {alertaSomSala ? somModal : null}

            <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
              <div className="flex flex-col gap-2">
                <p className="text-sm font-semibold text-gray-800">📅 Data</p>
                <input
                  className="w-full bg-white border border-gray-300 rounded-xl px-3 py-2 text-center shadow-sm
                           focus:ring-2 focus:ring-blue-400 focus:outline-none"
                  type="date"
                  title="Selecione a data"
                  value={agendamento.data}
                  onChange={(e) => setAgendamento({ ...agendamento, data: e.target.value })}
                />
              </div>
              <div className="flex flex-col gap-2">
                <p className="text-sm font-semibold text-gray-800">🏫 Sala</p>
                <select
                  title="Selecione a sala"
                  className="w-full bg-white border border-gray-300 rounded-xl px-3 py-2 text-center shadow-sm
                           focus:ring-2 focus:ring-blue-400 focus:outline-none"
                  value={agendamento.SalaName}
                  onChange={(e) => setAgendamento({ ...agendamento, SalaName: e.target.value })}
                >
                  <option
                    value=""
                    disabled
                  >
                    Selecione uma sala
                  </option>
                  {salasCadastradas.map((s) => (
                    <option
                      key={s.id}
                      value={s.salaName}
                    >
                      {s.salaName}
                    </option>
                  ))}
                </select>
              </div>

              {buscado ? (
                <>
                  <div className="flex flex-col gap-2">
                    <p className="text-sm font-semibold text-gray-800">⏰ Início</p>
                    <input
                      className="w-full bg-white border border-gray-300 rounded-xl px-3 py-2 text-center shadow-sm
                               focus:ring-2 focus:ring-blue-400 focus:outline-none"
                      type="time"
                      title="Horário de início"
                      value={agendamento.horarioInicio}
                      onChange={(e) => setAgendamento({ ...agendamento, horarioInicio: e.target.value })}
                    />
                  </div>

                  <div className="flex flex-col gap-2">
                    <p className="text-sm font-semibold text-gray-800">⏰ Término</p>
                    <input
                      className="w-full bg-white border border-gray-300 rounded-xl px-3 py-2 text-center shadow-sm
                               focus:ring-2 focus:ring-blue-400 focus:outline-none"
                      type="time"
                      title="Horário de término"
                      value={agendamento.horarioTermino}
                      onChange={(e) => setAgendamento({ ...agendamento, horarioTermino: e.target.value })}
                    />
                  </div>
                </>
              ) : (
                <div className="hidden lg:block lg:col-span-2" />
              )}
            </div>

            {buscado && (
              <div className="mt-4 flex flex-col sm:flex-row sm:items-center sm:justify-between gap-3">
                <div className="rounded-xl bg-gray-50 border border-gray-200 px-4 py-3">
                  <p className="text-sm font-semibold text-gray-800">🔈 Acompanhamento de som</p>
                  <p className="text-xs text-gray-600">Marque se você precisa de suporte/operador de som.</p>
                </div>

                <label className="inline-flex items-center gap-2 rounded-xl bg-white px-4 py-3 border border-gray-200 shadow-sm cursor-pointer">
                  <input
                    className="w-5 h-5 cursor-pointer accent-indigo-600"
                    type="checkbox"
                    title="Acompanhamento de som"
                    checked={agendamento.som}
                    onChange={() => {
                      setAgendamento({ ...agendamento, som: !agendamento.som });
                      setAlertaSomSala(!agendamento.som);
                    }}
                  />
                  <span className="text-sm font-semibold text-gray-800">Precisa de som</span>
                </label>
              </div>
            )}

            {apiBuscaResponse && (
              <div className="mt-4 rounded-xl border border-blue-200 bg-blue-50 px-4 py-3 text-blue-700 font-semibold">
                {apiBuscaResponse}
              </div>
            )}

            {mensagemError && (
              <div className="mt-4 rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-red-700 font-semibold">{mensagemError}</div>
            )}
          </div>
        </section>

        {buscado && (
          <section className="mt-6 rounded-2xl bg-white shadow-sm ring-1 ring-black/5 overflow-hidden">
            <div className="px-4 sm:px-6 py-4 border-b border-gray-200">
              <p className="text-sm text-gray-500">Novo item</p>
              <h2 className="text-lg sm:text-xl font-bold text-gray-900">✍️ Descrição do agendamento</h2>
            </div>

            <div className="p-4 sm:p-6">
              <textarea
                className="w-full h-28 border border-gray-300 rounded-2xl resize-none p-3 shadow-sm
                         focus:outline-none focus:ring-2 focus:ring-blue-400 placeholder:text-gray-500"
                value={agendamento.descricao}
                onChange={(e) => setAgendamento({ ...agendamento, descricao: e.target.value })}
                placeholder="Ex: aula, prova, reunião, laboratório, responsável..."
              />

              <div className="mt-4 flex flex-col sm:flex-row gap-3 sm:items-center sm:justify-end">
                <button
                  className="inline-flex items-center justify-center gap-2 rounded-xl px-5 py-2.5 font-semibold
                           bg-blue-600 text-white shadow-sm hover:bg-blue-700 active:scale-[0.99]
                           transition w-full sm:w-auto"
                  type="button"
                  onClick={() => adicionarAgendamentoLista(agendamento)}
                >
                  ➕ Colocar na lista
                </button>
              </div>
            </div>
          </section>
        )}

        {buscado && (
          <section className="mt-6 rounded-2xl bg-white shadow-sm ring-1 ring-black/5 overflow-hidden">
            <div className="px-4 sm:px-6 py-4 border-b border-gray-200 flex items-center justify-between">
              <div>
                <p className="text-sm text-gray-500">Agenda</p>
                <h2 className="text-lg sm:text-xl font-bold text-gray-900">📌 Salas agendadas no dia</h2>
              </div>
              <span className="text-xs font-semibold text-gray-600 bg-gray-100 rounded-full px-3 py-1">
                {(salasAgendadasDia ?? []).length} registros
              </span>
            </div>

            <div className="p-4 sm:p-6 max-h-[60vh] overflow-y-auto">
              {(salasAgendadasDia ?? []).length > 0 ? (
                <div className="grid grid-cols-1 lg:grid-cols-2 gap-4">
                  {(salasAgendadasDia ?? []).map((agendamentos) => (
                    <div
                      key={agendamentos.id}
                      className="rounded-2xl border border-gray-200 bg-linear-to-r from-indigo-50 to-indigo-100
                               p-4 shadow-sm hover:shadow-md transition"
                    >
                      <div className="flex items-start justify-between gap-3">
                        <div className="min-w-0">
                          {adm && <p className="text-xs font-bold text-orange-700">🆔 {agendamentos.id}</p>}
                          <p className="text-sm text-gray-600">Sala</p>
                          <p className="text-lg font-bold text-indigo-700 truncate">{agendamentos.salaName}</p>

                          <p className="mt-2 text-sm text-gray-800 font-medium">👤 {formatName(agendamentos.funcionarioName)}</p>
                        </div>

                        <div className="shrink-0 rounded-xl bg-white/60 border border-indigo-200 px-3 py-2 text-xs font-bold text-gray-700">
                          <p className="text-gray-500">Horário</p>
                          <p className="text-green-600">{FormatTime(agendamentos.horarioInicio)}</p>
                          <p className="text-red-600">{FormatTime(agendamentos.horarioTermino)}</p>
                        </div>
                      </div>

                      <div className="mt-3">
                        <p className="text-xs font-semibold text-gray-500">Descrição</p>
                        <p className="text-sm text-gray-800 italic">📝 {agendamentos.descricao}</p>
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
          </section>
        )}
      </div>

      {openSideBarAgendamentos ? null : (
        <div className="fixed bottom-6 right-6 z-50">
          <button
            className="relative w-14 h-14 rounded-full bg-indigo-600 hover:bg-indigo-700 text-white
                   shadow-lg transition focus:outline-none focus:ring-4 focus:ring-indigo-300
                   flex items-center justify-center"
            type="button"
            title="Lista de agendamentos"
            onClick={sideBar}
          >
            <List />
            {listaDeAgendamentos.length > 0 && (
              <span className="absolute -top-2 -right-2 bg-red-500 text-white text-xs font-bold rounded-full w-6 h-6 flex items-center justify-center">
                {listaDeAgendamentos.length}
              </span>
            )}
          </button>
        </div>
      )}

      {openSideBarAgendamentos && sideBarAgendamentos}

      {loading || isPending ? <AppLoader /> : null}
    </div>
  );
}
