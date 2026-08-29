import { BuscarDispositivosDiversosDisponiveis } from "@/api/dispositivosDiversosApiCalls";
import { useMutation } from "@tanstack/react-query";

export function useBuscarDispositivosDiversosDisponiveis() {
  return useMutation({
    mutationKey: ["buscarDispositivosDiversosDisponiveis"],
    mutationFn: ({ data, inicio, fim }: { data: string; inicio: string; fim: string }) =>
      BuscarDispositivosDiversosDisponiveis(data, inicio, fim),
  });
}
