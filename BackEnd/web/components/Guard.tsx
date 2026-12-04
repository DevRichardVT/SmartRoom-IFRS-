"use client";

import Link from "next/link";
import { usePathname, useRouter } from "next/navigation";
import { useEffect, useRef, type ReactNode } from "react";
import { useAuth } from "@/lib/auth";
import type { Perfil } from "@/lib/types";
import { Carregando } from "./ui";

/** Rota autorizada: sem sessão vai para o login (voltando depois); perfil errado vê "Acesso restrito". */
export function Guard({ perfil, children }: { perfil?: Perfil; children: ReactNode }) {
  const { sessao, pronto } = useAuth();
  const router = useRouter();
  const caminho = usePathname();
  const tinhaSessao = useRef(false);

  useEffect(() => {
    if (sessao) tinhaSessao.current = true;
    // Quem acabou de sair vai para a ocupação; quem nunca entrou vai para o login.
    else if (pronto) router.replace(tinhaSessao.current ? "/" : `/login?next=${encodeURIComponent(caminho)}`);
  }, [pronto, sessao, caminho, router]);

  if (!pronto || !sessao) return <Carregando texto="Verificando acesso…" />;

  if (perfil && sessao.perfil !== perfil)
    return (
      <section className="restrito">
        <h1>Acesso restrito</h1>
        <p>Esta área é só para o perfil {perfil}. Você entrou como {sessao.perfil}.</p>
        <Link href="/" className="btn btn-primary">
          Ver a ocupação das salas
        </Link>
      </section>
    );

  return children;
}
