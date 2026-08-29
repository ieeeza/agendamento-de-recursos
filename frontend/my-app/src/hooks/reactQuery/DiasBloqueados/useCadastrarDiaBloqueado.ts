import { CadastrarDiaBloqueado } from "@/api/diaBloqueadoApiCalls";
import { NovoDiaBloqueado } from "@/types/bloqueios/diaBloqueado";
import { useMutation, useQueryClient } from "@tanstack/react-query";

export function useCadastrarDiaBloqueado() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ diaBloqueado }: { diaBloqueado: NovoDiaBloqueado }) => CadastrarDiaBloqueado(diaBloqueado),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["diasBloqueados"] });
      queryClient.invalidateQueries({ queryKey: ["salasAtivas"] });
      queryClient.invalidateQueries({ queryKey: ["notebooksNoSistema"] });
    },
  });
}
