"use client";

import { Fragment, type CSSProperties } from "react";
import { dataCurta, DIAS, diaDaSemana, faixaHoras, instante, TURNOS } from "@/lib/datas";
import type { Reserva, Sala } from "@/lib/types";
import { SalaRotulo } from "./SalaRotulo";

export type Turno = (typeof TURNOS)[number];

interface Slot {
  data: string;
  dia: number; // 0..4 (Seg..Sex)
  turno: Turno;
  indice: number; // 0..14
  ini: number;
  fim: number;
}

interface Segmento {
  slots: Slot[];
  reservas: Reserva[];
}

/** Agrupa turnos seguidos do mesmo dia que têm exatamente as mesmas reservas. */
function segmentar(slots: Slot[], reservas: Reserva[]): Segmento[] {
  const segmentos: Segmento[] = [];
  let anterior: Segmento | null = null;
  let chaveAnterior = "";
  for (const slot of slots) {
    const ocupando = reservas.filter((r) => Date.parse(r.inicio) < slot.fim && Date.parse(r.fim) > slot.ini);
    const chave = ocupando.map((r) => r.id).join(",");
    if (anterior && chave && chave === chaveAnterior && anterior.slots[0].dia === slot.dia) {
      anterior.slots.push(slot);
    } else {
      anterior = { slots: [slot], reservas: ocupando };
      segmentos.push(anterior);
    }
    chaveAnterior = chave;
  }
  return segmentos;
}

// Posição na grade: --c no desktop (15 colunas), --cm no celular (3 colunas do dia escolhido).
function posicao(linha: number, slot: Slot, largura: number): CSSProperties {
  return { gridRow: linha, "--c": slot.indice + 2, "--cm": TURNOS.indexOf(slot.turno) + 2, "--s": largura } as CSSProperties;
}

const MEIA_HORA = 30 * 60 * 1000;

export function GradeOcupacao({
  salas,
  dias,
  reservas,
  agora,
  hoje,
  diaCelular,
  meuId,
  onLivre,
  onOcupado,
}: {
  salas: Sala[];
  dias: string[];
  reservas: Reserva[];
  agora: number;
  hoje: string;
  diaCelular: number;
  meuId?: number;
  onLivre: (sala: Sala, data: string, inicio: number, turno: Turno) => void;
  onOcupado: (sala: Sala, reservas: Reserva[]) => void;
}) {
  const slots: Slot[] = dias.flatMap((data, dia) =>
    TURNOS.map((turno, t) => ({
      data,
      dia,
      turno,
      indice: dia * 3 + t,
      ini: instante(data, turno.inicio),
      fim: instante(data, turno.fim),
    })),
  );
  // Começo mais cedo possível para uma reserva nova: a próxima meia hora.
  const proximaMeiaHora = Math.ceil(agora / MEIA_HORA) * MEIA_HORA;
  const foraDoDia = (dia: number) => (dia === diaCelular ? "" : " outro-dia");

  return (
    <div className="grade">
      <div className="g-canto g-cab" style={{ gridRow: 1 }}>
        SALA
      </div>
      {dias.map((data, dia) => (
        <div
          key={data}
          className={`g-cab g-dia${data === hoje ? " hoje" : ""}${foraDoDia(dia)}`}
          style={{ gridRow: 1, "--c": dia * 3 + 2, "--cm": 2, "--s": 3 } as CSSProperties}
        >
          {DIAS[diaDaSemana(data)]}
          <span className="mono">{data.slice(8, 10)}</span>
          {data === hoje && <span className="g-hoje">hoje</span>}
        </div>
      ))}

      <div className="g-canto g-sub" style={{ gridRow: 2 }}>
        TIPO · LUGARES
      </div>
      {slots.map((slot) => (
        <div
          key={slot.indice}
          className={`g-sub${foraDoDia(slot.dia)}`}
          style={posicao(2, slot, 1)}
          title={`${slot.turno.inicio}–${slot.turno.fim}`}
        >
          {slot.turno.nome.toUpperCase()}
        </div>
      ))}

      {salas.map((sala, i) => {
        const linha = i + 3;
        const daSala = reservas.filter((r) => r.salaId === sala.id);
        return (
          <Fragment key={sala.id}>
            <div className={`g-rotulo${sala.ativa ? "" : " inativa"}`} style={{ gridRow: linha }}>
              <SalaRotulo sala={sala} />
            </div>
            {segmentar(slots, daSala).map((seg) => {
            const primeiro = seg.slots[0];
            const ultimo = seg.slots[seg.slots.length - 1];
            const quando = `${sala.nome}, ${dataCurta(primeiro.data)}, ${primeiro.turno.nome}`;
            const classe = `g-celula${sala.ativa ? "" : " inativa"}${foraDoDia(primeiro.dia)}`;

            if (seg.reservas.length === 0) {
              const passou = proximaMeiaHora >= primeiro.fim;
              const inicio = Math.max(primeiro.ini, proximaMeiaHora);
              return (
                <button
                  key={primeiro.indice}
                  type="button"
                  className={`${classe} g-livre`}
                  style={posicao(linha, primeiro, 1)}
                  disabled={passou || !sala.ativa}
                  aria-label={`${quando}: livre${passou ? " (já passou)" : ". Reservar"}`}
                  onClick={() => onLivre(sala, primeiro.data, inicio, primeiro.turno)}
                >
                  <span className="revela" aria-hidden="true">
                    Livre · {faixaHoras(inicio, primeiro.fim)}
                    <span className="revela-acao">Reservar</span>
                  </span>
                </button>
              );
            }

            const r = seg.reservas[0];
            const minha = seg.reservas.some((x) => x.usuarioId === meuId);
            const ini = seg.reservas.reduce((m, x) => (x.inicio < m ? x.inicio : m), r.inicio);
            const fim = seg.reservas.reduce((m, x) => (x.fim > m ? x.fim : m), r.fim);
            const extra = seg.reservas.length > 1 ? ` +${seg.reservas.length - 1}` : "";
            return (
              <button
                key={primeiro.indice}
                type="button"
                className={`${classe} g-ocupada${minha ? " minha" : ""}`}
                style={posicao(linha, primeiro, ultimo.indice - primeiro.indice + 1)}
                disabled={!sala.ativa}
                title={`${r.finalidade} · ${r.professor}`}
                aria-label={`${quando}: ocupada por ${r.professor}, ${faixaHoras(ini, fim)}${minha ? " (sua reserva)" : ""}. Ver detalhes`}
                onClick={() => onOcupado(sala, seg.reservas)}
              >
                <span className="bloco-reserva" aria-hidden="true">
                  <span className="bloco-titulo">{r.finalidade}</span>
                  <span className="bloco-hora">
                    {faixaHoras(ini, fim)}
                    {extra}
                  </span>
                </span>
              </button>
            );
            })}
          </Fragment>
        );
      })}
    </div>
  );
}
