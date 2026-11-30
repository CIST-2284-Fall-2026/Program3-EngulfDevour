# Engulf & Devour Accounting Toolkit

The Engulf & Devour Accounting Toolkit is an interactive Blazor Server
application for .NET 10. It includes a Future Value Calculator, a Reserve
Study Inventory, and a Balance Sheet Builder.

## Run locally

Install the .NET 10 SDK. From the folder containing `EngulfDevour.sln`, run:

```powershell
dotnet run --project .\EngulfDevour
```

Open the localhost URL printed in the terminal. In Visual Studio, open
`EngulfDevour.sln` and run the `EngulfDevour` startup project.

## Page map

| Route | Purpose |
| --- | --- |
| `/` | Public home page. |
| `/contact` | Public form for submitting a contact message. |
| `/contact-submissions` | View saved contact messages after signing in. |
| `/future-value` | Calculate compound interest and projected account balance. |
| `/reserve-study` | Edit the component inventory, project 30 years of expenditures, estimate a monthly HOA fee per unit, and import or export inventory CSV. |
| `/balance-sheet` | Edit assets and liabilities, view totals and equity, export a Word balance sheet, and view the filename and upload time for a selected Word document. |

## Assignment 4 — Components and state

| Component | Responsibility |
| --- | --- |
| `FutureValueInputs` | Collects calculator inputs and requests calculation or clearing. |
| `FutureValueResults` | Displays the calculated balance and interest. |
| `BalanceSheetList` | Displays asset or liability rows and raises add, edit, and remove requests. |
| `BalanceSheetItemDialog` | Edits a draft entry and raises save or cancel. |
| `ReserveStudyFilters` | Displays the unit count and raises changes. |
| `ReserveItemList` | Displays inventory rows and raises add, edit, and remove requests. |
| `ReserveItemDialog` | Edits a draft component and raises save or cancel. |
| `MonthlyTotalsChart` | Displays the 30-year annual expenditure series. The recommended fee is monthly. |

The routed pages pass state to child components through parameters. Child
components use `EventCallback` to request changes. The edit dialogs work with
draft copies, so canceling a dialog discards its pending edits.

## Assignment 5 — SQLite persistence

Assignment 5 moves Balance Sheet entries and Reserve Study inventory from
in-memory lists to a local SQLite database. The pages call
`AccountingDataService` for asynchronous data access. The service uses
`AppDbContext` to load, add, update, and delete records.

- `BalanceSheetItems` stores the ID, category, name, and amount for each asset
  or liability.
- `ReserveItems` stores the ID, name, amount, frequency, optional day of month,
  and useful life. The existing Reserve Study form uses the amount as the
  replacement cost. Useful life supports the existing projection and CSV format.

The database file is `EngulfDevour/App_Data/ed-toolkit.db`. The application
creates the directory and applies pending EF Core migrations automatically
at startup. The migration source files are committed, and Git ignores the
local database.

### Migration commands

Restore the repository's EF Core command-line tool from the solution folder:

```powershell
dotnet tool restore
```

The initial migration was generated with:

```powershell
dotnet tool run dotnet-ef migrations add InitialAccountingSchema --project .\EngulfDevour\EngulfDevour.csproj --startup-project .\EngulfDevour\EngulfDevour.csproj --output-dir Data/Migrations
```

The generated migration and model snapshot are in
`EngulfDevour/Data/Migrations`.

## Assignment 6 — Authentication

ASP.NET Core Identity uses an application cookie and stores accounts in
the same SQLite database as the accounting tools. The app applies the
Identity migration at startup.

To set up a test user, run the app and choose **Create account**. Use
`tester@example.test` with a local password that meets the on-screen
Identity password requirements. Registration signs you in. After logging
out you can use the same credentials on **Login**.

The home page, contact form, and account forms are public. Future Value,
Balance Sheet, Reserve Study, and Contact Submissions require sign-in. If an anonymous user
requests a protected page, sign-in returns them to that page. Logout
returns to the public home page.

### Contact submissions

The contact form validates name, email, subject, and message before saving
through `ContactService`. The `ContactSubmissions` table is in the existing
SQLite database and is created by the startup migration. Signed-in users
can view the saved messages at `/contact-submissions` after a restart.

## File formats

The reserve inventory CSV uses the headers `Component Name`, `Useful Life`,
and `Replacement Cost`. Column order is flexible. Use whole years of at
least 1 and nonnegative costs with a period as the decimal separator. The
CSV size limit is 256 KB. After the imported rows validate, the app replaces
the saved inventory in one database transaction.

The app generates CSV and Word exports for browser download. Selecting a
`.docx` file displays its filename and upload time in UTC. The app keeps
that information for the current page session.

## Testing

Run the automated tests from the solution folder:

```powershell
dotnet test .\EngulfDevour.sln
```

The existing tests cover future-value calculations and reserve projections.
To check database persistence in the browser, create an asset and a reserve
component, stop and restart the app, and verify that both entries reload.
Then edit and delete the test entries to check those operations.

## AI usage disclosure

I used ChatGPT and OpenAI Codex to help develop and review the toolkit's
pages, calculations, file features, tests, and component refactor. For
Assignment 5, I used ChatGPT to help write the EF Core persistence service,
connect the existing pages to SQLite, troubleshoot the migration setup,
and update this README.
For Assignment 6, I used ChatGPT and OpenAI Codex to help integrate Identity,
implement the contact form, and verify the authorization and persistence flows.
