import { MudarEstadoNotebook } from "@/api/notebooksApiCalls";
import { useMutation, useQueryClient } from "@tanstack/react-query";

export function useMudarEstadoNotebook() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ patrimonio, disponivel }: { patrimonio: string; disponivel: boolean }) =>
      MudarEstadoNotebook(patrimonio, disponivel),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["notebooksNoSistema"] });
    },
  });
}
