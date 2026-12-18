# Overboardz

A 3D hypercasual mobile game created as a team project for **Trnava Game Jam 2026**.

**Unity 6 · C# · Android · Physics-based gameplay**

[Download on itch.io](https://savdenx.itch.io/overboardz) | [Watch gameplay on YouTube](https://www.youtube.com/watch?v=sY1Gp4k6-2A) | [Game jam submission](https://itch.io/jam/trnava-game-jam-2026/rate/4954751)

## Gameplay

The goal is to keep falling objects balanced on a board. Tilt your phone to control the board, keep the objects on it long enough to earn points, and try to survive as difficulty increases.

- Motion-based board controls using the mobile device's sensors, with keyboard input for desktop testing.
- Physics-based falling objects, impacts and friction.
- Wind that gradually changes the board's tilt.
- Different object types, scoring and progressively increasing difficulty.

## Screenshots

<p align="center">
<a href="https://img.itch.zone/aW1hZ2UvNDk1NDc1MS8yOTk3NDAzNy5qcGc=/original/sGBq31.jpg"><img width="260" alt="Overboardz gameplay screenshot 1" src="https://img.itch.zone/aW1hZ2UvNDk1NDc1MS8yOTk3NDAzNy5qcGc=/347x500/7FXoFb.jpg"></a>
<a href="https://img.itch.zone/aW1hZ2UvNDk1NDc1MS8yOTk3NDAzOC5qcGc=/original/JtEUR5.jpg"><img width="260" alt="Overboardz gameplay screenshot 2" src="https://img.itch.zone/aW1hZ2UvNDk1NDc1MS8yOTk3NDAzOC5qcGc=/347x500/ZsfLKK.jpg"></a>
<a href="https://img.itch.zone/aW1hZ2UvNDk1NDc1MS8yOTk3NDAzMi5qcGc=/original/1NYtb5.jpg"><img width="260" alt="Overboardz gameplay screenshot 3" src="https://img.itch.zone/aW1hZ2UvNDk1NDc1MS8yOTk3NDAzMi5qcGc=/347x500/ikqykX.jpg"></a>
</p>
<p align="center">
<a href="https://img.itch.zone/aW1hZ2UvNDk1NDc1MS8yOTk3NDAzNC5qcGc=/original/dhtGQh.jpg"><img width="260" alt="Overboardz gameplay screenshot 4" src="https://img.itch.zone/aW1hZ2UvNDk1NDc1MS8yOTk3NDAzNC5qcGc=/347x500/28JycP.jpg"></a>
<a href="https://img.itch.zone/aW1hZ2UvNDk1NDc1MS8yOTk3NDAzMy5qcGc=/original/BK%2Ftnm.jpg"><img width="260" alt="Overboardz gameplay screenshot 5" src="https://img.itch.zone/aW1hZ2UvNDk1NDc1MS8yOTk3NDAzMy5qcGc=/347x500/ztBbGm.jpg"></a>
<a href="https://img.itch.zone/aW1hZ2UvNDk1NDc1MS8yOTk3NDAzNi5qcGc=/original/S2FLns.jpg"><img width="260" alt="Overboardz gameplay screenshot 6" src="https://img.itch.zone/aW1hZ2UvNDk1NDc1MS8yOTk3NDAzNi5qcGc=/347x500/IUwTau.jpg"></a>
</p>

## Gameplay video

[![Overboardz gameplay video](https://i.ytimg.com/vi/sY1Gp4k6-2A/hqdefault.jpg)](https://www.youtube.com/watch?v=sY1Gp4k6-2A)

## Code overview

The following gameplay scripts are included in this repository:

| Script | Responsibility |
| --- | --- |
| [BoardTiltController.cs](Assets/Scripts/BoardTiltController.cs) | Device motion input, board rotation, wind, impact response and snap-stop effects. |
| [FallingItem.cs](Assets/Scripts/FallingItem.cs) | Item physics, collision handling, hold timers, scoring and failure detection. |
| [GameManager.cs](Assets/Scripts/GameManager.cs) | Item spawning, difficulty progression, score UI, audiovisual feedback and game-over state. |
| [TapToStart.cs](Assets/Scripts/TapToStart.cs) | Tap-to-start interaction and game initialization. |
| [GameOverRestart.cs](Assets/Scripts/GameOverRestart.cs) | Restart interaction and scene reload. |

## Development

The original game was developed with **Unity 6000.5.10f1**, the Unity Input System (1.20.0), TextMesh Pro and the Universal Render Pipeline.

This is a **portfolio source-code snapshot**, not the complete runnable Unity project. It intentionally excludes scenes, prefabs, third-party model and texture packs, audio files, fonts, editor settings and the original Git history. The scripts can be examined independently; reproducing the playable game requires setting up the scenes, Inspector references and properly licensed assets in Unity. The Android build is available through the official itch.io page linked above.

## Credits

Developed by the Overboardz game jam team. Third-party assets featured in the game include Synty Studios' POLYGON packs and audio from Pixabay (Universfield and XtremeFreddy). The original asset files are not included here.

This repository is for showcasing the game's development; no open-source license is granted by this snapshot.
