"use client";

import { useEffect, useState } from "react";
import { useUserContext } from "@/context/userContext";
import { DiaBloqueado } from "@/types/bloqueios/diaBloqueado";
import { AgendamentoResponse, Sala } from "@/types/salas/sala";
import CriarAlertaModal from "@/components/ui/modalCriarAlerta";
import { ModalEditarFuncionarioProps, ModalItem, ModalOpen } from "@/types/components/componentes";
import ModalErro from "@/components/ui/modalError";
import { AgendamentoNotebookResponse, NotebooksType } from "@/types/notebooks/notebook";
import ModalCadastraSala from "@/components/ui/modalCadastraSala";
import ModalCriarNotebook from "@/components/ui/modalCriarNotebook";
import ModalDispositivoDiverso from "@/components/ui/modalDispositivoDiverso";
import { FuncionarioReturn } from "@/types/usuarios/usuario";
import ModalEditarFuncionario from "@/components/ui/modalEditarFuncionario";
import ModalCriarBloqueio from "@/components/ui/modalCriarBloqueio";
import FuncaoComponent from "./funcaoComponent";
import { AgendamentoDispositivoDiversoResponse, DispositivoDiverso } from "@/types/dispositivosDiversos/dispositivoDiverso";
import { useBuscarAlertas } from "@/hooks/reactQuery/Alertas/useBuscarAlertas";
import { useDeletarAlerta } from "@/hooks/reactQuery/Alertas/useDeletarAlerta";
import { useBuscarDiasBloqueados } from "@/hooks/reactQuery/DiasBloqueados/useBuscarDiasBloqueados";
import { useDeletarDiaBloqueado } from "@/hooks/reactQuery/DiasBloqueados/useDeletarDiaBloqueado";
import { useBuscarFuncionario } from "@/hooks/reactQuery/Funcionarios/useBuscarFuncionario";
import { useBuscarAgendamentosSalasFuncionario } from "@/hooks/reactQuery/Salas/useBuscarAgendamentosSalasFuncionario";
import { useBuscarSalasAtivas } from "@/hooks/reactQuery/Salas/buscarSalasAtivas";
import { useDeletarAgendamentoSalaAdministrador } from "@/hooks/reactQuery/Salas/useDeletarAgendamentoSalaAdministrador";
import { useDeletarSala } from "@/hooks/reactQuery/Salas/useDeletarSala";
import { useBuscarNotebooksAgendadosAtivos } from "@/hooks/reactQuery/notebooks/useBuscarNotebooksAgendadosAtivos";
import { useBuscarNotebooksNoSistema } from "@/hooks/reactQuery/notebooks/useBuscarNotebooksNoSistema";
import { useDeletarAgendamentoNotebookAdministrador } from "@/hooks/reactQuery/notebooks/useDeletarAgendamentoNotebookAdministrador";
import { useDeletarNotebook } from "@/hooks/reactQuery/notebooks/useDeletarNotebook";
import { useMudarEstadoNotebook } from "@/hooks/reactQuery/notebooks/useMudarEstadoNotebook";
import { useBuscarAgendamentosDispositivosDiversosAtivos } from "@/hooks/reactQuery/dispositivosDiversos/useBuscarAgendamentosDispositivosDiversosAtivos";
import { useBuscarDispositivosDiversosNoSistema } from "@/hooks/reactQuery/dispositivosDiversos/useBuscarDispositivosDiversosNoSistema";
import { useDeletarAgendamentoDispositivoDiversoAdministrador } from "@/hooks/reactQuery/dispositivosDiversos/useDeletarAgendamentoDispositivoDiversoAdministrador";
import { useDeletarDispositivoDiverso } from "@/hooks/reactQuery/dispositivosDiversos/useDeletarDispositivoDiverso";
import { CriarDataLocal, FormatDate, FormatTime, FormatDateTime } from "@/utils/formatFunctions";
import { toast } from "react-toastify";

