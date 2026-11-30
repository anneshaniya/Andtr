# Customer registration and separate logins

The original green-sidebar program supports customer self-registration. The static UI-Wireframes folder remains drawing documentation, not another application.

## User flow

- Customer registration: https://localhost:7034/Account/Register
- Customer login: https://localhost:7034/Account/CustomerLogin
- Employee login: https://localhost:7034/Account/EmployeeLogin

New customers enter any valid email address, a password and matching confirmation. Passwords must satisfy the existing Identity policy: at least 12 characters, uppercase/lowercase letters, a digit and a non-alphanumeric character. No email-domain allowlist is applied. Existing emails cannot be registered again.

Registration redirects to Customer login. After login, the customer sees their Shared findings dashboard; a new account initially has no findings. Employees can choose the Employee login tab and use an administrator-provisioned account. Public registration cannot create employee accounts, even if a request submits an Employee role value.

## Implementation

AccountController uses UserManager.CreateAsync for password hashing/validation and assigns the fixed Customer role. Account creation and role membership share a database transaction. No registration form field controls roles. Existing Identity tables are reused, so no schema migration is required.

CustomerRegistrationInput validates email, password length and confirmation. Razor forms use the existing antiforgery filter. Login pages submit the chosen account type, which the server verifies before retaining the authenticated session. Customer login defaults to the customer's dashboard; employee login defaults to Overview. Only local return URLs are accepted.

Relevant files: Controllers/AccountController.cs, ViewModels/AccountAndSharingInputs.cs, Views/Account/Register.cshtml, Login.cshtml and Help.cshtml. Tests: tests/ANDtr.Tests/RegistrationTests.cs plus the existing HTTP security tests.

## Validation

The complete automated suite passed 41 tests, including successful registration and role assignment, password hashing, mismatch rejection, invalid email/weak password rejection, duplicate email, CSRF rejection, role-specific pages, two-customer isolation with forged IDs, and each password complexity category. Release build: 0 warnings and 0 errors. The registration page displays a live seven-rule checklist; 13 browser checks passed.

Browser evidence is in evidence/registration/. The browser test creates a random local test customer without storing its password in screenshots, logs or source.

Existing email-based account ownership verification and automated password recovery email are not configured; the help page directs recovery requests to the administrator. This change adds password confirmation, not an email verification service.

Identity reference: [Microsoft ASP.NET Core Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity?view=aspnetcore-10.0).
