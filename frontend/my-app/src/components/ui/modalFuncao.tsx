import { useState } from "react";
import { CalendarDays, CheckCircle2, Clock, DoorOpen, FileText, X } from "lucide-react";
import { useBuscarDadosFuncao } from "@/hooks/reactQuery/Funcoes/useBuscarDadosFuncao";
import { ModalFuncaoType } from "@/types/components/componentes";
import { CriarDataLocal, FormatarDataEntrada } from "@/utils/formatFunctions";
import { DiaSemanaType } from "@/types/array/diaSemanaType";
import { AgendamentoSalasFuncaoType } from "@/types/agendamentos/agendamentosSalasFuncaoType";
import { useUserContext } from "@/context/userContext";
import { useAgendarSalaFuncao } from "@/hooks/reactQuery/Salas/useAgendarSalasFuncao";
import { AgendamentoResponse } from "@/types/salas/sala";
import ConfirmacaoApagarAgendamentosFuncao from "../Funcao/confirmacaoApagarAgendamentosFuncao";
import ModalAgendamentosConflitadosRelatorioFuncao from "./modalAgendamentosConflitadosRelatorioFuncao";
import ToastProvider from "@/providers/toastProvider";

const DIAS_SEMANA: DiaSemanaType[] = [
  { label: "Sábado", value: 6 },
  { label: "Domingo", value: 0 },
  { label: "Segunda", value: 1 },
  { label: "Terça", value: 2 },
  { label: "Quarta", value: 3 },
  { label: "Quinta", value: 4 },
  { label: "Sexta", value: 5 },
];

function gerarDatasPorDiasSelecionados(dataInicio: string, dataFim: string, diasSelecionados: number[]) {
  const datas: string[] = [];

  const dataAtual = CriarDataLocal(dataInicio);
  const dataFinal = CriarDataLocal(dataFim);

  while (dataAtual <= dataFinal) {
    const diaSemana = dataAtual.getDay();

    if (diasSelecionados.includes(diaSemana)) {
      datas.push(FormatarDataEntrada(dataAtual));
    }

    dataAtual.setDate(dataAtual.getDate() + 1);
  }

  return datas;
}

