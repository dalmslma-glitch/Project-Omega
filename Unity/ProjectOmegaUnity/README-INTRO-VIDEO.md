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
