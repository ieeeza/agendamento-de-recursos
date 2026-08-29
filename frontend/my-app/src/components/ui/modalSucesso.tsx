"use client";

import { ModalSucessoProps } from "@/types/components/componentes";
import { CheckCircle2 } from "lucide-react";

export default function ModalSucesso({ open, message, onClose }: Readonly<ModalSucessoProps>) {
  if (!open) return null;

  return (
    <div className="fixed inset-0 flex items-center justify-center z-50 bg-black/40 backdrop-blur-sm">
      <div className="bg-white rounded-2xl shadow-lg w-[90%] max-w-md p-6 animate-fadeIn">
        <div className="flex flex-col items-center text-center gap-4">
          <CheckCircle2 className="w-16 h-16 text-green-500 animate-bounce" />
          <h2 className="text-xl font-bold text-gray-800">Sucesso!</h2>
          <p className="text-gray-600">{message}</p>
          <button
            className="mt-4 px-6 py-2 bg-green-500 text-white font-medium rounded-lg shadow hover:bg-green-600 transition-all"
            type="button"
            onClick={onClose}
          >
            Fechar
          </button>
        </div>
      </div>
    </div>
  );
}
