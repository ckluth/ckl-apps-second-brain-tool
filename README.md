# CKL.Apps.SecondBrainTool

A console command dispatcher for personal second-brain tooling: always invoked
with three fixed positional arguments (`source-file-path`, `currentLine`,
`selectedText`), it prints a numbered menu of available commands and dispatches
a single keypress to one.

See [`architecture.md`](architecture.md) for the concept-ideas, folder/
namespace structure, and coding/testing conventions this repo follows, and
[`ckl-builder`](https://github.com/ckluth/ckl-builder) for the ecosystem's
repo-family conventions and the decision-trail this repo follows.

## Run

```
dotnet run --project CKL.Apps.SecondBrainTool -- <source-file-path> <currentLine> <selectedText>
```

## Verify locally

```
.local-build\run-build-and-test.cmd
```

---

*CKL.Apps.SecondBrainTool — © 2026 ckluth — MIT License*
