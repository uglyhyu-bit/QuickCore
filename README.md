# QuickCore

QuickCore is a Windows 11 command center with an integrated visual automation concept.

## Preview 0.1.0
- Dark violet automation-center interface.
- Local command center.
- Compact always-on-top floating command panel.
- Initial FlowBuilder workflow preview.
- Local activity history.
- Windows x64 self-contained build via GitHub Actions.

## Current commands
- `help` — list commands.
- `time` — show local time and date.
- `open notepad` / `open calculator` / `open explorer` / `open paint`.
- `lock` — lock the Windows session.

The command dispatcher intentionally uses an allowlist; arbitrary shell commands are not executed.

## Build
Install .NET 8 SDK on Windows, then run:

```powershell
dotnet publish QuickCore.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish
```

The GitHub Actions workflow builds the Windows executable on every push to `main`. Create a tag such as `v0.1.0` to publish a GitHub Release.

## Roadmap
- Editable drag-and-drop FlowBuilder canvas.
- Persistent workflow definitions and trigger engine.
- Plugin API and plugin manager.
- Voice input and natural-language intent parsing.
- Improved floating panel behavior and preferences.
