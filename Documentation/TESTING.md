# Verification record

Environment: Windows, Unity 6000.7.0f1, WebGL Build Support. Date: 14 December 2026.

## Automated tests

**14 EditMode tests passed, 0 failed. 5 PlayMode tests passed, 0 failed.**
The portable per-test results are in `automated-test-results.json`.

EditMode coverage

- Three free turns after a paid cherry triple, no retrigger, original bet locked and paid deductions restored after the last turn.
- A cherry pair gives no award.
- All 960 raw lines and tickets yield 120 wins and exactly 30 wins per symbol.
- Exhaustive evaluation of all 64 center-line combinations, exactly four wins.
- Each symbol's payout scales with the bet.
- Exact-balance spend, insufficient funds, invalid amounts and invalid symbols.
- Double-spin and double-settlement protection; a loss can reach zero credits.
- Reproducible seeded RNG and valid symbol range.
- One million deterministic samples fall within a 1.2% relative tolerance of uniform counts. This is a regression sanity check, not a proof or certification of randomness.

PlayMode coverage (actual MainGame scene):
- Seven editor scenarios including the full 1,030 / 1,030 / 1,080 / 1,120 bonus sequence, low funds and recovery.
- Scene initialization and default credits/bet.
- Reset confirmation, cancel and confirm behavior.
- All four winning outcomes through complete reel animation.
- Disabled controls and domain guards during animation.
- Exact center alignment and displayed result after settling.
- A cherry win switches the button to FREE SPIN. A free winning spin credits the payout without a deduction. Reset clears the remaining turns.
- Bet bounds; mute label and the AudioSource mute state.
- Lever rotates while its pivot position and scale remain constant, then returns to rest.

## Build and browser

The rebuilt player displayed 12x, 4x, 5x and 6x payouts. A 10-credit keyboard spin settled at 990 with no browser console errors. Earlier browser checks follow. The browser loaded Cherry Arcade over local HTTP. Increasing the bet to 25 and clicking Spin reduced the balance from 1,000 to 975. A loss left 975 credits. The moving lever, bonus panel, payout table, sound toggle and reset dialog were visible. Confirming reset restored 1,000 credits and the 10-credit bet. Space started a spin and reduced credits to 990. No browser console errors appeared during these checks. The cherry award was exercised in Unity PlayMode using controlled outcomes.

## Fixes found during verification

- Initial browser layout exceeded a short viewport: the HTML shell now fits both available width and height.
- Result text overlapped the supplied cabinet's pale lower panel: a dark result panel improves contrast.
- Regenerating an existing nested UI prefab remapped one reel reference. The scene builder now reacquires and sorts the live reel components after saving, and verifies the count before wiring the manager. The regenerated scene passes all PlayMode tests.
- Lever scaling looked like squeezing. Replaced with rotation around the supplied lever foot; automated tests enforce a fixed pivot and unchanged scale.
- Updated test object lookup APIs to avoid Unity 6.7 deprecation warnings.

## Limits

Automated scene tests run with a headless graphics device. Visual inspection is separate, using the compiled browser build. Clip files and mute state are tested; subjective loudness and speaker output should also be checked on the evaluator's machine. Mobile portrait and other browser engines require additional device testing.
