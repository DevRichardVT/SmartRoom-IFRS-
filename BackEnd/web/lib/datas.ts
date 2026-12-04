// Datas sempre no horário de Brasília. Datas "puras" circulam como texto yyyy-MM-dd.

const FUSO = "America/Sao_Paulo";
// Brasil sem horário de verão desde 2019: offset fixo.
const OFFSET = "-03:00";

export const DIAS = ["Dom", "Seg", "Ter", "Qua", "Qui", "Sex", "Sáb"];
const MESES = ["jan", "fev", "mar", "abr", "mai", "jun", "jul", "ago", "set", "out", "nov", "dez"];

export const TURNOS = [
  { nome: "Manhã", inicio: "07:00", fim: "12:00" },
  { nome: "Tarde", inicio: "12:00", fim: "18:00" },
  { nome: "Noite", inicio: "18:00", fim: "23:00" },
] as const;

const fmtData = new Intl.DateTimeFormat("en-CA", { timeZone: FUSO, year: "numeric", month: "2-digit", day: "2-digit" });
const fmtHora = new Intl.DateTimeFormat("pt-BR", { timeZone: FUSO, hour: "2-digit", minute: "2-digit", hourCycle: "h23" });

/** Data (yyyy-MM-dd) de um instante, em Brasília. */
export const dataDe = (instante: string | number | Date) => fmtData.format(new Date(instante));
/** Hora (HH:mm) de um instante, em Brasília. */
export const horaDe = (instante: string | number | Date) => fmtHora.format(new Date(instante));
export const hojeBrasil = () => dataDe(new Date());

/** Monta o ISO com offset de Brasília que a API espera. */
export const isoBrasil = (data: string, hora: string) => `${data}T${hora}:00${OFFSET}`;
export const instante = (data: string, hora: string) => new Date(isoBrasil(data, hora)).getTime();

const utc = (data: string) => new Date(`${data}T12:00:00Z`);

export function addDias(data: string, dias: number): string {
  const d = utc(data);
  d.setUTCDate(d.getUTCDate() + dias);
  return d.toISOString().slice(0, 10);
}

export const diaDaSemana = (data: string) => utc(data).getUTCDay();

/** Segunda da semana atual; no fim de semana, a segunda seguinte. */
export function segundaPadrao(hoje: string): string {
  const dia = diaDaSemana(hoje);
  return addDias(hoje, dia === 0 ? 1 : dia === 6 ? 2 : 1 - dia);
}

const partes = (data: string) => ({ dia: data.slice(8, 10), mes: MESES[Number(data.slice(5, 7)) - 1], ano: data.slice(0, 4) });

/** "07–11 dez 2026" (ou "29 dez–02 jan 2027" na virada). */
export function rotuloSemana(segunda: string): string {
  const a = partes(segunda);
  const b = partes(addDias(segunda, 4));
  if (a.mes === b.mes) return `${a.dia}–${b.dia} ${b.mes} ${b.ano}`;
  return `${a.dia} ${a.mes}–${b.dia} ${b.mes} ${b.ano}`;
}

/** "Seg 07 dez" */
export function dataCurta(data: string): string {
  const p = partes(data);
  return `${DIAS[diaDaSemana(data)]} ${p.dia} ${p.mes}`;
}

export const faixaHoras = (inicio: string | number, fim: string | number) => `${horaDe(inicio)}–${horaDe(fim)}`;
