import { FuncionarioFuncoesType } from "../funcionarios/funcionarioFuncoes";
import { FuncaoType } from "../funcoes/funcao";
import { AgendamentoResponse } from "../salas/sala";
import { FuncionarioReturn } from "../usuarios/usuario";

export interface UserContextType {
  email: string | null;
  setEmail: (email: string | null) => void;
  funcao: FuncionarioFuncoesType[] | null;
  setFuncao: (funcao: FuncionarioFuncoesType[] | null) => void;
  adm: boolean;
  setAdm: (adm: boolean) => void;
  carregandoSessao: boolean;
}

export interface ModalItem {
  open: boolean;
  titulo: string;
  message: string;
  onClose: () => void;
}

export interface CloseModal {
  onClose: () => void;
}

export interface ModalOpen {
  open: boolean;
  onClose: () => void;
}

export interface ModalSucessoProps {
  open: boolean;
  message: string;
  onClose: () => void;
}

export interface ModalEditarFuncionarioProps {
  onClose: () => void;
  open: boolean;
  funcionario: FuncionarioReturn;
}

export interface ModalCriarInteresseAgendamentoNotebookType {
  onClose: () => void;
  open: boolean;
  data: string;
  horarioInicio: string;
  horarioFim: string;
  descricao: string;
}

export interface ModalOpcoesFuncaoProps {
  open: boolean;
  onClose: () => void;
  funcao: FuncaoType;
}

export interface SalaCriarFuncaoComponentProps {
  salasSelecionadas: string[];
  setSalasSelecionadas: React.Dispatch<React.SetStateAction<string[]>>;
}

export interface ModalFuncaoType {
  open: boolean;
  onClose: () => void;
  funcaoNome: string;
}

export interface ConfirmacaoApagarAgendamentosFuncaoProps {
  agendamentosConflitados: AgendamentoResponse[];
  onClose: () => void;
}

export interface ModalAgendamentosConflitadosRelatorioFuncaoProps {
  agendamentosConflitados: AgendamentoResponse[];
  onClose: () => void;
}
