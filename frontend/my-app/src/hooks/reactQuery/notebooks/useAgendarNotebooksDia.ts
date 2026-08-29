import { AgendarNotebooks } from "@/api/notebooksApiCalls";
import { AgendamentoNotebook } from "@/types/notebooks/notebook";
import { useMutation } from "@tanstack/react-query";
import { toast } from "react-toastify";

export function useAgendarNotebooksDia() {
  return useMutation({
    mutationKey: ["agendarNotebooks"],
    mutationFn: ({ agendamentos }: { agendamentos: AgendamentoNotebook[] }) => AgendarNotebooks(agendamentos),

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
