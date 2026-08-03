# UWP → WinUI 3 migration notes

This document records what changed when EDGameEngine was moved from UWP to
WinUI 3 / Windows App SDK on .NET 10, why each change was necessary, and — most
importantly — **what has not yet been verified by a compiler**.

---

## 1. Verification status

> **The migration was authored in a Linux container with no .NET SDK and no
> network access, so nothing here has been compiled or run.**

Everything below was derived by reading the code and the current API surface. The
first Windows build will almost certainly surface some errors. Treat this section
as the review checklist.

### Verified by inspection
- All 22 projects referenced by `EDGameEngine.sln` exist on disk.
- All 60 `<ProjectReference>` paths resolve to real files.
- Every `<PackageReference>` has exactly one matching `<PackageVersion>` in
  `Directory.Packages.props`; there are no unused or missing entries.
- Every `x:Class` in every `.xaml` has a matching `.xaml.cs`.
- Every VB type consumed from C# exists with the expected name and accessibility.
- The old per-project `<Compile Include>` lists matched the files on disk exactly,
  so switching to SDK-style globbing includes the same set of sources.
- No live references to removed UWP APIs remain anywhere in the tree (the only
  textual matches are in explanatory comments).

### Not verified — check these first
| Risk | Where | Why it is uncertain |
| --- | --- | --- |
| **Package versions resolve** | `Directory.Packages.props` | Versions were taken from nuget.org listings, not a restore. `Vortice.XAudio2 3.8.3` in particular should be confirmed. |
| **Vortice XAudio2 API shape** | `EDGameEngine.Components.Audio/XAudio2/Audio.vb` | Rewritten from the SharpDX original. `XAudio2.XAudio2Create()`, `CreateMasteringVoice()`, `CreateSourceVoice()`, `SoundStream`, `AudioBuffer(...)` and `SubmitSourceBuffer(buffer, packets)` are believed correct for Vortice 3.x but were not compiled. This is the single most likely file to need fixes. |
| **VB consuming WinUI 3 types** | `EDGameEngine.Core.UI` | VB is not an officially supported WinUI 3 language. Referencing the runtime (rather than compiling XAML) is expected to work through CsWinRT projections, but is not a configuration Microsoft tests. |
| **C# consuming VB libraries** | both sample heads | Ordinary assembly references, but the VB `Option Strict`/nullability surface has not been checked against C# nullable analysis. |
| **`Handles`-free event wiring** | `UserGameBox.vb` | Converted from `Handles` clauses to explicit `AddHandler`; the Win2D event signatures should match but were not compiled. |
| **Win2D `CanvasAnimatedControl` in a code-built tree** | `UserGameBox.vb` | The control is now added to a `Grid` from code instead of markup. |
| **MSIX packaging** | both `Package.appxmanifest` | Rewritten for `Windows.Desktop`; not validated by the packaging tooling. |

