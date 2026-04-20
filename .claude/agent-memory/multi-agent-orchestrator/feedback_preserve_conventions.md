---
name: Preserve current project conventions until Phase 10
description: Record DTOs, primary-constructor DI, and controller→DbContext stay in place; do not refactor early
type: feedback
---

Do not change the following conventions during Phases 0–9:
- Record-based DTOs (`DTOs/ProductDtos.cs` with manual `ToResponse` helper).
- Primary-constructor DI on controllers and `AppDbContext`.
- Controllers talk directly to `AppDbContext` — **no service or repository layer yet**.
- Manual mapping — **no AutoMapper yet**.

**Why:** The user explicitly scheduled the Service+Repo refactor and AutoMapper rollout for Phase 10, after the feature set is complete. Early refactoring would force rework and invalidate the Phase 0 regression tests. The user's stated intent is to build the feature set on the current architecture, then refactor once.

**How to apply:**
- Phase 0 baseline tests must exercise the **current** controller-to-DbContext path.
- Reject any specialist output that introduces a service/repository layer, AutoMapper, or a non-record DTO before Phase 10, even if the specialist thinks it's an improvement.
- The one allowed structural change before Phase 10 is whatever a phase explicitly requires (e.g., Phase 1 adds a SQL Server provider; Phase 2 adds cross-cutting middleware). Keep the controller→DbContext shape intact.
