import { BuscarNotebooksDisponiveisData } from "@/api/notebooksApiCalls";
import { useMutation } from "@tanstack/react-query";

export function useBuscarNotebooksDisponiveisData() {
  return useMutation({
    mutationKey: ["buscarNotebooksDisponiveisData"],
    mutationFn: ({ data, dataEntrega }: { data: string; dataEntrega: string }) => BuscarNotebooksDisponiveisData(data, dataEntrega),
  });
}
