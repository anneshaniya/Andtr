# Shanthakumar Shadurshan

## Assigned user stories

- US10 (optional) — Offer suggestions, similar terms, and typo-tolerant search.
- US11 — Share selected notices and employee comments with a customer.
- US12 (optional) — Generate a findings report.

## Code in this folder

- [SharingController.cs](src/ANDtr.Web/Controllers/SharingController.cs)
- [ReportsController.cs](src/ANDtr.Web/Controllers/ReportsController.cs)
- [SharingService.cs](src/ANDtr.Web/Services/SharingService.cs)
- [SmartSearchService.cs](src/ANDtr.Web/Services/SmartSearchService.cs)
- [ReportDocumentService.cs](src/ANDtr.Web/Services/ReportDocumentService.cs)
- [SmartSearch.cshtml](src/ANDtr.Web/Views/Reviews/SmartSearch.cshtml)
- [Index.cshtml](src/ANDtr.Web/Views/Sharing/Index.cshtml)
- [Index.cshtml](src/ANDtr.Web/Views/Reports/Index.cshtml)
- [Preview.cshtml](src/ANDtr.Web/Views/Reports/Preview.cshtml)

These files match the integrated baseline on GitHub. Use them as your starting reference and edit the same paths in your full repository clone. Copy any file you edited here back to its matching path in the clone before staging.

## Create your branch

```powershell
git clone https://github.com/anneshaniya/Andtr.git ANDtr
cd ANDtr
git switch -c feature/smart-search-sharing-reports origin/main
dotnet restore ANDtr.slnx
```

If you already have an ANDtr clone, run `git fetch origin` there and create the branch from `origin/main`. Use your own GitHub account to authenticate and your own Git author details.

## Test and push your changes

Try a misspelled term, share one of several notices, then preview and download a report. Coordinate the shared finding fields with Sewmi and the SmartSearch action in ReviewsController with Anne.

```powershell
dotnet test ANDtr.slnx --filter 'FullyQualifiedName~SharingRejects|FullyQualifiedName~RevokingAccess|FullyQualifiedName~SmartSearchOffers|FullyQualifiedName~WireframeWorkflowTests'
git status --short
git diff
git add -- src/ANDtr.Web/Controllers/SharingController.cs src/ANDtr.Web/Controllers/ReportsController.cs src/ANDtr.Web/Services/SharingService.cs src/ANDtr.Web/Services/SmartSearchService.cs src/ANDtr.Web/Services/ReportDocumentService.cs src/ANDtr.Web/Views/Reviews/SmartSearch.cshtml src/ANDtr.Web/Views/Sharing/Index.cshtml src/ANDtr.Web/Views/Reports/Index.cshtml src/ANDtr.Web/Views/Reports/Preview.cshtml
git diff --cached --stat
git commit -m "Update smart search sharing reports"
git push -u origin feature/smart-search-sharing-reports
```

Stage only files you intend to change. If the branch has no changes, there is no new commit to make. Open a pull request against `main` after pushing. If you do not have write access, push your branch to your fork and open a pull request from the fork.

[Open the pull request comparison](https://github.com/anneshaniya/Andtr/compare/main...feature/smart-search-sharing-reports?expand=1)

For HTTPS and LocalDB setup, follow the root README in your clone.
