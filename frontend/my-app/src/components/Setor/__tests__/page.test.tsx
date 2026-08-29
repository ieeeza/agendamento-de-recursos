import { render, screen } from "@testing-library/react";
import Setor from "../page";
import { useRouter } from "next/navigation";
import { useUserContext } from "@/context/userContext";
import { useBuscarFuncaoFuncionarios } from "@/hooks/reactQuery/FuncionarioFuncoes/useBuscarFuncaoFuncionario";
import { toast } from "react-toastify";

jest.mock("next/navigation", () => ({
  useRouter: jest.fn(),
}));

jest.mock("@/context/userContext", () => ({
  useUserContext: jest.fn(),
}));

jest.mock("@/hooks/reactQuery/FuncionarioFuncoes/useBuscarFuncaoFuncionario", () => ({
  useBuscarFuncaoFuncionarios: jest.fn(),
}));

jest.mock("react-toastify", () => ({
  toast: {
    error: jest.fn(),
  },
}));

jest.mock("../funcoesAtribuidasFuncionarioComponent", () => {
  const MockFuncoesAtribuidasFuncionarioComponent = () => <section>Lista de funções atribuídas a você</section>;
  MockFuncoesAtribuidasFuncionarioComponent.displayName = "FuncoesAtribuidasFuncionarioComponent";
  return MockFuncoesAtribuidasFuncionarioComponent;
});

jest.mock("../funcionariosComFuncoesIguais", () => {
  const MockFuncionariosComFuncoesIguais = ({ funcaoNome }: { funcaoNome: string }) => (
    <section>Funcionários com a função {funcaoNome}</section>
  );
  MockFuncionariosComFuncoesIguais.displayName = "FuncionariosComFuncoesIguais";
  return MockFuncionariosComFuncoesIguais;
});

describe("Componente Setor (src/components/Setor/page.tsx)", () => {
  const mockPush = jest.fn();

  beforeEach(() => {
    jest.clearAllMocks();
    (useRouter as jest.Mock).mockReturnValue({ push: mockPush });
    (useBuscarFuncaoFuncionarios as jest.Mock).mockReturnValue({ funcoesDoFuncionario: [] });
  });

  it("deve mostrar mensagem de carregamento se não houver email", () => {
    (useUserContext as jest.Mock).mockReturnValue({ email: null, funcao: null });

    render(<Setor />);

    expect(screen.getByText("Carregando informações...")).toBeInTheDocument();
    expect(toast.error).toHaveBeenCalledWith("Acesso negado. Faça login para ter acesso a essa pagina.");
    expect(mockPush).toHaveBeenCalledWith("/");
  });

  it("deve mostrar mensagem de sem atribuição se o usuário não tiver função", () => {
    (useUserContext as jest.Mock).mockReturnValue({ 
      email: "user@example.com",
      funcao: null 
    });

    render(<Setor />);

    expect(screen.getByText("Minhas funções")).toBeInTheDocument();
    expect(screen.getByText("Nenhuma função atribuída")).toBeInTheDocument();
  });

  it("deve renderizar a interface de grupo se o usuário tiver função", () => {
    (useUserContext as jest.Mock).mockReturnValue({ 
      email: "demo.user@example.com",
      funcao: "Operations"
    });
    (useBuscarFuncaoFuncionarios as jest.Mock).mockReturnValue({
      funcoesDoFuncionario: [
        {
          id: "1",
          funcionarioEmail: "demo.user@example.com",
          funcaoNome: "Operations",
          criadoEm: "2026-01-01T10:00:00",
          criadoPorFuncionarioEmail: "admin@example.com",
          ativo: true,
        },
      ],
    });

    render(<Setor />);

    expect(screen.getByText("Funções do grupo")).toBeInTheDocument();
    expect(screen.getByText("Demo User")).toBeInTheDocument();
    expect(screen.getByText("Funções ativas")).toBeInTheDocument();
    expect(screen.getByText("Lista de funções atribuídas a você")).toBeInTheDocument();
    expect(screen.getByText("Funcionários com a função Operations")).toBeInTheDocument();
  });
});
