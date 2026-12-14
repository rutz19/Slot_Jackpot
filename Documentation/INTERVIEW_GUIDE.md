# Understand and demonstrate the project

Use this as a study guide. Explain the actual code in your own words, and be honest about assistance used.

In Unity Play mode, open **Jackpot > Demo Controls**. Every scenario starts a fresh session. Choose a jackpot, bells, bars, a pair, low credits, the last bet or the Cherry round. Use **Play next free spin** three times for a loss, bells and cherries. Select **Return to normal play** to reset. Scripted demonstrations are excluded from WebGL.

## A two-minute demo

1. Show the center payline and payout table; explain that only three matching middle symbols win.
2. Change bet, spin, and try pressing again while reels move. Explain the UI lock plus the domain guard.
3. Point out independent reel stop times, exact alignment and the sound toggle.
4. Open NEW SESSION, cancel it, then confirm a reset.
5. In Unity, show Game Systems, ClassicSlot.asset, the reel prefab and organized folders.
6. Open Test Runner and show the EditMode and PlayMode test results.
7. Show the actual Build/WebGL output and meaningful Git history.

## Questions to prepare for

**How does the bonus work?** [Follow this example](CHERRY_BONUS.md). A paid triple cherry adds three turns at the triggering bet. Free turns can pay but cannot retrigger.

**How are outcomes selected?** Each spin has a **12.5% match chance**. Three independent symbol draws are followed by one draw from 15 tickets. Fourteen tickets keep the original symbols. One makes all three equal to the left symbol. Each reel still shows each symbol 25% of the time, but the reels are correlated. Each triple occurs with probability 1/32. Successive spins use the same fixed rule regardless of prior wins or losses. The base expected return is 27/32 (84.375%). Including all free turns gives (27/32) × (1 + 3/32) = **92.29%** of paid stakes on average. Results vary by session.

**How do payouts work?** PayoutTable checks equality of all three symbols. The winning multiplier times the selected bet is gross payout. SlotSession charges at begin and credits at settlement.

**Why not put everything in a GameManager?** The manager coordinates; core rules can be tested without Unity. View, reel and audio components have separate responsibilities.

**How do you prevent duplicate charges/payouts?** SlotSession stores a pending result. A second begin is rejected while pending. Settle clears it and a second settle throws. Buttons are also disabled for clear feedback.

**How is animation smooth?** Five reused Images per reel under RectMask2D; quintic easing moves between cell positions and staggered durations stop reels one after another. Final positions are set exactly.

**How do you test rare jackpots?** Inject a fixed RNG into the domain session in PlayMode tests. The release game has no force-win control. All four symbol wins are tested through real scene animation.

**What does fairness mean here?** The weighting is documented and fixed. Previous results do not change the next draw.

**Why System.Random?** Adequate for a non-monetary simulation, easy to seed in tests. Real-money gambling would require a very different audited server-side system and cryptographic randomness.

**What would you improve with more time?** Dedicated portrait layout, richer particle effects, full accessible controls, localization, optional save system with versioning, and compressed hosting after configuring the server.

## Code reading order

1. SymbolId and SpinResult.
2. PayoutTable and CreditWallet.
3. SlotSession, then SlotRulesTests.
4. SlotMachineManager, ReelController, SlotView and SlotAudio.
5. SlotSceneTests.
6. ProjectBuilder for how the editable scene and prefabs were authored.
