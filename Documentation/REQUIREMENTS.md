# Assignment acceptance checklist

Source: supplied Unity Slot Game Assignment PDF (five pages), reviewed 14 December 2026.

## Required
- [ ] Playable Unity slot machine using supplied artwork.
- [ ] Win only when all three evaluated slots match.
- [ ] Smooth reel animation and exact symbol alignment.
- [ ] Independent, uniform RNG outcomes; presentation cannot alter results.
- [ ] Clear payout table and simulated credits.
- [ ] Meaningful OOP classes, comments for non-obvious logic.
- [ ] Separate art, audio, scripts, prefabs, scenes, settings and tests.
- [ ] Full Unity source project with .meta files and package lock.
- [ ] Actual Unity WebGL build at Build/WebGL.
- [ ] README: overview, WebGL launch steps, bonus features and approach.
- [ ] Meaningful commits made at implementation milestones.
- [ ] Public GitHub repository with source and build pushed.

## Chosen interpretation / scope
The three center symbols form one payline. Neighbor symbols are decorative.
Four equally likely symbols; no wildcards, hidden weighting or forced near misses.
Credits are simulated, with no purchase or withdrawal.
Optional polish: jackpot celebration for three sevens, synthesized audio with mute,
keyboard spin, transparent paytable, session counters, reset confirmation.
The reference GIF guides the supplied cabinet presentation, not additional requirements.

## Delivery gate
Record actual test and browser results in TESTING.md. Do not mark publication complete
until the public repository is reachable and the committed build is present.
