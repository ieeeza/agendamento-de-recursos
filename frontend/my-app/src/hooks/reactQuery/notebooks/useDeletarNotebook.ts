import { DeletarNotebooks } from "@/api/notebooksApiCalls";
import { useMutation, useQueryClient } from "@tanstack/react-query";

export function useDeletarNotebook() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ patrimonio }: { patrimonio: string }) => DeletarNotebooks(patrimonio),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["notebooksNoSistema"] });
    },
  });
}
