import { useUserContext } from "@/context/userContext";
import { useListarTodosOsFuncionariosPelaFuncao } from "@/hooks/reactQuery/FuncionarioFuncoes/useListarTodosOsFuncionariosPelaFuncao";
import { FuncionarioFuncoesType } from "@/types/funcionarios/funcionarioFuncoes";
import { FormatDateTime, formatName } from "@/utils/formatFunctions";
import { CalendarDays, Mail, ShieldCheck, Users } from "lucide-react";

export default function FuncionariosComFuncoesIguais({ funcaoNome }: Readonly<{ funcaoNome: string }>) {
  const { email } = useUserContext();

  const { funcionarioComAFuncao } = useListarTodosOsFuncionariosPelaFuncao(funcaoNome);

  const funcionariosComFuncoesIguais: FuncionarioFuncoesType[] = funcionarioComAFuncao.filter(
    (funcionario) => funcionario.funcionarioEmail !== email,
  );

  return (
    <section className="overflow-hidden border border-slate-200 bg-white shadow-sm">
      <div className="flex flex-col gap-4 border-b border-slate-200 px-6 py-5 md:flex-row md:items-center md:justify-between md:px-8">
        <div className="flex items-center gap-3">
          <div className="rounded-xl bg-blue-100 p-3 text-blue-600">
            <Users className="h-5 w-5" />
          </div>

          <div>
            <p className="text-lg font-semibold text-slate-900 md:text-xl">{funcaoNome}</p>
            <p className="text-sm text-slate-500">
              {funcionariosComFuncoesIguais.length === 1
                ? "1 funcionário encontrado"
                : `${funcionariosComFuncoesIguais.length} funcionários encontrados`}
            </p>
          </div>
        </div>
      </div>

      <div className="p-6 md:p-8">
        {funcionariosComFuncoesIguais.length === 0 ? (
          <div className="rounded-2xl border border-dashed border-slate-300 bg-slate-50 px-6 py-12 text-center">
            <div className="mx-auto mb-4 flex h-14 w-14 items-center justify-center rounded-2xl bg-blue-100 text-blue-600">
              <ShieldCheck className="h-6 w-6" />
            </div>

            <h3 className="text-lg font-semibold text-slate-900">Nenhum funcionário encontrado</h3>

            <p className="mt-2 text-sm leading-6 text-slate-600 md:text-base">
              No momento, nenhum outro funcionário possui a função <strong>{funcaoNome}</strong> atribuída.
            </p>
          </div>
        ) : (
          <div className="grid gap-4 lg:grid-cols-2">
            {funcionariosComFuncoesIguais.map((funcionario) => (
              <article
                key={funcionario.id}
                className="flex flex-col rounded-2xl border border-slate-200 bg-slate-50 p-5 shadow-sm transition hover:-translate-y-0.5 hover:shadow-md"
              >
                <div className="flex flex-col gap-4">
                  <div className="flex items-start justify-between gap-3">
                    <div className="min-w-0">
                      <p className="truncate text-base font-semibold text-slate-900">{formatName(funcionario.funcionarioEmail)}</p>

                      <div className="mt-1 flex items-center gap-2 text-sm text-slate-600">
                        <Mail className="h-4 w-4 text-blue-600" />
                        <span className="truncate">{funcionario.funcionarioEmail}</span>
                      </div>
                    </div>

                    <span
                      className={`rounded-full px-3 py-1 text-xs font-semibold ${
                        funcionario.ativo ? "bg-green-100 text-green-700" : "bg-red-100 text-red-700"
                      }`}
                    >
                      {funcionario.ativo ? "Ativo" : "Inativo"}
                    </span>
                  </div>

                  <div className="rounded-xl border border-slate-200 bg-white p-4">
                    <p className="text-xs font-medium uppercase tracking-wide text-slate-500">Função</p>
                    <p className="mt-1 text-sm font-semibold text-slate-900">{funcionario.funcaoNome}</p>
                  </div>

                  <div className="flex items-center gap-2 border-t border-slate-200 pt-4 text-sm text-slate-600">
                    <CalendarDays className="h-4 w-4 text-blue-600" />
                    Criado em {FormatDateTime(funcionario.criadoEm)}
                  </div>
                </div>
              </article>
            ))}
          </div>
        )}
      </div>
    </section>
  );
}
