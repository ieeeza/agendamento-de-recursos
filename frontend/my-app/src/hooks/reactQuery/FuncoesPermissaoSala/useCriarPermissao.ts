import { criarPermissao } from "@/api/funcoesPermissaoApiCall";
import { FuncaoPermissaoSalaType } from "@/types/funcoes/funcaoPermissaoSala";
import { useMutation } from "@tanstack/react-query";
import { toast } from "react-toastify";

export function useCriarPermissao() {
  return useMutation({
    mutationKey: ["criarPermissao"],
    mutationFn: (criarPermissaoData: FuncaoPermissaoSalaType) => criarPermissao(criarPermissaoData),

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
