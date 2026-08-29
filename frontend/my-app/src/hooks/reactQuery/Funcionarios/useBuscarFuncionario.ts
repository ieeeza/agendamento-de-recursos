import { BuscarFuncionario } from "@/api/funcionariosApiCalls";
import { useMutation } from "@tanstack/react-query";

export function useBuscarFuncionario() {
  return useMutation({
    mutationKey: ["buscarFuncionario"],
    mutationFn: ({ email, admin }: { email: string; admin: string }) => BuscarFuncionario(email, admin),
  });
}
