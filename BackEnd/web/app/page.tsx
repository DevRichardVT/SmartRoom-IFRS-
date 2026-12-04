"use client";

import Link from "next/link";
import { useRouter } from "next/navigation";
import { useState } from "react";
import { GradeOcupacao } from "@/components/GradeOcupacao";
import { Modal } from "@/components/Modal";
import { ReservaForm, type ReservaInicial } from "@/components/ReservaForm";
import { SalaRotulo } from "@/components/SalaRotulo";
import { Alerta, Carregando, Spinner, Vazio } from "@/components/ui";
import { API_URL } from "@/lib/api";
import { useAuth } from "@/lib/auth";
import { addDias, dataCurta, dataDe, DIAS, diaDaSemana, faixaHoras, horaDe, rotuloSemana, segundaPadrao } from "@/lib/datas";
import { useDados, useHoje } from "@/lib/hooks";
import { LISTA_TIPOS, TIPOS_SALA, type Bloco, type Reserva, type Sala, type TipoSala } from "@/lib/types";

export default function OcupacaoPage() {
  const { sessao } = useAuth();
  const router = useRouter();
  const hoje = useHoje();

  const [semanas, setSemanas] = useState(0);
  const [blocoId, setBlocoId] = useState<number | null>(null);
  const [tipo, setTipo] = useState<TipoSala | "">("");
  const [diaEscolhido, setDiaEscolhido] = useState<number | null>(null);
  const [formulario, setFormulario] = useState<ReservaInicial | null>(null);
  const [detalhe, setDetalhe] = useState<{ sala: Sala; reservas: Reserva[] } | null>(null);

  const segunda = hoje ? addDias(segundaPadrao(hoje), semanas * 7) : null;
  const dias = segunda ? [0, 1, 2, 3, 4].map((i) => addDias(segunda, i)) : [];
  const diaCelular = diaEscolhido ?? Math.max(0, dias.indexOf(hoje ?? ""));

  const blocos = useDados<Bloco[]>("/api/blocos");
  const bloco = blocos.dados?.find((b) => b.id === blocoId) ?? blocos.dados?.[0];
  const salas = useDados<Sala[]>(bloco ? `/api/salas?blocoId=${bloco.id}${tipo ? `&tipo=${tipo}` : ""}` : null);
  const reservas = useDados<Reserva[]>(segunda ? `/api/reservas?de=${segunda}&ate=${addDias(segunda, 4)}` : null);

  const erro = blocos.erro ?? salas.erro ?? reservas.erro;
  const recarregar = () => {
    blocos.recarregar();
    salas.recarregar();
    reservas.recarregar();
  };
  const agora = reservas.atualizadoEm?.getTime() ?? 0;
  const totalSalas = blocos.dados?.reduce((soma, b) => soma + b.quantidadeSalas, 0) ?? 0;

  function reservarLivre(sala: Sala, data: string, inicio: number, turno: { fim: string }) {
    if (!sessao) return router.push("/login?next=/");
    setFormulario({ salaId: sala.id, data, inicio: horaDe(inicio), fim: turno.fim });
  }

  function novaReserva() {
    const data = hoje && dias.includes(hoje) ? hoje : (segunda ?? "");
    setFormulario({ data, inicio: "", fim: "" });
  }

  return (
    <>
      <div className="ferramentas">
        <h1>Ocupação das salas</h1>

        <div className="semana" role="group" aria-label="Semana">
          <button type="button" aria-label="Semana anterior" onClick={() => setSemanas((s) => s - 1)}>
            <i className="bi bi-chevron-left" aria-hidden="true" />
          </button>
          <span className="semana-rotulo" aria-live="polite">
            {segunda ? rotuloSemana(segunda) : "—"}
          </span>
          <button type="button" aria-label="Próxima semana" onClick={() => setSemanas((s) => s + 1)}>
            <i className="bi bi-chevron-right" aria-hidden="true" />
          </button>
        </div>
        {semanas !== 0 && (
          <button type="button" className="btn btn-link btn-sm px-0" onClick={() => setSemanas(0)}>
            Voltar para esta semana
          </button>
        )}

        <label className="filtro">
          <span>Bloco</span>
          <select
            className="form-select form-select-sm"
            value={bloco?.id ?? ""}
            onChange={(e) => setBlocoId(Number(e.target.value))}
            disabled={!blocos.dados?.length}
          >
            {blocos.dados?.map((b) => (
              <option key={b.id} value={b.id}>
                {b.nome}
              </option>
            ))}
          </select>
        </label>
        <label className="filtro">
          <span>Tipo</span>
          <select className="form-select form-select-sm" value={tipo} onChange={(e) => setTipo(e.target.value as TipoSala | "")}>
            <option value="">Todos</option>
            {LISTA_TIPOS.map((t) => (
              <option key={t} value={t}>
                {TIPOS_SALA[t].rotulo}
              </option>
            ))}
          </select>
        </label>

        {sessao ? (
          <button type="button" className="btn btn-primary btn-sm" onClick={novaReserva} disabled={!segunda}>
            <i className="bi bi-plus-lg me-2" aria-hidden="true" />
            Nova reserva
          </button>
        ) : (
          <Link href="/login?next=/" className="btn btn-primary btn-sm">
            <i className="bi bi-box-arrow-in-right me-2" aria-hidden="true" />
            Entrar para reservar
          </Link>
        )}

        <ul className="legenda" aria-label="Legenda">
          <li>
            <span className="amostra livre" />
            Livre
          </li>
          <li>
            <span className="amostra ocupada" />
            Ocupado
          </li>
          {sessao && (
            <li>
              <span className="amostra minha" />
              Suas reservas
            </li>
          )}
          <li className="legenda-sep" aria-hidden="true" />
          {LISTA_TIPOS.map((t) => (
            <li key={t}>
              <span className="amostra-faixa" style={{ background: TIPOS_SALA[t].cor }} />
              {TIPOS_SALA[t].rotulo}
            </li>
          ))}
        </ul>
      </div>

      <div className="dias-celular" role="group" aria-label="Dia">
        {dias.map((data, i) => (
          <button
            key={data}
            type="button"
            className={i === diaCelular ? "ativo" : ""}
            aria-pressed={i === diaCelular}
            onClick={() => setDiaEscolhido(i)}
          >
            {DIAS[diaDaSemana(data)]}
            <span className="mono">{data.slice(8, 10)}</span>
          </button>
        ))}
      </div>

      <div className="conteudo-grade">
        {erro ? (
          <Alerta
            erro={
              erro.status === 0
                ? { ...erro, title: `Não foi possível carregar a ocupação. Verifique se a API está rodando em ${API_URL}.` }
                : erro
            }
          >
            <div className="mt-2">
              <button type="button" className="btn btn-sm btn-outline-danger" onClick={recarregar}>
                <i className="bi bi-arrow-clockwise me-2" aria-hidden="true" />
                Tentar novamente
              </button>
            </div>
          </Alerta>
        ) : blocos.dados?.length === 0 ? (
          <Vazio>Nenhum bloco cadastrado ainda.</Vazio>
        ) : !salas.dados || !reservas.dados || !hoje ? (
          <Carregando texto="Carregando a ocupação…" />
        ) : salas.dados.length === 0 ? (
          <Vazio>
            Nenhuma sala {tipo ? `do tipo ${TIPOS_SALA[tipo].rotulo} ` : ""}no {bloco?.nome}.
            {tipo && (
              <button type="button" className="btn btn-link btn-sm" onClick={() => setTipo("")}>
                Mostrar todos os tipos
              </button>
            )}
          </Vazio>
        ) : (
          <div className="grade-rolagem" tabIndex={0} role="region" aria-label="Ocupação da semana por sala e turno">
            <GradeOcupacao
              salas={salas.dados}
              dias={dias}
              reservas={reservas.dados}
              agora={agora}
              hoje={hoje}
              diaCelular={diaCelular}
              meuId={sessao?.id}
              onLivre={reservarLivre}
              onOcupado={(sala, lista) => setDetalhe({ sala, reservas: lista })}
            />
          </div>
        )}

        <p className="status">
          <span>
            {totalSalas} salas · {blocos.dados?.length ?? 0} blocos
            {bloco && salas.dados && ` · mostrando ${bloco.nome} (${salas.dados.length} de ${bloco.quantidadeSalas})`}
          </span>
          <span className="status-hora">
            {salas.carregando || reservas.carregando ? (
              <>
                <Spinner />
                Atualizando…
              </>
            ) : (
              reservas.atualizadoEm && `Atualizado às ${horaDe(reservas.atualizadoEm)}`
            )}
          </span>
        </p>
      </div>

      <Modal
        aberto={detalhe !== null}
        titulo={detalhe ? `${detalhe.sala.nome} · ${dataCurta(dataDe(detalhe.reservas[0].inicio))}` : ""}
        onFechar={() => setDetalhe(null)}
      >
        {detalhe && (
          <div className="modal-body">
            <SalaRotulo sala={detalhe.sala} />
            <ul className="lista-detalhe">
              {detalhe.reservas.map((r) => {
                const editavel = (r.usuarioId === sessao?.id || sessao?.perfil === "Admin") && Date.parse(r.inicio) > agora;
                return (
                  <li key={r.id} className={r.usuarioId === sessao?.id ? "minha" : ""}>
                    <strong>{r.finalidade}</strong>
                    <span>{r.professor}</span>
                    <span className="mono">{faixaHoras(r.inicio, r.fim)}</span>
                    {editavel && (
                      <button
                        type="button"
                        className="btn btn-outline-dark btn-sm mt-2"
                        onClick={() => {
                          setDetalhe(null);
                          setFormulario({
                            id: r.id,
                            salaId: r.salaId,
                            data: dataDe(r.inicio),
                            inicio: horaDe(r.inicio),
                            fim: horaDe(r.fim),
                            finalidade: r.finalidade,
                          });
                        }}
                      >
                        <i className="bi bi-pencil me-2" aria-hidden="true" />
                        Editar reserva
                      </button>
                    )}
                  </li>
                );
              })}
            </ul>
          </div>
        )}
      </Modal>

      <ReservaForm reserva={formulario} onFechar={() => setFormulario(null)} onSalvo={reservas.recarregar} />
    </>
  );
}
