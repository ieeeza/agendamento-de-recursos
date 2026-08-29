import { BuscarAgendamentosDispositivosDiversosData } from "@/api/dispositivosDiversosApiCalls";
import { useMutation } from "@tanstack/react-query";

export function useBuscarAgendamentosDispositivosDiversosData() {
  return useMutation({
    mutationKey: ["buscarAgendamentosDispositivosDiversosData"],
    mutationFn: ({ data }: { data: string }) => BuscarAgendamentosDispositivosDiversosData(data),
  });
}
