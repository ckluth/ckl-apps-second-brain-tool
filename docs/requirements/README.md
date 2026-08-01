# Requirements — CKL.Apps.SecondBrainTool

Requirements for the second-brain command dispatcher. IDs are stable and never
reused; a changed requirement is edited in place.
Provenance: [ckl-builder ADR-0033](https://github.com/ckluth/ckl-builder/blob/main/docs/decisions/0033-ckl-apps-second-brain-tool.md).

### R-01: Fixed three-argument invocation contract
The tool must always be invoked with exactly three positional arguments, in
this fixed order: `source-file-path`, `currentLine`, `selectedText` — no
fourth argument, no named/optional arguments.

### R-02: Interactive numbered-menu command dispatch
On launch, the tool must print a numbered menu of available commands and
dispatch a single digit keypress to the matching command.

### R-03: Cancel with no side effect
Pressing ESC in the menu must cancel immediately — no command must run, and
nothing must change.

### R-04: Non-interactive fallback
When standard input is redirected, the tool must read a single character
instead of an intercepted key press, so the dispatcher remains
testable/scriptable non-interactively.

### R-05: Result-pattern outcome reporting
Every command must report its outcome via `Result`/`Result<TValue>` from
`CKL.Libs.ResultPattern`, never by throwing across the command boundary.

### R-06: `echo` command
The tool must provide an `echo` command that prints `source-file-path`,
`currentLine`, and `selectedText` to the console and returns
`Result.Success`.
