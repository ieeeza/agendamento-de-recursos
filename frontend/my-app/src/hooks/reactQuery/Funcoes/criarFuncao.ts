import { criarFuncao } from "@/api/funcoesApiCalls";
import { CriarFuncaoType } from "@/types/funcoes/funcao";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { toast } from "react-toastify";

export function useCriarFuncao() {
  const QueryClient = useQueryClient();

  return useMutation({
    mutationKey: ["criarFuncao"],
    mutationFn: ({ funcao }: { funcao: CriarFuncaoType }) => criarFuncao(funcao),

    onSuccess: (response) => {
      if (response.sucesso) {
        toast.success(response.mensagem);
      } else {
        toast.error(response.mensagem);
      }

      QueryClient.invalidateQueries({ queryKey: ["todasAsFuncoes"] });
    },

    onError: (error) => {
      toast.error(error instanceof Error ? error.message : String(error));
    },
  });
}
