import { useAtualizarDispositivoDiverso } from "@/hooks/reactQuery/dispositivosDiversos/useAtualizarDispositivoDiverso";
import { useCadastrarDispositivoDiverso } from "@/hooks/reactQuery/dispositivosDiversos/useCadastrarDispositivoDiverso";
import { DispositivoDiverso, DispositivoDiversoRequest } from "@/types/dispositivosDiversos/dispositivoDiverso";
import { Boxes, FileText, Package, Tag, ToggleLeft, X } from "lucide-react";
import { useEffect, useState } from "react";

interface ModalDispositivoDiversoProps {
  onClose: () => void;
  dispositivo?: DispositivoDiverso | null;
}

const dispositivoInicial: DispositivoDiversoRequest = {
  patrimonio: "",
  nome: "",
  tipo: "",
  descricao: "",
  ativo: true,
};

export default function ModalDispositivoDiverso({ onClose, dispositivo }: Readonly<ModalDispositivoDiversoProps>) {
  const cadastrarDispositivo = useCadastrarDispositivoDiverso();
  const atualizarDispositivo = useAtualizarDispositivoDiverso();

  const [formDispositivo, setFormDispositivo] = useState<DispositivoDiversoRequest>(dispositivoInicial);
  const [messageError, setMessageError] = useState<string | null>(null);
  const [messageSucesso, setMessageSucesso] = useState<string | null>(null);
  const [loading, setLoading] = useState<boolean>(false);

  const editando = Boolean(dispositivo);

  useEffect(() => {
    if (!dispositivo) {
      setFormDispositivo(dispositivoInicial);
      return;
    }

    setFormDispositivo({
      patrimonio: dispositivo.patrimonio,
      nome: dispositivo.nome,
      tipo: dispositivo.tipo,
      descricao: dispositivo.descricao,
      ativo: dispositivo.ativo,
    });
  }, [dispositivo]);

  function fecharModal() {
    if (loading) return;
    setMessageError(null);
    setMessageSucesso(null);
    onClose();
  }

  function validarFormulario(): boolean {
    if (!formDispositivo.patrimonio.trim()) {
      setMessageError("Informe o patrimônio do dispositivo.");
      return false;
    }

    if (!formDispositivo.nome.trim()) {
      setMessageError("Informe o nome do dispositivo.");
      return false;
    }

    if (!formDispositivo.tipo.trim()) {
      setMessageError("Informe o tipo do dispositivo.");
      return false;
    }

    if (!formDispositivo.descricao.trim()) {
      setMessageError("Informe a descrição do dispositivo.");
      return false;
    }

    return true;
  }

  async function lidarSalvarDispositivo() {
    setMessageError(null);
    setMessageSucesso(null);

    if (!validarFormulario()) return;

    setLoading(true);

    try {
      const response =
        editando && dispositivo
          ? await atualizarDispositivo.mutateAsync({ id: dispositivo.id, dispositivo: formDispositivo })
          : await cadastrarDispositivo.mutateAsync({ dispositivo: formDispositivo });

      if (response.sucesso) {
        setMessageSucesso(editando ? "Dispositivo atualizado com sucesso!" : "Dispositivo criado com sucesso!");
        if (!editando) setFormDispositivo(dispositivoInicial);
      } else {
        setMessageError(response.mensagem || "Erro ao salvar dispositivo. Tente novamente.");
      }
    } catch (error) {
      setMessageError("Erro ao salvar dispositivo. Tente novamente.");
      console.error("Erro ao salvar dispositivo diverso:", error);
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 backdrop-blur-sm p-4">
      <div className="w-full max-w-xl overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-2xl">
        <div className="flex items-start justify-between gap-4 border-b border-slate-100 px-5 py-4 sm:px-6">
          <div className="flex items-center gap-3">
            <div className="flex h-11 w-11 items-center justify-center rounded-xl bg-blue-100 text-blue-600">
              <Boxes size={20} />
            </div>

            <div>
              <h2 className="text-lg font-semibold text-slate-900 sm:text-xl">{editando ? "Editar dispositivo" : "Novo dispositivo"}</h2>
              <p className="text-sm text-slate-500">Gerencie equipamentos diversos disponíveis para agendamento</p>
            </div>
          </div>

          <button
            title="Fechar"
            type="button"
            onClick={fecharModal}
            disabled={loading}
            className="rounded-lg p-2 text-slate-500 transition hover:bg-slate-100 hover:text-slate-700 disabled:cursor-not-allowed disabled:opacity-50"
          >
            <X size={18} />
          </button>
        </div>

        <div className="space-y-4 px-5 py-5 sm:px-6 sm:py-6">
          <div>
            <p className="mb-2 block text-sm font-medium text-slate-700">Patrimônio</p>
            <div className="relative">
              <Package
                size={18}
                className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
              />
              <input
                className="w-full rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100 disabled:cursor-not-allowed disabled:bg-slate-100"
                type="text"
                placeholder="Ex: EQ-1024"
                value={formDispositivo.patrimonio}
                onChange={(e) => setFormDispositivo({ ...formDispositivo, patrimonio: e.target.value })}
                disabled={loading}
              />
            </div>
          </div>

          <div>
            <p className="mb-2 block text-sm font-medium text-slate-700">Nome</p>
            <div className="relative">
              <Boxes
                size={18}
                className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
              />
              <input
                className="w-full rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100 disabled:cursor-not-allowed disabled:bg-slate-100"
                type="text"
                placeholder="Ex: Projetor portátil"
                value={formDispositivo.nome}
                onChange={(e) => setFormDispositivo({ ...formDispositivo, nome: e.target.value })}
                disabled={loading}
              />
            </div>
          </div>

          <div>
            <p className="mb-2 block text-sm font-medium text-slate-700">Tipo</p>
            <div className="relative">
              <Tag
                size={18}
                className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
              />
              <input
                className="w-full rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100 disabled:cursor-not-allowed disabled:bg-slate-100"
                type="text"
                placeholder="Ex: Projetor, câmera, adaptador"
                value={formDispositivo.tipo}
                onChange={(e) => setFormDispositivo({ ...formDispositivo, tipo: e.target.value })}
                disabled={loading}
              />
            </div>
          </div>

          <div>
            <p className="mb-2 block text-sm font-medium text-slate-700">Descrição</p>
            <div className="relative">
              <FileText
                size={18}
                className="pointer-events-none absolute left-3 top-4 text-slate-400"
              />
              <textarea
                className="min-h-28 w-full resize-none rounded-xl border border-slate-300 bg-white py-3 pl-10 pr-4 text-sm text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100 disabled:cursor-not-allowed disabled:bg-slate-100"
                placeholder="Digite detalhes úteis sobre o dispositivo"
                value={formDispositivo.descricao}
                onChange={(e) => setFormDispositivo({ ...formDispositivo, descricao: e.target.value })}
                disabled={loading}
              />
            </div>
          </div>

          <label className="flex items-center justify-between rounded-xl border border-slate-200 bg-slate-50 px-4 py-3">
            <span className="inline-flex items-center gap-2 text-sm font-medium text-slate-700">
              <ToggleLeft size={18} />
              Dispositivo ativo
            </span>
            <input
              type="checkbox"
              className="h-5 w-5 cursor-pointer accent-blue-600"
              checked={formDispositivo.ativo}
              onChange={() => setFormDispositivo({ ...formDispositivo, ativo: !formDispositivo.ativo })}
              disabled={loading}
            />
          </label>

          {messageError ? (
            <div className="rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm font-medium text-red-700">{messageError}</div>
          ) : null}

          {messageSucesso ? (
            <div className="rounded-xl border border-green-200 bg-green-50 px-4 py-3 text-sm font-medium text-green-700">
              {messageSucesso}
            </div>
          ) : null}
        </div>

        <div className="flex flex-col-reverse gap-3 border-t border-slate-100 px-5 py-4 sm:flex-row sm:justify-end sm:px-6">
          <button
            className="w-full rounded-xl bg-blue-600 px-4 py-2.5 text-sm font-medium text-white transition hover:bg-blue-700 disabled:cursor-not-allowed disabled:opacity-70 sm:w-auto"
            type="button"
            onClick={lidarSalvarDispositivo}
            disabled={loading}
          >
            {loading ? "Salvando..." : editando ? "Atualizar dispositivo" : "Criar dispositivo"}
          </button>
        </div>
      </div>
    </div>
  );
}
