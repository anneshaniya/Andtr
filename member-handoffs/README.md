# ANDtr Group 06 member handoffs

Each folder contains the source files for one member, the three assigned stories from the Group 06 document, focused test commands, and instructions for pushing a feature branch.

All branches start from the integrated GitHub `main` branch. The code copies come from baseline commit `f604d3c`. Build and test in a full clone so the shared dependencies are available.

| Member | Stories | Feature branch |
| --- | --- | --- |
| [Chamudi Nimsari](01-chamudi-nimsari/README.md) | US1–3 | `feature/notice-search-analysis` |
| [Thenumi Perera](02-thenumi-perera/README.md) | US4–6 | `feature/employee-access-feedback-filters` |
| [Anne Shaniya](03-anne-shaniya/README.md) | US7–9 | `feature/review-management` |
| [Shanthakumar Shadurshan](04-shanthakumar-shadurshan/README.md) | US10–12 | `feature/smart-search-sharing-reports` |
| [Sewmi Liyanage](05-sewmi-liyanage/README.md) | US13–15 | `feature/customer-portal` |

## Shared code

- Notice search and filter UI/query logic spans Chamudi and Thenumi. The canonical controller, search service and notice view are in Chamudi’s folder. Thenumi owns the filter model and coordinates edits to those shared files.
- Employee and customer sign-in use the same AccountController and login view. Thenumi has the canonical copies. Sewmi owns customer-portal behavior after sign-in.
- Smart search has an entry action in Anne’s ReviewsController and its own Razor page in Shadurshan’s folder.
- Program.cs, the domain model, EF context and migrations, AccountAndSharingInputs.cs, common layout, CSS, JavaScript and cross-feature tests stay in the full repo. Coordinate shared changes before staging them.

The group document supplied the names and story assignments. The folder layout, file ownership and branch names follow the integrated source and are provided here for handoff.

## If you need to use a fork

Open the team repository on GitHub and select **Fork**. If you already cloned the team repository and created your assigned branch, run the following from that clone after committing your changes. Replace YOUR-USERNAME with your GitHub username.

```powershell
git remote add my-fork https://github.com/YOUR-USERNAME/Andtr.git
git push -u my-fork HEAD
```

On GitHub, open a pull request with anneshaniya/Andtr as the base repository, main as the base branch, and your assigned feature branch on your fork as the compare branch.
