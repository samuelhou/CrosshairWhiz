# 📜 CrosshairWhiz Changelog & Version History

All notable changes, fixes, and feature updates for **CrosshairWhiz by whiz kid** are documented in this file.

---

## 🛠️ [Unreleased] - Purple/Magenta Fringe Fix

### 🐛 Bug Fixes
- **No more magenta/purple edges on the transparent overlay**: the overlay no longer uses `TransparencyKey = Magenta`. It now renders into a 32-bit premultiplied ARGB surface and presents it with `UpdateLayeredWindow`, so anti-aliased and semi-transparent pixels keep their true per-pixel alpha and blend with the desktop instead of picking up the key colour.
- Works for both vector patterns and imported custom PNG/JPG crosshairs, including custom opacity, scaling, rotation and placement.

---

## 🚀 [v2.2.0] - 2026-08-27 (Custom Image Import Release)

### 🌟 New Features
- **🖼️ Custom PNG / JPG Image Import**: Import any custom crosshair image (.png, .jpg, .bmp, .ico)!
- **📐 Custom Image Scaling Slider**: Scale imported custom images from 10% up to 400%!
- **🎭 10 Ready-Made Gaming Preset Themes**: RedM, CS2, Valorant, FiveM, Apex, Cyberpunk, CoD Sniper, Fortnite, Biohazard, Target Lock!
- **🖼️ 31 Visual Pattern Gallery Grid**: Interactive 31-button visual selection gallery in Studio!
- **🎨 Custom Hex / RGB Color Picker**: Windows Color Dialog Integration + Preset Neon Palette!
- **🔄 0°-360° Rotation Angle Slider**: Rotate any crosshair pattern smoothly to any angle!
- **👁️ Opacity Transparency Slider**: Adjust crosshair opacity from 10% to 100%!
- **🎯 Directional Position Placement Pad**: Precision Directional Pad (`▲` `▼` `◄` `►` `🎯`) for placing the crosshair anywhere on screen!