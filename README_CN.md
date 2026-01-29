# StarMapExample

本项目是 **StarMap** 项目的调用示例。

## 项目说明

这个项目的主要目的是演示如何集成和调用 **StarMap** 核心库。它主要展示了在 .NET 10 环境下，结合 Avalonia UI 框架，如何在不同平台（Windows 和 Android）上通过 `libStarMap` 进行星图渲染和交互。

请注意，本项目侧重于代码集成的演示，而非作为一个功能完备的星图软件产品。

## 包含内容

- StarMap 核心库的调用范例。
- 基于 Avalonia 和 OpenGL ES 的渲染集成示例。
- 基础资源文件 (来自[stellarium-web-engine](https://github.com/Stellarium/stellarium-web-engine))

## 运行指南

### 环境要求

- Visual Studio 2026
- .NET 10 SDK
- Android SDK (如需进行 Android 开发)

### 如何运行

1. **Windows桌面端**
   - 将 `StarMapExample.Desktop` 设置为启动项目。
   - 运行程序。

2. **Android**
   - 将 `StarMapExample.Android` 设置为启动项目。
   - 连接设备并运行 (默认仅包含arm64-v8a架构native文件，如需模拟器或其他架构设备运行，请自行编译添加文件到StarMapExample.Android项目libs下对应的目录)。
