import { render, screen, fireEvent, waitFor } from "@testing-library/react";
import ResetarSenhaClient from "../resetarSenhaClient";
import React from "react";
import { useResetarSenhaUsuario } from "@/hooks/reactQuery/Funcionarios/useResetarSenhaUsuario";
import { useRouter, useSearchParams } from "next/navigation";

jest.mock("next/navigation", () => ({
  useRouter: jest.fn(),
  useSearchParams: jest.fn(),
}));

jest.mock("@/hooks/reactQuery/Funcionarios/useResetarSenhaUsuario", () => ({
  useResetarSenhaUsuario: jest.fn(),
}));

jest.mock("@/components/images/logo", () => {
  const MockLogo = () => <div data-testid="app-loader">Loading</div>;
  MockLogo.displayName = "Logo";
  return MockLogo;
});

describe("ResetarSenhaClient", () => {
  const mockPush = jest.fn();
  const mockGet = jest.fn();

  function mockSearchParams(email: string | null, token: string | null) {
    mockGet.mockImplementation((key: string) => {
      if (key === "email") return email;
      if (key === "token") return token;
      return null;
    });
  }

  function preencherSenhas(senha: string, confirmaSenha = senha) {
    fireEvent.change(screen.getByPlaceholderText("Digite sua nova senha"), { target: { value: senha } });
    fireEvent.change(screen.getByPlaceholderText("Confirme sua nova senha"), { target: { value: confirmaSenha } });
  }

  beforeEach(() => {
    jest.clearAllMocks();
    mockGet.mockReturnValue(null);
    (useRouter as jest.Mock).mockReturnValue({ push: mockPush });
    (useSearchParams as jest.Mock).mockImplementation(() => ({
      get: mockGet,
    }));
    (useResetarSenhaUsuario as jest.Mock).mockReturnValue({ mutateAsync: jest.fn() });
  });

  it("deve renderizar o formulário de nova senha", () => {
    render(<ResetarSenhaClient />);

    expect(screen.getByText("🔒 Nova Senha")).toBeInTheDocument();
    expect(screen.getByPlaceholderText("Digite sua nova senha")).toBeInTheDocument();
    expect(screen.getByPlaceholderText("Confirme sua nova senha")).toBeInTheDocument();
    expect(screen.getByRole("button", { name: /Resetar senha/i })).toBeInTheDocument();
    expect(screen.getByRole("button", { name: /Ir para login/i })).toBeInTheDocument();
  });

  it("deve mostrar erro se o link não contiver email e token", async () => {
    render(<ResetarSenhaClient />);

    const btnResetar = screen.getByRole("button", { name: /Resetar senha/i });
    fireEvent.click(btnResetar);

    expect(await screen.findByText("Link inválido ou expirado.")).toBeInTheDocument();
    expect((useResetarSenhaUsuario as jest.Mock).mock.results[0].value.mutateAsync).not.toHaveBeenCalled();
  });

  it("deve mostrar erro ao tentar resetar com campos vazios", async () => {
    mockSearchParams("user@example.com", "token123");

    render(<ResetarSenhaClient />);

    const btnResetar = screen.getByRole("button", { name: /Resetar senha/i });
    fireEvent.click(btnResetar);

    expect(await screen.findByText("As senhas devem coincidir e ter no mínimo 8 caracteres")).toBeInTheDocument();
  });

  it("deve mostrar erro se as senhas não coincidirem", async () => {
    mockSearchParams("user@example.com", "token123");

    render(<ResetarSenhaClient />);

    preencherSenhas("senha123", "senhaDiferente");

    const btnResetar = screen.getByRole("button", { name: /Resetar senha/i });
    fireEvent.click(btnResetar);

    expect(await screen.findByText("As senhas devem coincidir e ter no mínimo 8 caracteres")).toBeInTheDocument();
  });

  it("deve chamar a API com sucesso e mostrar mensagem verde", async () => {
    mockSearchParams("user@example.com", "token123");

    const resetarSenha = jest.fn().mockResolvedValueOnce({ dados: null, mensagem: "Senha redefinida", sucesso: true });
    (useResetarSenhaUsuario as jest.Mock).mockReturnValue({ mutateAsync: resetarSenha });

    render(<ResetarSenhaClient />);

    preencherSenhas("senhaNova123");

    const btnResetar = screen.getByRole("button", { name: /Resetar senha/i });
    fireEvent.click(btnResetar);

    await waitFor(() => {
      expect(resetarSenha).toHaveBeenCalledWith({
        email: "user@example.com",
        novaSenha: "senhaNova123",
        token: "token123",
      });
    });

    expect(await screen.findByText("Senha resetada com sucesso! Você já pode fechar esta aba.")).toBeInTheDocument();
  });

  it("deve redirecionar para a home ao clicar em 'Ir para login'", () => {
    render(<ResetarSenhaClient />);

    const btnLogin = screen.getByRole("button", { name: /Ir para login/i });
    fireEvent.click(btnLogin);

    expect(mockPush).toHaveBeenCalledWith("/");
  });
});
