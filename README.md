<div align="center">

<img src="https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white"/>
<img src="https://img.shields.io/badge/WPF-Windows-0078D4?style=for-the-badge&logo=windows&logoColor=white"/>
<img src="https://img.shields.io/badge/License-MIT-green?style=for-the-badge"/>
<img src="https://img.shields.io/badge/Platform-Windows-lightgrey?style=for-the-badge&logo=windows"/>

# Script Manager

**A modern desktop application for organizing, editing, and running your scripts — all in one place.**

Script Manager gives you a visual tile-based dashboard to store and launch scripts written in Python, PowerShell, Bash, Batch, and more. No more hunting through folders or forgetting what a script does.

</div>

## Preview

![Script Manager preview](assets/script-manager-preview.svg)

---

## Features

- **Visual Tile Dashboard** — Scripts are displayed as color-coded cards in a clean grid layout
- **Built-in Code Editor** — Syntax-highlighted editor powered by AvalonEdit with line numbers
- **One-Click Run** — Execute Python, PowerShell, Bash, and Batch scripts directly from the UI
- **Multi-page Support** — Organize unlimited scripts across multiple pages (12 per page)
- **Custom Card Colors** — Pick any color for each script card via a built-in color picker
- **Tags & Descriptions** — Add searchable tags and descriptions to every script
- **Import / Export** — Back up and restore your entire script library as a JSON file
- **Persistent Storage** — All scripts are saved locally in a SQLite database
- **Dark Theme** — Sleek dark UI built with ModernWPF

---

## Supported Languages

| Language | Run Directly | Notes |
|---|---|---|
| Python | ✅ | Requires Python installed |
| PowerShell | ✅ | Runs with `-ExecutionPolicy Bypass` |
| Bash | ✅ | Requires Git Bash or WSL |
| Batch | ✅ | Native Windows |
| JavaScript | 📋 | Code copied to clipboard |
| TypeScript | 📋 | Code copied to clipboard |
| SQL | 📋 | Code copied to clipboard |
| Other | 📋 | Code copied to clipboard |

---

## Installation

### Option 1 — Download Ready-to-Run EXE (Recommended)

1. Go to the [**Releases**](../../releases/latest) page
2. Download `ScriptManager.exe`
3. Double-click to run — no installation needed

> **Requirements:** Windows 10/11 (x64). No .NET installation required — runtime is bundled.

### Option 2 — Build from Source

**Prerequisites:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)

```bash
git clone https://github.com/IdHossein/ScriptManager.git
cd ScriptManager
dotnet build --configuration Release
```

Run the app:
```bash
dotnet run --configuration Release
```

---

## Tech Stack

| Layer | Technology |
|---|---|
| Language | C# 12 / .NET 8 |
| UI Framework | WPF + [ModernWPF](https://github.com/Kinnara/ModernWpf) |
| Code Editor | [AvalonEdit](https://github.com/icsharpcode/AvalonEdit) |
| Database | SQLite via [Microsoft.Data.Sqlite](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/) |
| MVVM | [CommunityToolkit.Mvvm](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/) |

---

## Project Structure

```
ScriptManager/
├── Models/             # Script and ScriptSlot data models
├── ViewModels/         # MainViewModel (MVVM logic)
├── Dialogs/            # Add/Edit script dialog + Color picker
├── Converters/         # WPF value converters
├── Data/               # SQLite database access layer
├── MainWindow.xaml     # Main window UI
└── App.xaml            # Application entry point
```

---

## Usage

1. **Add a script** — Click `+ New Script`, fill in the name, language, and paste your code
2. **Run a script** — Click the ▶ button on any script card
3. **Edit a script** — Click the card body to open the editor
4. **Change color** — Click `···` → Change Color to customize the card
5. **Copy code** — Click `···` → Copy Code to copy the script to clipboard
6. **Backup** — Click ⚙ → Export to save all scripts as JSON
7. **Restore** — Click ⚙ → Import to load scripts from a JSON backup

---

## License

This project is licensed under the [MIT License](LICENSE).

---

<div align="center">

Made with ❤️ using C# and WPF

</div>
