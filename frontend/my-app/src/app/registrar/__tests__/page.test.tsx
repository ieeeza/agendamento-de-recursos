import { fireEvent, render, screen, waitFor } from "@testing-library/react";
import { useRouter } from "next/navigation";
import Registrar from "../page";
import { useCadastrarFuncionario } from "@/hooks/reactQuery/Funcionarios/useCadastrarFuncionario";

jest.mock("next/navigation", () => ({
  useRouter: jest.fn(),
}));

jest.mock("@/hooks/reactQuery/Funcionarios/useCadastrarFuncionario", () => ({
  useCadastrarFuncionario: jest.fn(),
}));

describe("Pagina de Registro", () => {
  const mockPush = jest.fn();

  function preencherFormulario({
    email = "user@example.com",
    confirmaEmail = "user@example.com",
    senha = "senha123",
    confirmarSenha = "senha123",
  } = {}) {
    const emailInputs = screen.getAllByPlaceholderText("user@example.com");
    fireEvent.change(emailInputs[0], { target: { value: email } });
    fireEvent.change(emailInputs[1], { target: { value: confirmaEmail } });

    const passwordInputs = screen.getAllByPlaceholderText("********");
    fireEvent.change(passwordInputs[0], { target: { value: senha } });
    fireEvent.change(passwordInputs[1], { target: { value: confirmarSenha } });
  }

  beforeEach(() => {
    jest.clearAllMocks();
    (useRouter as jest.Mock).mockReturnValue({ push: mockPush });
    (useCadastrarFuncionario as jest.Mock).mockReturnValue({ mutateAsync: jest.fn() });
  });

  it("deve renderizar o formulário de registro", () => {
    render(<Registrar />);

    const emailInputs = screen.getAllByPlaceholderText("user@example.com");
    expect(emailInputs.length).toBe(2);

    const passwordInputs = screen.getAllByPlaceholderText("********");
    expect(passwordInputs.length).toBe(2);

    expect(screen.getByRole("button", { name: /Criar Conta/i })).toBeInTheDocument();
    expect(screen.getByRole("button", { name: /Já tenho conta/i })).toBeInTheDocument();

    const btns = screen.getAllByRole("button");
    expect(btns.length).toBe(2);
  });

  it("deve mostrar mensagem de erro quando os campos estão vazios", async () => {
    render(<Registrar />);

    const btnCriarConta = screen.getByRole("button", { name: /Criar Conta/i });
    fireEvent.click(btnCriarConta);

    expect(await screen.findByText("Preencha todos os campos")).toBeInTheDocument();
    expect((useCadastrarFuncionario as jest.Mock).mock.results[0].value.mutateAsync).not.toHaveBeenCalled();
  });

  it("deve mostrar mensagem de erro quando os emails não coincidem", async () => {
    render(<Registrar />);

    preencherFormulario({ confirmaEmail: "outro@teste.com" });

    const btnCriarConta = screen.getByRole("button", { name: /Criar Conta/i });
    fireEvent.click(btnCriarConta);

    expect(await screen.findByText("Os emails não coincidem")).toBeInTheDocument();
    expect((useCadastrarFuncionario as jest.Mock).mock.results[0].value.mutateAsync).not.toHaveBeenCalled();
  });

  it("deve mostrar mensagem de erro para email inválido", async () => {
    render(<Registrar />);

    preencherFormulario({ email: "invalid-email", confirmaEmail: "invalid-email" });

    fireEvent.click(screen.getByRole("button", { name: /Criar conta/i }));

    expect(await screen.findByText("Informe um endereço de email válido")).toBeInTheDocument();
    expect((useCadastrarFuncionario as jest.Mock).mock.results[0].value.mutateAsync).not.toHaveBeenCalled();
  });

  it("deve chamar a API quando o formulário estiver válido", async () => {
    const cadastrarFuncionario = jest.fn().mockResolvedValue({
      sucesso: true,
      mensagem: "Cadastro criado com sucesso",
    });
    (useCadastrarFuncionario as jest.Mock).mockReturnValue({ mutateAsync: cadastrarFuncionario });

    render(<Registrar />);

    preencherFormulario();

    fireEvent.click(screen.getByRole("button", { name: /Criar conta/i }));

    await waitFor(() => {
      expect(cadastrarFuncionario).toHaveBeenCalledWith({
        email: "user@example.com",
        senha: "senha123",
      });
    });
  });
});
