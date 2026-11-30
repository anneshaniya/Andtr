# Sewmi Liyanage

## Assigned user stories

- US13 — Sign in as a customer and see only findings shared with that account.
- US14 — Comment on a shared finding.
- US15 — View shared notices and employee comments with author and date.

## Code in this folder

- [CustomerController.cs](src/ANDtr.Web/Controllers/CustomerController.cs)
- [CustomerService.cs](src/ANDtr.Web/Services/CustomerService.cs)
- [CustomerFindingViewModel.cs](src/ANDtr.Web/ViewModels/CustomerFindingViewModel.cs)
- [Dashboard.cshtml](src/ANDtr.Web/Views/Customer/Dashboard.cshtml)
- [Details.cshtml](src/ANDtr.Web/Views/Customer/Details.cshtml)
- [RecipientIsolationTests.cs](tests/ANDtr.Tests/RecipientIsolationTests.cs)

These files match the integrated baseline on GitHub. Use them as your starting reference and edit the same paths in your full repository clone. Copy any file you edited here back to its matching path in the clone before staging.

## Create your branch

```powershell
git clone https://github.com/anneshaniya/Andtr.git ANDtr
cd ANDtr
git switch -c feature/customer-portal origin/main
dotnet restore ANDtr.slnx
```

If you already have an ANDtr clone, run `git fetch origin` there and create the branch from `origin/main`. Use your own GitHub account to authenticate and your own Git author details.

## Test and push your changes

Use two customer accounts to verify recipient isolation, then view the employee author and date and post a comment. Coordinate customer login changes in AccountController and Login.cshtml with Thenumi.

```powershell
dotnet test ANDtr.slnx --filter 'FullyQualifiedName~RecipientIsolationTests|FullyQualifiedName~CustomerSeesOnlySelectedSnapshot'
git status --short
git diff
git add -- src/ANDtr.Web/Controllers/CustomerController.cs src/ANDtr.Web/Services/CustomerService.cs src/ANDtr.Web/ViewModels/CustomerFindingViewModel.cs src/ANDtr.Web/Views/Customer/Dashboard.cshtml src/ANDtr.Web/Views/Customer/Details.cshtml tests/ANDtr.Tests/RecipientIsolationTests.cs
git diff --cached --stat
git commit -m "Update customer portal"
git push -u origin feature/customer-portal
```

Stage only files you intend to change. If the branch has no changes, there is no new commit to make. Open a pull request against `main` after pushing. If you do not have write access, push your branch to your fork and open a pull request from the fork.

[Open the pull request comparison](https://github.com/anneshaniya/Andtr/compare/main...feature/customer-portal?expand=1)

For HTTPS and LocalDB setup, follow the root README in your clone.
