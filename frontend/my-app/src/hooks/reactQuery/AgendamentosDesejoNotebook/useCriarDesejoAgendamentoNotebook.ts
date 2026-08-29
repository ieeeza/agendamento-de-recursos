import { CriarDesejoAgendamentoNotebook } from "@/api/desejoAgendamentosNotebooksApiCalls";
import { AgendamentoDesejosNotebooksType } from "@/types/agendamentos/desejosNotebooks";
import { useMutation } from "@tanstack/react-query";
import { toast } from "react-toastify";

export function useCriarDesejoAgendamentoNotebook() {
  return useMutation({
    mutationKey: ["criarDesejoAgendamentoNotebook"],
    mutationFn: ({ agendamentos }: { agendamentos: AgendamentoDesejosNotebooksType[] }) => CriarDesejoAgendamentoNotebook(agendamentos),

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
