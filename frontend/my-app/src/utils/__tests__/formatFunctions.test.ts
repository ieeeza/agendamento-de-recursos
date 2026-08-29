import { CriarDataLocal, FormatDate, FormatDateTime, FormatTime, FormatarDataEntrada } from "../formatFunctions";

describe("formatFunctions", () => {
  it("deve formatar horário quando a API retornar string", () => {
    expect(FormatTime("10:30:00")).toBe("10:30");
  });

  it("deve formatar horário quando a API retornar data e hora", () => {
    expect(FormatTime("2026-06-25T10:30:00")).toBe("10:30");
  });

  it("deve usar placeholder quando a API retornar horário nulo", () => {
    expect(FormatTime(null)).toBe("--:--");
  });

  it("deve formatar data pura sem depender de fuso horário", () => {
    expect(FormatDate("2026-06-25")).toBe("25/06/2026");
  });

  it("deve formatar data quando a API retornar data e hora", () => {
    expect(FormatDate("2026-06-25T10:30:00")).toBe("25/06/2026");
  });

  it("deve formatar data e hora sem timezone preservando os componentes recebidos", () => {
    expect(FormatDateTime("2026-06-25T10:30:00")).toBe("25/06/2026 - 10:30");
  });

  it("deve criar data local ao receber data pura", () => {
    expect(FormatarDataEntrada(CriarDataLocal("2026-06-25"))).toBe("2026-06-25");
  });
});