export default function ModalFuncao({ open, onClose, funcaoNome }: Readonly<ModalFuncaoType>) {
  const { email } = useUserContext();

  const [salaNome, setSalaNome] = useState<string>("");
  const [dataInicio, setDataInicio] = useState<string>("");
  const [dataFim, setDataFim] = useState<string>("");
  const [diasSelecionados, setDiasSelecionados] = useState<number[]>([]);
  const [horarioInicio, setHorarioInicio] = useState<string>("");
  const [horarioFim, setHorarioFim] = useState<string>("");
  const [descricao, setDescricao] = useState<string>("");
  const [erro, setErro] = useState<string>("");
  const [loading, setLoading] = useState<boolean>(false);
  const [agendamentosConflitados, setAgendamentosConflitados] = useState<AgendamentoResponse[]>([]);
  const [agendamentosConflitadosHorarios, setAgendamentosConflitadosHorarios] = useState<AgendamentoResponse[]>([]);

  const [modalApagarSalasAberto, setModalApagarSalasAberto] = useState(false);
  const [modalAgendamentosConflitadosRelatorio, setModalAgendamentosConflitadosRelatorio] = useState<boolean>(false);

  const { dadosFuncao } = useBuscarDadosFuncao(funcaoNome);
  const agendarSalas = useAgendarSalaFuncao();

  if (!open) return null;

  const salasPermitidas = dadosFuncao?.funcionarioFuncaoSala.salasPermitidas ?? [];

  const datasPrevistas =
    dataInicio && dataFim && diasSelecionados.length > 0 && dataFim >= dataInicio
      ? gerarDatasPorDiasSelecionados(dataInicio, dataFim, diasSelecionados)
      : [];

  function limparFormulario() {
    setSalaNome("");
    setDataInicio("");
    setDataFim("");
    setDiasSelecionados([]);
    setHorarioInicio("");
    setHorarioFim("");
    setDescricao("");
    setErro("");
  }

  function lidarFechar() {
    limparFormulario();
    onClose();
  }

  function lidarSelecaoDia(dia: number) {
    setDiasSelecionados((diasAtuais) => {
      if (diasAtuais.includes(dia)) {
        return diasAtuais.filter((diaAtual) => diaAtual !== dia);
      }

      return [...diasAtuais, dia];
    });
  }

  async function lidarAgendamento(): Promise<void> {
    setErro("");

    if (!email) {
      setErro("Usuário não autenticado. Faça login novamente.");
      return;
    }

    if (!dadosFuncao) {
      setErro("Não foi possível carregar os dados da função.");
      return;
    }

    if (!salaNome || !dataInicio || !dataFim || !horarioInicio || !horarioFim) {
      setErro("Preencha sala, datas e horários para criar o agendamento.");
      return;
    }

    if (diasSelecionados.length === 0) {
      setErro("Selecione pelo menos um dia da semana para o agendamento.");
      return;
    }

    if (dataFim < dataInicio) {
      setErro("A data final não pode ser menor que a data inicial.");
      return;
    }

    if (dataInicio === dataFim && horarioFim <= horarioInicio) {
      setErro("O horário final precisa ser maior que o horário inicial.");
      return;
    }

    if (descricao.length < 10 || descricao.length > 255 || !descricao.trim()) {
      setErro("A descrição deve ter entre 10 e 255 caracteres.");
      return;
    }

    const datasAgendamento = gerarDatasPorDiasSelecionados(dataInicio, dataFim, diasSelecionados);

    if (datasAgendamento.length === 0) {
      setErro("Nenhuma data encontrada para os dias selecionados nesse período.");
      return;
    }

    setLoading(true);

    const dadosAgendamento: AgendamentoSalasFuncaoType = {
      funcionarioEmail: email,
      funcaoNome,
      salaNome: salaNome,
      dataInicio,
      dataFim,
      datasAgendamento,
      horarioInicio,
      horarioFim,
      descricao,
    };

    try {
      const response = await agendarSalas.mutateAsync(dadosAgendamento);

      if (!response.sucesso) {
        setErro(response.mensagem);
        return;
      }

      const conflitosBloqueio = response.dados?.conflitados ?? [];
      const conflitosHorario = response.dados?.conflitosDeHorarios ?? [];

      if (conflitosBloqueio.length > 0) {
        setAgendamentosConflitados(conflitosBloqueio);
        setModalAgendamentosConflitadosRelatorio(true);
      }

      if (conflitosHorario.length > 0) {
        setAgendamentosConflitadosHorarios(conflitosHorario);
        setModalApagarSalasAberto(true);
      }

      limparFormulario();
      if (conflitosBloqueio.length === 0 && conflitosHorario.length === 0) {
        onClose();
      }
    } catch (error) {
      setErro(error instanceof Error ? error.message : "Erro ao criar agendamentos.");
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-4 backdrop-blur-sm">
      <div className="w-full max-w-lg overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-2xl">
        <div className="flex items-start justify-between gap-4 border-b border-slate-100 px-5 py-4">
          <div className="flex items-center gap-3">
            <div className="flex h-11 w-11 items-center justify-center rounded-xl bg-blue-100 text-blue-600">
              <CalendarDays size={21} />
            </div>

            <div>
              <h2 className="text-lg font-semibold text-slate-900">Agendar sala</h2>

              <p className="text-sm text-slate-500">
                Função: <span className="font-medium">{funcaoNome}</span>
              </p>
            </div>
          </div>

          <button
            type="button"
            title="Fechar"
            onClick={lidarFechar}
            disabled={loading}
            className="rounded-lg p-2 text-slate-500 transition hover:bg-slate-100 hover:text-slate-700 disabled:cursor-not-allowed disabled:opacity-60"
          >
            <X size={18} />
          </button>
        </div>

        <div onSubmit={lidarAgendamento}>
          <div className="max-h-[70vh] space-y-4 overflow-y-auto px-5 py-5">
            <div>
              <p className="mb-2 block text-sm font-medium text-slate-700">Sala</p>

              <div className="relative">
                <DoorOpen
                  size={18}
                  className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
                />

                <select
                  title="Selecione a sala"
                  value={salaNome}
                  onChange={(event) => setSalaNome(event.target.value)}
                  disabled={loading || salasPermitidas.length === 0}
                  className="w-full appearance-none rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100 disabled:cursor-not-allowed disabled:bg-slate-100"
                >
                  <option value="">{salasPermitidas.length > 0 ? "Selecione uma sala" : "Nenhuma sala disponível"}</option>

                  {salasPermitidas.map((sala) => (
                    <option
                      key={sala.salaId}
                      value={sala.sala.salaName}
                    >
                      {sala.sala.salaName}
                    </option>
                  ))}
                </select>
              </div>
            </div>

            <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
              <div>
                <p className="mb-2 block text-sm font-medium text-slate-700">Data de começo</p>

                <div className="relative">
                  <CalendarDays
                    size={18}
                    className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
                  />

                  <input
                    title="dataInicio"
                    type="date"
                    value={dataInicio}
                    onChange={(event) => setDataInicio(event.target.value)}
                    disabled={loading}
                    className="w-full rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100 disabled:cursor-not-allowed disabled:bg-slate-100"
                  />
                </div>
              </div>

              <div>
                <p className="mb-2 block text-sm font-medium text-slate-700">Até qual data</p>

                <div className="relative">
                  <CalendarDays
                    size={18}
                    className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
                  />

                  <input
                    title="dataFim"
                    type="date"
                    value={dataFim}
                    onChange={(event) => setDataFim(event.target.value)}
                    disabled={loading}
                    className="w-full rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100 disabled:cursor-not-allowed disabled:bg-slate-100"
                  />
                </div>
              </div>
            </div>

            <div>
              <div className="mb-2 flex items-center justify-between gap-3">
                <p className="block text-sm font-medium text-slate-700">Dias da semana</p>

                <span className="text-xs font-medium text-slate-500">
                  {diasSelecionados.length} selecionado
                  {diasSelecionados.length === 1 ? "" : "s"}
                </span>
              </div>

              <div className="grid grid-cols-2 gap-2 sm:grid-cols-4">
                {DIAS_SEMANA.map((dia) => {
                  const selecionado = diasSelecionados.includes(dia.value);

                  return (
                    <button
                      key={dia.value}
                      type="button"
                      onClick={() => lidarSelecaoDia(dia.value)}
                      disabled={loading}
                      className={`rounded-xl border px-3 py-2 text-sm font-medium transition disabled:cursor-not-allowed disabled:opacity-60 ${
                        selecionado
                          ? "border-green-500 bg-green-50 text-green-700 shadow-sm ring-4 ring-green-100"
                          : "border-slate-200 bg-white text-slate-600 hover:border-green-300 hover:bg-green-50/50 hover:text-green-700"
                      }`}
                    >
                      {dia.label}
                    </button>
                  );
                })}
              </div>

              <p className="mt-2 text-xs text-slate-500">
                O agendamento será criado somente nos dias escolhidos dentro do período informado.
              </p>

              {datasPrevistas.length > 0 ? (
                <div className="mt-3 rounded-xl border border-green-200 bg-green-50 px-3 py-2">
                  <p className="text-xs font-medium text-green-700">
                    {datasPrevistas.length} agendamento
                    {datasPrevistas.length === 1 ? "" : "s"} previsto
                    {datasPrevistas.length === 1 ? "" : "s"} nesse período.
                  </p>
                </div>
              ) : null}
            </div>

            <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
              <div>
                <p className="mb-2 block text-sm font-medium text-slate-700">Horário início</p>

                <div className="relative">
                  <Clock
                    size={18}
                    className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
                  />

                  <input
                    title="horarioInicio"
                    type="time"
                    value={horarioInicio}
                    onChange={(event) => setHorarioInicio(event.target.value)}
                    disabled={loading}
                    className="w-full rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm text-slate-800 outline-none 
                      transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100 disabled:cursor-not-allowed disabled:bg-slate-100"
                  />
                </div>
              </div>

              <div>
                <p className="mb-2 block text-sm font-medium text-slate-700">Horário fim</p>

                <div className="relative">
                  <Clock
                    size={18}
                    className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
                  />

                  <input
                    title="horarioFim"
                    type="time"
                    value={horarioFim}
                    onChange={(event) => setHorarioFim(event.target.value)}
                    disabled={loading}
                    className="w-full rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm text-slate-800 outline-none 
                    transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100 disabled:cursor-not-allowed disabled:bg-slate-100"
                  />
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

                <textarea
                  value={descricao}
                  onChange={(event) => setDescricao(event.target.value)}
                  disabled={loading}
                  placeholder="Ex: Reunião pedagógica, aula no laboratório, atendimento..."
                  className="min-h-24 w-full resize-none rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm 
                  text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100 
                    disabled:cursor-not-allowed disabled:bg-slate-100"
                />
              </div>
            </div>

            {erro ? (
              <div className="rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm font-medium text-red-700">{erro}</div>
            ) : null}
          </div>

          <div className="flex flex-col-reverse gap-3 border-t border-slate-100 px-5 py-4 sm:flex-row sm:justify-end">
            <button
              type="button"
              disabled={loading || salasPermitidas.length === 0}
              onClick={() => lidarAgendamento()}
              className="flex w-full items-center justify-center gap-2 rounded-xl bg-blue-600 px-4 py-2.5 text-sm font-medium text-white
               transition hover:bg-blue-700 disabled:cursor-not-allowed disabled:opacity-70 sm:w-auto"
            >
              <CheckCircle2 size={17} />
              {loading ? "Agendando..." : "Criar agendamento"}
            </button>
          </div>
        </div>
      </div>

      {modalApagarSalasAberto && (
        <ConfirmacaoApagarAgendamentosFuncao
          onClose={() => setModalApagarSalasAberto(false)}
          agendamentosConflitados={agendamentosConflitadosHorarios}
        />
      )}

      {modalAgendamentosConflitadosRelatorio && (
        <ModalAgendamentosConflitadosRelatorioFuncao
          onClose={() => setModalAgendamentosConflitadosRelatorio(false)}
          agendamentosConflitados={agendamentosConflitados}
        />
      )}

      <ToastProvider />
    </div>
  );
}
