import { AgendarDispositivosDiversos } from "@/api/dispositivosDiversosApiCalls";
import { AgendamentoDispositivoDiverso } from "@/types/dispositivosDiversos/dispositivoDiverso";
import { useMutation } from "@tanstack/react-query";
import { toast } from "react-toastify";

export function useAgendarDispositivosDiversos() {
  return useMutation({
    mutationKey: ["agendarDispositivosDiversos"],
    mutationFn: ({ agendamentos }: { agendamentos: AgendamentoDispositivoDiverso[] }) =>
      AgendarDispositivosDiversos(agendamentos),
    onSuccess: (response) => {
      if (response.sucesso) {
        toast.success(response.mensagem);
        return;
      }

      toast.error(response.mensagem);
    },
    onError: (error) => {
      toast.error(error instanceof Error ? error.message : String(error));
    },
  });
}
