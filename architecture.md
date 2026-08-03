# Architecture — CKL.Apps.SecondBrainTool

This file is the single reference an agent (or human) needs to add a new
command to this tool **without first re-scanning the repo**. It covers the
concept-ideas the tool is built on, the actual folder/namespace structure,
the reusable-vs-command-specific boundary (and the step-by-step recipe for
adding a command), and the coding/testing principles the whole codebase
follows.

Provenance:
[ckl-builder ADR-0033](https://github.com/ckluth/ckl-builder/blob/main/docs/decisions/0033-ckl-apps-second-brain-tool.md)
(repo shape, dispatch mechanism, coding/testing principles),
[ckl-builder ADR-0034](https://github.com/ckluth/ckl-builder/blob/main/docs/decisions/0034-second-brain-buckets.md)
(root/templates/bucket environment model, `create-new-bucket`). See also
[`docs/requirements/README.md`](docs/requirements/README.md) for the
authoritative, ID-tracked requirement list.

## Concept-ideas

- **The three fixed invocation arguments.** The exe is always called with
  exactly three positional arguments, in this fixed order:
  `source-file-path`, `currentLine`, `selectedText` (empty string when not
  supplied). No fourth argument, no named/optional arguments. The caller
  (Visual Studio External Tools, a script, anything else) is irrelevant to
  the tool's own design — it only ever sees these three strings.
- **The root-folder concept.** The tool's caller (typically Visual Studio,
  opened on a folder rather than a `.sln`) has a subfolder named `root` by
  convention. `source-file-path` must resolve inside an ancestor folder
  literally named `root`; if it doesn't, that is a startup error, rejected
  before any command runs.
- **The templates concept.** A sibling `templates` folder must exist next to
  `root`. Its absence is likewise a startup error, checked before any
  command runs.
- **The bucket concept.** Every subfolder under `root` is a **bucket**;
  buckets nest to any depth; every bucket must contain an `_index.md` and a
  `_main.md`.
- **The numbered-menu dispatch mechanism.** On launch (once both startup
  validations pass), the tool prints a numbered menu of available commands.
  A single digit keypress dispatches to the matching command; ESC cancels
  immediately with no command run and no side effect. When standard input is
  redirected, a single-character read is used instead of an intercepted key
  press, so the whole flow — menu choice and any further interactive prompt
  a command makes — stays scriptable/testable non-interactively.
- **Errors as values everywhere.** Every fallible step (startup validation,
  every command) reports its outcome via `Result`/`Result<TValue>` from
  `CKL.Libs.ResultPattern`. Nothing throws across a command boundary.
- **The back-link concept.** After `create-new-bucket` creates a bucket, it
  builds a markdown link to the new bucket's `_main.md` (relative to
  `source-file-path`, walking back up to and through `root`), inserts that
  link into `source-file-path` at `currentLine`, and copies it to the
  clipboard for pasting elsewhere. Copying to the clipboard is best-effort —
  a clipboard failure is logged as a warning, not a command failure, since
  the bucket and the in-file back-link have already been created by then.

## Structure

```
CKL.Apps.SecondBrainTool/
  Program.cs              entry point: reads the 3 arguments, runs startup
                           validation, prints the menu, dispatches, reports
                           the exit code
  Environment/             reusable environment plumbing (see below)
    RootResolver.cs
    TemplatesResolver.cs
    BucketParentResolver.cs
    DefaultBucketNameGenerator.cs
    TargetFolderCollector.cs
    FolderNode.cs
    ClipboardHelper.cs
  Menu/                    reusable dispatch/console-I-O plumbing (see below)
    ConsoleKeyReader.cs
    MenuDispatcher.cs
    MenuCommand.cs
    LineEditor.cs
    StringSelector.cs
    FolderTreeSelector.cs
  Contracts/               one companion interface per public static class
                           above and per command, `static abstract` members,
                           mirrored 1:1 (see "Interfaces as contracts" below)
  Commands/                one class per real command (see below)
    CreateNewBucketCommand.cs

CKL.Apps.SecondBrainTool.Tests/   NUnit tests, one file per class under test
```

Every class under `Environment/` and `Commands/` has a matching interface
under `Contracts/` — e.g. `Environment/RootResolver.cs` implements
`Contracts/IRootResolver.cs`. `Menu/` classes (aside from the plain-data
`MenuCommand` record) are plain `static class`es with no `Contracts/`
counterpart — they are stateless console-I/O/dispatch helpers, not consumed
through the `static abstract`-interface pattern. `FolderNode` (under
`Environment/`) is likewise a plain-data `record` with no `Contracts/`
counterpart — it's the tree shape `TargetFolderCollector` returns and
`FolderTreeSelector` navigates, not a service with a static API of its own.
This mapping is exact and always current: when this doc and the actual
folder contents ever disagree, the folder is authoritative — fix this doc.

