import { JSX, useRef, useState, KeyboardEvent, ClipboardEvent, useEffect } from "react";
import { ResponseApiType } from "@/types/api/response";
import { UsuarioTypeResponse } from "@/types/usuarios/usuario";
import { useRouter } from "next/navigation";
import { useUserContext } from "@/context/userContext";
import { useReenviarTokenFuncionario } from "@/hooks/reactQuery/Funcionarios/useReenviarTokenFuncionario";
import { useVerificarTokenFuncionario } from "@/hooks/reactQuery/Funcionarios/useVerificarTokenFuncionario";
import { toast } from "react-toastify";

export default function TokenModal({ email }: Readonly<{ email: string }>): JSX.Element {
  const router = useRouter();
  const verificarTokenFuncionario = useVerificarTokenFuncionario();
  const reenviarTokenFuncionario = useReenviarTokenFuncionario();

  const { setEmail, setAdm } = useUserContext();

  const [token6, setToken6] = useState<string[]>(new Array(6).fill(""));
  const [resendDisabled, setResendDisabled] = useState<boolean>(false);
  const [timesClicked, setTimesClicked] = useState<number>(1);
  const [timer, setTimer] = useState<number>(30);
  const [loading, setLoading] = useState<boolean>(false);

  const inputsRef = useRef<(HTMLInputElement | null)[]>([]);

  useEffect(() => {
    if (!resendDisabled) return;

    const countdown = setInterval(() => {
      setTimer((prev) => {
        if (prev <= 1) {
          setResendDisabled(false);
          clearInterval(countdown);
          setTimesClicked(timesClicked + 2);
          return 0;
        }
        return prev - 1;
      });
    }, 1000);

    return () => clearInterval(countdown);
  }, [resendDisabled, timesClicked]);

  function handleChange(value: string, index: number): void {
    if (!/^\d?$/.test(value)) return;

    const newToken = [...token6];
    newToken[index] = value;
    setToken6(newToken);

    if (value && index < 5) {
      inputsRef.current[index + 1]?.focus();
    }
  }

  function handlePaste(e: ClipboardEvent<HTMLInputElement>): void {
    e.preventDefault();

    const pasted = e.clipboardData.getData("text").replaceAll(/\D/g, "");

    if (!pasted) return;

    const digits = pasted.slice(0, 6).split("");
    const newToken = [...token6];

    digits.forEach((digit, i) => {
      newToken[i] = digit;
    });

    setToken6(newToken);

    const nextIndex = Math.min(digits.length, 5);
    inputsRef.current[nextIndex]?.focus();
  }

  function handleKeyDown(e: KeyboardEvent<HTMLInputElement>, index: number): void {
    if (e.key === "Backspace" && !token6[index] && index > 0) {
      inputsRef.current[index - 1]?.focus();
    }
  }

  async function verificarToken(token6: string, email: string): Promise<void> {
    setLoading(true);
    const response: ResponseApiType<UsuarioTypeResponse | null> = await verificarTokenFuncionario.mutateAsync({ email, token6 });

    try {
      if (response.sucesso) {
        setEmail(response.dados?.name || null);
        setAdm(response.dados?.isAdmin || false);
        router.push("/menu");
        return;
      }

      toast.error(response.mensagem || "Código inválido. Tente novamente.");
      setToken6(new Array(6).fill(""));
      inputsRef.current[0]?.focus();
    } finally {
      setLoading(false);
    }
  }

  async function resendToken(): Promise<void> {
    const response: ResponseApiType<null> = await reenviarTokenFuncionario.mutateAsync({ email });

    if (!response.sucesso) {
      toast.error(response.mensagem || "Não foi possível reenviar o código. Tente novamente mais tarde.");
      return;
    }

    setResendDisabled(true);
    setTimer(30 * timesClicked);
    toast.success("Um novo código foi enviado para você.");
  }

  const isTokenComplete = token6.every((digit) => digit !== "");

  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
      <div className="bg-white rounded-2xl shadow-2xl max-w-lg w-full p-6 md:p-8 relative animate-fadeIn">
        <div className="text-center mb-6">
          <h1 className="text-2xl md:text-3xl font-bold text-blue-700 mb-1">Verificação</h1>
          <p className="text-gray-600">Digite o código de 6 dígitos enviado para você</p>
        </div>

        <div className="flex justify-center gap-3 mb-6">
          {token6.map((digit, index) => (
            <input
              title="digit"
              key={index + 1}
              ref={(el) => {
                inputsRef.current[index] = el;
              }}
              onPaste={handlePaste}
              type="text"
              inputMode="numeric"
              maxLength={1}
              value={digit}
              onChange={(e) => handleChange(e.target.value, index)}
              onKeyDown={(e) => handleKeyDown(e, index)}
              className="w-12 h-14 text-center text-2xl font-bold border-2 border-gray-300 rounded-lg focus:outline-none focus:border-blue-600 transition"
              disabled={loading}
            />
          ))}
        </div>

        <button
          className={`w-full py-3 font-semibold rounded-lg shadow-md transition-all
          ${
            isTokenComplete
              ? "bg-linear-to-r from-blue-600 to-blue-800 text-white hover:opacity-90 cursor-pointer"
              : "bg-gray-300 text-gray-500 cursor-not-allowed"
          }`}
          type="button"
          disabled={!isTokenComplete || loading}
          onClick={() => {
            const codigo = token6.join("");
            verificarToken(codigo, email);
          }}
        >
          {loading ? <div className="loaderThreeDots items-center mx-auto"></div> : "Verificar Código"}
        </button>

        <div className="text-center text-gray-500 mt-4">
          <p>
            Não recebeu o código?{" "}
            <button
              className="text-blue-600 hover:underline font-semibold cursor-pointer"
              type="button"
              onClick={resendToken}
              disabled={resendDisabled}
            >
              {resendDisabled ? `Reenviar em ${timer}s` : "Reenviar Código"}
            </button>
          </p>
        </div>
      </div>
    </div>
  );
}
