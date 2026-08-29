import { BuscarDiasBloqueados } from "@/api/diaBloqueadoApiCalls";
import { useQuery } from "@tanstack/react-query";
import { useMemo } from "react";

export function useBuscarDiasBloqueados() {
  const query = useQuery({
    queryKey: ["diasBloqueados"],
    queryFn: BuscarDiasBloqueados,
    retry: 0,
    refetchOnWindowFocus: false,
    staleTime: 1000 * 60 * 5,
  });

  const diasBloqueados = useMemo(() => query.data?.dados ?? [], [query.data?.dados]);

  return {
    ...query,
    diasBloqueados,
  };
}
