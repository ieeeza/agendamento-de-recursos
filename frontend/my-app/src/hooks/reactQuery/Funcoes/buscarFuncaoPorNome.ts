import { buscarFuncaoPorNome } from "@/api/funcoesApiCalls";
import { useQuery } from "@tanstack/react-query";

export function useBuscarFuncaoPorNome(nome: string) {
  const query = useQuery({
    queryKey: ["funcao", nome],
    queryFn: () => buscarFuncaoPorNome(nome),
    retry: 0,
    refetchOnWindowFocus: false,
    staleTime: 1000 * 60 * 5,
  });

  return {
    ...query,
    funcao: query.data?.dados || null,
  }
}
