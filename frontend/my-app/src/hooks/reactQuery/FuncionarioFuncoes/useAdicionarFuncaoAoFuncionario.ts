import { adicionarFuncaoAoFuncionario } from "@/api/funcionarioFuncoesApiCalls";
import { AdicionarFuncioarioFuncaoType } from "@/types/funcionarios/funcionarioFuncoes";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { toast } from "react-toastify";

export function useAdicionarFuncaoAoFuncionario() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationKey: ["adicionarFuncaoAoFuncionario"],
    mutationFn: ({ data }: { data: AdicionarFuncioarioFuncaoType }) => adicionarFuncaoAoFuncionario(data),

    onSuccess: (response) => {
      if (response.sucesso) {
        toast.success(response.mensagem || "Função adicionada ao funcionário com sucesso!");
      } else {
        toast.error(response.mensagem || "Erro ao adicionar função ao funcionário");
      }

      queryClient.invalidateQueries({
        queryKey: ["listarTodosOsFuncionariosComFuncoes"],
      });

      queryClient.invalidateQueries({
        queryKey: ["buscarFuncaoFuncionario"],
      });
    },

    onError: () => {
      toast.error("Erro ao adicionar função ao funcionário");
    },
  });
}
