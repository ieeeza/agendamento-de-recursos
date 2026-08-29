import { fireEvent, render, screen, waitFor } from "@testing-library/react";
import Notebooks from "../page";
import React from "react";
import { useRouter } from "next/navigation";
import { useUserContext } from "@/context/userContext";
import { useAgendarNotebooksDia } from "@/hooks/reactQuery/notebooks/useAgendarNotebooksDia";
import { useBuscarAgendamentosNotebooksData } from "@/hooks/reactQuery/notebooks/useBuscarAgendamentosNotebooksData";
import { useBuscarNotebooksDisponiveisData } from "@/hooks/reactQuery/notebooks/useBuscarNotebooksDisponiveisData";
import { useBuscarNotebooksDisponiveisDia } from "@/hooks/reactQuery/notebooks/useBuscarNotebooksDisponiveisDia";

jest.mock("next/navigation", () => ({
  useRouter: jest.fn(),
}));

jest.mock("@/context/userContext", () => ({
  useUserContext: jest.fn(),
}));

jest.mock("@/hooks/reactQuery/notebooks/useAgendarNotebooksDia", () => ({
  useAgendarNotebooksDia: jest.fn(),
}));
jest.mock("@/hooks/reactQuery/notebooks/useBuscarAgendamentosNotebooksData", () => ({
  useBuscarAgendamentosNotebooksData: jest.fn(),
}));
jest.mock("@/hooks/reactQuery/notebooks/useBuscarNotebooksDisponiveisDia", () => ({
  useBuscarNotebooksDisponiveisDia: jest.fn(),
}));
jest.mock("@/hooks/reactQuery/notebooks/useBuscarNotebooksDisponiveisData", () => ({
  useBuscarNotebooksDisponiveisData: jest.fn(),
}));

describe("Componente Notebooks (src/components/Notebooks/page.tsx)", () => {
  const mockBuscarAgendamentosData = jest.fn();
  const mockBuscarDisponiveisDia = jest.fn();
  const mockPush = jest.fn();

  beforeEach(() => {
    jest.clearAllMocks();
    (useRouter as jest.Mock).mockReturnValue({ push: mockPush });
    (useUserContext as jest.Mock).mockReturnValue({ email: "user@example.com", adm: false });

    mockBuscarAgendamentosData.mockResolvedValue({
      sucesso: true,
      dados: [
        {
          id: 10,
          notebookPatrimonio: "NB-010",
          funcionarioName: "demo.user@example.com",
          data: "2026-06-02",
          dataEntrega: null,
          descricao: "Aula de ciências",
          horarioInicio: "10:00",
          horarioTermino: "11:00",
        },
      ],
    });
    mockBuscarDisponiveisDia.mockResolvedValue({
      sucesso: true,
      mensagem: "Notebooks encontrados",
      dados: [{ patrimonio: "NB-001", observacao: "Bom estado", model: "Dell", disponivel: true }],
    });

    (useAgendarNotebooksDia as jest.Mock).mockReturnValue({ mutateAsync: jest.fn(), isPending: false });
    (useBuscarAgendamentosNotebooksData as jest.Mock).mockReturnValue({ mutateAsync: mockBuscarAgendamentosData, isPending: false });
    (useBuscarNotebooksDisponiveisDia as jest.Mock).mockReturnValue({ mutateAsync: mockBuscarDisponiveisDia, isPending: false });
    (useBuscarNotebooksDisponiveisData as jest.Mock).mockReturnValue({ mutateAsync: jest.fn(), isPending: false });
  });

  it("deve renderizar a interface principal de Notebooks com os filtros atuais", () => {
    render(<Notebooks />);

    expect(screen.getByText("Filtros")).toBeInTheDocument();
    expect(screen.getByText("Encontre notebooks disponíveis")).toBeInTheDocument();
    expect(screen.getByText("Agendar por vários dias")).toBeInTheDocument();
    expect(screen.getByTitle("Data do agendamento")).toBeInTheDocument();
    expect(screen.getByTitle("Horário de início")).toBeInTheDocument();
    expect(screen.getByTitle("Horário de término")).toBeInTheDocument();
    expect(screen.getByRole("button", { name: /Buscar/i })).toBeInTheDocument();
    expect(screen.queryByText(/Notebooks disponíveis/)).not.toBeInTheDocument();
  });

  it("deve exibir notebooks disponíveis e agenda do dia depois da busca", async () => {
    render(<Notebooks />);

    preencherHorario("10:00", "11:00");
    fireEvent.click(screen.getByRole("button", { name: /Buscar/i }));

    await waitFor(() => {
      expect(mockBuscarAgendamentosData).toHaveBeenCalledWith({ data: expect.any(String) });
      expect(mockBuscarDisponiveisDia).toHaveBeenCalledWith({
        data: expect.any(String),
        inicio: "10:00",
        fim: "11:00",
      });
    });

    expect(await screen.findByText("Notebooks encontrados")).toBeInTheDocument();
    expect(screen.getByText(/Notebooks disponíveis/)).toBeInTheDocument();
    expect(screen.getByText(/Agendados para a data/)).toBeInTheDocument();
    expect(screen.getByText("NB-001")).toBeInTheDocument();
    expect(screen.getByText(/NB-010/)).toBeInTheDocument();
  });

  it("deve buscar apenas a agenda da data quando horários não forem preenchidos", async () => {
    render(<Notebooks />);

    fireEvent.click(screen.getByRole("button", { name: /Buscar/i }));

    await waitFor(() => {
      expect(mockBuscarAgendamentosData).toHaveBeenCalledWith({ data: expect.any(String) });
      expect(mockBuscarDisponiveisDia).not.toHaveBeenCalled();
    });

    expect(await screen.findByText(/NB-010/)).toBeInTheDocument();
    expect(screen.getByText(/Agendados para a data/)).toBeInTheDocument();
    expect(screen.queryByText(/Notebooks disponíveis/)).not.toBeInTheDocument();
  });

  it("deve renderizar agenda mesmo quando produção retornar horários nulos", async () => {
    mockBuscarAgendamentosData.mockResolvedValueOnce({
      sucesso: true,
      dados: [
        {
          id: 11,
          notebookPatrimonio: "NB-NULL",
          funcionarioName: "demo.user@example.com",
          data: "2026-06-02",
          dataEntrega: null,
          descricao: "Registro antigo sem horários",
          horarioInicio: null,
          horarioTermino: null,
        },
      ],
    });

    render(<Notebooks />);

    preencherHorario("10:00", "11:00");
    fireEvent.click(screen.getByRole("button", { name: /Buscar/i }));

    expect(await screen.findByText(/NB-NULL/)).toBeInTheDocument();
    expect(screen.getAllByText("--:--")).toHaveLength(2);
  });

  function preencherHorario(inicio: string, fim: string) {
    fireEvent.change(screen.getByTitle("Horário de início"), { target: { value: inicio } });
    fireEvent.change(screen.getByTitle("Horário de término"), { target: { value: fim } });
  }
});
