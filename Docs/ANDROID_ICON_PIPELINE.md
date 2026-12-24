# Project Omega Android launcher icons

The master artwork remains at `Source/ProjectOmega/PROJECT_OMEGA_icon_master_512.png`.

Run the **Generate Project Omega Android Icons** workflow from the GitHub Actions tab to create a downloadable ZIP containing:
- Legacy launcher icons for mdpi, hdpi, xhdpi, xxhdpi and xxxhdpi.
- Adaptive icon foreground, XML and background color resources.

The workflow creates an Actions artifact; it does not alter the master image or claim that Unreal packaging has been built or tested. The generated resources are staged under `Build/Android/Icons/res` inside the ZIP. They still need to be connected to the Unreal Android packaging configuration and verified in an actual Android build.
