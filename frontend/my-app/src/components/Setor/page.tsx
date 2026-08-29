"use client";

import { useUserContext } from "@/context/userContext";
import { formatName } from "@/utils/formatFunctions";
import { Building2, Mail, ShieldCheck } from "lucide-react";
import { useEffect } from "react";
import { useBuscarFuncaoFuncionarios } from "@/hooks/reactQuery/FuncionarioFuncoes/useBuscarFuncaoFuncionario";
import { useRouter } from "next/navigation";
import FuncoesAtribuidasFuncionarioComponent from "./funcoesAtribuidasFuncionarioComponent";
import FuncionariosComFuncoesIguais from "./funcionariosComFuncoesIguais";
import { toast } from "react-toastify";

export default function Setor() {
  const router = useRouter();

  const { email, funcao } = useUserContext();

  useEffect(() => {
    if (!email) {
      toast.error("Acesso negado. Faça login para ter acesso a essa pagina.");
      router.push("/");
    }
  }, [email, router]);

  const { funcoesDoFuncionario } = useBuscarFuncaoFuncionarios(email || "");

  const listaFuncao: string[] = funcoesDoFuncionario.map((funcao) => funcao.funcaoNome);

  if (!email) {
    return (
      <div className="flex min-h-screen items-center justify-center bg-slate-50 px-4">
        <div className="w-full max-w-md rounded-2xl border border-slate-200 bg-white p-8 shadow-sm">
          <p className="text-center text-sm font-medium text-slate-600">Carregando informações...</p>
        </div>
      </div>
    );
  }

  if (funcoesDoFuncionario?.length == 0 || !funcao) {
    return (
      <div className="min-h-screen bg-slate-50">
        <div className="bg-linear-to-r from-blue-500 to-blue-600 px-6 py-8 text-white md:px-8">
          <h1 className="text-2xl font-bold md:text-3xl">Minhas funções</h1>
          <p className="mt-2 text-sm text-blue-50 md:text-base">Visualize suas atribuições no sistema de agendamentos.</p>
        </div>

        <div className="p-6 md:p-8">
          <div className="rounded-2xl border border-slate-200 bg-slate-50 p-6">
            <div className="flex gap-4">
              <div className="rounded-2xl bg-blue-100 p-3 text-blue-600">
                <Building2 className="h-6 w-6" />
              </div>

              <div>
                <h2 className="text-lg font-semibold text-slate-900">Nenhuma função atribuída</h2>
                <p className="mt-2 text-sm leading-6 text-slate-600 md:text-base">
                  Seu usuário ainda não possui nenhuma função vinculada no sistema.
                </p>
              </div>
            </div>
          </div>
        </div>
      </div>
    );
  }

  const funcoesAtivas = funcoesDoFuncionario.filter((x) => x.ativo).length;

  return (
    <div className="page-container">
      <div className="w-full">
        <section className="overflow-hidden">
          <div className="bg-linear-to-r from-blue-500 to-blue-600 px-4 sm:px-6 py-4 text-white">
            <h1 className="text-2xl font-bold md:text-3xl">Funções do grupo</h1>
            <p className="mt-2 text-sm text-blue-50 md:text-base">Gerencie as funções atribuídas aos funcionários dentro do sistema.</p>
          </div>

          <div className="grid gap-4 p-6 md:grid-cols-3 md:p-8">
            <div className="rounded-2xl border border-slate-200 bg-slate-50 p-5 shadow-sm">
              <div className="flex items-center gap-3">
                <div className="rounded-xl bg-blue-100 p-3 text-blue-600">
                  <Mail className="h-5 w-5" />
                </div>

                <div>
                  <p className="text-sm text-slate-500">Funcionário</p>
                  <p className="text-base font-semibold text-slate-900">{formatName(email)}</p>
                </div>
              </div>
            </div>

            <div className="rounded-2xl border border-slate-200 bg-slate-50 p-5 shadow-sm">
              <div className="flex items-center gap-3">
                <div className="rounded-xl bg-blue-100 p-3 text-blue-600">
                  <ShieldCheck className="h-5 w-5" />
                </div>

                <div>
                  <p className="text-sm text-slate-500">Funções ativas</p>
                  <p className="text-base font-semibold text-slate-900">{funcoesAtivas}</p>
                </div>
              </div>
            </div>
          </div>
        </section>

        <div>
          <FuncoesAtribuidasFuncionarioComponent funcoesDoFuncionario={funcoesDoFuncionario} />

          {listaFuncao.map((funcao) => (
            <div key={funcao}>
              <FuncionariosComFuncoesIguais funcaoNome={funcao} />
            </div>
          ))}
        </div>
      </div>
    </div>
  );
}
