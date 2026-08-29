import { removerFuncaoDoFuncionario } from "@/api/funcionarioFuncoesApiCalls";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { toast } from "react-toastify";

export function useRemoverFuncaoFuncionario() {
  const queryClinet = useQueryClient();

  return useMutation({
    mutationKey: ["removerFuncaoFuncionario"],
    mutationFn: ({ funcionarioEmail, funcaoNome }: { funcionarioEmail: string; funcaoNome: string }) =>
      removerFuncaoDoFuncionario(funcionarioEmail, funcaoNome),

    onSuccess: (response) => {
      if (response.sucesso) {
        toast.success(response.mensagem || "Função removida do funcionário com sucesso!");
      } else {
        toast.error(response.mensagem || "Erro ao remover função do funcionário");
      }

      queryClinet.invalidateQueries({ queryKey: ["listarTodosOsFuncionariosComFuncoes"] });
    },
    onError: () => {
      toast.error("Erro ao remover função do funcionário");
    },
  });
}
