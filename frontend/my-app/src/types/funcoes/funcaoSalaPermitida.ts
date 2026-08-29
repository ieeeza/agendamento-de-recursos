import { Sala } from "../salas/sala";

export interface FuncaoSalaPermitidaType {
  funcionarioFuncaoSalaPermissaoId: string;
  salaId: string;
  sala: Sala;
  ativo: string;
}