"use client";

import { useRouter } from "next/navigation";
import { useState, type FormEvent } from "react";
import { useToast } from "@/components/Toasts";
import { Alerta, Campo, invalido, Spinner } from "@/components/ui";
import { useAuth } from "@/lib/auth";
import { useEnvio } from "@/lib/hooks";

// Só aceita caminhos internos, para o "next" não virar redirecionamento aberto.
function destino(): string {
  const next = new URLSearchParams(window.location.search).get("next");
  return next?.startsWith("/") && !next.startsWith("//") ? next : "/";
}

export default function LoginPage() {
  const { login } = useAuth();
  const router = useRouter();
  const avisar = useToast();
  const { enviando, erro, enviar } = useEnvio();
  const [email, setEmail] = useState("");
  const [senha, setSenha] = useState("");

  async function entrar(e: FormEvent) {
    e.preventDefault();
    const ok = await enviar(() => login(email.trim(), senha), {
      email: !email.trim() && "Informe o email.",
      senha: !senha && "Informe a senha.",
    });
    if (ok) {
      avisar("Você entrou no SmartRoom.");
      router.replace(destino());
    }
  }

  return (
    <section className="login">
      <h1>Entrar</h1>
      <p className="login-texto">Professores e administração entram para reservar salas. A ocupação é pública.</p>
      <form onSubmit={entrar} noValidate>
        {erro && <Alerta erro={erro} />}
        <Campo id="email" rotulo="Email" erro={erro?.campo("email")}>
          <input
            id="email"
            type="email"
            autoComplete="username"
            className={`form-control${invalido(erro?.campo("email"))}`}
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            required
          />
        </Campo>
        <Campo id="senha" rotulo="Senha" erro={erro?.campo("senha")}>
          <input
            id="senha"
            type="password"
            autoComplete="current-password"
            className={`form-control${invalido(erro?.campo("senha"))}`}
            value={senha}
            onChange={(e) => setSenha(e.target.value)}
            required
          />
        </Campo>
        <button type="submit" className="btn btn-primary w-100" disabled={enviando}>
          {enviando && <Spinner />}
          Entrar
        </button>
      </form>
    </section>
  );
}
