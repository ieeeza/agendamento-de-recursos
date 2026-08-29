import { DataAtualEntrada } from "@/utils/formatFunctions";

export interface ValidationResult {
  valido: boolean;
  mensagem: string;
}

export const validationOk: ValidationResult = {
  valido: true,
  mensagem: "",
};

const ISO_DATE_PATTERN = /^\d{4}-\d{2}-\d{2}$/;
const TIME_PATTERN = /^\d{2}:\d{2}$/;

export function todayIsoDate(): string {
  return DataAtualEntrada();
}

export function validarDataObrigatoria(data: string | null | undefined, campo: string): ValidationResult {
  if (!data) {
    return { valido: false, mensagem: `${campo} é obrigatória.` };
  }

  if (!ISO_DATE_PATTERN.test(data)) {
    return { valido: false, mensagem: `${campo} é inválida.` };
  }

  return validationOk;
}

export function validarDataNaoPassada(data: string, campo: string): ValidationResult {
  if (data < todayIsoDate()) {
    return { valido: false, mensagem: `${campo} não pode ser anterior à data atual.` };
  }

  return validationOk;
}

export function horarioParaMinutos(horario: string): number | null {
  if (!TIME_PATTERN.test(horario)) return null;

  const [hora, minuto] = horario.split(":").map(Number);
  if (hora < 0 || hora > 23 || minuto < 0 || minuto > 59) return null;

  return hora * 60 + minuto;
}

export function validarHorarioObrigatorio(horario: string | null | undefined, campo: string): ValidationResult {
  if (!horario) {
    return { valido: false, mensagem: `${campo} é obrigatório.` };
  }

  if (horarioParaMinutos(horario) === null) {
    return { valido: false, mensagem: `${campo} é inválido.` };
  }

  return validationOk;
}

export function validarIntervaloHorario(
  horarioInicio: string | null | undefined,
  horarioTermino: string | null | undefined,
): ValidationResult {
  const inicioObrigatorio = validarHorarioObrigatorio(horarioInicio, "O horário de início");
  if (!inicioObrigatorio.valido) return inicioObrigatorio;

  const terminoObrigatorio = validarHorarioObrigatorio(horarioTermino, "O horário de término");
  if (!terminoObrigatorio.valido) return terminoObrigatorio;

  const inicio = horarioParaMinutos(horarioInicio ?? "");
  const termino = horarioParaMinutos(horarioTermino ?? "");

  if (inicio === null || termino === null) {
    return { valido: false, mensagem: "Informe horários válidos para o agendamento." };
  }

  if (inicio >= termino) {
    return { valido: false, mensagem: "O horário de início deve ser anterior ao horário de término." };
  }

  const duracao = termino - inicio;
  if (duracao < 15) {
    return { valido: false, mensagem: "O agendamento deve ter duração mínima de 15 minutos." };
  }

  if (duracao > 12 * 60) {
    return { valido: false, mensagem: "O agendamento não pode ter duração maior que 12 horas." };
  }

  const horarioMinimo = 6 * 60;
  const horarioMaximo = 23 * 60;

  if (inicio < horarioMinimo || termino > horarioMaximo) {
    return { valido: false, mensagem: "O agendamento deve estar entre 06:00 e 23:00." };
  }

  return validationOk;
}

export function horariosConflitam(
  inicioA: string,
  fimA: string,
  inicioB: string,
  fimB: string,
): boolean {
  const inicioMinutosA = horarioParaMinutos(inicioA);
  const fimMinutosA = horarioParaMinutos(fimA);
  const inicioMinutosB = horarioParaMinutos(inicioB);
  const fimMinutosB = horarioParaMinutos(fimB);

  if (inicioMinutosA === null || fimMinutosA === null || inicioMinutosB === null || fimMinutosB === null) {
    return false;
  }

  return inicioMinutosA < fimMinutosB && fimMinutosA > inicioMinutosB;
}

export function validarDescricao(descricao: string | null | undefined): ValidationResult {
  const descricaoTratada = descricao?.trim() ?? "";

  if (!descricaoTratada) {
    return { valido: false, mensagem: "A descrição do agendamento é obrigatória." };
  }

  if (descricaoTratada.length < 10) {
    return { valido: false, mensagem: "A descrição do agendamento deve conter pelo menos 10 caracteres." };
  }

  if (descricaoTratada.length > 500) {
    return { valido: false, mensagem: "A descrição do agendamento deve conter no máximo 500 caracteres." };
  }

  return validationOk;
}
