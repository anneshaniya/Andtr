# Member explanations and individual testing evidence

## Exact ownership

Paths are relative to `src/ANDtr.Web`, unless specified otherwise. `Models/Domain.cs` contains every entity once and belongs to the shared foundation. The agreed shared schema takes precedence over creating suggested duplicate files such as Models/Review.cs.

| Member | Files to explain |
|---|---|
| Chamudi | Controllers/NoticesController.cs; Services/NoticeSearchService.cs; Views/Notices/Index.cshtml, Details.cshtml, Analysis.cshtml |
| Thenumi | Controllers/AccountController.cs, FeedbackController.cs; ViewModels/NoticeFilterViewModel.cs; Views/Account/Login.cshtml, Denied.cshtml; Views/Feedback/Index.cshtml |
| Anne | Controllers/ReviewsController.cs; Services/ReviewService.cs; ViewModels/ReviewViewModels.cs; Views/Reviews/Index.cshtml, Create.cshtml, Edit.cshtml |
| Shadurshan | Controllers/SharingController.cs, ReportsController.cs; Services/SharingService.cs, SmartSearchService.cs, ReportDocumentService.cs; Views/Sharing/Index.cshtml; Views/Reports/Index.cshtml, Preview.cshtml |
| Sewmi | Controllers/CustomerController.cs; Services/CustomerService.cs; ViewModels/CustomerFindingViewModel.cs; Views/Customer/Dashboard.cshtml, Details.cshtml |

Details/Reopen uses the same review Edit workspace view, and SharedFindings uses the same customer Dashboard view to avoid duplicate templates. Every module must understand its shared entity/DTO contracts as well as its own files.

## What each member should explain

**Chamudi:** MVC binds bounded search/filter input; the service builds a parameterized EF query and applies deterministic sorting/paging. Details includes manufacturer/equipment lookups. Analysis refers to a ReviewNotice, so private comments belong to a review rather than a globally visible notice. The review owner is checked before reading or saving analysis.

**Thenumi:** Identity hashes/verifies passwords and creates an encrypted authentication cookie. PasswordSignInAsync enables lockout after five failures. Role attributes distinguish employee/customer functions; role checks are separate from resource ownership. Global AutoValidateAntiforgeryToken rejects unsafe requests without matching cookie/form tokens. Login return URLs must be local. Filters compose on a single IQueryable; invalid enum/date/sort inputs are validated. Customer replies are restricted to the employee who owns the source review.

**Anne:** Review is the parent; ReviewNotice is the junction entity with per-review notes, group and priority. Creation uses the authenticated Identity key, never a submitted employee ID. All reads/updates scope to that key. Adding notices validates IDs, ignores duplicates and persists changes with EF. Reopening reloads data from the database. The unique ReviewId/NoticeId index enforces one selection per review. Organising a notice updates both its timestamp and its review timestamp.

**Shadurshan:** A share creates a finding for one customer, verifies the owner and selected row membership, and snapshots only the selected rows and checked comments/analysis. Later private analysis edits cannot alter an existing published snapshot. Sharing again creates a new version/conversation. Revocation removes that individual share and comments. Smart search uses synonyms and a bounded equipment vocabulary with edit distance; similar-term expansion requires the explicit checkbox. Reports enforce ownership and selected-row membership, then export PDF, DOCX or plain text. Word/HTML preserve Unicode; the compact PDF writer uses a basic Latin font. Explain document packaging, safe text escaping and the independent PDF parse evidence.

**Sewmi:** List/detail/comment queries include the authenticated CustomerId. Guessing another finding ID yields 404. The detail query projects a customer DTO with public notice data and shared snapshots, excluding private review analysis, owner entities and account fields. Razor encodes comments; raw HTML is never rendered. The shared snapshot shows employee author/date and the conversation displays comment author/date. Customer requests cannot use employee controllers.

## Individual evidence checklist

For each checkbox, record date, commit/PR (after your own reviewed work), environment, expected result, actual result, and screenshot or TRX/test name. The following are tasks to perform, not a claim that a student has completed them.

### Chamudi — US1–3
- [ ] Search exact/mixed-case keyword and reference; show no-result handling and a SQL-like input treated as text.
- [ ] Open notice details, including manufacturer, model, hazard, action and date.
- [ ] Add analysis from a selected review notice; reopen it and verify persistence.
- [ ] Demonstrate other employees cannot read or change that private analysis.
- [ ] Explain KeywordSearchMatchesContentWithoutSqlInjection and NoticeDetailsContainsRelatedInformation.

### Thenumi — US4–6
- [ ] Sign in successfully; reject a wrong password; demonstrate account lockout and POST logout.
- [ ] Show combined manufacturer/equipment/date/severity filters and each sort option.
- [ ] Show only feedback on your own shared reviews; reply and update analysis.
- [ ] Demonstrate missing antiforgery token rejection and customer route separation.
- [ ] Explain FiltersCombineAndSortBySeverityAndDate and the HTTP authentication tests.

### Anne — US7–9
- [ ] Create a titled review with description; verify required title and length constraints.
- [ ] Select multiple notices; submit a duplicate and show no duplicate junction row.
- [ ] Change group/priority/comment/analysis; save and reopen after a fresh session.
- [ ] Demonstrate employee B cannot open employee A's review by ID.
- [ ] Explain ReviewPersistsAndReopensWithGroupsPriorityAndAnalysis and the FK/unique index test.

### Shadurshan — US10–12
- [ ] Demonstrate synonym and typo suggestions, then explicitly run the chosen suggestion.
- [ ] Share only one of two selected review notices with customer A.
- [ ] Reject a foreign review row and an employee recipient.
- [ ] Update private analysis; show the old snapshot is unchanged; share again intentionally.
- [ ] Download the owner-only report, then revoke one customer's share.
- [ ] Explain SharingRejectsForeignNoticesAndEmployeeRecipients and revocation tests.

### Sewmi — US13–15
- [ ] Sign in as two different customers; prove each sees only their own findings.
- [ ] Open shared full notice information and employee snapshot author/date.
- [ ] Add a valid comment and see it after reload, including author/date.
- [ ] Reject an empty/overlength comment; demonstrate encoded script-like text.
- [ ] Guess another customer's finding ID and attempt a comment; both must fail.
- [ ] Explain RenderedCustomerPageDoesNotLeakPrivateRevisionAndEscapesComments.

## Shared integration checks still requiring human evidence
- [ ] Each member explains and modifies a small part of their code independently.
- [ ] Actual supplied dataset mapped/imported and verified against source records.
- [ ] Review the saved desktop/phone browser evidence yourself, then demonstrate tablet behavior and keyboard navigation.
- [ ] Real browser employee → review → share → customer comment → employee response demonstration.
- [ ] Approved member commits, reviewed PRs, merge conflict resolution and final demo evidence.

Automated tests use isolated data; they do not substitute for these individual/manual checks.
