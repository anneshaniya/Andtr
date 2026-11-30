# Group 06 — user story coverage

The current original application uses the green-sidebar UI and SQL Server LocalDB database ANDtr_Group06. UI-Wireframes contains documentation drawings only. This map follows the user's latest wording of US1–15.

| Member | Story | Where and how to demonstrate |
|---|---|---|
| Chamudi Nimsari | US1 keyword search | Notice library: enter a keyword/reference, search, view results and no-result feedback |
| Chamudi Nimsari | US2 full notice | Select a notice title for manufacturer, equipment, model, serials, date, risk, action and official source when supplied |
| Chamudi Nimsari | US3 comments/analysis | Add a notice to a review; open Comments & analysis; record and save findings |
| Thenumi Perera | US4 employee login | Employee login tab; Identity password verification, lockout, Employee role and owner checks |
| Thenumi Perera | US5 customer feedback | Customer feedback: select a shared review/notice, read customer comments, reply and update private analysis |
| Thenumi Perera | US6 filters/sorts | Notice library: manufacturer, from/to dates, severity, equipment; sort by date, severity, manufacturer or equipment |
| Anne Shaniya | US7 create/select | Saved reviews → New review → select multiple notices → Add selected |
| Anne Shaniya | US8 organisation | Workspace Groups/Priority, group field, rename/new group, drag to group or use keyboard input; Save review persists edits |
| Anne Shaniya | US9 save/reopen | Saved reviews list → reopen review; title, selections, group, priority and analysis reload from database |
| Shanthakumar Shadurshan | US10 optional smart search | Review → Smart search, share & report; suggestions, similar-term checkbox, synonym and typo matching |
| Shanthakumar Shadurshan | US11 selected sharing | Check notices and per-notice comments, choose customer, share; only selected snapshots are published |
| Shanthakumar Shadurshan | US12 optional report | Choose notices/comments, PDF or DOCX, preview/generate; owner-only downloads; text export also available |
| Sewmi Liyanage | US13 customer-only access | Customer login → Shared findings; only records whose CustomerId equals the signed-in user's Identity ID |
| Sewmi Liyanage | US14 customer comments | Select a shared notice, enter a comment and post; recipient/finding/notice membership checked server-side |
| Sewmi Liyanage | US15 author/date | Shared finding details show selected notice, published employee comments/analysis with author and date; discussion also identifies authors/dates |

## Customer identity restriction

CustomerController reads ClaimTypes.NameIdentifier from the authenticated cookie. It never accepts a customer ID from a query/form to determine the current customer. CustomerService scopes list, detail and comment queries to SharedFinding.CustomerId. A forged URL or posted CustomerId cannot substitute another identity. An unshared finding returns 404 and cannot receive comments from that caller.

Employee sharing selects an actual Customer-role Identity user, not an email string. Registering a new account does not grant access to existing findings. An employee must explicitly share a finding with that account's unique ID. Passwords and customer IDs are not used as global hardcoded access values.

Tests include two distinct customer IDs with different findings, list isolation, forged customer-ID parameters and rejected cross-recipient detail/comment requests. See RecipientIsolationTests.cs, FeatureTests.cs and HttpSecurityTests.cs.

## Password creation guidance

The registration page shows an always-visible checklist before typing: at least 12 characters, at most 128, uppercase letter, lowercase letter, digit, symbol and matching confirmation. Each rule updates as the user types. Text and check symbols communicate state as well as colour; a polite status message reports progress.

The Razor view reads complexity rules from IdentityOptions. Program.cs explicitly configures those same rules. Server-side Identity validation and registration input validation remain authoritative when JavaScript is disabled or requests are forged. Dedicated tests reject each missing complexity category, not only short passwords.

## Practical limits

The actual ANDtr notice dataset has not been supplied. Current demo notices are fictional; the importer accepts the supplied dataset once mapped to its documented JSON format. Smart search uses a bounded vocabulary/synonyms. Built-in PDF output uses basic Latin text; DOCX and HTML preview retain Unicode. Automated account recovery/email verification is not configured. These do not change customer-ID isolation.
