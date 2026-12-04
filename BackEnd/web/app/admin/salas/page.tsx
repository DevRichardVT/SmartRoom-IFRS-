"use client";

import { useState, type FormEvent } from "react";
import { Confirmar, Modal } from "@/components/Modal";
import { SalaRotulo } from "@/components/SalaRotulo";
import { useToast } from "@/components/Toasts";
import { Alerta, Campo, Carregando, invalido, Spinner, Vazio } from "@/components/ui";
import { api, ApiError } from "@/lib/api";
import { useDados, useEnvio } from "@/lib/hooks";
import { LISTA_TIPOS, TIPOS_SALA, type Bloco, type Sala, type TipoSala } from "@/lib/types";

type Edicao = Omit<Sala, "id" | "bloco" | "blocoId" | "capacidade"> & { id?: number; blocoId: string; capacidade: string };

const corpoDe = (s: Sala) => ({ blocoId: s.blocoId, nome: s.nome, tipo: s.tipo, capacidade: s.capacidade, ativa: s.ativa });

export default function SalasPage() {
  const avisar = useToast();
  const [filtroBloco, setFiltroBloco] = useState("");
  const [filtroTipo, setFiltroTipo] = useState<TipoSala | "">("");
  const blocos = useDados<Bloco[]>("/api/blocos");
  const query = new URLSearchParams({ ...(filtroBloco && { blocoId: filtroBloco }), ...(filtroTipo && { tipo: filtroTipo }) });
  const salas = useDados<Sala[]>(`/api/salas?${query}`);
  const [editando, setEditando] = useState<Edicao | null>(null);
  const [excluindo, setExcluindo] = useState<Sala | null>(null);
  const [alternando, setAlternando] = useState<number | null>(null);
  const [erroAtiva, setErroAtiva] = useState<ApiError | null>(null);

  async function alternarAtiva(sala: Sala) {
    setAlternando(sala.id);
    setErroAtiva(null);
    try {
      await api(`/api/salas/${sala.id}`, { method: "PUT", body: { ...corpoDe(sala), ativa: !sala.ativa } });
      avisar(sala.ativa ? `Sala ${sala.nome} desativada` : `Sala ${sala.nome} ativada`);
      salas.recarregar();
    } catch (e) {
      setErroAtiva(e instanceof ApiError ? e : new ApiError(0, "Erro inesperado."));
    } finally {
      setAlternando(null);
    }
  }

  return (
    <section className="pagina">
      <div className="pagina-topo">
        <h1>Salas</h1>
        <label className="filtro">
          <span>Bloco</span>
          <select className="form-select form-select-sm" value={filtroBloco} onChange={(e) => setFiltroBloco(e.target.value)}>
            <option value="">Todos</option>
            {blocos.dados?.map((b) => (
              <option key={b.id} value={b.id}>
                {b.nome}
              </option>
            ))}
          </select>
        </label>
        <label className="filtro">
          <span>Tipo</span>
          <select className="form-select form-select-sm" value={filtroTipo} onChange={(e) => setFiltroTipo(e.target.value as TipoSala | "")}>
            <option value="">Todos</option>
            {LISTA_TIPOS.map((t) => (
              <option key={t} value={t}>
                {TIPOS_SALA[t].rotulo}
              </option>
            ))}
          </select>
        </label>
        <button
          type="button"
          className="btn btn-primary btn-sm ms-md-auto"
          onClick={() => setEditando({ blocoId: filtroBloco, nome: "", tipo: filtroTipo || "SalaAula", capacidade: "40", ativa: true })}
        >
          <i className="bi bi-plus-lg me-2" aria-hidden="true" />
          Nova sala
        </button>
      </div>

      {erroAtiva && <Alerta erro={erroAtiva} />}

      {salas.erro ? (
        <Alerta erro={salas.erro} />
      ) : !salas.dados ? (
        <Carregando />
      ) : salas.dados.length === 0 ? (
        <Vazio>Nenhuma sala com estes filtros.</Vazio>
      ) : (
        <table className="table tabela">
          <thead>
            <tr>
              <th>Sala</th>
              <th>Bloco</th>
              <th className="text-end">Lugares</th>
              <th>Ativa</th>
              <th className="text-end">Ações</th>
            </tr>
          </thead>
          <tbody>
            {salas.dados.map((s) => (
              <tr key={s.id} className={s.ativa ? "" : "inativa"}>
                <td data-label="Sala">
                  <SalaRotulo sala={s} />
                </td>
                <td data-label="Bloco">{s.bloco}</td>
                <td data-label="Lugares" className="text-end mono">
                  {s.capacidade}
                </td>
                <td data-label="Ativa">
                  <div className="form-check form-switch mb-0">
                    <input
                      id={`ativa-${s.id}`}
                      className="form-check-input"
                      type="checkbox"
                      role="switch"
                      checked={s.ativa}
                      disabled={alternando === s.id}
                      onChange={() => alternarAtiva(s)}
                    />
                    <label className="form-check-label" htmlFor={`ativa-${s.id}`}>
                      {s.ativa ? "Ativa" : "Inativa"}
                    </label>
                  </div>
                </td>
                <td data-label="Ações" className="text-end text-nowrap">
                  <button
                    type="button"
                    className="btn btn-outline-dark btn-sm me-2"
                    onClick={() => setEditando({ ...s, blocoId: String(s.blocoId), capacidade: String(s.capacidade) })}
                  >
                    <i className="bi bi-pencil me-1" aria-hidden="true" />
                    Editar
                  </button>
                  <button type="button" className="btn btn-outline-danger btn-sm" onClick={() => setExcluindo(s)}>
                    <i className="bi bi-trash3 me-1" aria-hidden="true" />
                    Excluir
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}

      <Modal aberto={editando !== null} titulo={editando?.id ? `Editar sala ${editando.nome}` : "Nova sala"} onFechar={() => setEditando(null)}>
        {editando && (
          <FormSala
            inicial={editando}
            blocos={blocos.dados ?? []}
            onFechar={() => setEditando(null)}
            onSalvo={() => {
              avisar(editando.id ? "Sala atualizada" : "Sala criada");
              salas.recarregar();
            }}
          />
        )}
      </Modal>

      <Confirmar
        aberto={excluindo !== null}
        titulo="Excluir sala"
        rotulo="Excluir"
        mensagem={
          excluindo && (
            <>
              Excluir a sala <b>{excluindo.nome}</b> ({excluindo.bloco})? Se ela tiver reservas, prefira desativá-la.
            </>
          )
        }
        onConfirmar={async () => {
          await api(`/api/salas/${excluindo!.id}`, { method: "DELETE" });
          avisar("Sala excluída");
          salas.recarregar();
        }}
        onFechar={() => setExcluindo(null)}
      />
    </section>
  );
}

function FormSala({ inicial, blocos, onFechar, onSalvo }: { inicial: Edicao; blocos: Bloco[]; onFechar: () => void; onSalvo: () => void }) {
  const { enviando, erro, enviar } = useEnvio();
  const [f, setF] = useState(inicial);
  const mudar = (campo: Partial<Edicao>) => setF((atual) => ({ ...atual, ...campo }));

  async function salvar(e: FormEvent) {
    e.preventDefault();
    const capacidade = Number(f.capacidade);
    const corpo = { blocoId: Number(f.blocoId), nome: f.nome.trim(), tipo: f.tipo, capacidade, ativa: f.ativa };
    const ok = await enviar(
      async () => {
        if (inicial.id) await api(`/api/salas/${inicial.id}`, { method: "PUT", body: corpo });
        else await api("/api/salas", { method: "POST", body: corpo });
      },
      {
        blocoId: !corpo.blocoId && "Informe o bloco.",
        nome: (!corpo.nome && "Informe o nome.") || (corpo.nome.length > 50 && "O nome deve ter no máximo 50 caracteres."),
        capacidade: !(Number.isInteger(capacidade) && capacidade >= 1 && capacidade <= 500) && "A capacidade deve ser entre 1 e 500.",
      },
    );
    if (ok) {
      onSalvo();
      onFechar();
    }
  }

  return (
    <form onSubmit={salvar} noValidate>
      <div className="modal-body">
        {erro && <Alerta erro={erro} />}
        <div className="row g-2">
          <div className="col-sm-6">
            <Campo id="s-nome" rotulo="Código" erro={erro?.campo("nome")}>
              <input
                id="s-nome"
                className={`form-control mono${invalido(erro?.campo("nome"))}`}
                value={f.nome}
                maxLength={50}
                onChange={(e) => mudar({ nome: e.target.value })}
                placeholder="Ex.: C18"
                autoFocus
                required
              />
            </Campo>
          </div>
          <div className="col-sm-6">
            <Campo id="s-bloco" rotulo="Bloco" erro={erro?.campo("blocoId")}>
              <select
                id="s-bloco"
                className={`form-select${invalido(erro?.campo("blocoId"))}`}
                value={f.blocoId}
                onChange={(e) => mudar({ blocoId: e.target.value })}
                required
              >
                <option value="">Escolha o bloco</option>
                {blocos.map((b) => (
                  <option key={b.id} value={b.id}>
                    {b.nome}
                  </option>
                ))}
              </select>
            </Campo>
          </div>
          <div className="col-sm-6">
            <Campo id="s-tipo" rotulo="Tipo" erro={erro?.campo("tipo")}>
              <select
                id="s-tipo"
                className={`form-select${invalido(erro?.campo("tipo"))}`}
                value={f.tipo}
                onChange={(e) => mudar({ tipo: e.target.value as TipoSala })}
              >
                {LISTA_TIPOS.map((t) => (
                  <option key={t} value={t}>
                    {TIPOS_SALA[t].rotulo}
                  </option>
                ))}
              </select>
            </Campo>
          </div>
          <div className="col-sm-6">
            <Campo id="s-capacidade" rotulo="Lugares" erro={erro?.campo("capacidade")}>
              <input
                id="s-capacidade"
                type="number"
                min={1}
                max={500}
                className={`form-control mono${invalido(erro?.campo("capacidade"))}`}
                value={f.capacidade}
                onChange={(e) => mudar({ capacidade: e.target.value })}
                required
              />
            </Campo>
          </div>
        </div>
        {inicial.id && (
          <div className="form-check form-switch">
            <input
              id="s-ativa"
              className="form-check-input"
              type="checkbox"
              role="switch"
              checked={f.ativa}
              onChange={(e) => mudar({ ativa: e.target.checked })}
            />
            <label className="form-check-label" htmlFor="s-ativa">
              Sala ativa (inativa não aceita reservas novas)
            </label>
          </div>
        )}
      </div>
      <div className="modal-footer">
        <button type="button" className="btn btn-outline-dark" onClick={onFechar} disabled={enviando}>
          Voltar
        </button>
        <button type="submit" className="btn btn-primary" disabled={enviando}>
          {enviando && <Spinner />}
          Salvar
        </button>
      </div>
    </form>
  );
}
