# FieldDesignChallenge

## Short Exercise Statement

Build a clean `Wallet` class using private fields. The wallet should store an owner name and a balance, validate all input, and never allow invalid state.

## Starting Skeleton Code

Open [Program.cs](/c:/Learn%20C%23/Practice%20Prompts/Lecture%2057%20Fields/src/FieldDesignChallenge/Program.cs) and complete the `Wallet` class.

## TODO List For Students

1. Validate the owner name in the constructor.
2. Validate the starting balance in the constructor.
3. Decide which field should be `readonly` and which one should stay changeable.
4. Implement `AddMoney(decimal amount)` so only valid amounts are accepted.
5. Implement `SpendMoney(decimal amount)` so the balance never becomes negative.
6. Add a few test calls in `Main` after you finish the class.

## Hints Only

- A wallet owner usually does not change every time the balance changes.
- A balance changes over time, so think carefully before marking it as `readonly`.
- `string.IsNullOrWhiteSpace(...)` is useful for name validation.
- Reject amounts that are less than or equal to `0`.
- Before spending money, compare the amount with the current balance.
