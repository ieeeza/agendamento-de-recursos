import { AtualizarDispositivoDiverso } from "@/api/dispositivosDiversosApiCalls";
import { DispositivoDiversoRequest } from "@/types/dispositivosDiversos/dispositivoDiverso";
import { useMutation, useQueryClient } from "@tanstack/react-query";

export function useAtualizarDispositivoDiverso() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, dispositivo }: { id: number; dispositivo: DispositivoDiversoRequest }) =>
      AtualizarDispositivoDiverso(id, dispositivo),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["dispositivosDiversosNoSistema"] });
    },
  });
}
