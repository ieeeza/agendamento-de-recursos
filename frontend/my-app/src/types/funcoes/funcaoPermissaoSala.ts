import { FuncaoSalaPermitidaType } from "./funcaoSalaPermitida";

export type Escopos = "Todas" | "Especificas";

export interface FuncaoPermissaoSalaType {
  funcaoId: string;
  escopo: Escopos;
  podeVizualizar: boolean;
  podeAgendar: boolean;
  podeCancelar: boolean;
  salaIds: string[];
}

export interface FuncaoPermissaoSalaModelType {
  funcaoId: string;
  escopo: Escopos;
  podeVizualizar: boolean;
  podeAgendar: boolean;
  podeCancelar: boolean;
  salasPermitidas: FuncaoSalaPermitidaType[];
}
