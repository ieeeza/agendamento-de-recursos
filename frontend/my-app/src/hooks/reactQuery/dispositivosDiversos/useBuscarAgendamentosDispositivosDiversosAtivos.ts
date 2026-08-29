import { BuscarAgendamentosDispositivosDiversosAtivos } from "@/api/dispositivosDiversosApiCalls";
import { useMutation } from "@tanstack/react-query";

export function useBuscarAgendamentosDispositivosDiversosAtivos() {
  return useMutation({
    mutationKey: ["buscarAgendamentosDispositivosDiversosAtivos"],
    mutationFn: ({ input }: { input: string }) => BuscarAgendamentosDispositivosDiversosAtivos(input),
  });
}
