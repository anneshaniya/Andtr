# Chamudi Nimsari

## Assigned user stories

- US1 — Search notices by keyword or reference.
- US2 — Open the full notice.
- US3 — Save comments and analysis for selected notices.

## Code in this folder

- [NoticesController.cs](src/ANDtr.Web/Controllers/NoticesController.cs)
- [NoticeSearchService.cs](src/ANDtr.Web/Services/NoticeSearchService.cs)
- [Index.cshtml](src/ANDtr.Web/Views/Notices/Index.cshtml)
- [Details.cshtml](src/ANDtr.Web/Views/Notices/Details.cshtml)
- [Analysis.cshtml](src/ANDtr.Web/Views/Notices/Analysis.cshtml)

These files match the integrated baseline on GitHub. Use them as your starting reference and edit the same paths in your full repository clone. Copy any file you edited here back to its matching path in the clone before staging.

## Create your branch

```powershell
git clone https://github.com/anneshaniya/Andtr.git ANDtr
cd ANDtr
git switch -c feature/notice-search-analysis origin/main
dotnet restore ANDtr.slnx
```

If you already have an ANDtr clone, run `git fetch origin` there and create the branch from `origin/main`. Use your own GitHub account to authenticate and your own Git author details.

## Test and push your changes

Search a keyword, open a result, then save and reopen an analysis from a review. Coordinate changes to keyword/filter composition with Thenumi.

```powershell
dotnet test ANDtr.slnx --filter 'FullyQualifiedName~KeywordSearchMatchesContent|FullyQualifiedName~NoticeDetailsContainsRelatedInformation'
git status --short
git diff
git add -- src/ANDtr.Web/Controllers/NoticesController.cs src/ANDtr.Web/Services/NoticeSearchService.cs src/ANDtr.Web/Views/Notices/Index.cshtml src/ANDtr.Web/Views/Notices/Details.cshtml src/ANDtr.Web/Views/Notices/Analysis.cshtml
git diff --cached --stat
git commit -m "Update notice search analysis"
git push -u origin feature/notice-search-analysis
```

Stage only files you intend to change. If the branch has no changes, there is no new commit to make. Open a pull request against `main` after pushing. If you do not have write access, push your branch to your fork and open a pull request from the fork.

[Open the pull request comparison](https://github.com/anneshaniya/Andtr/compare/main...feature/notice-search-analysis?expand=1)

For HTTPS and LocalDB setup, follow the root README in your clone.
