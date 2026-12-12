# uhq Hub — Standalone ESP-style UI Demo

This is a standalone WPF demonstration with simulated dummy targets only. It does not connect to Roblox, inspect game memory, inject into another process, or read live player data.

## Requirements
- Windows
- .NET 10 SDK
- Visual Studio with the .NET desktop development workload (or the .NET CLI)

## Open and run
1. Extract the ZIP.
2. Open `uhqHubDemo.csproj` in Visual Studio.
3. Build and run.
4. Press **Right Shift** to show or hide the menu.
5. Move the mouse over the preview scene to move the sample snap line.

The target boxes, names, and health bars are sample visuals for testing the UI and GitHub build workflow.

## GitHub Actions
Upload the project files to a private repository. You can then add a workflow to build the WPF project on a Windows runner.
