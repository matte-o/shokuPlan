# shokuPLAN

**Version control for bread.** Self-hosted, one user. Branch a bread, tweak it, bake it, rate it, compare. A proof sensor pings you when the dough is ready.

**Stack:** .NET 10 Blazor + MudBlazor · Minimal API (`/api/v1`) · EF Core + Postgres in Docker · xUnit · GitHub Actions (build + test).
**Workflow:** I write and explain the code with doc links → you review → **you choose what to commit**.

## Model
- **Bread:** a recipe (ingredients in grams + method).
- **Branch:** a new bread made from a parent; stores a copy of the parent's recipe + what changed. Default is a sibling branch; any bread can have children.
- **History:** trace any bread back to its ancestors and compare with any of them.
- **Bake:** an exact bake of a bread (photos, ⭐ rating, notes). Messed-up bakes aren't logged. Each bread shows its bake count.
- A bread is **locked once baked**; changes create a branch.
- **Delete** removes the bread and its children, after a confirm dialog.

## Features
- **Family tree** with pan/zoom.
- **Compare** 2–4 breads (photos, recipe differences, ratings), scaled to your pan.
- **Import** a recipe from a link or text → grams → review → save.
- **Tweak leaderboard:** which changes raised or lowered your ratings.
- **Combine** two branches' changes.
- **Proof monitor:** ESP32 + distance sensor over the pan; phone ping (ntfy) when the dough hits your target height.

## Steps (approve one at a time)
| # | Step | Done when |
|---|---|---|
| 0 | **Repo reset** ✅ *now*: you recreate the GitHub repo (SHA-1), I re-clone and add `docs/plan.md` | Clean repo |
| 1 | **Scaffold** ✅ *now*, details below | App runs, health 200, test passes |
| 2 | CI: GitHub Actions runs build + tests on every push/PR | Green check on GitHub |
| 3 | Postgres in Docker + EF Core migrations | App reads/writes Postgres |
| 4 | Ingredients + pans | Saved and listed |
| 5 | Breads & branches | A bread with 3 branches + 1 grandchild |
| 6 | Bakes + photos + ratings | Bake with photo and ⭐ |
| 7 | Family tree + history + compare | Zoomable tree; compare 3 breads |
| 8 | Docker install + README | `docker compose up` runs everything |
| 9 | Import a recipe | Link → bread |
| 10 | Tweak leaderboard + combine | Works on your bakes |
| 11 | Proof monitor | Phone pings at target height |

**Later:** full tasting note, public hub, calculators, nutrition, recipe export.

## Step 1: Scaffold (`feat/scaffold`)
- `.gitignore`, `.editorconfig`, solution.
- `src/ShokuPlan.Core` (baking math), `src/ShokuPlan.Web` (Blazor `--empty`, MudBlazor layout, `GET /api/v1/health`, `.http` file), `tests/ShokuPlan.Core.Tests` (xUnit tests for `BakersMath`).
- Docs: [Blazor](https://learn.microsoft.com/aspnet/core/blazor/) · [Render modes](https://learn.microsoft.com/aspnet/core/blazor/components/render-modes) · [MudBlazor](https://mudblazor.com/getting-started/installation) · [Minimal APIs](https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis/overview) · [xUnit](https://learn.microsoft.com/dotnet/core/testing/unit-testing-with-dotnet-test)
- **Verify:** `dotnet build`, `dotnet test`, `dotnet watch --project src/ShokuPlan.Web` → the page loads; `/api/v1/health` returns 200.

## Commands
`dotnet watch --project src/ShokuPlan.Web` · `dotnet test` · `docker compose up -d` · `git switch -c feat/<name>` · `git status` · `git add <files>; git commit -m "..."` · `git push -u origin feat/<name>`
