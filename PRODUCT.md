# Product

<!-- impeccable:product-schema 1 -->

## Platform

web

## Stack

- Front end: Next.js (App Router) + React + TypeScript, running on Node.js. Replaces the empty Vite/React scaffold in `BackEnd/web`.
- Back end: the existing ASP.NET Core API in `BackEnd/Api` (C#, MediatR, Dapper, PostgreSQL) stays the single source of rules, validation and data. Next.js consumes it; it does not reimplement business logic.
- API contract: JSON camelCase; success returns the plain object (GET 200, POST 201 `{ id }`, PUT/DELETE 204); errors return `ProblemDetails` (`title` in Portuguese, `errors` per field for 400). Auth is JWT (8h) from `POST /api/auth/login`.

## Users

- **Professor:** reserves rooms for classes and events, mostly from a desktop computer (staff room); checks and edits their own upcoming reservations.
- **Admin (secretaria/coordenação):** registers blocks, rooms and professor accounts on a desktop computer; can edit or cancel any reservation.
- **Aluno / público:** checks room occupancy without logging in; read-only.

Primary use is on desktop; phones are secondary but must work (course requirement).

## Product Purpose

SmartRoom organizes room booking at IFRS Campus Farroupilha: who has which room, when. Success is a professor booking a free room in under a minute without double-booking, and anyone seeing at a glance whether a room is free.

It is also a Web Systems course assignment (attendance deliveries 01/12 and 05/12/2026) that must visibly meet: CRUD with user feedback, data validation, clean CSS layout, responsive design with `@media` queries, organized code, and login/logout with at least one authorized route.

## Operating Context

- 3 blocks (A, B, C), ~17 rooms each, 51 total: Bloco A has the auditorium (A01); Bloco C has 6 computer labs and 4 chemistry labs; the rest are regular classrooms. Room names follow `A01`–`C17`.
- Reservations are one-off (date + start/end time), no approval step, no recurring classes. Rules are evaluated in Brasília time (America/Sao_Paulo): must start in the future, start and end on the same day, last at most 12h, never overlap in the same room (back-to-back is allowed).
- Only the owner or an Admin can edit/cancel a reservation, and only before it starts. Deactivated rooms keep existing reservations but accept no new ones.

## Capabilities and Constraints

- Public: occupancy view (filter by block, room type, period up to 31 days).
- Logged in (Professor/Admin): create, edit, cancel own reservations; "minhas reservas".
- Admin: CRUD of blocks, rooms (including deactivate) and users (professors/admins); the last active Admin cannot be demoted, deactivated or deleted; nobody deletes themselves.
- Logout is client-side (discard token); a deactivated user's token stays valid until it expires (accepted shortcut).
- Out of scope for the delivery: recurring classes, approval workflow, student accounts, password recovery, notifications.
- Deadline: 05/12/2026.

## Brand Commitments

Name "SmartRoom IFRS". Interface copy in Brazilian Portuguese. No decision yet on using official IFRS logo or institutional colors (left to design); no official brand assets are on hand.

## Evidence on Hand

Real room inventory and rules above. No testimonials, usage data or official IFRS brand files; none may be fabricated.

## Product Principles

1. Availability first: the answer to "is this room free?" is visible before any interaction.
2. The API decides; the interface explains: every rule violation shows the API's own Portuguese message next to the field or action that caused it.
3. Desktop-efficient, phone-safe: dense, scannable views on desktop that never break on a phone.
4. Every action gets feedback: create, edit, delete and login always confirm or explain.
