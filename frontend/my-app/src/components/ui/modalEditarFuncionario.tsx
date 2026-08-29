import { useUserContext } from "@/context/userContext";
import { useAtualizarFuncionario } from "@/hooks/reactQuery/Funcionarios/useAtualizarFuncionario";
import { ModalEditarFuncionarioProps } from "@/types/components/componentes";
import { useEffect, useState } from "react";
import { ShieldCheck, UserCog, X } from "lucide-react";
import { useListarTodasAsFuncoes } from "@/hooks/reactQuery/Funcoes/listarTodasAsFuncoes";
import { useBuscarFuncaoFuncionarios } from "@/hooks/reactQuery/FuncionarioFuncoes/useBuscarFuncaoFuncionario";
import { useAdicionarFuncaoAoFuncionario } from "@/hooks/reactQuery/FuncionarioFuncoes/useAdicionarFuncaoAoFuncionario";
import { useRemoverFuncaoFuncionario } from "@/hooks/reactQuery/FuncionarioFuncoes/useRemoverFuncaoDoFuncionario";
import { toast } from "react-toastify";

export default function ModalEditarFuncionario({ onClose, funcionario }: Readonly<ModalEditarFuncionarioProps>) {
  const { email } = useUserContext();

  const [adm, setAdm] = useState(funcionario.isAdmin);
  const [ativo, setAtivo] = useState(funcionario.ativo);
  const [loading, setLoading] = useState<boolean>(false);
  const [funcoesDisponiveis, setFuncoesDisponiveis] = useState<Array<{ id: string; nome: string }>>([]);
  const [funcoesAtribuidas, setFuncoesAtribuidas] = useState<Array<{ funcaoId: string; funcaoNome: string }>>([]);

  const { funcoes } = useListarTodasAsFuncoes();
  const { funcoesDoFuncionario } = useBuscarFuncaoFuncionarios(email || "");
  const atribruiFuncao = useAdicionarFuncaoAoFuncionario();
  const removerFuncaoDoFuncionario = useRemoverFuncaoFuncionario();
  const atualizarFuncionario = useAtualizarFuncionario();

  useEffect(() => {
    setAdm(funcionario.isAdmin);
    setAtivo(funcionario.ativo);
  }, [funcionario]);

  useEffect(() => {
    if (!funcoes || !funcoesDoFuncionario) return;

    const assigned = funcoesDoFuncionario.map((f) => ({ funcaoId: f.id, funcaoNome: f.funcaoNome }));
    const assignedIds = new Set(assigned.map((a) => a.funcaoNome));
    const available = funcoes.filter((f) => !assignedIds.has(f.nome));
    setFuncoesAtribuidas(assigned);
    setFuncoesDisponiveis(available);
  }, [funcoes, funcoesDoFuncionario]);

  function fecharModal() {
    if (loading) return;
    onClose();
  }

  async function lidarAtribuirFuncao(funcao: { id: string; nome: string }): Promise<void> {
    if (!email) {
      toast.error("Erro: usuário não autenticado.");
      return;
    }

    const response = await atribruiFuncao.mutateAsync({
      data: { emailFuncionario: funcionario.name, funcaoNome: funcao.nome, criadoPorFuncionarioEmail: email },
    });

    if (response.sucesso) {
      setFuncoesAtribuidas((prev) => [...prev, { funcaoId: funcao.id, funcaoNome: funcao.nome }]);
      setFuncoesDisponiveis((prev) => prev.filter((f) => f.id !== funcao.id));
    }
  }

  async function lidarRemoverFuncFuncionario(funcao: { funcaoId: string; funcaoNome: string }): Promise<void> {
    if (!email) {
      toast.error("Erro: usuário não autenticado.");
      return;
    }

    const response = await removerFuncaoDoFuncionario.mutateAsync({
      funcionarioEmail: funcionario.name,
      funcaoNome: funcao.funcaoNome,
    });

    if (response.sucesso) {
      setFuncoesAtribuidas((prev) => prev.filter((f) => f.funcaoId !== funcao.funcaoId));
      setFuncoesDisponiveis((prev) => [...prev, { id: funcao.funcaoId, nome: funcao.funcaoNome }]);
    }
  }

  async function salvarAlteracoes() {
    if (!email) {
      toast.error("Erro: usuário não autenticado.");
      return;
    }

    setLoading(true);

    try {
      const funcionarioAtualizado = {
        isAdmin: adm,
        ativo,
        admin: email,
      };

      const response = await atualizarFuncionario.mutateAsync({ funcionario: funcionarioAtualizado, email: funcionario.name });

      if (response.sucesso) {
        toast.success("Funcionário atualizado com sucesso!");
        onClose();
      } else {
        toast.error(`Erro ao atualizar funcionário: ${response.mensagem}`);
      }
    } catch (error) {
      console.error("Erro ao atualizar funcionário:", error);
      toast.error("Erro ao atualizar funcionário. Por favor, tente novamente.");
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 backdrop-blur-sm p-4">
      <div className="w-full max-w-xl overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-2xl">
        <div className="flex items-start justify-between gap-4 border-b border-slate-100 px-5 py-4 sm:px-6">
          <div className="flex items-center gap-3">
            <div className="flex h-11 w-11 items-center justify-center rounded-xl bg-blue-100 text-blue-600">
              <UserCog size={20} />
            </div>

            <div>
              <h2 className="text-lg font-semibold text-slate-900 sm:text-xl">Editar funcionário</h2>
              <p className="text-sm text-slate-500">Atualize as permissões e a função do funcionário</p>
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

        <div className="space-y-5 px-5 py-5 sm:px-6 sm:py-6">
          <div className="rounded-xl border border-slate-200 bg-slate-50 px-4 py-3">
            <p className="text-xs font-medium uppercase tracking-wide text-slate-500">Identificação</p>
            <p className="mt-1 text-sm text-slate-700">
              <span className="font-semibold">ID:</span> {funcionario.id}
            </p>
            <p className="mt-1 text-sm text-slate-700">
              <span className="font-semibold">Nome:</span> {funcionario.name}
            </p>
          </div>

          <div className="rounded-xl border border-slate-200 bg-slate-50 px-4 py-3 mb-4">
            <p className="text-xs font-medium uppercase tracking-wide text-slate-500">Funções do usuário</p>
            {funcoesAtribuidas.length > 0 ? (
              <ul className="mt-2 flex flex-wrap gap-2">
                {funcoesAtribuidas.map((funcao) => (
                  <li
                    key={funcao.funcaoId}
                    className="flex items-center justify-center gap-2 rounded-md bg-blue-100 p-2 text-sm hover:bg-blue-200 transition"
                  >
                    {funcao.funcaoNome}
                    <button
                      type="button"
                      onClick={() => lidarRemoverFuncFuncionario(funcao)}
                      className="rounded-full hover:bg-blue-200 transition"
                      aria-label={`Remover ${funcao.funcaoNome}`}
                    >
                      <X size={14} />
                    </button>
                  </li>
                ))}
              </ul>
            ) : (
              <p className="mt-1 text-sm text-slate-700">Nenhuma função atribuída.</p>
            )}
          </div>

          <div className="rounded-xl border border-slate-200 bg-slate-50 px-4 py-3">
            <p className="text-xs font-medium uppercase tracking-wide text-slate-500 mb-2">Funções disponíveis</p>
            {funcoesDisponiveis.length > 0 ? (
              <div className="flex gap-3 overflow-x-auto py-2 scrollbar-none">
                {funcoesDisponiveis.map((funcao) => (
                  <button
                    key={funcao.id}
                    type="button"
                    onClick={() => lidarAtribuirFuncao(funcao)}
                    className="shrink-0 rounded-xl border border-slate-300 bg-white px-4 py-2 text-sm text-slate-800 hover:shadow-md transition"
                  >
                    {funcao.nome}
                  </button>
                ))}
              </div>
            ) : (
              <p className="text-sm text-slate-500">Todas as funções já foram atribuídas.</p>
            )}
          </div>

          <div className="grid gap-3 sm:grid-cols-2">
            <label className="flex cursor-pointer items-center gap-3 rounded-xl border border-slate-200 bg-white px-4 py-3 transition hover:bg-slate-50">
              <input
                title="administrador"
                type="checkbox"
                checked={adm}
                onChange={() => setAdm(!adm)}
                disabled={loading}
                className="h-5 w-5 rounded border-slate-300 text-blue-600 focus:ring-blue-500"
              />
              <div>
                
                <p className="text-sm font-medium text-slate-800">Administrador</p>
                <p className="text-xs text-slate-500">Permite acesso administrativo</p>
              </div>
            </label>

            <label className="flex cursor-pointer items-center gap-3 rounded-xl border border-slate-200 bg-white px-4 py-3 transition hover:bg-slate-50">
              <input
                title="ativo"
                type="checkbox"
                checked={ativo}
                onChange={() => setAtivo(!ativo)}
                disabled={loading}
                className="h-5 w-5 rounded border-slate-300 text-green-600 focus:ring-green-500"
              />
              <div className="flex items-center gap-2">
                <ShieldCheck
                  size={16}
                  className={ativo ? "text-green-600" : "text-slate-400"}
                />
                <div>
                  <p className="text-sm font-medium text-slate-800">Ativo</p>
                  <p className="text-xs text-slate-500">Controla o acesso ao sistema</p>
                </div>
              </div>
            </label>
          </div>
        </div>

        <div className="flex flex-col-reverse gap-3 border-t border-slate-100 px-5 py-4 sm:flex-row sm:justify-end sm:px-6">
          <button
            className="w-full rounded-xl bg-blue-600 px-4 py-2.5 text-sm font-medium text-white transition hover:bg-blue-700 disabled:cursor-not-allowed disabled:opacity-70 sm:w-auto"
            type="button"
            onClick={salvarAlteracoes}
            disabled={loading}
          >
            {loading ? "Salvando..." : "Salvar alterações"}
          </button>
        </div>
      </div>
    </div>
  );
}
