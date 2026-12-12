# uhq Hub External

A Windows WPF companion overlay that detects the foreground Roblox Player window and positions a small control panel over its client area.

## What it does
- Detects the Roblox Player desktop window (process: `RobloxPlayerBeta`).
- Shows the uhq Hub panel while Roblox is the foreground application.
- Follows the Roblox client area's top-left position.
- Hides when Roblox is no longer in the foreground.
- Uses **Right Shift** as a global show/hide hotkey.
- Includes a draggable panel and an always-on-top toggle.

## Important limits
This is a desktop companion overlay only. It does not inject into Roblox, execute scripts, read game memory, inspect players, or provide live ESP/gameplay data. The connection means window detection and overlay positioning, not an in-game API connection.

## Build
- Windows 10/11
- .NET 10 SDK

Open `uhqHubDemo.csproj` in Visual Studio, or run:

```powershell
dotnet publish uhqHubDemo.csproj -c Release -r win-x64 --self-contained true -o publish
```

The GitHub Actions workflow builds a self-contained Windows x64 release.
