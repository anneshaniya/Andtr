# Anne Shaniya

## Assigned user stories

- US7 — Create a review and select notices.
- US8 — Organise notices by group or priority.
- US9 — Save a review and reopen it from the saved list.

## Code in this folder

- [ReviewsController.cs](src/ANDtr.Web/Controllers/ReviewsController.cs)
- [ReviewService.cs](src/ANDtr.Web/Services/ReviewService.cs)
- [ReviewViewModels.cs](src/ANDtr.Web/ViewModels/ReviewViewModels.cs)
- [Index.cshtml](src/ANDtr.Web/Views/Reviews/Index.cshtml)
- [Create.cshtml](src/ANDtr.Web/Views/Reviews/Create.cshtml)
- [Edit.cshtml](src/ANDtr.Web/Views/Reviews/Edit.cshtml)
- [WireframeWorkflowTests.cs](tests/ANDtr.Tests/WireframeWorkflowTests.cs)

These files match the integrated baseline on GitHub. Use them as your starting reference and edit the same paths in your full repository clone. Copy any file you edited here back to its matching path in the clone before staging.

## Create your branch

```powershell
git clone https://github.com/anneshaniya/Andtr.git ANDtr
cd ANDtr
git switch -c feature/review-management origin/main
dotnet restore ANDtr.slnx
```

If you already have an ANDtr clone, run `git fetch origin` there and create the branch from `origin/main`. Use your own GitHub account to authenticate and your own Git author details.

## Test and push your changes

Create a review, select several notices, assign group and priority, save, then reopen it. Coordinate the analysis entry point with Chamudi and Smart Search actions with Shadurshan.

```powershell
dotnet test ANDtr.slnx --filter 'FullyQualifiedName~ReviewPersistsAndReopens|FullyQualifiedName~OtherEmployeeCannotReadOrModifyReview|FullyQualifiedName~WireframeWorkflowTests'
git status --short
git diff
git add -- src/ANDtr.Web/Controllers/ReviewsController.cs src/ANDtr.Web/Services/ReviewService.cs src/ANDtr.Web/ViewModels/ReviewViewModels.cs src/ANDtr.Web/Views/Reviews/Index.cshtml src/ANDtr.Web/Views/Reviews/Create.cshtml src/ANDtr.Web/Views/Reviews/Edit.cshtml tests/ANDtr.Tests/WireframeWorkflowTests.cs
git diff --cached --stat
git commit -m "Update review management"
git push -u origin feature/review-management
```

Stage only files you intend to change. If the branch has no changes, there is no new commit to make. Open a pull request against `main` after pushing. If you do not have write access, push your branch to your fork and open a pull request from the fork.

[Open the pull request comparison](https://github.com/anneshaniya/Andtr/compare/main...feature/review-management?expand=1)

For HTTPS and LocalDB setup, follow the root README in your clone.
