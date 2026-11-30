# GitHub integration — commands for team review

These commands are prepared instructions, not executed actions. The real repository is on `create-review` with uncommitted changes. Do not switch it, stash another member's work, reset, clean, or overwrite it. No automatic commits/pushes/merges are authorized. Obtain confirmation for the intended checkout, base branch and shared integration plan before performing Git mutations.

## Prepare the shared foundation

Have the current owner finish and commit their existing work themselves. Alternatively use a separate clean checkout/worktree after explicit approval. The repository's default remote branch is `master`, not `main`; verify it again before starting:

```powershell
git status --short
git branch -a
git remote -v
```

Proposed branch: `integration/group06-platform`. Build the foundation from the approved clean base. Bring in solution/project files, Program.cs, Models/Domain.cs, Data/** including migrations/import/provisioning, ViewModels/AccountAndSharingInputs.cs, shared layout/imports, CSS/Bootstrap, scripts, tests/Scenario.cs, tests/FoundationTests.cs, and shared documentation. Agree shared DTO contracts and DI registrations before the feature PRs. Remove references to absent services in the intermediate foundation if splitting this integration snapshot into commits.

The delivered source is an integrated review snapshot, not five independently committed branches. A foundation-only intermediate commit must build before feature work starts. The current application uses a separate `src/ANDtr.Web` project; agree which old project is retired during final integration. Never run both contexts against the old SQLite database or copy in duplicate model types. No automated migration of existing prototype data is included.

After reviewing the concrete file changes, the team member runs their own `git add <their-paths>` and `git commit`. Do not stage another person's files with `git add .`.

## Each member's working branch

Only run from a clean checkout and only after the shared integration branch has been approved and pushed by its owner:

```powershell
git fetch origin
git switch -c feature/notice-search origin/integration/group06-platform
# Chamudi: Controllers/NoticesController.cs, Services/NoticeSearchService.cs, Views/Notices/**
# Integrate Thenumi's filter contract and Anne's review service contract before validation.
dotnet test ANDtr.slnx
git diff --check
# Review changes, stage only your paths, then commit yourself.
git push -u origin feature/notice-search
gh pr create --base integration/group06-platform --head feature/notice-search --title 'Add employee notice search and analysis' --body-file docs/pr/notice-search.md
```

Repeat from a separate clean checkout or after completing the previous work. Exact remaining branches/PR commands:

```powershell
git switch -c feature/employee-access origin/integration/group06-platform
# Thenumi: AccountController, FeedbackController, NoticeFilterViewModel, Views/Account, Views/Feedback
# Review, test, stage and commit your changes before pushing.
git push -u origin feature/employee-access
gh pr create --base integration/group06-platform --head feature/employee-access --title 'Add Identity login, filters and customer feedback' --body-file docs/pr/employee-access.md

git switch -c feature/review-management origin/integration/group06-platform
# Anne: ReviewsController, ReviewService, ReviewViewModels, Views/Reviews
# Review, test, stage and commit your changes before pushing.
git push -u origin feature/review-management
gh pr create --base integration/group06-platform --head feature/review-management --title 'Add private saved reviews and workspace' --body-file docs/pr/review-management.md

git switch -c feature/sharing-reports origin/integration/group06-platform
# Shadurshan: SharingController, ReportsController, SharingService, SmartSearchService, Views/Sharing, Views/Reports
# Review, test, stage and commit your changes before pushing.
git push -u origin feature/sharing-reports
gh pr create --base integration/group06-platform --head feature/sharing-reports --title 'Add selective customer sharing and review reports' --body-file docs/pr/sharing-reports.md

git switch -c feature/customer-portal origin/integration/group06-platform
# Sewmi: CustomerController, CustomerService, CustomerFindingViewModel, Views/Customer
# Review, test, stage and commit your changes before pushing.
git push -u origin feature/customer-portal
gh pr create --base integration/group06-platform --head feature/customer-portal --title 'Add private customer findings and comments' --body-file docs/pr/customer-portal.md
```

These are command recipes for separate work packages; do not paste them as one branch-switching script. Each member must run the full test suite and attach their own evidence before requesting review. The feature test files currently contain combined integration tests; coordinate edits to those files through the integration owner rather than concurrent overwrites.

## Combine branches

1. Approve the foundation first. All feature branches target the shared integration branch. Set reviewer approval and build/test status checks on that branch in GitHub.
2. Agree service/DTO contracts and merge reviewed PRs sequentially: employee access/filter contract, review service/workspace, notice search/analysis, sharing/feedback integration, customer portal. Cross-module contracts in this integrated snapshot require coordinated staging or temporary interfaces during the split; these PRs are not independently deployable without their dependencies.
3. After each approved merge, update remaining branches from the integration branch only from clean working trees. Resolve shared model/context conflicts once through the integration owner; do not create duplicate entities or competing initial migrations.
4. Run restore, Release build, SQLite/HTTP tests and the opt-in SQL Server migration/workflow test. Manually demonstrate employee A/B and customer A/B access isolation, mobile layout and the full review/share/comment cycle.
5. Prepare one final integration PR targeting the repository's confirmed default branch. A human reviewer decides whether to merge. Never push directly to `main` or `master`.

## Source references used during implementation

- [Microsoft Identity documentation](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity?view=aspnetcore-10.0) supports the Identity login/user/role foundation.
- [Microsoft SQL Server EF provider](https://learn.microsoft.com/en-us/ef/core/providers/sql-server/) documents provider setup.
- [EF Core 10.0.13 package](https://www.nuget.org/packages/Microsoft.EntityFrameworkCore/10.0.13), [PKCS 10.0.13](https://www.nuget.org/packages/System.Security.Cryptography.Pkcs/10.0.13), and [SQLite native package](https://www.nuget.org/packages/SQLitePCLRaw.lib.e_sqlite3/3.53.3) were checked when resolving NuGet audit findings.
