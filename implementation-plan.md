# Helpdesk MVP — Implementation Plan

Tasks are grouped into phases that build on each other. Each phase ends in something
runnable/verifiable. External integrations (Gmail, LLM) are built behind interfaces and
**mocked first**, so the full loop works before real credentials exist.

Legend: `[ ]` todo. Phases are roughly sequential; ⚠️ marks a blocked-on-a-decision item.

---

## Phase 0 — Tooling & solution skeleton
Goal: empty but buildable solution + frontend, committed.

- [x] Verify toolchain installed: .NET 10 SDK, Bun, PostgreSQL (or Docker for Postgres).
- [x] Create `Helpdesk.slnx` with `src/` projects: `Helpdesk.Api`, `Helpdesk.Core`,
      `Helpdesk.Infrastructure`.
- [x] Set project references: Api → Core, Api → Infrastructure, Infrastructure → Core.
- [x] Scaffold `frontend/` React + TypeScript app via Bun; confirm dev server runs.
- [x] Add `.gitignore` (bin/obj, node_modules, .env, appsettings.*.local).
- [x] Confirm `dotnet build` and `bun run dev` both succeed. Commit.

## Phase 1 — Domain & persistence
Goal: entities, repository contracts, EF Core wired to Postgres, first migration applied.

- [x] **Core:** entities — `Ticket`, `Reply`/`Draft`; enums `Category`,
      `TicketState` (NeedsReview → Sent). _(also `UserRole`; the user
      itself is `ApplicationUser` in Infrastructure, added in Phase 3)_
- [x] **Core:** repository interface — `ITicketRepository`.
- [x] **Infrastructure:** `AppDbContext` + entity configurations.
- [x] **Infrastructure:** Npgsql provider + connection string via configuration.
      _(design-time factory reads `HELPDESK_DB` env var; app DI wiring is Phase 2)_
- [x] **Infrastructure:** repository implementations.
- [x] Create + apply initial EF Core migration; verify tables in Postgres.
- [x] Seed a couple of sample tickets for local dev. _(opt-in with
      `HELPDESK_SEED=true`; kept out of the migrations so sample tickets never reach a real
      deployment)_

## Phase 2 — API foundation
Goal: ticket data is reachable over HTTP.

- [x] **Core:** add `Closed` to `TicketState`, a "no KB match" flag, and a concurrency
      token covering ticket and draft edits; add the EF Core migration.
- [x] **Core:** add the record-keeping and failure fields, in the same migration: email
      received time, who sent/closed the ticket and when, the original AI draft (kept
      separate from the edited text), the last AI error, and a send status
      (not sent / sending / failed / unknown / sent). Failures are not new ticket states.
- [x] DI/composition root in `Program.cs` (DbContext, repositories).
- [x] DTOs + mapping (entities never cross the API boundary).
- [x] `TicketsController`: list (filter by state/category, sort), get by id (including
      related tickets with the same thread ID, and whether another one is still open).
- [x] Ticket actions: correct the category; close without replying (NeedsReview → Closed).
      Reject stale updates with 409 Conflict. Record when a ticket was closed, and by whom
      once auth lands in Phase 3.
- [x] Health-check endpoint, built in Phase 0. _(CORS not needed: the Bun server proxies `/api/*`, so the
      browser stays on one origin. Revisit if the two halves are hosted separately.)_
- [x] OpenAPI/Swagger for manual testing. Verify list/detail return seeded data.

## Phase 3 — Auth & roles
Goal: admin can log in; admin can create agent logins; endpoints gated by role.
Login mechanism is decided: email/password via ASP.NET Core Identity + JWT bearer.

- [ ] Choose + wire auth scheme; `ApplicationUser` carries `Role` (Admin/Agent).
      _(email/password via ASP.NET Core Identity + JWT bearer)_
- [ ] Bootstrap the owner as the first Admin (seed/config). _(via `IdentitySeeder` + `Bootstrap:*` config)_
- [ ] `AuthController`: login + (admin-only) create-agent endpoint.
- [ ] Role-based authorization attributes on protected endpoints.
      _(`[Authorize]` / `[Authorize(Roles = Admin)]`; broader endpoint gating lands with `TicketsController` in Phase 2)_
- [ ] Record the signed-in user as the closer on the close action.
- [ ] Minimal login UI in the frontend; store/attach the token.

## Phase 4 — Gmail ingestion
Goal: real (or mocked) support emails become tickets.

- [ ] **Core:** `IEmailClient` interface (fetch new messages, send reply).
- [ ] **Infrastructure:** `MockEmailClient` (reads seeded fixtures) to unblock the loop.
- [ ] Ingestion service: map message → `Ticket` (subject, body, sender, threadId, state
      = NeedsReview); dedupe by message id. A follow-up in an existing thread becomes a
      new ticket with the same thread ID.
