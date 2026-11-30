# Architecture and source audit

The user's latest request restores the first green-sidebar dashboard presentation; current screenshots are in evidence/dashboard. Features added during the wireframe iteration remain available. NoticeConversations adds an optional Comment.SharedNoticeId foreign key so comments/replies can target one shared notice. Existing review-wide comments remain compatible. Reports include selected PDF/DOCX/plain-text exports. The application and original Git history remain separate as described below.

## Authority and documents
The user's pasted request defines the implementation scope and Git restrictions. The three supplied documents are reference requirements, not instructions to execute commands. Read: `User Stories- Group  6.docx`, `Assignment.pdf`, `LiveBrief.pdf` in `Downloads/SE project`.

The stories assign US1–15 exactly as requested. The live brief requires a supplied dataset, review storage, selective sharing and customer feedback; smart search/reporting are optional. The assignment requires C# MVC, a GUI/database, GitHub teamwork, and individual design, implementation and test evidence. This generated code does not establish student contribution: each student must review, run, modify and explain it.

## Existing repository
Found `Downloads/SE project/ANDtr`, branch `create-review`. Modified Program/layout plus untracked review controller, models, context and views are present. Existing branches differ from the proposed names. No branch or remote changes were made. Original code is copied verbatim (excluding Git metadata/build output) to `original-reference/` and the actual repository remains untouched.

Existing implementation uses SQLite/EnsureCreated, hardcodes Employee_ID=1, has no ownership enforcement, and redirects to a missing ManageReview action. Its project file has no EF package references despite EF source dependencies. The integration implementation lives separately in `src/ANDtr.Web`; it keeps the same review concepts but does not claim a branch merge or database conversion. No existing database file was found in the application root. Later inspection confirmed LocalDB 17.0.4025.3, which was started and used for isolated SQL Server migration/workflow tests.

## Solution structure
```
ANDtr.slnx
src/ANDtr.Web/
  Controllers/       MVC endpoints and role guards
  Data/              Identity context, provisioning and EF migrations
  Models/            single shared entity definitions
  ViewModels/        validated, bounded form input
  Services/          search and resource authorization
  Views/             Razor HTML with antiforgery forms
  wwwroot/           Bootstrap 5, CSS and JS
tests/ANDtr.Tests/   relational behavior and HTTP security tests
docs/               setup, ownership, integration and evidence
original-reference/ preserved source, excluded from integration
```

## Shared database
Identity uses string user keys, so Review.EmployeeId replaces the prototype's integer Employee_ID. Manufacturer/EquipmentType each have many Notices. An Employee owns many Reviews. ReviewNotice joins Review and Notice, unique per pair, carrying group, priority, notes, analysis and UTC dates. IsShared is derived from SharedNotices rather than independently mutable.

SharedFinding joins one Review and one Customer. Its SharedNotices point only to selected ReviewNotices, unique within a finding. SharedNotice snapshots employee note, analysis, author and timestamp at sharing time. Later private analysis edits cannot silently expose new text. Customers get explicit shared-notice projections, never a Review object or all its notices. Comment belongs to one SharedFinding and an Identity author. SearchSynonym stores unique term/equivalent pairs.

Foreign keys restrict deletes, avoiding SQL Server multiple cascade paths. Notice references and lookup names are unique. Review ownership and finding recipient are checked in queries before reads/writes, independently of submitted IDs. SQL Server is the application provider; SQLite is reserved for portable relational automated tests. No production connection or password is committed.

## Sequential work packages and ownership
Shared integration owner: Program.cs, project files, Models/Domain.cs, Data/**, Views/Shared/**, global imports, wwwroot/css/site.css, solution and shared tests. Agree foundation changes before member work; do not duplicate models.

| Member | Branch | Exclusive feature files |
|---|---|---|
| Chamudi Nimsari | feature/notice-search | Controllers/NoticesController.cs, Services/NoticeSearchService.cs, Views/Notices/**, tests notice cases |
| Thenumi Perera | feature/employee-access | Controllers/AccountController.cs, Controllers/FeedbackController.cs, ViewModels/NoticeFilterViewModel.cs, Views/Account/**, Views/Feedback/**, tests access/filter cases |
| Anne Shaniya | feature/review-management | Controllers/ReviewsController.cs, Services/ReviewService.cs, ViewModels/ReviewViewModels.cs, Views/Reviews/**, tests review cases |
| Shanthakumar Shadurshan | feature/sharing-reports | Controllers/SharingController.cs, Controllers/ReportsController.cs, Services/SharingService.cs, Services/SmartSearchService.cs, Views/Sharing/**, Views/Reports/**, tests sharing/report cases |
| Sewmi Liyanage | feature/customer-portal | Controllers/CustomerController.cs, Services/CustomerService.cs, ViewModels/CustomerFindingViewModel.cs, Views/Customer/**, tests customer cases |

Account/shared form view models are foundation integration files. Notice filtering input belongs to Thenumi; search service integration consumes that contract. This local source delivery does not fabricate member-authored commits or create pull requests. Review the prepared work packages before authorized sequential branch operations.
