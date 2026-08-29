import { DeletarDispositivoDiverso } from "@/api/dispositivosDiversosApiCalls";
import { useMutation, useQueryClient } from "@tanstack/react-query";

export function useDeletarDispositivoDiverso() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id }: { id: number }) => DeletarDispositivoDiverso(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["dispositivosDiversosNoSistema"] });
      queryClient.invalidateQueries({ queryKey: ["buscarAgendamentosDispositivosDiversosAtivos"] });
      queryClient.invalidateQueries({ queryKey: ["buscarAgendamentosDispositivosDiversosData"] });
    },
  });
}