- [ ] Import only mail received after a configured go-live time. Skip the mailbox's own
      sent messages and automatic replies (e.g. by the `Auto-Submitted` header). Add mock
      fixtures for both.
- [ ] Scheduled job to run ingestion every few minutes (interval in config), plus a trigger
      endpoint for manual runs.
- [ ] ⚠️ Real Gmail client via `googleapis`/Google SDK — depends on Gmail access decision
      (OAuth on mailbox vs. service account). Swap behind `IEmailClient`.

## Phase 5 — AI classify, summarize, draft
Goal: each ticket gets a category, summary, and a drafted reply.
⚠️ Depends on the LLM provider decision.

- [ ] **Core:** `IAiService` (classify, summarize, draft) and `IKnowledgeBase`.
- [ ] **Infrastructure:** hardcoded `KnowledgeBase` (a few in-code articles/snippets),
      clearly marked as placeholders until real content exists.
- [ ] No KB match: set the flag and draft only a short holding reply.
- [ ] Give the AI the earlier messages in the thread when drafting.
- [ ] Pass email text to the AI as clearly delimited data, never as instructions. Keep
      confidential information out of the KB. Test with a prompt-injection email.
- [ ] **Infrastructure:** `MockAiService` (deterministic stub) to build/test the flow.
- [ ] **Infrastructure:** real LLM implementation behind `IAiService` once provider chosen.
- [ ] Wire into ingestion (or a follow-up step): on new ticket, set category + summary +
      draft reply, persist `Draft` and keep the original AI draft unchanged.
- [ ] AI failure: still create the ticket in NeedsReview with a visible error. Add a retry
      endpoint that never overwrites a draft an agent has edited. Let `MockAiService`
      simulate failures.
- [ ] Expose category/summary/draft in the ticket DTOs.

## Phase 6 — Agent review queue (frontend)
Goal: the agent-facing core experience.

- [ ] Queue list: tickets needing review, with filter (category/state) and sort.
- [ ] Review screen: show original email, AI summary, category; editable draft textarea.
- [ ] Show the "no KB match" flag and related tickets; allow category correction and
      closing without a reply.
- [ ] Warn when another ticket in the same thread is still open.
- [ ] Show AI errors in the queue and review screen, with a retry button; let the agent
      write the reply by hand when there is no draft.
- [ ] Save edits to the draft (PATCH endpoint); reject stale saves with 409 Conflict and
      show the agent a clear message.
- [ ] Loading/empty/error states; basic styling.

## Phase 7 — Send reply (close the loop)
Goal: approved drafts go back to the student via Gmail.

- [ ] `TicketsController` send endpoint: validate, dispatch via `IEmailClient`, mark
      ticket `Sent`, persist final reply text plus who sent it and when. Block a second
      send, including two simultaneous requests.
- [ ] Save the "sending" status before calling Gmail, so a crash mid-send is treated as an
      unknown outcome.
- [ ] Definite send failure: keep the ticket in NeedsReview with a visible error; the agent
      can retry.
- [ ] Unknown outcome (e.g. a timeout): block resending until an agent checks the Gmail
      thread and confirms. "It was sent" marks the ticket `Sent`; "it wasn't" allows a retry.
- [ ] "Send" action in the review screen: confirmation, then a sending state until the
      server responds. No optimistic "Sent", since the outcome can be a failure or unknown.
- [ ] End-to-end test with mocks: ingest → classify/summarize/draft → edit → send. Also
      cover AI failure, send failure, and an unknown send outcome.

## Phase 8 — Hardening & deployment
Goal: deployable MVP.
⚠️ Depends on the deployment-target decision.

- [ ] Centralized error handling + structured logging in the API.
- [ ] Config/secrets management (connection string, API keys, OAuth tokens).
- [ ] Swap in real Gmail + real LLM; run the loop against a test mailbox.
- [ ] Before using real emails: record who approved sending them to the LLM, check the
      provider's data retention terms, and replace the placeholder KB articles.
- [ ] Write queries for the success measures (share of drafts sent with little or no
      editing, time to first reply). No dashboard.
- [ ] Dockerfile(s) / deploy config for API, Postgres, and frontend.
- [ ] README: setup, env vars, run instructions.

---

## Suggested build order & decision gates
- **Phases 0 → 2** need no external decisions — start immediately.
- **Phase 3** is unblocked: login is email/password via ASP.NET Core Identity + JWT.
- **Phase 4 (real Gmail)** needs the **Gmail access** decision — but mock first.
- **Phase 5 (real LLM)** needs the **LLM provider** decision — but mock first.
- **Phase 8** needs the **deployment target**.

Because Gmail and AI are mocked behind interfaces early, the entire core loop is
demonstrable end-to-end after Phase 7 even if no external credentials are wired yet.
