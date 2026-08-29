import { BuscarAgendamentosSalasFuncionario } from "@/api/salasApiCalls";
import { useMutation } from "@tanstack/react-query";

export function useBuscarAgendamentosSalasFuncionario() {
  return useMutation({
    mutationKey: ["buscarAgendamentosSalasFuncionario"],
    mutationFn: ({ input }: { input: string }) => BuscarAgendamentosSalasFuncionario(input),
  });
}
