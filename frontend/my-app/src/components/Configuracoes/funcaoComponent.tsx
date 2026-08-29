import { useDeletarFuncao } from "@/hooks/reactQuery/Funcoes/deletarFuncao";
import { useListarTodasAsFuncoes } from "@/hooks/reactQuery/Funcoes/listarTodasAsFuncoes";
import CriarFuncaoModal from "../ui/modalCriarFuncao";
import { useState } from "react";
import { ModalOpen } from "@/types/components/componentes";
import ModalOpcoesFuncao from "../ui/modalOpcoesFuncao";
import { FuncaoType, ModuloFuncao, NivelFuncao } from "@/types/funcoes/funcao";

export default function FuncaoComponent() {
  const [modalOpcoesAberto, setModalOpcoesAberto] = useState<boolean>(false);
  const [funcaoSelecionada, setFuncaoSelecionada] = useState<FuncaoType>({
    id: "",
    nome: "",
    descricao: "",
    modulo: "" as ModuloFuncao,
    nivel: "" as NivelFuncao,
    ativo: false,
  });
  const [modalCriarFuncao, setModalCriarFuncao] = useState<ModalOpen>({
    open: false,
    onClose: () => setModalCriarFuncao({ open: false, onClose: () => {} }),
  });
  const { funcoes, isLoading, isError } = useListarTodasAsFuncoes();
  const deletarFuncao = useDeletarFuncao();

  async function lidarDeletarFuncao(nome: string): Promise<void> {
    deletarFuncao.mutate({ nome });
  }

  return (
    <section className="section-card">
      <div className="section-header">
        <div>
          <h2 className="section-title">Funções</h2>
          <p className="section-subtitle">Gerencie as funções, permissões e módulos do sistema</p>
        </div>

        <button
          className="action-button action-primary"
          type="button"
          onClick={() => setModalCriarFuncao({ open: true, onClose: () => setModalCriarFuncao({ open: false, onClose: () => {} }) })}
        >
          Criar Função
        </button>
      </div>

      {isLoading && (
        <div className="p-2">
          <p className="section-subtitle">Carregando funções...</p>
        </div>
      )}

      {isError && (
        <div className="p-2">
          <p className="section-subtitle text-red-500">Erro ao carregar funções. Tente novamente mais tarde.</p>
        </div>
      )}

      {!isLoading && !isError && funcoes.length === 0 && (
        <div className="p-2">
          <p className="section-subtitle">Nenhuma função encontrada.</p>
        </div>
      )}

      {!isLoading && !isError && funcoes.length > 0 && (
        <div className="flex gap-4 overflow-x-auto max-w-full pb-3">
          {funcoes.map((funcao) => (
            <div
              key={funcao.id}
              className="card-item flex flex-col justify-between"
            >
              <div className="space-y-2">
                <div>
                  <p className="text-xs text-gray-500">#{funcao.id}</p>
                  <p className="font-semibold text-indigo-700">{funcao.nome}</p>
                </div>

                <p className="text-sm text-gray-600">{funcao.descricao || "Sem descrição informada."}</p>

                <div className="pt-2 space-y-1">
                  <p className="text-xs text-gray-500">
                    Módulo: <span className="font-medium text-gray-700">{funcao.modulo}</span>
                  </p>

                  <p className="text-xs text-gray-500">
                    Nível: <span className="font-medium text-gray-700">{funcao.nivel}</span>
                  </p>
                </div>
              </div>

              <div className="flex gap-2 mt-4">
                <button
                  className="action-button action-primary w-full"
                  type="button"
                  onClick={() => {
                    setFuncaoSelecionada(funcao);
                    setModalOpcoesAberto(true);
                  }}
                >
                  Opções
                </button>

                <button
                  className="action-button action-danger w-full"
                  type="button"
                  onClick={() => lidarDeletarFuncao(funcao.id)}
                >
                  Deletar
                </button>
              </div>
            </div>
          ))}
        </div>
      )}

      {modalCriarFuncao && (
        <CriarFuncaoModal
          open={modalCriarFuncao.open}
          onClose={modalCriarFuncao.onClose}
        />
      )}

      {modalOpcoesAberto && (
        <ModalOpcoesFuncao
          open={modalOpcoesAberto}
          onClose={() => setModalOpcoesAberto(false)}
          funcao={funcaoSelecionada}
        />
      )}
    </section>
  );
}
