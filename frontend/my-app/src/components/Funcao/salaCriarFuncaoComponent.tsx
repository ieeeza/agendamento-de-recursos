import { useBuscarSalasAtivas } from "@/hooks/reactQuery/Salas/buscarSalasAtivas";
import { SalaCriarFuncaoComponentProps } from "@/types/components/componentes";
import { Building2, Check, DoorOpen, Globe2 } from "lucide-react";

export default function SalaCriarFuncaoComponent({ salasSelecionadas, setSalasSelecionadas }: Readonly<SalaCriarFuncaoComponentProps>) {
  const { salas } = useBuscarSalasAtivas();

  const salasAtivas = salas ?? [];
  const salasIds = salasAtivas.map((sala) => String(sala.id));
  const todasSelecionada = salasIds.length > 0 && salasIds.every((salaId) => salasSelecionadas.includes(salaId));

  function lidarSelecaoTodas() {
    setSalasSelecionadas((salasAtuais) => {
      const todasJaSelecionadas = salasIds.length > 0 && salasIds.every((salaId) => salasAtuais.includes(salaId));

      if (todasJaSelecionadas) {
        return [];
      }

      return salasIds;
    });
  }

  function lidarSelecaoSala(salaId: string) {
    setSalasSelecionadas((salasAtuais) => {
      if (salasAtuais.includes(salaId)) {
        return salasAtuais.filter((id) => id !== salaId);
      }

      return [...salasAtuais, salaId];
    });
  }

  return (
    <section className="rounded-2xl border border-slate-200 bg-slate-50/80 p-4">
      <div className="mb-4 flex items-start justify-between gap-3">
        <div className="flex items-center gap-3">
          <div className="flex h-10 w-10 items-center justify-center rounded-xl bg-blue-100 text-blue-600">
            <Building2 size={19} />
          </div>

          <div>
            <h3 className="text-sm font-semibold text-slate-900">Salas permitidas</h3>
            <p className="text-xs text-slate-500">Selecione as salas que essa função poderá acessar</p>
          </div>
        </div>

        <span className="rounded-full border border-blue-200 bg-blue-50 px-3 py-1 text-xs font-medium text-blue-700">
          {`${salasSelecionadas.length} selecionada${salasSelecionadas.length === 1 ? "" : "s"}`}
        </span>
      </div>

      <div className="mb-3">
        <label
          htmlFor="sala-todas"
          className={`group flex cursor-pointer items-center gap-3 rounded-xl border p-3 transition ${
            todasSelecionada
              ? "border-blue-500 bg-blue-50 shadow-sm ring-4 ring-blue-100"
              : "border-slate-200 bg-white hover:border-blue-300 hover:bg-blue-50/40"
          }`}
        >
          <input
            type="checkbox"
            id="sala-todas"
            name="salas"
            value="todas"
            checked={todasSelecionada}
            onChange={lidarSelecaoTodas}
            className="sr-only"
          />

          <span
            className={`flex h-9 w-9 shrink-0 items-center justify-center rounded-xl transition ${
              todasSelecionada ? "bg-blue-600 text-white" : "bg-slate-100 text-slate-500 group-hover:bg-blue-100 group-hover:text-blue-600"
            }`}
          >
            {todasSelecionada ? <Check size={18} /> : <Globe2 size={18} />}
          </span>

          <span className="min-w-0">
            <span className={`block truncate text-sm font-semibold ${todasSelecionada ? "text-blue-800" : "text-slate-800"}`}>
              Todas as salas
            </span>

            <span className="block text-xs text-slate-500">Libera acesso para todas as salas ativas</span>
          </span>
        </label>
      </div>

      {salasAtivas.length === 0 ? (
        <div className="rounded-xl border border-dashed border-slate-300 bg-white px-4 py-5 text-center">
          <p className="text-sm font-medium text-slate-700">Nenhuma sala ativa encontrada</p>
          <p className="mt-1 text-xs text-slate-500">Cadastre ou ative uma sala antes de vincular permissões.</p>
        </div>
      ) : (
        <div>
          <div className="grid max-h-56 grid-cols-1 gap-2 overflow-y-auto pr-1 sm:grid-cols-2">
            {salasAtivas.map((sala) => {
              const salaId = String(sala.id);
              const selecionada = salasSelecionadas.includes(salaId);
              const inputId = `sala-${sala.id}`;

              let textoPermissao = "Clique para liberar acesso";

              if (todasSelecionada) {
                textoPermissao = "Incluída em todas";
              }

              if (selecionada && !todasSelecionada) {
                textoPermissao = "Acesso permitido";
              }

              return (
                <label
                  key={sala.id}
                  htmlFor={inputId}
                  className={`group flex items-center gap-3 rounded-xl border p-3 transition ${
                    todasSelecionada ? "cursor-not-allowed border-slate-200 bg-slate-100 opacity-50" : ""
                  } ${
                    selecionada
                      ? "border-blue-500 bg-blue-50 shadow-sm ring-4 ring-blue-100"
                      : "border-slate-200 bg-white hover:border-blue-300 hover:bg-blue-50/40"
                  }`}
                >
                  <input
                    type="checkbox"
                    id={inputId}
                    name="salas"
                    value={salaId}
                    checked={selecionada}
                    disabled={todasSelecionada}
                    onChange={() => lidarSelecaoSala(salaId)}
                    className="sr-only"
                  />

                  <span
                    className={`flex h-9 w-9 shrink-0 items-center justify-center rounded-xl transition ${
                      selecionada
                        ? "bg-blue-600 text-white"
                        : "bg-slate-100 text-slate-500 group-hover:bg-blue-100 group-hover:text-blue-600"
                    }`}
                  >
                    {selecionada ? <Check size={18} /> : <DoorOpen size={18} />}
                  </span>

                  <span className="min-w-0">
                    <span className={`block truncate text-sm font-medium ${selecionada ? "text-blue-800" : "text-slate-800"}`}>
                      {sala.salaName}
                    </span>

                    <span className="block text-xs text-slate-500">{textoPermissao}</span>
                  </span>
                </label>
              );
            })}
          </div>
        </div>
      )}
    </section>
  );
}
