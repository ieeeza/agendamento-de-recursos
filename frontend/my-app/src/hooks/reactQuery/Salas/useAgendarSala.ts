import { AgendarSala } from "@/api/salasApiCalls";
import { ResponseApiType } from "@/types/api/response";
import { AgendamentoSala, ResultadoAgendamentosSala } from "@/types/salas/sala";
import { useMutation, useQueryClient } from "@tanstack/react-query";

export function useAgendarSala() {
  const queryClient = useQueryClient();

  return useMutation<ResponseApiType<ResultadoAgendamentosSala>, Error, { listaDeAgendamentos: AgendamentoSala[] }>({
    mutationFn: async ({ listaDeAgendamentos }) => {
      const response = await AgendarSala(listaDeAgendamentos);

      if (!response.sucesso) {
        throw new Error(response.mensagem ?? "Erro ao agendar sala");
      }

      return response;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["agendamentosSala"] });
      queryClient.invalidateQueries({ queryKey: ["agendamentosSalasFuncionario"] });
    },
  });
}
