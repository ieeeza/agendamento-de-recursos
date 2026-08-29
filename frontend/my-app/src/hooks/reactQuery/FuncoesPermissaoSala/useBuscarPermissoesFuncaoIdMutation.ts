import { buscarPermissoesFuncionario } from "@/api/funcoesPermissaoApiCall";
import { useMutation } from "@tanstack/react-query";

export default function useBuscarPermissoesFuncaoId() {
  return useMutation({
    mutationKey: ["buscarPermissoesFuncaoId"],
    mutationFn: async (funcaoId: string) => await buscarPermissoesFuncionario(funcaoId),
  });
}
