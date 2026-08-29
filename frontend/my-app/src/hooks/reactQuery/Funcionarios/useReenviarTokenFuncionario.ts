import { reenviarTokenFuncionario } from "@/api/funcionariosApiCalls";
import { useMutation } from "@tanstack/react-query";

export function useReenviarTokenFuncionario() {
  return useMutation({
    mutationFn: ({ email }: { email: string }) => reenviarTokenFuncionario(email),
  });
}
