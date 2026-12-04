---
version: 1
slug: "backend-web-app-page-tsx"
primary_target: "BackEnd/web/app/page.tsx"
related_targets: ["BackEnd/web/app"]
---

Mode: operate

## Direction contract

THESIS: A sala é um frasco catalogado. A grade semanal sala×turno é a tela; cada linha abre com uma etiqueta de reagente (código grande, faixa de cor do tipo, linha técnica em mono). Recusa o painel genérico de cards e o calendário colorido de consumo.

OWN-WORLD: Fundo papel de etiqueta #F7F6F1, tinta #16181A, réguas #C9C8C0 em exatamente 1px, células sem raio. Faixas por tipo: Sala de aula #3E5C76, Lab Informática #2F7D74, Lab Química #B7832F, Auditório #7A4A6B. Ocupado #E4E2DA; suas reservas só em #1F3FA8. IBM Plex Sans Condensed para tudo, IBM Plex Mono para códigos, horários e linhas técnicas. Hierarquia só por escala e peso. Bootstrap como base de controles, retematizado.

STORY: Qualquer pessoa vê de relance se uma sala está livre na semana; o professor clica numa célula livre e reserva em menos de um minuto; edita/cancela em Minhas reservas; o admin cadastra blocos, salas e usuários. Toda ação confirma ou mostra a mensagem da API ao lado do campo.

FIRST VIEWPORT: Barra superior tinta 56px (wordmark, Ocupação/Minhas reservas/Admin, usuário·Sair). Faixa de ferramentas: título "Ocupação das salas", seletor de semana, selects Bloco e Tipo, botão primário "Nova reserva" (tinta), legenda à direita. Grade: coluna fixa de etiquetas de sala (192px), 5 dias × Manhã/Tarde/Noite, cabeçalhos fixos ao rolar; ocupado cinza tinta com nome e horário em mono; foco em célula livre revela "Livre · horário · Reservar" sem mover vizinhos. Rodapé de status em mono. Celular: seletor de dia, uma coluna de turnos por vez.

FORM: Rótulo de Reagente, candidato 7 da lista ordenada (sorteado), seed:716464aefd9c95ec.

FINISH: unreviewed and undocumented is unfinished; this build ends with the finish review, the verdict, DESIGN.md, and every shipping raster carrying its provenance
