"use client";

import { useState, type FormEvent } from "react";
import { Confirmar, Modal } from "@/components/Modal";
import { useToast } from "@/components/Toasts";
import { Alerta, Campo, Carregando, invalido, Spinner, Vazio } from "@/components/ui";
import { api } from "@/lib/api";
import { useAuth } from "@/lib/auth";
import { useDados, useEnvio } from "@/lib/hooks";
import type { Perfil, Usuario } from "@/lib/types";

type Edicao = Omit<Usuario, "id"> & { id?: number; senha: string };

const EMAIL = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

export default function UsuariosPage() {
  const { sessao } = useAuth();
  const usuarios = useDados<Usuario[]>("/api/usuarios");
  const avisar = useToast();
  const [editando, setEditando] = useState<Edicao | null>(null);
  const [excluindo, setExcluindo] = useState<Usuario | null>(null);

  return (
    <section className="pagina">
      <div className="pagina-topo">
        <h1>Usuários</h1>
        <button
          type="button"
          className="btn btn-primary btn-sm"
          onClick={() => setEditando({ nome: "", email: "", senha: "", perfil: "Professor", ativo: true })}
        >
          <i className="bi bi-person-plus me-2" aria-hidden="true" />
          Novo usuário
        </button>
      </div>

      {usuarios.erro ? (
        <Alerta erro={usuarios.erro} />
      ) : !usuarios.dados ? (
        <Carregando />
      ) : usuarios.dados.length === 0 ? (
        <Vazio>Nenhum usuário cadastrado.</Vazio>
      ) : (
        <table className="table tabela">
          <thead>
            <tr>
              <th>Nome</th>
              <th>Email</th>
              <th>Perfil</th>
              <th>Situação</th>
              <th className="text-end">Ações</th>
            </tr>
          </thead>
          <tbody>
            {usuarios.dados.map((u) => (
              <tr key={u.id} className={u.ativo ? "" : "inativa"}>
                <td data-label="Nome" className="fw-semibold">
                  {u.nome}
                  {u.id === sessao?.id && <span className="text-body-secondary fw-normal"> (você)</span>}
                </td>
                <td data-label="Email" className="mono text-break">
                  {u.email}
                </td>
                <td data-label="Perfil">{u.perfil}</td>
                <td data-label="Situação">{u.ativo ? "Ativo" : "Inativo"}</td>
                <td data-label="Ações" className="text-end text-nowrap">
                  <button type="button" className="btn btn-outline-dark btn-sm me-2" onClick={() => setEditando({ ...u, senha: "" })}>
                    <i className="bi bi-pencil me-1" aria-hidden="true" />
                    Editar
                  </button>
                  <button
                    type="button"
                    className="btn btn-outline-danger btn-sm"
                    disabled={u.id === sessao?.id}
                    title={u.id === sessao?.id ? "Você não pode excluir a si mesmo." : undefined}
                    onClick={() => setExcluindo(u)}
                  >
                    <i className="bi bi-trash3 me-1" aria-hidden="true" />
                    Excluir
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}

      <Modal aberto={editando !== null} titulo={editando?.id ? "Editar usuário" : "Novo usuário"} onFechar={() => setEditando(null)}>
        {editando && (
          <FormUsuario
            inicial={editando}
            onFechar={() => setEditando(null)}
            onSalvo={() => {
              avisar(editando.id ? "Usuário atualizado" : "Usuário criado");
              usuarios.recarregar();
            }}
          />
        )}
      </Modal>

      <Confirmar
        aberto={excluindo !== null}
        titulo="Excluir usuário"
        rotulo="Excluir"
        mensagem={excluindo && <>Excluir <b>{excluindo.nome}</b> ({excluindo.email})? Para só bloquear o acesso, desative a conta.</>}
        onConfirmar={async () => {
          await api(`/api/usuarios/${excluindo!.id}`, { method: "DELETE" });
          avisar("Usuário excluído");
          usuarios.recarregar();
        }}
        onFechar={() => setExcluindo(null)}
      />
    </section>
  );
}

function FormUsuario({ inicial, onFechar, onSalvo }: { inicial: Edicao; onFechar: () => void; onSalvo: () => void }) {
  const { enviando, erro, enviar } = useEnvio();
  const [f, setF] = useState(inicial);
  const mudar = (campo: Partial<Edicao>) => setF((atual) => ({ ...atual, ...campo }));
  const editando = inicial.id !== undefined;
  // Na edição a senha é opcional e vai como novaSenha.
  const campoSenha = editando ? "novaSenha" : "senha";

  async function salvar(e: FormEvent) {
    e.preventDefault();
    const nome = f.nome.trim();
    const email = f.email.trim();
    const ok = await enviar(
      async () => {
        if (editando)
          await api(`/api/usuarios/${inicial.id}`, {
            method: "PUT",
            body: { nome, email, perfil: f.perfil, ativo: f.ativo, novaSenha: f.senha || null },
          });
        else await api("/api/usuarios", { method: "POST", body: { nome, email, senha: f.senha, perfil: f.perfil } });
      },
      {
        nome: (nome.length < 3 || nome.length > 120) && "O nome deve ter entre 3 e 120 caracteres.",
        email: (!email && "Informe o email.") || (!EMAIL.test(email) && "Email inválido."),
        [campoSenha]:
          (!editando && !f.senha && "Informe a senha.") || (f.senha && f.senha.length < 8 && "A senha deve ter pelo menos 8 caracteres."),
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
        <Campo id="u-nome" rotulo="Nome" erro={erro?.campo("nome")}>
          <input
            id="u-nome"
            className={`form-control${invalido(erro?.campo("nome"))}`}
            value={f.nome}
            maxLength={120}
            onChange={(e) => mudar({ nome: e.target.value })}
            autoFocus
            required
          />
        </Campo>
        <Campo id="u-email" rotulo="Email" erro={erro?.campo("email")}>
          <input
            id="u-email"
            type="email"
            autoComplete="off"
            className={`form-control${invalido(erro?.campo("email"))}`}
            value={f.email}
            maxLength={160}
            onChange={(e) => mudar({ email: e.target.value })}
            required
          />
        </Campo>
        <Campo id="u-senha" rotulo={editando ? "Nova senha (opcional)" : "Senha"} erro={erro?.campo(campoSenha)}>
          <input
            id="u-senha"
            type="password"
            autoComplete="new-password"
            className={`form-control${invalido(erro?.campo(campoSenha))}`}
            value={f.senha}
            onChange={(e) => mudar({ senha: e.target.value })}
            placeholder={editando ? "Deixe em branco para manter a atual" : "Mínimo de 8 caracteres"}
          />
        </Campo>
        <Campo id="u-perfil" rotulo="Perfil" erro={erro?.campo("perfil")}>
          <select
            id="u-perfil"
            className={`form-select${invalido(erro?.campo("perfil"))}`}
            value={f.perfil}
            onChange={(e) => mudar({ perfil: e.target.value as Perfil })}
          >
            <option value="Professor">Professor</option>
            <option value="Admin">Admin</option>
          </select>
        </Campo>
        {editando && (
          <div className="form-check form-switch">
            <input
              id="u-ativo"
              className="form-check-input"
              type="checkbox"
              role="switch"
              checked={f.ativo}
              onChange={(e) => mudar({ ativo: e.target.checked })}
            />
            <label className="form-check-label" htmlFor="u-ativo">
              Conta ativa (inativa não consegue entrar)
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
