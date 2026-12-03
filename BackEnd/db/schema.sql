-- SmartRoom IFRS - schema PostgreSQL 18
-- drawDB: Import from source > PostgreSQL, cole só até a linha "FIM DRAWDB".

CREATE TABLE usuarios (
    id          INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nome        VARCHAR(120) NOT NULL,
    email       VARCHAR(160) NOT NULL,  -- sempre minúsculo; unicidade no índice abaixo
    senha_hash  VARCHAR(100) NOT NULL,
    perfil      VARCHAR(20)  NOT NULL CHECK (perfil IN ('Admin', 'Professor')),
    ativo       BOOLEAN      NOT NULL DEFAULT TRUE,
    criado_em   TIMESTAMPTZ  NOT NULL DEFAULT now()
);

CREATE TABLE blocos (
    id    INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nome  VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE salas (
    id          INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    bloco_id    INTEGER     NOT NULL REFERENCES blocos (id) ON DELETE RESTRICT,
    nome        VARCHAR(50) NOT NULL,
    tipo        VARCHAR(20) NOT NULL CHECK (tipo IN ('SalaAula', 'LabInformatica', 'LabQuimica', 'Auditorio')),
    capacidade  INTEGER     NOT NULL CHECK (capacidade > 0),
    ativa       BOOLEAN     NOT NULL DEFAULT TRUE,
    UNIQUE (bloco_id, nome)
);

CREATE TABLE reservas (
    id          INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    sala_id     INTEGER      NOT NULL REFERENCES salas (id) ON DELETE RESTRICT,
    usuario_id  INTEGER      NOT NULL REFERENCES usuarios (id) ON DELETE RESTRICT,
    inicio      TIMESTAMPTZ  NOT NULL,
    fim         TIMESTAMPTZ  NOT NULL,
    finalidade  VARCHAR(200) NOT NULL,
    criado_em   TIMESTAMPTZ  NOT NULL DEFAULT now(),
    CHECK (fim > inicio)
);

-- FIM DRAWDB ------------------------------------------------------------

-- Impede duas reservas da mesma sala com horários sobrepostos, mesmo em requisições simultâneas.
-- '[)' = início incluso, fim excluso: 19:00-20:00 e 20:00-21:00 não conflitam.
CREATE EXTENSION IF NOT EXISTS btree_gist;

ALTER TABLE reservas
    ADD CONSTRAINT reservas_sem_conflito
    EXCLUDE USING gist (sala_id WITH =, tstzrange(inicio, fim, '[)') WITH &&);

CREATE INDEX ix_reservas_usuario ON reservas (usuario_id);
CREATE UNIQUE INDEX ux_usuarios_email ON usuarios (lower(email));
