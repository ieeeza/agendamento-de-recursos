import { render, screen } from "@testing-library/react";
import Configuracoes from "../page";
import React from "react";
import { useUserContext } from "@/context/userContext";

const mockAlertas: never[] = [];
const mockSalas: never[] = [];
const mockNotebooks: never[] = [];
const mockDispositivosDiversos: never[] = [];
const mockDiasBloqueados: never[] = [];

jest.mock("@/context/userContext", () => ({
  useUserContext: jest.fn(),
}));

jest.mock("@/hooks/reactQuery/Alertas/useBuscarAlertas", () => ({
  useBuscarAlertas: jest.fn(() => ({ alertas: mockAlertas, isLoading: false, isError: false })),
}));

jest.mock("@/hooks/reactQuery/Alertas/useDeletarAlerta", () => ({
  useDeletarAlerta: jest.fn(() => ({ mutate: jest.fn(), isPending: false })),
}));

jest.mock("@/hooks/reactQuery/Salas/buscarSalasAtivas", () => ({
  useBuscarSalasAtivas: jest.fn(() => ({ salas: mockSalas, refetch: jest.fn() })),
}));

jest.mock("@/hooks/reactQuery/Salas/useBuscarAgendamentosSalasFuncionario", () => ({
  useBuscarAgendamentosSalasFuncionario: jest.fn(() => ({ mutateAsync: jest.fn() })),
}));

jest.mock("@/hooks/reactQuery/Salas/useDeletarAgendamentoSalaAdministrador", () => ({
  useDeletarAgendamentoSalaAdministrador: jest.fn(() => ({ mutateAsync: jest.fn() })),
}));

jest.mock("@/hooks/reactQuery/Salas/useDeletarSala", () => ({
  useDeletarSala: jest.fn(() => ({ mutateAsync: jest.fn() })),
}));

jest.mock("@/hooks/reactQuery/notebooks/useBuscarNotebooksNoSistema", () => ({
  useBuscarNotebooksNoSistema: jest.fn(() => ({ notebooksAtivos: mockNotebooks, refetch: jest.fn() })),
}));

jest.mock("@/hooks/reactQuery/notebooks/useBuscarNotebooksAgendadosAtivos", () => ({
  useBuscarNotebooksAgendadosAtivos: jest.fn(() => ({ mutateAsync: jest.fn() })),
}));

jest.mock("@/hooks/reactQuery/notebooks/useDeletarAgendamentoNotebookAdministrador", () => ({
  useDeletarAgendamentoNotebookAdministrador: jest.fn(() => ({ mutateAsync: jest.fn() })),
}));

jest.mock("@/hooks/reactQuery/notebooks/useDeletarNotebook", () => ({
  useDeletarNotebook: jest.fn(() => ({ mutateAsync: jest.fn() })),
}));

jest.mock("@/hooks/reactQuery/notebooks/useMudarEstadoNotebook", () => ({
  useMudarEstadoNotebook: jest.fn(() => ({ mutateAsync: jest.fn() })),
}));

jest.mock("@/hooks/reactQuery/dispositivosDiversos/useBuscarDispositivosDiversosNoSistema", () => ({
  useBuscarDispositivosDiversosNoSistema: jest.fn(() => ({ dispositivosDiversos: mockDispositivosDiversos, refetch: jest.fn() })),
}));

jest.mock("@/hooks/reactQuery/dispositivosDiversos/useBuscarAgendamentosDispositivosDiversosAtivos", () => ({
  useBuscarAgendamentosDispositivosDiversosAtivos: jest.fn(() => ({ mutateAsync: jest.fn() })),
}));

jest.mock("@/hooks/reactQuery/dispositivosDiversos/useDeletarAgendamentoDispositivoDiversoAdministrador", () => ({
  useDeletarAgendamentoDispositivoDiversoAdministrador: jest.fn(() => ({ mutateAsync: jest.fn() })),
}));

jest.mock("@/hooks/reactQuery/dispositivosDiversos/useDeletarDispositivoDiverso", () => ({
  useDeletarDispositivoDiverso: jest.fn(() => ({ mutateAsync: jest.fn() })),
}));

jest.mock("@/hooks/reactQuery/Funcionarios/useBuscarFuncionario", () => ({
  useBuscarFuncionario: jest.fn(() => ({ mutateAsync: jest.fn() })),
}));

jest.mock("@/hooks/reactQuery/DiasBloqueados/useBuscarDiasBloqueados", () => ({
  useBuscarDiasBloqueados: jest.fn(() => ({ diasBloqueados: mockDiasBloqueados, refetch: jest.fn() })),
}));

jest.mock("@/hooks/reactQuery/DiasBloqueados/useDeletarDiaBloqueado", () => ({
  useDeletarDiaBloqueado: jest.fn(() => ({ mutateAsync: jest.fn() })),
}));

jest.mock("../funcaoComponent", () => {
  const MockFuncaoComponent = () => <section>Funções / Grupos</section>;
  MockFuncaoComponent.displayName = "FuncaoComponent";
  return MockFuncaoComponent;
});

describe("Componente Configuracoes (src/components/Configuracoes/page.tsx)", () => {
  beforeEach(() => {
    jest.clearAllMocks();
    (useUserContext as jest.Mock).mockReturnValue({ email: "admin@example.com" });
  });

  it("deve renderizar as seções principais de configurações", () => {
    render(<Configuracoes />);

    expect(screen.getByText("Alertas Ativos")).toBeInTheDocument();
    expect(screen.getByText("Bloqueios de data ativos")).toBeInTheDocument();
    expect(screen.getByText("Agendamentos Ativos – Salas")).toBeInTheDocument();
    expect(screen.getByText("Agendamentos Ativos – Notebooks")).toBeInTheDocument();
    expect(screen.getByText("Agendamentos Ativos – Dispositivos Diversos")).toBeInTheDocument();
    expect(screen.getByText("Funcionário Ativo")).toBeInTheDocument();
    expect(screen.getByText("Funções / Grupos")).toBeInTheDocument();
    expect(screen.getByText("Salas Ativas")).toBeInTheDocument();
    expect(screen.getByText("Notebooks Ativos")).toBeInTheDocument();
    expect(screen.getByText("Dispositivos Diversos")).toBeInTheDocument();
    expect(screen.getByRole("button", { name: "Criar Alerta" })).toBeInTheDocument();
    expect(screen.getByRole("button", { name: "Criar bloqueio" })).toBeInTheDocument();
    expect(screen.getByRole("button", { name: "Adicionar nova sala" })).toBeInTheDocument();
    expect(screen.getByRole("button", { name: "Adicionar novo notebook" })).toBeInTheDocument();
    expect(screen.getByRole("button", { name: "Adicionar novo dispositivo" })).toBeInTheDocument();
    expect(screen.getAllByPlaceholderText("Buscar por email ou ID")).toHaveLength(3);
    expect(screen.getByPlaceholderText("Buscar por email")).toBeInTheDocument();
  });
});
