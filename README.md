# Gorev Yoneticisi (Task Manager, dark mode)

A dark, feature-for-feature recreation of the Windows 10 Task Manager (C#, .NET Framework 4.8) with all 7 tabs:
Processes, Performance, App history, Startup, Users, Details and Services.

![Gorev Yoneticisi](screenshot.png)

## Features

- Replaces Task Manager system-wide (`Ctrl+Shift+Esc`, `Ctrl+Alt+Del`, taskbar menu, `taskmgr`) and opens elevated
  with no UAC prompt, using the supported `Image File Execution Options` hook — no system files patched
- Opens in ~0.3 s with live data; ~0.1% CPU; disk activity read without waking sleeping drives
- Processes with heat-map, totals, sorting, type-to-search, Suspend / Resume and Efficiency mode
- Performance graphs (CPU, memory, disks, network, GPU) with a 5 / 10 minute time span and hover readout
- Startup, Users, Details (priority, affinity, wait chain, dump file, dark Properties) and Services pages
- `Ctrl+F` filter, `Ctrl+C` row copy, English and Turkish interface, accent colour from Windows

## Download

**`GorevYoneticisi-Setup.exe`** is in this repository and on the [Releases](https://github.com/mudoss/Gorev-Yoneticisi/releases/latest) page.
Run it (administrator once) to install `GorevYoneticisi.exe` + `GorevYoneticisiLauncher.exe`.
`Revert to Windows Task Manager.cmd` restores the original Task Manager.

## Build

```powershell
.\build.ps1 -Shell Apply
```

builds from source (Roslyn via the .NET SDK or NuGet if needed), then offers Apply / Revert. `build.ps1 -Shell Revert` undoes the replacement.

## License

[MIT](LICENSE)
