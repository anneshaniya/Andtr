# ANDtr — Medical Device Safety and Recall Notice Platform

MOD003263 Software Engineering · Group 06

The reviewable integration application is in `src/ANDtr.Web`. The original repository and its uncommitted work in `Downloads/SE project/ANDtr` were not edited. A source reference is retained in `original-reference` (excluded from Git). This workspace is not a Git checkout; no member branches, commits, remotes or PRs have been created.

## Run locally (PowerShell)

Requires .NET SDK 10, SQL Server or SQL Server Express LocalDB, and HTTPS. Run from this folder:

```powershell
dotnet restore ANDtr.slnx
dotnet tool restore
$env:ConnectionStrings__DefaultConnection = 'Server=(localdb)\MSSQLLocalDB;Database=ANDtr_Group06;Trusted_Connection=True;TrustServerCertificate=True'
dotnet ef database update --project src/ANDtr.Web
```

Use the interactive provisioning helper to create your own accounts. It prompts for a password, does not save it, creates the Employee and Customer roles, and refuses to change existing users. Add `-Demo` only if you want fictional teaching notices:

```powershell
.\scripts\Provision-Account.ps1 -Email 'employee@example.test' -DisplayName 'Your name' -Role Employee -Demo
.\scripts\Provision-Account.ps1 -Email 'customer@example.test' -DisplayName 'Customer name' -Role Customer
dotnet run --project src/ANDtr.Web --launch-profile https
```

Open the HTTPS URL printed by ASP.NET Core. If your development certificate is not trusted, use `dotnet dev-certs https --trust`. Authentication cookies intentionally require HTTPS. For a remote SQL Server, set your own connection through environment variables or an approved secret store; do not commit SQL credentials. `TrustServerCertificate=True` above is for local development only.

Provisioning can also run noninteractively with `Provision__Email`, `Provision__Name`, `Provision__Role`, and `Provision__Password` from a secret store, followed by `dotnet run --project src/ANDtr.Web -- --provision`. Clear password environment variables after use. There is no public employee registration or default password. Account recovery/email delivery is outside this implementation.

## Load the supplied dataset

No actual ANDtr notice dataset was supplied among the three documents. Demonstration records are explicitly fictional. Convert the supplied dataset to the shape in `data/notices.example.json`, then run:

```powershell
dotnet run --project src/ANDtr.Web -- --import 'C:\path\to\notices.json'
```

Import accepts a JSON array of 1–10,000 records (10 MB maximum), numeric severity values 1=Low, 2=Medium, 3=High, 4=Critical, and ISO dates. References must be unique. Existing references cause the whole batch to be rejected; the command never overwrites a notice. Manufacturer/equipment lookups are reused by name. Run migrations first. The example is a format illustration, not live recall information.

## Use the application

New customers can [register](https://localhost:7034/Account/Register) with email, password and matching confirmation, then use [Customer login](https://localhost:7034/Account/CustomerLogin). Employees use [Employee login](https://localhost:7034/Account/EmployeeLogin) with administrator-provisioned accounts. Registration always assigns Customer, with no public employee signup. Read [registration details](docs/CUSTOMER_REGISTRATION.md).

Password requirements are displayed before typing and update live as rules are satisfied. Customers see only findings explicitly shared with their authenticated Identity ID. New accounts initially have no findings until an employee shares with them. See the [US1–15 coverage map](docs/USER_STORY_COVERAGE.md).

1. Employee: open **Notice library**, search by keyword/reference and filter by manufacturer, equipment, severity or dates. Sort by date, severity, manufacturer or equipment. Open a notice for full details. Suggested terms are clickable, so typo/synonym expansion is an explicit choice.
2. Create a private review in **Saved reviews**. In the three-panel workspace, switch reviews on the left, edit review details and selected notices in the middle, and search/select notices on the right. **Add selected notices** persists the selection; duplicate selections are ignored.
3. Open **Edit group, priority & analysis** for a selected notice. Save employee comments, findings, group and priority. Reopening a saved review reloads its stored analysis.
4. **Share findings**: choose one customer and selected notices. A timestamped snapshot of those comments/findings is published. Repeat for additional customers or a revised version. Private future edits are not silently shared.
5. Customer: sign in, open **Shared findings**, view the selected notices and author/date, and add comments. Other recipients' findings return 404. Customer routes cannot open employee functionality.
6. Employee: **Customer feedback** shows discussions on your own shared reviews. Respond, return to the workspace to update analysis, or revoke a particular share. Revocation removes that share and its conversation after an explicit POST.
7. The sharing workspace generates real **PDF** or **Word (.docx)** reports for the checked notices, with per-notice employee comment options and a printable preview. Plain text export remains available. Reports are employee-owner-only. The compact PDF writer uses basic Latin text; Word and HTML preview preserve Unicode. Use the preview's print/save-as-PDF for full Unicode output.

## Current interface

At the user's latest request, the first green-sidebar interface has been restored: overview dashboard, compact sign-in, notice cards and top-of-page filters. Reviews, sharing, reports and customer findings use the same teal colours, rounded panels and responsive layout. The features added during the wireframe work remain available. Current screenshots and browser results are in `docs/evidence/dashboard/`; the older wireframe design reference is documented in [WIREFRAMES.md](docs/WIREFRAMES.md).

**Save review** persists group/priority edits. New group assigns an existing notice; rename and drag/drop have editable input alternatives. Removing a shared review notice requires revoking its shares first. Deleting private analysis leaves published customer snapshots intact. Forgot password provides administrator recovery guidance; automated reset emails are not configured.

## Build and tests

```powershell
dotnet build ANDtr.slnx -c Release
dotnet test ANDtr.slnx --logger 'trx;LogFileName=validation.trx' --results-directory TestResults
```

The portable relational and HTTP tests use isolated SQLite databases. SQL Server tests are explicitly skipped unless you set:

```powershell
$env:ANDTR_SQL_TEST_CONNECTION = 'Server=(localdb)\MSSQLLocalDB;Database=master;Trusted_Connection=True;TrustServerCertificate=True'
dotnet test ANDtr.slnx
Remove-Item Env:\ANDTR_SQL_TEST_CONNECTION
```

The SQL Server test creates a uniquely named `ANDtr_Verification_<guid>` database and retains it for inspection. It never selects an existing application database. A SQL login used for these tests needs permission to create a database. No verification database is used by the normal application.

Read [architecture and ownership](docs/ARCHITECTURE.md), [integration commands](docs/GITHUB.md), [member explanations and evidence checklist](docs/MEMBER_GUIDE.md), and [validation evidence](docs/VALIDATION.md). Automated evidence is not evidence of individual student authorship; every member must understand and demonstrate their own contribution.
