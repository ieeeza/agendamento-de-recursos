"use client";

import { useRouter } from "next/navigation";
import { useEffect, useState } from "react";
import Salas from "@/components/Salas/page";
import Notebooks from "@/components/Notebooks/page";
import Perfil from "@/components/Perfil/page";
import { useUserContext } from "@/context/userContext";
import Configuracoes from "@/components/Configuracoes/page";
import Setor from "@/components/Setor/page";
import { logout } from "@/api/refreshTokenApiCalls";
import Diversos from "@/components/Diversos/page";
import { BrandMark } from "@/components/images/logo";
import { APP_NAME } from "@/config/app";

export default function Menu() {
  const router = useRouter();
  
  const { email, adm, setEmail, setFuncao, setAdm, carregandoSessao } = useUserContext();
  const [activeSection, setActiveSection] = useState<string>("Salas");
  const [menuOpen, setMenuOpen] = useState<boolean>(false);

  useEffect(() => {
    if (carregandoSessao) {
      return;
    }

    if (!email) {
      router.push("/");
    }
  }, [carregandoSessao, email, router]);

  function handleMenuClick(section: string) {
    setActiveSection(section);
    setMenuOpen(false);
  }

  async function handleLogoff() {
    await logout();
    setEmail(null);
    setFuncao(null);
    setAdm(false);
    router.push("/");
  }

  const menuItems = [
    { id: "Salas", label: "Salas", icon: "🪑" },
    { id: "Notebooks", label: "Notebooks", icon: "💻" },
    { id: "Equipamentos Diversos", label: "Equipamentos Diversos", icon: "📱" },
    { id: "Setor", label: "Setor", icon: "🏢" },
    { id: "Perfil", label: "Perfil", icon: "👤" },
  ];

  if (carregandoSessao) {
    return (
      <div className="flex min-h-screen items-center justify-center bg-gray-100">
        <div className="animate-pulse">
          <BrandMark size={80} />
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-gray-100 text-gray-900">
      <header className="lg:hidden sticky top-0 z-40 flex items-center justify-between bg-gray-800 text-white px-4 py-3 shadow">
        <div className="flex items-center gap-2">
          <BrandMark size={40} />
          <div className="leading-tight">
            <p className="font-semibold text-sm sm:text-base">{APP_NAME}</p>
            <p className="text-[11px] text-gray-300">Agendamentos</p>
          </div>
        </div>

        <button
          className="inline-flex items-center justify-center rounded-md p-2 hover:bg-gray-700 focus:outline-none focus:ring-2 focus:ring-white/40"
          type="button"
          aria-label={menuOpen ? "Fechar menu" : "Abrir menu"}
          onClick={() => setMenuOpen(!menuOpen)}
        >
          <span className="text-2xl leading-none">{menuOpen ? "✕" : "☰"}</span>
        </button>
      </header>

      <div className="flex min-h-screen lg:min-h-0">
        <div
          className={`lg:hidden fixed inset-0 z-40 bg-black/40 transition-opacity ${
            menuOpen ? "opacity-100" : "pointer-events-none opacity-0"
          }`}
          onClick={() => setMenuOpen(false)}
          aria-hidden="true"
        />

        <nav
          className={[
            "fixed lg:static z-50 lg:z-auto",
            "top-0 lg:top-auto left-0",
            "h-full lg:h-auto",
            "w-[84%] sm:w-90 lg:w-65 xl:w-70",
            "bg-gray-800 text-white",
            "shadow-2xl lg:shadow-none",
            "transform transition-transform duration-300 ease-out",
            menuOpen ? "translate-x-0" : "-translate-x-full lg:translate-x-0",
            "flex flex-col",
          ].join(" ")}
          role="navigation"
          aria-label="Menu lateral"
        >
          <div className="px-4 py-4 border-b border-white/10 flex items-center gap-3">
            <BrandMark size={44} />
            <div className="min-w-0">
              <p className="font-bold text-sm lg:text-base truncate">{APP_NAME}</p>
              <p className="text-xs text-gray-300 truncate">Agendamentos</p>
            </div>

            <button
              className="ml-auto lg:hidden inline-flex items-center justify-center rounded-md p-2 hover:bg-gray-700 focus:outline-none focus:ring-2 focus:ring-white/40"
              type="button"
              onClick={() => setMenuOpen(false)}
              aria-label="Fechar menu"
            >
              ✕
            </button>
          </div>

          <nav className="flex-1 px-3 py-4">
            <p className="px-2 pb-2 text-[11px] uppercase tracking-widest text-gray-400">Navegação</p>

            <div className="flex flex-col gap-1">
              {menuItems.map((item) => {
                const isActive = activeSection === item.id;

                return (
                  <button
                    key={item.id}
                    type="button"
                    className={[
                      "group w-full",
                      "flex items-center gap-3",
                      "rounded-lg px-3 py-2.5",
                      "text-left text-sm",
                      "transition",
                      isActive ? "bg-gray-700/70 ring-1 ring-white/10" : "hover:bg-gray-700/40",
                    ].join(" ")}
                    onClick={() => handleMenuClick(item.id)}
                  >
                    <p
                      className={["text-lg", "transition-opacity", isActive ? "opacity-100" : "opacity-90 group-hover:opacity-100"].join(
                        " ",
                      )}
                    >
                      {item.icon}
                    </p>

                    <p className="flex-1">{item.label}</p>

                    <p
                      className={["h-2 w-2 rounded-full", isActive ? "bg-white" : "bg-transparent"].join(" ")}
                      aria-hidden="true"
                    />
                  </button>
                );
              })}

              {adm ? (
                <button
                  type="button"
                  className={[
                    "mt-2 w-full",
                    "flex items-center gap-3",
                    "rounded-lg px-3 py-2.5",
                    "text-left text-sm",
                    "transition",
                    activeSection === "Configuracoes" ? "bg-gray-700/70 ring-1 ring-white/10" : "hover:bg-gray-700/40",
                  ].join(" ")}
                  onClick={() => handleMenuClick("Configuracoes")}
                >
                  <p className="text-lg">⚙️</p>
                  <p className="flex-1">Configurações</p>
                  <p
                    className={["h-2 w-2 rounded-full", activeSection === "Configuracoes" ? "bg-white" : "bg-transparent"].join(" ")}
                    aria-hidden="true"
                  />
                </button>
              ) : null}
            </div>
          </nav>

          <div className="px-3 pb-4">
            <button
              className="w-full flex items-center justify-center gap-2 rounded-lg px-3 py-2.5 text-sm font-medium bg-white/5 hover:bg-red-500/90 transition focus:outline-none focus:ring-2 focus:ring-white/30"
              type="button"
              onClick={handleLogoff}
            >
              <p className="text-lg">🚪</p>
              Sair
            </button>

            <p className="mt-3 text-center text-[11px] text-gray-400">© {new Date().getFullYear()} {APP_NAME}</p>
          </div>
        </nav>

        <main className="flex-1 overflow-y-auto">
          {activeSection === "Salas" && <Salas />}
          {activeSection === "Notebooks" && <Notebooks />}
          {activeSection === "Setor" && <Setor />}
          {activeSection === "Perfil" && <Perfil />}
          {activeSection === "Equipamentos Diversos" && <Diversos />}
          {adm && activeSection === "Configuracoes" && <Configuracoes />}
        </main>
      </div>
    </div>
  );
}
