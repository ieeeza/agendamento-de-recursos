import { FuncionarioFuncoesType } from "@/types/funcionarios/funcionarioFuncoes";
import { Users, ShieldCheck } from "lucide-react";
import { useState } from "react";
import ModalFuncao from "../ui/modalFuncao";

export default function FuncoesAtribuidasFuncionarioComponent({
  funcoesDoFuncionario,
}: Readonly<{ funcoesDoFuncionario: FuncionarioFuncoesType[] }>) {
  const [funcaoNomeSelecionado, setFuncaoNomeSelecionado] = useState<string>("");
  const [modalFuncao, setModalFuncao] = useState<boolean>(false);

  return (
    <section className="overflow-hidden border border-slate-200 bg-white shadow-sm">
      <div className="flex flex-col gap-4 border-b border-slate-200 px-6 py-5 md:flex-row md:items-center md:justify-between md:px-8">
        <div className="flex items-center gap-3">
          <div className="rounded-xl bg-blue-100 p-3 text-blue-600">
            <Users className="h-5 w-5" />
          </div>

          <div>
            <h2 className="text-lg font-semibold text-slate-900 md:text-xl">Lista de funções atribuídas a você</h2>
            <p className="text-sm text-slate-500">
              {funcoesDoFuncionario.length == 1 ? "1 atribuição" : `${funcoesDoFuncionario.length} atribuições`} encontrada
            </p>
          </div>
        </div>
      </div>

      <div className="p-6 md:p-8">
        {funcoesDoFuncionario.length === 0 ? (
          <div className="rounded-2xl border border-dashed border-slate-300 bg-slate-50 px-6 py-12 text-center">
            <div className="mx-auto mb-4 flex h-14 w-14 items-center justify-center rounded-2xl bg-blue-100 text-blue-600">
              <ShieldCheck className="h-6 w-6" />
            </div>

            <h3 className="text-lg font-semibold text-slate-900">Nenhuma função atribuída</h3>
            <p className="mt-2 text-sm leading-6 text-slate-600 md:text-base">
              No momento, nenhum funcionário possui função vinculada neste grupo.
            </p>
          </div>
        ) : (
          <div className="flex flex-wrap gap-4">
            {funcoesDoFuncionario.map((funcao) => (
              <button
                type="button"
                onClick={() => {
                  setFuncaoNomeSelecionado(funcao.funcaoNome);
                  setModalFuncao(true);
                }}
                key={funcao.id}
                className="rounded-2xl border border-slate-300 bg-slate-50 shadow-sm p-2 cursor-pointer transition sm:w-auto
                  hover:-translate-y-0.5 hover:shadow-md hover:bg-slate-100 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:ring-offset-2"
              >
                <p className="text-sm font-semibold text-slate-900">{funcao.funcaoNome}</p>
              </button>
            ))}
          </div>
        )}
      </div>

      {modalFuncao && (
        <ModalFuncao
          funcaoNome={funcaoNomeSelecionado}
          open={true}
          onClose={() => setModalFuncao(false)}
        />
      )}
    </section>
  );
}
