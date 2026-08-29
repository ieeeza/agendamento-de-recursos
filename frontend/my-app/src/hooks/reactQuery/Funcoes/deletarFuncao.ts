import { deletarFuncao } from "@/api/funcoesApiCalls";
import { useUserContext } from "@/context/userContext";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { toast } from "react-toastify";

export function useDeletarFuncao() {
  const { setFuncao } = useUserContext();

  const QueryClient = useQueryClient();

  return useMutation({
    mutationKey: ["deletarFuncao"],
    mutationFn: ({ nome }: { nome: string }) => deletarFuncao(nome),
    
    onSuccess: (response) => {
      if (response.sucesso) {
        toast.success(response.mensagem);
      } else {
        toast.error(response.mensagem);
      }

      QueryClient.invalidateQueries({ queryKey: ["todasAsFuncoes"] });
      QueryClient.invalidateQueries({ queryKey: ["funcoesDoFuncionario"] });

      setFuncao(null);
    },

    onError: (error) => {
      toast.error(error instanceof Error ? error.message : String(error));
    },
  });
}
