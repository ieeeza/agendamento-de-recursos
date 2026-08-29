"use client";

import { AgendamentoResponse } from "@/types/salas/sala";
import { useCallback, useEffect, useState } from "react";
import { AgendamentoNotebookResponse } from "@/types/notebooks/notebook";
import { useRouter } from "next/navigation";
import ModalSucesso from "@/components/ui/modalSucesso";
import { useUserContext } from "@/context/userContext";
import { ModalItem } from "@/types/components/componentes";
import AppLoader from "../images/logo";
import { useBuscarAgendamentosSalasFuncionario } from "@/hooks/reactQuery/Salas/useBuscarAgendamentosSalasFuncionario";
import { useBuscarNotebooksAgendadosAtivos } from "@/hooks/reactQuery/notebooks/useBuscarNotebooksAgendadosAtivos";
import { useDeletarAgendamentoNotebook } from "@/hooks/reactQuery/notebooks/useDeletarAgendamentoNotebook";
import { useDeletarAgendamentoSala } from "@/hooks/reactQuery/Salas/useDeletarAgendamentoSala";
import { CriarDataLocal, FormatDate, FormatTime } from "@/utils/formatFunctions";
import { toast } from "react-toastify";

export default function Perfil() {
  const router = useRouter();

  const { email } = useUserContext();
  const { mutateAsync: buscarAgendamentosSalasFuncionario } = useBuscarAgendamentosSalasFuncionario();
  const { mutateAsync: buscarNotebooksAgendadosAtivos } = useBuscarNotebooksAgendadosAtivos();
  const { mutateAsync: deletarAgendamentoNotebook } = useDeletarAgendamentoNotebook();
  const { mutateAsync: deletarAgendamentoSala } = useDeletarAgendamentoSala();

  const [salasAgendadas, setSalasAgendadas] = useState<AgendamentoResponse[]>([]);
  const [notebooksAgendados, setNotebooksAgendados] = useState<AgendamentoNotebookResponse[]>([]);
  const [buscandoAgendamentosSalas, setBuscandoAgendamentosSalas] = useState<boolean>(false);
  const [buscandoAgendamentosNotebooks, setBuscandoAgendamentosNotebooks] = useState<boolean>(false);
  const [modalOpen, setModalOpen] = useState<ModalItem>({
    open: false,
    titulo: "",
    message: "",
    onClose: () => setModalOpen({ ...modalOpen, open: false }),
  });

  useEffect(() => {
    if (!email) {
      toast.error("Acesso negado. Faça login para ter acesso a essa pagina.");
      router.push("/");
    }
  }, [email, router]);

  const lidarBuscarAgendamentosSalas = useCallback(async (): Promise<void> => {
    setBuscandoAgendamentosSalas(true);

    try {
      if (!email) {
        router.push("/");
        throw new Error("Email do usuário não encontrado.");
      }

      const response = await buscarAgendamentosSalasFuncionario({ input: email });
      if (response.sucesso) {
        if (!response.dados || response.dados.length === 0) {
          setSalasAgendadas([]);
          setBuscandoAgendamentosSalas(false);
          return;
        }

        const salasOrdenadas = response.dados.toSorted(
          (a, b) => CriarDataLocal(a.data).getTime() - CriarDataLocal(b.data).getTime() || a.horarioInicio.localeCompare(b.horarioInicio),
        );

        setSalasAgendadas(salasOrdenadas);
        setBuscandoAgendamentosSalas(false);
      }
    } catch (error) {
      console.error("Erro ao buscar agendamentos de salas:", error);
      setBuscandoAgendamentosSalas(false);
    }
  }, [buscarAgendamentosSalasFuncionario, email, router]);

  const lidarBuscarAgendamentosNotebooks = useCallback(async (): Promise<void> => {
    setBuscandoAgendamentosNotebooks(true);

    try {
      if (!email) {
        router.push("/");
        throw new Error("Email do usuário não encontrado.");
      }

      const response = await buscarNotebooksAgendadosAtivos({ input: email });

      if (response.sucesso) {
        if (!response.dados || response.dados.length === 0) {
          setNotebooksAgendados([]);
          setBuscandoAgendamentosNotebooks(false);
          return;
        }

        const notebooksOrdenados = response.dados.toSorted((a, b) => {
          if (a.horarioInicio == null && b.horarioInicio == null) return 0;
          if (a.horarioInicio == null) return 1;
          if (b.horarioInicio == null) return -1;
          return a.horarioInicio.localeCompare(b.horarioInicio);
        });
        setNotebooksAgendados(notebooksOrdenados);
        setBuscandoAgendamentosNotebooks(false);
      }
    } catch (error) {
      console.error("Erro ao buscar agendamentos de notebooks:", error);
      setBuscandoAgendamentosNotebooks(false);
    }
  }, [buscarNotebooksAgendadosAtivos, email, router]);

  useEffect(() => {
    let mounted = true;

    async function buscarAgendamentos(): Promise<void> {
      await Promise.all([lidarBuscarAgendamentosSalas(), lidarBuscarAgendamentosNotebooks()]);
    }

    if (mounted) {
      buscarAgendamentos();
    }

    return () => {
      mounted = false;
    };
  }, [lidarBuscarAgendamentosNotebooks, lidarBuscarAgendamentosSalas]);

  async function lidarDeletarAgendamentoNotebook(id: number, email: string): Promise<void> {
    setBuscandoAgendamentosNotebooks(true);

    try {
      const response = await deletarAgendamentoNotebook({ id, email });
      if (response.sucesso) {
        await lidarBuscarAgendamentosNotebooks();
        setModalOpen({
          open: true,
          titulo: `${response.sucesso ? "Sucesso" : "Erro"}`,
          message: `${response.mensagem}`,
          onClose: () => setModalOpen({ ...modalOpen, open: false }),
        });
      } else {
        setModalOpen({
          open: true,
          titulo: `${response.sucesso ? "Sucesso" : "Erro"}`,
          message: `${response.mensagem}`,
          onClose: () => setModalOpen({ ...modalOpen, open: false }),
        });
      }
      setBuscandoAgendamentosNotebooks(false);
    } catch (error) {
      console.error("Erro ao deletar agendamento de notebook:", error);
      setBuscandoAgendamentosNotebooks(false);
    }
  }

  async function lidarDeletarAgendamentoSala(id: number, email: string): Promise<void> {
    setBuscandoAgendamentosSalas(true);

    try {
      const response = await deletarAgendamentoSala({ id, email });
      if (response.sucesso) {
        await lidarBuscarAgendamentosSalas();
        setModalOpen({
          open: true,
          titulo: `${response.sucesso ? "Sucesso" : "Erro"}`,
          message: `${response.mensagem}`,
          onClose: () => setModalOpen({ ...modalOpen, open: false }),
        });
      } else {
        setModalOpen({
          open: true,
          titulo: `${response.sucesso ? "Sucesso" : "Erro"}`,
          message: `${response.mensagem}`,
          onClose: () => setModalOpen({ ...modalOpen, open: false }),
        });
        setBuscandoAgendamentosSalas(false);
      }
    } catch (error) {
      console.error("Erro ao deletar agendamento de sala:", error);
      setBuscandoAgendamentosSalas(false);
    }
  }

  return (
    <div className="min-h-screen bg-slate-50 px-4 py-6 sm:px-6 lg:px-8">
      <div className="mx-auto flex w-full max-w-7xl flex-col gap-6 lg:flex-row">
        <section className="flex-1 overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-sm">
          <div className="border-b border-slate-100 bg-blue-50 px-5 py-4 sm:px-6">
            <h2 className="text-xl font-bold text-blue-700 sm:text-2xl">Notebooks</h2>
            <p className="mt-1 text-sm text-slate-500">Visualize e gerencie seus agendamentos de notebooks</p>
          </div>

          <div className="p-4 sm:p-6">
            {buscandoAgendamentosNotebooks ? (
              <AppLoader />
            ) : (
              <div className="max-h-[70vh] space-y-4 overflow-y-auto pr-1">
                {notebooksAgendados.length > 0 ? (
                  notebooksAgendados.map((notebook) => (
                    <div
                      key={notebook.id}
                      className="flex flex-col gap-4 rounded-2xl border border-slate-200 bg-slate-50 p-4 transition hover:border-blue-200 hover:shadow-md sm:flex-row sm:items-center sm:justify-between"
                    >
                      <div className="space-y-1 text-sm sm:text-base">
                        <p className="font-semibold text-slate-800">{notebook.notebookPatrimonio}</p>
                        <p className="text-slate-600">{notebook.descricao}</p>
                        <p className="text-slate-500">Data: {FormatDate(notebook.data)}</p>

                        {notebook.dataEntrega ? (
                          <p className="font-medium text-blue-600">Entrega: {FormatDate(notebook.dataEntrega)}</p>
                        ) : (
                          <p className="font-medium text-blue-600">
                            Horário: {FormatTime(notebook.horarioInicio)} - {FormatTime(notebook.horarioTermino)}
                          </p>
                        )}
                      </div>

                      <button
                        className="w-full rounded-xl border border-red-200 bg-red-50 px-4 py-2.5 text-sm font-semibold text-red-600 transition hover:bg-red-100 sm:w-auto"
                        type="button"
                        onClick={() => lidarDeletarAgendamentoNotebook(notebook.id, notebook.funcionarioName)}
                      >
                        Excluir
                      </button>
                    </div>
                  ))
                ) : (
                  <div className="rounded-2xl border border-dashed border-slate-300 bg-slate-50 px-4 py-10 text-center">
                    <p className="text-sm italic text-slate-500 sm:text-base">Você não tem nenhum agendamento de notebook.</p>
                  </div>
                )}
              </div>
            )}
          </div>
        </section>

        <section className="flex-1 overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-sm">
          <div className="border-b border-slate-100 bg-emerald-50 px-5 py-4 sm:px-6">
            <h2 className="text-xl font-bold text-emerald-700 sm:text-2xl">Salas</h2>
            <p className="mt-1 text-sm text-slate-500">Visualize e gerencie seus agendamentos de salas</p>
          </div>

          <div className="p-4 sm:p-6">
            {buscandoAgendamentosSalas ? (
              <AppLoader />
            ) : (
              <div className="max-h-[70vh] space-y-4 overflow-y-auto pr-1">
                {salasAgendadas.length > 0 ? (
                  salasAgendadas.map((sala) => (
                    <div
                      key={sala.id}
                      className="flex flex-col gap-4 rounded-2xl border border-slate-200 bg-slate-50 p-4 transition hover:border-emerald-200 hover:shadow-md sm:flex-row sm:items-center sm:justify-between"
                    >
                      <div className="space-y-1 text-sm sm:text-base">
                        <p className="font-semibold text-slate-800">{sala.salaName}</p>
                        <p className="text-slate-600">{sala.descricao}</p>
                        <p className="text-slate-500">Data: {FormatDate(sala.data)}</p>
                        <p className="font-medium text-emerald-600">
                          Horário: {FormatTime(sala.horarioInicio)} - {FormatTime(sala.horarioTermino)}
                        </p>
                      </div>

                      <button
                        className="w-full rounded-xl border border-red-200 bg-red-50 px-4 py-2.5 text-sm font-semibold text-red-600 transition hover:bg-red-100 sm:w-auto"
                        type="button"
                        onClick={() => lidarDeletarAgendamentoSala(sala.id, sala.funcionarioName)}
                      >
                        Excluir
                      </button>
                    </div>
                  ))
                ) : (
                  <div className="rounded-2xl border border-dashed border-slate-300 bg-slate-50 px-4 py-10 text-center">
                    <p className="text-sm italic text-slate-500 sm:text-base">Você não tem nenhum agendamento de sala.</p>
                  </div>
                )}
              </div>
            )}
          </div>
        </section>
      </div>

      {modalOpen.open && (
        <ModalSucesso
          open={modalOpen.open}
          message={modalOpen.message}
          onClose={modalOpen.onClose}
        />
      )}
    </div>
  );
}
