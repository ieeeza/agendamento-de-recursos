import { fireEvent, render, screen, waitFor } from "@testing-library/react";
import Salas from "../page";
import React from "react";
import { useRouter } from "next/navigation";
import { useUserContext } from "@/context/userContext";
import { useAgendarSala } from "@/hooks/reactQuery/Salas/useAgendarSala";
import { useBuscarAgendamentosSala } from "@/hooks/reactQuery/Salas/useBuscarAgendamentosSala";
import { useBuscarSalasAtivas } from "@/hooks/reactQuery/Salas/buscarSalasAtivas";
import { useCriarDesejoAgendamentosSalas } from "@/hooks/reactQuery/desejoAgendamentosSalas/useCriarDesejoAgendamentosSala";

jest.mock("next/navigation", () => ({
  useRouter: jest.fn(),
}));

jest.mock("@/context/userContext", () => ({
  useUserContext: jest.fn(),
}));

jest.mock("@/hooks/reactQuery/Salas/useAgendarSala", () => ({ useAgendarSala: jest.fn() }));
jest.mock("@/hooks/reactQuery/Salas/useBuscarAgendamentosSala", () => ({ useBuscarAgendamentosSala: jest.fn() }));
jest.mock("@/hooks/reactQuery/Salas/buscarSalasAtivas", () => ({ useBuscarSalasAtivas: jest.fn() }));
jest.mock("@/hooks/reactQuery/desejoAgendamentosSalas/useCriarDesejoAgendamentosSala", () => ({
  useCriarDesejoAgendamentosSalas: jest.fn(),
}));

jest.mock("react-toastify", () => ({
  toast: {
    error: jest.fn(),
    success: jest.fn(),
  },
}));

describe("Componente Salas (src/components/Salas/page.tsx)", () => {
  const mockBuscarAgendamentosSala = jest.fn();
  const mockPush = jest.fn();

  beforeEach(() => {
    jest.clearAllMocks();
    (useRouter as jest.Mock).mockReturnValue({ push: mockPush });
    (useUserContext as jest.Mock).mockReturnValue({ email: "user@example.com", adm: false });

    (useAgendarSala as jest.Mock).mockReturnValue({
      mutate: jest.fn(),
      isPending: false,
    });

    mockBuscarAgendamentosSala.mockResolvedValue({
      sucesso: true,
      mensagem: "Agendamentos encontrados",
      dados: [
        {
          id: 1,
          salaName: "Sala 01",
          funcionarioName: "demo.user@example.com",
          data: "2026-06-02",
          descricao: "Aula de matemática",
          horarioInicio: "08:00",
          horarioTermino: "09:00",
          som: false,
        },
      ],
    });
    (useBuscarAgendamentosSala as jest.Mock).mockReturnValue({
      mutateAsync: mockBuscarAgendamentosSala,
      isPending: false,
    });

    (useCriarDesejoAgendamentosSalas as jest.Mock).mockReturnValue({
      mutate: jest.fn(),
      isPending: false,
    });

    (useBuscarSalasAtivas as jest.Mock).mockReturnValue({
      salas: [
        { id: 1, salaName: "Sala 01", ativo: true, observacao: "" },
        { id: 2, salaName: "Laboratório", ativo: true, observacao: "" },
      ],
      isLoading: false,
      isError: false,
    });
  });

  it("deve renderizar a interface principal de Salas e seus filtros atuais", () => {
    render(<Salas />);

    expect(screen.getByText("Filtros")).toBeInTheDocument();
    expect(screen.getByText("Buscar disponibilidade de sala")).toBeInTheDocument();
    expect(screen.getByTitle("Selecione a data")).toBeInTheDocument();
    expect(screen.getByTitle("Selecione a sala")).toBeInTheDocument();
    expect(screen.getByRole("button", { name: /Buscar/i })).toBeInTheDocument();
    expect(screen.getByTitle("Lista de agendamentos")).toBeInTheDocument();
    expect(screen.queryByText("Descrição do agendamento")).not.toBeInTheDocument();
  });

  it("deve exibir agenda e formulário depois de buscar uma sala", async () => {
    render(<Salas />);

    selecionarSala("Sala 01");
    fireEvent.click(screen.getByRole("button", { name: /Buscar/i }));

    await waitFor(() => {
      expect(mockBuscarAgendamentosSala).toHaveBeenCalledWith({
        sala: "Sala 01",
        data: expect.any(String),
      });
    });

    expect(await screen.findByText("Agendamentos encontrados")).toBeInTheDocument();
    expect(screen.getByText(/Descrição do agendamento/)).toBeInTheDocument();
    expect(screen.getByText(/Salas agendadas no dia/)).toBeInTheDocument();
    expect(screen.getByText(/Aula de matemática/)).toBeInTheDocument();
  });

  function selecionarSala(sala: string) {
    fireEvent.change(screen.getByTitle("Selecione a sala"), { target: { value: sala } });
  }
});
