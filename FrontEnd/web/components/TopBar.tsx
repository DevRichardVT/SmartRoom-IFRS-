"use client";

import Link from "next/link";
import { usePathname, useRouter } from "next/navigation";
import { useState } from "react";
import { useAuth } from "@/lib/auth";
import { useToast } from "./Toasts";

const ADMIN = [
  { href: "/admin/salas", rotulo: "Salas" },
  { href: "/admin/blocos", rotulo: "Blocos" },
  { href: "/admin/usuarios", rotulo: "Usuários" },
];

export function TopBar() {
  const { sessao, logout } = useAuth();
  const caminho = usePathname();
  const router = useRouter();
  const avisar = useToast();
  const [menuAberto, setMenuAberto] = useState(false);
  const [adminAberto, setAdminAberto] = useState(false);

  const fechar = () => {
    setMenuAberto(false);
    setAdminAberto(false);
  };
  const ativo = (href: string) => (caminho === href ? " active" : "");

  return (
    <header className="navbar navbar-expand-md barra" data-bs-theme="dark">
      <div className="container-fluid px-md-4">
        <Link href="/" className="navbar-brand marca" onClick={fechar}>
          SmartRoom <span>IFRS</span>
        </Link>
        <button
          className="navbar-toggler"
          type="button"
          aria-controls="menu-principal"
          aria-expanded={menuAberto}
          aria-label={menuAberto ? "Fechar menu" : "Abrir menu"}
          onClick={() => setMenuAberto((v) => !v)}
        >
          <i className={`bi ${menuAberto ? "bi-x-lg" : "bi-list"}`} aria-hidden="true" />
        </button>

        <nav id="menu-principal" className={`collapse navbar-collapse${menuAberto ? " show" : ""}`} aria-label="Principal">
          <ul className="navbar-nav me-auto">
            <li className="nav-item">
              <Link href="/" className={`nav-link${ativo("/")}`} onClick={fechar}>
                Ocupação
              </Link>
            </li>
            {sessao && (
              <li className="nav-item">
                <Link href="/minhas-reservas" className={`nav-link${ativo("/minhas-reservas")}`} onClick={fechar}>
                  Minhas reservas
                </Link>
              </li>
            )}
            {sessao?.perfil === "Admin" && (
              <li
                className="nav-item dropdown"
                onBlur={(e) => {
                  if (!e.currentTarget.contains(e.relatedTarget)) setAdminAberto(false);
                }}
                onKeyDown={(e) => e.key === "Escape" && setAdminAberto(false)}
              >
                <button
                  type="button"
                  className={`nav-link dropdown-toggle${caminho.startsWith("/admin") ? " active" : ""}`}
                  aria-expanded={adminAberto}
                  onClick={() => setAdminAberto((v) => !v)}
                >
                  Admin
                </button>
                <ul className={`dropdown-menu${adminAberto ? " show" : ""}`}>
                  {ADMIN.map((item) => (
                    <li key={item.href}>
                      <Link href={item.href} className={`dropdown-item${ativo(item.href)}`} onClick={fechar}>
                        {item.rotulo}
                      </Link>
                    </li>
                  ))}
                </ul>
              </li>
            )}
          </ul>

          <div className="usuario">
            {sessao ? (
              <>
                <span className="usuario-nome">{sessao.nome}</span>
                <button
                  type="button"
                  className="btn btn-link usuario-acao"
                  onClick={() => {
                    fechar();
                    logout();
                    avisar("Você saiu da sua conta.");
                    router.push("/");
                  }}
                >
                  Sair
                </button>
              </>
            ) : (
              <Link href={caminho === "/login" ? "/login" : `/login?next=${encodeURIComponent(caminho)}`} className="usuario-acao" onClick={fechar}>
                Entrar
              </Link>
            )}
          </div>
        </nav>
      </div>
    </header>
  );
}
