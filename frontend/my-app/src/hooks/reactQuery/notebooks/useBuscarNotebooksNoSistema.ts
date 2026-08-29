import { BuscarNotebooks } from "@/api/notebooksApiCalls";
import { useQuery } from "@tanstack/react-query";
import { useMemo } from "react";

export function useBuscarNotebooksNoSistema() {
  const query = useQuery({
    queryKey: ["notebooksNoSistema"],
    queryFn: BuscarNotebooks,
    retry: 0,
    refetchOnWindowFocus: false,
    staleTime: 1000 * 60 * 5,
  });

  const notebooksAtivos = useMemo(() => query.data?.dados ?? [], [query.data?.dados]);

  return {
    ...query,
    notebooksAtivos,
  };
}
