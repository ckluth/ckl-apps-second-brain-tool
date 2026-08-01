# Requirements — CKL.Apps.SecondBrainTool

Requirements for the second-brain command dispatcher. IDs are stable and never
reused; a changed requirement is edited in place.
Provenance: [ckl-builder ADR-0033](https://github.com/ckluth/ckl-builder/blob/main/docs/decisions/0033-ckl-apps-second-brain-tool.md),
[ckl-builder ADR-0034](https://github.com/ckluth/ckl-builder/blob/main/docs/decisions/0034-second-brain-buckets.md).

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

### R-06: `echo` command (retired)
Retired 2026-08-01 — the `echo` stub command was removed per
[ckl-builder ADR-0034](https://github.com/ckluth/ckl-builder/blob/main/docs/decisions/0034-second-brain-buckets.md);
its first real replacement command is `create-new-bucket`.

### R-07: Root-folder validation
Before any command runs, the tool must reject `source-file-path` with an
error when it does not resolve inside an ancestor folder literally named
`root`.

### R-08: Templates-folder validation
Before any command runs, the tool must reject with an error when a sibling
`templates` folder does not exist next to `root`.

### R-09: Bucket concept
Every subfolder under `root` is a bucket; buckets may nest to any depth;
every bucket must contain an `index.md`.

### R-10: `create-new-bucket` target resolution
`create-new-bucket` must create the new bucket as a subfolder of `root` when
`source-file-path` resolves directly inside `root`; otherwise it must create
it as a sub-bucket of the bucket `source-file-path` already lives in.

### R-11: `create-new-bucket` interactive naming
`create-new-bucket` must prompt interactively for the new bucket's folder
name, pre-filled with a default `new-bucket-NN` name using the next free
number when that default is already taken by a sibling bucket. Cancelling
(Escape) must be a no-op success, creating nothing.

### R-12: `create-new-bucket` index.md creation from template
`create-new-bucket` must create the new bucket's `index.md` by copying
`templates\index.template.md`, replacing the current date (`<YYYY-MM-DD>`)
and the bucket name (`<bucket-name>`) placeholders in its content.
