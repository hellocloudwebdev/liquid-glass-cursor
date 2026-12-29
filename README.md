# Apple Liquid Glass Cursor (Arrow Only) for Windows

A clean, native Windows `.cur` cursor featuring an Apple Liquid Glass rounded-delta arrow. Changes **only** the Normal Select (`Arrow`) pointer while keeping all other 14 Windows cursors completely untouched.

![Preview](assets/preview.png)

## Features
- **Arrow Only:** Replaces only the primary pointer; Hand, I-Beam, Wait, and resize cursors remain Windows Default.
- **Multi-DPI Sharpness:** Embedded `32px`, `48px`, `64px`, and `96px` 32-bit BGRA frames rendered from a 512×512 signed-distance-field glass shader.
- **Zero Background RAM:** Pure native Windows cursor — no dock apps, overlays, or background processes.
- **One-Click EXE Install & Uninstall:** Compiles to standalone `.exe` files with `Arrow.cur` embedded inside.

## Quick Install (Windows)
### Option A: Download Pre-Built `.exe` from Releases
1. Go to **Releases** and download **`AppleLiquidGlassArrow-Setup.exe`**.
2. Double-click it — your pointer updates immediately (no admin rights or reboot needed).
3. Run **`AppleLiquidGlassArrow-Uninstall.exe`** anytime to revert to Windows Default.

### Option B: Build the `.exe` Files Locally (Zero Dependencies)
1. Clone this repository:
   ```powershell
   git clone https://github.com/hellocloudwebdev/liquid-glass-cursor.git
   cd liquid-glass-cursor
   ```
2. Double-click **`installer\Build-EXE.bat`**.
3. Your standalone executables will be created in **`dist\`**:
   - `dist\AppleLiquidGlassArrow-Setup.exe`
   - `dist\AppleLiquidGlassArrow-Uninstall.exe`

### Option C: Instant Script Install
Double-click **`installer\Install.bat`** (or **`installer\Uninstall.bat`** to revert).

## License
MIT

---

## Support

If you find this project helpful, consider supporting my work:

[![Buy Me a Coffee](https://img.shields.io/badge/Buy_Me_a_Coffee-neerajdeve-FFDD00?style=for-the-badge&logo=buy-me-a-coffee&logoColor=black)](https://buymeacoffee.com/neerajdeve)
