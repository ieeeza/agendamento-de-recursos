import { CriarDesejoAgendamento } from "@/api/desejoAgendamentosSalasApiCalls";
import { AgendamentoDesejosSalas } from "@/types/agendamentos/desejosSalas";
import { useMutation } from "@tanstack/react-query";
import { toast } from "react-toastify";

export function useCriarDesejoAgendamentosSalas() {
  return useMutation({
    mutationKey: ["criar-desejo-agendamento-sala"],
    mutationFn: ({ agendamento }: { agendamento: AgendamentoDesejosSalas }) => CriarDesejoAgendamento(agendamento),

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
