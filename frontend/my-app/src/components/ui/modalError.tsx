"use client";

import { ModalItem } from "@/types/components/componentes";
import { XCircle } from "lucide-react";

export default function ModalErro({ titulo, message, onClose }: Readonly<ModalItem>) {
  return (
    <div className="fixed inset-0 flex items-center justify-center z-50 bg-black/40 backdrop-blur-sm">
      <div className="bg-white rounded-2xl shadow-lg w-[90%] max-w-md p-6 animate-fadeIn">
        <div className="flex flex-col items-center text-center gap-4">
          <XCircle className="w-16 h-16 text-red-500 animate-pulse" />
          <h2 className="text-xl font-bold text-gray-800">Erro!</h2>
          <h2 className="text-xl font-bold text-gray-800">{titulo}</h2>
          <p className="text-gray-600">{message}</p>
          <button
            className="mt-4 px-6 py-2 bg-red-500 text-white font-medium rounded-lg shadow hover:bg-red-600 transition-all"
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
