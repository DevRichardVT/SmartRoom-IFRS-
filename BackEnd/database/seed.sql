-- Carga inicial: 3 blocos x 17 salas = 51 salas (o Admin ajusta pela tela).
-- Bloco A: 1 Auditório + 16 salas de aula
-- Bloco B: 17 salas de aula
-- Bloco C: 6 Lab. Informática + 4 Lab. Química + 7 salas de aula

INSERT INTO blocos (nome) VALUES ('Bloco A'), ('Bloco B'), ('Bloco C');

INSERT INTO salas (bloco_id, nome, tipo, capacidade)
SELECT b.id,
       right(b.nome, 1) || lpad(n::text, 2, '0'),  -- A01..A17, B01.., C01..
       CASE
           WHEN b.nome = 'Bloco A' AND n = 1   THEN 'Auditorio'
           WHEN b.nome = 'Bloco C' AND n <= 6  THEN 'LabInformatica'
           WHEN b.nome = 'Bloco C' AND n <= 10 THEN 'LabQuimica'
           ELSE 'SalaAula'
       END,
       CASE
           WHEN b.nome = 'Bloco A' AND n = 1   THEN 150
           WHEN b.nome = 'Bloco C' AND n <= 10 THEN 25
           ELSE 40
       END
FROM blocos b
CROSS JOIN generate_series(1, 17) AS n;

-- O primeiro Admin NÃO fica aqui: a API cria na inicialização a partir de
-- user-secrets (Admin:Email / Admin:Senha) se não existir nenhum Admin.
