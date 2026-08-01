# CKL.Apps.SecondBrainTool

A console command dispatcher for personal second-brain tooling: always invoked
with three fixed positional arguments (`source-file-path`, `currentLine`,
`selectedText`), it prints a numbered menu of available commands and dispatches
a single keypress to one — reporting outcome via
[`CKL.Libs.ResultPattern`](https://github.com/ckluth/ckl-libs-result-pattern)
(consumed from the local NuGet folder feed) instead of throwing.

It replaces `mark-flow-ckl`'s script-based dispatcher: the entry-point/menu
*shape* is prior art, but none of its commands are carried over. v1 ships a
single stub command, `echo`, that prints the three received arguments.

See [`ckl-builder`](https://github.com/ckluth/ckl-builder) for the ecosystem's
repo-family conventions and the decision-trail this repo follows.

## Run

```
dotnet run --project CKL.Apps.SecondBrainTool -- <source-file-path> <currentLine> <selectedText>
```

## Verify locally

```
.local-build\run-build-and-test.cmd
```

The `.local-build` gate (build → test, Release) is the authoritative
"proven-locally" check; only green states get pushed. Unlike a
`ckl-libs-<name>` repo, an app has **no** packaging step.

---

*CKL.Apps.SecondBrainTool — © 2026 ckluth — MIT License*
