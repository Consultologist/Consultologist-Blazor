# Area 15: end-of-build fixes, round 2 (specVersion 31) Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build the owner's sixteen rulings on #1549, so the spec and the code agree when `m39-build` merges: the spec parts say what earlier rulings decided, two publish-note sentences are retired, the block-read rules cover an author's `\` and a `~`, two unchecked formats are checked, History and Profile behave on the clock and on 31's admission, the engine and the bulk publish are more robust, the owners' notice names the files where a read moved, and a migrated node is gated by the migrated deliverables' conditions.

**Architecture:** Four groups, built in this order. **Part A** is the contract: spec text, sentences and small library checks (`src/Consultologist.PackageFormat/V31/`), with the content repo's twins. **Part B** is the template checks and the run's format checks. **Part C** is the Api and the Web. **Part D** is the migration's gates (rulings 3 and 14), last because the rulings carry their own stop-and-report conditions, then one regeneration and the self-check.

**Tech Stack:** C# / .NET 10, Markdig 0.41.3, Scriban, Durable Functions, Blazor WebAssembly; xUnit + NSubstitute (`tests/Consultologist.Api.Tests.csproj`), bUnit (`tests/Consultologist.Web.Tests`), Playwright; Python (`scripts/check-v31.py` in the content repo).

**Spec:** the rulings are **the body of [#1549](https://github.com/Consultologist/Consultologist-Blazor/issues/1549)** (`gh api repos/Consultologist/Consultologist-Blazor/issues/1549 --jq .body`); read your task's ruling there before you start. The parts they change are in `docs/customizable-workflow/package-format-v31/` (`D` below). Background: area 14's plan (`area-14-end-of-build-fixes.md`, its decisions D2, D5, D7, D9, D11 and *Recorded in the build*), and `tests/Fixtures/ByteEquivalence/README.md` (`FX` = `tests/Fixtures/ByteEquivalence`).

**Not this area's:** the issue's own *Not this area* list; the body of #1447 (the owner's to edit; the PR names the sentence to add); `consultologist-workflows`; releasing a contract.

## Global Constraints

- **Worktree only:** `~/Projects/worktrees/m39-area-15` on `m39-area-15`; the submodules under `external/` are initialised. The content repo is worked in `~/Projects/consultologist-package-format` on its branch `m39-build`, pushed directly; the pin under `external/` moves only to a pushed commit (`git -C external/consultologist-package-format fetch origin m39-build`, check out the pushed commit, `git add external/consultologist-package-format`).
- **Never edit** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md` or `BUILD-RUNBOOK.md`, in any repo. A shell command that names one of those paths and holds a `>` is refused by the guard: write files with the file tool. Never force-push; a pushed commit is never amended.
- **31 stays off in production:** `WorkflowPackageValidator.AcceptedSpecVersions`, `WorkflowPackageStore.SupportedSpecVersions` and the Editor's `NewestSpecVersion` do not change.
- **5–30 keep their bytes.** No 5–30 test expectation changes. A 5–30 output that moves is a block: stop and report.
- **Fictional only:** Margaret Okafor, Dr A. Sample, Sample Oncology Clinic; invented clinical text.
- **Commits:** small, by concern: `PackageFormat (#1549): …`, `Api (#1549): …`, `Web (#1549): …`, `Tests (#1549): …`, `Docs (#1549): …`; in the content repo `Format spec (Consultologist-Blazor#1549): …`. Every message ends with exactly `Co-Authored-By: Claude <noreply@anthropic.com>`. Push after each task.
- **Tests:** library and Api: `dotnet test tests/Consultologist.Api.Tests.csproj --filter "FullyQualifiedName~<Class>"`; Web: `dotnet test tests/Consultologist.Web.Tests`; a task that touches shared code also runs `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"`. Goldens: `GOLDEN_UPDATE_V31=1`; exports: `CONFORMANCE_EXPORT_V31=$HOME/Projects/consultologist-package-format` with the family's `…Export` filter, then `python3 scripts/check-v31.py` in the content repo says ok.
- **A sentence goes through the contract:** an `S` sentence is a row of the content repo's `v31/sentences.json`, of `package-format-v31.md`'s table (what `scripts/render-sentences.py` gives) and of `D/refusal-sentences.md` (rows and counts table), with `check-v31.py`'s `SENTENCE_COUNTS`; an `A` sentence is a row of `tests/V31Source/V31Contract.cs`'s dictionaries, of `refusal-sentences.md` § 11 where its area is listed there, and of the content repo's `v31/conformance/README.md`. Every sentence a test pins is asserted in full and through `V31Contract.AssertSentence`.
- **Each task ticks its own checkboxes in this file** in its last commit, and adds a line to *Recorded in the build* for any choice it took that this plan does not state. A golden that is new or changed is named in the commit message body.
- **A task that cannot be built as written** (a check refuses the form, the spec and the code disagree, a count rises in a report, a ruling's stop-and-report holds) stops and reports to the controller with the evidence; it does not invent another form.
- **Subagents are dispatched in the foreground** (an unattended session ends with the controller's turn).

## Decisions this plan takes

Each goes in the PR body under *Decisions made during build*.

| # | Ruling | Choice |
|---|---|---|
| D1 | 1 | S05-065 stays **one id** (ruling 6 calls the new wording "S05-065, the `BesideABlockRead` sentence"), its row a choice: *"\<Subject\> has a single line ending inside a paragraph at line \<n\>: a single line ending is not a break; \<end the line with \\ or leave a blank line \| leave a blank line\>."* A `Break` hit says the first, a `BesideABlockRead` hit the second. The part's count stays 67. |
| D2 | 6, the author's `\` | A hard line ending (a `\`, or two spaces) between a line of text and a line whose only reads are block reads, on either side, is a hit of kind `BesideABlockRead` with `Hard` true. Publish warns at it (D1's second wording). The migration's block-reads pass and the comparison skip a `Hard` hit: the body is unchanged. |
| D3 | 6, the `~` | The check judges **the line as the engine renders it**. A test on the real renderer pins what `{{~` and `~}}` remove (part 05 § 2.6: spaces and tabs on the mark's side, and on the right also the one line ending). Text **after** a block read is then also the text that begins the next line when the read, or a stepped-over tag after it on its line, closes `~}}` with only spaces and tabs up to the line's end. Text **before** is also the text of the line above when that line's last tag closes `~}}` with only spaces and tabs after it and the read is the first thing on its line but for stepped-over tags, spaces and tabs. If the renderer test shows `{{~` itself removes the line ending above it, that shape is refused S05-066 as the ruling's example says; if it does not, `Sincerely,` above `{{~ profile.signature }}` is D2's or area 14's `BesideABlockRead` warning, and that is recorded for the owner. `{{~ x }}` with only white space before it on its line stays accepted. |
| D4 | 6, the migration | A block read the pass would separate, whose `~` (by D3) would join it back to the text, is left as written and marked: A10-094, with a second reason: *"the read \<read\> at line \<n\> is joined to the text beside it by a ~, and at specVersion 31 a markdown_block read stands alone on its line; remove the ~ or rewrite the line."* A10-094's contract row becomes a choice of the two reasons. |
| D5 | 7 | Part 03 § 5.3's first bullet says the limit (`ConsultGeneration__RegexMilliseconds`, 2 seconds by default), A06-001 and the stored decision, pointing at part 09 § 3.1. The enum places say: an `enum` stands on a string, an integer or a number; a numeric enum's `Type` is `number` with no `Values`, and Create draws a number field whose start check refuses an unlisted number (A06-012). Part 09 § 3.2 takes part 04 § 8's sentence: the smaller of the ceiling and the product of the caps along the nesting path. The content repo's twins change with them, § 8.4's "reads no clock" included. |
| D6 | 8 | `plain` 1.0.0 already writes a space after every table cell (Markdig's own). The task pins the property (a word search over `plain` of a table never matches across two cells: an empty cell, a cell ending or starting with emphasis or code, the last cell of a row and the first of the next); only a failing case changes code. The version stays 1.0.0. |
| D7 | 9 | S09-002 and S09-003 are removed, leaving a gap as retired `A` ids do (part 09: 17; total 376). Part 09 § 3.5 and the content repo's § 8.8 quote S04-072 and S04-073. S09-013, a third row with S09-002's words that the ruling does not name, is left and listed for the owner. |
| D8 | 10 | `AgentAttempt.Of` reads a `ClientResultException` whose status is 401 or 403 as the service failure `"error"`, as it reads a 5xx: retried by § 3.4's rule, then S09-011 (*"…returned an error \<n\> times in a row…"*). The record's retry `error` stays within part 08 § 4's set (`5xx`). Part 09 § 3.4 says so. For the owner: S09-011 holds no word of configuration, and a 401 is retried four more times before it is said. |
| D9 | 11 | "Fixed" means publish, by file and by name, and the run all accept a format of exactly 10,000 schemas and refuse 10,001 (A03-011 says "more than 10,000"). The budget is the schema budget (`FormatTypes.SchemaBudget`); the run's `NodeBudget` is not changed. |
| D10 | 12, the rendered node | At run, a `rendered` node's text is checked against its format as a reply is (`plan.Formats.Validate`), after one trailing line ending is taken off a `markdown_inline` text as `PlanFormats.Read` takes it off a reply; a text that breaks a line fails the node with A10-052, whose choice gains *"Node '\<id\>' rendered a text"*. |
| D11 | 12, the `plaintext` read | Publish refuses an untyped write (an interpolated string) in a `plaintext` deliverable, not through a renderer, with S06-021 and *"Convert it in a node"*; `<read format>` is said as `no single format`. |
| D12 | 13, cancel | When the cancel route answers that the job is cancelled, its record is sealed: the route seals from the state the cancel leaves, not from a later read or the sweep. How (awaiting the entity's terminal state within a bound, or sealing from the cancelled state the route itself knows) is the task's, held to: one sealing code path (`RecordSealer`), idempotent, and a failure to seal does not fail the cancel. |
| D13 | 13, the rerun | Before migrating, `MigratePackage.RunAsync` reads the owner's latest published version of the package; when its stamp's `migratedFrom` names the pinned version, the route moves the pin to it, publishes nothing, and answers `published` with that version. A storage fault is not caught, and a test pins the 500. |
| D14 | 4 | The route's answer gains a trailing optional member `movedReads`: the files of `Migration31Result.MovedReads`, in ordinal order, whenever a migration result exists (a dry run and a package with hand edits left too). `owners.json` gives each owner a last member `movedReads`, one **A11-020** per package: *"In '\<package\>', a value now starts its own paragraph in \<files, joined by ", "\>: at specVersion 31 a markdown_block value stands alone on its line. To keep a value inside a line, read it from a markdown_inline input, which refuses a line ending."* Audience `clinician`. Part 10 § 1.5 says it; the PR names the sentence for #1447's body. |
| D15 | 5 | 31 is admitted when `Public/Engine`'s `PreviewSpecVersions` or `AcceptedSpecVersions` holds 31; the Web's `EngineView` gains both lists. When it is not (or the engine cannot be read), the card has no previews and no hint, and the signature text area has no hint: the card as it was before area 14's previews. For the owner: `main` has no Letter details card at all; the card itself is not gated here. |
| D16 | 3, 14 | Stated in Part D, after the reading its first step asks for. |

## Review Focus

1. **A `~` that trims nothing** (`{{~ x }}` at a line's start, `{{ x ~}}` at the body's end, `~}}` before a blank line): accepted, no refusal, no warning that was not there before. Task B2.
2. **A rendered `markdown_inline` node whose body ends with its file's one line ending:** it completes, and its content has no line ending. Task B3.
3. **A rerun when the latest version is another migration's, or a hand publish:** the package is migrated and published as before; the pin moves only to a version whose stamp names the pinned one. Task C5.
4. **A package with no moved read, and an owner with two packages that have:** no `movedReads` member for the first; one sentence per package for the second. Task C6.
5. **A migrated deliverable whose A6 term reads a flow's own state:** the flow's leaves are not gated by their own state (no circular gate). Task D1.

---

## Part A: the contract

### Task A1: the spec says what the rulings decided (rulings 7, 15, 16)

**Files:** `D/03-expressions.md` (§ 5.3's first bullet and its parenthesis; the `===`, `!==` row), `D/02-types-and-inputs.md` (the keyword table's `enum` row, the widget table, the `Type` table), `D/09-engine-and-pages.md` (the `Type` and widget rows, § 3.2). Content repo: `package-format-v31.md` (the twins: § 3.5.3, § 8.4, § 8.5's cap sentence, the widget and `Type` rows, the `===` row), `v31/conformance/operation-goldens/matches.json` by export. Test: `tests/V31Logic/ExpressionCheckerTypesTests.cs`, `tests/V31Logic/LogicVectors.cs`.

- [x] **Step 1: tests for ruling 16.** In `ExpressionCheckerTypesTests`, two theories over `===` and `!==`: `ANullTest_IsAccepted_OnTextListsAndObjects` (a `markdown_block` read, a list read, an object read, each against `null`, the literal on either side) and `ATwoValueComparison_IsRefused_OnTextListsAndObjects` (text against a literal: S03-002; text against text: S03-003; a list against a list of the same type, a list against a literal, an object against an object: A04-002), each sentence in full through `AssertSentence`. They should pass as built; **stop and report** if one does not.
- [x] **Step 2: ruling 15's vector.** `LogicVectors`' `matches` cases already hold U+10400 against `\p{L}` (false) and `\P{L}` (true). Add one class case, `[\p{L}]` against `𐐀` (false), reword the file's `about` so it no longer says categories are counted in code points, export (`LogicVectorsExport`), and correct the counts the conformance README states.
- [x] **Step 3: the parts.** Write D5's texts. Part 03 § 5.3's parenthesis becomes: literals, `.` and classes match whole code points; `\p{…}` and `\P{…}` are judged on Basic Multilingual Plane code points only, so a code point outside it is in no `\p{…}` and in every `\P{…}`; the fix is M40's, #1554, a major version of `matches`; the conformance vectors pin it. The `===`, `!==` row's last cell: on text, lists and objects, only a comparison with `null` (`x === null`, `x !== null`) is accepted, as the test that tells absent from empty; comparing two values (`x === "Dr Smith"`) is refused.
- [x] **Step 4:** content repo twins; `check-v31.py` ok; commit, push, move the pin. `--filter "FullyQualifiedName~V31Logic|FullyQualifiedName~V31ContractsTests"`: green. Commit `Tests (#1549)`, `Docs (#1549)`, push.

### Task A2: one sentence per publish note (ruling 9, D7)

**Files:** content repo `v31/sentences.json`, `scripts/check-v31.py` (`"09": 17`), `package-format-v31.md` (the table, § 8.8), `v31/conformance/README.md` (the "worded twice" note). Here: `D/refusal-sentences.md` (rows, counts 17 and 376), `D/09-engine-and-pages.md` § 3.5, the comment in `tests/V31Source/V31Contract.cs` that lists retired ids.

- [x] **Step 1:** confirm nothing under `src/` or `tests/` says S09-002 or S09-003 (`grep -rn`), and that `PublishNotesTests` pins S04-072 and S04-073 in full; add the full-sentence assertion if either is missing.
- [x] **Step 2:** remove the two rows everywhere above; § 3.5 and § 8.8 quote S04-072 and S04-073. `check-v31.py` ok; content commit, push, pin.
- [x] **Step 3:** `--filter "FullyQualifiedName~V31ContractsTests|FullyQualifiedName~PublishNotesTests"` and `dotnet test tests/Consultologist.Web.Tests --filter "FullyQualifiedName~SentenceMirror31Tests"`: green. Commit, push.

### Task A3: `plain` separates table cells (ruling 8, D6)

**Files:** `tests/V31Logic/PlainConversionTests.cs`, `tests/V31Logic/LogicVectors.cs`; `src/Consultologist.PackageFormat/V31/PlainConversion.cs` only if a case fails. Docs: `D/03-expressions.md` (the `plain` row: a table's cells are separated by a space), its twin, the conformance README's D13 row.

- [x] **Step 1: tests.** `ATablesCells_AreSeparatedByASpace` (theory, each asserting the exact text and that `has_word(plain(table), w)` is false for a word made of the end of one cell and the start of the next): two plain cells; an empty cell between two; a cell ending in `**bold**` beside one starting with `` `code` ``; the last cell of a row and the first of the next; a one-column table's two rows. Add one operation vector for the cross-cell word search.
- [x] **Step 2:** run `--filter "FullyQualifiedName~PlainConversionTests|FullyQualifiedName~LogicVectorsTests"`. A case that fails is fixed in `ToPlain` by writing the space; then list every `ToPlain` golden and operation vector that moves in *Recorded in the build*. `PlainConversionTests.Version_IsTheContractsVersion` stays green.
- [x] **Step 3:** export the vectors, docs, `check-v31.py` ok, content commit, push, pin. Commit, push.

### Task A4: two checks before the conformance cases freeze (ruling 11, D9)

**Files:** `src/Consultologist.PackageFormat/V31/FormatTypes.cs` (`Walk.Within`, `Full`), `TypeStrings.cs`, `SourceTypes.cs` as the failing test points; `tests/V31Run/PlanFormatsTests.cs`, `tests/V31Types/SourceTypesFormatsTests.cs`; `tests/V31Source/RefusalPackages.Templates.cs` (the A07-013 case, `StandardsCalled()`), exported to the content repo's `v31/conformance/refusal-packages/A07-013/` and its README text.

- [x] **Step 1: failing test** `AFormatOfExactlyTenThousandSchemas_IsAcceptedByFileByNameAndAtRun_AndOneMoreIsRefusedByAll`: a format of exactly 10,000 schemas, read as the file itself, reached by name from a node's format and from another format's `$ref`, and expanded at run: accepted everywhere (`Expands` true, the strict limits still judged); 10,001: A03-011 at publish by each route and refused at run.
- [x] **Step 2:** run it; fix the counter so a reference spends nothing of the budget the run does not spend. `PlanFormatsTests` and `SourceTypesFormatsTests` green.
- [x] **Step 3: A07-013's case, three loops deep.** Rewrite the case's fixture on the model of `FolderItemTests.AFolderItemCarried_ThreeLoopsDeep_IsRefused` (`Through(3)`): the folder loop, two loops over `node.<previous>.items`, the argument `item.item.value.item`; the valid side reads `item.content` in its loop. The sentence in `expect.json` follows. Export (`RefusalPackagesExport`), `check-v31.py` ok, content commit, push, pin.
- [x] **Step 4:** `--filter "FullyQualifiedName~RefusalPackagesTests|FullyQualifiedName~FolderItemTests|FullyQualifiedName~PlanFormatsTests|FullyQualifiedName~SourceTypesFormatsTests"`: green. Commit, push.

---

## Part B: the template checks and the run's formats

### Task B1: beside a block read, the warning says only "leave a blank line" (ruling 1, D1)

**Files:** `src/Consultologist.PackageFormat/V31/Templates/DialectSentences.cs`, `SourceTemplates.LineEndings.cs`; content repo `v31/sentences.json`, `package-format-v31.md` (the table row, chapter 5's W-3 text); `D/refusal-sentences.md`, `D/05-templates-and-macros.md` § 2.6 (W-3). Test: `tests/V31Templates/LineEndingWarningTests.cs`.

**Interfaces:** produces `DialectSentences.SingleLineEnding(string subject, int line, string path, LineEndingKind kind)`; the three-argument form goes.

- [x] **Step 1: failing tests:** `EachKindOfHit_GetsItsOwnSentence` (one deliverable with both: a line ending inside a paragraph says *"…; end the line with \\ or leave a blank line."*; the line above a line of only `{{ profile.signature }}` says *"…; leave a blank line."* and holds no `\`); `TheLineAboveABlockReadAlone_Warns` and `ALineOnEachSideOfABlockReadAlone_Warns` take the second wording.
- [x] **Step 2:** run the class: they fail. **Step 3:** implement; change the row in both repos; `check-v31.py` ok; content commit, push, pin.
- [x] **Step 4:** `--filter "FullyQualifiedName~LineEndingWarningTests|FullyQualifiedName~V31ContractsTests|FullyQualifiedName~DialectRulesTests"`: green. Commit, push.

### Task B2: two more ways a block read ends up inside a line (ruling 6, D2, D3, D4)

**Files:** `V31/Templates/MarkdownLineEndings.cs` (`LineEndingHit`, `Find`, `TextBeside`, `WithBlockReadsSeparated`), `SourceTemplates.BlockReads.cs`, `V31/Migration/Migrate.BlockReads.cs`, `MigrationSentences.cs`, `V31/Harness/ExpectedDifferences.cs` if it reads the hits; `D/05-templates-and-macros.md` § 2.6 (the sentence *"A `~` or `-` on the tag does not change the judgement"* is replaced by D3; W-3 gains D2), `D/10-migration-and-tools.md` § 1.2 (the moved-read row: D4), their twins, the conformance README's A10-094 row. Test: `tests/V31Templates/MarkdownLineEndingsTests.cs`, `LineEndingWarningTests.cs`, `BlockReadTests.cs`, `tests/V31Migration/MigrateBlockReadsTests.cs`, `tests/V31Source/V31Contract.cs`.

**Interfaces:** `LineEndingHit(int At, LineEndingKind Kind, bool Hard = false)`; `MigrationSentences.ReadJoinedByATilde(string read, int line)` (D4's reason); `MarkdownLineEndings.TextBeside` keeps its signature and reads the trim marks.

- [x] **Step 1: the renderer's ground truth.** `BlockReadTests.WhatATildeRemoves_IsWhatTheCheckReads`: compose, with the real body composer, `Sincerely,⏎{{~ profile.signature }}`, `{{ profile.signature ~}}⏎Sample Oncology Clinic`, `Dear {{# c ~}}⏎{{ profile.signature }}` and `⏎  {{~ profile.signature }}`, and assert each composed text. The checks below follow what it shows (D3).
- [x] **Step 2: failing tests.** `LineEndingWarningTests`: `AnAuthorsBackslashAboveABlockRead_Warns_WithTheBlankLineSentence` (and below it; two trailing spaces too); `ABackslashInsideAParagraph_NotBesideABlockRead_DoesNotWarn` (stays). `BlockReadTests`: `ATildeThatJoinsTextAfterTheRead_IsRefused` (S05-067, `{{ profile.signature ~}}` above a line of text); `ATildeThatJoinsTextBeforeTheRead_IsRefused` (S05-066, by the shape Step 1 shows joins); `ATildeWithOnlyWhiteSpaceToTrim_IsAccepted` (Review Focus 1's three shapes, and #1412's `{{~ x }}`); `ATildeOnAStatementBesideTheRead_IsReadToo`. `MigrateBlockReadsTests`: `AnAuthorsBackslashBesideABlockRead_IsLeftAsWritten` (bytes unchanged, no A10-093); `ATildeThatWouldJoinASeparatedRead_IsAHandEdit` (A10-094 with D4's reason, the body unchanged); `MigratingTwice_WritesNothingMore` stays. `EveryMigratedPackage_WithNoHandEdit_HasNoLineEndingWarning` and `…_IsNotRefused` stay green.
- [x] **Step 3:** run them: they fail. **Step 4:** implement D2 to D4.
- [x] **Step 5:** search every fixture and vendored package for either shape (a hard line ending beside a line of only block reads; a `~` on or beside a block read in a judged site) by running the two checks over `FX/vendored`, `FX/fixture-packages`, `FX/migrated` and `FX/hand-edits`, and write the list (or "none") under *Recorded in the build* for the PR. **Stop and report** if a migrated golden or a report moves.
- [x] **Step 6:** docs and twins; `check-v31.py` ok; content commit, push, pin. `--filter "FullyQualifiedName~V31Templates|FullyQualifiedName~V31Migration|FullyQualifiedName~V31ContractsTests"`: green. Commit, push.

### Task B3: two gaps in what is checked (ruling 12, D10, D11)

**Files:** `src/Consultologist.PackageFormat/V31/Run/PlanRunner.cs` (`RenderedAsync`), `Run/RunSentences.cs`, `V31/Templates/SourceTemplates.Deliverables.cs` (`Reads`); `tests/V31Source/V31Contract.cs` (A10-052's row), the conformance README's A10-052 row; `D/06-checks-deliverables-profile.md` (the strict-format rule: the untyped read), `D/02-types-and-inputs.md` or part 09 where a `rendered` node's format check is said, twins. Test: `tests/V31Run/` (the class that runs rendered nodes; `PlanRunnerLeavesTests`), `tests/V31Templates/DeliverableFormatsTests.cs`.

**Interfaces:** `RunSentences.RenderedBreaksALine(string node, string format)` → A10-052's third form.

- [x] **Step 1: failing tests.** Run: `ARenderedInlineNode_WhoseTextHoldsALineEnding_Fails` (A10-052, *"Node 'headline' rendered a text that isn't markdown_inline: …"*; nodes that read it are skipped as after any failure); `ARenderedInlineNode_EndingWithItsFilesLineEnding_Completes_WithoutIt` (Review Focus 2); `ARenderedBlockNode_IsUnchanged`. Publish: `AnUntypedReadInAPlaintextDeliverable_IsRefused` (`{{ $"{node.plan.content}" }}`: S06-021, *"(no single format)"*, *"Convert it in a node."*); `TheSameReadThroughARenderer_IsAccepted`; `TheSameReadInAMarkdownDeliverable_IsEscaped_AsBefore`.
- [ ] **Step 2:** run them: they fail. **Step 3:** implement D10 and D11. **Stop and report** if a fixture, a vendored package or a conformance case is now refused or fails at run (`MigratedPackagesTests.NoHandEdit_MeansPublishRefusesNothing`, `EdgeCasePackagesTests`, `RefusalPackagesTests`, the run goldens).
- [ ] **Step 4:** docs, contract rows, twins; `--filter "FullyQualifiedName~V31"`: green. Commit, push.

---

## Part C: the Api and the pages

### Task C1: History's poll waits on the injected clock (ruling 2)

**Files:** `src/Consultologist.Web/Pages/History.razor` (`PollInFlightJobsAsync`: `Task.Delay(span, Clock, cts.Token)`); `tests/Consultologist.Web.Tests/V31/History31PageTests.cs` and a clock beside `StillClock`.

**Interfaces:** the tests gain `internal sealed class SteppedClock(DateTimeOffset now) : TimeProvider` with `void Advance(TimeSpan by)`: `GetUtcNow` moves with it, and `CreateTimer`'s timers fire, in due order, when an `Advance` passes their due time (a period reschedules them).

- [x] **Step 1: the test steps the clock.** `ARunningJob_IsListedAgain_WhenADecisionIsWrittenWithNoNewRow` registers a `SteppedClock`, and for each poll it expects advances the clock by the fast interval and waits for that fetch (`WaitForAssertion` on the fetch count), then asserts the two row listings. No real-time wait is left in it. Add `ThePoll_WaitsOnTheInjectedClock`: with a `SteppedClock` never advanced, no second fetch happens; one `Advance(FastPollInterval)` gives exactly one more.
- [x] **Step 2:** run them: they fail (the page's delay is real). **Step 3:** implement. The other poll tests, on `FixedClock` (whose timers are the system's), stay unchanged and green.
- [x] **Step 4:** `dotnet test tests/Consultologist.Web.Tests`, then the full Web suite five times in a loop: green each time. Commit `Web (#1549)`, `Tests (#1549)`, push.

### Task C2: the Profile previews and hint only when 31 is admitted (ruling 5, D15)

**Files:** `src/Consultologist.Web/Services/Workflow/WorkflowEndpointService.cs` (`EngineView` gains `IReadOnlyList<int>? AcceptedSpecVersions = null, IReadOnlyList<int>? PreviewSpecVersions = null`, and `public bool Admits(int specVersion)`), `Shared/Profile/LetterDetailsCard.razor` (`[Parameter] public bool Previews { get; set; }`), `Pages/Profile.razor` (reads the engine as it already does; passes `Previews`; the signature hint under the same test); `D/09-engine-and-pages.md` § 7.1. Test: `tests/Consultologist.Web.Tests/LetterDetailsProfileTests.cs`.

- [x] **Step 1: failing tests:** `Without31Admitted_TheCardHasNoPreviewAndNoHint` (the engine null, and an engine whose lists hold no 31: no `.letter-closing-preview`, no `.letter-signature-preview`, no `.letter-details-hint` anywhere on the page; the card's inputs are all there); `With31InThePreviewVersions_ThePreviewsAndTheHintShow`; `With31InTheAcceptedVersions_TheyShowToo`. The five existing preview tests register an engine that admits 31.
- [x] **Step 2:** run them: they fail. **Step 3:** implement (check that `Public/Engine` serves both lists under the names `EngineView` reads). **Step 4:** `dotnet test tests/Consultologist.Web.Tests`: green. Commit, push.

### Task C3: a 401 or 403 from the model is S09-011 (ruling 10, D8)

**Files:** `src/Consultologist.Api/Agents/AgentAttempt.cs`; `D/09-engine-and-pages.md` § 3.4 (the other-service-failures bullet names a 401 and a 403) and its twin. Test: `tests/V31Engine/AgentAttemptTests.cs`, `RunAgentNodeV31ActivityTests.cs`, `OrchestratorV31Tests.cs`.

- [x] **Step 1: failing tests:** `AgentAttemptTests.A401OrA403_IsAServiceFailure` (theory: `ServiceFailure("error")`); `AnythingElse_…_Propagate` keeps 400 and 404; `RunAgentNodeV31ActivityTests.AnyOtherFailure_Propagates` throws a 400 instead of a 401, and a new `A401_IsAnsweredAsAServiceFailure`; `OrchestratorV31Tests.AModelThatAnswers401EveryTime_FailsTheNodeWithS09_011_NotTheEngineFault` (the sentence in full, *"returned an error 5 times in a row"*; the job's failure is not A06-010).
- [x] **Step 2:** run: they fail. **Step 3:** implement. 5–30's agent path (`AgentSectionGenerator` outside the 31 activity) is unchanged: **stop and report** if `AgentAttempt.Of` is read by a 5–30 path whose behaviour would move.
- [x] **Step 4:** `--filter "FullyQualifiedName~V31Engine"`: green. Commit `Api (#1549)`, `Tests`, `Docs`, push.

### Task C4: the cancel route seals the record (ruling 13, D12)

**Files:** `src/Consultologist.Api/Jobs/ConsultGenerationTransport.cs` (the cancel route, `SealCancelledAsync`), `src/Consultologist.Api/V31/RecordSealer.cs`; `D/08-record.md` where sealing's ends are listed, `docs/customizable-workflow/engine-v31.md`. Test: `tests/V31Engine/RecordSealerTests.cs` and the cancel route's tests.

- [ ] **Step 1: failing test** `CancellingAScheduled31Job_SealsItsRecord_BeforeTheRouteAnswers`: the entity's state is not yet terminal when the route's signal returns (as in the host); after the route answers, the record's seal is written once, with the job's state `cancelled`. `ASealThatFaults_DoesNotFailTheCancel`; `CancellingA5To30Job_SealsNothing`; `ASecondCancel_SealsNothingMore`.
- [ ] **Step 2:** run: the first fails. **Step 3:** implement D12. **Step 4:** `--filter "FullyQualifiedName~RecordSealer|FullyQualifiedName~Cancel|FullyQualifiedName~V31Engine"`: green. Commit, push.

### Task C5: a bulk-publish rerun after a pin-move fault (ruling 13, D13)

**Files:** `src/Consultologist.Api/V31/MigratePackage.cs`, `V31PackagePublisher.cs` (an operation that moves the pin to a published version); `docs/customizable-workflow/registry-operations.md` ("The bulk publish", the `unknown` row), `engine-v31.md`. Test: `tests/V31Engine/MigratePackageTests.cs`, `tests/V31Publish/ScriptsTests.cs`.

- [ ] **Step 1: failing tests:** `ARerunAfterAPinMoveFault_MovesThePinToTheVersionAlreadyPublished_AndPublishesNothing` (first call: the settings store throws on the pin write, the call throws; second call: no registry write, the pin names the first call's version, the answer is `published` with `newVersion` that version); `ALatestVersionMigratedFromAnotherVersion_OrPublishedByHand_IsNotTaken` (Review Focus 3); `AStorageFaultInThePublish_IsNotCaught` (the exception reaches the caller, the host's 500); `ADryRun_OverAPackageAlreadyPublished_SaysWouldPublish_ThatVersion_AndWritesNothing`. `ScriptsTests`: a 500 is still the row `unknown`.
- [ ] **Step 2:** run: they fail. **Step 3:** implement D13. **Step 4:** `--filter "FullyQualifiedName~MigratePackage|FullyQualifiedName~ScriptsTests"`: green. Commit, push.

### Task C6: the owner is told where a read moved to its own paragraph (ruling 4, D14)

**Files:** `src/Consultologist.Api/V31/MigratePackage.cs` (`Answer`: `movedReads`), `src/Consultologist.PackageFormat/V31/Publish/PackagePublishSentences.cs` (`ReadsMoved(string package, IReadOnlyList<string> files)`, A11-020), `src/Consultologist.PackageFormat/BulkPublishScript.cs` (`Owners`); `tests/V31Source/V31Contract.cs` (`PublishAreaSentences`, audiences), `D/refusal-sentences.md` § 11, the conformance README; `D/10-migration-and-tools.md` § 1.5 and § 1.2's moved-read row, `D/06-checks-deliverables-profile.md` § 10.3, `registry-operations.md`, `engine-v31.md`, the content repo's § 10.8. Test: `MigratePackageTests`, `ScriptsTests`.

- [ ] **Step 1: failing tests:** `APackageWhoseReadsMoved_AnswersTheirFiles` (a package with `Seen at: {{ input.clinic.content }}` in a snippet: `movedReads` is `["snippets/clinic_line.md"]`, in a dry run, a publish and with a hand edit left); `APackageWithNoMovedRead_HasNoSuchMember`; `AFileTheOperatorsHandEditRewrote_IsNamedOnlyIfItsReadIsStillSeparated`; `ScriptsTests.TheOwnersList_NamesEachPackagesMovedFiles` (two packages of one owner: two A11-020 sentences, in full, after `account`; an owner with none has no member) and `…_ReadsMovedReadsTolerantly` (an answer from a build without the member).
- [ ] **Step 2:** run: they fail. **Step 3:** implement D14. **Step 4:** docs and contract rows; content commit, push, pin; `--filter "FullyQualifiedName~MigratePackage|FullyQualifiedName~ScriptsTests|FullyQualifiedName~V31Contract|FullyQualifiedName~AreaSentenceAudienceTests"`: green. Commit, push.

---

## Part D: the migration's gates, and the end

### Task D1: a node is gated by the migrated deliverables' conditions (ruling 3)

**Files:** `src/Consultologist.PackageFormat/V31/Migration/Migrate.Gates.cs`, `Migrate.Nodes.cs`, `Migrate.Deliverables.cs`, `WorkflowPackageMigration30To31.cs` (the pass order), `MigrationSentences.cs` (A10-087); a new edge package under `FX/` (a new package, so no existing capture or golden is rewritten), registered where `edge-source-no-branch` is. Docs: `D/10-migration-and-tools.md` § 1.2 (the gate row), twin. Test: `tests/V31Migration/MigrateNodesTests.cs`, `EdgeCasePackagesTests.cs`.

- [ ] **Step 1: the reading, before any code.** Read `Migrate.Nodes.cs`, `Migrate.Gates.cs`, `Migrate.Deliverables.cs` and the pass list, and write under *Recorded in the build*: what consumes the gated set before the `Deliverables` pass writes its conditions (`WriteNode`, `NodeReads[…].AlwaysValued`, the template rewriter, the condition typing), and whether the ruling can be built by **running the passes in a different order and reading the conditions already written**. If it cannot (the conditions must be computed twice, or a pass must be split, or written files must be rewritten afterwards), **stop and report** to the controller with that evidence and the smallest design that would work: the ruling makes this a stop, and the controller records the block.
- [ ] **Step 2 (only if Step 1 says it can): failing tests,** the ruling's shape: classifier `triage` with one branch `urgent_plan`; leaf `cover_note` read only by `urgent_letter`, whose sources are `node.urgent_plan` and `node.cover_note`; and what 30 needs to accept the package (a loop, a second deliverable that applies when no branch is taken and does not read `cover_note`). `ALeafOnlyAGatedDeliverableReads_IsGatedByItsMigratedCondition` (the `if` in `nodes/cover_note.md` is the deliverable's migrated condition; A10-087 in full); `ANodeWhoseEveryReaderIsGated_GetsTheOrOfTheirConditions`; `AFlowsOwnLeaves_AreNotGatedByItsState` (Review Focus 5); `EdgeCasePackagesTests`: with no branch taken, 30's capture skips `urgent_letter` and holds no `cover_note` prompt, 31 skips `cover_note`, and the report has no text only 31 has; with the branch taken both compose the same text.
- [ ] **Step 3:** generate the new package's captures and goldens as the README says (`PackageCaptureGoldenTests`; `GOLDEN_UPDATE_V31=1` restricted to the new package; `Pdf30GoldenTests`' key for its composed deliverables), read each, implement.
- [ ] **Step 4:** run `--filter "FullyQualifiedName~V31Migration"` without the variable. **Stop and report** if any other fixture's or vendored package's migrated gate (`TheMigratedSource_IsTheGolden`) or comparison count (`TheReport_IsTheGolden`) moves. Commit (the new files named), push.

### Task D2: the gate rule covers area 12's edges (ruling 14)

Depends on D1. **Step 1** reads PR #1539's *For the owner* 8 and area 12's F-D3 to F-D5 (`area-12-create-and-history.md`) and states, for each of the four edges, what 30 ran and what the rule of D1 now writes; each then gets its own test in `MigrateNodesTests`, on a constructed 30 package, that the migrated package runs what 30 ran: `ASubtreeHoldingAWhile_…`, `ALeaf30AlwaysRanInsideAGatedNode_…`, `TheAppliesJudgementOfAGatedPrompt_IsGatedWithIt`, `AClassifierByAnyEnumFormat_IsRecognisedAs30RecognisedIt` (30's `WorkflowNodeRoles.IsClassifierOf`). Ruling 3's stop-and-report applies to each: a fixture's or vendored package's gate or count that moves, or a fix that is more than D1's rule reading more, stops the task.

- [ ] **Step 1:** the reading, recorded. **Step 2:** the four failing tests. **Step 3:** implement. **Step 4:** `--filter "FullyQualifiedName~V31Migration"`: green, no golden moved. Docs (part 10 § 1.2's "never gated" sentence), twin. Commit, push.

### Task D3: one regeneration; the self-check

- [ ] **Step 1:** `GOLDEN_UPDATE_V31=1 dotnet test tests/Consultologist.Api.Tests.csproj --filter "FullyQualifiedName~V31"`, then without the variable; `git diff --stat`: every moved golden is one a task above named. Run every exporter (`MigrationVectorsExport`, `CompiledDocumentsExport`, `DialectGoldensExport`, `RefusalPackagesExport`, `LogicVectorsExport`): the content repo is unchanged, or the change is one a task named; `check-v31.py` ok; pin at the content repo's pushed head.
- [ ] **Step 2:** read #1549's sixteen rulings one by one against the code, its tests and the parts: each sentence of each ruling is built, with its test named, or is a decision above or a line of *Recorded in the build*. `D/refusal-sentences.md` and the pinned `sentences.json` agree row for row. `docs/customizable-workflow/package-format-library.md` says the new sentences, ids and members where it lists the old.
- [ ] **Step 3:** `dotnet build Consultologist.sln`; `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"`; `.github/scripts/run-e2e.sh | tail -40`: green. Commit `Docs (#1549): …`, push.

---

## Recorded in the build

(Each task adds its lines here.)

- **A1:** the ruling-16 tests need an object read, so `ExpressionCheckerTypesTests`' scope gains `input.row` and `input.other_row` (`summary_row`); both sides passed as built. The new `matches` vector is `[\p{L}]` against U+10400 (false); `matches.json` and the conformance README's counts (607 cases, 155 in operation-goldens) moved. The content repo's `package-format-v31.md` also gains the numeric-enum rows (type table, widget table) and § 8.4 now says the decision is stored.

- **A2:** the retired `S` ids are noted in the comment above `MigrationAreaSentences` in `tests/V31Source/V31Contract.cs` and in the content README beside the retired `A` ids. S09-013 (S09-002's words) is left, as D7 says: it is quoted only in `refusal-sentences.md` and the content repo's `sentences.json` and table, and no code says it.

- **A3:** every case passed as built, so `ToPlain` is unchanged and no `ToPlain` golden or operation vector moved; one operation vector was added (`has_word` over `plain` of a table, in `has_word.json`: 608 cases, 156 in operation-goldens), and the `plain` table vector's description now says the cells are separated by a space. An empty cell leaves two spaces (`Spa  in`), still a separation.

- **A4:** the off-by-one was in the schema budget (`FormatTypes.SchemaBudget`): `Walk.Full` spent one unit on the reference at the root of what it expanded (a format reached by its name, or a file that is only a `$ref`), so a format of exactly 10,000 schemas that A03-011 accepts by file was past the budget by name. The fix is narrow: only that root reference (transitively, an alias of an alias) spends nothing (`Shallow`); inner references count as before, so the A03-011 case is unchanged. For the owner: publish still counts each inner reference as a schema where the run does not, so publish is stricter than the run for a format heavy in inner references (as before this task). A07-013's case: three loops deep (`standards`, `again`, `third`; the call in `third` passes `item.item.value.item`); the valid side keeps the plain body (the sides differ by one edit), its sentence is unchanged; the function's input is the folder item's shape (`id`, `value`) inline and the case's README text says the route. The content repo's `A07-013` files moved, nothing else.

- **B1:** `DialectRulesTests.EachSentenceMethod_SaysItsRow` builds an enum argument as the enum's first value (`Break`, the first wording); the second wording is asserted in full and through `AssertSentence` in `LineEndingWarningTests`. Part 05 § 2.6 and chapter 5 gain a paragraph after the line-ending rules saying that beside a block read the warning says only to leave a blank line, and why (ruling 1).

- **B2:** *For the owner:* the real composer (Step 1) shows `{{~` removes the spaces and tabs before it only, never the line ending above it: `Sincerely,⏎{{~ profile.signature }}` composes `Sincerely,⏎Dr A. Sample`, so the ruling's first example does not join the lines and stays the `BesideABlockRead` warning (S05-065, "leave a blank line"), not a refusal. The four shapes compose to: `Sincerely,⏎{{~ x }}⏎` → `Sincerely,⏎X⏎`; `{{ x ~}}⏎Sample Oncology Clinic⏎` → `XSample Oncology Clinic⏎` (refused S05-067); `Dear {{# c ~}}⏎{{ x }}⏎` → `Dear X⏎` (refused S05-066); `⏎  {{~ x }}⏎` → `⏎X⏎` (accepted). A prompt may not read the profile (S05-021) and a deliverable with the two joining shapes no longer publishes, so the test composes the consult draft (a `markdown_block`) in a prompt, which is not judged; the trim is Scriban's either way. A `\` the parse reads as a hard line ending is no text beside the read either, so `{{ profile.signature }}\` above a line of text is D2's warning, where it was S05-067 and the migration separated it (`⏎⏎\`). D4 covers two shapes: a read D3 joins to its text, and a read whose `~}}` (on it, or the last tag stepped over after it; or ending the text before it) would remove a line ending the separation writes (`{{ r ~}} (dictated)` would become `{{ r ~}}⏎⏎ (dictated)`, a single line ending once rendered); both are left as written, with no blank line beside their line either (`Sincerely,⏎{{ r ~}}⏎Clinic` is left whole), and listed in `WithBlockReadsSeparated`'s fourth list, `Joined`; a joined read takes the tilde reason over the block-breaking one. A10-094's contract row is written as a choice (`<… | …>`), as S05-065's is. `RefusalPackagesTests.SaidBy` now passes an enum its first value: since B1 it threw on S05-065's `LineEndingKind`, failing three census tests. Step 5: none. Run over `FX/vendored`, `FX/fixture-packages`, `FX/migrated` and `FX/hand-edits` (every `.md` body, every output tag taken as a block read), the two checks find no hard line ending beside a line of only block reads and no read a `~` joins; the only `~` on a tag in those bodies is `example-macros`' (and `example-macros-warnings`') `prompts/patient_line.md`, `{{~ if … ~}}` / `{{~ end ~}}` in a prompt, never judged. No golden or report moved.

- **B3:** a rendered node's text is read as a reply is (`PlanFormats.Read`, then `Validate`), for every format; a text that fails for another reason than a line ending fails the node with `Node '<id>' rendered a text that isn't <format>.` (no A-id: a rendered node's format is a text format, so it does not arise). Only an untyped write with no path and no literal head (an interpolated string) is refused in a `plaintext` deliverable: a path that failed typing (a macro, an unknown name) is said where it is read, and S05-047's conformance case would have said both. `TheSameReadThroughARenderer_IsAccepted` reads `node.plan.value | renderer.plan_text`, since a renderer refuses an untyped head (S05-026). The union hole was real (an object member `anyOf [markdown_block, plaintext]` read in a `plaintext` deliverable published unchecked; an input or an agent's format cannot be a union): closed the same way, a union with a Markdown member at any depth, said as `(no single format)` too; a union of data (`string | number`) is still accepted in `plaintext`. No fixture, vendored package, conformance case or golden moved. The content repo's `package-format-v31.md` and the conformance README carry the twins (A10-052's third form, part 02 § 5, § 6.4's `plaintext` row).

- **C1:** the delay is one statement for both cadences, so the slow poll waits on the clock too. `SteppedClock` lives beside `StillClock` in `History31PageTests.cs` and gains `PendingTimers` (timers with a due time): the page starts its delay after the load, so a test advances only once a timer waits (an `Advance` before it would be lost). The rewritten test steps four polls (fetches 2 to 5), then asserts the two row listings. `FastPoll` (20 ms) is a test constant; the other poll tests stay on `FixedClock` in real time.

- **C2:** the page reads the engine once, where it already did for the build label (`previews31 = engine?.Admits(31)`), so a failed or null read is "not admitted". `Public/Engine` serves `AcceptedSpecVersions` and `PreviewSpecVersions` under the names `EngineView` binds (case-insensitive); `EndpointUrlTests` pins the binding. The card's Signature caption goes with the previews. Part 09 § 7.1 and the content repo's § 6.10.7 say it.

- **C3:** only `TryPromptOnceAsync` reads `AgentAttempt.Of` (the 31 activity's seam), so no 5-30 path moves. A 401 or 403 `ClientResultException` is `Failure("error")` (no wait, no `retry-after` read); the record's retry error is `5xx` as for any `error`, no record value added. A bare `HttpRequestException` with a 403 status code still propagates (the existing test pins it; the SDK's 401/403 arrive as `ClientResultException`). The orchestrator test stubs the outcome the classifier gives for a 401 (`AgentAttempt.Of`), since its fake agent works at the outcome level; the activity test covers the exception path. `engine-v31.md`'s mapping table says it; content repo commit 6808197 carries the twin.
