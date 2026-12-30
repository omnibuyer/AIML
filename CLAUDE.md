# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

Helpdesk is an AI-assisted support-ticket MVP. The core loop: ingest support emails from Gmail → AI classifies + summarizes each ticket → AI drafts a reply grounded in a hardcoded knowledge base → a human agent reviews/edits the draft in a queue and sends it back in the original email thread. **No reply is ever auto-sent** — a human approves every one. See `project-scope.md`, `tech-stack.md`, and `implementation-plan.md` for the full design and phased plan.

Status: in active build. Phase 1 (domain entities + EF Core/Postgres persistence with migrations), Phase 2 (the `TicketsController` HTTP surface) and Phase 3 (auth — ASP.NET Core Identity with email/password + JWT bearer) are in place; the backend has `HealthController`, `AuthController` and `TicketsController`. Draft editing, sending, Gmail/AI integration and the frontend ticket UI are not built yet. Consult `implementation-plan.md` for the build order and which phase a task belongs to.

## Commands

Backend (.NET 10, run from repo root):

```bash
# Run the API (http profile → http://localhost:5155, Swagger/OpenAPI in Development)
dotnet run --project src/Helpdesk.Api --launch-profile http

# Build (building the Api project compiles Core + Infrastructure via project refs)
dotnet build src/Helpdesk.Api
```

The solution file is `Helpdesk.slnx` (the XML format; some docs still say `Helpdesk.sln`). `dotnet build` from the repo root builds everything.

Frontend (Bun + React, run from `frontend/`):

```bash
bun install        # first time
bun dev            # dev server with HMR → http://localhost:3000
bun run build      # production bundle to dist/
```

Run both together: start the backend on 5155 first, then `bun dev`. The frontend dev server (`frontend/src/index.ts`) proxies all `/api/*` requests to `http://localhost:5155`, so the browser only ever talks to port 3000. The proxy target and listen port are env-overridable (`API_PROXY_TARGET`, `PORT`), defaulting to those dev values.

### Testing

There is **no unit/integration test runner yet** (no xUnit project, no Vitest). The only test surface is **Playwright E2E** under `frontend/e2e/` (`frontend/playwright.config.ts`); run `bun run e2e` from `frontend/`. The full harness details and authoring conventions live with the **playwright-e2e-author** agent (`.claude/agents/playwright-e2e-author.md`) — use that agent to write or extend specs. Auth is covered by `frontend/e2e/auth.spec.ts`; the ticket flows have no specs yet.

## Architecture

Two independently deployable halves talking over REST/JSON.

### Backend — Clean Architecture, three projects

```
Helpdesk.Api  ──▶  Helpdesk.Core  ◀──  Helpdesk.Infrastructure
```

- **Helpdesk.Core** — the domain, **depends on nothing**. Entities (`Ticket`, `Reply`/`Draft`), enums (`Category`, `TicketState` = NeedsReview → Sent, or → Closed when no reply is needed; `UserRole` = Admin/Agent), and the interfaces everyone else implements: repositories (`ITicketRepository`) and service contracts (`ITokenService`, `IEmailClient`, `IAiService`, `IKnowledgeBase`). The user identity is an Identity concern and lives in Infrastructure, not here.
- **Helpdesk.Infrastructure** — implementations and all I/O: EF Core `AppDbContext` (an Identity `IdentityUserContext`) + migrations (Npgsql/PostgreSQL), repository implementations, ASP.NET Core Identity (`ApplicationUser : IdentityUser<Guid>`, `UserManager`, JWT `TokenService`), and the external integrations (Gmail client, LLM service, hardcoded knowledge base). Depends on Core only.
- **Helpdesk.Api** — the HTTP surface and composition root: attribute-routed **controllers** (not Minimal API), DTOs + mapping, validation, the JWT bearer auth scheme + role enforcement, and DI wiring in `Program.cs`. References Infrastructure **only** to register implementations at startup.

Key conventions:
- **Controllers, not Minimal API.** Routes are `api/[controller]` (see `HealthController`).
- **Entities never cross the API boundary** — controllers accept and return DTOs.
- **Ticket edits are version-checked.** `Ticket.Version` covers the ticket and its draft; `AppDbContext` bumps it on save. Requests that change a ticket carry the `version` the agent saw, and a mismatch returns 409. Load a draft through its ticket, never alone.
- **External integrations are built behind interfaces and mocked first** (`MockEmailClient`, `MockAiService`). This lets the entire ingest→draft→send loop run end-to-end before any real Gmail/LLM credentials exist; the real implementations are swapped in behind the same interface later.
- **Auth is stateless JWT.** `AuthController` (`POST /api/auth/login`) verifies the password via Identity's `UserManager` and returns a signed JWT carrying the user's `UserRole` as a role claim; protected endpoints use `[Authorize]` / `[Authorize(Roles = …)]`. No cookies, no `SignInManager`. The frontend has a login page (`LoginPage.tsx`) and route guards (`RequireAuth`, `RequireRole`). The signing key and bootstrap-admin credentials come from config/secrets (`Jwt:SigningKey`, `Bootstrap:*` in `appsettings.Development.local.json`), never committed.

### Frontend — React + TypeScript (Bun)

- `frontend/src/index.ts` is the Bun server entry: serves the React app and proxies `/api/*` to the backend (the integration seam between the two halves).
- `frontend/src/frontend.tsx` → `App.tsx` is the React entry. The agent UI it will grow into: a ticket **review queue** (list with filter/sort) and a **review screen** (original email, AI summary + category, editable draft, send).
- Bun is the package manager, dev server, and bundler — single toolchain, no separate Vite/webpack/npm.

## Decisions still open (don't assume)

These are intentionally undecided in the planning docs — confirm before building on them: LLM provider (behind `IAiService`), Gmail access method (mailbox OAuth vs. service account), and deployment target. The first deployed admin is the project owner (bootstrap), who can then create agent logins.

**Resolved:** auth mechanism — **email/password via ASP.NET Core Identity with JWT bearer tokens** (`ApplicationUser.Role` = Admin/Agent). See the auth convention above.
