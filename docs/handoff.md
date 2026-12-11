# shokuPLAN: session handoff

Paste this into a new Claude session: "Read docs/handoff.md and docs/plan.md, then continue."

## Project
shokuPLAN: **version control for bread**. Self-hosted, one user. Branch a bread recipe, tweak it, bake it, rate it, compare. Full plan and steps: [`docs/plan.md`](plan.md).

**Stack:** .NET 10 Blazor (Interactive Server, global) + MudBlazor 9 · Minimal API under `/api/v1` · EF Core + Postgres in Docker (step 3) · xUnit · GitHub Actions.
**Repo:** `C:\Users\mattp\Repos\shokupan` → GitHub `matte-o/shokuPLAN`.

## How to work with me (the user)
- I'm **learning** .NET/Blazor with this project. **Link the official docs** for every concept you use (Microsoft Learn, MudBlazor, git, GitHub). Keep doing it until I say "skip".
- **Explain commands before running them** when they're new to me.
- You write and explain the code → I review → **I decide what gets committed.** Never commit or push unless I ask.
- Keep answers **short and plain**. No walls of text, no jargon without a one-line explanation.
- **Approve one plan step at a time.** Keep the project basic; no large-scale extras unless they're needed now.
- Branches: `main` + `feat/*`, `fix/*`, `chore/*` → PR → merge.

## Done
- **Step 0:** repo + `docs/plan.md`.
- **Step 1 (merged, PR #1):** solution `shokuplan.slnx`; `src/ShokuPlan.Core` (`BakersMath.Percent/Hydration`); `src/ShokuPlan.Web` (MudBlazor layout, journal home page, `GET /api/v1/health`, `ShokuPlan.Web.http`); `tests/ShokuPlan.Core.Tests` (9 xUnit tests).

## In progress: step 2, CI (branch `chore/ci`, uncommitted)
- `.github/workflows/ci.yml`: restore → build (Release) → test on push to main and on PRs.
- `app.css`: removed unused Bootstrap rules.
- `.gitignore`: added `App_Data/`, `*.db`, `.env`.
- Local Release build passes. CI hasn't run yet (needs the GitHub repo recreated + pushed).

## Open issues
1. **SHA-256 → SHA-1 switch: done locally, GitHub not yet.**
   - Why: the .NET SDK's SourceLink fails on 64-character SHA-256 commit IDs, so every build failed. The local repo is now SHA-1 (same 3 commits, new IDs: `1c2e2ab`, `bfd66c8`, `d4996dc`) and `dotnet build` passes.
   - Remaining:
     1. **User:** delete `matte-o/shokuPLAN` on GitHub and recreate it **empty with the default (SHA-1) format**.
     2. Push `main` and `feat/scaffold` (`git push -u origin main`, `git push origin feat/scaffold`), then commit + push the `chore/ci` work and open its PR.
   - The old SHA-256 `.git` is backed up in the session scratchpad (temporary; not needed once GitHub is pushed).
2. **Windows Smart App Control blocks unit tests locally.** It blocks the unsigned `ShokuPlan.Core.dll` that tests load ("An Application Control policy has blocked this file"). The web app ran because it didn't load Core yet. The user hasn't decided: turn SAC off (can only be re-enabled by resetting Windows) or run tests in Docker. CI runs tests on Linux meanwhile. Never change this setting for the user.

## Next steps
1. User recreates the GitHub repo (SHA-1, empty); push branches (above).
2. Confirm `dotnet build` passes; user commits `chore/ci`, pushes, opens a PR; check CI shows ✅ (first real test run).
3. Step 3: Postgres in Docker + EF Core (needs Docker Desktop; ask before installing).

## Environment notes
- .NET SDK 10.0.404 at `C:\Program Files\dotnet\dotnet.exe` (installed via winget). Use the full path if `dotnet` isn't on PATH in old terminals.
- App runs at `http://localhost:5125` (`dotnet watch --project src/ShokuPlan.Web`).
- The GitHub CLI (`gh`) isn't installed; git pushes use the Git Credential Manager login.
