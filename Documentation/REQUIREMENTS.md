# Assignment acceptance checklist

Source: supplied Unity Slot Game Assignment PDF (five pages), reviewed 14 December 2026.

## Required
- [x] Playable Unity slot machine using supplied artwork.
- [x] Win only when all three evaluated slots match.
- [x] Smooth reel animation and exact symbol alignment.
- [x] Fixed weighted RNG with independent turns. Animation cannot alter results.
- [x] Clear payout table and simulated credits.
- [x] Meaningful OOP classes, comments for non-obvious logic.
- [x] Separate art, audio, scripts, prefabs, scenes, settings and tests.
- [x] Full Unity source project with .meta files and package lock.
- [x] Actual Unity WebGL build at Build/WebGL.
- [x] README: overview, WebGL launch steps, bonus features and approach.
- [x] Meaningful commits made at implementation milestones.
- [ ] Public GitHub repository with source and build pushed.

## Chosen interpretation / scope
The three center symbols form one payline. Neighbor symbols are decorative.
Four equally likely symbols; no wildcards, hidden weighting or forced near misses.
Credits are simulated, with no purchase or withdrawal.
The [Cherry Bonus](CHERRY_BONUS.md) gives three free turns at the original bet.
Other features include jackpot celebration for three sevens, synthesized audio with mute,
keyboard spin, transparent paytable, session counters, reset confirmation.
The reference GIF guides the supplied cabinet presentation, not additional requirements.

## Delivery gate
Record actual test and browser results in TESTING.md. Do not mark publication complete
until the public repository is reachable and the committed build is present.
