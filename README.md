# Engulf & Devour Accounting Toolkit

Program 2 for .NET II/C#. The toolkit gives customer service staff a browser-based calculator for estimating an account's future value with compound interest. It runs as an interactive Blazor Server app on .NET 10.

## Run locally

Install the .NET 10 SDK, then run from the solution directory:

```sh
dotnet run --project EngulfDevour
```

Open the localhost URL printed in the terminal. In Visual Studio, open `EngulfDevour.sln`, select `EngulfDevour` as the startup project, and run it.

## Page map

| Route | Purpose |
| --- | --- |
| `/future-value` | Enter principal, annual interest rate as a percentage, years, and compounds per year. Calculate the projected balance and interest earned. |
| `/` | Opens the Future Value Calculator. |

The shared header links to `/future-value`.

## Components and calculation

- **MainLayout** supplies the shared header, navigation, and main content area.
- **FutureValue** is the routed parent. It owns the input model, calculation result, and calculation error state.
- **FutureValueForm** receives the input model, binds it to an `EditForm`, and shows field-level validation messages. It raises an `EventCallback` on valid submission and a separate callback on invalid submission.
- **FutureValueResult** receives the calculated amount and starting principal as parameters. It displays the projected balance and interest earned.
- **FutureValueCalculator** is the calculation class in `Common`. It converts the entered percentage to a decimal rate, applies compound interest, and returns a decimal amount.

## State flow

`FutureValue` passes its input model to `FutureValueForm`. The form binds edits to that model and signals submission through a callback. The parent calculates the amount and passes a snapshot of the result and principal to `FutureValueResult`. Invalid submissions clear the previous result. State lives in the interactive server component's memory and resets when the app restarts.

The calculator accepts nonnegative principal, rate, and years, and requires at least one compounding period per year. The page reports results beyond decimal's numeric range as a calculation error.

## Tests

```sh
dotnet test EngulfDevour.sln
```

The separate MSTest project covers annual compounding, monthly compounding, zero years, and rejection of zero compounds per year. The monthly case compares the result rounded to cents.

## AI usage disclosure

OpenAI Codex generated the initial project code, tests, and README from the assignment requirements. The generated output was checked by building the solution, running the four calculator tests, and checking the rendered calculator route on a local server. The principal input was adjusted to accept decimal values, and the app was configured to keep its data-protection keys in memory. These checks were performed with Codex.
