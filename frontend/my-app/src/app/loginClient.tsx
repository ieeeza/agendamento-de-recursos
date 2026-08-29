"use client";
import { ResponseApiType } from "@/types/api/response";
import { UsuarioType, UsuarioTypeResponse } from "@/types/usuarios/usuario";
import { JSX, useEffect, useState } from "react";
import { useRouter, useSearchParams } from "next/navigation";
import { useUserContext } from "@/context/userContext";
import { Bell } from "lucide-react";
import { useBuscarAlertas } from "@/hooks/reactQuery/Alertas/useBuscarAlertas";
import ModalResetSenha from "../components/ui/modalResetSenha";
import { ModalOpen } from "@/types/components/componentes";
import TokenModal from "../components/ui/modalTokenLogin";
import { toast } from "react-toastify";
import AppLoader, { BrandMark } from "@/components/images/logo";
import { useBuscarFuncaoFuncionariosManual } from "@/hooks/reactQuery/FuncionarioFuncoes/useBuscarFuncaoFuncionarioMutation";
import { useLogin } from "@/hooks/reactQuery/Funcionarios/useLogin";
import { FormatDateTime, timer } from "@/utils/formatFunctions";
import { APP_NAME, EMAIL_PLACEHOLDER, isEmailAllowed } from "@/config/app";

