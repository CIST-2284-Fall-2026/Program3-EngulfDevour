# Engulf & Devour Accounting Toolkit

Program 3 extends the Program 2 Future Value Calculator with a Reserve Study Inventory and a Balance Sheet Builder. The toolkit runs as an interactive Blazor Server application on .NET 10. It keeps data in memory.

## Run locally

Install the .NET 10 SDK and run from the solution folder:

```sh
dotnet run --project EngulfDevour
```

Open the localhost URL printed in the terminal. In Visual Studio, open `EngulfDevour.sln` and run the `EngulfDevour` startup project.

## Page map

| Route | Purpose |
| --- | --- |
| `/` or `/future-value` | Calculate compound interest and projected account balance. |
| `/reserve-study` | Edit the component inventory, project 30 years of expenditures, calculate a monthly HOA fee per unit, and import or export inventory CSV. |
| `/balance-sheet` | Edit assets and liabilities, see totals and equity, export a Word balance sheet, and display the filename and upload time for a selected Word document. |

## Assignment 4 components and state

| Component | Responsibility |
| --- | --- |
| FutureValueInputs | Collects calculator inputs and requests calculation or clearing. |
| FutureValueResults | Displays the calculated balance and interest. |
| BalanceSheetList | Displays asset or liability rows and raises add, edit, and remove requests. |
| BalanceSheetItemDialog | Edits a draft entry and raises save or cancel. |
| ReserveStudyFilters | Displays the unit count and raises changes. |
| ReserveItemList | Displays inventory rows and raises add, edit, and remove requests. |
| ReserveItemDialog | Edits a draft component and raises save or cancel. |
| MonthlyTotalsChart | Displays the existing 30-year annual expenditure series. The fee remains monthly. |

The routed pages own the input models, collections, drafts, and results. They pass these to child components through parameters. Children use EventCallback to request changes. For list edits, the page creates a separate draft, applies it on save, and discards it on cancel. Page ownership keeps calculations and file operations tied to the current committed rows.

The supplied Assignment 3 baseline keeps state in memory. This refactor preserves that behavior. The Assignment 4 specification refers to an existing JSON file.

## File formats

The reserve inventory CSV uses the headers `Component Name`, `Useful Life`, and `Replacement Cost`. Column order is flexible. Use whole years of at least 1 and nonnegative costs with a period as the decimal separator. Import replaces the inventory after all rows validate. The CSV size limit is 256 KB.

Exports are built in memory and sent to the browser as downloads. Selecting a `.docx` records its filename and upload time in UTC without reading or storing the document contents.

## Testing

```sh
dotnet test EngulfDevour.sln
```

The MSTest project includes four future-value tests covering annual and monthly compounding, zero years, and invalid compounding frequency. Three reserve tests cover replacement scheduling, overlapping replacements and the 30-year cutoff, and the monthly fee calculation.

Local checks also covered all three routes, a CSV round trip with quoted fields, reordered columns, five invalid CSV inputs, balance totals, and the exported Word title, date, tables, totals, and equity.

## AI usage disclosure

I used ChatGPT to help implement and review the Assignment 4 component refactor and update this README.

I used ChatGPT and OpenAI Codex to help draft the new pages, calculation and file features, and tests, and to double-check the build, calculations, and generated files.
