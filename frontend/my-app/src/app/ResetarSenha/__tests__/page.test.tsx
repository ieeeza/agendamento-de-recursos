import { render, screen } from "@testing-library/react";
import ResetarSenha from "../page";
import React from "react";

jest.mock("../resetarSenhaClient", () => {
  return function MockResetarSenhaClient() {
    return <div data-testid="mock-resetar-senha-client">Mock Resetar Senha Client</div>;
  };
});

describe("Página ResetarSenha (app/ResetarSenha/page.tsx)", () => {
  it("deve renderizar o componente principal com o ResetarSenhaClient dentro do Suspense", () => {
    render(<ResetarSenha />);

    expect(screen.getByTestId("mock-resetar-senha-client")).toBeInTheDocument();
  });
});
