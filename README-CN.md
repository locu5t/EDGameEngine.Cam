Translation：[English](./README.md)

## ExperDot.EDGameEngine
适用于 Windows 的 2D 游戏图形引擎，基于 WinUI 3 与 Windows App SDK 构建。

## 最新更新
- 已从 UWP 迁移至 **WinUI 3 / Windows App SDK（.NET 10）**，详见[迁移说明](#迁移说明)。
- 接近真实的 2D 世界，已加入 FarseerPhysics 引擎！

![Physics](Documentation/Images/Physics/Sample_Physic_01.png)

## 环境要求
- Windows 10 2004（内部版本 19041）或更高版本
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022/2026，并安装 **Windows 应用程序开发** 工作负载；或使用 .NET CLI

## 生成
```
dotnet build EDGameEngine.sln -c Release -p:Platform=x64
```

本解决方案仅能在 Windows 上生成：WinUI 3 与 Win2D 均为 Windows 原生技术。

运行示例：
```
dotnet run --project ExampleGallery      -p:Platform=x64
dotnet run --project Samples.ActionGame  -p:Platform=x64
```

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
