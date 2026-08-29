import { DeletarAgendamentosFuncao } from "@/api/salasApiCalls";
import { AgendamentoSala } from "@/types/salas/sala";
import { useMutation } from "@tanstack/react-query";

export function useDeletarAgendamentosSalasFuncao() {
  return useMutation({
    mutationKey: ["deletarAgendamentosSalasFuncao"],
    mutationFn: ({ emailFuncionario, agendamentosConflitados }: { emailFuncionario: string; agendamentosConflitados: AgendamentoSala[] }) =>
      DeletarAgendamentosFuncao(emailFuncionario, agendamentosConflitados),

    onError: (error) => {
      console.error("Erro ao deletar agendamentos de salas da função:", error);
    },
  });
}
