import { atualizarFuncao } from "@/api/funcoesApiCalls";
import { FuncaoType } from "@/types/funcoes/funcao";
import { useMutation } from "@tanstack/react-query";
import { toast } from "react-toastify";

export function useAtualizarFuncao() {
  return useMutation({
    mutationKey: ["atualizarFuncao"],
    mutationFn: ({ nome, funcao }: { nome: string; funcao: FuncaoType }) => atualizarFuncao(nome, funcao),
    
    onSuccess: (response) => {
      if (response.sucesso) {
        toast.success(response.mensagem);
      } else {
        toast.error(response.mensagem);
      }
    },

    onError: (error) => {
      toast.error(error instanceof Error ? error.message : String(error));
    },
  });
}
