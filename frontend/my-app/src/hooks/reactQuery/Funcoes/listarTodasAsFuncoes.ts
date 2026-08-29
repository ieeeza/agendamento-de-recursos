import { listarTodasAsFuncoes } from "@/api/funcoesApiCalls";
import { useQuery } from "@tanstack/react-query";

export function useListarTodasAsFuncoes() {
  const query = useQuery({
    queryKey: ["todasAsFuncoes"],
    queryFn: listarTodasAsFuncoes,
    retry: 0,
    refetchOnWindowFocus: false,
    staleTime: 1000 * 60 * 5,
  });

  return {
    ...query,
    funcoes: query.data?.dados || [],
  }
}
