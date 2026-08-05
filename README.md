Translation:[Simple-Chinese](./README-CN.md)

## Introduction
2D game engine for Windows, built on WinUI 3 and the Windows App SDK.

## Newest activity
- Migrated from UWP to **WinUI 3 / Windows App SDK on .NET 10**. See [Migration](#migration).
- Realistic 2D world. The engine now includes FarseerPhysics!

![Physics](Documentation/Images/Physics/Sample_Physic_01.png)

## Requirements
- **Windows** 10 version 2004 (build 19041) or later. The solution cannot be
  built or run on Linux or macOS: WinUI 3 and Win2D are Windows-native.
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022 (17.10+) or 2026 with the **Windows application
  development** workload — this installs the Windows App SDK and the WinUI
  build tooling. The CLI alone is enough to build, but see the note below.
- **Developer Mode** enabled (Settings → System → For developers) if you want to
  run the packaged app. Windows refuses to deploy unsigned MSIX packages
  without it.

## Running the samples

There are two runnable apps: `ExampleGallery` (browse every visual and
component) and `Samples.ActionGame` (the platformer).

### From Visual Studio — easiest
1. Open `EDGameEngine.sln`.
2. Set the platform to **x64** (or ARM64). `Any CPU` is not offered: WinUI 3
   requires an explicit architecture.
3. Right-click `ExampleGallery` → **Set as Startup Project**.
4. Press **F5**.

Each app has two launch profiles. **Packaged** deploys an MSIX and needs
Developer Mode; **Unpackaged** runs the `.exe` directly and needs the Windows
App SDK runtime installed. Pick either from the dropdown next to the run button.

### From the command line
Building works as you would expect:
```
dotnet build EDGameEngine.sln -c Release -p:Platform=x64
```

**`dotnet run` does not work for these projects.** They set
`WindowsPackageType=MSIX`, so the output has to be deployed as a package before
it can launch — `dotnet run` just starts the raw `.exe`, which fails because the
app has no package identity. Use one of these instead.

Run unpackaged, no deployment or Developer Mode needed:
```
dotnet build ExampleGallery -c Debug -p:Platform=x64 -p:WindowsPackageType=None
.\ExampleGallery\bin\x64\Debug\net10.0-windows10.0.26100.0\ExampleGallery.exe
```

Or build a self-contained `.exe` that carries the runtime with it, so nothing
has to be installed first:
```
dotnet publish ExampleGallery -c Release -r win-x64 ^
  -p:WindowsPackageType=None -p:WindowsAppSDKSelfContained=true
```

Or produce and install a real MSIX package (requires Developer Mode):
```
dotnet build ExampleGallery -c Release -p:Platform=x64 ^
  -p:GenerateAppxPackageOnBuild=true -p:UapAppxPackageBuildMode=SideloadOnly
```
then run the `Install.ps1` that appears under `ExampleGallery\AppPackages\`.

Substitute `Samples.ActionGame` for `ExampleGallery` to run the platformer.

> **Heads-up:** this port has not been compiled yet — it was written without a
> .NET SDK available. Expect to fix build errors on the first run; `MIGRATION.md`
> lists the areas most likely to need attention. The CI workflow in
> `.github/workflows-disabled/` is the intended way to surface them.

## Functions
- Renders graphics with Win2D (`Microsoft.Graphics.Win2D`)
- Plays music and sound effects via XAudio2
- Handles keyboard and pointer input
- Supports in-scene XAML controls
- Provides a platform-jumping game engine
- Provides the FarseerPhysics engine for 2D physics simulation

## Project layout
| Area | Projects |
| --- | --- |
| Core | `EDGameEngine.Core`, `.Core.Graphics`, `.Core.UI`, `.Core.Utilities` |
| Components | `.Components.Animation`, `.Audio`, `.Behavior`, `.Effect`, `.Trigger` |
| Visuals | `.Visuals.AutoDraw`, `.AutoStitch`, `.CA`, `.Fractal`, `.Particles`, `.Plant`, `.Pointer`, `.StateMachine` |
| Extras | `EDGameEngine.Extras.ActionGame` |
| Physics | `FarsserPhysics.UWP` (vendored Farseer fork) |
| Samples | `ExampleGallery` + `ExampleGallery.Content`, `Samples.ActionGame` |

The engine libraries are written in **Visual Basic**; the two sample application
heads are **C#**. This split is required because the WinUI 3 XAML compiler only
generates code-behind for C# and C++/WinRT. Engine code stays in VB and is
consumed unchanged by the C# heads.

## Game Models
The engine provides kinds of game models.

##### Geometry
- Line, Rectangle, Circle
- Polygon

##### ParticleSystem
- [Particle cluster](Documentation/Images/ParticleSystem/Sample_ParticleSystem_01.png)
- [Splish splash](Documentation/Images/ParticleSystem/Sample_ParticleSystem_02.png)
- [Brilliant light](Documentation/Images/ParticleSystem/Sample_ParticleSystem_03.png)
- [Plant](Documentation/Images/ParticleSystem/Sample_ParticleSystem_04.png)

##### Fractal
- [GastonJulia](Documentation/Images/Fractal/Sample_Fractal_03.png)
- [Mandelbrot](Documentation/Images/Fractal/Sample_Fractal_01.png)
- [Iterated Function System: Tree](Documentation/Images/Fractal/Sample_Fractal_02.png)

##### Nature-Tree
- [Bloom](Documentation/Images/NatureTree/Sample_NatureTree_01.png)
- [Grow up](Documentation/Images/NatureTree/Dynamic/Dynamic_NatureTree_02.gif)
- [Sway](Documentation/Images/NatureTree/Dynamic/Dynamic_NatureTree_01.gif)

##### Automata
- [Game of life](Documentation/Images/Automata/Sample_CelluarAutomata_01.png)
- [Ink infection](Documentation/Images/Automata/Sample_CelluarAutomata_02.png)

##### AutoDraw
- Painting automatically (another version for WinForm, [Click me!](https://github.com/experdot/ExperDot.AutomaticDrawing))

##### AutoStitch
- Stitching automatically (Disabled)

*A few of models are still in the testing phase.

## Migration
This repository was migrated from UWP to WinUI 3. Summary of the platform change:

| Was | Now |
| --- | --- |
| UWP (`Microsoft.NETCore.UniversalWindowsPlatform` 6.1.4) | Windows App SDK 2.3.1 / WinUI 3 |
| `Win2D.uwp` 1.22.0 | `Microsoft.Graphics.Win2D` 1.4.0 |
| `SharpDX.XAudio2` 4.0.1 (archived 2019) | `Vortice.XAudio2` 3.8.3 |
| `Microsoft.Toolkit.Uwp.UI.Controls` (HamburgerMenu) | Built-in `NavigationView` |
| Non-SDK `.vbproj` | SDK-style projects, central package management |
| `Windows.UI.Colors` | `Microsoft.UI.Colors` |
| `CoreWindow` key events | `UIElement.KeyDown` / `KeyUp` routed events |
| `CoreDispatcher.RunAsync` | `DispatcherQueue.TryEnqueue` |
| `CoreApplication.CreateNewView` | Plain WinUI 3 `Window` instances |

See `MIGRATION.md` for the detailed notes, including what still needs verifying.

## Feedback
* Email: experdot@foxmail.com
* Blog: [@ExperDot](http://www.cnblogs.com/experdot/)
