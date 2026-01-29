# StarMapExample

This project is an example of invoking the **StarMap** project.

## Project Description

The main purpose of this project is to demonstrate how to integrate and invoke the **StarMap** core library. It primarily shows how to perform star map rendering and interaction via `libStarMap` on different platforms (Windows and Android) in a .NET 10 environment, combined with the Avalonia UI framework.

Please note that this project focuses on demonstrating code integration, rather than serving as a fully functional star map software product.

## Contents

- Invocation examples of the StarMap core library.
- Rendering integration examples based on Avalonia and OpenGL ES.
- Basic resource files (from [stellarium-web-engine](https://github.com/Stellarium/stellarium-web-engine))

## Running Guide

### Requirements

- Visual Studio 2026
- .NET 10 SDK
- Android SDK (if Android development is needed)

### How to Run

1. **Windows Desktop**
   - Set `StarMapExample.Desktop` as the startup project.
   - Run the program.

2. **Android**
   - Set `StarMapExample.Android` as the startup project.
   - Connect the device and run (By default, only arm64-v8a architecture native files are included. If you need to run on an emulator or other architecture devices, please compile and add the files to the corresponding directory under libs in the StarMapExample.Android project yourself).
