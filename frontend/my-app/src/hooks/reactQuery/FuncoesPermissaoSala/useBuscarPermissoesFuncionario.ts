import { buscarPermissoesFuncionario } from "@/api/funcoesPermissaoApiCall";
import { useQuery } from "@tanstack/react-query";

export function useBuscarPermissoesFuncionario(funcaoId: number) {
  const query = useQuery({
    queryKey: ["permissoesFuncionario", funcaoId],
    queryFn: () => buscarPermissoesFuncionario(funcaoId),
    enabled: !!funcaoId,
    retry: 0,
    refetchOnWindowFocus: false,
    staleTime: 1000 * 60 * 5,
  });

  return {
    ...query,
    permissoesFuncionario: query.data?.dados ?? null,
  };
}
