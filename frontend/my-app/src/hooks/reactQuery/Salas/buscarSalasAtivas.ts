import { BuscarSalas } from "@/api/salasApiCalls";
import { useQuery } from "@tanstack/react-query";
import { useMemo } from "react";

export function useBuscarSalasAtivas() { 
  const query = useQuery({
    queryKey: ["salasAtivas"],
    queryFn: BuscarSalas,
    retry: 0,
    refetchOnWindowFocus: false,
    staleTime: 1000 * 60 * 5,
  });

  const salas = useMemo(() => query.data?.dados ?? [], [query.data?.dados]);

  return {
    ...query,
    salas,
  }
}
