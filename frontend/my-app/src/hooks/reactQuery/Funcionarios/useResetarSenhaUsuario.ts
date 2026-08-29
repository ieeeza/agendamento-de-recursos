import { ResetarSenhaUsuario } from "@/api/funcionariosApiCalls";
import { useMutation } from "@tanstack/react-query";

export function useResetarSenhaUsuario() {
  return useMutation({
    mutationFn: ({ email, novaSenha, token }: { email: string; novaSenha: string; token: string }) =>
      ResetarSenhaUsuario(email, novaSenha, token),
  });
}
