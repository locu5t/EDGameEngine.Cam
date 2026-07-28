Translation:[Simple-Chinese](./README-CN.md)(简体中文)

## Introduction
2D game engine for Windows, built on WinUI 3 and the Windows App SDK.

## Newest activity
- Migrated from UWP to **WinUI 3 / Windows App SDK on .NET 10**. See [Migration](#migration).
- Realistic 2D world. The engine now includes FarseerPhysics!

![Physics](Documentation/Images/Physics/Sample_Physic_01.png)

## Requirements
- Windows 10 version 2004 (build 19041) or later
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022/2026 with the **Windows application development** workload,
  or the .NET CLI

## Building
```
dotnet build EDGameEngine.sln -c Release -p:Platform=x64
```

The solution builds on Windows only: WinUI 3 and Win2D are Windows-native.

To run a sample:
```
dotnet run --project ExampleGallery      -p:Platform=x64
dotnet run --project Samples.ActionGame  -p:Platform=x64
```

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
