import { buscarFuncaoFuncionario } from "@/api/funcionarioFuncoesApiCalls";
import { useMutation } from "@tanstack/react-query";

export function useBuscarFuncaoFuncionariosManual() {
  return useMutation({
    mutationKey: ["buscarFuncaoFuncionarioManual"],
    mutationFn: ({ funcionarioEmail }: { funcionarioEmail: string }) => buscarFuncaoFuncionario(funcionarioEmail),
  });
}
