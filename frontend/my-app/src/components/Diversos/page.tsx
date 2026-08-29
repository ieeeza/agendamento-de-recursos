"use client";

import { useEffect, useState } from "react";
import { useRouter } from "next/navigation";
import { useUserContext } from "@/context/userContext";
import AppLoader from "../images/logo";
import {
  AgendamentoDispositivoDiverso,
  AgendamentoDispositivoDiversoResponse,
  DispositivoDiverso,
} from "@/types/dispositivosDiversos/dispositivoDiverso";
import { useAgendarDispositivosDiversos } from "@/hooks/reactQuery/dispositivosDiversos/useAgendarDispositivosDiversos";
import { useBuscarAgendamentosDispositivosDiversosData } from "@/hooks/reactQuery/dispositivosDiversos/useBuscarAgendamentosDispositivosDiversosData";
import { useBuscarDispositivosDiversosDisponiveis } from "@/hooks/reactQuery/dispositivosDiversos/useBuscarDispositivosDiversosDisponiveis";
import { DataAtualEntrada, formatName, FormatTime } from "@/utils/formatFunctions";
import { toast } from "react-toastify";
import {
  validarBuscaDispositivosDiversosDisponiveis,
  validarListaAgendamentosDispositivosDiversos,
} from "@/Validation/agendamentoDispositivosDiversosValidation";

