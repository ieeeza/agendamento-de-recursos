import { login } from "@/api/funcionariosApiCalls";
import { useMutation } from "@tanstack/react-query";

export function useLogin() {
  return useMutation({
    mutationFn: ({ email, senha, manterConectado }: { email: string; senha: string; manterConectado: boolean }) =>
      login(email, senha, manterConectado),
  });
}
