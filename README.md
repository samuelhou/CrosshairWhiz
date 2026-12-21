# 🎯 CrosshairWhiz

> **A high-performance, lightweight, native Windows gaming crosshair overlay — created by whiz kid with zero external dependencies.**

[![Platform](https://img.shields.io/badge/platform-Windows-blue.svg)](https://microsoft.com/windows)
[![Language](https://img.shields.io/badge/language-C%23-green.svg)](https://docs.microsoft.com/dotnet/csharp/)
[![Framework](https://img.shields.io/badge/framework-.NET%20Framework-purple.svg)](https://dotnet.microsoft.com/)
[![Version](https://img.shields.io/badge/version-v2.2.0-success.svg)](CHANGELOG.md)
[![License](https://img.shields.io/badge/license-MIT-orange.svg)](LICENSE)

---

## 📌 Table of Contents
- [✨ Key Features](#-key-features)
- [⌨️ Hotkeys & Controls](#️-hotkeys--controls)
- [📥 Installation & Setup](#-installation--setup)
- [🛠️ Building from Source](#%EF%B8%8F-building-from-source)
- [📂 Repository Architecture](#-repository-architecture)
- [👨‍💻 Author & Credits](#-author--credits)
- [📄 License](#-license)

---

## ✨ Key Features

- **🖼️ Custom Imported Image Crosshairs**: Import any custom PNG, JPG, BMP, or ICO icon file as your crosshair overlay with scaling (10%-400%), transparency, and rotation!
- **🎭 10 Ready-Made Gaming Themes**: 1-click presets for RedM, CS2, Valorant, FiveM, Apex, Cyberpunk, CoD Sniper, Fortnite, Biohazard, and Target Lock!
- **🎨 31 Vector Crosshair Patterns**: Visual gallery of 31 patterns including Dots, Glow Dots, Crosses, Chevrons (`^`, `^^`), Rings, Triangles, Diamonds, Stars, Biohazard, Target Brackets, and Radar Scopes!
- **🖼️ Visual Pattern Gallery Grid**: Select any crosshair pattern visually with 1-click in the interactive Studio Control Panel!
- **🎨 Custom Hex / RGB Color Picker**: Pick preset neon colors or choose any exact custom color from the Windows Color Palette!
- **🔄 0°-360° Rotation Angle & Opacity Sliders**: Full control over crosshair rotation, size, thickness, center gap, and transparency (10-100%)!
- **🎯 Directional Position Placement Pad**: Precision Directional Pad (`▲` `▼` `◄` `►` `🎯`) to position the crosshair EXACTLY anywhere on your screen!
- **🔒 True Click-Through Overlay**: Layered borderless window allows 100% of mouse clicks to pass straight into full-screen and borderless games without input lag or window focus loss.
- **⌨️ In-Game Quick Hotkeys**: `F6` (Toggle Visibility), `F7` (Toggle Lock), `F8` (Cycle Colors), `F9` (Cycle Patterns)!
- **🌐 Native Trilingual Support**: English (Default), Greek (Ελληνικά) and Simplified Chinese (简体中文) with instant dynamic UI translation. Pick the language under the **General & Language** tab; the Studio, tray menu, notifications and dialogs switch immediately.
- **📦 Windows Setup Installer**: Standalone setup wizard (`Setup_CrosshairWhiz.exe`) with auto-start integration.

---

## ⌨️ Hotkeys & Controls

| Shortcut | Action | Description |
| :--- | :--- | :--- |
| `F6` | **Toggle Visibility** | Show / Hide crosshair overlay instantly |
| `F7` | **Toggle Lock** | Switch between Game Click-Through Mode and Edit Mode |
| `F8` | **Cycle Colors** | Cycle through vibrant neon colors in-game |
| `F9` | **Cycle Patterns** | Cycle through all 31 vector patterns in-game |

---

## 📥 Installation & Setup

### Option 1: Automated Installer (Recommended)
1. Download **`Setup_CrosshairWhiz.exe`** from the [Releases](../../releases) section.
2. Run the installer and click **🚀 Install Now**.
3. CrosshairWhiz will install to `%LOCALAPPDATA%\CrosshairWhiz`, create Desktop & Start Menu shortcuts, and run in your System Tray.

### Option 2: Portable Executable
1. Download **`CrosshairWhiz.exe`** from the [Releases](../../releases) section.
2. Place it in any folder and run it directly — zero installation required!

---

## 🛠️ Building from Source

CrosshairWhiz is built using Microsoft C# Compiler (`csc.exe`) included natively with all Windows installations. No external SDKs, Visual Studio, or Python dependencies are required.

```cmd
# Clone the repository
git clone https://github.com/whizkid-dev/CrosshairWhiz.git
cd CrosshairWhiz

# Execute the automated build script
build.bat
```

Running `build.bat` automatically generates:
- `CrosshairWhiz.exe` (Main application binary)
- `Setup_CrosshairWhiz.exe` (Windows Setup Installer wizard)

### 简体中文界面
打开托盘菜单 → **打开准星设置** → **通用与语言** 选项卡 → 在「界面语言」下拉框中选择 **简体中文 (Simplified Chinese)**，界面会立即切换为简体中文；点击 **应用并锁定** 后语言选择会写入 `config.ini`（`Language=zh`），下次启动保持不变。若 `config.ini` 中没有 `Language` 项，首次启动会自动跟随 Windows 显示语言。

---

## 📂 Repository Architecture

```
CrosshairWhiz/
├── src/
│   ├── Program.cs           # Entry point, System Tray Icon & Global Hotkey Loop
│   ├── CrosshairForm.cs     # Borderless per-pixel-alpha layered overlay window with custom PNG renderer
│   ├── LayeredSurface.cs    # 32-bit PArgb offscreen surface presented via UpdateLayeredWindow (no colour key)
│   ├── CrosshairStyle.cs    # 31 Vector crosshair rendering algorithms & rotation
│   ├── SettingsForm.cs      # Studio v2.2 Control Panel with Custom PNG tab, Themes & Gallery
│   ├── LanguageManager.cs   # Trilingual English / Greek / Simplified Chinese localization engine
│   ├── AppSettings.cs       # Configuration persistence & INI storage
│   ├── SetupProgram.cs      # Windows Setup Installer wizard
│   ├── Win32Api.cs          # P/Invoke Win32 API wrappers for click-through
│   └── GenerateIcon.cs      # Custom 256x256 target reticle icon generator
├── releases/
│   ├── Setup_CrosshairWhiz.exe   # Pre-compiled Windows Installer
│   └── CrosshairWhiz.exe         # Pre-compiled Portable Binary
├── build.bat                # Automated compilation batch script
├── app.ico                  # Embedded 256x256 application icon
├── app.png                  # Icon PNG preview
├── README.md                # Project documentation
├── CHANGELOG.md             # Version history & update notes
└── LICENSE                  # MIT License
```

---

## 👨‍💻 Author & Credits

Designed & Developed by **whiz kid** ([whizkid-dev](https://github.com/whizkid-dev)).

---

## 📄 License

This project is licensed under the **MIT License** - see the [LICENSE](LICENSE) file for details.