export default function Diversos() {
  const router = useRouter();
  const { email, adm } = useUserContext();

  const buscarAgendamentosData = useBuscarAgendamentosDispositivosDiversosData();
  const buscarDispositivosDisponiveis = useBuscarDispositivosDiversosDisponiveis();
  const agendarDispositivos = useAgendarDispositivosDiversos();

  const [agendamento, setAgendamento] = useState<AgendamentoDispositivoDiverso>({
    emailFuncionario: "",
    patrimonio: "",
    nome: "",
    data: "",
    descricao: "",
    horarioInicio: "",
    horarioFim: "",
    ativo: true,
  });
  const [buscado, setBuscado] = useState<boolean>(false);
  const [loading, setLoading] = useState<boolean>(false);
  const [apiResponse, setApiResponse] = useState<string>("");
  const [mensagemError, setMensagemError] = useState<string>("");
  const [dispositivosDisponiveis, setDispositivosDisponiveis] = useState<DispositivoDiverso[]>([]);
  const [dispositivosSelecionados, setDispositivosSelecionados] = useState<string[]>([]);
  const [agendamentosData, setAgendamentosData] = useState<AgendamentoDispositivoDiversoResponse[]>([]);

  useEffect(() => {
    if (!email) {
      if (email === null) return;

      toast.error("Acesso negado. Faça login para ter acesso a essa pagina.");
      router.push("/");
    }
  }, [email, router]);

  useEffect(() => {
    const today = DataAtualEntrada();
    setAgendamento((agendamentoAtual) => ({ ...agendamentoAtual, data: today }));
  }, []);

  useEffect(() => {
    if (!email) return;

    setAgendamento((agendamentoAtual) => ({ ...agendamentoAtual, emailFuncionario: email }));
  }, [email]);

  function limparResultados(): void {
    setApiResponse("");
    setMensagemError("");
    setDispositivosDisponiveis([]);
    setDispositivosSelecionados([]);
  }

  async function buscarAgendamentosDispositivosData(): Promise<void> {
    const response = await buscarAgendamentosData.mutateAsync({ data: agendamento.data });

    if (response.sucesso) {
      const agendamentosOrdenados = response.dados?.sort((a, b) => a.horarioInicio.localeCompare(b.horarioInicio)) || [];
      setAgendamentosData(agendamentosOrdenados);
    } else {
      setAgendamentosData([]);
      setApiResponse(response.mensagem || "Erro ao buscar agendamentos de dispositivos.");
    }
  }

  async function lidarBuscarDispositivos(): Promise<void> {
    limparResultados();

    const validacao = validarBuscaDispositivosDiversosDisponiveis(agendamento);
    if (!validacao.valido) {
      setMensagemError(validacao.mensagem);
      return;
    }

    setLoading(true);

    try {
      await buscarAgendamentosDispositivosData();

      const response = await buscarDispositivosDisponiveis.mutateAsync({
        data: agendamento.data,
        inicio: agendamento.horarioInicio,
        fim: agendamento.horarioFim,
      });

      if (response.sucesso) {
        setApiResponse(response.mensagem);
        setDispositivosDisponiveis(response.dados || []);
        setBuscado(true);
      } else {
        setMensagemError(response.mensagem || "Erro ao buscar dispositivos disponíveis.");
        setBuscado(true);
      }
    } finally {
      setLoading(false);
    }
  }

  async function lidarAgendarDispositivos(): Promise<void> {
    if (!email) {
      toast.error("Erro: Email do usuário não encontrado.");
      return;
    }

    const agendamentos: AgendamentoDispositivoDiverso[] = dispositivosSelecionados.map((patrimonio) => {
      const dispositivo = dispositivosDisponiveis.find((item) => item.patrimonio === patrimonio);

      return {
        emailFuncionario: email,
        patrimonio,
        nome: dispositivo?.nome ?? "",
        data: agendamento.data,
        descricao: agendamento.descricao,
        horarioInicio: agendamento.horarioInicio,
        horarioFim: agendamento.horarioFim,
        ativo: true,
      };
    });

    const validacao = validarListaAgendamentosDispositivosDiversos(agendamentos);
    if (!validacao.valido) {
      setMensagemError(validacao.mensagem);
      return;
    }

    setLoading(true);

    try {
      const response = await agendarDispositivos.mutateAsync({ agendamentos });

      if (response.sucesso) {
        setMensagemError("");
        setApiResponse(response.mensagem);
        setDispositivosSelecionados([]);
        await lidarBuscarDispositivos();
      } else {
        setMensagemError(response.mensagem || "Erro ao agendar dispositivo.");
      }
    } catch (error) {
      console.error("Erro ao agendar dispositivo:", error);
      setMensagemError("Erro ao agendar dispositivo.");
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="min-h-screen bg-gray-100">
      <div className="w-full">
        <section className="bg-white shadow-sm ring-1 ring-black/5 overflow-hidden">
          <div className="bg-linear-to-r from-blue-500 to-indigo-600 px-4 sm:px-6 py-4">
            <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-3">
              <div className="text-white">
                <p className="text-sm opacity-90">Filtros</p>
                <p className="font-semibold text-base sm:text-lg">Encontre dispositivos diversos disponíveis</p>
              </div>

              <button
                className="inline-flex items-center justify-center gap-2 rounded-xl px-5 py-2.5 font-semibold
                bg-green-500 text-white shadow-sm hover:bg-green-600 active:scale-[0.99]
                  transition disabled:opacity-60 disabled:cursor-not-allowed"
                type="button"
                onClick={lidarBuscarDispositivos}
                disabled={loading}
              >
                🔍 Buscar
              </button>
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
                  value={agendamento.data}
                  onChange={(e) => setAgendamento({ ...agendamento, data: e.target.value })}
                />
              </div>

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
                  value={agendamento.horarioFim}
                  onChange={(e) => setAgendamento({ ...agendamento, horarioFim: e.target.value })}
                />
              </div>
            </div>

            {mensagemError && (
              <div className="mt-4 rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-red-700 font-semibold">{mensagemError}</div>
            )}
            {apiResponse && (
              <div className="mt-4 rounded-xl border border-blue-200 bg-blue-50 px-4 py-3 text-blue-700 font-semibold">{apiResponse}</div>
            )}
          </div>
        </section>

        {buscado && (
          <section className="mt-6 grid grid-cols-1 lg:grid-cols-12 gap-6">
            <div className="lg:col-span-7">
              <div className="rounded-2xl bg-white shadow-sm ring-1 ring-black/5 overflow-hidden">
                <div className="px-4 sm:px-6 py-4 border-b border-gray-200 flex items-center justify-between">
                  <div>
                    <p className="text-sm text-gray-500">Disponibilidade</p>
                    <h2 className="text-lg sm:text-xl font-bold text-gray-900">📦 Dispositivos disponíveis</h2>
                  </div>
                  <span className="text-xs font-semibold text-gray-600 bg-gray-100 rounded-full px-3 py-1">
                    {dispositivosDisponiveis.length} encontrados
                  </span>
                </div>

                <div className="p-4 sm:p-6">
                  {dispositivosDisponiveis.length > 0 ? (
                    <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                      {dispositivosDisponiveis.map((dispositivo) => (
                        <div
                          key={dispositivo.id}
                          className="rounded-2xl border border-gray-200 bg-linear-to-r from-indigo-50 to-indigo-100
                                   p-4 shadow-sm hover:shadow-md transition"
                        >
                          <div className="flex items-start justify-between gap-3">
                            <div className="min-w-0">
                              <p className="text-sm text-gray-600">{dispositivo.tipo}</p>
                              <p className="text-lg font-bold text-indigo-700 truncate">{dispositivo.nome}</p>
                              <p className="text-xs font-semibold text-gray-500">Patrimônio: {dispositivo.patrimonio}</p>
                            </div>

                            <label className="inline-flex items-center gap-2 rounded-xl bg-white/60 px-3 py-2 border border-indigo-200 cursor-pointer">
                              <input
                                type="checkbox"
                                className="w-5 h-5 accent-indigo-600 rounded-md cursor-pointer"
                                title="Selecionar dispositivo"
                                checked={dispositivosSelecionados.includes(dispositivo.patrimonio)}
                                onChange={(e) => {
                                  if (e.target.checked) {
                                    setDispositivosSelecionados([...dispositivosSelecionados, dispositivo.patrimonio]);
                                  } else {
                                    setDispositivosSelecionados(dispositivosSelecionados.filter((p) => p !== dispositivo.patrimonio));
                                  }
                                }}
                              />
                              <span className="text-sm font-semibold text-gray-800">Selecionar</span>
                            </label>
                          </div>

                          <div className="mt-3">
                            <p className="text-xs font-semibold text-gray-600">Descrição</p>
                            <p className="text-sm text-gray-800">{dispositivo.descricao || "Nenhuma"}</p>
                          </div>
                        </div>
                      ))}
                    </div>
                  ) : (
                    <div className="rounded-xl bg-gray-50 border border-gray-200 p-4 text-gray-700 font-semibold">
                      Não há dispositivos disponíveis para o período especificado.
                    </div>
                  )}

                  <div className="mt-6 border-t border-gray-200 pt-5">
                    <p className="text-sm font-semibold text-gray-800">📝 Descrição do agendamento</p>

                    <textarea
                      className="mt-2 w-full h-28 border border-gray-300 rounded-2xl p-3 resize-none shadow-sm
                               focus:ring-2 focus:ring-blue-400 focus:outline-none"
                      placeholder="Ex: aula, reunião, evento, responsável..."
                      value={agendamento.descricao}
                      onChange={(e) => setAgendamento({ ...agendamento, descricao: e.target.value })}
                    />

                    <div className="mt-4 flex flex-col sm:flex-row gap-3 sm:items-center sm:justify-end">
                      <button
                        className="inline-flex items-center justify-center gap-2 rounded-xl px-5 py-2.5 font-bold
                                 bg-green-500 text-white shadow-sm hover:bg-green-600 active:scale-[0.99]
                                 transition disabled:opacity-60 disabled:cursor-not-allowed"
                        type="button"
                        onClick={lidarAgendarDispositivos}
                        disabled={loading || dispositivosSelecionados.length === 0}
                      >
                        ✅ Agendar
                      </button>
                    </div>
                  </div>
                </div>
              </div>
            </div>

            <div className="lg:col-span-5">
              <div className="rounded-2xl bg-white shadow-sm ring-1 ring-black/5 overflow-hidden">
                <div className="px-4 sm:px-6 py-4 border-b border-gray-200">
                  <p className="text-sm text-gray-500">Agenda do dia</p>
                  <h2 className="text-lg sm:text-xl font-bold text-gray-900">📑 Agendados para a data</h2>
                </div>

                <div className="p-4 sm:p-6 max-h-[70vh] overflow-y-auto">
                  {agendamentosData.length > 0 ? (
                    <div className="flex flex-col gap-3">
                      {agendamentosData.map((item) => (
                        <div
                          key={item.id}
                          className="rounded-2xl border border-gray-200 bg-white p-4 shadow-sm"
                        >
                          <div className="flex items-start justify-between gap-3">
                            <div className="min-w-0">
                              {adm && <p className="text-xs font-bold text-gray-400">ID: {item.id}</p>}

                              <p className="text-sm text-gray-600">Dispositivo</p>
                              <p className="text-base font-bold text-indigo-700">📦 {item.nome}</p>
                              <p className="text-xs font-semibold text-gray-500">Patrimônio: {item.patrimonio}</p>

                              <p className="mt-2 text-sm text-gray-700">
                                👤 <span className="font-semibold">Agendado por:</span> {formatName(item.emailFuncionario)}
                              </p>
                            </div>

                            <div className="shrink-0 rounded-xl bg-gray-50 border border-gray-200 px-3 py-2 text-xs font-bold text-gray-700">
                              <span className="text-gray-500">Horário</span>
                              <p className="text-green-600">{FormatTime(item.horarioInicio)}</p>
                              <p className="text-red-500">{FormatTime(item.horarioFim)}</p>
                            </div>
                          </div>

                          <div className="mt-3">
                            <p className="text-xs font-semibold text-gray-500">Descrição</p>
                            <p className="text-sm text-gray-800">📝 {item.descricao}</p>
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

      {(loading || agendarDispositivos.isPending) && <AppLoader />}
    </div>
  );
}
