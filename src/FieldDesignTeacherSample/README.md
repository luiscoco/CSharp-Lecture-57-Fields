# Project Title

Water Tank Invariant Demo

## Teaching Goal

Teach the idea of a class invariant: the amount of water in the tank must always stay between `0` and the tank's capacity.

## Full Program.cs

See [Program.cs](/c:/Learn%20C%23/Practice%20Prompts/Lecture%2057%20Fields/src/FieldDesignTeacherSample/Program.cs).

## Expected Console Output

```text
Water Tank Invariant Demo
-------------------------
Teaching concept: class invariants with private fields

Initial state:
Capacity: 200 liters
Current Water: 80 liters

Filling 40 liters...
Capacity: 200 liters
Current Water: 120 liters

Using 50 liters...
Capacity: 200 liters
Current Water: 70 liters

Trying to overfill the tank...
The tank cannot hold more than its capacity.

Trying to use too much water...
You cannot use more water than the tank currently has.

Final state:
Capacity: 200 liters
Current Water: 70 liters
```

## Teaching Notes

1. The private fields store the tank state, but methods protect that state.
2. The invariant is simple to explain: water can never be negative and can never exceed capacity.
3. Validation happens before the fields change, so the object stays valid even after failed operations.
