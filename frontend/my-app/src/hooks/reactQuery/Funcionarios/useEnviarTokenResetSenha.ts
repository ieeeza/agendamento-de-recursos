import { EnviarToken } from "@/api/funcionariosApiCalls";
import { useMutation } from "@tanstack/react-query";

export function useEnviarTokenResetSenha() {
  return useMutation({
    mutationFn: ({ email }: { email: string }) => EnviarToken(email),
  });
}
