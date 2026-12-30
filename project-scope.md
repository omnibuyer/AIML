# Helpdesk — MVP Scope

## Problem
We receive several support emails daily. Human agents manually read, classify, and
respond to each ticket — which is slow and leads to impersonal, canned responses.

> **TODO (owner):** add a sentence on who writes in (the core loop says "student") and
> what kind of organization this is. It sets the reply tone and the KB topics.

## Solution (MVP)
An AI-assisted ticket system that ingests support emails, classifies and summarizes
them, and **drafts** a reply using a simple knowledge base. Every reply is reviewed,
edited, and sent by a human agent. The MVP proves the core loop end-to-end; everything
else is deferred.

## Core loop (the entire MVP)
1. **Ingest** — pull support emails from Gmail and create a ticket for each.
2. **Classify + summarize** — AI assigns a category and writes a short summary per ticket.
3. **Draft** — AI drafts a suggested reply using a **simple hardcoded knowledge base**.
4. **Review + send** — an agent sees the queue, reviews the draft, edits it, and sends
   the reply back to the student.

## In scope
- Gmail ingestion → ticket creation (with thread association). Checks every few minutes
  and imports only mail that arrives after go-live, not the existing mailbox. Ignores the
  mailbox's own sent messages and automatic replies (e.g. out-of-office).
- Follow-up emails: each new email in an existing thread becomes a **new ticket** with the
  same thread ID; the review screen shows related tickets from that thread and warns when
  another one is still open, to avoid duplicate replies. The AI sees the earlier messages
  in the thread when drafting.
- AI classification into a small fixed taxonomy.
- AI summary per ticket.
- AI-drafted reply grounded in a hardcoded KB (a few in-code articles/snippets).
  Articles are clearly marked **placeholders** for now; replace them before real use.
- No KB match: flag the ticket and draft only a short holding reply, so the AI does not
  invent policy.
- Untrusted email content: email text is given to the AI as data, never as instructions,
  and the KB holds nothing confidential.
- AI failure: the ticket is still created and stays in Needs review with a visible error.
  The agent can retry or write the reply by hand.
- Send failure: the ticket stays in Needs review with a visible error, and the agent can
  retry. If the outcome is unknown (e.g. a timeout), resending is blocked until an agent
  checks the Gmail thread and confirms whether the reply went out.
- Agent **review queue**: list of tickets with their drafted replies.
- Review screen: edit the draft and send via Gmail in the original thread.
- Close a ticket without replying (spam, newsletters, duplicates).
- Agents can correct the AI's category.
- Two agents on one ticket: saves based on an out-of-date version are rejected, and a
  ticket's reply can be sent only once. No assignment or locking.
- Basic record keeping: store who sent or closed each ticket and when, and keep the
  original AI draft alongside the final sent text.
- **Auth:** deploy with the project owner as bootstrap **admin**; admin can create an
  **agent** role/login for other people. Minimal — just enough to gate access by role.

## Explicitly out of scope (deferred)
- Knowledge base ingestion (KB is hardcoded in the MVP).
- User management UI (admin creates agents, but no full management screens).
- Dashboard / analytics.
- Full audit trail (edit history, activity log) beyond the basic record keeping above.
- Auto-acknowledgement emails.
- Complex ticket states/lifecycle (keep to the minimal states below).
- Live chat, student portal, multi-language, PII redaction, SLA/escalation,
  auto-sending without a human.

## Taxonomy (starting set)
Account/Login · Billing · Academic · Technical · Other.

## Minimal ticket states
- Needs review → **Sent** (reply sent).
- Needs review → **Closed** (no reply needed).

No reopen logic, no awaiting-reply tracking in the MVP.

Failures are shown as an error on a Needs review ticket, not as a separate state.

## Success measures
- Share of AI drafts sent with little or no editing.
- Time from email received to first reply.

Both are read from stored ticket data; no dashboard in the MVP. Targets are still to be set.

## Locked context (from scoping)
- Email source: Google Workspace / Gmail (`support@`).
- Reply mode: human approves first (no auto-send).
- PII: OK to send ticket text to the LLM; no redaction.
  **TODO (owner):** record who approved this, and check the LLM provider's data retention
  terms before using real emails.
- Scale: low (<50/day, small team) — simple shared queue.

## Decided
- Tech stack: React + TypeScript (Bun), .NET 10 Web API, EF Core + PostgreSQL
  (see `tech-stack.md`).
- Login: email/password via ASP.NET Core Identity with JWT bearer tokens.

## Still to decide
- LLM provider (the README names Claude; confirm).
- Gmail access method (OAuth on the mailbox vs. service account); mock until decided.
- Deployment target.
- Who writes the real KB content.
- Handling of attachments and HTML emails.
- How to disable an agent's account.
- Targets for the success measures.
