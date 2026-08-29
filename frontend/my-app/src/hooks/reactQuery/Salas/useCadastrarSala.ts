import { CadastrarSalas } from "@/api/salasApiCalls";
import { NovaSala } from "@/types/salas/sala";
import { useMutation, useQueryClient } from "@tanstack/react-query";

export function useCadastrarSala() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ sala }: { sala: NovaSala }) => CadastrarSalas(sala),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["salasAtivas"] });
    },
  });
}
