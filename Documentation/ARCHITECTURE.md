# Architecture and design decisions

## Responsibilities

| Component | Responsibility | Does not own |
| --- | --- | --- |
| `SlotConfiguration` | Inspector data and validation | Session balance |
| `SystemRandomSource` | One independent PRNG stream per session | Animation |
| `PayoutTable` | Match rule and gross payout | UI or random selection |
| `CreditWallet` | Validated spend/credit arithmetic | Reel state |
| `SlotSession` | Atomic begin/settle transaction, counters | Unity dependencies |
| `SlotMachineManager` | Input, coroutine coordination, rendering calls | Payout math |
| `ReelController` | Pooled images, masking, easing, exact landing | Choosing the winning result |
| `SlotView` | Labels, buttons, dialog and paytable | Business rules |
| `SlotAudio` | Effects, volume source and mute | Spin state |

## Flow

`Input -> SlotMachineManager -> SlotSession.TryBeginSpin -> ReelController.SpinTo -> SlotSession.SettleSpin -> SlotView + SlotAudio`

A rejected spin has no side effects. An accepted spin reserves the stake or consumes a [free turn](CHERRY_BONUS.md) and stores an immutable result. Every reel receives one symbol from that result. Input is disabled during the animation, and the domain model independently rejects a second begin. Settlement grants three free turns for a paid cherry triple, credits the result once and clears the pending transaction.

## Why these choices

- **Plain C# domain:** fast, exhaustive rules testing without building a scene.
- **Dependency injection for RNG:** seeded and fixed tests without rigging production outcomes.
- **ScriptableObject tuning:** editable data shared by paytable and gameplay. Bet values must be positive and strictly increasing.
- **Composition over inheritance:** small components with one responsibility; no global singleton or static mutable session.
- **Five pooled cells per reel:** bounded work per frame, no Instantiate/Destroy in animation. A small temporary cosmetic strip is allocated once per spin, not per frame.
- **Quintic easing:** continuous acceleration and deceleration, zero endpoint velocity. Reels finish in 2.1, 2.45 and 2.8 seconds by default.
- **Fixed lever pivot:** the handle rotates around the supplied artwork's foot and returns to rest; its scale and base position never change.
- **Exact final layout:** avoids drift after repeated spins.
- **Uncompressed WebGL:** larger transfer, simpler hosting. Can enable Brotli for a host configured to send correct headers later.
- **Session-only balance:** avoids local save tampering and stale saves in a small demo. Reload starts a fresh session.

## Deliberate limits

Desktop browser is the primary target. The player scales on smaller screens, but portrait mobile needs a dedicated control layout for best readability. The live browser status helps accessibility; the canvas is not a complete accessible UI. The RNG is not suitable for regulated gambling. No backend, purchase, persistence or multiplayer is needed by the brief.

## Safe customization

Adjust payout multipliers in ClassicSlot.asset and update README probability math if values change. Keep the four sprite entries in Seven/Cherry/Bell/Bar order. Change reel timings in the same asset. UI text uses a fixed design size, so long translations need layout adjustments. Rebuilding the scene overwrites hand edits; normal iteration should use the committed scene/prefabs.
