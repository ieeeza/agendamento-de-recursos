import { render, screen, fireEvent, waitFor } from "@testing-library/react";
import LoginClient from "../loginClient";
import React from "react";
import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { useLogin } from "@/hooks/reactQuery/Funcionarios/useLogin";
import { useBuscarAlertas } from "@/hooks/reactQuery/Alertas/useBuscarAlertas";
import { useRouter, useSearchParams } from "next/navigation";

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
  useSearchParams: jest.fn(),
}));

jest.mock("@/context/userContext", () => ({
  useUserContext: jest.fn(() => ({
    email: null,
    setEmail: jest.fn(),
    setFuncao: jest.fn(),
    setAdm: jest.fn(),
    carregandoSessao: false,
  })),
}));

jest.mock("@/hooks/reactQuery/Funcionarios/useLogin", () => ({
  useLogin: jest.fn(),
}));

jest.mock("@/hooks/reactQuery/Alertas/useBuscarAlertas", () => ({
  useBuscarAlertas: jest.fn(),
}));

jest.mock("@/hooks/reactQuery/FuncionarioFuncoes/useBuscarFuncaoFuncionarioMutation", () => ({
  useBuscarFuncaoFuncionariosManual: jest.fn(() => ({
    mutateAsync: jest.fn().mockResolvedValue({ sucesso: true, dados: [] }),
  })),
}));

jest.mock("react-toastify", () => ({
  toast: {
    success: jest.fn(),
    error: jest.fn(),
  },
}));

jest.mock("../../components/ui/modalResetSenha", () => {
  const MockModalResetSenha = () => <div data-testid="modal-reset-senha">Modal Senha</div>;
  MockModalResetSenha.displayName = "ModalResetSenha";
  return MockModalResetSenha;
});
jest.mock("../../components/ui/modalTokenLogin", () => {
  const MockModalToken = () => <div data-testid="modal-token-login">Modal Token</div>;
  MockModalToken.displayName = "ModalToken";
  return MockModalToken;
});
jest.mock("@/components/images/logo", () => {
  const MockLoader = () => <div data-testid="app-loader">Loading</div>;
  const MockBrandMark = () => <div data-testid="brand-mark">Brand</div>;
  MockLoader.displayName = "AppLoader";
  MockBrandMark.displayName = "BrandMark";
  return { __esModule: true, default: MockLoader, BrandMark: MockBrandMark };
});

