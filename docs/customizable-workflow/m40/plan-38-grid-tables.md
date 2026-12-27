# specVersion 32 documents on `Pipeline32`, with grid tables that never drop or repeat a line Implementation Plan (Milestone 40, area 17, third pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-27 in planning. It is not approved.** A first draft held all of area 17 in one plan. The owner ruled its fifteen open points (R729 to R743), and R729 cut the area into three pull requests; this is the third. An independent reviewer, who did not write the draft, then read it against the sources and made its own measurements of the Markdown library and the PDF library; its findings are applied, and the owner ruled the nine points it raised (R744 to R752). The newest Markdig was then measured for R745. The section *Revisions* at the end lists what changed.

## Context

Area 17 is the last area of slice 5 (#1609); it is three pull requests (R729). This plan follows `plan-36-publish-rules-and-empty.md` and `plan-37-delivery-row-and-messages.md`. Area 04 built a 32 pipeline with grid tables for checking the converter's output only (R377; `plan-05-converter-word.md`, `plan-06-converter-service.md`), and its converters write a grid table wherever a table has a span (R299, R388). Until this plan a 32 document that places such a table shows its rules as text.

Its branch is written as `m40-area-17c`, into `m40-build`; the name is not checked against factoryctl. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**What it holds:** `Pipeline32` for a 32 job's documents (R377, R740); the rule that the pipeline never drops or repeats a line (R745); the PDF walker drawing spans and blocks in a cell; `plain()` 2.0.0 (R750); the Web's three call sites passing the job's own spec version (R751).

**Not this plan's:** everything in plans 36 and 37. **Slice 6:** areas 18 to 20. Nothing below 32 changes.

**Goal:** a 32 job's documents are parsed and drawn with grid tables, on the page and on the screen alike, and no text is ever lost, repeated or drawn off the page because of one.

**Architecture:** the pieces are written first and reached by no job, the contracts pushed and not pinned, then one task switches them on (R331, R332). Markdig stays at 0.41.3. Before a 32 document is parsed, one function decides whether grid tables are used for it: they are used only when the words the document renders with them equal the words it renders without them. A table the PDF library cannot lay out inside the page is drawn in stacked form.

**Tech Stack:** .NET 10, Markdig 0.41.3, PDFsharp-MigraDoc 6.2.4, PdfPig 0.1.15 (tests), xUnit, bUnit. No new package, and no package's version changes.

**Spec:** `design-32/02-formats-and-inputs.md` § 1.5 (the paragraph "The Markdown pipeline", with R745); `input-kinds.md`, § The converter; `design-rulings.md`, R25, R299, R331, R332, R377, R388, R683, R729, R740, R745, R750, R751; `plan-05-converter-word.md`, `plan-06-converter-service.md`, `plan-13-catalogues-and-using.md`, `plan-21-formatter.md`, `plan-01-scaffold.md`.

## Measured and read for this plan (2026-12-27)

### The Markdown library

Two throwaway projects, with 31's thirteen extensions in order and `UseGridTables()` after `UsePipeTables()`; fictional text only: the reviewer's, `/home/factory/Projects/M40/scratch-area17-review/md/`, and the planning one, `/home/factory/Projects/M40/scratch-area17/markdig-latest/`, which ran the same cases on Markdig 0.41.3 and on the newest stable, 1.8.0.

| Case | 0.41.3 | 1.8.0 |
|---|---|---|
| "Dose:" / `+----------+` / "Metformin 500 mg twice daily" / "Review in 6 weeks" | the dose line appears twice, in the HTML and in `plain()` | once |
| "Plan:" / `+----+` / "1. Start drug" / "2. Review" | "Start drug" appears twice | once |
| a line `+-`, or `+---`, then a text line | the text line appears twice | once |
| the same inside a block quote or a list item | twice | once |
| `+---+---+` / `| a | b | c |` / `+---+---+` | "c" is lost | "c" is lost |
| the same inside a block quote | lost | lost |
| a body row with more cells than the rule, the same length as the rule | one spanning cell, its pipes kept as text; nothing lost | the same |
| a well-formed table, with a header rule of `=`, a column span, a row span | a table; nothing lost | the same |
| 500 generated texts mixing ordinary lines with lines of `+ - = | :`, grid tables **off** | 0 with a word lost or repeated | 0 |
| the same 500, grid tables **on** | 66 faulty: a word lost in 28, repeated in 42 | 24 faulty: lost in 24, repeated in 0 |
| 200 generated well-formed tables, some with a column span | all 200 are tables; 0 faulty | the same |
| the 700 texts with grid tables off: output equal between the two versions | | 699 of 700 |

- **The newest version cures the repeated line and not the lost text.** So a guard is needed on either version.
- **The version is not changed.** One Markdig serves every spec version, and with grid tables off the two versions already differ on 1 of 700 generated texts, so an upgrade would move 31's and older jobs' bytes. It is also a new major version whose release notes were not read (they are on the project's site; only a package restore was allowed).

### The guard that was chosen, and the one that was not

| Guard | What it does | Measured |
|---|---|---|
| **Comparison (chosen)** | Render the document twice, with and without grid tables; take the words of each (runs of letters and digits in the rendered text); use grid tables only when the two multisets are equal | 500 texts: 0 faulty, grid tables turned off for 66 of them (0.41.3). All 200 well-formed tables kept. Inside a block quote, a list and a code fence: correct. About 33 ms for a 49,000-character document |
| Pattern (not chosen) | Before parsing, put a backslash before a rule line that no well-formed table follows | 500 texts: 0 faulty, and 200 tables kept. But inside a block quote the repeat and the loss both survive, and inside a code fence it writes a visible backslash |

- **Why the comparison holds:** with grid tables off, no text of the 700 lost or repeated a word. So a document whose words are the same both ways has lost and repeated none.
- **What it costs:** when any part of a document trips it, the whole document is parsed without grid tables, and a real grid table in it is shown as its typed characters, as at 31. Nothing is lost.
- **What it does not see:** a line of punctuation alone; a change of order. Neither fault was observed.

### The PDF library (the reviewer's measurements, MigraDoc 6.2.4 with the repository's fonts and margins)

| Fact | Result |
|---|---|
| A row with 90 lines in one cell | the row is not split; its text runs below the page. A test that only looks for the words still finds all 90 |
| A row-span group of 12 rows at a page break | moved whole to the next page. A group taller than a page overflows the same way |
| A long unbreakable word in a 2 cm column | overprints the next cell |
| A table in a cell; a column span; two paragraphs in a cell | each draws |
| A grid table's column widths | Markdig sets a width for every column from the rule's dashes, and the walker lets a declared width win (`ConsultDocumentPdf.cs:506-507`) |

### Read

| Fact | Basis |
|---|---|
| `ConsultMarkdown.For` gives `Pipeline31` from 31 up. A shared test holds it today: `Assert.Same(Pipeline31, For(32))` | read, `ConsultMarkdown.cs:71`; `tests/ConsultMarkdownTests.cs:71` |
| The PDF walker's standard path is chosen by `ReferenceEquals(pipeline, Pipeline31)` | read, `Email/ConsultDocumentPdf.cs:154` |
| The walker draws a table's cells as one paragraph each | read, `ConsultDocumentPdf.cs:482-610` |
| `MarkdownEscape` is rule-based: it puts a backslash before every ASCII punctuation character, so `+`, `-`, `=` and `|` are already escaped. Only its comment names a pipeline. Measured: `\+---+` followed by a text line opens no table and repeats nothing | read, `V31/Templates/MarkdownEscape.cs:31-52`; `input-kinds.md:127`; measured by the reviewer |
| In code, only `PlainConversion.cs:29` and `MarkdownLineEndings.cs:66, 319` name the pipeline | searched by the reviewer |
| `plain()`'s version is `PlainConversion.Version` and `V31/LockCompiler.cs:29`. Every lock writes all four machinery builtins (`LockCompiler.cs:125-127`), so every 32 lock moves when the version does. `Toolchain.cs:44-50` holds library assembly versions, which adding an extension does not change | read by the reviewer |
| `plain()` as the library writes a table: cells joined by one space; two paragraphs in one cell run together ("p1p2"); a paragraph after a table joins the table's last line ("a b after") | measured twice, on both versions |
| Three Web call sites pass the constant 31 to the preview: `Shared/Create31/RunView31.razor:68` and `Shared/Create31/MarkdownInput.razor:28` (through `V31.PublishedStamp.SpecVersion`), and `Shared/Profile/LetterDetailsCard.razor:119` (`PreviewSpecVersion = 31`) | read by the reviewer |
| The Web's content policy allows inline style, so a column's `<col style="width:…">` is honoured | read, `staticwebapp.config.json:22` |
| No fixture, test or contract file holds a line that begins `+-`, `+=` or `+:` | searched twice |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md`, the whole `docs/customizable-workflow/package-format-v31/` folder.
- **The freeze:** nothing under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes. `V31FrozenTests` holds it. 31's channel passes 31 to the PDF maker (`Api/V31/DeliveryChannels.cs:216`), so nothing it reaches changes.
- **31's three log lines stay as they are, on one condition (R683):** real patient data is not processed until R250's step is done and no 31 job can start (part 08 §§ 8 and 13; part 09 § 10). The one log line this plan adds holds a job id and a deliverable's key, and no text and no hash.
- **What is kept, from part 08, word for word:**
  - "`kept` means 'the value cannot hold free text'. It does not mean 'the value says nothing about the patient'." (§ 7.1)
  - "The record as a whole is handled as patient data for its life." (§ 7.1)
  - "Retained text is never in a row: it is in the job's text blobs, and the row holds a hash." (§ 1.1)
  - "The sweep deletes text blobs and never rewrites a row." (§ 7.5)
  - "A hash of a small value is patient data. A hash of a boolean, a date, a number or an enum can be reversed by trying every value." (§ 7.3)
  - "No kept value and no per-leaf hash is sent to telemetry." (§ 8)
- **32's document pipeline never drops or repeats a line (R745).** A test holds it on the measured texts and on generated ones.
- **No text is drawn off the page.** A test compares each word's box with the page's body area.
- **The screen and the page use one pipeline for one document (R751).**
- **Nothing below 32 changes:** `For(31)` and below, every 31 and 5 to 30 PDF, every 31 golden.
- **Shared code changes only where this plan names it** (D11), each with its guard test.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.
- **Contracts are pushed and not pinned until the switch.** `PlainConversion.Version`, V32's `LockCompiler.cs` and any constant tied to `constants.json` change only in the switch task.
- **The Web changes only what R751 allows:** which spec version three call sites pass. No view's markup changes.
- **Fictional inputs only.**

## The pipeline for a document (R745)

```csharp
public static class ConsultMarkdown
{
    public static readonly MarkdownPipeline Pipeline32;   // plan-05's: Pipeline31's extensions, GridTable after PipeTable
    // The pipeline for one document of a job or package of specVersion.
    // Below 32: For(specVersion), as today. From 32: Pipeline32, unless the words the text renders
    // with it differ from the words it renders with Pipeline31; then Pipeline31.
    public static MarkdownPipeline ForDocument(int specVersion, string markdown);
    internal static bool GridTablesAreSafe(string markdown);
}
```

- **The words** of a rendering are the runs of letters and digits in its HTML with the tags taken out. Two renderings agree when they hold the same words the same number of times.
- **Every place that parses a 32 document calls `ForDocument`:** the PDF maker, the Web's preview, 32's `PlainConversion` and 32's `MarkdownLineEndings`. `For(int)` stays for code that has no text in hand, and from 32 gives `Pipeline32`; a test lists the callers and holds that none of them parses a document with it.
- **When grid tables are turned off for a document,** the engine writes one log line: the job id and the deliverable's key, no text, no hash. The clinician is not told in Milestone 40; the document looks as it would at 31 (R754).
- **A converter's own tables must pass.** A property test runs `plan-05`'s table writer over generated tables with spans and holds that `GridTablesAreSafe` is true for each. If the writer's own output trips the guard, **block**.

## The PDF walker

| What | Drawn |
|---|---|
| A column span, a row span | `MergeRight`, `MergeDown` |
| Blocks in a cell: paragraphs, a list, a line break, a table in a cell | each drawn inside the cell (R299, R388) |
| A header row ruled with `=` | a heading row |
| A grid table's column widths | from the rule's dashes, as Markdig gives them: `plan-05`'s writer decides the PDF's widths |
| **A table the library cannot lay out inside the page:** a row taller than the body area, a row-span group taller than the body area, or a word wider than its column | **the whole table is drawn stacked:** each row as a short block, each cell a paragraph led by its column's heading where there is one. Nothing is drawn off the page and nothing is left out |
| A pipe table | as today |

- **How the walker knows:** after the document is prepared, it reads each table's laid-out boxes against the body area; a table that fails is drawn again stacked. If MigraDoc gives no way to read them before rendering, **block**.
- **The standard path** is chosen by `specVersion >= 31`, not by the pipeline's identity, so a 32 job is never drawn by the 5 to 30 path, whichever pipeline `ForDocument` gave.

## `plain()` 2.0.0 (R750)

- **32's `PlainConversion` writes a table itself:** the cells of a row joined by one space; two blocks in one cell by a line break; rows by a line break; and a line break after the table. So "p1" and "p2" in one cell come out as two lines, not "p1p2", and a paragraph after a table starts its own line.
- **Everything else is the library's plain-text writer,** as at 1.0.0. A pipe table's text changes only by the line break after it; a test states exactly what.
- **It uses `ForDocument`,** so a text that trips the guard gives 1.0.0's text for that document.
- **No fixture's prompt moves:** none holds a table that `plain` is applied to (`sent-before.json` of `plan-13` is the proof at the switch).

## The Web's three call sites (R751)

| Call site | Today | After |
|---|---|---|
| `Shared/Create31/RunView31.razor:68` | 31, through `V31.PublishedStamp.SpecVersion` | the job's own spec version |
| `Shared/Create31/MarkdownInput.razor:28` | the same | the package's own spec version |
| `Shared/Profile/LetterDetailsCard.razor:119` | `PreviewSpecVersion = 31` | unchanged in this plan: it previews no job and no package (R757) |

- `MarkdownPreview.Render(text, specVersion)` calls `ConsultMarkdown.ForDocument`, so the screen turns grid tables off for the same documents as the page.
- A column's width reaches the screen as `<col style="width:…">`.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | `For(32)` gives `Pipeline32`; `ForDocument` decides for one document; nothing below 32 changes | R377, R740, R745 |
| D2 | Markdig stays at 0.41.3 | measured; judgement |
| D3 | The guard is the comparison of words, for the whole document | R745; measured |
| D4 | One log line when grid tables are turned off for a document; no text, no hash | R683's rule; judgement |
| D5 | `MarkdownEscape` is not changed; `markdown_escape` stays 1.0.0 | the review's finding 3 |
| D6 | `plain_conversion` is 2.0.0 at 32, with its own writer for a table | R750 |
| D7 | The walker draws spans and blocks in a cell; a table that cannot be laid out inside the page is drawn stacked | R299, R388; finding 2; judgement for "stacked" |
| D8 | A grid table's PDF widths are the rule's | finding 5 |
| D9 | The walker's standard path is chosen by spec version | read, `ConsultDocumentPdf.cs:154` |
| D10 | Two Web call sites pass the job's or package's spec version; the Profile card is left | R751; R757 |
| D11 | Shared code changed: `PackageFormat/ConsultMarkdown.cs` (`Pipeline32` is `plan-05`'s; `For`, `ForDocument`); `Email/ConsultDocumentPdf.cs` (the walker, the standard path, `ForDocument`); `Web/Shared/WorkflowEditor/MarkdownPreview.cs`; the two Create views. Guards: `Pipeline31_IsUnchanged` (`plan-05`), `Pdf30GoldenTests`, the 31 PDF tests, `V31FrozenTests` | read |

## Owner actions (not tasks)

1. After the switch on dev: publish the dev packages again (every 32 lock moves), and delete the dev 32 records written before it.
2. After the deploy, on dev: send one fictional Word file with a merged-cell table through a raised fixture; read the table on the screen and in the PDF, and check they agree.

## Review Focus

1. **A line dropped or repeated** → `TheMeasuredTexts_LoseAndRepeatNothing` (the reviewer's exact texts, in a document, a block quote and a list item); `GeneratedTexts_LoseAndRepeatNothing` (5,000 from a fixed seed).
2. **Text off the page** → `EveryWordOfEveryCell_IsInsideThePagesBody`, with the named cases `ARowTallerThanAPage`, `ASpanGroupTallerThanAPage`, `AWordWiderThanItsColumn`.
3. **The screen and the page disagreeing** → `TheScreenAndThePage_UseOnePipeline_ForTheSameDocument` (the same text through `MarkdownPreview.Render` and the PDF maker: both with a table, or both without).
4. **31 and 5 to 30 changed by accident** → `For32_IsPipeline32_AndFor31_IsUnchanged`; `Pdf30GoldenTests`; `A31Note_DrawsAsBefore`; `V31FrozenTests`.
5. **A converter's table turned off by the guard** → `EveryTableTheWriterMakes_KeepsGridTablesOn`.

---

### Task 1: The contracts, pushed and not pinned

**Files:**
- `external/consultologist-package-format` (`m40-build`): `v32/constants.json` (`markdig.extensions`: fourteen names, `GridTable` after `PipeTable`; `plain_conversion` 2.0.0), `package-format-v32.md` (the rule that grid tables are used for a document only when its words agree both ways; `plain()` for a table), `v32/conformance/`: a family of `plain` vectors with a grid table, a pipe table, two blocks in a cell and a text that trips the guard; a family of document vectors (a text and whether grid tables are used for it), holding the measured texts
- Create: `tests/Golden/Pdf32/` (page-text goldens for a grid table: plain, spans, a list in a cell, the stacked form) and `tests/Consultologist.Web.Tests/Golden/Preview32/` (HTML goldens for the same texts), as part 02 § 1.5 asks; `tests/Fixtures/V32Delivery/_contracts/` (deleted in Task 5)

- [ ] **Step 1:** Write and push; no pin moves. Full suite. Commit.

### Task 2: `ForDocument`, written and called by nothing

**Files:**
- Modify: `src/Consultologist.PackageFormat/ConsultMarkdown.cs` (`ForDocument`, `GridTablesAreSafe`; `For` is not changed in this task)
- Test: `tests/ConsultMarkdownDocumentTests.cs`

- [ ] **Step 1:** Tests: `Below32_ForDocument_IsFor`; `TheMeasuredTexts_LoseAndRepeatNothing` (each row of the measured table, alone, in a block quote and in a list item: the dose line once, "c" present); `GeneratedTexts_LoseAndRepeatNothing` (5,000 texts from a fixed seed, mixing ordinary lines with lines of `+ - = | :` and well-formed tables); `AWellFormedTable_KeepsGridTablesOn` (a header rule, a column span, a row span); `ATextInACodeFence_IsLeftAsItIs`; `EveryTableTheWriterMakes_KeepsGridTablesOn` (`plan-05`'s writer, 2,000 generated tables); `AFiftyThousandCharacterDocument_IsDecidedInUnderOneSecond`. Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit.

### Task 3: The walker draws a grid table, reached by no job

**Files:**
- Modify: `src/Consultologist.Api/Email/ConsultDocumentPdf.cs` (`AppendTable`, `AppendCell`; the check of each table's boxes against the body area and the stacked form; the standard path by spec version). A document parsed with `Pipeline31` holds no span and no block in a cell, so no 31 or 5 to 30 PDF changes
- Test: `tests/Pdf32GridTableTests.cs`, parsing with `Pipeline32` directly

- [ ] **Step 1:** Tests, each on a fictional table: `AColumnSpan_IsOneMergedCell`; `ARowSpan_IsOneMergedCell`; `ACellWithAList_DrawsTheList`; `ACellWithTwoParagraphs_DrawsBoth`; `ATableInACell_IsDrawnInsideIt`; `AHeaderRow_RuledWithEquals_IsAHeading`; `TheColumnWidths_AreTheRules`; `APipeTable_IsDrawnAsBefore`; `EveryWordOfEveryCell_IsInsideThePagesBody` (PdfPig: each word's box against the page's body area); `ARowTallerThanAPage_IsDrawnStacked_AndEveryWordIsInside`; `ASpanGroupTallerThanAPage_…`; `AWordWiderThanItsColumn_…`; `TheStackedForm_LeadsEachCellWithItsHeading`; `TheFooter_StillMovesNoWord_OnAPageWithATable` (`plan-37`'s footer); the goldens of Task 1; `The30Golden_IsUnchanged`; `A31Note_DrawsAsBefore`. Run: fail.
- [ ] **Step 2:** Implement with MigraDoc's `MergeRight` and `MergeDown` and cell elements. If MigraDoc gives no way to read a table's laid-out boxes before rendering, **block**. Full suite. Commit.

### Task 4: 32's text code and the Web take the document's pipeline, still at 31's

**Files:**
- Modify: `src/Consultologist.PackageFormat/V32/PlainConversion.cs` (a parameter for the pipeline chooser, `For` until Task 5; its own writer for a table behind `bool tableWriter`, `false` until Task 5), `V32/Templates/MarkdownLineEndings.cs` (the same parameter); `src/Consultologist.Web/Shared/WorkflowEditor/MarkdownPreview.cs` (`Render(text, specVersion)` calls `ForDocument`, which for a version below 32 is `For`); `Shared/Create31/RunView31.razor` and `MarkdownInput.razor` (pass the job's and the package's own spec version; for a 31 job that is 31, so nothing a 31 job shows changes)
- Not changed: `V32/Templates/MarkdownEscape.cs` (D5); `Shared/Profile/LetterDetailsCard.razor` (R757)
- Test: `tests/V32Logic/PlainConversionTests.cs`, `tests/V32Templates/…`, `tests/Consultologist.Web.Tests/`

- [ ] **Step 1:** Tests: `EscapedText_ReadsBackAsItself_UnderPipeline32` (20,000 texts from a fixed seed, as `plan-05`'s D5, with `+`, `-`, `=`, `|` and line starts weighted: the property holds with no change to the escape); `AGridTable_ToPlain_IsItsCellsText_OneRowALine`; `TwoBlocksInACell_AreTwoLines`; `AParagraphAfterATable_StartsItsOwnLine`; `APipeTable_ToPlain_DiffersFrom1_0_0_OnlyByTheLineAfterIt`; `ATextThatTripsTheGuard_ToPlain_IsAsAt1_0_0`; `ABodyWithAGridTable_KeepsItsLineEndings`; bUnit: `TheRunView_PassesTheJobsSpecVersion`, `TheMarkdownInput_PassesThePackagesSpecVersion`, `A31Job_DrawsAsBefore`. With the parameters at their Task 4 values every existing test is unchanged. Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit.

### Task 5: The switch

**Files:**
- Modify: `src/Consultologist.PackageFormat/ConsultMarkdown.cs` (`For`: 32 and above gives `Pipeline32`; `Extensions32`); V32's `PlainConversion.cs` (`Version` 2.0.0; the chooser is `ForDocument`; the table writer on), `V32/LockCompiler.cs` (the builtin's version), `V32/Templates/MarkdownLineEndings.cs`; `Email/ConsultDocumentPdf.cs` (asks `ForDocument`); `tests/ConsultMarkdownTests.cs:71` (the shared test that today asserts `For(32)` is `Pipeline31`)
- The package-format pin moves; `_contracts/` deleted
- Regenerate: every 32 `lock.json` and what hashes it; the 32 conformance export

**What moves, and nothing else:**
- every 32 `lock.json` and `lockHash`, by `plain_conversion` 2.0.0, which every lock writes; `publish.json` where it names the lock; the record's versions for a 32 job;
- `v32/constants.json`'s `markdig.extensions`;
- the two new conformance families.
- **Does not move:** any rendered text, prompt, `inputHash` or deliverable in the fixtures (none holds a line that begins a grid table, and none applies `plain` to a table); `sent-before.json` (`plan-13`); `markdown-escape-vectors`; any 31 file; any 31 or 5 to 30 PDF; `Toolchain.cs`. A moved prompt or render is a **block**.

**Earlier plans' tests this task turns:** the shared `tests/ConsultMarkdownTests.cs:71`, and `plan-05`'s test that `For(32)` gives `Pipeline31`; `plan-21-formatter.md`'s lock goldens; `plan-32-rerun-comparison.md`'s fixtures if they pin `versionsRan` (a rerun across this switch reports `engine_version`, by R690); the Web's preview tests at 32.

- [ ] **Step 1:** Write the failing tests: `For32_IsPipeline32_AndFor31_IsUnchanged`; `NoCaller_ParsesADocument_WithFor` (the callers listed); `TheScreenAndThePage_UseOnePipeline_ForTheSameDocument` (a well-formed table: both draw it; the dose text: neither does, and the dose line is there once in both); `A32JobsPdf_DrawsAGridTable`; `EveryFixture_RendersTheSameText`; `WhenGridTablesAreTurnedOff_OneLogLine_WithNoTextAndNoHash`.
- [ ] **Step 2:** Wire, move the pin, regenerate; read the diff against the list.
- [ ] **Step 3:** Full build and suite; `.github/scripts/run-e2e.sh`. Open the pull request into `m40-build` with the runbook's body. Under *Goldens to review*: each PDF page-text golden and each preview golden beside its text.

---

## Carried

- **Slice 6, area 18:** the bulk publish door republishes every 32 package after this switch (every lock moved).
- **Area 19:** Create and History at 32 use `ForDocument` through the two call sites; the Profile card's preview version (R757).
- **Area 20:** Owner action 2 joins the dev run. Whether a clinician is told when grid tables were turned off for a document (R754) is looked at again with the first real converted files.
- **Later:** a Markdig newer than 0.41.3 is weighed for every spec version together, with its release notes read; the guard stays whatever the version, since 1.8.0 still loses text.

## Points ruled after the revision (R753 to R755 and R757, 2026-12-27)

1. **R753.** Markdig stays at 0.41.3, and the guard is a comparison: a 32 document uses grid tables only when the words it renders with them equal the words it renders without them. It replaces the guard R745 described. Measured: 0 faulty of 500 generated texts on either version, and 200 well-formed tables still tables.
2. **R754.** When the guard trips, the whole document goes without grid tables, with one log line and nothing said on screen. To be looked at again with the first real converted files.
3. **R755.** A table that does not fit the page is drawn stacked: each row a short block, each cell a paragraph led by its column's heading.
4. **R757.** The Profile card's letter preview stays at 31 until area 20.

## Verification (end to end)

1. `dotnet build Consultologist.sln`, the suite without E2E, and `.github/scripts/run-e2e.sh` are green.
2. The switch's golden diff holds only its "what moves" list.
3. On dev, Owner action 2.

## Not verified while planning (the builder reports, and stops where noted)

- Anything on 32's shape. `Pipeline32` was measured as `Pipeline31`'s thirteen extensions with `UseGridTables()` after `UsePipeTables()`, without the link-scheme extension; `plan-05`'s own builder may differ.
- Whether `plan-05`'s table writer's output always keeps grid tables on. **Block** if not (Task 2).
- Whether MigraDoc lets the walker read a table's laid-out boxes before rendering. **Block** if not (Task 3).
- A nested table across a page break; the footer with tables through the encrypted render.
- Whether `MarkdownLineEndings` needs the same pipeline as the renderer for a document that trips the guard, or only any pipeline that finds the same line breaks.
- Whether a newer Markdig than 1.8.0, or its release notes, change the picture; only 0.41.3 and 1.8.0 were measured, on generated texts.
- Which existing Web render tests build a 32 job.
- The generated texts are synthetic. No real model reply, pasted note or converted file was measured.

## Revisions (2026-12-27, after the owner's rulings, the independent review and the measurement of the newest Markdig)

| Finding or ruling | Handled |
|---|---|
| R729 | Cut from the draft's Part C; one switch |
| R740, R745; O1 | The draft accepted that text which looks like a grid table becomes one. Measured: that repeats a line or drops text in some cases. Now a document uses grid tables only when its words agree both ways; the version of Markdig is not changed; both guards and both versions are in the measured tables |
| R750; O6 | 32's `plain()` writes a table itself |
| R751; finding 1 | Two Web call sites pass the job's or package's version; the third is R757; a test that the screen and the page agree |
| Finding 2 | The page test compares each word's box with the body area; three named cases; the stacked form |
| Finding 3 | `MarkdownEscape` is not changed; the property test stays |
| Finding 4 | The lock moves by `plain_conversion`, in `LockCompiler.cs` and `PlainConversion.Version`; `Toolchain.cs` does not change |
| Finding 5 | A grid table's widths are the rule's, stated and tested |
| Finding 6 | The shared test at `tests/ConsultMarkdownTests.cs:71` is named; the Spec cites part 02 § 1.5; PDF and Web goldens are added without condition |
