# Cherry Bonus

The assignment allows a classic slot bonus. Cherry Arcade uses the supplied cherry symbol and keeps the same three-of-a-kind rule for all four symbols.

## What the player sees

Three cherries on the middle line of a paid spin pay **6 times the bet** and light up three free spins. Press **FREE SPIN** or Space for each turn. The bet stays at the original value. Each free spin uses the normal paytable and costs zero credits. Three cherries during a free spin still pay 6 times the bet. They do not award more turns. After the third turn, normal betting resumes. A confirmed new session clears any unused turns.

## Example with 1,000 credits

| Turn | Center line | Cost | Payout | Balance | Free turns left |
|---|---|---:|---:|---:|---:|
| Paid at 10 | Three cherries | 10 | 60 | 1,050 | 3 |
| Free 1 | Mixed | 0 | 0 | 1,050 | 2 |
| Free 2 | Three bells | 0 | 100 | 1,150 | 1 |
| Free 3 | Three cherries | 0 | 60 | 1,210 | 0 |

These are illustrative outcomes. The next paid spin costs the selected bet again.

## How to explain the code

- [SlotSession](../Assets/Scripts/Core/SlotSession.cs) records the triggering bet and whether a pending spin is free. It rejects a different bet during the round. It consumes a turn only after validating the result. Settlement awards free spins only for a paid cherry triple.
- [SlotMachineManager](../Assets/Scripts/Gameplay/SlotMachineManager.cs) waits for the reels to stop before revealing the award. It prevents changing the bet while turns remain.
- [SlotView](../Assets/Scripts/UI/SlotView.cs) shows the counter, lights and button state. The counter drops when a free turn starts.
- [PayoutTable](../Assets/Scripts/Core/PayoutTable.cs) calculates the same gross payout on every turn. The random draw is independent of the bonus state.

## Demonstrate the bonus reliably

In Unity, open **Window > General > Test Runner**. Select **PlayMode** and run **AllSymbolsLandExactlyAndPayWithLockedControls**. Watch the Game view. The second test outcome is three cherries. The test runs one free spin, verifies the credits and remaining turns, and resets. In **EditMode**, run **CherryRoundLocksStakeAndEndsAfterThreeFreeWins** for the full cycle. Only tests supply fixed results.

## Odds

Each reel has four equally likely outcomes. Exactly one of the 64 combinations triggers the bonus on a paid spin, a probability of 1.5625%. A match of any kind occurs on 4 of 64 turns. The expected gross payout per turn is 56/64 of the bet. Playing every awarded turn adds three turns per 64 paid spins on average. This gives (56/64) x (1 + 3/64) = 91.6015625% expected gross return per credit spent. Individual sessions vary.
