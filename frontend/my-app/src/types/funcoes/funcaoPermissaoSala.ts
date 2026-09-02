import { FuncaoSalaPermitidaType } from "./funcaoSalaPermitida";

export type Escopos = "Todas" | "Especificas";

export interface FuncaoPermissaoSalaType {
  funcaoId: number;
  escopo: Escopos;
  podeVisualizar: boolean;
  podeAgendar: boolean;
  podeCancelar: boolean;
  salaIds: number[];
}

export interface FuncaoPermissaoSalaModelType {
  funcaoId: number;
  escopo: Escopos;
  podeVisualizar: boolean;
  podeAgendar: boolean;
  podeCancelar: boolean;
  salasPermitidas: FuncaoSalaPermitidaType[];
}
