import { buscarFuncaoFuncionario } from "@/api/funcionarioFuncoesApiCalls";
import { useQuery } from "@tanstack/react-query";
import { useMemo } from "react";

export function useBuscarFuncaoFuncionarios(funcionarioId: string) {
  const query = useQuery({
    queryKey: ["buscarFuncaoFuncionario", funcionarioId],
    queryFn: () => buscarFuncaoFuncionario(funcionarioId),
    retry: 0,
    refetchOnWindowFocus: false,
    staleTime: 1000 * 60 * 5,
  });

  const funcoesDoFuncionario = useMemo(() => query.data?.dados ?? [], [query.data?.dados]);

  return {
    ...query,
    funcoesDoFuncionario,
  };
}
