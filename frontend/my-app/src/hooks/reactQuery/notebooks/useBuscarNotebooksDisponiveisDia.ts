import { BuscarNotebooksDisponiveisDia } from "@/api/notebooksApiCalls";
import { useMutation } from "@tanstack/react-query";

export function useBuscarNotebooksDisponiveisDia() {
  return useMutation({
    mutationKey: ["buscarNotebooksDisponiveisDia"],
    mutationFn: ({ data, inicio, fim }: { data: string; inicio: string; fim: string }) =>
      BuscarNotebooksDisponiveisDia(data, inicio, fim),
  });
}
