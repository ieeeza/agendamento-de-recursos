import { listarTodosOsFuncionariosPelaFuncao } from "@/api/funcionarioFuncoesApiCalls";
import { useQuery } from "@tanstack/react-query";
import { useMemo } from "react";

export function useListarTodosOsFuncionariosPelaFuncao(funcaoNome: string) {
  const query = useQuery({
    queryKey: ["listarTodosOsFuncionariosPelaFuncao", funcaoNome],
    queryFn: () => listarTodosOsFuncionariosPelaFuncao(funcaoNome),
    retry: 0,
    refetchOnWindowFocus: false,
    staleTime: 1000 * 60 * 5,
  });

  const funcionarioComAFuncao = useMemo(() => query.data?.dados ?? [], [query.data?.dados]);

  return {
    ...query,
    funcionarioComAFuncao,
  };
}
