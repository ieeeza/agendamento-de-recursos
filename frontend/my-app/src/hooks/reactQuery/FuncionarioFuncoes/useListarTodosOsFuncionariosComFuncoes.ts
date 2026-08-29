import { listarTodosOsFuncionariosComFuncoes } from "@/api/funcionarioFuncoesApiCalls";
import { useQuery } from "@tanstack/react-query";

export function useListarTodosOsFuncionariosComFuncoes() {
  const query = useQuery({
    queryKey: ["funcionariosComFuncoes"],
    queryFn: listarTodosOsFuncionariosComFuncoes,
    retry: 0,
    refetchOnWindowFocus: false,
    staleTime: 1000 * 60 * 5,
  });

  return {
    ...query,
    funcionariosComFuncoes: query.data?.dados || [],
  };
}
