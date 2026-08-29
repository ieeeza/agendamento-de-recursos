import { render, screen, waitFor } from "@testing-library/react";
import Perfil from "../page";
import { useRouter } from "next/navigation";
import { useUserContext } from "@/context/userContext";
import { useBuscarAgendamentosSalasFuncionario } from "@/hooks/reactQuery/Salas/useBuscarAgendamentosSalasFuncionario";
import { useBuscarNotebooksAgendadosAtivos } from "@/hooks/reactQuery/notebooks/useBuscarNotebooksAgendadosAtivos";
import { useDeletarAgendamentoNotebook } from "@/hooks/reactQuery/notebooks/useDeletarAgendamentoNotebook";
import { useDeletarAgendamentoSala } from "@/hooks/reactQuery/Salas/useDeletarAgendamentoSala";

jest.mock("next/navigation", () => ({
  useRouter: jest.fn(),
}));

jest.mock("@/context/userContext", () => ({
  useUserContext: jest.fn(),
}));

jest.mock("@/hooks/reactQuery/Salas/useBuscarAgendamentosSalasFuncionario", () => ({ useBuscarAgendamentosSalasFuncionario: jest.fn() }));
jest.mock("@/hooks/reactQuery/notebooks/useBuscarNotebooksAgendadosAtivos", () => ({ useBuscarNotebooksAgendadosAtivos: jest.fn() }));
jest.mock("@/hooks/reactQuery/notebooks/useDeletarAgendamentoNotebook", () => ({ useDeletarAgendamentoNotebook: jest.fn() }));
jest.mock("@/hooks/reactQuery/Salas/useDeletarAgendamentoSala", () => ({ useDeletarAgendamentoSala: jest.fn() }));

jest.mock("@/components/images/logo", () => {
  const MockLogo = () => <div data-testid="app-loader">Loading</div>;
  MockLogo.displayName = "Logo";
  return MockLogo;
});

describe("Componente Perfil (src/components/Perfil/page.tsx)", () => {
  const mockBuscarSalas = jest.fn();
  const mockBuscarNotebooks = jest.fn();
  const mockPush = jest.fn();

  beforeEach(() => {
    jest.clearAllMocks();
    (useRouter as jest.Mock).mockReturnValue({ push: mockPush });
    (useUserContext as jest.Mock).mockReturnValue({ email: "user@example.com", adm: false });

    mockBuscarSalas.mockResolvedValue({ sucesso: true, dados: [] });
    mockBuscarNotebooks.mockResolvedValue({ sucesso: true, dados: [] });
    (useBuscarAgendamentosSalasFuncionario as jest.Mock).mockReturnValue({ mutateAsync: mockBuscarSalas });
    (useBuscarNotebooksAgendadosAtivos as jest.Mock).mockReturnValue({ mutateAsync: mockBuscarNotebooks });
    (useDeletarAgendamentoNotebook as jest.Mock).mockReturnValue({ mutateAsync: jest.fn() });
    (useDeletarAgendamentoSala as jest.Mock).mockReturnValue({ mutateAsync: jest.fn() });
  });

  it("deve renderizar as seções atuais do perfil e buscar agendamentos do usuário", async () => {
    render(<Perfil />);

    expect(screen.getByText("Notebooks")).toBeInTheDocument();
    expect(screen.getByText("Visualize e gerencie seus agendamentos de notebooks")).toBeInTheDocument();
    expect(screen.getByText("Salas")).toBeInTheDocument();
    expect(screen.getByText("Visualize e gerencie seus agendamentos de salas")).toBeInTheDocument();

    await waitFor(() => {
      expect(mockBuscarNotebooks).toHaveBeenCalledWith({ input: "user@example.com" });
      expect(mockBuscarSalas).toHaveBeenCalledWith({ input: "user@example.com" });
    });

    expect(await screen.findByText("Você não tem nenhum agendamento de notebook.")).toBeInTheDocument();
    expect(await screen.findByText("Você não tem nenhum agendamento de sala.")).toBeInTheDocument();
  });
});
