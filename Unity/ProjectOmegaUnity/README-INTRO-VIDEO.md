# PROJECT OMEGA — Automatic Intro Video

The Unity port now includes `Assets/Scripts/OmegaIntroVideoController.cs`, a startup controller for the cinematic intro.

## Unity scene setup

1. Create an `Intro` scene and place it first in **File → Build Settings → Scenes In Build**.
2. Add a Canvas set to **Screen Space - Overlay** with a full-screen RawImage (16:9 video surface). Add a VideoPlayer component to a GameObject in the scene.
3. Create/import the final PROJECT OMEGA trailer as a Unity VideoClip (MP4/H.264 is a practical Android target). Assign it to `Intro Clip` on `OmegaIntroVideoController`.
4. Assign the VideoPlayer, RawImage, and (optional) AudioSource. Set the VideoPlayer Render Mode to **Render Texture**, create a RenderTexture, assign it to the VideoPlayer Target Texture, and assign that texture to the RawImage.
5. Set `Main Menu Scene Name` to the exact name of the menu scene and add that scene to **Scenes In Build**.
6. Add a Skip button and connect its OnClick event to `OmegaIntroVideoController.SkipIntro()`.
7. Keep the video asset inside the project so it is included in the APK and can play offline. Test playback and audio on an Android device before release.

## Current status

The playback controller is committed. The trailer video file, scene, UI references, Build Settings configuration, and Android playback test are still required; the script does not create cinematic footage by itself.

## Approved trailer shot sequence

Use this sequence when the final cinematic footage is produced:

- **Opening emblem:** metallic eagle and PROJECT OMEGA title, black/silver lighting with ember-orange highlights.
- **Commanders reveal:** two visibly different soldiers, squad leader and deputy; preserve their separate face references when supplied.
- **Combat montage:** helicopter flyovers, advancing tanks, armored vehicles, infantry movement, distant explosions, smoke and sparks.
- **Location montage:** Syrian-inspired urban streets and landscapes, followed by London-inspired city views. Treat these as visual inspirations until licensed/reference map assets are integrated.
- **Final title:** both commanders together, then the eagle emblem and PROJECT OMEGA title.

Keep the composition 16:9. Use a cinematic score only when a properly licensed or original audio track is available. Do not add flags or WISAL branding.

## Build gate

Do not mark the intro as complete until the actual video file is committed/imported, the Intro and MainMenu scenes are configured in Build Settings, the controller references are assigned, and playback/skip/end-transition are tested on an Android device. The controller code alone is not a finished intro.
