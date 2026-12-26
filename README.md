# Task Manager (Win10) - Dark Mode

> **🛠️⚙️ Windows 10 - Task Manager  Dark Mode ⚡ Full replacement.**

[![Release](https://img.shields.io/github/v/release/mudoss/Gorev-Yoneticisi?label=version&color=blue)](https://github.com/mudoss/Gorev-Yoneticisi/releases/latest)
![Platform](https://img.shields.io/badge/platform-Windows%2010-0078D6)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8%20(built--in)-512BD4)
![License](https://img.shields.io/badge/license-MIT-green)

**Task Manager – Dark Mode** is a dark, feature-for-feature recreation of the Windows 10 (22H2) Task Manager. It includes all 7 tabs (**Processes**, **Performance**, **App history**, **Startup**, **Users**, **Details**, **Services**), the same menus, tray icon, and keyboard shortcuts.

Windows 10's built-in Task Manager has no dark theme. This replaces it system-wide: `Ctrl+Shift+Esc`, `Ctrl+Alt+Del` -> *Task Manager*, the taskbar right-click menu, and `taskmgr` all open it **elevated, with no UAC prompt**, using Windows' supported `Image File Execution Options` hook—with **no system files patched or replaced**.

<p align="center">
  <picture><img src="screenshots/performance-preview.webp" width="816" alt="Görev Yöneticisi Mode Performance Preview"></picture>
</p>

---

## Highlights

- **Opens in ~0.3 s with live data:** CPU, memory, disks, network, GPU, and process names/icons are populated on the very first paint—never a screen of zeros.
- **Uses ~0.1% CPU:** lightweight native GDI/WinForms rendering and background sampling.
- **Never wakes sleeping hard disks:** disk activity is read from the disk drivers' own counters (`IOCTL_DISK_PERFORMANCE`) without touching spun-down drives.
- **Zero dependencies:** `GörevYöneticisi.exe` (~458 KB) and `GörevYöneticisiLauncher.exe` (~26 KB) target **.NET Framework 4.8**, built into every Windows 10/11 installation.

---

## Download & Quick Start

### Option 1: Build from source

Clone the repository and run **`build.ps1`**; it compiles from source and then offers the same Apply / Revert choices.

If no local `.NET SDK` compiler is detected on a stock Windows 10 system, `build.ps1` prompts:

| Choice | Result |
|---|---|
| **`[1] Compile Locally`** | Downloads Microsoft's official Roslyn compiler (`~25 MB` in temp, with `winget` as fallback) and compiles from source (default). |
| **`[2] Use Pre-built`** | Downloads the pre-built release executable directly from GitHub Releases. |
| **`[3] Cancel`** | Exits without downloading or changing anything. |

Once ready, `build.ps1` prompts (`Choice:`):

| Choice | Result |
|---|---|
| **`[1] Apply Dark Mode`** | Any task that calls *"Task Manager"* (`Ctrl+Shift+Esc`, `Ctrl+Alt+Del` -> *Task Manager*, the taskbar menu, and `taskmgr`) will now use the new Dark Mode variant, elevated, with no UAC prompt (default). |
| **`[2] Revert`** | Restores the original Windows Task Manager. |
| **`[3] Cancel`** | Exits without changing anything. |

Non-interactive flags: `-Shell Apply`, `-Shell Revert`, `-Shell Cancel`, or `-NoBuild -Shell Clean` (removes all changes).

### Option 2: Download Pre-Built Release

1. Download **`Gorev-Yoneticisi.zip`** from the **[latest release](https://github.com/mudoss/Gorev-Yoneticisi/releases/latest)** and extract it.
2. Double-click **`Activate Görev Yöneticisi.cmd`** (or run `build.ps1` and choose **`[1] Apply Dark Mode`**) to set it as your system-wide Task Manager (requests administrator permission once).
3. To restore the original Windows Task Manager at any time, double-click **`Revert to Windows Task Manager.cmd`** (or choose **`[2] Revert`** in `build.ps1`).

> **Note on Windows SmartScreen:** Pre-built binaries are not signed with a commercial certificate, so Windows may show a *"Windows protected your PC"* prompt on first run (*More info* -> *Run anyway*).

> **Verify your download:** releases are built by GitHub Actions from the tagged source. Each one lists SHA-256 checksums (`SHA256SUMS.txt`, also checked automatically by `build.ps1`) and carries build provenance you can check with `gh attestation verify Gorev-Yoneticisi.zip --repo mudoss/Gorev-Yoneticisi`.

---

## How System-Wide Replacement & Elevation Work

When you choose **Apply Dark Mode** (or run `Activate Görev Yöneticisi.cmd`), Windows asks **once** for administrator permission:

1. Copies `GörevYöneticisi.exe` and `GörevYöneticisiLauncher.exe` to `%ProgramFiles%\GörevYöneticisi` (an admin-only folder so unprivileged processes cannot swap the elevated binary).
2. Registers the scheduled task `\GörevYöneticisi` (*Run with highest privileges*, scoped to your user account).
3. Sets `HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\taskmgr.exe` -> `Debugger = "%ProgramFiles%\GörevYöneticisi\GörevYöneticisiLauncher.exe"`.

Whenever Windows starts `taskmgr.exe`, `GörevYöneticisiLauncher.exe` either brings an existing Görev Yöneticisi window to the front or triggers the `\GörevYöneticisi` scheduled task—opening elevated with zero UAC prompt and forwarding switches like `/startup`. The task always runs in the session the key press came from, so a session you signed out of but Windows kept alive cannot swallow it. Should the task still fail to start it, the launcher opens Görev Yöneticisi without administrator rights and writes the reason to `%APPDATA%\GörevYöneticisi\errors.log`. The elevated copy honors only Task Manager's own switches (`/startup` and the tab to open), so no other program can use the scheduled task to start it with testing or debugging options. All entries are tagged so **Revert** and **Clean** only remove what this script created (and restore any prior `Debugger` such as Process Explorer).

**Target OS:** Developed and tested on **Windows 10 22H2 (Build 19045)**. Also works on Windows 11 (though Windows 11 22H2+ includes a dark Task Manager).

---

## Screenshot

![Task Manager (Gorev Yoneticisi)](screenshot.png)

## Download

The built **`GorevYoneticisi-Setup.exe`** is included in this repository (and attached to the [latest release](https://github.com/mudoss/Gorev-Yoneticisi/releases/latest)). Run it — it needs administrator permission once — and it installs Gorev Yoneticisi with `GorevYoneticisi.exe + GorevYoneticisiLauncher.exe`.

## Features

- **Processes:** Apps, Background, and Windows processes; heat-map shading, per-column totals, sorting, type-to-search, expandable *Service Host* and app window rows, resource values/percentages, and optional Type, Publisher, PID, Process name, and Command line columns. Right-click a process to **Suspend / Resume** it or turn on **Efficiency mode**. Both **Fewer details** and **More details** views are supported.
- **Performance:** Real-time graphs and metrics for CPU (overall, logical cores, NUMA, kernel times), Memory (with composition bar), Disks (SSD/HDD without waking sleeping drives), Network adapters (with Wi-Fi SSID/signal), and GPUs (per-engine graphs, VRAM, temperature, driver/DirectX info). Supports graph summary view (double-click), sidebar summary view, a **Graph time span** of the standard 60 updates, 5 minutes, or 10 minutes (right-click a graph), and a hover readout showing the exact value and how long ago it was measured.
- **App history:** SRUM usage stats (CPU time, Network, Metered network, Tile updates, Downloads/Uploads) with *Delete usage history*.
- **Startup:** 64/32-bit `HKCU`/`HKLM` Run keys and Startup folders, Enable/Disable (`StartupApproved`), Startup impact, and Last BIOS time—enumerated asynchronously so spun-down HDDs never stall the UI.
- **Users:** Per-session resource usage and processes, Disconnect, Sign off, Send message, and Connect.
- **Details:** All standard columns, End task / process tree, Set priority & affinity, Analyze wait chain, Suspend / Resume process, Efficiency mode, UAC virtualization, Create dump file, Open file location, Search online, dark Properties sheet, and Go to service(s).
- **Services:** Start, Stop, Restart, Open Services (`services.msc`), Search online, and Go to details.
- **Menus, Tray & Shortcuts:** *Run new task* (with admin option), *Always on top*, *Minimize on use*, *Hide when minimized*, *Set default tab*, *Update speed*, live CPU tray meter, `Ctrl+Tab`, `Delete`, `F5`, holding `Ctrl` to pause updates, `Ctrl+F` to filter the current tab (the magnifier next to the star; `Esc` clears it), and `Ctrl+C` to copy the selected rows as tab-separated text. Settings and crash logs are stored in `%APPDATA%\GörevYöneticisi`.

---

## Where It Differs from the Original

- **Properties** opens a native dark dialog (*General*, *Digital Signatures*, *Details*) instead of Explorer's light-themed property sheet.
- **Power usage / trend** are estimated from CPU, GPU, and disk activity; **In use (Compressed)** shows the `Memory Compression` working set.
- **Provide feedback** is omitted; **File > Run as administrator** is added when running unelevated.
- **Added beyond Windows 10:** the `Ctrl+F` filter, `Ctrl+C` row copy, *Suspend / Resume*, *Efficiency mode* (EcoQoS plus Low priority, as in Windows 11; unavailable for Windows itself, the desktop shell, and Task Manager so neither can be frozen or slowed), and the longer *Graph time span* with its hover readout.
- `GörevYöneticisi.exe --test-hook` enables automated testing via `WM_COPYDATA` (completely inactive unless `--test-hook` is passed).

---

## License & Disclaimer

Licensed under the [MIT License](LICENSE).

**Privacy:** Görev Yöneticisi sends nothing over the network. *Search online* and help links open your browser only when you click them.

**Disclaimer:** Independent open-source project, not affiliated with or endorsed by Microsoft Corporation. *"Windows"* and *"Task Manager"* are registered trademarks of Microsoft Corporation. All UI rendering and icons are generated by original code with no Microsoft assets copied.
## Custom build additions

This customized source adds a language selector under **Options**. The default **Windows language (System)** follows the Windows UI language; English and Turkish can also be selected manually. Changing the language restarts the application so all custom-drawn controls and cached labels are recreated consistently. The selected language is stored in the existing `%APPDATA%\GörevYöneticisi\settings.ini` settings file.

The accent color is read from the Windows DWM colorization setting and applied to the app's accent, focus, link, and selected-row colors. The app also refreshes these colors when Windows broadcasts an accent-color change. The performance graph category colors and resource heat-map colors remain unchanged.
