"use client";

import type { ReactNode } from "react";
import type { ApiError } from "@/lib/api";

export const Spinner = () => <span className="spinner-border spinner-border-sm me-2" aria-hidden="true" />;

export const invalido = (erro?: string) => (erro ? " is-invalid" : "");

/** Rótulo + controle + mensagem do campo (vinda da API ou da validação local). */
export function Campo({ id, rotulo, erro, children }: { id: string; rotulo: string; erro?: string; children: ReactNode }) {
  return (
    <div className="mb-3">
      <label htmlFor={id} className="form-label">
        {rotulo}
      </label>
      {children}
      {erro && <div className="invalid-feedback d-block">{erro}</div>}
    </div>
  );
}

export function Alerta({ erro, children }: { erro: Pick<ApiError, "title">; children?: ReactNode }) {
  return (
    <div className="alert alert-danger d-flex align-items-start gap-2" role="alert">
      <i className="bi bi-exclamation-octagon" aria-hidden="true" />
      <div className="flex-grow-1">
        {erro.title}
        {children}
      </div>
    </div>
  );
}

export function Carregando({ texto = "Carregando…" }: { texto?: string }) {
  return (
    <p className="estado" role="status">
      <Spinner />
      {texto}
    </p>
  );
}

export function Vazio({ children }: { children: ReactNode }) {
  return <div className="estado estado-vazio">{children}</div>;
}
