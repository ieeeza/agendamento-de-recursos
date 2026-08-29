import { DeletarAgendamentoSala } from "@/api/salasApiCalls";
import { useMutation, useQueryClient } from "@tanstack/react-query";

export function useDeletarAgendamentoSala() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, email }: { id: number; email: string }) => DeletarAgendamentoSala(id, email),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["agendamentosSalasFuncionario"] });
      queryClient.invalidateQueries({ queryKey: ["agendamentosSala"] });
    },
  });
}