## Reusable vs. command-specific — and how to add a new command

**Reusable (used by every command, live under `Environment/`/`Menu/`):**

| Class | Purpose |
|---|---|
| `RootResolver` | Resolves `source-file-path` against the ancestor `root` folder; `Result<string>` failure with a plain message when it doesn't resolve inside one. |
| `TemplatesResolver` | Given the resolved `root` path, resolves the sibling `templates` folder; `Result<string>` failure when missing. |
| `BucketParentResolver` | Given `source-file-path` and the resolved `root` path, computes the *default* bucket-creation target — `root` itself, or the bucket `source-file-path` already lives in — preselected in the target-folder picker (`FolderTreeSelector`) but overridable by the user. |
| `DefaultBucketNameGenerator` | Computes a `new-bucket-NN`-style default name, skipping numbers already taken by a sibling folder. |
| `TargetFolderCollector` | Recursively builds a `FolderNode` tree of every folder under `root` (root itself included, `RelativePath` `"."`), each node's children sorted alphabetically — the tree `FolderTreeSelector` navigates as the target-folder picker's choices. An optional `excludeFolderNames` set (case-insensitive; `create-new-bucket` passes `.vs`/`ref`) skips a matching folder entirely — neither listed nor recursed into. A folder that can't be listed (access denied, or removed mid-scan) is treated as childless rather than failing the whole scan. |
| `ClipboardHelper` | Puts plain text on the Windows clipboard via the Win32 clipboard API (`user32`/`kernel32` P/Invoke); `Result` failure — never throws — when the clipboard can't be opened or populated. |
| `ConsoleKeyReader` | Reads the menu-selection key — an intercepted keypress interactively, or a single redirected character (with its trailing `\r`/`\n` consumed) non-interactively. |
| `MenuDispatcher` | Pure key → `MenuCommand` resolution; ESC always resolves to `null`. |
| `LineEditor` | A reusable single-line interactive prompt (default value, cursor movement, Enter confirms, Escape cancels), with a redirected-input fallback (a plain line, cancelling on a leading Escape byte). Use this for **any** future command that needs to ask the user for a short text value — don't write a bespoke prompt loop. |
| `StringSelector` | A reusable arrow-key list picker (Up/Down navigates, Enter confirms, Escape cancels), with an optional preselected entry and a redirected-input fallback (a piped line matching a 1-based index or an exact item; an empty line accepts the preselected entry). Use this for **any** future command that needs to ask the user to pick one of several known, *flat* strings — don't write a bespoke picker loop. |
| `FolderTreeSelector` | A reusable arrow-key **tree** picker over a `FolderNode` (Up/Down navigates the current level — a synthetic "." entry selects that level's own folder — Right expands into a subfolder, Left collapses back up, a letter key jumps to the next matching sibling, Enter confirms whichever entry is highlighted, Escape cancels), with an optional preselected root-relative path (every ancestor level pre-expanded), an optional `maxVisibleRows` (default 15) before the list scrolls, and a redirected-input fallback (a piped line matching a 1-based index or an exact root-relative path in depth-first order; an empty line accepts the preselected path). This is `create-new-bucket`'s target-folder picker — use it for **any** future command that needs to ask the user to pick a folder from a tree that can get deep/wide enough that a flat `StringSelector` list stops being practicable. |

**Command-specific (one class per command, under `Commands/` + its own
`Contracts/I*Command.cs`):** everything a command alone needs — its own
orchestration of the reusable pieces above, plus any logic genuinely unique
to what it does (e.g. `CreateNewBucketCommand`'s template-copy,
placeholder-replacement, and back-link-building logic has no other
consumer, so it lives entirely inside `CreateNewBucketCommand`, not under
`Environment/`). Concretely, `CreateNewBucketCommand` creates the bucket's
`_index.md` from `templates\index.template.md` and its `_main.md` from
`templates\main.template.md`, replacing the `<YYYY-MM-DD>`, `<bucket-name>`,
and `bucket-path:` placeholders in each; it then builds a back-link to the
new bucket's `_main.md`, inserts it into `source-file-path` at
`currentLine`, and copies it to the clipboard via `ClipboardHelper` (see
`CreateNewBucketCommand.CreateBucket`/`CreateBackLink`).

**Recipe — adding a new command:**

1. Add `Contracts/I<Name>Command.cs`: an interface with one
   `static abstract Result Execute(string sourceFilePath, string currentLine, string selectedText)`
   member (match `create-new-bucket`'s doc-comment style: state what it
   resolves/prompts for and what it does).
2. Add `Commands/<Name>Command.cs` implementing it. Reuse the
   `Environment/`/`Menu/` classes above for anything they already cover
   (root/templates/bucket-parent resolution, prompting); keep the command's
   own class focused on what only it needs. Split any non-trivial method
   into small, well-named private/local methods (see "No large scrollable
   methods" below). If the command needs core logic that should be
   unit-testable independent of interactive console I/O, expose it as its
   own `public static` method on the command class (see
   `CreateNewBucketCommand.CreateBucket` for the pattern) rather than
   burying it inside `Execute`.
3. Add one `MenuCommand` entry in `Program.cs`'s `BuildCommands()` — the
   only place the menu's command list is assembled.
4. Add NUnit tests under `CKL.Apps.SecondBrainTool.Tests/`, one file named
   `<Name>CommandTests.cs`. Test the command's testable core method(s)
   directly; interactive console-I/O paths (the prompt itself, redirected
   fallbacks) are verified manually via the built exe instead, per the
   testing conventions below.
5. Run `.local-build\run-build-and-test.cmd` before committing — build
   (Release) and all tests must pass.

No change to `Program.Main`'s startup validation, argument handling, or
dispatch loop is needed to add a command — that machinery is already
reusable and stable.

## Coding principles

(Restated in full from ADR-0033/ADR-0034 so this doc is self-contained —
never re-derive these from the ADRs.)

- **Static wins** — stateless logic lives in `static class`es, not instances
  with no state/polymorphism need.
- **Immutability** — data carriers are `record`s or `readonly`, not mutable
  `{ get; set; }` classes.
- **Errors as values** — no `throw` above the lowest-layer catch boundary;
  every fallible method returns `Result`/`Result<TValue>`; exceptions are
  caught once at the boundary and converted (`return ex;`), then propagated
  upward via `Result.Propagate(...)`, never re-wrapped by hand.
- **Interfaces as contracts** — a public static surface gets a companion
  interface (under `Contracts/`) with `static abstract` members mirroring
  it; implementations use `<inheritdoc/>` rather than duplicating docs.
- **Explicit over magic** — no DI container, no incidental reflection-based
  wiring.
- **Minimal surface area** — `internal` by default; only the intended API is
  `public`. (In practice here: every `Environment`/`Menu`/`Commands` class
  is `public sealed` with a private constructor, because its API is meant to
  be consumed across the assembly and directly unit-tested — but nothing
  beyond that intended surface is exposed.)
- **Pure functions over side effects** — push side effects to the call-graph
  edges; document any unavoidable exception (e.g. `LineEditor`'s and
  `ConsoleKeyReader`'s console I/O is the deliberate edge).
- **Async correctness** — no `async void` (outside event handlers), no
  `.Result`/`.GetAwaiter().GetResult()` blocking.
- **No mutation of reference-type parameters** — return a new instance
  instead of mutating a parameter in place.
- **Disciplined `!`** — the null-forgiving operator is used only with an
  inline comment proving the value can't be null there; prefer eliminating
  it via `Result` propagation.
- **No large, scrollable methods** — as soon as a logical part of a method
  (a distinguishable sub-step) can stand on its own, extract it into its own
  well-named private/local method. This applies throughout the entry point,
  the menu dispatcher, and every command implementation alike.

## Testing conventions

- **Naming** — test methods `SubjectUnderTest_Scenario_ExpectedResult`; test
  classes/files `<SubjectUnderTest>Tests.cs`, split when a subject has
  clearly distinct concerns.
- **Arrange-Act-Assert**, separated by a blank line; fluent assertions
  (`Assert.That(x, Is.EqualTo(y))`), not classic `Assert.AreEqual`.
- **One observable outcome per test**; no flow control (loops/branching)
  inside a test method; `[TestCase]` over copy-pasted near-duplicate tests.
- **Determinism** — same result regardless of order, time, machine,
  randomness. Tests that need a real filesystem use a per-test temp sandbox
  folder (`Path.GetTempPath()` + a `Guid`), created in `[SetUp]` and deleted
  in `[TearDown]` — see `RootResolverTests`, `TemplatesResolverTests`,
  `BucketParentResolverTests`, `DefaultBucketNameGeneratorTests`,
  `CreateNewBucketCommandTests` for the pattern.
- **No silently skipped tests** — no committed `[Ignore]` without a reason
  string.
- **Coverage** — positive, negative, edge, and boundary cases for every path
  where undetected misbehaviour is realistically possible (e.g. empty
  arguments, an unrecognized menu key, ESC cancelling with no side effect,
  a bucket name that already exists, a missing template file).
- **Interactive console I/O is not unit-tested** — `LineEditor`'s,
  `ConsoleKeyReader`'s, `StringSelector`'s, and `FolderTreeSelector`'s fully
  interactive paths are console-I/O-bound and not practically unit-testable;
  they are verified manually against the built exe instead (piped input for
  the redirected-fallback path, a real console session for the interactive
  path).
