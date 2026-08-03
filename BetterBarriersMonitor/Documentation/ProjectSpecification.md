# Better Barriers Website Monitor

## Project Goal

Create a portable, on-demand Windows desktop application that monitors the Better Barriers homepage.

The application will download the homepage, extract the visible text, compare it with the previously stored version, and notify the user when changes are detected.

The application is intended as a proof of concept but should be written using professional software engineering practices so it can be expanded later.

---

# Functional Requirements

## Website

Monitor only:

https://www.betterbarriers.com

---

## Execution Model

Version 1 is a portable, on-demand application, not a background service.

- The application only runs while its EXE is open. It does not start automatically with Windows.
- The application does not minimize to the system tray. Closing the main window fully exits the application.
- All checks are manual: the user clicks Check Now to run a check. There is no automatic or scheduled checking in Version 1.

---

## Change Detection

Extract only the visible text from the homepage.

Ignore:

- HTML formatting
- JavaScript
- CSS
- Hidden elements

Compare the visible text against the previous successful download.

---

## Files

Store application data in:

C:\Meridian\Website

Files:

website.txt
Current website text.

changes.txt
Human-readable summary of detected changes.

history.log
Timestamped application log.

Future versions may also include dated snapshots.

---

## Notifications

If changes are detected:

Display a Windows desktop notification describing the changes.

If no changes are detected:

Display:

"No changes detected."

---

## User Interface

Main window contains:

- Check Now button
- Current status
- Last successful check
- Last change detected
- Exit button

Closing the main window fully exits the application; there is no system tray icon or background presence.

Version 1 should remain clean and simple.

---

## Architecture

MainWindow

Handles only the user interface.

WebsiteMonitorService

Coordinates the monitoring process for each on-demand check.

WebsiteDownloader

Downloads the webpage.

HtmlTextExtractor

Extracts visible text.

ChangeDetector

Compares website versions.

FileStorageService

Reads and writes files.

NotificationService

Displays Windows notifications.

---

## Coding Standards

- C#
- .NET 10
- WPF
- Async/await
- One responsibility per class
- Clear method names
- XML documentation comments
- Robust exception handling

---

## Development Milestones

Milestone 1
Download homepage.

Milestone 2
Extract visible text.

Milestone 3
Compare versions.

Milestone 4
Save files.

Milestone 5
Build UI.

Milestone 6
Notifications.

Milestone 7
Testing and release.

---

## Definition of Done

Version 1 is complete when:

- The application builds successfully.
- The application runs only when the user launches the EXE, with no scheduled or background execution.
- Closing the main window fully exits the application.
- The homepage downloads successfully.
- Visible text is extracted.
- Changes are detected correctly.
- website.txt updates.
- changes.txt is written when appropriate.
- history.log records activity.
- Desktop notifications work.
- The application can be published as a standalone Windows executable.

---

## Future Enhancements

The following are explicitly out of scope for Version 1 and may be considered for later versions:

- Daily / scheduled automatic monitoring.
- Starting the application automatically with Windows.
- System tray behavior (minimize to tray, background operation).
- Monitoring multiple websites.
- AI-generated summaries of detected changes.
