# Cherry Arcade

A three-reel Unity slot game built around the supplied purple cabinet and symbol artwork. Choose a bet, spin the reels, and match all three **center-line symbols** to win simulated credits.

**Unity:** 6000.7.0f1 | **Rendering:** Built-in + uGUI | **Target:** WebGL | **Scene:** `Assets/Scenes/MainGame.unity`

## Play the included WebGL build

No Unity installation is needed to play the build. Use a desktop browser with WebGL 2 enabled.

**Windows:** Install Python 3 if needed, then double-click `Play-WebGL.cmd`. Keep the server window open while playing.

**Any platform:** From the project folder, run:

```sh
python Tools/serve.py
```

Open **http://127.0.0.1:8080/** if the browser does not open automatically. If the port is busy, run `python Tools/serve.py --port 8081`.

The complete build is committed at `Build/WebGL`. Serve this folder over HTTP; opening `index.html` directly with `file://` is not supported. The build uses uncompressed files so a basic HTTP server works without custom compression headers. For public hosting, upload the **whole** `Build/WebGL` folder, retaining the nested `Build` directory. See [Unity's Web build documentation](https://docs.unity3d.com/6000.0/Documentation/Manual/webgl-building.html).

## Cherry Bonus

Three cherries on a paid center line pay **6x** and unlock **three free spins**. The original bet stays locked. Press FREE SPIN or Space for each turn. Free turns pay the usual awards and cannot extend the round. [See the worked example and test demonstration](Documentation/CHERRY_BONUS.md).

## Controls and rules

- **SPIN** or **Space**: start one spin. Click inside the game before using the keyboard.
- **- / +**: select a bet of 10, 25, 50 or 100 credits.
- **SOUND ON / OFF**: toggle effects. Browser audio starts after a user interaction.
- **NEW SESSION**: confirm a reset to 1,000 practice credits. Cancel preserves the session.
- **Escape**: dismiss the reset dialog.
- **FULLSCREEN**: enlarge the game using the browser player control.

Only the middle horizontal line pays. Neighbor symbols are decorative. A paid spin deducts its bet immediately and adds any payout after all reels stop. Payouts include the gross return; net change is payout minus bet. With insufficient credits, lower the bet or start a new session. Balance and counters last for the current page session and reset on reload.

| Three matching center symbols | Gross payout |
| --- | ---: |
| Sevens | 25 x bet |
| Cherries | 6 x bet |
| Bells | 10 x bet |
| Bars | 15 x bet |

Every symbol has an independent 1/4 chance on each reel. There are 64 equally likely outcomes and 4 winning combinations: a **6.25% win probability**. The default paytable's mathematical return is `(25 + 6 + 10 + 15) / 64 = 87.5%`. Including all free spins, the expected gross return is **91.60%**. This is a long-run model, not a promise for any session. There are no forced wins, adaptive odds, wild substitutions, or forced near misses. These are practice credits with no monetary value.

## Open and edit in Unity

1. In Unity Hub, choose **Add > Add project from disk**, then select this folder (the one containing `Assets`, `Packages`, and `ProjectSettings`).
2. Open with **Unity 6000.7.0f1**, with **WebGL Build Support** installed.
3. Open `Assets/Scenes/MainGame.unity` and press Play.
4. Select `Game Systems` to inspect the game manager and audio references.
5. Edit `Assets/Settings/ClassicSlot.asset` for starting credits, bets, payout multipliers and reel durations.
6. Edit the UI in `Assets/Prefabs/UI/GameUI.prefab`; the reusable reel is `Assets/Prefabs/Reels/Reel.prefab`.

The scene and prefab references are already wired. No manual script attachment is necessary. `Jackpot > Recreate Scene and Prefabs` is a development convenience that **overwrites the generated scene and prefabs**; do not use it after hand-editing them unless you intend to regenerate the layout.

## Build and test

- **Build:** `Jackpot > Build WebGL` in Unity. Output: `Build/WebGL`.
- **Manual build:** File > Build Profiles > Web; switch platform, include `MainGame`, then build into `Build/WebGL`.
- **Tests:** Window > General > Test Runner; run both EditMode and PlayMode.
- **Command line:** close the project in Unity, then run `Tools/Build-WebGL.ps1` or `Tools/Test-Project.ps1` in PowerShell. Both accept `-UnityPath` for another installation location.

See [test evidence](Documentation/TESTING.md) and [requirements checklist](Documentation/REQUIREMENTS.md).

## Project organization

```text
Assets/
  Art/Supplied/          Original assignment PNGs
  Audio/                Original synthesized WAV effects
  Editor/               Scene authoring and WebGL build tools
  Plugins/WebGL/        Browser live-status accessibility bridge
  Prefabs/Reels/         Reusable masked reel with five pooled symbols
  Prefabs/UI/            Editable game UI and reset dialog
  Scenes/               MainGame scene
  Scripts/
    Core/               Pure C# RNG, paytable, wallet and spin transaction
    Gameplay/           ScriptableObject config and game orchestration
    Reels/              Animation and final symbol alignment
    UI/                 View updates and browser status announcements
    Audio/              Effect playback and mute
  Settings/             ClassicSlot configuration asset
  Tests/EditMode/       Domain rules and statistical sanity check
  Tests/PlayMode/       Real scene, controls, every win and reel alignment
  WebGLTemplates/       Branded responsive browser shell
Build/WebGL/            Playable Unity output, intentionally tracked
Documentation/          Design, test evidence, submission and interview notes
Packages/               Dependency manifest and lock file
ProjectSettings/        Complete Unity project configuration
Tools/                  Local server, build and test scripts
```

## Implementation approach

The core rules are plain C# without Unity dependencies. `SlotSession` owns a spin transaction: resolve three independent results, reserve the bet or consume a free turn once, then settle once. It blocks concurrent spins and duplicate payouts. `IRandomSource` allows fixed outcomes in tests without putting a cheat/debug result selector into the release game.

`SlotMachineManager` coordinates input and presentation. Each `ReelController` animates five pooled images under a mask, using quintic easing and staggered stop times. The final position is explicitly snapped to exact coordinates. The result is determined before animation, so animation frame rate cannot influence winnings. `SlotView` displays state; `SlotAudio` handles sound; `SlotConfiguration` stores Inspector-editable tuning.

The RNG is a session-scoped `System.Random` used only for game outcomes. It is suitable for a simulated assignment, not cryptographically secure or certified for real-money gambling. Decorative animation does not consume its stream. The uniform distribution is explicit and the payout math is documented.

The UI retains the supplied pixel-art cabinet and symbols, with a restrained purple/gold frame, persistent paytable, readable credit/bet/win values, clear disabled states and reset confirmation. Unity's built-in font avoids a separately licensed font dependency. No additional packages beyond Unity UI and testing are needed.

## Bonus features and presentation

- Cherry Bonus with three illuminated turn indicators and a locked bet.

- A distinct sevens jackpot celebration and sound.
- Original synthesized spin, reel-stop, button, win and jackpot effects; mute control.
- Keyboard spin and Escape-to-cancel.
- Session spin/win counters and exact last-win amount.
- Responsive WebGL shell, loading progress, error message and fullscreen.
- Browser live text announces result, balance and bet for improved accessibility. This supplements the canvas; full screen-reader navigation of Unity controls is not implemented.

## Submission and attribution

See [SUBMISSION.md](Documentation/SUBMISSION.md) for public GitHub upload steps that preserve the existing history, and [INTERVIEW_GUIDE.md](Documentation/INTERVIEW_GUIDE.md) to understand and demonstrate the implementation.

Artwork and the reference GIF were supplied with the assignment; see [ASSET_CREDITS.md](Documentation/ASSET_CREDITS.md). The original artwork is not relicensed by this project. No real-money, account, payment, analytics or network gameplay system is included.
