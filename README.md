# Gorev Yoneticisi

Gorev Yoneticisi is a sleek, dark-mode Task Manager replacement for Windows.

## What It Is Used For
Gorev Yoneticisi provides real-time system performance monitoring (CPU, memory, disk utilization) and process management capabilities in a clean, modern dark user interface.

---

## Program Features

- **📊 Real-time Monitoring**: Live tracking of CPU, RAM, and Disk utilization.
- **⚙️ Process Management**: View running processes and terminate unresponsive apps.
- **🌙 Dark Mode Design**: Eye-friendly modern interface.
- **🪶 Lightweight**: Low overhead performance tracking.
- **🗂️ All Task Manager tabs**: Processes, Performance, App history, Startup, Users, Details and Services.
- **🔄 Drop-in replacement**: `Activate Görev Yöneticisi.cmd` makes `Ctrl+Shift+Esc`, `Ctrl+Alt+Del` and `taskmgr` open Görev Yöneticisi; `Revert to Windows Task Manager.cmd` puts the original back.
- **🔍 Filter and options**: filter box, always on top, minimize on use, hide when minimized, default tab, update speed (High / Normal / Low / Paused), Run new task, Run as administrator.
- **🌐 Turkish & English**: follows the Windows language or is chosen manually.

---

## Screenshots / Previews

![Preview](screenshot.png)

![Preview](screenshots/performance-preview.webp)

---

## How to Use

1. Launch Gorev Yoneticisi.
2. Inspect resource usage graphs and process lists.
3. Select any process to inspect or end.

---

## Download & Install

1. Download `GorevYoneticisi-Setup.exe` (installer) from the [Releases](https://github.com/mudoss/Gorev-Yoneticisi/releases) page, or `GorevYoneticisi.exe` for the portable copy.
2. Run the installer — it asks for administrator permission and replaces Task Manager (`taskmgr.exe`) with Görev Yöneticisi.
3. To switch the replacement off, run `Revert to Windows Task Manager.cmd`; uninstalling from **Settings > Apps** also restores the original Task Manager.
4. Runs on Windows 10 and Windows 11 — the .NET Framework 4.x it needs is already part of Windows.

## Keyboard Shortcuts

| Keys | Action |
|---|---|
| `Ctrl+F` | Filter the current list (`Esc` clears it) |
| `F5` | Refresh now |
| `Ctrl+Tab` / `Ctrl+Shift+Tab` | Next / previous tab |
| `Del` | End the selected process (on Startup: enable / disable) |
| `Enter` | Open / switch to the selected item |
| `F10` / menu key | Context menu |

---

## License

Gorev Yoneticisi is licensed under the **PolyForm Noncommercial License 1.0.0** — see [LICENSE](LICENSE) or <https://polyformproject.org/licenses/noncommercial/1.0.0>.

- **Allowed:** personal and other non-commercial use (study, hobby projects, private entertainment, research, non-commercial organizations).
- **Not allowed:** commercial use, commercial distribution, or selling the software.

Copyright (c) 2026 mudoss. For commercial licensing, contact the author.