A GitHub Actions workflow (`.github/workflows-disabled/build.yml`, see that folder's README to enable) builds the solution on
`windows-latest` in Debug and Release. **That workflow is the intended way to get
real verification** — push and read the log.

---

## 2. Why the platform had to change

UWP is in maintenance mode and every dependency the project used is dead or
renamed:

| Dependency | Status |
| --- | --- |
| `Microsoft.NETCore.UniversalWindowsPlatform` 6.1.4 | UWP is maintenance-only |
| `Win2D.uwp` 1.22.0 | Superseded by `Microsoft.Graphics.Win2D` |
| `SharpDX.XAudio2` 4.0.1 | SharpDX archived in 2019, no security servicing |
| `Microsoft.Toolkit.Uwp.UI.Controls` 2.0.0 | Renamed to `CommunityToolkit.*`; `HamburgerMenu` deleted in v5 |

---

## 3. The Visual Basic constraint

**The WinUI 3 XAML compiler supports C# and C++/WinRT only.** There is no VB code
generation for `.xaml` files
([microsoft-ui-xaml#2497](https://github.com/microsoft/microsoft-ui-xaml/issues/2497)).

This shaped two decisions:

1. **`EDGameEngine.Core.UI` keeps its VB implementation but loses its XAML.**
   `UserGameBox` had a trivial visual tree (a Win2D canvas plus an overlay panel),
   so it is now composed in code. `UseWinUI` is deliberately *not* set on this
   project: it needs the WinUI runtime references, not the XAML build task.

2. **Both sample app heads were converted to C#.** This is the supported layout —
   a C# head over VB class libraries. The gallery's ~400 lines of scene content
   were *not* rewritten; they moved into a new VB library,
   `ExampleGallery.Content`, so the sample code that exercises the engine stays in
   the original language.

Net effect: all 18 engine libraries plus the gallery content remain VB. Only the
app shells (~1,000 lines) became C#.

---

## 4. API changes

### Namespaces
- `Windows.UI.Colors` → `Microsoft.UI.Colors` (22 files). Note the `Windows.UI.Color`
  **struct** did *not* move — only the static named-colour class did.
- `Windows.UI.Xaml.*` → `Microsoft.UI.Xaml.*`.
- `Windows.Foundation` (`Rect`, `Size`, `Point`) and `Windows.System.VirtualKey`
  are unchanged.

### Input
UWP read keys from `Window.Current.CoreWindow`. Neither type exists in the Windows
App SDK. `UserGameBox` now handles the `KeyDown`/`KeyUp` **routed events**, which
only fire for a focused element — hence `IsTabStop = True` and taking focus on
pointer press.

### Threading
`CoreDispatcher.RunAsync(priority, ...)` → `DispatcherQueue.TryEnqueue(...)`.
`TryEnqueue` is fire-and-forget, so `SceneWithUI` wraps it in a
`TaskCompletionSource` to preserve the original semantics: scene creation must not
complete until `CreateUI` has actually run on the UI thread.

### Windowing
The gallery's multi-window feature used `CoreApplication.CreateNewView`,
`ApplicationView.GetForCurrentView` and
`ApplicationViewSwitcher.TryShowAsStandaloneAsync`. That whole multi-view model is
gone; WinUI 3 desktop apps just construct another `Window`, which is simpler and
synchronous.

### Navigation
`HamburgerMenu` (Community Toolkit, removed in v5) → the built-in `NavigationView`,
which provides the pane, hamburger button and adaptive collapse that
`HamburgerBox` previously hand-rolled with `SizeChanged` handlers.

---

## 5. Build system

Every project was converted from non-SDK to SDK-style, which removed roughly
120 lines of per-configuration boilerplate each. Newly added at the repo root:

- `Directory.Build.props` — shared TFM, language settings, assembly metadata
- `Directory.Packages.props` — central package management
- `global.json` — pins the SDK band
- `.editorconfig`, `.gitignore` — neither existed before
- `.github/workflows-disabled/build.yml` — no CI existed before (see that folder's README: it needs moving into `.github/workflows/` by a human, as the automation lacked GitHub's `workflows` permission)

**`Option Strict On` is now solution-wide.** It had been `Off` in
`EDGameEngine.Core` and `EDGameEngine.Extras.ActionGame`, which silently permitted
late binding and narrowing conversions in per-frame code. The blanket `NoWarn`
list (`41999,42016..42022,42032,42036,42314`) that hid every implicit-conversion
and unused-variable diagnostic was also removed.

40 boilerplate `AssemblyInfo.vb` and `.rd.xml` files were deleted — the former is
generated by the SDK from `Directory.Build.props`, the latter was a .NET Native
concept with no CoreCLR equivalent.

---

## 6. Bugs found and fixed along the way

These were pre-existing defects, surfaced by the migration rather than caused by it.

1. **Keyboard index out of range.** `KeyboardDescription` indexed a 256-entry array
   with a raw `VirtualKey`. Any key above 255 threw `IndexOutOfRangeException`.
   Fixed with a bounds-checked `IsKeyDown` accessor, which also satisfies
   `Option Strict On`.

2. **Broken asset paths.** Scene code loaded `Back.png`, `Explosion.dds` and
   `Smoke.dds`, but the files on disk are lowercase. Sound paths used `\`
   separators. Both now match the filesystem.

3. **`Audio` disposal.** The `Dispose(disposing)` guard was inverted
   (`If Not disposing Then Return`), so the finalizer path did nothing while still
   forcing every instance onto the finalizer queue. The mastering voice was
   assigned to a local and could be collected while sounds were playing. A bare
   `Catch` swallowed every exception including `OutOfMemoryException`.

4. **Null scene during draw.** `WorldWithUI.Draw` dereferenced
   `ActiveScene.Presenter` without a guard; a scene switch between the update and
   draw ticks would throw.

5. **`ImplicitUsings` vs. `FarseerPhysics.Common.Path`.** The physics project
   inherited `ImplicitUsings=enable`, which adds a global `using System.IO` and
   makes every bare `Path` reference ambiguous. Explicitly disabled.

---

## 7. Vendored physics fork

`FarsserPhysics.UWP` (34.6k lines) turned out to have **zero** Windows Runtime
dependencies — it is portable C# using `System.Numerics`. It therefore targets
plain `net10.0` rather than a Windows TFM, so engine logic and any future test
project can reference it without pulling in the Windows App SDK.

Its code is otherwise left as upstream wrote it: analyzers and nullable analysis
are disabled for that project, because enabling them would produce thousands of
diagnostics in third-party code and make future upstream merges painful.

---

## 8. Auto painter rewrite

`EDGameEngine.Visuals.AutoDraw` reproduces a source image as brush strokes. Its
tracing and scheduling core was rewritten into a new `Painting` namespace
(`PaintingOptions`, `LayerPlan`, `Stroke`, `StrokeTracer`, `PaintingPlanner`),
replacing `DrawingManager`, `SequenceAI` and `Drawing`. The clustering painter
(`ClusterAI` and the `Hierarchy`/`Converter` types) is unchanged and still uses
`Line`/`LineHelper`.

Six defects were fixed. The first three were verified with a standalone port of
both the old and new algorithms run over synthetic masks:

| Defect | Effect | Evidence |
| --- | --- | --- |
| Recursive tracer capped at `DepthMax = 1000` | Long contours truncated | Longest stroke on a 1,711px serpentine: **1652 vs 118** |
| `If Not inBounds Then Return` in the neighbour loop | Whole trace abandoned at any image edge | — |
| `ScanRect` excluded the outer rows/columns | **5,996 px** never seeded on a 1920×1080 image | 36% of a 10×10 image |
| `NewLine` flag split contours at every branch | Fragments discarded as noise | Mean stroke length **38.0 vs 20.0** |
| Six hard-coded parallel arrays sized 7–8 | Any other `LayerCount` threw; `AutoDrawByClusteringModel` already asked for 13 | — |
| `CanvasRenderTarget` never disposed | ~75 MB of VRAM leaked per painting at 1080p/8 layers | — |

Plus three lifetime bugs: `AutoDrawView` cached its canvas in a `Static` local so
a second, differently sized image reused the first canvas; `LayerRender` disposed
one session outside its `If disposing` guard; and planning ran synchronously on
the game loop, freezing the app until the first stroke appeared.

Quality and API changes: planning is now async, cancellable and parallel across
layers; tone banding uses Rec. 601 luma rather than a flat RGB mean; strokes
taper toward their ends; optional seeded jitter avoids a mechanical look; and
`PaintingOptions` exposes the previously hard-coded constants with `Default`,
`Draft` and `Detailed` presets. `AutoDrawByFastAIModel` is renamed
`StrokePainterModel`, with the old name kept as an `<Obsolete>` subclass.

**Not verified:** none of this is compiled either. The Win2D calls
(`GetPixelColors`, `CanvasRenderTarget`, `GaussianBlurEffect`) are unchanged in
shape from the working original, but `PaintingPlanner.PlanAsync` and the
`Parallel.For` planning path are new code.

## 9. Follow-up work

- Run the CI build and fix whatever it reports, starting with `Audio.vb`.
- Consider replacing the vendored Farseer fork with the maintained
  [`nkast.Aether.Physics2D`](https://www.nuget.org/packages/nkast.Aether.Physics2D).
- There is still no test project; the pure-logic parts (`Core.Utilities`,
  fractals, cellular automata, the physics fork) are all straightforwardly
  testable now that they build on plain .NET.
- The painter's clustering path (`ClusterAI`) still has the `Static`-local iteration
  state that was removed from the stroke painter; it deserves the same treatment.
- `Scene_Visuals` case `20003` throws `NotImplementedException`; the gallery tile
  is marked as not implemented but still launches.
