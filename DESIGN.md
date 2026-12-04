---
name: SmartRoom IFRS
description: Grade semanal sala x turno em papel de etiqueta, onde cada sala e um frasco catalogado.
colors:
  fundo-papel: "#f7f6f1"
  tinta: "#16181a"
  tinta-2: "#33363a"
  texto-2: "#4a4d4f"
  regua: "#c9c8c0"
  regua-forte: "#9f9e96"
  apagado: "#a9a89f"
  ocupado: "#e4e2da"
  ocupado-hover: "#d8d6cd"
  passado: "#f3f2ec"
  papel: "#ffffff"
  minha: "#1f3fa8"
  minha-hover: "#18339a"
  erro: "#9a3b2e"
  erro-fundo: "#f4e7e4"
  tipo-sala-aula: "#3e5c76"
  tipo-lab-informatica: "#2f7d74"
  tipo-lab-quimica: "#b7832f"
  tipo-auditorio: "#7a4a6b"
typography:
  display:
    fontFamily: "IBM Plex Sans Condensed, Arial Narrow, sans-serif"
    fontSize: "1.875rem"
    fontWeight: 700
    lineHeight: 1.2
    letterSpacing: "-0.3px"
  headline:
    fontFamily: "IBM Plex Sans Condensed, Arial Narrow, sans-serif"
    fontSize: "1.625rem"
    fontWeight: 700
    lineHeight: 1.2
    letterSpacing: "-0.2px"
  title:
    fontFamily: "IBM Plex Sans Condensed, Arial Narrow, sans-serif"
    fontSize: "1.25rem"
    fontWeight: 700
    lineHeight: 1.2
  codigo-sala:
    fontFamily: "IBM Plex Sans Condensed, Arial Narrow, sans-serif"
    fontSize: "1.45rem"
    fontWeight: 700
    lineHeight: 1
    letterSpacing: "-0.3px"
  body:
    fontFamily: "IBM Plex Sans Condensed, Arial Narrow, sans-serif"
    fontSize: "0.875rem"
    fontWeight: 400
    lineHeight: 1.35
  label:
    fontFamily: "IBM Plex Sans Condensed, Arial Narrow, sans-serif"
    fontSize: "0.8125rem"
    fontWeight: 600
    lineHeight: 1.35
  mono-spec:
    fontFamily: "IBM Plex Mono, ui-monospace, monospace"
    fontSize: "0.625rem"
    fontWeight: 400
    lineHeight: 1.1
    letterSpacing: "0.3px"
rounded:
  none: "0"
spacing:
  xs: "4px"
  sm: "8px"
  md: "16px"
  lg: "24px"
components:
  button-primary:
    backgroundColor: "{colors.tinta}"
    textColor: "{colors.fundo-papel}"
    rounded: "{rounded.none}"
    typography: "{typography.label}"
    height: "34px"
    padding: "0 16px"
  button-primary-hover:
    backgroundColor: "{colors.tinta-2}"
  button-outline:
    backgroundColor: "transparent"
    textColor: "{colors.tinta}"
    rounded: "{rounded.none}"
  button-danger:
    backgroundColor: "{colors.erro}"
    textColor: "{colors.papel}"
    rounded: "{rounded.none}"
  input:
    backgroundColor: "{colors.papel}"
    textColor: "{colors.tinta}"
    rounded: "{rounded.none}"
    height: "34px"
  topbar:
    backgroundColor: "{colors.tinta}"
    textColor: "{colors.fundo-papel}"
    height: "56px"
  celula-ocupada:
    backgroundColor: "{colors.ocupado}"
    textColor: "{colors.tinta}"
    rounded: "{rounded.none}"
    height: "52px"
  celula-minha:
    backgroundColor: "{colors.minha}"
    textColor: "{colors.papel}"
    rounded: "{rounded.none}"
    height: "52px"
  celula-passada:
    backgroundColor: "{colors.passado}"
    rounded: "{rounded.none}"
  rotulo-sala:
    textColor: "{colors.tinta}"
    typography: "{typography.codigo-sala}"
    width: "192px"
