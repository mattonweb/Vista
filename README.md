# Vista

Financial Vista: a desktop planning tool for personal finance, written in C# on [Avalonia](https://avaloniaui.net/).
Vista plans forward; it does not track what was actually spent.

## What it does now

Phase 1 is one monthly budget for a working household that rents. On first launch, a six-step wizard asks who the
plan is for, then walks through paychecks and deductions, rent, fixed expenses and variable expenses, each starting
from a typical US figure the person can change, and ends with a review of every line. The budget page then sums the
budget up as a short report: what is left over each month, beside take-home pay, expenses and what is saved from
pay, a card each for income, fixed expenses and variable expenses with its total, and a 50/30/20 check: how pay
after tax divides between needs, wants and savings, beside the common guide of half, 30 percent and 20 percent. Each
expense is marked as a need or a want; housing is always a need. A group's card opens the details,
which give every line as a month's and a year's worth; a line's pencil opens an editor to change or remove it, each
section can add a line, and every change is saved to the plan's file at once. Deductions from pay can be a
percentage or a set amount, such as a health insurance premium; a percentage can come from everyone's pay or from
one earner's, such as that person's own 401(k). Every line shows its share of gross pay or of all expenses. A bill
paid quarterly, twice a year or yearly can be given the month it is due; the details then show the first twelve
months one by one, with each bill in the months it lands in, and name the tightest month. Planning for a home you
own arrives in a later phase.

Vista keeps a plan in a file of its own (a `.vista` file) wherever the person saves it. It keeps no other copy.

## Installing and updating

Vista runs on Windows. Download `VistaApp-win-Setup.exe` from the newest release on this repository's Releases page.
It installs Vista for the current user, with no administrator rights, into `%LOCALAPPDATA%\VistaApp`, and adds it to
the Start menu. Uninstalling from Installed apps removes the program; plan files stay wherever they were saved.

The installer is not code-signed yet, so Windows treats it as coming from an unknown publisher:

- Your browser may say the file is not commonly downloaded. Choose to keep it.
- Windows SmartScreen says "Windows protected your PC". Choose More info, then Run anyway.
- If Smart App Control is on, Windows blocks the installer with no way past, and Vista cannot be installed on that
  machine until releases are signed.

Updates do not show these warnings, because Vista downloads them itself.

An installed Vista looks for a newer release shortly after it starts and once a day, downloads it, and offers to
restart into it; if you carry on, it installs when you quit. Check for updates in the window menu looks straight
away. The check reads this repository's public releases and sends nothing about you or your plans.

## Releases

Releases are made only by GitHub Actions, never from a developer's machine:

- `.github/workflows/build.yml` builds and runs every test on each push to `main`.
- `.github/workflows/release.yml`, run by hand from the Actions tab on `main`, gives the release the next version in
  the form `YYYY.MMdd.N`, runs the build and tests, packs Vista with [Velopack](https://velopack.io/) for Windows,
  then tags the commit and publishes the release with the installer and update packages.

## Building

Needs the .NET 10 SDK.

```
dotnet build src/Vista.slnx
dotnet test src/Vista.slnx
dotnet run --project src/Vista.Application.Desktop
```

## Layout

- `src/Vista.Adapter.Plans` — the plan: its model, the starting figures, the budget math, and the plan file.
- `src/Vista.Adapter.Updates` — update checks against this repository's releases, through Velopack.
- `src/Vista.Application.Desktop` — the window and its navigation rail, the wizard, and the budget page with its details.
  `Assets/Icon` holds the icon's drawings and `BuildIcon.cs`, which builds `vista.ico` from them with Edge; run it
  with `dotnet run src/Vista.Application.Desktop/Assets/Icon/BuildIcon.cs` after changing a drawing.
- `src/Vista.Test.Unit` — the unit tests.
- `.github/workflows` — the build and release workflows; `dotnet-tools.json` pins `vpk`, which packs the releases.
- `CLAUDE.md` — the working agreement for AI coding sessions in this repository.
- `src/.editorconfig` — the house C# style, a verbatim copy of the one in [Signalbox](https://github.com/mattonweb/Signalbox).

## Stack and data

- Avalonia **12.2.1** (Avalonia, Avalonia.Desktop, Avalonia.Themes.Fluent).
- Velopack **1.2.161** for the installer and updates.
- The plan file is a JSON document written with System.Text.Json, which ships with .NET 10. The file records its
  format number, now **1**; Vista will not open a file from a newer format. No import or export format exists yet.
- Every package is pinned to one exact version. The full table, with what uses each, is in `CLAUDE.md` under Stack.

Every figure, name and institution in this repository is invented. No real financial data is kept here, and
`.gitignore` ignores `*.vista` so a plan file saved inside the clone is never committed.

## License

MIT, see `LICENSE`.
