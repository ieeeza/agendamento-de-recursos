import { cadastrarFuncionario } from "@/api/funcionariosApiCalls";
import { useMutation } from "@tanstack/react-query";

export function useCadastrarFuncionario() {
  return useMutation({
    mutationFn: ({ email, senha }: { email: string; senha: string }) => cadastrarFuncionario(email, senha),
  });
}
