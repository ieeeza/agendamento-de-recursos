import { BuscarAgendamentosSala } from "@/api/salasApiCalls";
import { useMutation } from "@tanstack/react-query";

export function useBuscarAgendamentosSala() {
  return useMutation({
    mutationKey: ["buscarAgendamentosSala"],
    mutationFn: ({ sala, data }: { sala: string; data: string }) => BuscarAgendamentosSala(sala, data),
  });
}
