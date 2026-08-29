import { AgendamentoNotebook } from "@/types/notebooks/notebook";
import {
  ValidationResult,
  validarDataNaoPassada,
  validarDataObrigatoria,
  validarDescricao,
  validarIntervaloHorario,
  validationOk,
} from "./agendamentoValidationHelpers";
import { isEmailAllowed } from "@/config/app";

export function validarBuscaNotebooksDisponiveis(
  agendamento: AgendamentoNotebook,
  agendarVariosDias: boolean,
): ValidationResult {
  const dataResultado = validarBuscaAgendamentosNotebooksData(agendamento);
  if (!dataResultado.valido) return dataResultado;

  if (agendarVariosDias) {
    const dataEntregaResultado = validarDataObrigatoria(agendamento.dataEntrega, "A data de entrega");
    if (!dataEntregaResultado.valido) return dataEntregaResultado;

    const dataEntregaPassadaResultado = validarDataNaoPassada(agendamento.dataEntrega ?? "", "A data de entrega");
    if (!dataEntregaPassadaResultado.valido) return dataEntregaPassadaResultado;

    if (agendamento.dataEntrega && agendamento.data >= agendamento.dataEntrega) {
      return { valido: false, mensagem: "A data de início deve ser anterior à data de entrega." };
    }

    return validationOk;
  }

  return validarIntervaloHorario(agendamento.horarioInicio, agendamento.horarioTermino);
}

export function validarBuscaAgendamentosNotebooksData(agendamento: Pick<AgendamentoNotebook, "data">): ValidationResult {
  const dataResultado = validarDataObrigatoria(agendamento.data, "A data do agendamento");
  if (!dataResultado.valido) return dataResultado;

  const dataPassadaResultado = validarDataNaoPassada(agendamento.data, "A data do agendamento");
  if (!dataPassadaResultado.valido) return dataPassadaResultado;

  return validationOk;
}

export function validarAgendamentoNotebook(agendamento: AgendamentoNotebook): ValidationResult {
  if (!agendamento.funcionarioName?.trim()) {
    return { valido: false, mensagem: "O e-mail do funcionário é obrigatório." };
  }

  if (!isEmailAllowed(agendamento.funcionarioName)) {
    return { valido: false, mensagem: "O e-mail do funcionário é inválido." };
  }

  if (!agendamento.notebookPatrimonio?.trim()) {
    return { valido: false, mensagem: "Selecione pelo menos um notebook para agendar." };
  }

  const dataResultado = validarDataObrigatoria(agendamento.data, "A data do agendamento");
  if (!dataResultado.valido) return dataResultado;

  const dataPassadaResultado = validarDataNaoPassada(agendamento.data, "A data do agendamento");
  if (!dataPassadaResultado.valido) return dataPassadaResultado;

  const descricaoResultado = validarDescricao(agendamento.descricao);
  if (!descricaoResultado.valido) return descricaoResultado;

  if (typeof agendamento.ativo !== "boolean" || typeof agendamento.diaTodo !== "boolean") {
    return { valido: false, mensagem: "O estado do agendamento é inválido." };
  }

  if (agendamento.diaTodo) {
    const dataEntregaResultado = validarDataObrigatoria(agendamento.dataEntrega, "A data de entrega");
    if (!dataEntregaResultado.valido) return dataEntregaResultado;

    const dataEntregaPassadaResultado = validarDataNaoPassada(agendamento.dataEntrega ?? "", "A data de entrega");
    if (!dataEntregaPassadaResultado.valido) return dataEntregaPassadaResultado;

    if (agendamento.dataEntrega && agendamento.data >= agendamento.dataEntrega) {
      return { valido: false, mensagem: "A data de início deve ser anterior à data de entrega." };
    }

    if (agendamento.horarioInicio || agendamento.horarioTermino) {
      return { valido: false, mensagem: "Agendamentos por vários dias não devem enviar horário de início ou término." };
    }

    return validationOk;
  }

  if (agendamento.dataEntrega) {
    return { valido: false, mensagem: "A data de entrega só deve ser enviada em agendamentos por vários dias." };
  }

  return validarIntervaloHorario(agendamento.horarioInicio, agendamento.horarioTermino);
}

export function validarAgendamentosNotebooks(agendamentos: AgendamentoNotebook[]): ValidationResult {
  if (agendamentos.length === 0) {
    return { valido: false, mensagem: "Selecione pelo menos um notebook para agendar." };
  }

  for (const agendamento of agendamentos) {
    const resultado = validarAgendamentoNotebook(agendamento);
    if (!resultado.valido) return resultado;
  }

  return validationOk;
}
