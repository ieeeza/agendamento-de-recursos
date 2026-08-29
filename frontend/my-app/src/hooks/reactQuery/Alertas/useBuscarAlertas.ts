import { BuscarAlertas } from "@/api/alertaApiCalls";
import { useQuery } from "@tanstack/react-query";

export function useBuscarAlertas() {
  const query = useQuery({
    queryKey: ["alertas"],
    queryFn: BuscarAlertas,
    retry: 0,
    refetchOnWindowFocus: false,
    staleTime: 1000 * 60 * 5,
  });

  return {
    ...query,
    alertas: query.data ?? [],
  };
}
