#!/usr/bin/env python3
"""Generate Project Omega launcher resources for Unreal Engine Android packaging."""
from pathlib import Path
from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
SOURCE = ROOT / "Source/ProjectOmega/PROJECT_OMEGA_icon_master_512.png"
OUT = ROOT / "Build/Android/Icons"
UE_RES = ROOT / "Build/Android/UnrealBuildAndroid/res"

MIPMAP_SIZES = {
    "mipmap-mdpi": 48,
    "mipmap-hdpi": 72,
    "mipmap-xhdpi": 96,
    "mipmap-xxhdpi": 144,
    "mipmap-xxxhdpi": 192,
}
DRAWABLE_SIZES = {
    "drawable-ldpi": 36,
    "drawable-mdpi": 48,
    "drawable-hdpi": 72,
    "drawable-xhdpi": 96,
    "drawable-xxhdpi": 144,
    "drawable-xxxhdpi": 192,
}

if not SOURCE.is_file():
    raise SystemExit(f"Master icon not found: {SOURCE}")

with Image.open(SOURCE) as im:
    master = im.convert("RGBA")
    if master.width != master.height:
        side = min(master.size)
        left = (master.width - side) // 2
        top = (master.height - side) // 2
        master = master.crop((left, top, left + side, top + side))

    # Keep the original Android Studio-style resource pack.
    for folder, size in MIPMAP_SIZES.items():
        dest = OUT / "res" / folder
        dest.mkdir(parents=True, exist_ok=True)
        master.resize((size, size), Image.Resampling.LANCZOS).save(
            dest / "ic_launcher.png", optimize=True
        )

    adaptive = Image.new("RGBA", (432, 432), (0, 0, 0, 0))
    artwork = master.resize((288, 288), Image.Resampling.LANCZOS)
    adaptive.alpha_composite(artwork, ((432 - 288) // 2, (432 - 288) // 2))

    for root in (OUT / "res", UE_RES):
        drawable = root / "drawable"
        drawable.mkdir(parents=True, exist_ok=True)
        adaptive.save(drawable / "ic_launcher_foreground.png", optimize=True)

    # Unreal Engine's standard Android icon resource is drawable/icon.png.
    for folder, size in DRAWABLE_SIZES.items():
        dest = UE_RES / folder
        dest.mkdir(parents=True, exist_ok=True)
        master.resize((size, size), Image.Resampling.LANCZOS).save(
            dest / "icon.png", optimize=True
        )

    # Also retain the high-resolution default resource and mipmap adaptive icons.
    default_drawable = UE_RES / "drawable"
    master.resize((192, 192), Image.Resampling.LANCZOS).save(
        default_drawable / "icon.png", optimize=True
    )

    for root in (OUT / "res", UE_RES):
        anydpi = root / "mipmap-anydpi-v26"
        anydpi.mkdir(parents=True, exist_ok=True)
        adaptive_xml = (
            '<?xml version="1.0" encoding="utf-8"?>\\n'
            '<adaptive-icon xmlns:android="http://schemas.android.com/apk/res/android">\\n'
            '    <background android:drawable="@color/omega_icon_background" />\\n'
            '    <foreground android:drawable="@drawable/ic_launcher_foreground" />\\n'
            '</adaptive-icon>\\n'
        )
        (anydpi / "ic_launcher.xml").write_text(adaptive_xml, encoding="utf-8")
        (anydpi / "ic_launcher_round.xml").write_text(adaptive_xml, encoding="utf-8")
        values = root / "values"
        values.mkdir(parents=True, exist_ok=True)
        (values / "colors.xml").write_text(
            '<?xml version="1.0" encoding="utf-8"?>\\n'
            '<resources>\\n'
            '    <color name="omega_icon_background">#101820</color>\\n'
            '</resources>\\n',
            encoding="utf-8",
        )

print(f"Generated icon archive resources in {OUT}")
print(f"Generated Unreal Engine Android overrides in {UE_RES}")
