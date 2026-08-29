import { DeletarAgendamentoDispositivoDiverso } from "@/api/dispositivosDiversosApiCalls";
import { useMutation, useQueryClient } from "@tanstack/react-query";

export function useDeletarAgendamentoDispositivoDiverso() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, email }: { id: number; email: string }) => DeletarAgendamentoDispositivoDiverso(id, email),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["buscarAgendamentosDispositivosDiversosAtivos"] });
      queryClient.invalidateQueries({ queryKey: ["buscarAgendamentosDispositivosDiversosData"] });
    },
  });
}
