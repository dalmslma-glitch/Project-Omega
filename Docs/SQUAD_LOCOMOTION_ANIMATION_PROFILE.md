# Squad locomotion animation profile

`UOmegaSquadAnimationProfile` is the authoring contract for a human squad member's locomotion setup.

## Required content

Create a Data Asset from `OmegaSquadAnimationProfile` and assign:

- An Animation Blueprint class compatible with the character's body skeleton.
- Idle, walk, run, turn-left, and turn-right animation sequences.

Assign it to **Default Squad Animation Profile** on the squad character, then call **Apply Default Squad Animation Profile** during character setup. The apply method refuses incomplete profiles and only switches the body mesh to Animation Blueprint mode after all required references exist.

## Animation Blueprint responsibility

The Animation Blueprint must read the owning character's movement state (for example, planar speed, movement direction, and falling state) and blend the imported locomotion clips. The sequence references in the profile are required-content checks and review references; they are not automatically played or blended by this C++ layer. Build a proper locomotion state machine and turn handling in the Animation Blueprint.

## Quality and validation gates

- Use animation assets retargeted to the exact body skeleton; verify root motion/in-place expectations and foot contact.
- Check idle-to-walk, walk-to-run, stop, start, turns, slopes, and formation movement in Unreal Editor.
- Keep distinct human body/head meshes and compatible rigs per appearance profile.
- Test animation update cost, mesh LODs, and frame time on target Android devices.
- This repository change adds setup plumbing only. It does not add animation binaries, an Animation Blueprint, or a tested playable build. Unreal 5.6 compilation and device QA remain outstanding.
