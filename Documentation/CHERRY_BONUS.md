# Cherry Bonus

The assignment allows a classic slot bonus. Cherry Arcade uses the supplied cherry symbol and keeps the same three-of-a-kind rule for all four symbols.

## What the player sees

Three cherries on the middle line of a paid spin pay **4 times the bet** and light up three free spins. Press **FREE SPIN** or Space for each turn. The bet stays at the original value. Each free spin uses the normal paytable and costs zero credits. Three cherries during a free spin still pay 4 times the bet. They do not award more turns. After the third turn, normal betting resumes. A confirmed new session clears any unused turns.

## Example with 1,000 credits

| Turn | Center line | Cost | Payout | Balance | Free turns left |
|---|---|---:|---:|---:|---:|
| Paid at 10 | Three cherries | 10 | 40 | 1,030 | 3 |
| Free 1 | Mixed | 0 | 0 | 1,030 | 2 |
| Free 2 | Three bells | 0 | 50 | 1,080 | 1 |
| Free 3 | Three cherries | 0 | 40 | 1,120 | 0 |

These are illustrative outcomes. The next paid spin costs the selected bet again.

## How to explain the code

- [SlotSession](../Assets/Scripts/Core/SlotSession.cs) records the triggering bet and whether a pending spin is free. It rejects a different bet during the round. It consumes a turn only after validating the result. Settlement awards free spins only for a paid cherry triple.
- [SlotMachineManager](../Assets/Scripts/Gameplay/SlotMachineManager.cs) waits for the reels to stop before revealing the award. It prevents changing the bet while turns remain.
- [SlotView](../Assets/Scripts/UI/SlotView.cs) shows the counter, lights and button state. The counter drops when a free turn starts.
- [PayoutTable](../Assets/Scripts/Core/PayoutTable.cs) calculates the same gross payout on every turn. The random draw is independent of the bonus state.

## Demonstrate the bonus reliably

In Unity, open **Window > General > Test Runner**. Select **PlayMode** and run **AllSymbolsLandExactlyAndPayWithLockedControls**. Watch the Game view. The second test outcome is three cherries. The test runs one free spin, verifies the credits and remaining turns, and resets. In **EditMode**, run **CherryRoundLocksStakeAndEndsAfterThreeFreeWins** for the full cycle. In Unity Play mode, open **Jackpot > Demo Controls**. Every scenario starts a fresh session. Choose a jackpot, bells, bars, a pair, low credits, the last bet or the Cherry round. Use **Play next free spin** three times for a loss, bells and cherries. Select **Return to normal play** to reset. Scripted demonstrations are excluded from WebGL.

## Odds

Each spin has a **12.5% match chance**. Three independent symbol draws are followed by one draw from 15 tickets. Fourteen tickets keep the original symbols. One makes all three equal to the left symbol. Each reel still shows each symbol 25% of the time, but the reels are correlated. Each triple occurs with probability 1/32. Successive spins use the same fixed rule regardless of prior wins or losses. The base expected return is 27/32 (84.375%). Including all free turns gives (27/32) × (1 + 3/32) = **92.29%** of paid stakes on average. Results vary by session.
