# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project aims to adhere to
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- `create-new-bucket` now lets the user pick the bucket's target folder
  (any folder under `root`, root itself included) from an interactive
  **tree** picker — arrow-key navigation into and out of nested buckets, a
  letter-key jump, and a redirected-input fallback — via a new reusable
  `FolderTreeSelector` (replacing the earlier flat `StringSelector`-based
  list, which stopped being practicable once `root` holds many nested
  buckets) and a `TargetFolderCollector`/`FolderNode` tree in place of the
  earlier flat folder list. `TargetFolderCollector` also skips `.vs`/`ref`
  folders entirely (neither listed nor descended into) and tolerates a
  folder it can no longer list (access denied, or removed mid-scan) instead
  of failing the whole scan. The folder previously inferred from
  `source-file-path` is still only the preselected default, not the final
  target.

## [1.0.0]

### Added

- Initial `CKL.Apps.SecondBrainTool` console application: a fixed
  three-argument entry point (`source-file-path`, `currentLine`,
  `selectedText`), an interactive numbered-menu command dispatcher, and a
  single stub command, `echo`, that prints all three received arguments.
