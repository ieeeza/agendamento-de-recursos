import { buscarPermissoesFuncionario } from "@/api/funcoesPermissaoApiCall";
import { useQuery } from "@tanstack/react-query";

export function useBuscarPermissoesFuncionario(funcaoId: string) {
  const query = useQuery({
    queryKey: ["permissoesFuncionario"],
    queryFn: () => buscarPermissoesFuncionario(funcaoId),
    enabled: !!funcaoId,
    retry: 0,
    refetchOnWindowFocus: false,
    staleTime: 1000 * 60 * 5,
  });

  return {
    ...query,
    permissoesFuncionario: query.data?.dados ?? [],
  };
}
