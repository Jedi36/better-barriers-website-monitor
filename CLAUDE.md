# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Status

This is a fresh WPF scaffold with no implementation yet — `MainWindow.xaml` is an empty `Grid`, `App.xaml.cs` is the default template, and `Helpers/`, `Models/`, `Services/`, and `Assets/` are empty placeholder folders declared in the `.csproj`. The full design is specified in `BetterBarriersMonitor/Documentation/ProjectSpecification.md` — read it before implementing anything, since it defines the required architecture, milestones, and definition of done.

## Commands

Build, run, and test from the solution root (`BetterBarriersMonitor.slnx`):

```
dotnet build
dotnet run --project BetterBarriersMonitor/BetterBarriersMonitor.csproj
```

There is no test project yet. When one is added, prefer `dotnet test` conventions and note the actual invocation here.

To publish as a standalone Windows executable (required for the Definition of Done):

```
dotnet publish BetterBarriersMonitor/BetterBarriersMonitor.csproj -c Release -r win-x64 --self-contained true
```

## Execution Model

Version 1 is a portable, on-demand application, not a background service:

- It only runs while its EXE is open; it does not start automatically with Windows.
- It does not minimize to the system tray. Closing the main window fully exits the application.
- All checks are manual, triggered by the Check Now button. There is no daily/scheduled automatic checking in Version 1. Daily scheduling, start-with-Windows, and system tray behavior are explicit Future Enhancements — do not implement them under the v1 scope.

## Architecture

The application monitors a single fixed URL (`https://www.betterbarriers.com`) on demand, when the user clicks Check Now, diffs the visible text against the last successful download, and notifies the user of changes. `ProjectSpecification.md` mandates this exact class breakdown (one responsibility per class):

- **MainWindow** — UI only (Check Now button, status, last successful check, last change detected, Exit button). No monitoring logic belongs here.
- **WebsiteMonitorService** — coordinates the monitoring process (download → extract → compare → save → notify) for each on-demand check triggered by Check Now.
- **WebsiteDownloader** — downloads the raw homepage.
- **HtmlTextExtractor** — extracts visible text only, stripping HTML tags, `<script>`, `<style>`, and hidden elements.
- **ChangeDetector** — compares current vs. previous visible text.
- **FileStorageService** — all file I/O, scoped to `C:\Meridian\Website`.
- **NotificationService** — Windows desktop notifications.

New classes go in `Helpers/`, `Models/`, or `Services/` per their role; keep the one-class-one-responsibility boundary from the spec rather than merging steps of the pipeline.

### Data files

All persisted under `C:\Meridian\Website`:
- `website.txt` — current visible website text (used as the comparison baseline for the next check).
- `changes.txt` — human-readable summary of the most recently detected changes.
- `history.log` — timestamped application activity log.

Dated snapshots are an explicit future extension, not part of v1.

### Coding standards (from the spec)

- Target framework is `net10.0-windows` with WPF (`UseWPF`), nullable reference types and implicit usings enabled.
- Use async/await for I/O (downloading, file access).
- Public members should carry XML documentation comments.
- Exception handling must be robust — network and file-system failures are expected (site unreachable, `C:\Meridian\Website` inaccessible) and should surface as a status/log entry rather than crashing the app.