---

# Design System: SmartRoom IFRS

## Overview

**Creative North Star: "O Rotulo de Reagente"**

A sala e um frasco catalogado. A tela e uma prateleira de etiquetas: papel de etiqueta quente (#f7f6f1), tinta quase preta, reguas de 1px e nenhum raio. Cada linha da grade abre com uma etiqueta de sala (codigo grande, faixa de cor do tipo, linha tecnica em mono), e o resto da superficie e silencio para que ocupado e livre se leiam de relance.

A hierarquia vem so de escala e peso dentro de uma unica familia condensada, com uma segunda familia mono reservada a dados (codigos, horarios, linhas tecnicas). Cor e escassa e carrega significado: quatro faixas de tipo, um cinza para ocupado, um azul exclusivo para as reservas do proprio usuario, um vermelho de erro. Bootstrap fornece os controles, retematizado por variaveis para raio zero e paleta propria.

**Key Characteristics:**
- Papel e tinta, reguas de 1px, raio zero em tudo.
- Uma familia condensada para texto; mono para codigos, horarios e specs.
- Cor so por significado: tipo da sala, ocupado, "minha", erro.
- Densidade alta e tabular; foco em celula livre revela a acao sem mover vizinhos.

## Colors

Paleta de papel e tinta com quatro cores de categoria e um unico azul pessoal.

### Primary
- **Azul Minha Reserva** (#1f3fa8, hover #18339a): reservado exclusivamente as reservas do usuario logado na grade, na borda de itens "minha" nas listas, na amostra da legenda e na selecao de texto.

### Secondary (faixas de tipo da sala)
- **Ardosia Sala de Aula** (#3e5c76), **Verde Lab Informatica** (#2f7d74), **Ambar Lab Quimica** (#b7832f), **Ameixa Auditorio** (#7a4a6b): aparecem somente como a faixa de 4px da etiqueta da sala.

### Neutral
- **Papel de Etiqueta** (#f7f6f1): fundo da pagina, cabecalhos fixos, modal.
- **Tinta** (#16181a): texto, barra superior, botao primario, foco, bordas fortes.
- **Tinta Suave** (#33363a) e **Texto Secundario** (#4a4d4f): hover do primario e texto de apoio.
- **Papel Branco** (#ffffff): superficie de celulas livres, campos, cartoes.
- **Cinza Ocupado** (#e4e2da, hover #d8d6cd): celulas reservadas por outros.
- **Passado** (#f3f2ec): celulas de dias ou salas inativas/passadas.
- **Regua** (#c9c8c0) e **Regua Forte** (#9f9e96): divisorias de 1px; a forte separa dias.
- **Apagado** (#a9a89f): itens inativos da barra, rolagem.
- **Erro** (#9a3b2e, fundo #f4e7e4): perigo e validacao.

### Named Rules
**The Blue Is Mine Rule.** #1f3fa8 pertence ao usuario; nenhuma outra superficie o usa como acento ou decoracao.
**The Category Strip Rule.** Cores de tipo vivem apenas na faixa de 4px da etiqueta, nunca em fundos de celula.

## Typography

**Display/Body Font:** IBM Plex Sans Condensed (com Arial Narrow, sans-serif)
**Label/Mono Font:** IBM Plex Mono (com ui-monospace)

**Character:** condensada e tecnica como texto de etiqueta; o mono entrega numeros tabulares.

### Hierarchy
- **Display** (700, 1.875rem, 1.2): titulo de login e acesso restrito.
- **Headline** (700, 1.625rem, 1.2, -0.2px): titulo da pagina ("Ocupacao das salas"); 1.375rem no celular.
- **Title** (700, 1.25rem): marca na barra e titulo de janela.
- **Codigo da sala** (700, 1.45rem, 1): o numero grande da etiqueta; 1.25rem em telas medias.
- **Body** (400, 0.875rem, 1.35): texto corrente e controles.
- **Label** (600, 0.8125rem): rotulos de formulario e botoes.
- **Mono Spec** (400-600, 0.6-0.6875rem, 0.3-0.8px): horarios, linha tecnica da etiqueta, status, cabecalhos de tabela em caixa alta.

### Named Rules
**The Scale-and-Weight Rule.** Hierarquia so por tamanho e peso; sem cor ou ornamento para ranquear.
**The Mono Is Data Rule.** Mono apenas para codigos, horarios e linhas tecnicas.

## Layout

Grade CSS sala x turno: coluna fixa de etiquetas (192px) e 15 colunas de turno (minimo 76px; 5 dias x Manha/Tarde/Noite), linhas de 52px, cabecalhos de dia (30px) e turno (24px) fixos ao rolar. Faixa de ferramentas de 76px minimo sobre a grade, rodape de status em mono. Barra superior de 56px. Paginas internas em coluna de ate 1200px com 24px de respiro. Ritmo de espacamento em 4/8/16/24px.

Em telas medias (ate 992px) a etiqueta cai para 136px e colunas para 64px. No celular (ate 768px) um seletor de dia mostra um dia por vez com 3 turnos (etiqueta de 104px) e as tabelas viram fichas empilhadas com rotulos data-label.

## Elevation & Depth

Plano por padrao: profundidade vem de reguas de 1px, troca de tom (papel, branco, cinza ocupado) e cabecalhos fixos, nao de sombras. A unica sombra e a da janela modal (`box-shadow: 0 12px 32px rgba(22,24,26,0.22)`) sobre um backdrop de tinta a 45%. Dia atual e marcado por uma regua interna de 2px, nao por elevacao.

### Named Rules
**The Flat-By-Default Rule.** Superficies nao tem sombra; so a janela modal flutua.

## Shapes

Raio zero em tudo (variaveis Bootstrap zeradas). Bordas de 1px em regua; contornos de foco de 2px em tinta com offset. Retangulos duros, listras de 4px e celulas encaixadas na grade formam a silhueta.

## Components

### Buttons
- **Shape:** retangulo, raio 0, altura 34px na barra de ferramentas.
- **Primary:** fundo tinta, texto papel, peso 600; hover tinta suave (#33363a); ativo preto.
- **Outline / Danger:** contorno tinta que preenche no hover; perigo em #9a3b2e.
- **Focus:** contorno de 2px tinta, offset 2px (papel sobre a barra escura).

### Inputs / Fields
- **Style:** fundo branco, borda regua, raio 0.
- **Focus:** borda tinta mais anel de 1px tinta. **Error:** borda e anel #9a3b2e, sem icone.

### Navigation
Barra tinta 56px: marca 700 com sufixo a 70% de opacidade, links 0.875rem em apagado; ativo em papel, peso 600, sublinhado de 3px; no celular colapsa e o ativo ganha sublinhado de texto. Menu suspenso em papel com borda tinta.

### Grade de Ocupacao (signature)
Celula livre branca e silenciosa; no hover/foco revela horario e acao num contorno de 2px sem mover vizinhos. Celula ocupada em #e4e2da com titulo 600 e horario mono; a reserva do usuario em #1f3fa8 com texto branco. Dias/salas inativos em #f3f2ec com bloco a 55% de opacidade.

### Rotulo da Sala (signature)
Faixa de 4px na cor do tipo, codigo 1.45rem 700 e linha mono em caixa alta (TIPO · N LUG. · INATIVA) com reticencias.

### Tabelas e fichas
Tabela com cabecalho papel, mono 0.625rem caixa alta; no celular cada linha vira ficha branca com borda regua.

## Do's and Don'ts

### Do:
- **Do** manter raio 0 e bordas de 1px em #c9c8c0.
- **Do** usar #1f3fa8 somente para o que e do usuario.
- **Do** compor hierarquia so com tamanho e peso; mono para codigos e horarios.
- **Do** manter reveladores de hover sem alterar layout (outline, nao margin).

### Don't:
- **Don't** usar cartoes, gradientes ou sombras fora da janela modal.
- **Don't** colorir celulas por tipo de sala; a cor de tipo e so a faixa de 4px.
- **Don't** usar calendario colorido de consumo nem cor para ranquear hierarquia.
