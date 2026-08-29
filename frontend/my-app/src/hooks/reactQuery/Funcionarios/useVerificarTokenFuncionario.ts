import { verificarTokenFuncionario } from "@/api/funcionariosApiCalls";
import { useMutation } from "@tanstack/react-query";

export function useVerificarTokenFuncionario() {
  return useMutation({
    mutationFn: ({ email, token6 }: { email: string; token6: string }) => verificarTokenFuncionario(email, token6),
  });
}
