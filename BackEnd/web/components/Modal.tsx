"use client";

import { useEffect, useId, useRef, type ReactNode } from "react";
import { useEnvio } from "@/lib/hooks";
import { Alerta, Spinner } from "./ui";

/**
 * Janela modal sobre <dialog> nativo (prende o foco e fecha no Esc) com a marcação do Bootstrap.
 * O conteúdo só monta quando aberta, então cada abertura começa com estado limpo.
 */
export function Modal({
  aberto,
  titulo,
  onFechar,
  children,
}: {
  aberto: boolean;
  titulo: string;
  onFechar: () => void;
  children: ReactNode;
}) {
  const ref = useRef<HTMLDialogElement>(null);
  const idTitulo = useId();

  useEffect(() => {
    const dialogo = ref.current;
    if (!dialogo) return;
    if (aberto && !dialogo.open) dialogo.showModal();
    if (!aberto && dialogo.open) dialogo.close();
  }, [aberto]);

  return (
    <dialog
      ref={ref}
      className="janela"
      aria-labelledby={idTitulo}
      onCancel={(e) => {
        e.preventDefault();
        onFechar();
      }}
    >
      {aberto && (
        <div className="modal-content">
          <div className="modal-header">
            <h2 className="modal-title" id={idTitulo}>
              {titulo}
            </h2>
            <button type="button" className="btn-close" aria-label="Fechar" onClick={onFechar} />
          </div>
          {children}
        </div>
      )}
    </dialog>
  );
}

/** Confirmação antes de excluir/cancelar. Mostra o erro da API sem fechar. */
export function Confirmar({
  aberto,
  titulo,
  mensagem,
  rotulo,
  onConfirmar,
  onFechar,
}: {
  aberto: boolean;
  titulo: string;
  mensagem: ReactNode;
  rotulo: string;
  onConfirmar: () => Promise<void>;
  onFechar: () => void;
}) {
  return (
    <Modal aberto={aberto} titulo={titulo} onFechar={onFechar}>
      <CorpoConfirmar mensagem={mensagem} rotulo={rotulo} onConfirmar={onConfirmar} onFechar={onFechar} />
    </Modal>
  );
}

function CorpoConfirmar({
  mensagem,
  rotulo,
  onConfirmar,
  onFechar,
}: {
  mensagem: ReactNode;
  rotulo: string;
  onConfirmar: () => Promise<void>;
  onFechar: () => void;
}) {
  const { enviando, erro, enviar } = useEnvio();

  return (
    <>
      <div className="modal-body">
        <p className="mb-0">{mensagem}</p>
        {erro && (
          <div className="mt-3">
            <Alerta erro={erro} />
          </div>
        )}
      </div>
      <div className="modal-footer">
        <button type="button" className="btn btn-outline-dark" onClick={onFechar} disabled={enviando}>
          Voltar
        </button>
        <button
          type="button"
          className="btn btn-danger"
          disabled={enviando}
          onClick={async () => {
            if (await enviar(onConfirmar)) onFechar();
          }}
        >
          {enviando && <Spinner />}
          {rotulo}
        </button>
      </div>
    </>
  );
}
