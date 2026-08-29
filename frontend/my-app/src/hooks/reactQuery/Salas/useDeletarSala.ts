import { DeletarSalas } from "@/api/salasApiCalls";
import { useMutation, useQueryClient } from "@tanstack/react-query";

export function useDeletarSala() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ sala }: { sala: string }) => DeletarSalas(sala),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["salasAtivas"] });
    },
  });
}
