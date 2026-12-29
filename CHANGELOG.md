# 📜 CrosshairWhiz Changelog & Version History

All notable changes, fixes, and feature updates for **CrosshairWhiz by whiz kid** are documented in this file.

---

## 🎯 [Unreleased] - Pixel-Centred Even-Width Reticles

### 🐛 Bug Fixes
- **Even-width crosshairs now sit exactly on the screen centre**: the overlay box is centred on the screen's 2×2 central pixel group, but GDI+ anti-aliasing was drawing the reticle half a pixel right and down (on the centre of pixel 200). Even-width strokes and filled-only patterns now use the pixel-grid line as their centre, so the default CrossDot (thickness 2) is within 0.02 px of the true centre instead of 0.5 px off, and stays crisp. Odd stroke widths keep their crisp, pixel-aligned rendering (inherently ±0.5 px on an even-pixel screen). Custom PNG/JPG crosshairs are unchanged: even dimensions were already exact.

---

## 🌏 [Unreleased] - Simplified Chinese Localization

### 🌟 New Features
- **Simplified Chinese (简体中文) UI**: the Studio, tray menu, balloon notifications and About/Update dialogs are now fully translated. Select **简体中文 (Simplified Chinese)** under **General & Language**; the switch is live and is saved as `Language=zh`.
- **Localized pattern names**: all 31 vector patterns and 10 preset themes have Chinese names.
- **Windows UI font**: the Chinese UI uses Microsoft YaHei UI with decorative symbols that the font cannot render removed, so no empty boxes appear.
- **Automatic first-run language**: when `config.ini` has no `Language` entry, the app follows the Windows display language (Chinese, Greek or English). English and Greek remain available and unchanged.
- **Reset Defaults keeps your language**: the language is a UI preference and is no longer reset to English.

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
