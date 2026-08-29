import { AgendamentoNotebook } from "@/types/notebooks/notebook";
import { AgendamentoSala } from "@/types/salas/sala";
import { todayIsoDate } from "../agendamentoValidationHelpers";
import { validarAgendamentosNotebooks } from "../agendamentoNotebooksValidation";
import { validarAgendamentoSala } from "../agendamentoSalasValidation";

function addDaysIso(days: number): string {
  const date = new Date(`${todayIsoDate()}T12:00:00`);
  date.setDate(date.getDate() + days);

  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, "0");
  const day = String(date.getDate()).padStart(2, "0");

  return `${year}-${month}-${day}`;
}

describe("validacoes de agendamentos", () => {
  it("deve bloquear conflito de horario na lista de salas", () => {
    const agendamentoBase: AgendamentoSala = {
      SalaName: "Sala 01",
      funcionarioName: "user@example.com",
      data: addDaysIso(1),
      descricao: "Aula de matematica",
      horarioInicio: "08:00",
      horarioTermino: "09:00",
      ativo: true,
      som: false,
    };

    const resultado = validarAgendamentoSala(
      { ...agendamentoBase, horarioInicio: "08:30", horarioTermino: "09:30" },
      [agendamentoBase],
    );

    expect(resultado.valido).toBe(false);
    expect(resultado.mensagem).toMatch(/conflita/);
  });

  it("deve aceitar notebook de dia unico com horarios validos", () => {
    const agendamento: AgendamentoNotebook = {
      funcionarioName: "user@example.com",
      notebookPatrimonio: "NB-001",
      data: addDaysIso(1),
      dataEntrega: null,
      descricao: "Aula de ciencias",
      horarioInicio: "10:00",
      horarioTermino: "11:00",
      ativo: true,
      diaTodo: false,
    };

    expect(validarAgendamentosNotebooks([agendamento]).valido).toBe(true);
  });

  it("deve aceitar notebook de varios dias sem horarios", () => {
    const agendamento: AgendamentoNotebook = {
      funcionarioName: "user@example.com",
      notebookPatrimonio: "NB-001",
      data: addDaysIso(1),
      dataEntrega: addDaysIso(2),
      descricao: "Uso externo do colegio",
      horarioInicio: null,
      horarioTermino: null,
      ativo: true,
      diaTodo: true,
    };

    expect(validarAgendamentosNotebooks([agendamento]).valido).toBe(true);
  });

  it("deve bloquear notebook de varios dias com entrega igual ao inicio", () => {
    const data = addDaysIso(1);
    const agendamento: AgendamentoNotebook = {
      funcionarioName: "user@example.com",
      notebookPatrimonio: "NB-001",
      data,
      dataEntrega: data,
      descricao: "Uso externo do colegio",
      horarioInicio: null,
      horarioTermino: null,
      ativo: true,
      diaTodo: true,
    };

    const resultado = validarAgendamentosNotebooks([agendamento]);

    expect(resultado.valido).toBe(false);
    expect(resultado.mensagem).toMatch(/anterior/);
  });
});
