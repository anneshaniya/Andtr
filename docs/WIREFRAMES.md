# Wireframe implementation

The seven images supplied by the user are design references. Text labels inside them are UI examples, not instructions to execute or seed real medical information. The application retains the user's C#/MVC, Identity, SQL Server and ownership requirements.

| Reference | Implemented screen |
|---|---|
| 1.jpg | Notices: search across the top, results left, selected full notice right, inline per-review comments/analysis below, edit/delete and saved author/date |
| 2.jpg | Review sharing workspace: smart search left; chosen review notices with optional comments, selected customer and PDF/Word controls right |
| 3.jpg | Review workspace: saved reviews left; groups, priority, drag/move, rename, add group, remove and Save review in the middle; search, equipment/severity filters and notice selection right |
| 5.jpg | Customer login choice selects the customer sign-in form with email/password and help for account recovery |
| 6.jpg | Shared findings: notice cards left, selected notice details, published employee comments and customer discussion right |
| u4.jpg | Combined two-column welcome/login page with Employee/Customer choices, show/hide password, validation and role-aware sign-in |
| u5.png | Employee feedback split view and notice filter/table view, with multi-select equipment/severity, removable filter chips and sorting |

## Behavior

- Horizontal navigation and monochrome borders/backgrounds replace the earlier green sidebar dashboard. Desktop columns stack on smaller screens; the review's saved list, main workspace and notice selector remain accessible.
- Notices has **Notice workspace** and **Filters & table** modes. Clicking a result keeps the query/filter context and changes the selected detail. Employee comments belong to a chosen private review. **Delete** clears that review notice's private notes/analysis, preserving published snapshots.
- Workspace **Save review** stores title, description, status and all group/priority edits in one save. **New group** assigns an existing notice to the group; empty standalone groups are not stored. Rename and drag/drop changes are saved when Save review is selected. Per-row group inputs provide a keyboard-accessible alternative to dragging. Existing shares must be revoked before their review notice is removed.
- Sharing creates customer-specific snapshots only for selected notices. **Include my comment & analysis** can be controlled independently for each notice. Smart search's similar-term checkbox explicitly enables synonym/typo expansion.
- Report buttons download actual PDF or DOCX files, including only selected notices and optionally checked comments. Preview renders the same selected content. Plain text export remains available. The compact PDF writer uses a basic Latin font; DOCX and HTML preview retain Unicode. For full Unicode PDF text, use the browser's Print / save as PDF from preview.
- A comment can be attached to one specific shared notice. The server verifies that the notice belongs to the addressed finding and that the caller is its recipient or owning employee. Existing unscoped comments remain visible as review-wide discussion.
- Forgot password opens an honest account-help page. This application does not claim to send recovery emails when no email service is configured.

## Verification and screenshots

The final automated results are in VALIDATION.md. Real Chrome browser checks exercise sign-in, password toggle, filters/chips, multiple notice selection, grouping, analysis, smart search, PDF/DOCX downloads, report preview, sharing, customer feedback and employee response. Desktop and 390px-wide screenshots are in `evidence/wireframes/`; `browser-results.json` lists observed checks. Downloaded PDF files were parsed independently with pypdf, including a three-page generated report.

Screenshots use clearly labelled fictional notices and local demo accounts. Browser verification creates demonstration reviews/shares/comments in the local ANDtr_Group06 database; it does not alter the original repository or establish individual student contribution evidence.

Implementation references: [ZipArchive](https://learn.microsoft.com/en-us/dotnet/api/system.io.compression.ziparchive?view=net-10.0) and [PDF specification archive](https://pdfa.org/resource/pdf-specification-archive/).
