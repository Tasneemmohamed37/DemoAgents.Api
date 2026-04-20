---
name: Bash unreliable in this environment
description: Specialist agents should prefer Read/Glob/Grep/Write/Edit over shell; dotnet build/test is OK but must have a static-inspection fallback
type: feedback
---

Specialist agents (be-agent, fe-agent, qe-agent, code-reviewer) should default to the non-shell tools (Read, Glob, Grep, Write, Edit) for inspection and file manipulation.

**Why:** User flagged on 2026-04-20 that bash is unreliable in this Windows environment. Shell-first approaches stall the agent when commands misbehave, and the alternative tools cover almost every need directly.

**How to apply:**
- When briefing specialists, include the line: "Prefer Read/Glob/Grep/Write/Edit over shell; dotnet build/test may be attempted once but fall back to static inspection on failure."
- Do not require specialists to run long shell pipelines to produce their report — a Grep + Read-based summary is sufficient.
- For build/test verification, one attempt at `dotnet build` or `dotnet test` is acceptable; if it fails for environmental reasons (not code reasons), the agent should report the failure mode and switch to static verification.
