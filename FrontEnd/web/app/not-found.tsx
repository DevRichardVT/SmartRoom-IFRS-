import Link from "next/link";

export default function NaoEncontrada() {
  return (
    <section className="restrito">
      <h1>Página não encontrada</h1>
      <p>O endereço não existe ou foi movido.</p>
      <Link href="/" className="btn btn-primary">
        Ver a ocupação das salas
      </Link>
    </section>
  );
}
