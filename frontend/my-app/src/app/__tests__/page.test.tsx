import { render, screen } from "@testing-library/react";
import Home from "../page";
import React from "react";

jest.mock("../loginClient", () => {
  return function MockLoginClient() {
    return <div data-testid="mock-login-client">Componente de Login Mockado</div>;
  };
});

describe("Página Principal (Home - src/app/page.tsx)", () => {
  it("deve renderizar o componente principal com o LoginClient dentro do Suspense", () => {
    render(<Home />);

    expect(screen.getByTestId("mock-login-client")).toBeInTheDocument();
  });
});
