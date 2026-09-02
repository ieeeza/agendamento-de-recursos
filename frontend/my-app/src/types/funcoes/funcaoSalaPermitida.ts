import { Sala } from "../salas/sala";

export interface FuncaoSalaPermitidaType {
  funcionarioFuncaoSalaPermissaoId: number;
  salaId: number;
  sala: Sala;
  ativo: boolean;
}
