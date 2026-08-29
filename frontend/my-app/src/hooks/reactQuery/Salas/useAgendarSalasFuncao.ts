import { AgendarSalaFuncao } from "@/api/salasApiCalls";
import { AgendamentoSalasFuncaoType } from "@/types/agendamentos/agendamentosSalasFuncaoType";
import { useMutation } from "@tanstack/react-query";
import { toast } from "react-toastify";

export function useAgendarSalaFuncao() {
  return useMutation({
    mutationKey: ["agendarSalaFuncao"],
    mutationFn: async (dadosAgendamento: AgendamentoSalasFuncaoType) => AgendarSalaFuncao(dadosAgendamento),

    onSuccess(data) {
      if (data.dados && !data.dados.conflitados && !data.dados.conflitosDeHorarios) {
        toast.success("Todos os agendamento foram realizados com sucesso!");
      } else {
        toast.warn("Agendamento realizado, mas houve conflitos. Verifique os detalhes.");
      }
    },

    onError() {
      toast.error("Erro ao criar agendamento. Verifique os dados e tente novamente.");
    },
  });
}
