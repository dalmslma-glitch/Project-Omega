#!/usr/bin/env python3
"""Generate Android launcher icon resources from the checked-in PROJECT OMEGA master icon."""
from pathlib import Path
from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
SOURCE = ROOT / "Source/ProjectOmega/PROJECT_OMEGA_icon_master_512.png"
OUT = ROOT / "Build/Android/Icons"
SIZES = {"mipmap-mdpi": 48, "mipmap-hdpi": 72, "mipmap-xhdpi": 96,
         "mipmap-xxhdpi": 144, "mipmap-xxxhdpi": 192}

if not SOURCE.is_file():
    raise SystemExit(f"Master icon not found: {SOURCE}")

with Image.open(SOURCE) as im:
    master = im.convert("RGBA")
    if master.width != master.height:
        side = min(master.size)
        left = (master.width - side) // 2
        top = (master.height - side) // 2
        master = master.crop((left, top, left + side, top + side))
    for folder, size in SIZES.items():
        dest = OUT / "res" / folder
        dest.mkdir(parents=True, exist_ok=True)
        master.resize((size, size), Image.Resampling.LANCZOS).save(dest / "ic_launcher.png", optimize=True)

    # Adaptive icon foreground: keep artwork inside Android's central safe zone.
    adaptive = Image.new("RGBA", (432, 432), (0, 0, 0, 0))
    artwork = master.resize((288, 288), Image.Resampling.LANCZOS)
    adaptive.alpha_composite(artwork, ((432 - 288) // 2, (432 - 288) // 2))
    drawable = OUT / "res" / "drawable"
    drawable.mkdir(parents=True, exist_ok=True)
    adaptive.save(drawable / "ic_launcher_foreground.png", optimize=True)

    anydpi = OUT / "res" / "mipmap-anydpi-v26"
    anydpi.mkdir(parents=True, exist_ok=True)
    (anydpi / "ic_launcher.xml").write_text(
        '<?xml version="1.0" encoding="utf-8"?>\n'
        '<adaptive-icon xmlns:android="http://schemas.android.com/apk/res/android">\n'
        '    <background android:drawable="@color/omega_icon_background" />\n'
        '    <foreground android:drawable="@drawable/ic_launcher_foreground" />\n'
        '</adaptive-icon>\n', encoding="utf-8")
    values = OUT / "res" / "values"
    values.mkdir(parents=True, exist_ok=True)
    (values / "colors.xml").write_text(
        '<?xml version="1.0" encoding="utf-8"?>\n'
        '<resources>\n'
        '    <color name="omega_icon_background">#101820</color>\n'
        '</resources>\n', encoding="utf-8")

print(f"Generated Android icon resources in {OUT}")
