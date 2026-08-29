"use client";

import { buscarFuncaoFuncionario } from "@/api/funcionarioFuncoesApiCalls";
import { buscarSessaoAtual } from "@/api/funcionariosApiCalls";
import { refreshToken } from "@/api/refreshTokenApiCalls";
import { UserContextType } from "@/types/components/componentes";
import { FuncionarioFuncoesType } from "@/types/funcionarios/funcionarioFuncoes";
import { UsuarioTypeResponse } from "@/types/usuarios/usuario";
import { createContext, useState, useMemo, ReactNode, useContext, useEffect } from "react";

const UserContext = createContext<UserContextType | undefined>(undefined);

async function buscarUsuarioAutenticado(): Promise<UsuarioTypeResponse | null> {
  const sessaoAtual = await buscarSessaoAtual();

  if (sessaoAtual?.sucesso && sessaoAtual.dados) {
    return sessaoAtual.dados;
  }

  const tokenRenovado = await refreshToken();

  if (!tokenRenovado) {
    return null;
  }

  const sessaoRenovada = await buscarSessaoAtual();
  return sessaoRenovada?.sucesso && sessaoRenovada.dados ? sessaoRenovada.dados : null;
}

export function UserProvider({ children }: Readonly<{ children: ReactNode }>) {
  const [email, setEmail] = useState<string | null>(null);
  const [funcao, setFuncao] = useState<FuncionarioFuncoesType[] | null>(null);
  const [adm, setAdm] = useState<boolean>(false);
  const [carregandoSessao, setCarregandoSessao] = useState<boolean>(true);

  useEffect(() => {
    localStorage.removeItem("token");
    localStorage.removeItem("accessToken");
    localStorage.removeItem("refreshToken");
    localStorage.removeItem("expiresIn");

    let componenteAtivo = true;

    async function restaurarSessao() {
      try {
        const usuarioAutenticado = await buscarUsuarioAutenticado();

        if (!componenteAtivo || !usuarioAutenticado) {
          return;
        }

        setEmail(usuarioAutenticado.name);
        setAdm(usuarioAutenticado.isAdmin);

        const funcaoResponse = await buscarFuncaoFuncionario(usuarioAutenticado.name);

        if (componenteAtivo && funcaoResponse.sucesso) {
          setFuncao(funcaoResponse.dados);
        }
      } catch (error) {
        console.error("Erro ao restaurar sessão:", error);
      } finally {
        if (componenteAtivo) {
          setCarregandoSessao(false);
        }
      }
    }

    restaurarSessao();

    return () => {
      componenteAtivo = false;
    };
  }, []);

  const contextValue: UserContextType = useMemo(() => ({
    email,
    setEmail,
    funcao,
    setFuncao,
    adm,
    setAdm,
    carregandoSessao
  }), [email, funcao, adm, carregandoSessao]);

  return (
    <UserContext.Provider value={contextValue}>
      {children}
    </UserContext.Provider>
  );
}

export function useUserContext() {
  const context = useContext(UserContext);
  if (!context) {
    throw new Error('useUserContext must be used within a UserProvider');
  }
  return context;
}
