import { DeletarAgendamentoDispositivoDiversoAdministrador } from "@/api/dispositivosDiversosApiCalls";
import { useMutation, useQueryClient } from "@tanstack/react-query";

export function useDeletarAgendamentoDispositivoDiversoAdministrador() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, admin }: { id: number; admin: string }) => DeletarAgendamentoDispositivoDiversoAdministrador(id, admin),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["buscarAgendamentosDispositivosDiversosAtivos"] });
      queryClient.invalidateQueries({ queryKey: ["buscarAgendamentosDispositivosDiversosData"] });
    },
  });
}
