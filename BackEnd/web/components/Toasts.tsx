"use client";

import { createContext, useCallback, useContext, useState, type ReactNode } from "react";

interface Toast {
  id: number;
  texto: string;
}

const ToastContext = createContext<(texto: string) => void>(() => {});

let proximoId = 1;

export function ToastProvider({ children }: { children: ReactNode }) {
  const [toasts, setToasts] = useState<Toast[]>([]);

  const fechar = (id: number) => setToasts((lista) => lista.filter((t) => t.id !== id));

  const avisar = useCallback((texto: string) => {
    const id = proximoId++;
    setToasts((lista) => [...lista, { id, texto }]);
    setTimeout(() => setToasts((lista) => lista.filter((t) => t.id !== id)), 4000);
  }, []);

  return (
    <ToastContext.Provider value={avisar}>
      {children}
      <div className="toast-container position-fixed bottom-0 end-0 p-3" aria-live="polite" aria-atomic="false">
        {toasts.map((t) => (
          <div key={t.id} className="toast show" role="status">
            <div className="d-flex align-items-center">
              <i className="bi bi-check2 ms-3" aria-hidden="true" />
              <div className="toast-body">{t.texto}</div>
              <button type="button" className="btn-close btn-close-white me-2 ms-auto" aria-label="Fechar" onClick={() => fechar(t.id)} />
            </div>
          </div>
        ))}
      </div>
    </ToastContext.Provider>
  );
}

export const useToast = () => useContext(ToastContext);
