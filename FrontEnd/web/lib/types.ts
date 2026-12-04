// Contratos da API (JSON camelCase, enums como string).

export type TipoSala = "SalaAula" | "LabInformatica" | "LabQuimica" | "Auditorio";
export type Perfil = "Admin" | "Professor";

export const TIPOS_SALA: Record<TipoSala, { rotulo: string; cor: string }> = {
  SalaAula: { rotulo: "Sala de aula", cor: "#3E5C76" },
  LabInformatica: { rotulo: "Lab Informática", cor: "#2F7D74" },
  LabQuimica: { rotulo: "Lab Química", cor: "#B7832F" },
  Auditorio: { rotulo: "Auditório", cor: "#7A4A6B" },
};

export const LISTA_TIPOS = Object.keys(TIPOS_SALA) as TipoSala[];

export interface LoginResponse {
  token: string;
  nome: string;
  perfil: Perfil;
  expiraEm: string;
}

export interface Bloco {
  id: number;
  nome: string;
  quantidadeSalas: number;
}

export interface Sala {
  id: number;
  blocoId: number;
  bloco: string;
  nome: string;
  tipo: TipoSala;
  capacidade: number;
  ativa: boolean;
}

export interface Reserva {
  id: number;
  salaId: number;
  sala: string;
  bloco: string;
  usuarioId: number;
  professor: string;
  inicio: string; // ISO com -03:00
  fim: string;
  finalidade: string;
}

export interface Usuario {
  id: number;
  nome: string;
  email: string;
  perfil: Perfil;
  ativo: boolean;
}

export interface Criado {
  id: number;
}
