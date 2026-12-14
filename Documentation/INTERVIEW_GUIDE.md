# Understand and demonstrate the project

Use this as a study guide. Explain the actual code in your own words, and be honest about assistance used.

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

**How are outcomes selected?** Three calls to one session-scoped System.Random wrapper, each with an exclusive upper bound of four. Each symbol has 1/4 probability. The animation never changes the result.

**How do payouts work?** PayoutTable checks equality of all three symbols. The winning multiplier times the selected bet is gross payout. SlotSession charges at begin and credits at settlement.

**Why not put everything in a GameManager?** The manager coordinates; core rules can be tested without Unity. View, reel and audio components have separate responsibilities.

**How do you prevent duplicate charges/payouts?** SlotSession stores a pending result. A second begin is rejected while pending. Settle clears it and a second settle throws. Buttons are also disabled for clear feedback.

**How is animation smooth?** Five reused Images per reel under RectMask2D; quintic easing moves between cell positions and staggered durations stop reels one after another. Final positions are set exactly.

**How do you test rare jackpots?** Inject a fixed RNG into the domain session in PlayMode tests. The release game has no force-win control. All four symbol wins are tested through real scene animation.

**What does fairness mean here?** Independent uniform outcomes, explicit payouts and no adaptive odds. It does not mean every player profits. The default expected return is 87.5% per turn and 91.60% per paid stake including free turns. The win probability is 4/64.

**Why System.Random?** Adequate for a non-monetary simulation, easy to seed in tests. Real-money gambling would require a very different audited server-side system and cryptographic randomness.

**What would you improve with more time?** Dedicated portrait layout, richer particle effects, full accessible controls, localization, optional save system with versioning, and compressed hosting after configuring the server.

## Code reading order

1. SymbolId and SpinResult.
2. PayoutTable and CreditWallet.
3. SlotSession, then SlotRulesTests.
4. SlotMachineManager, ReelController, SlotView and SlotAudio.
5. SlotSceneTests.
6. ProjectBuilder for how the editable scene and prefabs were authored.
