"use client";

import { useState, type FormEvent } from "react";
import { api } from "@/lib/api";
import { instante, isoBrasil } from "@/lib/datas";
import { useDados, useEnvio } from "@/lib/hooks";
import type { Criado, Sala } from "@/lib/types";
import { Modal } from "./Modal";
import { useToast } from "./Toasts";
import { Alerta, Campo, invalido, Spinner } from "./ui";

export interface ReservaInicial {
  id?: number;
  salaId?: number;
  data: string;
  inicio: string; // HH:mm
  fim: string;
  finalidade?: string;
}

/** Criar/editar reserva. reserva null = fechado. */
export function ReservaForm({
  reserva,
  onFechar,
  onSalvo,
}: {
  reserva: ReservaInicial | null;
  onFechar: () => void;
  onSalvo: () => void;
}) {
  return (
    <Modal aberto={reserva !== null} titulo={reserva?.id ? "Editar reserva" : "Nova reserva"} onFechar={onFechar}>
      {reserva && <Formulario inicial={reserva} onFechar={onFechar} onSalvo={onSalvo} />}
    </Modal>
  );
}

function Formulario({ inicial, onFechar, onSalvo }: { inicial: ReservaInicial; onFechar: () => void; onSalvo: () => void }) {
  const salas = useDados<Sala[]>("/api/salas");
  const avisar = useToast();
  const { enviando, erro, enviar } = useEnvio();
  const [salaId, setSalaId] = useState(inicial.salaId ? String(inicial.salaId) : "");
  const [data, setData] = useState(inicial.data);
  const [inicio, setInicio] = useState(inicial.inicio);
  const [fim, setFim] = useState(inicial.fim);
  const [finalidade, setFinalidade] = useState(inicial.finalidade ?? "");

  // Salas inativas não aceitam reserva nova; a da própria reserva continua na lista.
  const opcoes = (salas.dados ?? []).filter((s) => s.ativa || s.id === inicial.salaId);
  const blocos = [...new Set(opcoes.map((s) => s.bloco))];

  async function salvar(e: FormEvent) {
    e.preventDefault();
    const texto = finalidade.trim();
    const ok = await enviar(
      async () => {
        const corpo = { salaId: Number(salaId), inicio: isoBrasil(data, inicio), fim: isoBrasil(data, fim), finalidade: texto };
        if (inicial.id) await api(`/api/reservas/${inicial.id}`, { method: "PUT", body: corpo });
        else await api<Criado>("/api/reservas", { method: "POST", body: corpo });
      },
      {
        salaId: !salaId && "Informe a sala.",
        inicio:
          (!data || !inicio ? "Informe a data e o horário de início." : false) ||
          (instante(data, inicio) <= Date.now() && "A reserva deve começar no futuro."),
        fim: (!fim ? "Informe o horário de fim." : false) || (fim <= inicio && "O fim deve ser depois do início."),
        finalidade: (texto.length < 3 || texto.length > 200) && "A finalidade deve ter entre 3 e 200 caracteres.",
      },
    );
    if (ok) {
      avisar(inicial.id ? "Reserva atualizada" : "Reserva criada");
      onSalvo();
      onFechar();
    }
  }

  return (
    <form onSubmit={salvar} noValidate>
      <div className="modal-body">
        {erro && <Alerta erro={erro} />}

        <Campo id="r-sala" rotulo="Sala" erro={erro?.campo("salaId")}>
          <select
            id="r-sala"
            className={`form-select${invalido(erro?.campo("salaId"))}`}
            value={salaId}
            onChange={(e) => setSalaId(e.target.value)}
            disabled={salas.carregando}
            autoFocus={!inicial.salaId}
          >
            <option value="">{salas.carregando ? "Carregando salas…" : "Escolha a sala"}</option>
            {blocos.map((bloco) => (
              <optgroup key={bloco} label={bloco}>
                {opcoes
                  .filter((s) => s.bloco === bloco)
                  .map((s) => (
                    <option key={s.id} value={s.id}>
                      {s.nome} · {s.capacidade} lugares
                    </option>
                  ))}
              </optgroup>
            ))}
          </select>
          {salas.erro && <div className="form-text text-danger">{salas.erro.title}</div>}
        </Campo>

        <div className="row g-2">
          <div className="col-12 col-sm-5">
            <Campo id="r-data" rotulo="Data" erro={erro?.campo("inicio")}>
              <input
                id="r-data"
                type="date"
                className={`form-control${invalido(erro?.campo("inicio"))}`}
                value={data}
                onChange={(e) => setData(e.target.value)}
                required
              />
            </Campo>
          </div>
          <div className="col-6 col-sm-3">
            <Campo id="r-inicio" rotulo="Início">
              <input
                id="r-inicio"
                type="time"
                step={300}
                className={`form-control${invalido(erro?.campo("inicio"))}`}
                value={inicio}
                onChange={(e) => setInicio(e.target.value)}
                required
              />
            </Campo>
          </div>
          <div className="col-6 col-sm-4">
            <Campo id="r-fim" rotulo="Fim" erro={erro?.campo("fim")}>
              <input
                id="r-fim"
                type="time"
                step={300}
                className={`form-control${invalido(erro?.campo("fim"))}`}
                value={fim}
                onChange={(e) => setFim(e.target.value)}
                required
              />
            </Campo>
          </div>
        </div>

        <Campo id="r-finalidade" rotulo="Finalidade" erro={erro?.campo("finalidade")}>
          <textarea
            id="r-finalidade"
            className={`form-control${invalido(erro?.campo("finalidade"))}`}
            rows={3}
            maxLength={200}
            value={finalidade}
            onChange={(e) => setFinalidade(e.target.value)}
            placeholder="Ex.: Aula de Química Orgânica II"
            autoFocus={!!inicial.salaId}
            required
          />
          <div className="form-text mono text-end">{finalidade.trim().length}/200</div>
        </Campo>
      </div>
      <div className="modal-footer">
        <button type="button" className="btn btn-outline-dark" onClick={onFechar} disabled={enviando}>
          Voltar
        </button>
        <button type="submit" className="btn btn-primary" disabled={enviando}>
          {enviando && <Spinner />}
          {inicial.id ? "Salvar alterações" : "Reservar"}
        </button>
      </div>
    </form>
  );
}
