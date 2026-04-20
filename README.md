# Lecture 57 - Fields

This workspace contains beginner-friendly `.NET 10` console samples for the "Fields (Clean Object Design)" practice prompts.

## Structure

- `src/FieldDesignDemo1` through `src/FieldDesignDemo10`
  Runnable sample projects for the direct coding prompts.
- `src/FieldDesignChallenge`
  A challenge starter for Prompt 11 with a skeleton `Program.cs` and a local guide.
- `src/FieldDesignTeacherSample`
  A reusable teacher-style sample for Prompt 12, focused on invariants in a `WaterTank` domain.

## Run A Sample

```powershell
$env:DOTNET_CLI_HOME = (Join-Path (Get-Location) '.dotnet-home')
dotnet run --project src/FieldDesignDemo1
dotnet run --project src/FieldDesignDemo7
dotnet run --project src/FieldDesignTeacherSample
```

## Prompt Index

1. `src/FieldDesignDemo1` - Basic private fields vs public fields
2. `src/FieldDesignDemo2` - Fields store state, methods protect state
3. `src/FieldDesignDemo3` - Constructor validation with fields
4. `src/FieldDesignDemo4` - Readonly fields for fixed identity
5. `src/FieldDesignDemo5` - Backing field with validation
6. `src/FieldDesignDemo6` - Refactor a bad design into a clean design
7. `src/FieldDesignDemo7` - Fields plus invariants
8. `src/FieldDesignDemo8` - Encapsulation through behavior, not direct mutation
9. `src/FieldDesignDemo9` - Mini domain example with clean object state
10. `src/FieldDesignDemo10` - Compare field design choices in one exercise
11. `src/FieldDesignChallenge` - Exercise starter with TODOs and hints only
12. `src/FieldDesignTeacherSample` - Teacher-format sample focused on invariants
