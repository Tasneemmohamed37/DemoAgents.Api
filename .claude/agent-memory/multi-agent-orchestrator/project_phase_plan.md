---
name: Phase plan shape (10 phases)
description: The 10-phase expansion roadmap and which P2 clarification questions are deferred to which phase
type: project
---

10-phase expansion plan agreed with user:

0. Contracts & baseline test harness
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

**Why:** The phase ordering is a contract with the user — each phase lands atop the previous's regression net. Jumping ahead (e.g., Service+Repo before tests exist) would violate the user-agreed sequence.

**How to apply:**
- Do NOT start a phase without explicit user go-ahead after the previous phase ships.
- P2 questions to ask only when the relevant phase approaches:
  - Phase 3: soft-delete restore endpoint yes/no, audit source (header vs JWT user).
  - Phase 5: concurrency approach (ETag vs RowVersion vs both).
  - Phase 6: discount engine scope, payment provider.
  - Phase 8: SignalR vs webhooks vs both.
  - Phase 9: Aspire yes/no, CI target details (GitHub Actions runners, deploy target).
- Phase 0 regression tests must pass against the **current** in-memory + no-service-layer architecture. The SQL Server swap is Phase 1; the Service+Repo refactor is Phase 10.
