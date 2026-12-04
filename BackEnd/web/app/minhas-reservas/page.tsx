"use client";

import Link from "next/link";
import { useState } from "react";
import { Guard } from "@/components/Guard";
import { Confirmar } from "@/components/Modal";
import { ReservaForm, type ReservaInicial } from "@/components/ReservaForm";
import { SalaRotulo } from "@/components/SalaRotulo";
import { useToast } from "@/components/Toasts";
import { Alerta, Carregando, Vazio } from "@/components/ui";
import { api } from "@/lib/api";
import { dataCurta, dataDe, faixaHoras, horaDe } from "@/lib/datas";
import { useDados } from "@/lib/hooks";
import type { Reserva, Sala } from "@/lib/types";

export default function MinhasReservasPage() {
  return (
    <Guard>
      <MinhasReservas />
    </Guard>
  );
}

function MinhasReservas() {
  const reservas = useDados<Reserva[]>("/api/reservas/minhas");
  const salas = useDados<Sala[]>("/api/salas");
  const avisar = useToast();
  const [editando, setEditando] = useState<ReservaInicial | null>(null);
  const [cancelando, setCancelando] = useState<Reserva | null>(null);

  const agora = reservas.atualizadoEm?.getTime() ?? 0;

  return (
    <section className="pagina">
      <div className="pagina-topo">
        <h1>Minhas reservas</h1>
        <Link href="/" className="btn btn-primary btn-sm">
          <i className="bi bi-plus-lg me-2" aria-hidden="true" />
          Reservar pela grade
        </Link>
      </div>

      {reservas.erro ? (
        <Alerta erro={reservas.erro}>
          <div className="mt-2">
            <button type="button" className="btn btn-sm btn-outline-danger" onClick={reservas.recarregar}>
              Tentar novamente
            </button>
          </div>
        </Alerta>
      ) : !reservas.dados || (!salas.dados && !salas.erro) ? (
        <Carregando texto="Carregando suas reservas…" />
      ) : reservas.dados.length === 0 ? (
        <Vazio>
          Você não tem reservas futuras. <Link href="/">Abra a grade de ocupação</Link> e clique num horário livre para reservar.
        </Vazio>
      ) : (
        <ul className="lista-reservas">
          {reservas.dados.map((r) => {
            const sala = salas.dados?.find((s) => s.id === r.salaId);
            const comecou = Date.parse(r.inicio) <= agora;
            const motivo = comecou ? "Já começou: não pode mais ser alterada." : undefined;
            return (
              <li key={r.id} className="linha-reserva">
                {sala ? <SalaRotulo sala={sala} /> : <b className="rotulo-codigo">{r.sala}</b>}
                <span className="linha-data">{dataCurta(dataDe(r.inicio))}</span>
                <span className="linha-hora mono">{faixaHoras(r.inicio, r.fim)}</span>
                <span className="linha-finalidade">
                  {r.finalidade}
                  {motivo && <small className="d-block text-body-secondary">{motivo}</small>}
                </span>
                <span className="linha-acoes" title={motivo}>
                  <button
                    type="button"
                    className="btn btn-outline-dark btn-sm"
                    disabled={comecou}
                    onClick={() =>
                      setEditando({
                        id: r.id,
                        salaId: r.salaId,
                        data: dataDe(r.inicio),
                        inicio: horaDe(r.inicio),
                        fim: horaDe(r.fim),
                        finalidade: r.finalidade,
                      })
                    }
                  >
                    <i className="bi bi-pencil me-1" aria-hidden="true" />
                    Editar
                  </button>
                  <button type="button" className="btn btn-outline-danger btn-sm" disabled={comecou} onClick={() => setCancelando(r)}>
                    <i className="bi bi-x-lg me-1" aria-hidden="true" />
                    Cancelar
                  </button>
                </span>
              </li>
            );
          })}
        </ul>
      )}

      <ReservaForm reserva={editando} onFechar={() => setEditando(null)} onSalvo={reservas.recarregar} />

      <Confirmar
        aberto={cancelando !== null}
        titulo="Cancelar reserva"
        rotulo="Cancelar reserva"
        mensagem={
          cancelando && (
            <>
              Cancelar a reserva da sala <b>{cancelando.sala}</b> em {dataCurta(dataDe(cancelando.inicio))},{" "}
              <span className="mono">{faixaHoras(cancelando.inicio, cancelando.fim)}</span>? O horário volta a ficar livre.
            </>
          )
        }
        onConfirmar={async () => {
          await api(`/api/reservas/${cancelando!.id}`, { method: "DELETE" });
          avisar("Reserva cancelada");
          reservas.recarregar();
        }}
        onFechar={() => setCancelando(null)}
      />
    </section>
  );
}
