# BeatTime

BeatTime 0.9.2 is a standalone BSIPA mod for Beat Saber 1.46.0. It displays the local time as a `HH:mm:ss` digital clock in these game flows:

- Solo
- Party mode
- Online multiplayer waiting and lobby screens
- Online multiplayer level selection
- Campaign

It also displays on completed-song results screens and while a map is paused. The clock is hidden during active gameplay and on search, practice, settings, mission details, and all other views. It does not add settings or external mod dependencies.

## Disclaimer and development

This is an unofficial community mod, not affiliated with or endorsed by Beat Saber or its developers. It was developed iteratively with GitHub Copilot assistance, using C# and the .NET SDK, inspection of Beat Saber 1.46.0 managed assemblies with ILSpy, focused checks, logs, and player feedback. It uses BSIPA and Harmony; those projects and Beat Saber remain subject to their own licenses.

The mod is provided as-is, without warranty. Back up your game before installing or updating it.

The source in this repository is licensed under the [MIT License](LICENSE).

## Game compatibility

The visibility logic was checked against the managed assemblies in Beat Saber `1.46.0_34060`. The standard 1.46.0 selection roots are `SoloFreePlayFlowCoordinator`, `PartyFreePlayFlowCoordinator`, and `MultiplayerLevelSelectionFlowCoordinator`. Each exposes the main `LevelSelectionNavigationController` through `LevelSelectionFlowCoordinator`. Campaign uses `CampaignFlowCoordinator` with its `MissionSelectionNavigationController`. Online waiting and Ready/Unready lobby states use `JoiningLobbyViewController` and `LobbySetupViewController`. BeatTime observes each native flow's activation, deactivation, and top-view changes without assuming scene or menu names.

The clock clones a native `TMP_Text` label, then replaces only its content and layout. Selection screens use the injected Play button label. Online waiting and lobby screens use their native Cancel or Ready/Unready button label and preserve that dialog's font size. This keeps the game's font and UI materials. Each clock is parented to its supported view so native transitions and screen-system deactivation control its lifetime; explicit root-view checks remove selection clocks from subviews.

## Requirements

- A complete 64-bit Beat Saber 1.46.0 installation
- Standalone BSIPA 4.3.7 or another compatible 4.x release
- Windows PowerShell 5.1 or later
- The .NET SDK only when building or deploying from source

BeatTime declares only BSIPA. It does not require BSManager, BSML, SiraUtil, or any package mods.

## Prepare BSIPA

Keep Beat Saber closed, then run:

```powershell
.\Initialize-Modding.ps1 -GameDir 'C:\Games\Beat Saber 1.46.0'
```

The initializer accepts an existing compatible BSIPA 4.x installation. If BSIPA is absent or older than 4.3.7, it downloads the pinned official 4.3.7 x64/.NET Framework release, verifies SHA-256, extracts it, and runs `IPA.exe -n`. Partial or incompatible installations are not overwritten.

## Build

Build against a 1.46.0 game directory:

```powershell
dotnet build .\BeatTime.csproj -c Release -p:BeatSaberDir='C:\Games\Beat Saber 1.46.0'
```

The output is `bin\Release\net472\BeatTime.dll`.

Run the focused visibility and clock-format regressions with:

```powershell
dotnet run --project .\Tests\BeatTime.RegressionTests.csproj -c Release
```

## Deploy

With BSIPA already installed and Beat Saber closed, run:

```powershell
.\Deploy-BeatTime.ps1 -GameDir 'C:\Games\Beat Saber 1.46.0'
```

The script checks the 1.46.0 version, builds Release from that instance's managed references, copies only `BeatTime.dll` into `Plugins`, and verifies the deployed SHA-256.

## Manual runtime check

Launch Beat Saber and confirm:

1. Solo song selection shows a `HH:mm:ss` clock above the main screen.
2. Party song selection shows the same clock.
3. The Online waiting screen shows the clock while joining or creating a party.
4. The Online lobby's Ready/Unready dialog shows the clock above the map-selection dialog in the dialog's native font size.
5. Online multiplayer level selection shows the clock above its map-selection screen.
6. Campaign's mission-selection map shows the clock.
7. Cleared and failed results show it, including Campaign and online results.
8. Paused gameplay shows it, and resuming hides it.
9. Practice, filters/search, mission details, active gameplay, and the main menu do not show it.
10. Re-entering each selection flow or supported overlay restores the clock at the correct position.

Compilation and regression checks cover the plugin, flow matrix, and time format, but VR placement and readability must be smoke-tested in the game client.
