import { DeletarAgendamentoNotebookAdministrador } from "@/api/notebooksApiCalls";
import { useMutation, useQueryClient } from "@tanstack/react-query";

export function useDeletarAgendamentoNotebookAdministrador() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, admin }: { id: number; admin: string }) => DeletarAgendamentoNotebookAdministrador(id, admin),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["buscarNotebooksAgendadosAtivos"] });
      queryClient.invalidateQueries({ queryKey: ["buscarAgendamentosNotebooksData"] });
    },
  });
}
