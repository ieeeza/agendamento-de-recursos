import { CriarAlerta } from "@/api/alertaApiCalls";
import { NovoAlerta } from "@/types/alertas/alerta";
import { useMutation, useQueryClient } from "@tanstack/react-query";

export function useCriarAlerta() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async ({ alerta }: { alerta: NovoAlerta }) => {
      const response = await CriarAlerta(alerta);

      if (!response.sucesso) {
        throw new Error(response.mensagem ?? "Erro ao criar alerta");
      }

      return response.dados;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["alertas"] });
    },
  });
}
