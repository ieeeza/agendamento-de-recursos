import { DeletarAgendamentosSalaAdministrador } from "@/api/salasApiCalls";
import { useMutation, useQueryClient } from "@tanstack/react-query";

export function useDeletarAgendamentoSalaAdministrador() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, admin }: { id: number; admin: string }) => DeletarAgendamentosSalaAdministrador(id, admin),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["agendamentosSalasFuncionario"] });
      queryClient.invalidateQueries({ queryKey: ["agendamentosSala"] });
    },
  });
}
