import { AtualizarFuncionario } from "@/api/funcionariosApiCalls";
import { FuncionarioAtualizando } from "@/types/usuarios/usuario";
import { useMutation, useQueryClient } from "@tanstack/react-query";

export function useAtualizarFuncionario() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ funcionario, email }: { funcionario: FuncionarioAtualizando; email: string }) =>
      AtualizarFuncionario(funcionario, email),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["funcionario"] });
      queryClient.invalidateQueries({ queryKey: ["funcionarioFuncoes"] });
    },
  });
}
