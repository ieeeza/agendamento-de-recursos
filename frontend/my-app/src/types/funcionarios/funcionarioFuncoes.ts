export interface FuncionarioFuncoesType {
  id: number;
  funcionarioEmail: string;
  funcaoNome: string;
  criadoEm: string;
  criadoPorFuncionarioEmail: string;
  ativo: boolean;
}

export interface AdicionarFuncioarioFuncaoType {
  emailFuncionario: string;
  funcaoNome: string;
  criadoPorFuncionarioEmail: string;
}
