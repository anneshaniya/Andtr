# Thenumi Perera

## Assigned user stories

- US4 — Give authorised employees a login.
- US5 — Read customer comments, reply, and update analysis.
- US6 — Filter and sort notices by manufacturer, date, severity, and equipment type.

## Code in this folder

- [AccountController.cs](src/ANDtr.Web/Controllers/AccountController.cs)
- [FeedbackController.cs](src/ANDtr.Web/Controllers/FeedbackController.cs)
- [NoticeFilterViewModel.cs](src/ANDtr.Web/ViewModels/NoticeFilterViewModel.cs)
- [Login.cshtml](src/ANDtr.Web/Views/Account/Login.cshtml)
- [Denied.cshtml](src/ANDtr.Web/Views/Account/Denied.cshtml)
- [Index.cshtml](src/ANDtr.Web/Views/Feedback/Index.cshtml)
- [FeedbackTests.cs](tests/ANDtr.Tests/FeedbackTests.cs)

These files match the integrated baseline on GitHub. Use them as your starting reference and edit the same paths in your full repository clone. Copy any file you edited here back to its matching path in the clone before staging.

## Create your branch

```powershell
git clone https://github.com/anneshaniya/Andtr.git ANDtr
cd ANDtr
git switch -c feature/employee-access-feedback-filters origin/main
dotnet restore ANDtr.slnx
```

If you already have an ANDtr clone, run `git fetch origin` there and create the branch from `origin/main`. Use your own GitHub account to authenticate and your own Git author details.

## Test and push your changes

Sign in as an employee, combine filters and change the sort order, then reply to a customer comment. Coordinate filter logic and markup with Chamudi, and customer login changes with Sewmi.

```powershell
dotnet test ANDtr.slnx --filter 'FullyQualifiedName~HttpSecurityTests|FullyQualifiedName~FeedbackTests|FullyQualifiedName~FiltersCombineAndSortBySeverityAndDate'
git status --short
git diff
git add -- src/ANDtr.Web/Controllers/AccountController.cs src/ANDtr.Web/Controllers/FeedbackController.cs src/ANDtr.Web/ViewModels/NoticeFilterViewModel.cs src/ANDtr.Web/Views/Account/Login.cshtml src/ANDtr.Web/Views/Account/Denied.cshtml src/ANDtr.Web/Views/Feedback/Index.cshtml tests/ANDtr.Tests/FeedbackTests.cs
git diff --cached --stat
git commit -m "Update employee access feedback filters"
git push -u origin feature/employee-access-feedback-filters
```

Stage only files you intend to change. If the branch has no changes, there is no new commit to make. Open a pull request against `main` after pushing. If you do not have write access, push your branch to your fork and open a pull request from the fork.

[Open the pull request comparison](https://github.com/anneshaniya/Andtr/compare/main...feature/employee-access-feedback-filters?expand=1)

For HTTPS and LocalDB setup, follow the root README in your clone.
