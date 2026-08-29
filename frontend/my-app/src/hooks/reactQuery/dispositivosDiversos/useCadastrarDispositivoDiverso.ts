import { CadastrarDispositivoDiverso } from "@/api/dispositivosDiversosApiCalls";
import { DispositivoDiversoRequest } from "@/types/dispositivosDiversos/dispositivoDiverso";
import { useMutation, useQueryClient } from "@tanstack/react-query";

export function useCadastrarDispositivoDiverso() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ dispositivo }: { dispositivo: DispositivoDiversoRequest }) => CadastrarDispositivoDiverso(dispositivo),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["dispositivosDiversosNoSistema"] });
    },
  });
}
