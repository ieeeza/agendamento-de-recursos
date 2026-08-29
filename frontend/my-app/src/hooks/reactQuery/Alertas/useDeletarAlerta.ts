import { DeletarAlerta } from "@/api/alertaApiCalls";
import { DeletarAlertaParams } from "@/types/alertas/alerta";
import { useMutation, useQueryClient } from "@tanstack/react-query";

export function useDeletarAlerta() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async ({ email, id }: DeletarAlertaParams) => {
      const response = await DeletarAlerta(email, id);

      if (!response.sucesso) {
        throw new Error(response.mensagem ?? "Erro ao deletar alerta");
      }

      return id;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["alertas"] });
    },
  });
}
