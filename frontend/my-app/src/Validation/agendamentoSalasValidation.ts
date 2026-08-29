import { AgendamentoSala } from "@/types/salas/sala";
import {
  ValidationResult,
  horariosConflitam,
  validarDataNaoPassada,
  validarDataObrigatoria,
  validarDescricao,
  validarIntervaloHorario,
  validationOk,
} from "./agendamentoValidationHelpers";

export function validarBuscaAgendamentosSala(agendamento: Pick<AgendamentoSala, "SalaName" | "data">): ValidationResult {
  if (!agendamento.SalaName?.trim()) {
    return { valido: false, mensagem: "Selecione a sala para buscar os agendamentos." };
  }

  const dataResultado = validarDataObrigatoria(agendamento.data, "A data do agendamento");
  if (!dataResultado.valido) return dataResultado;

  return validarDataNaoPassada(agendamento.data, "A data do agendamento");
}

export function validarAgendamentoSala(
  agendamento: AgendamentoSala,
  agendamentosNaLista: AgendamentoSala[] = [],
): ValidationResult {
  if (!agendamento.SalaName?.trim()) {
    return { valido: false, mensagem: "Selecione a sala para o agendamento." };
  }

  if (!agendamento.funcionarioName?.trim()) {
    return { valido: false, mensagem: "O e-mail do funcionário é obrigatório." };
  }

  if (!agendamento.funcionarioName.includes("@")) {
    return { valido: false, mensagem: "O e-mail do funcionário é inválido." };
  }

  const dataResultado = validarDataObrigatoria(agendamento.data, "A data do agendamento");
  if (!dataResultado.valido) return dataResultado;

  const dataPassadaResultado = validarDataNaoPassada(agendamento.data, "A data do agendamento");
  if (!dataPassadaResultado.valido) return dataPassadaResultado;

  const horarioResultado = validarIntervaloHorario(agendamento.horarioInicio, agendamento.horarioTermino);
  if (!horarioResultado.valido) return horarioResultado;

  const descricaoResultado = validarDescricao(agendamento.descricao);
  if (!descricaoResultado.valido) return descricaoResultado;

  if (typeof agendamento.ativo !== "boolean" || typeof agendamento.som !== "boolean") {
    return { valido: false, mensagem: "O estado do agendamento é inválido." };
  }

  const temConflitoNaLista = agendamentosNaLista.some(
    (agendamentoNaLista) =>
      agendamentoNaLista.SalaName === agendamento.SalaName &&
      agendamentoNaLista.data === agendamento.data &&
      horariosConflitam(
        agendamentoNaLista.horarioInicio,
        agendamentoNaLista.horarioTermino,
        agendamento.horarioInicio,
        agendamento.horarioTermino,
      ),
  );

  if (temConflitoNaLista) {
    return { valido: false, mensagem: "Esse agendamento conflita com outro que já está na lista." };
  }

  return validationOk;
}

export function validarListaAgendamentosSala(agendamentos: AgendamentoSala[]): ValidationResult {
  if (agendamentos.length === 0) {
    return { valido: false, mensagem: "Adicione pelo menos um agendamento à lista antes de enviar." };
  }

  for (const [index, agendamento] of agendamentos.entries()) {
    const agendamentosAnteriores = agendamentos.slice(0, index);
    const resultado = validarAgendamentoSala(agendamento, agendamentosAnteriores);
    if (!resultado.valido) return resultado;
  }

  return validationOk;
}
