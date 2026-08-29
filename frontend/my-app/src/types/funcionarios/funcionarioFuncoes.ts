export interface FuncionarioFuncoesType {
  id: string;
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