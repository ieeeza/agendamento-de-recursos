import { useState } from "react";
import { Settings2, X } from "lucide-react";
import SalaCriarFuncaoComponent from "../Funcao/salaCriarFuncaoComponent";
import { ModalOpcoesFuncaoProps } from "@/types/components/componentes";
import { Escopos, FuncaoPermissaoSalaType } from "@/types/funcoes/funcaoPermissaoSala";
import { useCriarPermissao } from "@/hooks/reactQuery/FuncoesPermissaoSala/useCriarPermissao";
import { toast } from "react-toastify";

export default function ModalOpcoesFuncao({ open, onClose, funcao }: Readonly<ModalOpcoesFuncaoProps>) {
  const [salasSelecionadas, setSalasSelecionadas] = useState<string[]>([]);
  const [permissao] = useState<FuncaoPermissaoSalaType>({
    funcaoId: 0,
    escopo: "" as Escopos,
    podeVisualizar: false,
    podeAgendar: false,
    podeCancelar: false,
    salaIds: [],
  });

  const criarPermissao = useCriarPermissao();

  if (!open) return null;

  async function lidarSalvarAlteracoes(permissao: FuncaoPermissaoSalaType) {
    if (!permissao) {
      toast.warn("Nenhuma permissão selecionada para salvar.");
      return;
    }
    
    const novaPermissao: FuncaoPermissaoSalaType = {
      funcaoId: funcao.id,
      escopo: salasSelecionadas.includes("Todas") ? "Todas" : "Especificas",
      podeVisualizar: funcao.nivel === "Normal" ? true : permissao.podeVisualizar,
      podeAgendar: funcao.nivel === "Normal" ? true : permissao.podeAgendar,
      podeCancelar: funcao.nivel === "Normal" ? true : permissao.podeCancelar,
      salaIds: salasSelecionadas.map(Number),
    };

    criarPermissao.mutate(novaPermissao);
  }

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-4 backdrop-blur-sm">
      <div className="w-full max-w-4xl overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-2xl">
        <div className="flex items-start justify-between gap-4 border-b border-slate-100 px-5 py-4 sm:px-6">
          <div className="flex items-center gap-3">
            <div className="flex h-11 w-11 items-center justify-center rounded-xl bg-blue-100 text-blue-600">
              <Settings2 size={21} />
            </div>

            <div>
              <h2 className="text-lg font-semibold text-slate-900 sm:text-xl">Opções da função</h2>

              <p className="text-sm text-slate-500">Gerencie configurações e acessos vinculados a essa função</p>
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

        <div className="border-b border-slate-100 bg-slate-50/70 px-5 py-4 sm:px-6">
          <div className="rounded-2xl border border-slate-200 bg-white p-4">
            <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
              <div>
                <p className="text-xs font-medium uppercase tracking-wide text-slate-500">Função selecionada</p>

                <h3 className="mt-1 text-base font-semibold text-slate-900">{funcao.nome}</h3>

                {funcao.descricao ? <p className="mt-1 text-sm text-slate-500">{funcao.descricao}</p> : null}
              </div>

              <div className="flex flex-wrap gap-2">
                {funcao.modulo ? (
                  <span className="rounded-full border border-blue-200 bg-blue-50 px-3 py-1 text-xs font-medium text-blue-700">
                    Módulo: {funcao.modulo}
                  </span>
                ) : null}

                {funcao.nivel ? (
                  <span className="rounded-full border border-slate-200 bg-slate-50 px-3 py-1 text-xs font-medium text-slate-700">
                    Nível: {funcao.nivel}
                  </span>
                ) : null}
              </div>
            </div>
          </div>
        </div>

        <div className="grid grid-cols-1 gap-0">
          <aside className="border-b border-slate-100 bg-slate-50/70 p-4 sm:border-b-0 sm:border-r">
            <p className="mb-3 text-xs font-semibold uppercase tracking-wide text-slate-500">Configurações</p>

            {funcao.modulo === "Salas" && (
              <SalaCriarFuncaoComponent
                salasSelecionadas={salasSelecionadas}
                setSalasSelecionadas={setSalasSelecionadas}
              />
            )}
          </aside>
        </div>

        <div className="flex justify-end border-t border-slate-100 px-5 py-4 sm:px-6">
          <button
            type="button"
            onClick={() => lidarSalvarAlteracoes(permissao)}
            className="w-full rounded-xl bg-blue-600 px-4 py-2.5 text-sm font-medium text-white transition hover:bg-blue-700 disabled:cursor-not-allowed disabled:opacity-70 sm:w-auto"
          >
            Salvar
          </button>
        </div>
      </div>
    </div>
  );
}
