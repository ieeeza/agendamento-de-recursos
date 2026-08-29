export interface DiaBloqueado {
  id: string;
  data: string;
  dataFim: string;
  motivo: string;
  horaInicio: string;
  horaFim: string;
  ativo: boolean;
  criadoPor: string;
  criadoEm: string;
}

export interface NovoDiaBloqueado {
  nomeSala: string;
  data: string;
  dataFim: string;
  motivo: string;
  criadoPor: string;
}
