# Locked Decisions — DemoAgents.Api Expansion

These are durable decisions agreed with the user. Do not re-ask. Propagate to all specialist agents.

## Locked (P0/P1 — 2026-04-20)

- **Database**: SQL Server (swap from in-memory happens in Phase 1).
- **Architecture (interim)**: Service + Repository layer **within the single project**. No multi-project split yet.
- **Split timing**: Multi-project split deferred to Phase 10, after feature work.
- **Frontend**: Full React + TypeScript admin UI (Vite). fe-agent has real workload across most phases.
- **Auth identity store**: ASP.NET Core Identity with EF stores (users/roles live in the SQL Server DB).
- **Mapping library**: AutoMapper (rollout bundled with the Phase 10 refactor).
- **File storage**: Hybrid — bytes on local disk, path + metadata in the DB.

## Plan shape (10 phases)

0. Contracts & baseline test harness  ← current phase
1. Real persistence (SQL Server) + initial migration
2. Cross-cutting foundations (FluentValidation, ProblemDetails, Serilog, OTel, health checks)
3. Domain expansion (Category, Supplier, Customer, Tag m2m, soft delete, audit fields)
4. Query capabilities (pagination, sort, filter, search, JSON Patch, ETag)
5. Auth & policy gates (JWT via ASP.NET Identity, roles, rate limiting, CORS)
6. Commerce (Order, Cart, Inventory concurrency, Discount engine)
7. Bulk I/O + file upload (disk + DB path/metadata)
8. Real-time (SignalR + webhooks)
9. DX/Ops/CI (Docker, GitHub Actions, optional Aspire)
10. Service+Repo refactor + optional multi-project split + AutoMapper rollout

## Still open (P2 — ask when the phase approaches, not before)

Discount engine scope, SignalR vs webhooks choice, payment provider, concurrency approach, soft-delete restore endpoint, audit source (header vs JWT user), Aspire yes/no, CI target details.
