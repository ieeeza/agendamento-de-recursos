export interface ResponseApiType<T> {
  dados: T | null;
  mensagem: string;
  sucesso: boolean;
  HorarioResposta: Date;
}
