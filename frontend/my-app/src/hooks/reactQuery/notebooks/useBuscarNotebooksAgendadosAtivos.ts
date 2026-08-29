import { BuscarNotebooksAgendadosAtivos } from "@/api/notebooksApiCalls";
import { useMutation } from "@tanstack/react-query";

export function useBuscarNotebooksAgendadosAtivos() {
  return useMutation({
    mutationKey: ["buscarNotebooksAgendadosAtivos"],
    mutationFn: ({ input }: { input: string }) => BuscarNotebooksAgendadosAtivos(input),
  });
}
