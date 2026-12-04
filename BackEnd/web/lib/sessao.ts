import type { LoginResponse, Perfil } from "./types";

// Sessão no localStorage, exposta como "external store" para o React (useSyncExternalStore).

export interface Sessao {
  id: number;
  token: string;
  nome: string;
  perfil: Perfil;
  expiraEm: string;
}

const CHAVE = "smartroom.sessao";
const ouvintes = new Set<() => void>();
let cacheBruto: string | null = null;
let cache: Sessao | null = null;

function avisar() {
  ouvintes.forEach((f) => f());
}

export function assinarSessao(ouvinte: () => void) {
  ouvintes.add(ouvinte);
  window.addEventListener("storage", ouvinte);
  return () => {
    ouvintes.delete(ouvinte);
    window.removeEventListener("storage", ouvinte);
  };
}

export function lerSessao(): Sessao | null {
  const bruto = localStorage.getItem(CHAVE);
  if (bruto !== cacheBruto) {
    cacheBruto = bruto;
    try {
      cache = bruto ? (JSON.parse(bruto) as Sessao) : null;
    } catch {
      cache = null;
    }
  }
  if (cache && Date.parse(cache.expiraEm) <= Date.now()) return null;
  return cache;
}

export function lerToken(): string | null {
  return typeof window === "undefined" ? null : (lerSessao()?.token ?? null);
}

// O login não devolve o id; ele está no claim "sub" do JWT.
export function idDoToken(token: string): number {
  const payload = token.split(".")[1].replace(/-/g, "+").replace(/_/g, "/");
  return Number(JSON.parse(atob(payload)).sub);
}

export function salvarSessao(login: LoginResponse) {
  const sessao: Sessao = { ...login, id: idDoToken(login.token) };
  localStorage.setItem(CHAVE, JSON.stringify(sessao));
  avisar();
}

export function limparSessao() {
  localStorage.removeItem(CHAVE);
  avisar();
}
