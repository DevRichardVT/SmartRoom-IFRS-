"use client";

import { createContext, useContext, useSyncExternalStore, type ReactNode } from "react";
import { api } from "./api";
import { assinarSessao, lerSessao, limparSessao, salvarSessao, type Sessao } from "./sessao";
import type { LoginResponse } from "./types";

interface Auth {
  sessao: Sessao | null;
  /** false durante a renderização no servidor e a hidratação: ainda não lemos o localStorage. */
  pronto: boolean;
  login: (email: string, senha: string) => Promise<void>;
  logout: () => void;
}

const AuthContext = createContext<Auth | null>(null);

const nada = () => () => {};

export function AuthProvider({ children }: { children: ReactNode }) {
  const sessao = useSyncExternalStore(assinarSessao, lerSessao, () => null);
  const pronto = useSyncExternalStore(nada, () => true, () => false);

  async function login(email: string, senha: string) {
    salvarSessao(await api<LoginResponse>("/api/auth/login", { method: "POST", body: { email, senha } }));
  }

  return (
    <AuthContext.Provider value={{ sessao, pronto, login, logout: limparSessao }}>{children}</AuthContext.Provider>
  );
}

export function useAuth(): Auth {
  const auth = useContext(AuthContext);
  if (!auth) throw new Error("useAuth fora do AuthProvider");
  return auth;
}
