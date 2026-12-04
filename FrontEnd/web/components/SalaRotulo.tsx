import { TIPOS_SALA, type Sala } from "@/lib/types";

/** Identificação da sala: código, cor do tipo, capacidade e situação. */
export function SalaRotulo({ sala }: { sala: Pick<Sala, "nome" | "tipo" | "capacidade" | "ativa"> }) {
  const tipo = TIPOS_SALA[sala.tipo];
  return (
    <div className={`rotulo${sala.ativa ? "" : " rotulo-inativa"}`}>
      <span className="rotulo-faixa" style={{ background: tipo.cor }} aria-hidden="true" />
      <div className="rotulo-texto">
        <b className="rotulo-codigo">{sala.nome}</b>
        <span className="rotulo-spec">
          {tipo.rotulo.toUpperCase()} · {sala.capacidade} LUG.{sala.ativa ? "" : " · INATIVA"}
        </span>
      </div>
    </div>
  );
}
