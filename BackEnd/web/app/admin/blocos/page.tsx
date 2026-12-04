"use client";

import { useState, type FormEvent } from "react";
import { Confirmar, Modal } from "@/components/Modal";
import { useToast } from "@/components/Toasts";
import { Alerta, Campo, Carregando, invalido, Spinner, Vazio } from "@/components/ui";
import { api } from "@/lib/api";
import { useDados, useEnvio } from "@/lib/hooks";
import type { Bloco } from "@/lib/types";

type Edicao = { id?: number; nome: string };

export default function BlocosPage() {
  const blocos = useDados<Bloco[]>("/api/blocos");
  const avisar = useToast();
  const [editando, setEditando] = useState<Edicao | null>(null);
  const [excluindo, setExcluindo] = useState<Bloco | null>(null);

  return (
    <section className="pagina">
      <div className="pagina-topo">
        <h1>Blocos</h1>
        <button type="button" className="btn btn-primary btn-sm" onClick={() => setEditando({ nome: "" })}>
          <i className="bi bi-plus-lg me-2" aria-hidden="true" />
          Novo bloco
        </button>
      </div>

      {blocos.erro ? (
        <Alerta erro={blocos.erro} />
      ) : !blocos.dados ? (
        <Carregando />
      ) : blocos.dados.length === 0 ? (
        <Vazio>Nenhum bloco cadastrado. Use “Novo bloco” para começar.</Vazio>
      ) : (
        <table className="table tabela">
          <thead>
            <tr>
              <th>Nome</th>
              <th className="text-end">Salas</th>
              <th className="text-end">Ações</th>
            </tr>
          </thead>
          <tbody>
            {blocos.dados.map((b) => (
              <tr key={b.id}>
                <td data-label="Nome" className="fw-semibold">
                  {b.nome}
                </td>
                <td data-label="Salas" className="text-end mono">
                  {b.quantidadeSalas}
                </td>
                <td data-label="Ações" className="text-end text-nowrap">
                  <button type="button" className="btn btn-outline-dark btn-sm me-2" onClick={() => setEditando(b)}>
                    <i className="bi bi-pencil me-1" aria-hidden="true" />
                    Editar
                  </button>
                  <button type="button" className="btn btn-outline-danger btn-sm" onClick={() => setExcluindo(b)}>
                    <i className="bi bi-trash3 me-1" aria-hidden="true" />
                    Excluir
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}

      <Modal aberto={editando !== null} titulo={editando?.id ? "Editar bloco" : "Novo bloco"} onFechar={() => setEditando(null)}>
        {editando && (
          <FormBloco
            inicial={editando}
            onFechar={() => setEditando(null)}
            onSalvo={() => {
              avisar(editando.id ? "Bloco atualizado" : "Bloco criado");
              blocos.recarregar();
            }}
          />
        )}
      </Modal>

      <Confirmar
        aberto={excluindo !== null}
        titulo="Excluir bloco"
        rotulo="Excluir"
        mensagem={excluindo && <>Excluir o bloco <b>{excluindo.nome}</b>? Esta ação não pode ser desfeita.</>}
        onConfirmar={async () => {
          await api(`/api/blocos/${excluindo!.id}`, { method: "DELETE" });
          avisar("Bloco excluído");
          blocos.recarregar();
        }}
        onFechar={() => setExcluindo(null)}
      />
    </section>
  );
}

function FormBloco({ inicial, onFechar, onSalvo }: { inicial: Edicao; onFechar: () => void; onSalvo: () => void }) {
  const { enviando, erro, enviar } = useEnvio();
  const [nome, setNome] = useState(inicial.nome);

  async function salvar(e: FormEvent) {
    e.preventDefault();
    const corpo = { nome: nome.trim() };
    const ok = await enviar(
      async () => {
        if (inicial.id) await api(`/api/blocos/${inicial.id}`, { method: "PUT", body: corpo });
        else await api("/api/blocos", { method: "POST", body: corpo });
      },
      { nome: (!corpo.nome && "Informe o nome.") || (corpo.nome.length > 50 && "O nome deve ter no máximo 50 caracteres.") },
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
        <Campo id="b-nome" rotulo="Nome" erro={erro?.campo("nome")}>
          <input
            id="b-nome"
            className={`form-control${invalido(erro?.campo("nome"))}`}
            value={nome}
            maxLength={50}
            onChange={(e) => setNome(e.target.value)}
            placeholder="Ex.: Bloco D"
            autoFocus
            required
          />
        </Campo>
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
