import { DeletarDiaBloqueado } from "@/api/diaBloqueadoApiCalls";
import { useMutation, useQueryClient } from "@tanstack/react-query";

export function useDeletarDiaBloqueado() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ email, id }: { email: string; id: string }) => DeletarDiaBloqueado(email, id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["diasBloqueados"] });
    },
  });
}
