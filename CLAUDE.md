# CLAUDE.md — Vista

## Recent changes (attended edits to this file — read, then carry on)

- **2026-12-06 (attended session with Matt): this file was written and the repository set up.** Nothing here has
  run yet. The solution does not exist until the first session creates it; the layout section below says where.
  Matt chose the stack the same day: a C# desktop application on Avalonia, with the same window chrome as Markpad.
  The "Reference repository" section below says how to read Markpad and what to take from it.
- **2026-12-06 (first coding session): the solution exists.** Phase 1 is built: one monthly budget for a working,
  renting household, made by an onboarding wizard that starts from typical US figures, and saved as a JSON plan file
  (Matt's choice; see Stack). Three projects, listed under Layout. The default figures in
  `Vista.Adapter.Plans/Services/StarterBudgets.cs` were chosen from general knowledge and are due to be checked.
- **2026-12-06: releases and updates, as Markpad has them** (Matt asked, so he can install Vista on a laptop). The
  repository now has a pipeline: `.github/workflows/build.yml` tests every push to `main`, and `release.yml`, which
  Matt runs by hand, versions, packs Windows with `vpk` (pinned in `dotnet-tools.json`), tags the commit and
  publishes the release. `Vista.Adapter.Updates` exists, copied from Markpad's, and an installed Vista updates itself
  from the GitHub releases, with no setting to turn the checks off (Matt's choice). The package id is `VistaApp`.
  Windows only and unsigned (Matt's choices). The first release ran the same day, and Matt installed it on a laptop.
- **2026-12-06: Vista has an icon** (Matt chose concept D of four): a gold coin with a V whose right arm rises into an
  arrow. It lives in `Vista.Application.Desktop/Assets/Icon`: `vista.svg` from 32 pixels up, `vista-24.svg` and
  `vista-16.svg` with a narrower rim and a heavier V so the small sizes stay clear, and `vista.ico` (16 to 256
  pixels), built from them by `BuildIcon.cs` (copied from Markpad's) and committed. The exe, the window and the
  installer carry it. Run `dotnet run src/Vista.Application.Desktop/Assets/Icon/BuildIcon.cs` after changing a
  drawing; it needs Windows and Edge.
- **2026-12-10: the starting figures were checked.** Each figure in `StarterBudgets.cs` whose comment names a
  publication was checked against that publication's latest edition, and the comment now gives the edition. Pay, the
  health insurance premiums and rent changed; rent is now the median gross rent less the utility lines, since gross
  rent includes them. Figures with no publication behind them (natural gas, water, internet, phone, car insurance,
  fuel, clothing, personal care, dining out, miscellaneous) were not checked.
- **2026-12-10: an expense can start and end.** A line has an optional first and last month (a year and a month,
  both included), set in the line editor; the wizard keeps them but does not show them, and housing has none. A
  line's year's worth is what it costs in the budget's first twelve months, so every total, share and the 50/30/20
  check count it only in the months it is paid, and the details name the months beside it.

Orientation for Claude Code sessions in this repository. It is **public** and exists for one purpose: Vista
(Financial Vista), a desktop planning tool for personal finance. It is a side project of Matt's. Build it so that someone
who clones the repository can read it: small, conventional, and explained by its own code and comments rather than
by anything outside the repository.

## Working agreement — Matt commits; you never do

All work happens on `main`. There are no feature branches and no pull requests. The pipeline is GitHub Actions: it
builds and tests each push, and makes a release only when Matt runs the release workflow. You change files in the
working tree, build and test, and stop. **Matt reviews the tree and makes every commit himself, under his own
identity.** A hook (`.claude/hooks/git-guardrail`, `handback` profile) denies `git commit`, `git push`, `git merge`,
`git rebase`, `git reset`, forced or destructive forms of the other git commands, and anything that rewrites history.
If it denies a command you were about to run, that is the agreement working, not a defect: do not look for another
way to make the same change.

- **End every session with a drafted commit message** in the form the `devops-git-conventions` skill gives
  (`.claude/skills/devops-git-conventions/references/commit-messages.md`): a Conventional Commits subject of at most
  72 characters, a body that says why, and a last line that names the verification you ran. Put it in your final
  message so Matt can paste it. Write it in his voice, in the first person or with no actor, since he is the one
  committing. A drafted message with no verification line means the work was not verified, and say so plainly if
  that is the case.
- **Leave the tree in a state that builds.** If you must stop midway, say exactly which files are half done.
- **Never touch files you did not change.** No reformatting passes, no `dotnet format` across the solution unless the
  session asks for it.
- **Read-only git is always fine:** `status`, `diff`, `log`, `show`, `branch`.

**This repository is public: nothing private goes into it.** No keys, no credentials, no connection strings, no
personal data, no reference to any other person's or company's internal systems, and nothing copied from a private
repository. If a request would put anything of that kind into the tree, decline it and say why.

**Real financial data never enters the tree. This is the rule most likely to be broken here, so it is stated
separately.** No real account or routing numbers, balances, income, debts, holdings, transactions, statements or
exports from a bank, broker or budgeting tool, and no real institution login of any kind: not in code, tests,
fixtures, sample files, screenshots, documentation or a drafted commit message. Every figure, name and institution
in the repository is invented and obviously so. Wherever the application keeps a person's own data, that place is
outside the repository or gitignored before the first file is written to it, and you say where it is in your final
message. If Matt pastes his own numbers into a session to explain a problem, use them to reason and write invented
ones into the files.

## Stack

- .NET 10 SDK (10.0.x is installed on this machine) and C# 14, the versions the house C# skill is written for.
- **User-interface framework: Avalonia 12.2.1** (Matt, 2026-12-06), a desktop application like Markpad. The version
  Markpad pins, re-checked on NuGet on 2026-12-06 as the latest stable.
- **Where the data is stored: a plan file** (Matt, 2026-12-06). One plan is one JSON document, extension `.vista`,
  written with System.Text.Json (part of .NET 10, no package) by `Vista.Adapter.Plans`. The file carries a `format`
  number, now **1**; Vista refuses a file with a higher number rather than misread it. A field added to format 1 after
  files were first written is optional when read (`fixedDeductions`, a line's `dueMonth`, a deduction's `earner` and
  an expense's `necessity`, all 2026-12-06; an expense's `firstMonth` and `lastMonth`, written as `yyyy-MM`,
  2026-12-10; an expense without a `necessity` is read as a need when fixed and a want
  when variable), so every earlier format 1 file still opens; a change an older file cannot be read under raises the
  number. The person chooses where the file goes in the Save dialog; Vista keeps no copy and no list of recent files.
  A person's own plan never belongs in this repository, and `.gitignore` ignores `*.vista` as a guard. No import or
  export format is chosen.
- **Pin every dependency to one exact version**, and keep a table of them here (package, version, used by), as
  Markpad's `CLAUDE.md` does.
- Tests: MSTest, written as the `code-csharp-mstest` skill describes.

| Package | Version | Used by |
|---|---|---|
| Microsoft.CodeAnalysis.NetAnalyzers | 10.0.404 | Every project (`Directory.Build.props`) |
| SonarAnalyzer.CSharp | 10.38.0.16364 | Every project (`Directory.Build.props`) |
| StyleCop.Analyzers | 1.1.118 | Every project (`Directory.Build.props`); the house pin, see `code-csharp-standards` section 1 |
| Avalonia, Avalonia.Desktop, Avalonia.Themes.Fluent | 12.2.1 | `Vista.Application.Desktop` |
| CommunityToolkit.Mvvm | 8.4.2 | `Vista.Application.Desktop` |
| Microsoft.Extensions.DependencyInjection | 10.0.15 | `Vista.Application.Desktop` |
| Microsoft.Extensions.DependencyInjection.Abstractions | 10.0.15 | `Vista.Adapter.Plans` |
| TestableIO.System.IO.Abstractions.Wrappers | 23.1.0 | `Vista.Adapter.Plans` |
| TestableIO.System.IO.Abstractions.TestingHelpers | 23.1.0 | `Vista.Test.Unit` (`MockFileSystem`) |
| Microsoft.Extensions.TimeProvider.Testing | 10.11.1 | `Vista.Test.Unit` (`FakeTimeProvider`) |
| MSTest | 4.5.3 | `Vista.Test.Unit` |
| Velopack | 1.2.161 | `Vista.Application.Desktop` (the installer's hooks), `Vista.Adapter.Updates` |
| vpk (local .NET tool) | 1.2.161 | `dotnet-tools.json`, run by `.github/workflows/release.yml` (build only) |
| GitHub Actions: checkout, setup-dotnet, upload-artifact, download-artifact | v7.0.1, v6.1.0, v7.0.2, v8.0.2, each pinned to its commit | `.github/workflows` |

All pins match Markpad's as of 2026-12-06. Microsoft.Extensions.DependencyInjection 11.0.0 exists; Vista stays on the
10.0.x line with the .NET 10 SDK.

## Layout

```
Directory.Build.props               settings and analyzers every project shares
dotnet-tools.json                   local .NET tools: vpk, which packs the releases
.github/workflows/
  build.yml                         builds and tests every push to main, on Windows
  release.yml                       run by hand: versions, packs Windows, tags, publishes the release
src/
  Vista.slnx                        the one solution file
  Vista.Adapter.Plans/              the plan: its model, the starting figures, the budget math, the plan file
  Vista.Adapter.Updates/            update checks against the GitHub releases, through Velopack, and installing at quit
  Vista.Application.Desktop/        the Avalonia window, the wizard and budget views, the updates notice, the
                                    installer's hooks, and the composition root (exe: Vista.exe); the icon, its
                                    drawings and BuildIcon.cs in Assets/Icon
  Vista.Test.Unit/                  unit tests for all three
  .editorconfig                     house copy, see below
```

`Vista.Adapter.Plans` holds everything about a plan because it is one capability with one store: a Library may not
know the domain, and Adapters may not reference each other. Split it only when a second store or capability earns its
own project.

Project names follow the `dotnet-solution-architecture` skill: `Vista.<Kind>.<Name>`. Add each later project to this
section in the same session that creates it.

## Reference repository: Markpad, read-only

Markpad is Matt's other Avalonia desktop application: public, at <https://github.com/mattonweb/Markpad>, cloned at
`C:\Workspace\code\markpad`. `.claude/settings.json` adds that folder to the session so you can read it. Vista is set up
the way Markpad is, and Matt wants **the same window chrome**. Read Markpad before you create the solution.

**What to take from it:**

| Read | For |
|---|---|
| `Directory.Build.props` | The shared compiler settings and the three analyzer pins. Vista's starts as a copy |
| `src/Markpad.slnx`, `src/Markpad.Application.Desktop/Markpad.Application.Desktop.csproj`, `app.manifest` | The shape of the solution and of an Avalonia application project |
| `Program.cs`, `App.axaml`, `App.axaml.cs`, `Composition.cs` in that project | Start-up, the theme, and the composition root |
| `Views/MainWindow.axaml` and `Views/MainWindow.axaml.cs` | **The window chrome**: the window extends into the title bar and draws its own 40-pixel strip, with the minimize, maximize and close buttons marked by `WindowDecorationProperties.ElementRole` so Windows still handles dragging, Snap and the snap layouts. The chrome's light and dark colors are resources in the same file |
| `docs/SDD.md` section 8, "Title bar" | Why the chrome is built that way |
| `src/Markpad.Test.Unit/Markpad.Test.Unit.csproj` | The test project's shape and pins |
| `CLAUDE.md`, the Stack table | Which versions were pinned, and when |

**Rules for using it:**

- **Read only.** Never edit, create or delete a file under `C:\Workspace\code\markpad`, and run nothing there: no build, no
  test, no `dotnet` or `npm` command, and no git command that writes. Its working tree may hold Matt's uncommitted
  work; read the files as they are on disk.
- **The chrome is Matt's design; reproduce it, do not redesign it.** The strip's height, its colors in both themes,
  the active and inactive states, the caption buttons and their hover colors, and the menu button at the left all
  carry over as Markpad has them. Markpad's strip also holds a tab strip and document commands that Vista may not
  have. Leave out what Vista has no use for, and **ask Matt what goes in the strip** rather than inventing content
  for it. Any other change to how the window looks is his to make.
- **Copy the code you need and rename it.** Markpad and Vista have the same owner and the same license. Resource
  keys, namespaces and file names that say `Markpad` say `Vista` here. Files Markpad copied from a third party keep
  their license file when they come across (`Assets/Toolbar/LICENSE.txt` travels with the toolbar icons).
- **Take the infrastructure, not the product.** Markpad's web page, its WebView, its Markdown, document and shell
  projects are Markpad's. None of them comes across unless Matt asks for it. He asked for the pipeline, the
  installer and the update project on 2026-12-06, and they came across renamed.
- **Nothing in Vista depends on Markpad.** No project reference, no file link, no path into `C:\Workspace\code\markpad` in
  any project file. Someone who clones only Vista must be able to build it.
- If `C:\Workspace\code\markpad` is missing or you cannot read it, stop and say so; do not rebuild the chrome from memory.

## Skills: reached by junction, owned by Matt

`.claude/skills/` holds 5 Windows junctions, never copies, each gitignored. They point into the public
[Signalbox](https://github.com/mattonweb/Signalbox) repository, cloned at `C:\Workspace\code\signalbox`; its `REPO-SETUP.md`
explains the mechanism.

| Skill | What it governs |
|---|---|
| `code-software-standards` | The language-neutral half of the house code standards, read before the language skill |
| `code-csharp-standards` | House C# rules: file layout, type taxonomy, method shape, the 500-line ceiling, allowed language features. Its enforceable half is `src/.editorconfig` plus the analyzers |
| `code-csharp-mstest` | How tests are written: naming, assertion patterns, structure |
| `dotnet-solution-architecture` | Which projects exist and what each may reference: `{{solution}}.{{kind}}.{{name}}` naming, the four project kinds, the dependency rules, and the public surface of a class library. Read it before creating a project or adding a project reference |
| `devops-git-conventions` | The commit-message form you draft for Matt, and the SortVer tag form the release workflow uses. Its branch and pull-request sections do not apply here; this repository has no branches, and the pipeline tags the commit Matt releases rather than every merge |

⛔ **Matt owns every skill. Never edit a file under `.claude/skills/`**, however wrong it looks; report the defect in
your final message instead. Each skill there is a Windows junction to another repository, so an edit through it
lands in that repository's working tree.

**Commit scopes (`devops-git-conventions` section 3): one scope per drafted commit, from this list, or none when the
change spans the repository.** `app` (the application), `tests` (the unit tests), `deps` (package updates), `docs`
(`README.md`), `skills` (junctions and their gitignore lines), `charter` (this file), `build` (`Directory.Build.props` and other build settings). A scope that is not here is
added to this list in its own commit before the commit that uses it; never invented in the message.

**The 500-line ceiling (`code-csharp-standards` section 8): the named-exception list for this repository is
EMPTY**, and the repository starts with no files over it. A file that needs to exceed the ceiling gets its entry
here, with its line count and a reason, in the same session that creates it.

**Solution architecture (`dotnet-solution-architecture` section 7): adoption state `conforming`.** Every project was
created to the standard: one Application, two Adapters (Plans and Updates), and the unit-test project; the integration-test project is
optional and does not exist yet. A capability that earns its own project is a `Vista.Adapter.<Name>` or a `Vista.Library.<Name>`; a
workflow across capabilities is a `Vista.Orchestrator.<Name>`; the Application holds presentation and composition,
never application logic. A change that would break a dependency rule or make an internal type public is declined
with the reason.

The house `.editorconfig` (`src/.editorconfig`) and `.gitattributes` are verbatim copies of Signalbox's root files,
applied 2026-12-06. A copy that differs from Signalbox is drift: it is fixed in Signalbox first, never here.

## Session start

1. `git status` and `git log -1` in this repository, so you know what Matt last committed and whether the tree
   already holds uncommitted work from an earlier session. **Uncommitted work is Matt's to commit, not yours to
   discard.** Build on it or ask; never revert it.
2. Read this file in full. If a tool's behavior disagrees with it, stop that thread and report the surprise in your
   final message rather than working around it.
3. If the skills under `.claude/skills/` look stale or missing, say so; Matt pulls Signalbox. Do not pull it yourself.
