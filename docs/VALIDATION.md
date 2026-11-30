# Validation evidence — 13 November 2026

## Executed results

Latest user-story/privacy/password check: **41 automated tests passed**, including two-recipient isolation with forged customer-ID parameters and server rejection of every missing password complexity category. **13 registration/login browser checks passed**, including live checklist updates and customer access restrictions. Release build: **0 warnings, 0 errors**. See USER_STORY_COVERAGE.md and evidence/registration/browser-results.json.

Latest authentication change: **36 automated tests passed**, Release build **0 warnings/errors**. Customer self-registration uses email, password and confirmation with fixed Customer role assignment; employee/customer login pages are separate. See CUSTOMER_REGISTRATION.md and evidence/registration/ for the new browser checks/screenshots. Counts below retain prior UI-iteration history.

Latest UI restoration: the first green-sidebar dashboard, overview, sign-in and notice cards are restored. **29 automated tests passed** and the Release build has **0 warnings/errors**. **10 current-interface Chrome checks passed**, covering overview, sidebar colour, employee login, notice search, review workspace, customer findings, mobile width and JavaScript errors. Current screenshots and checks: [dashboard evidence](evidence/dashboard/browser-results.json). The 16 wireframe browser checks below are historical evidence from the preceding design iteration.

- .NET SDK: 10.0.402; target framework: net10.0.
- Release build: **succeeded, 0 warnings, 0 errors**.
- Automated tests: **29 passed, 0 failed, 0 skipped** in the final wireframe implementation run.
- Browser checks: **16 passed** in installed Chrome. Desktop and 390px layouts were captured and inspected; PDF/Word downloads, report preview, grouped reviews and the complete share/customer-comment/employee-reply workflow succeeded with no JavaScript errors. See [browser results](evidence/wireframes/browser-results.json) and [wireframe mapping](WIREFRAMES.md).
- SQL Server: LocalDB 17.0.4025.3. Both Identity/domain and NoticeConversations migrations applied successfully to an isolated verification database. Search with dates/severity, review creation/selection/analysis, customer sharing/comment and recipient denial ran against SQL Server. The additive conversation migration was also applied to the running local application database.
- Portable tests: real SQLite relational constraints/persistence, plus ASP.NET Core TestServer with real Identity cookie authentication, Razor views and antiforgery middleware.
- Final TRX: [evidence/validation.trx](evidence/validation.trx). Source tests: `tests/ANDtr.Tests`.
- Original repository checked again after implementation: same modified/untracked paths and `create-review` branch; no original files or Git refs changed.

The SQL tests retained uniquely named `ANDtr_Verification_<guid>` databases for inspection. LocalDB remains available. The user's execution request created ANDtr_Group06, provisioned local demo employee/customer accounts with generated passwords, and started the app. Browser testing created clearly fictional reviews/shares/comments in that local database. The original prototype's database and repository were not modified. Passwords are not included in source or screenshots.

## Coverage

| Area | Evidence |
|---|---|
| Search | 5 keyword cases: normal, uppercase, reference, absent, injection-like text |
| Notice details | Lookup information and missing ID |
| Filtering/sorting | Combined manufacturer, equipment, severity, inclusive dates; severity/oldest ordering |
| Review storage | Create, select multiple, deduplicate, update group/priority/analysis, clear tracking and reopen |
| Ownership | Other employee denied review reads, membership/analysis edits and report downloads |
| Sharing | Reject other owner, wrong recipient role, foreign rows; only selected snapshot published |
| Customer privacy | Different recipient cannot list/read/comment; private analysis revision excluded from HTML |
| Comments | Customer feedback and owner reply persist with authors; script text is encoded |
| Revocation | Recipient access and future comments fail after revoke |
| Authentication | Correct/incorrect password, lockout, logout, role restrictions, local return URL |
| CSRF | Authenticated POST without matching token rejected |
| Razor forms | All main employee views render; actual create/add/analysis forms persist blank optional comments safely |
| Smart search | Stored synonym and edit-distance equipment suggestion |
| Import | Successful import reuses lookups; duplicate batch and invalid source URL rejected without partial records |
| SQL Server | Migration and integrated search/review/share/customer-comment flow |
| Schema | Unique review-notice pair and foreign-key violation enforced |
| Wireframe groups | Workspace batch edit, foreign-row rejection, unshared removal and shared-row protection |
| Sharing options | Per-notice comment inclusion and notice-to-finding conversation membership |
| Report formats | PDF and DOCX packages, selected comment inclusion, Unicode Word text; PDFs independently parsed with pypdf |
| Sign-in choice | Wrong account-type selection does not leave an authenticated session |
| Private analysis deletion | Owner-only POST clears private text and preserves published snapshots |

## Changes made following verification

Initial NuGet audit flagged vulnerable transitive PKCS and SQLite native packages. EF/Identity/test packages were aligned to 10.0.13, PKCS explicitly pinned to 10.0.13, and test-only SQLite native library to 3.53.3. The final restore/build emitted no audit warnings. This is evidence of the observed audit result, not a claim of indefinite vulnerability-free dependencies.

HTTP tests initially hit sandbox Windows Event Log/data-protection permissions. The test host now uses console logging and ephemeral test-only data-protection keys; the application retains normal persistent Identity cookie protection. Tests subsequently passed with LocalDB access.

## Limits and remaining team checks

- Chrome automation and screenshot inspection cover desktop and phone layouts, with no horizontal overflow on login, review workspace and customer findings at 390px. A full manual accessibility/assistive-technology audit has not been performed.
- The supplied documents do not contain the real notice dataset. Import format and fictional teaching fixtures are provided; source-data mapping/accuracy is unverified until the actual data is available.
- The original prototype's SQLite data was not migrated. The new SQL Server schema is independently verified, and the original source is preserved.
- Branch splitting, member commits, GitHub PR creation, remote status checks and merges have not been performed. The integration snapshot and prepared PR descriptions need human review and explicit authorization before Git mutations.
- Report export supports PDF, DOCX and plain text. PDF's built-in basic Latin font does not preserve all scripts; use Unicode DOCX or the HTML preview/browser PDF print path for those. Smart search uses synonyms and a bounded vocabulary.
- Tests do not simulate simultaneous employee edits. The team should agree an edit-conflict policy before multi-user production deployment.
- The application implements administrator provisioning, not self-service password recovery/email delivery.

See MEMBER_GUIDE.md for individual demonstration/evidence tasks. No student-specific execution or contribution evidence is fabricated.
