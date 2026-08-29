import { CadastrarNotebooks } from "@/api/notebooksApiCalls";
import { NotebooksType } from "@/types/notebooks/notebook";
import { useMutation, useQueryClient } from "@tanstack/react-query";

export function useCadastrarNotebook() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ notebook }: { notebook: NotebooksType }) => CadastrarNotebooks(notebook),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["notebooksNoSistema"] });
    },
  });
}
