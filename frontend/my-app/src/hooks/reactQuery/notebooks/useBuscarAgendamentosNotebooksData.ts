import { BuscarAgendamentosNotebooksData } from "@/api/notebooksApiCalls";
import { useMutation } from "@tanstack/react-query";

export function useBuscarAgendamentosNotebooksData() {
  return useMutation({
    mutationKey: ["buscarAgendamentosNotebooksData"],
    mutationFn: ({ data }: { data: string }) => BuscarAgendamentosNotebooksData(data),
  });
}
