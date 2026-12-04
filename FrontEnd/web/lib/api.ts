import { limparSessao, lerToken } from "./sessao";

export const API_URL = process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:5026";

export type ErrosCampo = Record<string, string[]>;

// Erro padronizado a partir do ProblemDetails da API (status 0 = API inacessível).
export class ApiError extends Error {
  constructor(
    public status: number,
    public title: string,
    public errors: ErrosCampo = {},
  ) {
    super(title);
  }

  campo(nome: string): string | undefined {
    return this.errors[nome]?.[0];
  }
}

const TITULO_PADRAO: Record<number, string> = {
  400: "Dados inválidos.",
  401: "Sua sessão expirou. Entre novamente.",
  403: "Você não tem permissão para esta ação.",
  404: "Registro não encontrado.",
  409: "Conflito com outro registro.",
};

export async function api<T>(caminho: string, opcoes: { method?: string; body?: unknown } = {}): Promise<T> {
  const token = lerToken();
  const headers: Record<string, string> = { Accept: "application/json" };
  if (opcoes.body !== undefined) headers["Content-Type"] = "application/json";
  if (token) headers.Authorization = `Bearer ${token}`;

  let resposta: Response;
  try {
    resposta = await fetch(API_URL + caminho, {
      method: opcoes.method ?? "GET",
      headers,
      body: opcoes.body === undefined ? undefined : JSON.stringify(opcoes.body),
    });
  } catch {
    throw new ApiError(0, `Não foi possível conectar à API em ${API_URL}.`);
  }

  if (resposta.ok) {
    return (resposta.status === 204 ? undefined : await resposta.json()) as T;
  }

  if (resposta.status === 401 && token) limparSessao();

  const problema = await resposta.json().catch(() => null);
  // Erros de binding do ASP.NET vêm com título em inglês; os das regras já vêm em português.
  const titulo = problema?.title?.startsWith("One or more") ? null : problema?.title;
  throw new ApiError(
    resposta.status,
    titulo ?? TITULO_PADRAO[resposta.status] ?? "Erro inesperado na API.",
    problema?.errors ?? {},
  );
}
