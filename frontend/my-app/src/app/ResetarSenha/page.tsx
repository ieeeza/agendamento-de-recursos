"use client";

import { Suspense } from "react";
import ResetarSenhaClient from "./resetarSenhaClient";

export default function ResetarSenha() {
  return (
    <Suspense fallback={<div>Carregando...</div>}>
      <ResetarSenhaClient />
    </Suspense>
  );
}
