import { AgendamentoDispositivoDiverso } from "@/types/dispositivosDiversos/dispositivoDiverso";
import {
  horariosConflitam,
  validarDataNaoPassada,
  validarDataObrigatoria,
  validarDescricao,
  validarIntervaloHorario,
  ValidationResult,
  validationOk,
} from "./agendamentoValidationHelpers";

export function validarBuscaDispositivosDiversosDisponiveis(
  agendamento: Pick<AgendamentoDispositivoDiverso, "data" | "horarioInicio" | "horarioFim">,
): ValidationResult {
  const dataResultado = validarDataObrigatoria(agendamento.data, "A data do agendamento");
  if (!dataResultado.valido) return dataResultado;

  const dataPassadaResultado = validarDataNaoPassada(agendamento.data, "A data do agendamento");
  if (!dataPassadaResultado.valido) return dataPassadaResultado;

  return validarIntervaloHorario(agendamento.horarioInicio, agendamento.horarioFim);
}

export function validarBuscaAgendamentosDispositivosDiversosData(
  agendamento: Pick<AgendamentoDispositivoDiverso, "data">,
): ValidationResult {
  const dataResultado = validarDataObrigatoria(agendamento.data, "A data do agendamento");
  if (!dataResultado.valido) return dataResultado;

  return validarDataNaoPassada(agendamento.data, "A data do agendamento");
}

export function validarAgendamentoDispositivoDiverso(
  agendamento: AgendamentoDispositivoDiverso,
  agendamentosNaLista: AgendamentoDispositivoDiverso[] = [],
): ValidationResult {
  if (!agendamento.emailFuncionario?.trim()) {
    return { valido: false, mensagem: "O e-mail do funcionário é obrigatório." };
  }

  if (!agendamento.emailFuncionario.includes("@")) {
    return { valido: false, mensagem: "O e-mail do funcionário é inválido." };
  }

  if (!agendamento.patrimonio?.trim()) {
    return { valido: false, mensagem: "Selecione pelo menos um dispositivo para agendar." };
  }

  if (!agendamento.nome?.trim()) {
    return { valido: false, mensagem: "O nome do dispositivo é obrigatório." };
  }

  const disponibilidadeResultado = validarBuscaDispositivosDiversosDisponiveis(agendamento);
  if (!disponibilidadeResultado.valido) return disponibilidadeResultado;

  const descricaoResultado = validarDescricao(agendamento.descricao);
  if (!descricaoResultado.valido) return descricaoResultado;

  if (typeof agendamento.ativo !== "boolean") {
    return { valido: false, mensagem: "O estado do agendamento é inválido." };
  }

  const temConflitoNaLista = agendamentosNaLista.some(
    (agendamentoNaLista) =>
      agendamentoNaLista.patrimonio === agendamento.patrimonio &&
      agendamentoNaLista.data === agendamento.data &&
      horariosConflitam(
        agendamentoNaLista.horarioInicio,
        agendamentoNaLista.horarioFim,
        agendamento.horarioInicio,
        agendamento.horarioFim,
      ),
  );

  if (temConflitoNaLista) {
    return { valido: false, mensagem: "Esse agendamento conflita com outro que já está na lista." };
  }

  return validationOk;
}

export function validarListaAgendamentosDispositivosDiversos(agendamentos: AgendamentoDispositivoDiverso[]): ValidationResult {
  if (agendamentos.length === 0) {
    return { valido: false, mensagem: "Selecione pelo menos um dispositivo para agendar." };
  }

  for (const [index, agendamento] of agendamentos.entries()) {
    const agendamentosAnteriores = agendamentos.slice(0, index);
    const resultado = validarAgendamentoDispositivoDiverso(agendamento, agendamentosAnteriores);
    if (!resultado.valido) return resultado;
  }

  return validationOk;
}
