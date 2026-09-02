import { FuncionarioFuncoesType } from "../funcionarios/funcionarioFuncoes";
import { FuncaoPermissaoSalaModelType } from "./funcaoPermissaoSala";

export type NivelFuncao = "Normal" | "Elevada";
export type ModuloFuncao = "Normal" | "Salas";

export interface FuncaoType {
  id: number;
  nome: string;
  descricao: string;
  nivel: NivelFuncao;
  modulo: ModuloFuncao;
  ativo: boolean;
}

export interface CriarFuncaoType {
  nome: string;
  descricao: string;
  nivel: NivelFuncao;
  modulo: ModuloFuncao;
}

export interface DadosFuncaoType {
  funcaoId: number;
  funcionarioFuncaoSala: FuncaoPermissaoSalaModelType;
  funcionarioFuncoes: FuncionarioFuncoesType[];
}
