Translation：[English](./README.md)

## ExperDot.EDGameEngine
适用于 Windows 的 2D 游戏图形引擎，基于 WinUI 3 与 Windows App SDK 构建。

## 最新更新
- 已从 UWP 迁移至 **WinUI 3 / Windows App SDK（.NET 10）**，详见[迁移说明](#迁移说明)。
- 接近真实的 2D 世界，已加入 FarseerPhysics 引擎！

![Physics](Documentation/Images/Physics/Sample_Physic_01.png)

## 环境要求
- **Windows** 10 2004（内部版本 19041）或更高版本。本解决方案无法在 Linux 或
  macOS 上生成或运行：WinUI 3 与 Win2D 均为 Windows 原生技术。
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022（17.10 及以上）或 2026，并安装 **Windows 应用程序开发**
  工作负载，它会一并安装 Windows App SDK 与 WinUI 生成工具。仅用 CLI 也能生成，
  但请留意下文说明。
- 若要运行打包版应用，需启用**开发人员模式**（设置 → 系统 → 开发者选项）。
  未启用时 Windows 会拒绝部署未签名的 MSIX 包。

## 运行示例

共有两个可运行的应用：`ExampleGallery`（浏览全部可视化与组件示例）和
`Samples.ActionGame`（平台跳跃游戏）。

### 使用 Visual Studio（最简单）
1. 打开 `EDGameEngine.sln`。
2. 将平台设置为 **x64**（或 ARM64）。没有 `Any CPU` 选项：WinUI 3 必须指定架构。
3. 右键 `ExampleGallery` → **设为启动项目**。
4. 按 **F5**。

每个应用都有两个启动配置：**Packaged** 会部署 MSIX，需要开发人员模式；
**Unpackaged** 直接运行 `.exe`，需要已安装 Windows App SDK 运行时。
可在运行按钮旁的下拉框中选择。

### 使用命令行
生成与预期一致：
```
dotnet build EDGameEngine.sln -c Release -p:Platform=x64
```

**这些项目不支持 `dotnet run`。** 它们设置了 `WindowsPackageType=MSIX`，
输出必须先部署为程序包才能启动；而 `dotnet run` 只会直接启动 `.exe`，
由于应用没有包标识（package identity）而失败。请改用以下方式之一。

以非打包方式运行，无需部署，也无需开发人员模式：
```
dotnet build ExampleGallery -c Debug -p:Platform=x64 -p:WindowsPackageType=None
.\ExampleGallery\bin\x64\Debug\net10.0-windows10.0.26100.0\ExampleGallery.exe
```

或生成自包含 `.exe`，运行时一并打包，目标机器无需预先安装：
```
dotnet publish ExampleGallery -c Release -r win-x64 ^
  -p:WindowsPackageType=None -p:WindowsAppSDKSelfContained=true
```

或生成并安装真正的 MSIX 包（需要开发人员模式）：
```
dotnet build ExampleGallery -c Release -p:Platform=x64 ^
  -p:GenerateAppxPackageOnBuild=true -p:UapAppxPackageBuildMode=SideloadOnly
```
然后运行 `ExampleGallery\AppPackages\` 下生成的 `Install.ps1`。

把 `ExampleGallery` 换成 `Samples.ActionGame` 即可运行平台跳跃游戏。

> **注意：** 本次移植尚未经过编译验证——完成时环境中没有可用的 .NET SDK。
> 首次运行时预计需要修复一些生成错误，`MIGRATION.md` 列出了最可能需要关注的部分。
> `.github/workflows-disabled/` 中的 CI 工作流正是用于暴露这些问题的。

## 引擎功能
- 使用 Win2D（`Microsoft.Graphics.Win2D`）渲染图形
- 通过 XAudio2 播放音乐和音效
- 处理键盘和指针输入
- 支持场景内嵌 XAML 控件
- 提供平台跳跃游戏引擎
- 提供 FarseerPhysics 物理引擎，支持 2D 物理仿真

## 项目结构
| 分区 | 项目 |
| --- | --- |
| 核心 | `EDGameEngine.Core`、`.Core.Graphics`、`.Core.UI`、`.Core.Utilities` |
| 组件 | `.Components.Animation`、`.Audio`、`.Behavior`、`.Effect`、`.Trigger` |
| 可视化 | `.Visuals.AutoDraw`、`.AutoStitch`、`.CA`、`.Fractal`、`.Particles`、`.Plant`、`.Pointer`、`.StateMachine` |
| 扩展 | `EDGameEngine.Extras.ActionGame` |
| 物理 | `FarsserPhysics.UWP`（Farseer 的内置分支） |
| 示例 | `ExampleGallery` + `ExampleGallery.Content`、`Samples.ActionGame` |

引擎类库使用 **Visual Basic** 编写，两个示例程序的外壳使用 **C#**。这样划分是必要的：
WinUI 3 的 XAML 编译器只为 C# 和 C++/WinRT 生成代码隐藏文件。引擎代码保持 VB 不变，
由 C# 外壳直接引用。

## 游戏模型
核心库或模型库为您提供丰富的的游戏模型

##### 几何图元
- 线段、矩形、圆
- 不规则多边形

##### 粒子系统
- [粒子集群](Documentation/Images/ParticleSystem/Sample_ParticleSystem_01.png)
- [水花飞溅](Documentation/Images/ParticleSystem/Sample_ParticleSystem_02.png)
- [光芒四射](Documentation/Images/ParticleSystem/Sample_ParticleSystem_03.png)
- [枝繁叶茂](Documentation/Images/ParticleSystem/Sample_ParticleSystem_04.png)

##### 分形
- [朱利亚集](Documentation/Images/Fractal/Sample_Fractal_03.png)
- [曼德布罗集](Documentation/Images/Fractal/Sample_Fractal_01.png)
- [迭代函数系统：树木](Documentation/Images/Fractal/Sample_Fractal_02.png)

##### 自然树
- [树枝/花朵贴图](Documentation/Images/NatureTree/Sample_NatureTree_01.png)
- [植物生长](Documentation/Images/NatureTree/Dynamic/Dynamic_NatureTree_02.gif)
- [植物摇曳](Documentation/Images/NatureTree/Dynamic/Dynamic_NatureTree_01.gif)

##### 自动机
- [生命游戏](Documentation/Images/Automata/Sample_CelluarAutomata_01.png)
- [水墨侵染](Documentation/Images/Automata/Sample_CelluarAutomata_02.png)

##### 自动绘图
- 全自动绘制图形（WinForm 版本，[点击查看](https://github.com/experdot/ExperDot.AutomaticDrawing)）

##### 自动拼图
- 全自动拼接图像（暂不可用）

*上述部分可视化模型仍在测试阶段，随后会有较大的改动

## 迁移说明
本仓库已由 UWP 迁移至 WinUI 3，平台变更概要如下：

| 原方案 | 现方案 |
| --- | --- |
| UWP（`Microsoft.NETCore.UniversalWindowsPlatform` 6.1.4） | Windows App SDK 2.3.1 / WinUI 3 |
| `Win2D.uwp` 1.22.0 | `Microsoft.Graphics.Win2D` 1.4.0 |
| `SharpDX.XAudio2` 4.0.1（2019 年已归档） | `Vortice.XAudio2` 3.8.3 |
| `Microsoft.Toolkit.Uwp.UI.Controls`（HamburgerMenu） | 内置 `NavigationView` |
| 旧式 `.vbproj` | SDK 样式项目，集中包版本管理 |
| `Windows.UI.Colors` | `Microsoft.UI.Colors` |
| `CoreWindow` 按键事件 | `UIElement.KeyDown` / `KeyUp` 路由事件 |
| `CoreDispatcher.RunAsync` | `DispatcherQueue.TryEnqueue` |
| `CoreApplication.CreateNewView` | 普通的 WinUI 3 `Window` 实例 |

详细说明（含仍需验证的事项）请参见 `MIGRATION.md`。

## 联系方式
* 邮件：experdot@foxmail.com
* 博客园: [@ExperDot](http://www.cnblogs.com/experdot/)