describe("LoginClient", () => {
  const mockPush = jest.fn();
  const mockGet = jest.fn();

  beforeEach(() => {
    jest.clearAllMocks();
    (useRouter as jest.Mock).mockReturnValue({ push: mockPush });
    mockGet.mockReturnValue(null);
    (useSearchParams as jest.Mock).mockReturnValue({ get: mockGet });
    (useLogin as jest.Mock).mockReturnValue({ mutateAsync: jest.fn() });
    (useBuscarAlertas as jest.Mock).mockReturnValue({
      alertas: [],
      isError: false,
    });
  });

  it("deve renderizar a tela de login corretamente", () => {
    renderWithQueryClient(<LoginClient />);

    expect(screen.getByText("Entrar", { selector: "h2" })).toBeInTheDocument();
    expect(screen.getByText("Informe seu e-mail e sua senha")).toBeInTheDocument();
    expect(screen.getByPlaceholderText("user@example.com")).toBeInTheDocument();
    expect(screen.getByPlaceholderText("Digite sua senha")).toBeInTheDocument();

    const btns = screen.getAllByRole("button", { name: /entrar/i });
    expect(btns.length).toBeGreaterThan(0);
  });

  it("deve navegar para registro ao clicar em Registrar-se", () => {
    renderWithQueryClient(<LoginClient />);

    fireEvent.click(screen.getByRole("button", { name: /Registrar-se/i }));

    expect(mockPush).toHaveBeenCalledWith("/registrar");
  });

  it("deve mostrar erro ao tentar logar com campos vazios", async () => {
    renderWithQueryClient(<LoginClient />);

    const btnEntrar = screen.getAllByText("Entrar", { selector: "button" })[0];
    fireEvent.click(btnEntrar);

    expect(await screen.findByText("Preencha todos os campos")).toBeInTheDocument();
    expect((useLogin as jest.Mock).mock.results[0].value.mutateAsync).not.toHaveBeenCalled();
  });

  it("deve mostrar erro se o endereço de e-mail for inválido", async () => {
    renderWithQueryClient(<LoginClient />);

    const emailInput = screen.getByPlaceholderText("user@example.com");
    const passwordInput = screen.getByPlaceholderText("Digite sua senha");
    const btnEntrar = screen.getAllByText("Entrar", { selector: "button" })[0];

    fireEvent.change(emailInput, { target: { value: "invalid-email" } });
    fireEvent.change(passwordInput, { target: { value: "123456" } });

    fireEvent.click(btnEntrar);

    expect(await screen.findByText("Informe um endereço de email válido.")).toBeInTheDocument();
    expect((useLogin as jest.Mock).mock.results[0].value.mutateAsync).not.toHaveBeenCalled();
  });

  it("deve chamar a API de login com credenciais válidas", async () => {
    const login = jest.fn().mockResolvedValueOnce({
      sucesso: true,
      dados: {
        name: "Teste da Silva",
        funcao: "Professor",
        adm: false,
      },
      mensagem: "Login efetuado com sucesso",
    });
    (useLogin as jest.Mock).mockReturnValue({ mutateAsync: login });

    renderWithQueryClient(<LoginClient />);

    const emailInput = screen.getByPlaceholderText("user@example.com");
    const passwordInput = screen.getByPlaceholderText("Digite sua senha");
    const btnEntrar = screen.getAllByText("Entrar", { selector: "button" })[0];

    fireEvent.change(emailInput, { target: { value: "user@example.com" } });
    fireEvent.change(passwordInput, { target: { value: "senha123" } });

    fireEvent.click(btnEntrar);

    await waitFor(() => {
      expect(login).toHaveBeenCalledWith({
        email: "user@example.com",
        senha: "senha123",
        manterConectado: false,
      });
    });
  });

  it("deve chamar a API de login com manterConectado verdadeiro quando o checkbox estiver marcado", async () => {
    const login = jest.fn().mockResolvedValueOnce({
      sucesso: true,
      dados: {
        name: "Teste da Silva",
        funcao: "Professor",
        adm: false,
      },
      mensagem: "Login efetuado com sucesso",
    });
    (useLogin as jest.Mock).mockReturnValue({ mutateAsync: login });

    renderWithQueryClient(<LoginClient />);

    const emailInput = screen.getByPlaceholderText("user@example.com");
    const passwordInput = screen.getByPlaceholderText("Digite sua senha");
    const manterConectadoCheckbox = screen.getByRole("checkbox", { name: /manter-me conectado/i });
    const btnEntrar = screen.getAllByText("Entrar", { selector: "button" })[0];

    fireEvent.change(emailInput, { target: { value: "user@example.com" } });
    fireEvent.change(passwordInput, { target: { value: "senha123" } });
    fireEvent.click(manterConectadoCheckbox);
    fireEvent.click(btnEntrar);

    await waitFor(() => {
      expect(login).toHaveBeenCalledWith({
        email: "user@example.com",
        senha: "senha123",
        manterConectado: true,
      });
    });
  });

  it("deve abrir o modal de 'Esqueci minha senha'", async () => {
    renderWithQueryClient(<LoginClient />);

    const btnEsqueciSenha = screen.getByText("Esqueci minha senha");
    fireEvent.click(btnEsqueciSenha);

    expect(await screen.findByTestId("modal-reset-senha")).toBeInTheDocument();
  });
});
