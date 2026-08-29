import { BuscarDispositivosDiversos } from "@/api/dispositivosDiversosApiCalls";
import { useQuery } from "@tanstack/react-query";
import { useMemo } from "react";

export function useBuscarDispositivosDiversosNoSistema() {
  const query = useQuery({
    queryKey: ["dispositivosDiversosNoSistema"],
    queryFn: BuscarDispositivosDiversos,
    retry: 0,
    refetchOnWindowFocus: false,
    staleTime: 1000 * 60 * 5,
  });

  const dispositivosDiversos = useMemo(() => query.data?.dados ?? [], [query.data?.dados]);

  return {
    ...query,
    dispositivosDiversos,
  };
}
