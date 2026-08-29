"use client";

import { useCadastrarFuncionario } from "@/hooks/reactQuery/Funcionarios/useCadastrarFuncionario";
import { ModalSucessoProps } from "@/types/components/componentes";
import { UsuarioCadastrarType } from "@/types/usuarios/usuario";
import { useRouter } from "next/navigation";
import { useState } from "react";
import ModalSucesso from "../../components/ui/modalSucesso";
import ModalErro from "../../components/ui/modalError";
import { BrandMark } from "@/components/images/logo";
import { EMAIL_PLACEHOLDER, isEmailAllowed } from "@/config/app";

export default function Registrar() {
  const router = useRouter();
  const cadastrarFuncionarioMutation = useCadastrarFuncionario();

  const [ErrorMessage, setErrorMessage] = useState<string>("");
  const [novoUsuario, setNovoUsuario] = useState<UsuarioCadastrarType>({
    email: "",
    confirmaEmail: "",
    senha: "",
    confirmarSenha: "",
    isAdmin: false,
  });

  const [openModalSucesso, setOpenModalSucesso] = useState<ModalSucessoProps>({
    open: false,
    message: "",
    onClose: () => setOpenModalSucesso({ ...openModalSucesso, open: false }),
  });

  const [openModalErro, setOpenModalErro] = useState<ModalSucessoProps>({
    open: false,
    message: "",
    onClose: () => setOpenModalErro({ ...openModalErro, open: false }),
  });

  function validarFormulario(): boolean {
    if (novoUsuario.email === "" || novoUsuario.confirmaEmail === "" || novoUsuario.senha === "" || novoUsuario.confirmarSenha === "") {
      setErrorMessage("Preencha todos os campos");
      return false;
    }

    if (!isEmailAllowed(novoUsuario.email)) {
      setErrorMessage("Informe um endereço de email válido");
      return false;
    }

    if (novoUsuario.email !== novoUsuario.confirmaEmail) {
      setErrorMessage("Os emails não coincidem");
      return false;
    }

    if (novoUsuario.senha !== novoUsuario.confirmarSenha) {
      setErrorMessage("As senhas não coincidem");
      return false;
    }

    return true;
  }

  async function lidarRegistrar() {
    if (!validarFormulario()) return;

    try {
      const response = await cadastrarFuncionarioMutation.mutateAsync({ email: novoUsuario.email, senha: novoUsuario.senha });

      if (response.sucesso) {
        setErrorMessage("");
        setOpenModalSucesso({
          open: true,
          message: response.mensagem,
          onClose: () => setOpenModalSucesso({ ...openModalSucesso, open: false }),
        });
      } else {
        setOpenModalErro({
          open: true,
          message: response.mensagem,
          onClose: () => setOpenModalErro({ ...openModalErro, open: false }),
        });
      }
    } catch (error) {
      setErrorMessage("Erro ao conectar com o servidor");
      console.error(error);
    }
  }

  return (
    <div className="min-h-screen bg-white">
      <div className="mx-auto flex min-h-screen w-full max-w-7xl items-center justify-center px-4 py-8">
        <div className="grid w-full max-w-5xl overflow-hidden rounded-3xl border border-slate-200 bg-white shadow-xl lg:grid-cols-2">
          <div className="hidden lg:flex flex-col justify-center bg-gray-200 px-10 py-12 text-black">
            <div className="mb-6">
              <BrandMark size={88} />
            </div>

            <h1 className="text-3xl font-bold">Crie sua conta</h1>

            <p className="mt-4 text-sm text-black">
              Cadastre-se para acessar o sistema de agendamentos e gerenciar suas reservas com facilidade.
            </p>
          </div>

          <div className="flex items-center justify-center px-5 py-8 sm:px-8">
            <div className="w-full max-w-md">
              <div className="mb-8 text-center lg:hidden">
                <div className="mx-auto mb-4 w-fit">
                  <BrandMark size={72} />
                </div>
                <h1 className="text-2xl font-bold text-slate-800">Criar conta</h1>
              </div>

              <div className="mb-6 hidden lg:block">
                <h2 className="text-2xl font-bold text-slate-800">Registrar</h2>
                <p className="mt-2 text-sm text-slate-500">Preencha os dados abaixo para criar sua conta</p>
              </div>

              <div className="space-y-4">
                <div>
                  <p className="text-sm font-medium text-slate-700">Email</p>
                  <input
                    className="mt-1 w-full rounded-xl border border-slate-300 px-4 py-3 text-sm focus:border-blue-500 focus:ring-4 focus:ring-blue-100 outline-none"
                    type="email"
                    placeholder={EMAIL_PLACEHOLDER}
                    value={novoUsuario.email}
                    onChange={(e) => setNovoUsuario({ ...novoUsuario, email: e.target.value })}
                    onFocus={() => setErrorMessage("")}
                  />
                </div>

                <div>
                  <p className="text-sm font-medium text-slate-700">Confirmar Email</p>
                  <input
                    className="mt-1 w-full rounded-xl border border-slate-300 px-4 py-3 text-sm focus:border-blue-500 focus:ring-4 focus:ring-blue-100 outline-none"
                    type="email"
                    placeholder={EMAIL_PLACEHOLDER}
                    value={novoUsuario.confirmaEmail}
                    onChange={(e) =>
                      setNovoUsuario({
                        ...novoUsuario,
                        confirmaEmail: e.target.value,
                      })
                    }
                    onFocus={() => setErrorMessage("")}
                  />
                </div>

                <div>
                  <p className="text-sm font-medium text-slate-700">Senha</p>
                  <input
                    className="mt-1 w-full rounded-xl border border-slate-300 px-4 py-3 text-sm focus:border-blue-500 focus:ring-4 focus:ring-blue-100 outline-none"
                    type="password"
                    placeholder="********"
                    value={novoUsuario.senha}
                    onChange={(e) => setNovoUsuario({ ...novoUsuario, senha: e.target.value })}
                    onFocus={() => setErrorMessage("")}
                  />
                </div>

                <div>
                  <p className="text-sm font-medium text-slate-700">Confirmar senha</p>
                  <input
                    className="mt-1 w-full rounded-xl border border-slate-300 px-4 py-3 text-sm focus:border-blue-500 focus:ring-4 focus:ring-blue-100 outline-none"
                    type="password"
                    placeholder="********"
                    value={novoUsuario.confirmarSenha}
                    onChange={(e) =>
                      setNovoUsuario({
                        ...novoUsuario,
                        confirmarSenha: e.target.value,
                      })
                    }
                    onFocus={() => setErrorMessage("")}
                  />
                </div>

                {ErrorMessage && <p className="text-sm text-center text-red-600 font-medium">{ErrorMessage}</p>}
              </div>

              <div className="mt-6 space-y-3">
                <button
                  type="button"
                  className="w-full rounded-xl bg-blue-600 py-3 text-sm font-semibold text-white transition hover:bg-blue-700"
                  onClick={lidarRegistrar}
                >
                  Criar conta
                </button>

                <button
                  type="button"
                  className="w-full rounded-xl border border-slate-300 py-3 text-sm font-semibold text-slate-700 hover:bg-slate-50 transition"
                  onClick={() => router.push("/")}
                >
                  Já tenho conta
                </button>
              </div>
            </div>
          </div>
        </div>
      </div>

      {openModalSucesso.open && (
        <ModalSucesso
          open={openModalSucesso.open}
          message={openModalSucesso.message}
          onClose={openModalSucesso.onClose}
        />
      )}

      {openModalErro.open && (
        <ModalErro
          titulo="Erro ao registrar"
          open={openModalErro.open}
          message={openModalErro.message}
          onClose={openModalErro.onClose}
        />
      )}
    </div>
  );
}
