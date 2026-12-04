# SmartRoom IFRS · Front end

Next.js (App Router) + React + TypeScript + Bootstrap. Consome a API ASP.NET em `BackEnd/Api`.

## Como rodar

```bash
npm install
cp .env.example .env.local   # opcional: só se a API não estiver em http://localhost:5026
npm run dev                  # http://localhost:5173
```

A API só aceita requisições (CORS) de `http://localhost:5173`, por isso o front roda nessa porta.

| Comando         | O que faz                         |
| --------------- | --------------------------------- |
| `npm run dev`   | servidor de desenvolvimento :5173 |
| `npm run build` | build de produção                 |
| `npm start`     | serve o build na porta 5173       |
| `npm run lint`  | ESLint                            |

## Telas

- `/` ocupação das salas (pública): grade semanal sala × turno; clique num horário livre para reservar.
- `/login` entrar.
- `/minhas-reservas` editar e cancelar as próprias reservas (precisa estar logado).
- `/admin/salas`, `/admin/blocos`, `/admin/usuarios` cadastros (só Admin).

## Organização

- `app/` rotas e `globals.css` (tema e `@media`).
- `components/` componentes compartilhados (barra superior, grade, formulário de reserva, modal, toasts, guarda de rota).
- `lib/` cliente da API (`api.ts`), tipos, sessão/autenticação, datas em horário de Brasília e hooks de dados.
