# Verification record

Environment: Windows, Unity 6000.7.0f1, WebGL Build Support. Date: 14 December 2026.

## Automated tests

**11 EditMode tests passed, 0 failed. 3 PlayMode tests passed, 0 failed.**
The portable per-test results are in `automated-test-results.json`.

EditMode coverage:
- Exhaustive evaluation of all 64 center-line combinations, exactly four wins.
- Each symbol's payout scales with the bet.
- Exact-balance spend, insufficient funds, invalid amounts and invalid symbols.
- Double-spin and double-settlement protection; a loss can reach zero credits.
- Reproducible seeded RNG and valid symbol range.
- One million deterministic samples fall within a 1.2% relative tolerance of uniform counts. This is a regression sanity check, not a proof or certification of randomness.

PlayMode coverage (actual MainGame scene):
- Scene initialization and default credits/bet.
- Reset confirmation, cancel and confirm behavior.
- All four winning outcomes through complete reel animation.
- Disabled controls and domain guards during animation.
- Exact center alignment and displayed result after settling.
- Bet bounds; mute label and the AudioSource mute state.
- Lever rotates while its pivot position and scale remain constant, then returns to rest.

## Build and browser

Final browser verification is recorded below after the last build completes.

## Fixes found during verification

- Initial browser layout exceeded a short viewport: the HTML shell now fits both available width and height.
- Result text overlapped the supplied cabinet's pale lower panel: a dark result panel improves contrast.
- Regenerating an existing nested UI prefab remapped one reel reference. The scene builder now reacquires and sorts the live reel components after saving, and verifies the count before wiring the manager. The regenerated scene passes all PlayMode tests.
- Lever scaling looked like squeezing. Replaced with rotation around the supplied lever foot; automated tests enforce a fixed pivot and unchanged scale.
- Updated test object lookup APIs to avoid Unity 6.7 deprecation warnings.

## Limits

Automated scene tests run with a headless graphics device. Visual inspection is separate, using the compiled browser build. Clip files and mute state are tested; subjective loudness and speaker output should also be checked on the evaluator's machine. Mobile portrait and other browser engines require additional device testing.
