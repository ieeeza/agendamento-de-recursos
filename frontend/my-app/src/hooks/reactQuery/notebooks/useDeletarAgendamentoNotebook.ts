import { DeletarAgendamentoNotebook } from "@/api/notebooksApiCalls";
import { useMutation, useQueryClient } from "@tanstack/react-query";

export function useDeletarAgendamentoNotebook() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, email }: { id: number; email: string }) => DeletarAgendamentoNotebook(id, email),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["buscarNotebooksAgendadosAtivos"] });
      queryClient.invalidateQueries({ queryKey: ["buscarAgendamentosNotebooksData"] });
    },
  });
}
