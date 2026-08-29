import { ModalOpen } from "@/types/components/componentes";
import { useState } from "react";
import { X, UserPlus } from "lucide-react";
import { useUserContext } from "@/context/userContext";
import { toast } from "react-toastify";
import { EMAIL_PLACEHOLDER, isEmailAllowed } from "@/config/app";

export default function ModalAdicionarFuncionarioGrupo({ onClose }: Readonly<ModalOpen>) {
  const { funcao } = useUserContext();

  const [email, setEmail] = useState<string>("");

  async function lidarAdicionarFuncionario() {
    if (!funcao) {
      toast.error("Informações de autenticação ausentes. Faça login novamente.");
      return;
    }

    if (!email.trim()) {
      toast.warn("Digite um e-mail para continuar.");
      return;
    }

    if (!isEmailAllowed(email)) {
      toast.warn("Digite um endereço de e-mail válido.");
      return;
    }
  }

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 backdrop-blur-sm px-4 py-6">
      <div className="w-full max-w-md rounded-2xl bg-white shadow-2xl border border-slate-200 overflow-hidden animate-in fade-in zoom-in-95 duration-200">
        <div className="flex items-center justify-between border-b border-slate-100 px-5 py-4 sm:px-6">
          <div className="flex items-center gap-3">
            <div className="flex h-10 w-10 items-center justify-center rounded-xl bg-green-100 text-green-600">
              <UserPlus size={20} />
            </div>

            <div>
              <h2 className="text-lg sm:text-xl font-semibold text-slate-800">Adicionar funcionário</h2>
              <p className="text-sm text-slate-500">Informe o e-mail para adicionar ao grupo</p>
            </div>
          </div>

          <button
            title="Fechar"
            type="button"
            onClick={onClose}
            className="rounded-lg p-2 text-slate-500 transition hover:bg-slate-100 hover:text-slate-700"
          >
            <X size={18} />
          </button>
        </div>

        <div className="px-5 py-5 sm:px-6 sm:py-6">
          <p className="mb-2 block text-sm font-medium text-slate-700">E-mail do funcionário</p>

          <input
            className="w-full rounded-xl border border-slate-300 bg-white px-4 py-3 text-sm text-slate-800 outline-none transition focus:border-green-500 focus:ring-4 focus:ring-green-100"
            placeholder={EMAIL_PLACEHOLDER}
            type="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
          />

          <div className="mt-5 flex flex-col-reverse gap-3 sm:flex-row sm:justify-end">
            <button
              type="button"
              className="w-full sm:w-auto rounded-xl bg-green-600 px-4 py-2.5 text-sm font-medium text-white shadow-sm transition hover:bg-green-700 focus:outline-none focus:ring-2 focus:ring-green-500 focus:ring-offset-2"
              onClick={lidarAdicionarFuncionario}
            >
              Adicionar
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}
