# Better Barriers Website Monitor

## Project Goal

Create a Windows desktop application that monitors the Better Barriers homepage once per day.

The application will download the homepage, extract the visible text, compare it with the previously stored version, and notify the user when changes are detected.

The application is intended as a proof of concept but should be written using professional software engineering practices so it can be expanded later.

---

# Functional Requirements

## Website

Monitor only:

https://www.betterbarriers.com

---

## Schedule

- Automatically check once every day.
- Allow the user to manually check at any time.
- Manual checks must not interfere with the daily schedule.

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

Version 1 should remain clean and simple.

---

## Architecture

MainWindow

Handles only the user interface.

WebsiteMonitorService

Coordinates the monitoring process.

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
Daily scheduling.

Milestone 8
Testing and release.

---

## Definition of Done

Version 1 is complete when:

- The application builds successfully.
- The homepage downloads successfully.
- Visible text is extracted.
- Changes are detected correctly.
- website.txt updates.
- changes.txt is written when appropriate.
- history.log records activity.
- Desktop notifications work.
- Daily monitoring works.
- The application can be published as a standalone Windows executable.