export default function LoginClient() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const autenticado: string | null = searchParams.get("Autenticado");

  const { email, setEmail, setFuncao, setAdm, carregandoSessao } = useUserContext();

  const [textError, setTextError] = useState<string>("");
  const [usuario, setUsuario] = useState<UsuarioType>({ email: "", senha: "" });
  const [manterConectado, setManterConectado] = useState<boolean>(false);
  const [loading, setLoading] = useState<boolean>(false);
  const [showAlerts, setShowAlerts] = useState(false);
  const [modalAberto, setModalAberto] = useState<ModalOpen>({ onClose: () => false, open: false });

  const [modalAlertasVisivel, setModalAlertasVisivel] = useState<boolean>(false);
  const [alertaVisualizado, setAlertaVisualizado] = useState<boolean>(false);

  const [modalSixNumbersTokenVisivel, setModalSixNumbersTokenVisivel] = useState<boolean>(false);

  const { alertas, isError } = useBuscarAlertas();
  const buscarFuncaoFuncionario = useBuscarFuncaoFuncionariosManual();
  const loginMutation = useLogin();

  const alertasVisiveis = isError
    ? [
        {
          id: 0,
          titulo: "Erro no sistema!",
          mensagem: "Não foi possível conectar no sistema no momento. Por favor, tente novamente mais tarde.",
          criadoPor: "Sistema",
          criadoEm: new Date().toISOString(),
        },
      ]
    : (alertas ?? []);

  useEffect(() => {
    if (
      (!carregandoSessao && email && !alertas.length) ||
      (alertas.length > 0 && alertaVisualizado && !modalAlertasVisivel && !carregandoSessao && email)
    ) {
      router.push("/menu");
    }
  }, [carregandoSessao, email, alertaVisualizado, router, modalAlertasVisivel, alertas]);

  useEffect(() => {
    if (alertasVisiveis.length > 0) {
      setModalAlertasVisivel(true);
    }

    if (autenticado === "true") {
      toast.success("Email validado com sucesso! Entre com suas credenciais para acessar sua conta.");
    } else if (autenticado === "false") {
      toast.error("Falha na validação de email! Por favor, tente novamente.");
    }
  }, [alertasVisiveis.length, autenticado]);

  function validarFormulario(): boolean {
    if (usuario.email === "" || usuario.senha === "") {
      setTextError("Preencha todos os campos");
      return false;
    } else if (!isEmailAllowed(usuario.email)) {
      setTextError("Informe um endereço de email válido.");
      return false;
    }
    return true;
  }

  async function lidarRespostaLogin(response: ResponseApiType<UsuarioTypeResponse>) {
    if (response.sucesso) {
      setLoading(false);
      setTextError("");

      if (response.mensagem === "Funcionário autenticado com sucesso! Por favor, verifique seu email para autenticar sua conta.") {
        setModalSixNumbersTokenVisivel(true);
        return;
      }

      const funcaoResponse = await buscarFuncaoFuncionario.mutateAsync({ funcionarioEmail: String(response.dados?.name) });

      if (funcaoResponse.sucesso) {
        setFuncao(funcaoResponse.dados);
      }

      setEmail(response.dados?.name || null);
      setAdm(response.dados?.isAdmin || false);

      router.push("/menu");
    } else {
      setTextError(response.mensagem);
      setLoading(false);
    }
  }

  async function realizarLogin() {
    if (!validarFormulario()) return;

    setLoading(true);

    try {
      const response: ResponseApiType<UsuarioTypeResponse> = await loginMutation.mutateAsync({
        email: usuario.email,
        senha: usuario.senha,
        manterConectado,
      });
      await timer(3000);
      await lidarRespostaLogin(response);
    } catch (error) {
      setLoading(false);
      setTextError("Erro ao conectar com o servidor");
      console.error("Erro ao conectar com o servidor", error);
    }
  }

  const ShowAlert: JSX.Element = (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-4">
      <div className="w-full max-w-lg rounded-2xl bg-white shadow-2xl border border-slate-200 p-6 md:p-8">
        <div className="mb-5 text-center">
          <h1 className="text-2xl font-bold text-blue-700">Alertas</h1>
          <p className="mt-2 text-sm text-slate-500">Confira os comunicados mais recentes</p>
        </div>

        <div className="space-y-3 max-h-80 overflow-y-auto">
          {alertasVisiveis.length > 0 ? (
            alertasVisiveis.map((alerta) => (
              <div
                key={alerta.id}
                className="rounded-xl border border-slate-200 bg-slate-50 p-4"
              >
                <h3 className="font-semibold text-slate-800">{alerta.titulo}</h3>
                <span className="text-xs text-slate-500">{FormatDateTime(alerta.criadoEm)}</span>
                <p className="mt-2 text-sm text-slate-600">{alerta.mensagem}</p>
              </div>
            ))
          ) : (
            <p className="text-center text-slate-500">Nenhum alerta no momento.</p>
          )}
        </div>

        <button
          className="mt-5 w-full rounded-xl bg-blue-600 py-3 text-sm font-semibold text-white transition hover:bg-blue-700"
          type="button"
          onClick={() => {
            setModalAlertasVisivel(false);
            setAlertaVisualizado(true);
          }}
        >
          Fechar
        </button>
      </div>
    </div>
  );

  return (
    <div className="min-h-screen bg-white">
      <div className="mx-auto flex min-h-screen w-full max-w-7xl items-center justify-center px-4 py-8 sm:px-6 lg:px-8">
        <div
          className={`grid w-full max-w-5xl overflow-hidden rounded-3xl border border-slate-200 bg-white shadow-xl lg:grid-cols-2 ${loading ? "opacity-80" : ""}`}
        >
          <div className="hidden lg:flex flex-col justify-center bg-gray-200 px-10 py-12 text-black">
            <div className="mb-6">
              <BrandMark size={88} />
            </div>

            <h1 className="text-3xl font-bold leading-tight">
              Agendamentos
              <br />
              {APP_NAME}
            </h1>

            <p className="mt-4 max-w-md text-sm leading-6 text-black">
              Acesse sua conta para gerenciar agendamentos e acompanhar comunicados do sistema de forma simples e organizada.
            </p>
          </div>

          <div className="flex items-center justify-center px-5 py-8 sm:px-8 sm:py-10">
            <div className="w-full max-w-md">
              <div className="mb-8 flex flex-col items-center text-center lg:hidden">
                <div className="mb-4">
                  <BrandMark size={72} />
                </div>
                <h1 className="text-2xl font-bold text-slate-800">{APP_NAME}</h1>
                <p className="mt-2 text-sm text-slate-500">Entre com suas credenciais para continuar</p>
              </div>

              <div className="mb-6 hidden lg:block">
                <h2 className="text-2xl font-bold text-slate-800">Entrar</h2>
                <p className="mt-2 text-sm text-slate-500">Informe seu e-mail e sua senha</p>
              </div>

              <div className="space-y-4">
                <div>
                  <p className="mb-2 block text-sm font-medium text-slate-700">E-mail</p>
                  <input
                    className="w-full rounded-xl border border-slate-300 bg-white px-4 py-3 text-sm text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100"
                    type="email"
                    placeholder={EMAIL_PLACEHOLDER}
                    value={usuario.email}
                    onChange={(e) => setUsuario({ ...usuario, email: e.target.value })}
                    onFocus={() => setTextError("")}
                    onKeyDown={(e) => {
                      if (e.key === "Enter") realizarLogin();
                    }}
                    disabled={loading}
                  />
                </div>

                <div>
                  <p className="mb-2 block text-sm font-medium text-slate-700">Senha</p>
                  <input
                    className="w-full rounded-xl border border-slate-300 bg-white px-4 py-3 text-sm text-slate-800 outline-none transition focus:border-blue-500 focus:ring-4 focus:ring-blue-100"
                    type="password"
                    placeholder="Digite sua senha"
                    value={usuario.senha}
                    onChange={(e) => setUsuario({ ...usuario, senha: e.target.value })}
                    onFocus={() => setTextError("")}
                    onKeyDown={(e) => {
                      if (e.key === "Enter") realizarLogin();
                    }}
                    disabled={loading}
                  />
                </div>

                <label className="flex items-center gap-3 text-sm font-medium text-slate-700">
                  <input
                    className="h-4 w-4 rounded border-slate-300 text-blue-600 focus:ring-blue-500"
                    type="checkbox"
                    checked={manterConectado}
                    onChange={(e) => setManterConectado(e.target.checked)}
                    disabled={loading}
                  />
                  Manter-me conectado neste dispositivo
                </label>

                {textError && <span className="block text-center text-sm font-medium text-red-600">{textError}</span>}
              </div>

              <div className="mt-6 space-y-3">
                <button
                  className="w-full rounded-xl bg-blue-600 py-3 text-sm font-semibold text-white transition hover:bg-blue-700 disabled:cursor-not-allowed disabled:opacity-70"
                  type="button"
                  onClick={realizarLogin}
                  disabled={loading}
                >
                  Entrar
                </button>

                <button
                  className="w-full rounded-xl border border-blue-200 bg-blue-50 py-3 text-sm font-semibold text-blue-700 transition hover:bg-blue-100 disabled:cursor-not-allowed disabled:opacity-70"
                  type="button"
                  onClick={() => router.push("/registrar")}
                  disabled={loading}
                >
                  Registrar-se
                </button>

                <button
                  className="w-full rounded-xl border border-slate-200 bg-white py-3 text-sm font-semibold text-slate-700 transition hover:bg-slate-50 disabled:cursor-not-allowed disabled:opacity-70"
                  type="button"
                  onClick={() =>
                    setModalAberto({
                      open: true,
                      onClose: () => setModalAberto({ open: false, onClose: () => false }),
                    })
                  }
                  disabled={loading}
                >
                  Esqueci minha senha
                </button>
              </div>
            </div>
          </div>
        </div>
      </div>

      <div className="fixed bottom-5 right-5 z-50">
        <button
          className="relative flex h-14 w-14 items-center justify-center rounded-full bg-blue-600 text-white shadow-lg transition hover:bg-blue-700 focus:ring-4 focus:ring-blue-200"
          type="button"
          onClick={() => setShowAlerts((prev) => !prev)}
        >
          <Bell size={22} />
          {alertas && alertas.length > 0 && (
            <span className="absolute -right-1 -top-1 flex min-h-5 min-w-5 items-center justify-center rounded-full bg-red-500 px-1 text-[10px] font-bold text-white">
              {alertas.length}
            </span>
          )}
        </button>

        {showAlerts && (
          <div className="absolute bottom-18 right-0 w-72 overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-2xl sm:w-80">
            <div className="border-b border-slate-100 bg-blue-50 px-4 py-3 text-sm font-semibold text-blue-700">Alertas recentes</div>

            <div className="max-h-72 overflow-y-auto">
              {alertasVisiveis.length > 0 ? (
                alertasVisiveis.map((alerta) => (
                  <div
                    key={alerta.id}
                    className="border-b border-slate-100 px-4 py-3 last:border-b-0"
                  >
                    <p className="text-sm font-semibold text-slate-800">{alerta.titulo}</p>
                    <p className="mt-1 text-xs text-slate-600">{alerta.mensagem}</p>
                  </div>
                ))
              ) : (
                <p className="py-4 text-center text-sm text-slate-500">Nenhum alerta no momento.</p>
              )}
            </div>
          </div>
        )}
      </div>

      {modalAberto.open ? (
        <ModalResetSenha
          onClose={() =>
            setModalAberto({
              open: false,
              onClose: () => setModalAberto({ open: false, onClose: () => false }),
            })
          }
        />
      ) : null}

      {modalAlertasVisivel ? ShowAlert : null}
      {modalSixNumbersTokenVisivel ? <TokenModal email={usuario.email} /> : null}
      {loading && <AppLoader />}
    </div>
  );
}