export default function Configuracoes() {
  const { email } = useUserContext();

  const [loading, setLoading] = useState<boolean>(false);
  const [diasBloqueados, setDiasBloqueados] = useState<DiaBloqueado[]>([]);

  const [buscarAgendamentosSalasInput, setBuscarAgendamentosSalasInput] = useState<string>("");
  const [buscarAgendamentosNotebooksInput, setBuscarAgendamentosNotebooksInput] = useState<string>("");
  const [buscarAgendamentosDispositivosDiversosInput, setBuscarAgendamentosDispositivosDiversosInput] = useState<string>("");

  const [emailBuscarFuncionario, setEmailBuscarFuncionario] = useState<string>("");
  const [funcionario, setFuncionario] = useState<FuncionarioReturn>();

  const [agendamentosSalas, setAgendamentosSalas] = useState<AgendamentoResponse[]>([]);
  const [agendamentosNotebooks, setAgendamentosNotebooks] = useState<AgendamentoNotebookResponse[]>([]);
  const [agendamentosDispositivosDiversos, setAgendamentosDispositivosDiversos] = useState<AgendamentoDispositivoDiversoResponse[]>([]);

  const [salasAtivas, setSalasAtivas] = useState<Sala[]>([]);
  const [notebooksAtivos, setNotebooksAtivos] = useState<NotebooksType[]>([]);
  const [dispositivosDiversosAtivos, setDispositivosDiversosAtivos] = useState<DispositivoDiverso[]>([]);

  const [modalCriarAlerta, setModalCriarAlerta] = useState<ModalOpen>({ onClose: () => false, open: false });
  const [modalOpen, setModalOpen] = useState<ModalItem>({
    open: false,
    titulo: "",
    message: "",
    onClose: () => setModalOpen({ ...modalOpen, open: false }),
  });
  const [modalCriarSala, setModalCriarSala] = useState<ModalOpen>({ onClose: () => false, open: false });
  const [modalCriarNotebook, setModalCriarNotebook] = useState<ModalOpen>({ onClose: () => false, open: false });
  const [modalEditarFuncionario, setModalEditarFuncionario] = useState<ModalEditarFuncionarioProps>({
    onClose: () => false,
    open: false,
    funcionario: {} as FuncionarioReturn,
  });
  const [modalCriarBloqueio, setModalCriarBloqueio] = useState<ModalOpen>({ onClose: () => false, open: false });
  const [modalDispositivoDiverso, setModalDispositivoDiverso] = useState<{
    open: boolean;
    dispositivo: DispositivoDiverso | null;
  }>({ open: false, dispositivo: null });

  const { alertas, isLoading, isError } = useBuscarAlertas();
  const deletarAlerta = useDeletarAlerta();
  const { salas, refetch: atualizarSalas } = useBuscarSalasAtivas();
  const { notebooksAtivos: notebooksNoSistema, refetch: atualizarNotebooks } = useBuscarNotebooksNoSistema();
  const { dispositivosDiversos, refetch: atualizarDispositivosDiversos } = useBuscarDispositivosDiversosNoSistema();
  const { diasBloqueados: diasBloqueadosNoSistema, refetch: buscarBloquearDias } = useBuscarDiasBloqueados();
  const deletarDiaBloqueado = useDeletarDiaBloqueado();
  const buscarAgendamentosSalasFuncionario = useBuscarAgendamentosSalasFuncionario();
  const deletarAgendamentoSalaAdministrador = useDeletarAgendamentoSalaAdministrador();
  const buscarNotebooksAgendadosAtivos = useBuscarNotebooksAgendadosAtivos();
  const deletarAgendamentoNotebookAdministrador = useDeletarAgendamentoNotebookAdministrador();
  const buscarAgendamentosDispositivosDiversosAtivos = useBuscarAgendamentosDispositivosDiversosAtivos();
  const deletarAgendamentoDispositivoDiversoAdministrador = useDeletarAgendamentoDispositivoDiversoAdministrador();
  const deletarSala = useDeletarSala();
  const deletarNotebook = useDeletarNotebook();
  const deletarDispositivoDiverso = useDeletarDispositivoDiverso();
  const buscarFuncionario = useBuscarFuncionario();
  const mudarEstadoNotebook = useMudarEstadoNotebook();

  useEffect(() => {
    setSalasAtivas(salas);
  }, [salas]);

  useEffect(() => {
    setNotebooksAtivos(notebooksNoSistema);
  }, [notebooksNoSistema]);

  useEffect(() => {
    setDispositivosDiversosAtivos(dispositivosDiversos);
  }, [dispositivosDiversos]);

  useEffect(() => {
    setDiasBloqueados(diasBloqueadosNoSistema);
  }, [diasBloqueadosNoSistema]);

  async function lidarDeletarBloqueio(id: string): Promise<void> {
    try {
      const response = await deletarDiaBloqueado.mutateAsync({ email: email ?? "", id });
      if (response.sucesso) {
        toast.success("Bloqueio deletado com sucesso.");
        setDiasBloqueados((prevBloqueios) => prevBloqueios.filter((bloqueio) => bloqueio.id !== id));
      } else {
        toast.error("Erro ao deletar bloqueio. Tente novamente mais tarde.");
      }
    } catch (error) {
      console.error("Erro ao deletar bloqueio:", error);
      toast.error("Erro ao deletar bloqueio. Tente novamente mais tarde.");
    }
  }

  async function lidarBuscarAgendamentosSalas(input: string): Promise<void> {
    setLoading(true);

    try {
      if (!email) {
        setModalOpen({
          open: true,
          titulo: "Identificação de Usuário",
          message: "Erro ao identificar usuário. Faça login novamente.",
          onClose: () => setModalOpen({ ...modalOpen, open: false }),
        });
        return;
      }

      const response = await buscarAgendamentosSalasFuncionario.mutateAsync({ input });

      if (response.dados == null || response.dados.length === 0) {
        setAgendamentosSalas([]);
        return;
      }

      if (response.sucesso) {
        const agendamentos = response.dados.toSorted(
          (a, b) => CriarDataLocal(a.data).getTime() - CriarDataLocal(b.data).getTime() || a.horarioInicio.localeCompare(b.horarioInicio),
        );
        setAgendamentosSalas(agendamentos);
      }
    } catch (error) {
      console.error("Erro ao buscar agendamentos de salas:", error);
    } finally {
      setLoading(false);
    }
  }

  async function deletarAgendamentoSalas(id: number) {
    setLoading(true);

    try {
      const response = await deletarAgendamentoSalaAdministrador.mutateAsync({ id, admin: email ?? "" });
      if (response.sucesso) {
        toast.success("Agendamento deletado com sucesso.");
        lidarBuscarAgendamentosSalas(buscarAgendamentosSalasInput);
      } else {
        toast.error(response.mensagem || "Erro ao deletar agendamento. Tente novamente mais tarde.");
      }
    } catch (error) {
      console.error("Erro ao deletar agendamento de sala:", error);
      toast.error("Erro ao deletar agendamento. Tente novamente mais tarde.");
    } finally {
      setLoading(false);
    }
  }

  async function lidarBuscarAgendamentosNotebooks(input: string): Promise<void> {
    setLoading(true);

    try {
      const response = await buscarNotebooksAgendadosAtivos.mutateAsync({ input });

      if (!response.dados || response.dados.length === 0) {
        setAgendamentosNotebooks([]);
        return;
      }

      if (response.sucesso) {
        const agendamentos = response.dados?.toSorted((a, b) => {
          if (a.horarioInicio == null && b.horarioInicio == null) return 0;
          if (a.horarioInicio == null) return 1;
          if (b.horarioInicio == null) return -1;
          return a.horarioInicio.localeCompare(b.horarioInicio);
        });
        setAgendamentosNotebooks(agendamentos);
      }
    } catch (error) {
      console.error("Erro ao buscar agendamentos de notebooks:", error);
    } finally {
      setLoading(false);
    }
  }

  async function deletarAgendamentosNotebooks(id: number) {
    setLoading(true);

    try {
      const response = await deletarAgendamentoNotebookAdministrador.mutateAsync({ id, admin: email ?? "" });
      if (response.sucesso) {
        toast.success("Agendamento deletado com sucesso.");
        lidarBuscarAgendamentosNotebooks(buscarAgendamentosNotebooksInput);
      } else {
        toast.error(response.mensagem || "Erro ao deletar agendamento. Tente novamente mais tarde.");
      }
    } catch (error) {
      console.error("Erro ao deletar agendamento de notebook:", error);
      toast.error("Erro ao deletar agendamento. Tente novamente mais tarde.");
    } finally {
      setLoading(false);
    }
  }

  async function lidarBuscarAgendamentosDispositivosDiversos(input: string): Promise<void> {
    setLoading(true);

    try {
      const response = await buscarAgendamentosDispositivosDiversosAtivos.mutateAsync({ input });

      if (!response.dados || response.dados.length === 0) {
        setAgendamentosDispositivosDiversos([]);
        return;
      }

      if (response.sucesso) {
        const agendamentos = response.dados.toSorted(
          (a, b) => CriarDataLocal(a.data).getTime() - CriarDataLocal(b.data).getTime() || a.horarioInicio.localeCompare(b.horarioInicio),
        );
        setAgendamentosDispositivosDiversos(agendamentos);
      }
    } catch (error) {
      console.error("Erro ao buscar agendamentos de dispositivos diversos:", error);
    } finally {
      setLoading(false);
    }
  }

  async function deletarAgendamentosDispositivosDiversos(id: number) {
    setLoading(true);

    try {
      const response = await deletarAgendamentoDispositivoDiversoAdministrador.mutateAsync({ id, admin: email ?? "" });
      if (response.sucesso) {
        toast.success("Agendamento deletado com sucesso.");
        lidarBuscarAgendamentosDispositivosDiversos(buscarAgendamentosDispositivosDiversosInput);
      } else {
        toast.error(response.mensagem || "Erro ao deletar agendamento. Tente novamente mais tarde.");
      }
    } catch (error) {
      console.error("Erro ao deletar agendamento de dispositivo diverso:", error);
      toast.error("Erro ao deletar agendamento. Tente novamente mais tarde.");
    } finally {
      setLoading(false);
    }
  }

  async function deletarSalasAtivas(sala: string): Promise<void> {
    setLoading(true);

    try {
      const response = await deletarSala.mutateAsync({ sala });
      if (response.sucesso) {
        toast.success("Sala deletada com sucesso.");
        setSalasAtivas((prevSalas) => prevSalas.filter((s) => s.salaName !== sala));
      } else {
        toast.error(response.mensagem || "Erro ao deletar sala. Tente novamente mais tarde.");
      }
    } catch (error) {
      console.error("Erro ao deletar sala:", error);
      toast.error("Erro ao deletar sala. Tente novamente mais tarde.");
    } finally {
      setLoading(false);
    }
  }

  async function lidarDeletarNotebook(patrimonio: string): Promise<void> {
    setLoading(true);
    try {
      const response = await deletarNotebook.mutateAsync({ patrimonio });
      if (response.sucesso) {
        toast.success("Notebook deletado com sucesso.");
        setNotebooksAtivos((prevNotebooks) => prevNotebooks.filter((n) => n.patrimonio !== patrimonio));
      } else {
        toast.error(response.mensagem || "Erro ao deletar notebook. Tente novamente mais tarde.");
      }
    } catch (error) {
      console.error("Erro ao deletar notebook:", error);
      toast.error("Erro ao deletar notebook. Tente novamente mais tarde.");
    } finally {
      setLoading(false);
    }
  }

  async function lidarDeletarDispositivoDiverso(id: number): Promise<void> {
    setLoading(true);

    try {
      const response = await deletarDispositivoDiverso.mutateAsync({ id });
      if (response.sucesso) {
        toast.success("Dispositivo desativado com sucesso.");
        atualizarDispositivosDiversos();
      } else {
        toast.error(response.mensagem || "Erro ao desativar dispositivo. Tente novamente mais tarde.");
      }
    } catch (error) {
      console.error("Erro ao desativar dispositivo diverso:", error);
      toast.error("Erro ao desativar dispositivo. Tente novamente mais tarde.");
    } finally {
      setLoading(false);
    }
  }

  async function lidarBuscarFuncionario(emailBusca: string): Promise<void> {
    setLoading(true);

    if (!email) return;

    try {
      const response = await buscarFuncionario.mutateAsync({ email: emailBusca, admin: email });
      if (response.sucesso) {
        setFuncionario(response.dados ?? undefined);
      }
    } catch (error) {
      console.error("Erro ao buscar funcionário:", error);
    } finally {
      setLoading(false);
    }
  }

  async function lidarMudarEstadoNotebook(patrimonio: string, disponivel: boolean): Promise<void> {
    setLoading(true);
    try {
      const response = await mudarEstadoNotebook.mutateAsync({ patrimonio, disponivel });
      if (response.sucesso) {
        toast.success("Estado do notebook alterado com sucesso.");
        atualizarNotebooks();
      } else {
        toast.error(response.mensagem || "Erro ao mudar estado do notebook. Tente novamente mais tarde.");
      }
    } catch (error) {
      console.error("Erro ao mudar estado do notebook:", error);
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="page-container">
      <section className="section-card">
        <div className="section-header">
          <div>
            <h2 className="section-title">Alertas Ativos</h2>
            <p className="section-subtitle">Alertas sobre o sistema ou funcionalidades no geral</p>
          </div>
          <button
            className="action-button action-primary"
            type="button"
            onClick={() => setModalCriarAlerta({ open: true, onClose: () => setModalCriarAlerta({ ...modalCriarAlerta, open: false }) })}
          >
            Criar Alerta
          </button>
        </div>

        <div className="flex gap-4 overflow-x-auto max-w-full pb-3">
          {isLoading && (
            <div className="flex gap-4 overflow-x-auto max-w-full pb-3 p-2">
              <p className="section-subtitle">Carregando alertas...</p>
            </div>
          )}

          {!isLoading && alertas.length === 0 && (
            <div className="flex gap-4 overflow-x-auto max-w-full pb-3 p-2">
              <p className="section-subtitle">Nenhum alerta ativo encontrado.</p>
            </div>
          )}

          {isError && (
            <div className="flex gap-4 overflow-x-auto max-w-full pb-3 p-2">
              <p className="section-subtitle">Erro na busca de alertas.</p>
            </div>
          )}

          {!isLoading && (
            <div className="flex gap-4 overflow-x-auto max-w-full pb-3">
              {alertas.map((alerta) => (
                <div
                  key={alerta.id}
                  className="card-item"
                >
                  <p className="font-semibold text-indigo-700">{alerta.titulo}</p>
                  <p className="text-sm text-gray-600">{alerta.mensagem}</p>
                  <p className="text-xs text-gray-500 mt-2">
                    Criado por: <span className="font-medium">{alerta.criadoPor}</span>
                  </p>
                  <p className="text-xs text-gray-500">{FormatDateTime(alerta.criadoEm)}</p>
                  <button
                    className="action-button action-danger mt-3"
                    type="button"
                    onClick={() => deletarAlerta.mutate({ email: email ?? "", id: alerta.id })}
                    disabled={deletarAlerta.isPending}
                  >
                    {deletarAlerta.isPending ? "Deletando..." : "Deletar"}
                  </button>
                </div>
              ))}
            </div>
          )}
        </div>
      </section>

      <section className="section-card">
        <header className="section-header">
          <div>
            <h2 className="section-title">Bloqueios de data ativos</h2>
            <p className="section-subtitle">Datas e horários indisponíveis para agendamento</p>
          </div>

          <button
            className="action-button action-primary"
            type="button"
            onClick={() =>
              setModalCriarBloqueio({
                open: true,
                onClose: () =>
                  setModalCriarBloqueio({
                    ...modalCriarBloqueio,
                    open: false,
                  }),
              })
            }
          >
            Criar bloqueio
          </button>
        </header>

        <div className="flex gap-4 overflow-x-auto max-w-full pb-3">
          {diasBloqueados.length === 0 && !loading ? (
            <div className="flex p-2">
              <p className="section-subtitle">Nenhum bloqueio de data encontrado.</p>
            </div>
          ) : (
            <div className="flex gap-4 overflow-x-auto max-w-full pb-3">
              {diasBloqueados.map((bloqueio) => (
                <article
                  key={bloqueio.id}
                  className="card-item"
                >
                  <h3 className="font-semibold text-indigo-700">{bloqueio.motivo}</h3>

                  <div className="text-sm text-gray-600 space-y-1 mt-1">
                    <p>{FormatDate(bloqueio.data)}</p>

                    {bloqueio.dataFim && <p>Até {FormatDate(bloqueio.dataFim)}</p>}

                    {bloqueio.horaInicio && <p>Início: {FormatTime(bloqueio.horaInicio)}</p>}

                    {bloqueio.horaFim && <p>Fim: {FormatTime(bloqueio.horaFim)}</p>}
                  </div>

                  <footer className="mt-3 text-xs text-gray-500 space-y-1">
                    <p>
                      Criado por <span className="font-medium">{bloqueio.criadoPor}</span>
                    </p>

                    <p>{FormatDateTime(bloqueio.criadoEm)}</p>
                  </footer>

                  <button
                    className="action-button action-danger mt-4"
                    type="button"
                    onClick={() => lidarDeletarBloqueio(bloqueio.id)}
                  >
                    Deletar
                  </button>
                </article>
              ))}
            </div>
          )}
        </div>
      </section>

      <section className="section-card">
        <header className="section-header">
          <div className="flex justify-center items-center gap-5">
            <div>
              <h2 className="section-title">Agendamentos Ativos – Salas</h2>
              <p className="section-subtitle">Agendamentos de salas ativos no sistema</p>
            </div>
          </div>

          <button
            className="action-button action-primary"
            type="button"
            title="Buscar agendamentos de salas"
            onClick={() => lidarBuscarAgendamentosSalas(buscarAgendamentosSalasInput)}
          >
            Buscar
          </button>
        </header>

        <div className="flex items-center gap-2 mb-4">
          <input
            type="text"
            placeholder="Buscar por email ou ID"
            className="input-default"
            value={buscarAgendamentosSalasInput}
            onChange={(e) => setBuscarAgendamentosSalasInput(e.target.value)}
          />
        </div>

        <div className="flex gap-4 overflow-x-auto max-w-full pb-3">
          {agendamentosSalas.length === 0 && !loading ? (
            <div className="flex p-2">
              <p className="section-subtitle">Nenhum agendamento de sala encontrado.</p>
            </div>
          ) : (
            <div className="flex gap-4 overflow-x-auto max-w-full pb-3">
              {agendamentosSalas.map((agendamento) => (
                <article
                  key={agendamento.id}
                  className="card-item"
                >
                  <p className="font-medium">ID: {agendamento.id}</p>

                  <p className="font-medium">Sala: {agendamento.salaName}</p>

                  <p className="font-medium">Data: {FormatDate(agendamento.data)}</p>

                  <p className="font-medium">Início: {FormatTime(agendamento.horarioInicio)}</p>

                  <p className="font-medium">Fim: {FormatTime(agendamento.horarioTermino)}</p>

                  <button
                    className="action-button action-danger mt-4"
                    type="button"
                    onClick={() => deletarAgendamentoSalas(agendamento.id)}
                  >
                    Deletar
                  </button>
                </article>
              ))}
            </div>
          )}
        </div>

        <header className="section-header">
          <div>
            <h2 className="section-title">Agendamentos Ativos – Notebooks</h2>
            <p className="section-subtitle">Agendamentos de notebooks ativos no sistema</p>
          </div>

          <button
            className="action-button action-primary"
            type="button"
            title="Buscar agendamentos de notebooks"
            onClick={() => lidarBuscarAgendamentosNotebooks(buscarAgendamentosNotebooksInput)}
          >
            Buscar
          </button>
        </header>

        <div className="flex items-center gap-2 mb-4">
          <input
            type="text"
            placeholder="Buscar por email ou ID"
            className="input-default"
            value={buscarAgendamentosNotebooksInput}
            onChange={(e) => setBuscarAgendamentosNotebooksInput(e.target.value)}
          />
        </div>

        <div className="flex gap-4 overflow-x-auto max-w-full pb-3">
          {agendamentosNotebooks.length === 0 && !loading ? (
            <div className="flex p-2">
              <p className="section-subtitle">Nenhum agendamento de notebook encontrado.</p>
            </div>
          ) : (
            <div className="flex gap-4 overflow-x-auto max-w-full pb-3">
              {agendamentosNotebooks.map((agendamento) => (
                <article
                  key={agendamento.id}
                  className="card-item"
                >
                  <p className="font-medium">ID: {agendamento.id}</p>

                  <p className="font-medium">Patrimônio: {agendamento.notebookPatrimonio}</p>

                  <p className="font-medium">Data: {FormatDate(agendamento.data)}</p>

                  {agendamento.dataEntrega ? (
                    <p className="font-medium">Data de entrega: {FormatDate(agendamento.dataEntrega)}</p>
                  ) : (
                    <p className="font-medium">
                      Horário: {FormatTime(agendamento.horarioInicio)} – {FormatTime(agendamento.horarioTermino)}
                    </p>
                  )}

                  <button
                    className="action-button action-danger mt-4"
                    type="button"
                    onClick={() => deletarAgendamentosNotebooks(agendamento.id)}
                  >
                    Deletar
                  </button>
                </article>
              ))}
            </div>
          )}
        </div>

        <header className="section-header">
          <div>
            <h2 className="section-title">Agendamentos Ativos – Dispositivos Diversos</h2>
            <p className="section-subtitle">Agendamentos de dispositivos diversos ativos no sistema</p>
          </div>

          <button
            className="action-button action-primary"
            type="button"
            title="Buscar agendamentos de dispositivos diversos"
            onClick={() => lidarBuscarAgendamentosDispositivosDiversos(buscarAgendamentosDispositivosDiversosInput)}
          >
            Buscar
          </button>
        </header>

        <div className="flex items-center gap-2 mb-4">
          <input
            type="text"
            placeholder="Buscar por email ou ID"
            className="input-default"
            value={buscarAgendamentosDispositivosDiversosInput}
            onChange={(e) => setBuscarAgendamentosDispositivosDiversosInput(e.target.value)}
          />
        </div>

        <div className="flex gap-4 overflow-x-auto max-w-full pb-3">
          {agendamentosDispositivosDiversos.length === 0 && !loading ? (
            <div className="flex p-2">
              <p className="section-subtitle">Nenhum agendamento de dispositivo diverso encontrado.</p>
            </div>
          ) : (
            <div className="flex gap-4 overflow-x-auto max-w-full pb-3">
              {agendamentosDispositivosDiversos.map((agendamento) => (
                <article
                  key={agendamento.id}
                  className="card-item"
                >
                  <p className="font-medium">ID: {agendamento.id}</p>

                  <p className="font-medium">Dispositivo: {agendamento.nome}</p>

                  <p className="font-medium">Patrimônio: {agendamento.patrimonio}</p>

                  <p className="font-medium">Data: {FormatDate(agendamento.data)}</p>

                  <p className="font-medium">
                    Horário: {FormatTime(agendamento.horarioInicio)} – {FormatTime(agendamento.horarioFim)}
                  </p>

                  <button
                    className="action-button action-danger mt-4"
                    type="button"
                    onClick={() => deletarAgendamentosDispositivosDiversos(agendamento.id)}
                  >
                    Deletar
                  </button>
                </article>
              ))}
            </div>
          )}
        </div>
      </section>

      <section className="section-card">
        <header className="section-header">
          <div>
            <h2 className="section-title">Funcionário Ativo</h2>
            <p className="section-subtitle">Consulta de funcionário por email</p>
          </div>

          <button
            className="action-button action-primary"
            type="button"
            title="Buscar funcionário"
            onClick={() => lidarBuscarFuncionario(emailBuscarFuncionario)}
          >
            Buscar
          </button>
        </header>

        <div className="flex items-center gap-2 mb-4">
          <input
            type="text"
            placeholder="Buscar por email"
            className="input-default"
            value={emailBuscarFuncionario}
            onChange={(e) => setEmailBuscarFuncionario(e.target.value)}
          />
        </div>

        {funcionario ? (
          <article className="bg-green-50 border border-green-200 rounded-xl p-5 shadow-sm max-w-sm">
            <h3 className="text-green-700 font-semibold mb-2">ID: {funcionario.id}</h3>

            <div className="space-y-1 text-sm">
              <p>
                <span className="font-medium">Administrador:</span> {funcionario.isAdmin ? "✅" : "❌"}
              </p>

              <p>
                <span className="font-medium">Ativo:</span> {funcionario.ativo ? "✅" : "❌"}
              </p>

              <p>
                <span className="font-medium">Email verificado:</span> {funcionario.emailVerified ? "✅" : "❌"}
              </p>

              <p>
                <span className="font-medium">Criado em:</span> {FormatDateTime(String(funcionario.dataCriacao))}
              </p>

              <p>
                <span className="font-medium">Alterado em:</span> {FormatDateTime(String(funcionario.dataAlteracao))}
              </p>
            </div>

            <button
              className="action-button mt-4 bg-yellow-500 text-white hover:bg-yellow-600"
              type="button"
              onClick={() =>
                setModalEditarFuncionario({
                  open: true,
                  funcionario: funcionario,
                  onClose: () =>
                    setModalEditarFuncionario({
                      ...modalEditarFuncionario,
                      open: false,
                      funcionario: {} as FuncionarioReturn,
                    }),
                })
              }
            >
              Editar funcionário
            </button>
          </article>
        ) : (
          <p className="section-subtitle">Nenhum funcionário encontrado.</p>
        )}
      </section>

      <FuncaoComponent />

      <section className="section-card">
        <header className="section-header">
          <div>
            <h2 className="section-title">Salas Ativas</h2>
            <p className="section-subtitle">Salas atualmente disponíveis no sistema</p>
          </div>

          <button
            type="button"
            className="action-button action-primary"
            onClick={() =>
              setModalCriarSala({
                open: true,
                onClose: () =>
                  setModalCriarSala({
                    ...modalCriarSala,
                    open: false,
                  }),
              })
            }
          >
            Adicionar nova sala
          </button>
        </header>

        <div className="flex gap-4 overflow-x-auto max-w-full pb-3">
          {salasAtivas.map((sala) => (
            <article
              key={sala.salaName}
              className="bg-green-50 border border-green-200 rounded-xl p-4 shadow-sm min-w-50 max-w-87.5 shrink-0"
            >
              <h3 className="text-green-700 font-semibold">{sala.salaName}</h3>

              <button
                className="action-button action-danger mt-4"
                type="button"
                onClick={() => deletarSalasAtivas(sala.salaName)}
              >
                Deletar
              </button>
            </article>
          ))}
        </div>
      </section>

      <section className="section-card">
        <header className="section-header">
          <div>
            <h2 className="section-title">Notebooks Ativos</h2>
            <p className="section-subtitle">Gerenciamento de notebooks disponíveis no sistema</p>
          </div>

          <button
            type="button"
            className="action-button action-primary"
            onClick={() =>
              setModalCriarNotebook({
                open: true,
                onClose: () =>
                  setModalCriarNotebook({
                    ...modalCriarNotebook,
                    open: false,
                  }),
              })
            }
          >
            Adicionar novo notebook
          </button>
        </header>

        <div className="flex gap-4 overflow-x-auto max-w-full pb-3">
          {notebooksAtivos.map((notebook) => (
            <article
              key={notebook.patrimonio}
              className={`min-w-50 max-w-87.5 p-4 rounded-xl shadow-sm border shrink-0 ${
                notebook.disponivel ? "bg-green-50 border-green-200" : "bg-orange-50 border-orange-200"
              }`}
            >
              <h3 className={`font-bold ${notebook.disponivel ? "text-green-700" : "text-orange-700"}`}>
                Patrimônio: {notebook.patrimonio}
              </h3>

              <div className="text-sm space-y-1 mt-1">
                <p>
                  <span className="font-medium">Observação:</span> {notebook.observacao}
                </p>

                <p>
                  <span className="font-medium">Modelo:</span> {notebook.model}
                </p>
              </div>

              <div className="flex gap-2 mt-4">
                <button
                  className="action-button action-danger w-full"
                  type="button"
                  onClick={() => lidarDeletarNotebook(notebook.patrimonio)}
                >
                  Deletar
                </button>

                <button
                  className={`action-button w-full text-white ${
                    notebook.disponivel ? "bg-orange-500 hover:bg-orange-600" : "bg-green-500 hover:bg-green-600"
                  }`}
                  type="button"
                  onClick={() => lidarMudarEstadoNotebook(notebook.patrimonio, !notebook.disponivel)}
                >
                  {notebook.disponivel ? "Desativar" : "Ativar"}
                </button>
              </div>
            </article>
          ))}
        </div>
      </section>

      <section className="section-card">
        <header className="section-header">
          <div>
            <h2 className="section-title">Dispositivos Diversos</h2>
            <p className="section-subtitle">Gerenciamento de dispositivos diversos disponíveis no sistema</p>
          </div>

          <button
            type="button"
            className="action-button action-primary"
            onClick={() => setModalDispositivoDiverso({ open: true, dispositivo: null })}
          >
            Adicionar novo dispositivo
          </button>
        </header>

        <div className="flex gap-4 overflow-x-auto max-w-full pb-3">
          {dispositivosDiversosAtivos.length === 0 && !loading ? (
            <div className="flex p-2">
              <p className="section-subtitle">Nenhum dispositivo diverso encontrado.</p>
            </div>
          ) : (
            <div className="flex gap-4 overflow-x-auto max-w-full pb-3">
              {dispositivosDiversosAtivos.map((dispositivo) => (
                <article
                  key={dispositivo.id}
                  className={`min-w-60 max-w-87.5 p-4 rounded-xl shadow-sm border shrink-0 ${
                    dispositivo.ativo ? "bg-green-50 border-green-200" : "bg-orange-50 border-orange-200"
                  }`}
                >
                  <h3 className={`font-bold ${dispositivo.ativo ? "text-green-700" : "text-orange-700"}`}>
                    Patrimônio: {dispositivo.patrimonio}
                  </h3>

                  <div className="text-sm space-y-1 mt-1">
                    <p>
                      <span className="font-medium">Nome:</span> {dispositivo.nome}
                    </p>

                    <p>
                      <span className="font-medium">Tipo:</span> {dispositivo.tipo}
                    </p>

                    <p>
                      <span className="font-medium">Descrição:</span> {dispositivo.descricao}
                    </p>
                  </div>

                  <div className="flex gap-2 mt-4">
                    <button
                      className="action-button w-full bg-yellow-500 text-white hover:bg-yellow-600"
                      type="button"
                      onClick={() => setModalDispositivoDiverso({ open: true, dispositivo })}
                    >
                      Editar
                    </button>

                    <button
                      className="action-button action-danger w-full"
                      type="button"
                      onClick={() => lidarDeletarDispositivoDiverso(dispositivo.id)}
                      disabled={!dispositivo.ativo}
                    >
                      {dispositivo.ativo ? "Desativar" : "Inativo"}
                    </button>
                  </div>
                </article>
              ))}
            </div>
          )}
        </div>
      </section>

      {modalCriarNotebook.open && (
        <ModalCriarNotebook
          onClose={() => {
            setModalCriarNotebook({ ...modalCriarNotebook, open: false });
            atualizarNotebooks();
          }}
        />
      )}
      {modalDispositivoDiverso.open && (
        <ModalDispositivoDiverso
          dispositivo={modalDispositivoDiverso.dispositivo}
          onClose={() => {
            setModalDispositivoDiverso({ open: false, dispositivo: null });
            atualizarDispositivosDiversos();
          }}
        />
      )}
      {modalCriarSala.open && (
        <ModalCadastraSala
          onClose={() => {
            setModalCriarSala({ ...modalCriarSala, open: false });
            atualizarSalas();
          }}
        />
      )}
      {modalCriarAlerta.open && (
        <CriarAlertaModal
          onClose={() => {
            setModalCriarAlerta({ ...modalCriarAlerta, open: false });
          }}
        />
      )}
      {modalCriarBloqueio.open && (
        <ModalCriarBloqueio
          onClose={() => {
            setModalCriarBloqueio({ ...modalCriarBloqueio, open: false });
            buscarBloquearDias();
          }}
        />
      )}
      {modalEditarFuncionario.open && (
        <ModalEditarFuncionario
          onClose={() => {
            setModalEditarFuncionario({ ...modalEditarFuncionario, open: false, funcionario: {} as FuncionarioReturn });
            lidarBuscarFuncionario(emailBuscarFuncionario);
          }}
          funcionario={modalEditarFuncionario.funcionario}
          open={modalEditarFuncionario.open}
        />
      )}
      {modalOpen.open && (
        <ModalErro
          open={modalOpen.open}
          titulo={modalOpen.titulo}
          message={modalOpen.message}
          onClose={modalOpen.onClose}
        />
      )}
    </div>
  );
}
