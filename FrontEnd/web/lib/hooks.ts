"use client";

import { useEffect, useState, useSyncExternalStore } from "react";
import { api, ApiError, type ErrosCampo } from "./api";
import { hojeBrasil } from "./datas";

const semAssinatura = () => () => {};

/** Data de hoje em Brasília; null no servidor/hidratação (a página é pré-renderizada no build). */
export const useHoje = () => useSyncExternalStore(semAssinatura, hojeBrasil, () => null);

const comoApiError = (e: unknown) => (e instanceof ApiError ? e : new ApiError(0, "Erro inesperado."));

/** GET na API. caminho null = ainda não buscar. Mantém os dados anteriores enquanto recarrega. */
export function useDados<T>(caminho: string | null) {
  const [versao, setVersao] = useState(0);
  const [estado, setEstado] = useState<{ chave: string; dados?: T; erro?: ApiError; em?: Date }>();
  const chave = `${caminho}#${versao}`;

  useEffect(() => {
    if (!caminho) return;
    let vivo = true;
    api<T>(caminho).then(
      (dados) => vivo && setEstado({ chave, dados, em: new Date() }),
      (erro) => vivo && setEstado({ chave, erro: comoApiError(erro) }),
    );
    return () => {
      vivo = false;
    };
  }, [caminho, chave]);

  return {
    dados: estado?.dados,
    erro: estado?.chave === chave ? estado.erro : undefined,
    carregando: caminho !== null && estado?.chave !== chave,
    /** Momento da última resposta; serve de "agora" para decidir o que já passou. */
    atualizadoEm: estado?.em,
    recarregar: () => setVersao((v) => v + 1),
  };
}

/** Envio de formulário/ação: estado de carregamento e erro (da API ou da validação local). */
export function useEnvio() {
  const [enviando, setEnviando] = useState(false);
  const [erro, setErro] = useState<ApiError | null>(null);

  async function enviar(acao: () => Promise<void>, errosLocais: Record<string, string | false | undefined> = {}) {
    const erros: ErrosCampo = {};
    for (const [campo, msg] of Object.entries(errosLocais)) if (msg) erros[campo] = [msg];
    if (Object.keys(erros).length) {
      setErro(new ApiError(400, "Verifique os campos destacados.", erros));
      return false;
    }

    setEnviando(true);
    setErro(null);
    try {
      await acao();
      return true;
    } catch (e) {
      setErro(comoApiError(e));
      return false;
    } finally {
      setEnviando(false);
    }
  }

  return { enviando, erro, enviar, limpar: () => setErro(null) };
}
