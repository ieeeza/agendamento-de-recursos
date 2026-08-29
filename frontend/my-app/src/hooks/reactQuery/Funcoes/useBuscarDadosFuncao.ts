import { buscarDadosFuncao } from "@/api/funcoesApiCalls";
import { useQuery } from "@tanstack/react-query";

export function useBuscarDadosFuncao(funcaoNome: string) {
  const query = useQuery({
    queryKey: ["buscarDadosFuncao", funcaoNome],
    queryFn: async () => await buscarDadosFuncao(funcaoNome),
    enabled: !!funcaoNome,
    retry: 0,
    refetchOnWindowFocus: false,
    staleTime: 1000 * 60 * 5,
  });

  return {
    ...query,
    dadosFuncao: query.data?.dados,
  }
}