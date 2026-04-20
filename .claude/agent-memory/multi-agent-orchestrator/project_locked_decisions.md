---
name: Locked expansion decisions (P0/P1)
description: The seven durable decisions the user locked on 2026-04-20 for the DemoAgents.Api expansion — do not re-ask these
type: project
---

Locked by user on 2026-04-20. Authoritative file: `D:\demo agents\DemoAgents.Api\.claude\DECISIONS.md`.

1. **Database**: SQL Server.
2. **Architecture (interim)**: Service + Repository layer inside the single project — no multi-project split now.
3. **Split timing**: Multi-project split deferred to Phase 10, after feature work.
4. **Frontend**: Full React + TypeScript admin UI (Vite recommended). fe-agent has real workload across most phases.
5. **Auth identity store**: ASP.NET Core Identity with EF stores (users/roles in the SQL Server DB).
6. **Mapping library**: AutoMapper (rolled out in Phase 10 refactor).
7. **File storage**: Hybrid — bytes on local disk, path + metadata in the DB.

**Why:** User explicitly answered the prior orchestrator's P0/P1 clarification list to unblock phase-by-phase delegation.

**How to apply:** Never re-ask these questions. Inject them into every specialist brief where the choice is load-bearing (e.g., tell be-agent "SQL Server" without asking, tell fe-agent "React + TS + Vite" without asking). If the user asks to revisit one, update DECISIONS.md and this memory together.
