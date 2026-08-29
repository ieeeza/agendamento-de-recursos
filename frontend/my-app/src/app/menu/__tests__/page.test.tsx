import { render, screen, fireEvent, waitFor } from "@testing-library/react";
import Menu from "../page";
import React from "react";
import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { useRouter } from "next/navigation";
import { useUserContext } from "@/context/userContext";
import { logout } from "@/api/refreshTokenApiCalls";

function renderWithQueryClient(ui: React.ReactElement) {
  const queryClient = new QueryClient({
    defaultOptions: {
      queries: {
        retry: false,
      },
      mutations: {
        retry: false,
      },
    },
  });

  return render(<QueryClientProvider client={queryClient}>{ui}</QueryClientProvider>);
}

jest.mock("next/navigation", () => ({
  useRouter: jest.fn(),
}));

jest.mock("@/context/userContext", () => ({
  useUserContext: jest.fn(),
}));

jest.mock("@/api/refreshTokenApiCalls", () => ({
  logout: jest.fn(),
}));

jest.mock("@/components/Salas/page", () => {
  const MockSalas = () => <div data-testid="mock-salas">Salas</div>;
  MockSalas.displayName = "Salas";
  return MockSalas;
});
jest.mock("@/components/Notebooks/page", () => {
  const MockNotebooks = () => <div data-testid="mock-notebooks">Notebooks</div>;
  MockNotebooks.displayName = "Notebooks";
  return MockNotebooks;
});
jest.mock("@/components/Setor/page", () => {
  const MockSetor = () => <div data-testid="mock-setor">Setor</div>;
  MockSetor.displayName = "Setor";
  return MockSetor;
});
jest.mock("@/components/Perfil/page", () => {
  const MockPerfil = () => <div data-testid="mock-perfil">Perfil</div>;
  MockPerfil.displayName = "Perfil";
  return MockPerfil;
});
jest.mock("@/components/Configuracoes/page", () => {
  const MockConfiguracoes = () => <div data-testid="mock-configuracoes">Configuracoes</div>;
  MockConfiguracoes.displayName = "Configuracoes";
  return MockConfiguracoes;
});

describe("Página Menu (app/menu/page.tsx)", () => {
  const mockPush = jest.fn();
  const mockSetEmail = jest.fn();
  const mockSetFuncao = jest.fn();
  const mockSetAdm = jest.fn();

  beforeEach(() => {
    jest.clearAllMocks();
    (useRouter as jest.Mock).mockReturnValue({ push: mockPush });
    (logout as jest.Mock).mockResolvedValue(undefined);
  });

  it("deve redirecionar para '/' sem mostrar aviso se não houver sessão restaurada", () => {
    (useUserContext as jest.Mock).mockReturnValue({ email: null, adm: false, carregandoSessao: false });

    renderWithQueryClient(<Menu />);

    expect(mockPush).toHaveBeenCalledWith("/");
  });

  it("deve renderizar o menu com as opções padrões para usuários normais", () => {
    (useUserContext as jest.Mock).mockReturnValue({ email: "user@example.com", adm: false, carregandoSessao: false });

    renderWithQueryClient(<Menu />);

    expect(screen.getByText("Navegação")).toBeInTheDocument();
    expect(screen.getByText("Salas", { selector: "button p" })).toBeInTheDocument();
    expect(screen.getByText("Notebooks", { selector: "button p" })).toBeInTheDocument();
    expect(screen.getByText("Perfil", { selector: "button p" })).toBeInTheDocument();
    expect(screen.getByText("Setor", { selector: "button p" })).toBeInTheDocument();
    expect(screen.queryByText("Configurações")).not.toBeInTheDocument();
    expect(screen.getByTestId("mock-salas")).toBeInTheDocument();
  });

  it("deve renderizar a opção Configurações para usuários administradores", () => {
    (useUserContext as jest.Mock).mockReturnValue({ email: "admin@example.com", adm: true, carregandoSessao: false });

    renderWithQueryClient(<Menu />);

    const btnConfiguracoes = screen.getByText("Configurações", { selector: "button p" }).closest("button");
    expect(btnConfiguracoes).toBeInTheDocument();

    fireEvent.click(btnConfiguracoes!);

    expect(screen.getByTestId("mock-configuracoes")).toBeInTheDocument();
  });

  it("deve alternar as seções ativas ao clicar no menu", () => {
    (useUserContext as jest.Mock).mockReturnValue({ email: "user@example.com", adm: false, carregandoSessao: false });

    renderWithQueryClient(<Menu />);

    const btnNotebooks = screen.getByText("Notebooks", { selector: "button p" }).closest("button");
    fireEvent.click(btnNotebooks!);
    
    expect(screen.getByTestId("mock-notebooks")).toBeInTheDocument();
    expect(screen.queryByTestId("mock-salas")).not.toBeInTheDocument();
  });

  it("deve fazer logoff pela API, limpar o contexto e redirecionar para '/'", async () => {
    (useUserContext as jest.Mock).mockReturnValue({
      email: "user@example.com",
      adm: false,
      setEmail: mockSetEmail,
      setFuncao: mockSetFuncao,
      setAdm: mockSetAdm,
      carregandoSessao: false,
    });

    renderWithQueryClient(<Menu />);
    
    const btnSair = screen.getByText("Sair");
    fireEvent.click(btnSair);
    
    await waitFor(() => {
      expect(logout).toHaveBeenCalled();
      expect(mockSetEmail).toHaveBeenCalledWith(null);
      expect(mockSetFuncao).toHaveBeenCalledWith(null);
      expect(mockSetAdm).toHaveBeenCalledWith(false);
      expect(mockPush).toHaveBeenCalledWith("/");
    });
  });
});
