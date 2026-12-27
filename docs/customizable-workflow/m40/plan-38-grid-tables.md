# specVersion 32 documents on `Pipeline32`, with grid tables that never drop or repeat a line Implementation Plan (Milestone 40, area 17, third pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-27 in planning. It is not approved.** A first draft held all of area 17 in one plan. The owner ruled its fifteen open points (R729 to R743), and R729 cut the area into three pull requests; this is the third. An independent reviewer, who did not write the draft, then read it against the sources and made its own measurements of the Markdown library and the PDF library; its findings are applied, and the owner ruled the nine points it raised (R744 to R752). The newest Markdig was then measured for R745. A second independent reader, who wrote none of it and saw no earlier review, read it on 2026-12-27 and measured the guard again; it found the guard of R753 blind to text made of symbols, and the owner ruled its points (R857 to R860). The section *Revisions* at the end lists what changed.

## Context

Area 17 is the last area of slice 5 (#1609); it is three pull requests (R729). This plan follows `plan-36-publish-rules-and-empty.md` and `plan-37-delivery-row-and-messages.md`. Area 04 built a 32 pipeline with grid tables for checking the converter's output only (R377; `plan-05-converter-word.md`, `plan-06-converter-service.md`), and its converters write a grid table wherever a table has a span (R299, R388). Until this plan a 32 document that places such a table shows its rules as text.

Its branch is written as `m40-area-17c`, into `m40-build`; the name is not checked against factoryctl. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**What it holds:** `Pipeline32` for a 32 job's documents (R377, R740); the rule that the pipeline never drops or repeats a line (R745), held by a guard that compares characters (R857); the PDF walker drawing spans and blocks in a cell, and every table at 32 that does not fit drawn stacked (R755, R858); `plain()` 2.0.0 (R750); the Web's three call sites passing the job's own spec version (R751).

**Not this plan's:** everything in plans 36 and 37. **Slice 6:** areas 18 to 20. Nothing below 32 changes.

**Goal:** a 32 job's documents are parsed and drawn with grid tables, on the page and on the screen alike, and no text is ever lost, repeated or drawn off the page because of one.

**Architecture:** the pieces are written first and reached by no job, the contracts pushed and not pinned, then one task switches them on (R331, R332). Markdig stays at 0.41.3. Before a 32 document is parsed, one function decides whether grid tables are used for it: they are used only when the characters the document renders with them equal the characters it renders, without them, once its table regions' rules and cell pipes are taken out (R857). At 32 any table, grid or pipe, that the PDF library cannot lay out inside the page and inside its cells is drawn in stacked form (R858); below 32 the walker draws as today.

**Tech Stack:** .NET 10, Markdig 0.41.3, PDFsharp-MigraDoc 6.2.4, PdfPig 0.1.15 (tests), xUnit, bUnit. No new package, and no package's version changes.

**Spec:** `design-32/02-formats-and-inputs.md` § 1.5 (the paragraph "The Markdown pipeline", with R745); `input-kinds.md`, § The converter; `design-rulings.md`, R25, R299, R331, R332, R377, R388, R683, R729, R740, R745, R750, R751, R753 to R758, R857, R858; `plan-05-converter-word.md`, `plan-06-converter-service.md`, `plan-13-catalogues-and-using.md`, `plan-21-formatter.md`, `plan-01-scaffold.md`.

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

### The guards that were tried, and the one that is used (R857)

| Guard | What it does | Measured |
|---|---|---|
| Comparison of words (R753; **replaced**) | Render the document with and without grid tables; compare the runs of letters and digits | 500 texts of words: 0 faulty. **The second read, 4,000 texts with symbol tokens (`↑ ± → ° ≥ – ++ (+)`): of the 3,295 it passed, 201 had a different count of a symbol.** `| K | 5.9 | ↑↑ |` under a two-column rule drops "↑↑" and it says safe; "HIV:" / `+-` / "(+)" prints "(+)" twice and it says safe. A well-formed table with an ordered list in a cell trips it: "1" is a word without grid tables and a list number with them |
| Pattern (not chosen) | Before parsing, put a backslash before a rule line that no well-formed table follows | 500 texts: 0 faulty, and 200 tables kept. But inside a block quote the repeat and the loss both survive, and inside a code fence it writes a visible backslash |
| **Comparison of characters (R857; used)** | Defined under *The pipeline for a document* | below |

**Measured for R857** (2026-12-27; a throwaway project, `/home/factory/Projects/M40/scratch-second-read/area17/guard/`; Markdig 0.41.3 from the local package cache, no network; generated fictional text; the seeds are in the program):

| Case | Result |
|---|---|
| The second read's three faults: a symbol-only cell dropped, `++ | +++` with a cell dropped, "(+)" printed twice | the guard trips on each |
| "Dose:" / `+-` / "5 mg daily"; a rule line, then `++`, then a text line | trips |
| A well-formed table with `++` and `↑↑` in cells; an ordered list in the first column, and in the second; a bulleted list in a cell; a pipe table; prose that holds a `|` | passes each |
| 8,000 generated texts mixing lines of words, numbers and symbols with rule lines, row lines and `+-` | an independent measure (each character the generator wrote outside rules and pipes is in the rendering as often as it was written, and no line is there more often than in the source) calls 2,256 faulty. The guard trips on 2,253 of them. The other 3 were read by hand: in each a cell's whole text equals another line of the text, which the measure counts as a repeat; nothing is lost or repeated in them |
| The same 8,000: how many the guard passes | 2,304, of which 68 hold a table. It trips on 3,443 texts that the measure calls sound: each holds a rule line that opens no table. Such a document goes without grid tables, which loses nothing |
| 3,000 generated well-formed tables: 2 to 4 columns, 2 to 5 rows, a header rule, column spans, row spans, two paragraphs in a cell, a bulleted list, an ordered list (some starting above 1), a long wrapped cell, a hard break, and a table in a cell | Markdig makes a table of all 3,000. The guard passes 2,932 and trips on 68 |
| Of those, the 2,358 with no table in a cell, checked against what the generator put in the cells | Markdig's rendering holds other characters than the cells in 34: a `+` of a cell's text that stands at a column boundary under a column span is taken as a rule's corner and lost ("+++" becomes "++"), or a hard break's backslash is left as text. The guard trips on all 34, passes none of them, and trips on no table that rendered faithfully |
| The 642 with a table in a cell | trips on 34: in 6 Markdig leaves the inner table's rules as text, in the others a `+` is lost the same way. Not checked against the cells one by one |
| An ordered list in a cell (1,931 tables hold one) | never the cause of a trip |
| One decision on a 50,101-character document with tables | 4.5 ms, on the planning machine, in a release build. Not measured in the browser |

- **Why it holds:** the rendering without grid tables is the pipeline every job uses today, and of the 700 texts of the first measurement it lost and repeated nothing. A document whose characters agree both ways has lost and repeated none.
- **What it costs:** when any part of a document trips it, the whole document is parsed without grid tables (R754), and a real grid table in it is shown as its typed characters, as at 31. Nothing is lost. A stray rule line that opens no table costs the document its grid tables.
- **What it does not see:** a change of order. A list marker or a hard break's backslash that is the whole of a cell.
- **A fault in the library that the guard catches and does not cure:** a `+` in a cell's text at a spanned column boundary. `plan-05`'s writer can avoid it by padding such a cell by one column; that is the writer's, and it is carried to *Carried*.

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
- **No text is drawn off the page or over another cell.** A test compares each word's box with the page's body area and with its own cell's box.
- **The screen and the page use one pipeline for one document (R751).**
- **Nothing below 32 changes:** `For(31)` and below, every 31 and 5 to 30 PDF, every 31 golden. The walker's fit check and its stacked form run only for a document of spec version 32 or more (R858).
- **Shared code changes only where this plan names it** (D11), each with its guard test.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.
- **Contracts are pushed and not pinned until the switch.** `PlainConversion.Version`, V32's `LockCompiler.cs` and any constant tied to `constants.json` change only in the switch task.
- **The Web changes only what R751 allows:** which spec version three call sites pass. No view's markup changes.
- **Fictional inputs only.**

## The pipeline for a document (R745, R857)

```csharp
public static class ConsultMarkdown
{
    public static readonly MarkdownPipeline Pipeline32;   // plan-05's: Pipeline31's extensions, GridTable after PipeTable
    // The pipeline for one document of a job or package of specVersion.
    // Below 32: For(specVersion), as today. From 32: Pipeline32 when GridTablesAreSafe(markdown); otherwise Pipeline31.
    public static MarkdownPipeline ForDocument(int specVersion, string markdown);
    internal static bool GridTablesAreSafe(string markdown);
    internal static string WithoutTableRules(string markdown);
}
```

**The guard, exactly** (R857; it replaces R753's comparison of words):

1. **A rule segment** is `+`, then one or more of: an optional `:`, one or more of `-` or `=`, an optional `:`, and `+`. As a pattern: `\+(?::?[-=]+:?\+)+`. **A full rule** is a line that, with white space trimmed, is one rule segment and nothing else.
2. **A table region** is a full rule and every line after it, up to the first line that, trimmed, does not both begin with `+` or `|` and end with `+` or `|`.
3. **`WithoutTableRules`** copies the text, and in each table region:
   - takes out every rule segment, and remembers the column of each `+` in it, counted from the line's start;
   - takes out a `+` that stands at a remembered column of its region, when the character on each side of it is a space, a tab, `-`, `=`, `|`, `:` or the line's end (the corner of a rule left open by a row span);
   - takes out every `|` that no backslash stands before;
   - in each piece of a line that these leave, trimmed: takes out a list marker at its start (`-`, `*` or `+`, or one to nine digits and `.` or `)`, then white space, then something more), and one backslash at its end (a hard break);
   - writes the pieces of a line joined by one space, and a blank line after the region.
4. **`GridTablesAreSafe(text)`** renders `text` with `Pipeline32` and `WithoutTableRules(text)` with `Pipeline31`, each to HTML; takes the tags out and decodes the entities; drops every white-space character; and answers `true` only when the two hold the same characters the same number of times. **A render that throws answers `false`.**
5. Line endings are read as plan 03 stores them; the function gives the same answer for `\r\n` and `\n`.

- **Every place that parses a 32 document calls `ForDocument`:** the PDF maker, the Web's preview, 32's `PlainConversion` and 32's `MarkdownLineEndings`. `For(int)` stays for code that has no text in hand, and from 32 gives `Pipeline32`. A reference test (`NoDocumentIsParsed_WithFor`) reads the compiled assemblies for calls to `For` and `Pipeline32` and holds that each caller is on a list of three: `ForDocument` itself, the writer's own tests' helper of `plan-05`, and the code that has no text in hand.
- **The PDF maker judges the text it draws.** It prepares the text first (`Email/RenderableText.Prepare`, which takes out three zero-width characters and folds some spaces, `RenderableText.cs:62-72`) and passes the prepared text to `ForDocument`; today the pipeline is chosen before that (`ConsultDocumentPdf.cs:92`, with the parse at `:154`). The screen judges the text as typed: it has no font in hand to prepare with. So the two can differ only for a text that holds one of the characters `Prepare` changes; the test of agreement says so, and such a text is safe on each.
- **When grid tables are turned off for a document that is drawn,** the code that calls the PDF maker for a 32 job (`V32/DeliveryChannels.cs`, which has the logger, the job id and the deliverable's key) writes one log line for that drawing: the job id, the deliverable's key and the attempt's number, no text, no hash. `ForDocument` is static and writes nothing; the PDF maker answers whether grid tables were used. A deliverable with no `pdf` kind is not drawn and writes no line. The clinician is not told in Milestone 40; the document looks as it would at 31 (R754).
- **A converter's own tables must pass, or lose nothing.** A property test runs `plan-05`'s table writer over generated tables with spans, lists, two paragraphs, a hard break and a table in a cell, and holds for each: either `GridTablesAreSafe` is true, or the rendering with grid tables holds other characters than the cells (the library's fault above, which the guard is there to catch). A table that trips the guard while rendering faithfully is a **block**. The test also reports how many tripped; more than 2 in 100 is a **block** for the owner, since R857 sends the point back if the converter's own tables trip it.

## The PDF walker

| What | Drawn |
|---|---|
| A column span, a row span | `MergeRight`, `MergeDown` |
| Blocks in a cell: paragraphs, a list, a line break, a table in a cell | each drawn inside the cell (R299, R388) |
| A header row ruled with `=` | a heading row |
| A grid table's column widths | from the rule's dashes, as Markdig gives them: `plan-05`'s writer decides the PDF's widths |
| **At 32, any table, grid or pipe, that the library cannot lay out inside the page and inside its cells** (R755, R858): a row taller than the body area, a row-span group taller than the body area, or a word wider than its own cell | **the whole table is drawn stacked:** each row as a short block, each cell a paragraph led by its column's heading where there is one. Nothing is drawn off the page or over another cell, and nothing is left out |
| A pipe table that fits, at 32 | as today |
| Any table of a 31 or a 5 to 30 document | as today, byte for byte: the fit check and the stacked form are behind `specVersion >= 32` |

- **How the walker knows:** after the document is prepared, it reads each table's laid-out boxes: each row and each row-span group against the body area, and each word against its own cell's box (a word wider than a middle column overprints the next cell and stays inside the body, so the body alone does not show it). A table that fails is drawn again stacked. If MigraDoc gives no way to read them before rendering, **block**.
- **How 31 and 5 to 30 stay unchanged:** the walker is shared (`ConsultDocumentPdf.cs:482-577`). It takes the document's spec version, and below 32 it neither reads the boxes nor draws the stacked form. `A31PipeTable_WithACellTooLongForThePage_DrawsAsBefore` and `Pdf30GoldenTests` hold it.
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

- `MarkdownPreview.Render(text, specVersion)` calls `ConsultMarkdown.ForDocument` from the switch on (Task 5), so the screen turns grid tables off for the same documents as the page. Until the switch it keeps `For`: `ForDocument` would already give `Pipeline32` for a 32 package, and the screen would draw a grid table before the page does.
- **The cost in the browser.** `MarkdownInput`'s preview renders on each change of the text (`MarkdownInput.razor:28`), and the guard adds two renders. `MarkdownPreview` keeps the decision for the last text it was given, so a re-render of unchanged text decides nothing. One decision took 4.5 ms for 50,101 characters on the server; the browser was not measured. The builder measures a 50,000-character text in the browser run and reports it; over 250 ms is a **block**.
- A column's width reaches the screen as `<col style="width:…">`.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | `For(32)` gives `Pipeline32`; `ForDocument` decides for one document; nothing below 32 changes | R377, R740, R745 |
| D2 | Markdig stays at 0.41.3 | R753; measured |
| D3 | The guard is the comparison of characters, with table regions' rules and pipes taken out of the side without grid tables, for the whole document | R745, R857; measured |
| D4 | One log line for each drawing of a document with grid tables turned off, written by 32's channel; no text, no hash | R754, as read by R873; R683's rule; the second read's finding 10 |
| D5 | `MarkdownEscape` is not changed; `markdown_escape` stays 1.0.0 | the review's finding 3 |
| D6 | `plain_conversion` is 2.0.0 at 32, with its own writer for a table | R750 |
| D7 | The walker draws spans and blocks in a cell; at 32 any table, pipe tables too, that cannot be laid out inside the page and its cells is drawn stacked; below 32 nothing | R299, R388, R755, R858; finding 2 |
| D8 | A grid table's PDF widths are the rule's | finding 5 |
| D9 | The walker's standard path is chosen by spec version | read, `ConsultDocumentPdf.cs:154` |
| D10 | Two Web call sites pass the job's or package's spec version; the Profile card is left | R751; R757 |
| D11 | Shared code changed: `PackageFormat/ConsultMarkdown.cs` (`Pipeline32` is `plan-05`'s; `For`, `ForDocument`, `WithoutTableRules`); `Email/ConsultDocumentPdf.cs` (the walker, the fit check behind the spec version, the standard path, `ForDocument` on the prepared text, the answer whether grid tables were used); `Web/Shared/WorkflowEditor/MarkdownPreview.cs`; the two Create views. Guards: `Pipeline31_IsUnchanged` (`plan-05`), `Pdf30GoldenTests`, the 31 PDF tests, `A31PipeTable_WithACellTooLongForThePage_DrawsAsBefore`, `V31FrozenTests` | read |

## Owner actions (not tasks)

1. After the switch on dev: publish the dev packages again (every 32 lock moves), and delete the dev 32 records written before it.
2. After the deploy, on dev: send one fictional Word file with a merged-cell table through a raised fixture; read the table on the screen and in the PDF, and check they agree.

## Review Focus

1. **A line or a symbol dropped or repeated** → `TheMeasuredTexts_LoseAndRepeatNothing` (the first review's texts and the second read's three, each in a document, a block quote and a list item); `GeneratedTexts_LoseAndRepeatNothing` (8,000 from a fixed seed, with symbol tokens, **judged by the generator's own count of what it wrote and not by the guard's comparison**); `ASymbolOnlyCell_ThatIsDropped_TurnsGridTablesOff`; `APlusAtASpannedBoundary_TurnsGridTablesOff`.
2. **Text off the page or over another cell** → `EveryWordOfEveryCell_IsInsideThePagesBody_AndItsOwnCell`, with the named cases `ARowTallerThanAPage`, `ASpanGroupTallerThanAPage`, `AWordWiderThanItsColumn_InAMiddleColumn`, `APipeTable_WithACellTooLongForThePage_At32_IsDrawnStacked`.
3. **The screen and the page disagreeing** → `TheScreenAndThePage_UseOnePipeline_ForTheSameDocument` (the same text through `MarkdownPreview.Render` and the PDF maker: both with a table, or both without; on texts with none of the characters `Prepare` changes); `AZeroWidthSpaceInsideARule_IsJudgedAfterItIsTakenOut` (`+`, U+200B, `-`, then a line: the line is once in the PDF's text).
4. **31 and 5 to 30 changed by accident** → `For32_IsPipeline32_AndFor31_IsUnchanged`; `Pdf30GoldenTests`; `A31Note_DrawsAsBefore`; `A31PipeTable_WithACellTooLongForThePage_DrawsAsBefore`; `V31FrozenTests`.
5. **A converter's table turned off by the guard** → `EveryTableTheWriterMakes_KeepsGridTablesOn_OrWasRenderedUnfaithfully`.
6. **A render that throws** → `ATextTheRendererRefuses_GoesWithoutGridTables`.

---

### Task 1: The contracts, pushed and not pinned

**Files:**
- `external/consultologist-package-format` (`m40-build`): `v32/constants.json` (`markdig.extensions`: fourteen names, `GridTable` after `PipeTable`; `plain_conversion` 2.0.0), `package-format-v32.md` (the rule that grid tables are used for a document only when its characters agree both ways, with the five numbered points of *The guard, exactly*; `plain()` for a table), `v32/conformance/`: a family of `plain` vectors with a grid table, a pipe table, two blocks in a cell and a text that trips the guard; a family of document vectors (a text, its text without table rules, and whether grid tables are used for it), holding the measured texts of both reads
- Create: `tests/Fixtures/V32Delivery/_contracts/` (deleted in Task 5). The PDF page-text goldens (`tests/Golden/Pdf32/`) are made in Task 3 and the preview's HTML goldens (`tests/Consultologist.Web.Tests/Golden/Preview32/`) in Task 5, each by the task whose code can generate it

- [ ] **Step 1:** Write and push; no pin moves. Full suite. Commit.

### Task 2: `ForDocument`, written and called by nothing

**Files:**
- Modify: `src/Consultologist.PackageFormat/ConsultMarkdown.cs` (`ForDocument`, `GridTablesAreSafe`, `WithoutTableRules`; `For` is not changed in this task)
- Test: `tests/ConsultMarkdownDocumentTests.cs`

- [ ] **Step 1:** Tests: `Below32_ForDocument_IsFor`; *Review Focus* 1, 5 and 6; `WithoutTableRules_OnEachCaseOfItsDefinition` (a full rule; a row; a rule left open by a row span; a `+` of text beside another `+` is kept; an escaped pipe is kept; a list marker and a hard break in a cell; a table in a cell; a rule line inside a block quote is left); `AWellFormedTable_KeepsGridTablesOn` (a header rule, a column span, a row span, an ordered list in the second column, `++` and `↑↑` in cells); `AStrayRuleLine_TurnsGridTablesOff_AndLosesNothing`; `ATextInACodeFence_IsLeftAsItIs`; `CrLfAndLf_GiveOneAnswer`; `EveryTableTheWriterMakes_KeepsGridTablesOn_OrWasRenderedUnfaithfully` (`plan-05`'s writer, 2,000 generated tables; the count that tripped is written to the test's output and asserted at most 40); `TheDecision_RendersTheTextTwice_AndNoMore` (a counting pipeline: the cost is bounded by the number of renders, not by a clock). Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit.

### Task 3: The walker draws a grid table, reached by no job

**Files:**
- Modify: `src/Consultologist.Api/Email/ConsultDocumentPdf.cs` (`AppendTable`, `AppendCell`; the check of each table's boxes against the body area and of each word against its cell, and the stacked form, both behind `specVersion >= 32`; the standard path by spec version). A document parsed with `Pipeline31` holds no span and no block in a cell, and below 32 the fit check does not run, so no 31 or 5 to 30 PDF changes
- Create: `tests/Golden/Pdf32/` (page-text goldens for a grid table: plain, spans, a list in a cell, the stacked form, a pipe table drawn stacked), written by this task's tests under `GOLDEN_UPDATE_V32=1`
- Test: `tests/Pdf32GridTableTests.cs`, parsing with `Pipeline32` directly

- [ ] **Step 1:** Tests, each on a fictional table: `AColumnSpan_IsOneMergedCell`; `ARowSpan_IsOneMergedCell`; `ACellWithAList_DrawsTheList`; `ACellWithTwoParagraphs_DrawsBoth`; `ATableInACell_IsDrawnInsideIt`; `AHeaderRow_RuledWithEquals_IsAHeading`; `TheColumnWidths_AreTheRules`; `APipeTable_ThatFits_IsDrawnAsBefore`; *Review Focus* 2 (PdfPig: each word's box against the page's body area, and against its column's span worked out from the table's left edge and its column widths); `ARowTallerThanAPage_IsDrawnStacked_AndEveryWordIsInside`; `ASpanGroupTallerThanAPage_…`; `AWordWiderThanItsColumn_InAMiddleColumn_…`; `APipeTable_WithACellTooLongForThePage_At32_IsDrawnStacked`; `A31PipeTable_WithACellTooLongForThePage_DrawsAsBefore` (the same text at 31: the bytes of today's drawing, pinned before the change); `TheStackedForm_LeadsEachCellWithItsHeading`; `TheFooter_StillMovesNoWord_OnAPageWithATable` (`plan-37`'s footer); the goldens of Task 1; `The30Golden_IsUnchanged`; `A31Note_DrawsAsBefore`. Run: fail.
- [ ] **Step 2:** Implement with MigraDoc's `MergeRight` and `MergeDown` and cell elements. If MigraDoc gives no way to read a table's laid-out boxes before rendering, **block**. Full suite. Commit.

### Task 4: 32's text code and the Web take the document's pipeline, still at 31's

**Files:**
- Modify: `src/Consultologist.PackageFormat/V32/PlainConversion.cs` (a parameter for the pipeline chooser, `For` until Task 5; its own writer for a table behind `bool tableWriter`, `false` until Task 5), `V32/Templates/MarkdownLineEndings.cs` (the same parameter); `src/Consultologist.Web/Shared/WorkflowEditor/MarkdownPreview.cs` (`Render(text, specVersion)` takes its pipeline from a chooser that is `For` until Task 5, and keeps the last text's decision); `Shared/Create31/RunView31.razor` and `MarkdownInput.razor` (pass the job's and the package's own spec version; for a 31 job that is 31, so nothing a 31 job shows changes)
- Not changed: `V32/Templates/MarkdownEscape.cs` (D5); `Shared/Profile/LetterDetailsCard.razor` (R757)
- Test: `tests/V32Logic/PlainConversionTests.cs`, `tests/V32Templates/…`, `tests/Consultologist.Web.Tests/`

- [ ] **Step 1:** Tests: `EscapedText_ReadsBackAsItself_UnderPipeline32` (20,000 texts from a fixed seed, as `plan-05`'s D5, with `+`, `-`, `=`, `|` and line starts weighted: the property holds with no change to the escape); `AGridTable_ToPlain_IsItsCellsText_OneRowALine`; `TwoBlocksInACell_AreTwoLines`; `AParagraphAfterATable_StartsItsOwnLine`; `APipeTable_ToPlain_DiffersFrom1_0_0_OnlyByTheLineAfterIt`; `ATextThatTripsTheGuard_ToPlain_IsAsAt1_0_0`; `ABodyWithAGridTable_KeepsItsLineEndings`; bUnit: `TheRunView_PassesTheJobsSpecVersion`, `TheMarkdownInput_PassesThePackagesSpecVersion`, `A31Job_DrawsAsBefore`. With the parameters at their Task 4 values every existing test is unchanged. Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit.

### Task 5: The switch

**Files:**
- Modify: `src/Consultologist.PackageFormat/ConsultMarkdown.cs` (`For`: 32 and above gives `Pipeline32`; `Extensions32`); V32's `PlainConversion.cs` (`Version` 2.0.0; the chooser is `ForDocument`; the table writer on), `V32/LockCompiler.cs` (the builtin's version), `V32/Templates/MarkdownLineEndings.cs`; `Email/ConsultDocumentPdf.cs` (asks `ForDocument` with the prepared text, and answers whether grid tables were used); `V32/DeliveryChannels.cs` (the log line of D4); `Web/Shared/WorkflowEditor/MarkdownPreview.cs` (the chooser is `ForDocument`); `tests/ConsultMarkdownTests.cs:71` (the shared test that today asserts `For(32)` is `Pipeline31`)
- Create: `tests/Consultologist.Web.Tests/Golden/Preview32/` (HTML goldens for the texts of `tests/Golden/Pdf32/`)
- The package-format pin moves; `_contracts/` deleted
- Regenerate: every 32 `lock.json` and what hashes it; the 32 conformance export

**What moves, and nothing else:**
- every 32 `lock.json` and `lockHash`, by `plain_conversion` 2.0.0, which every lock writes; `publish.json` where it names the lock; the record's versions for a 32 job;
- `v32/constants.json`'s `markdig.extensions`;
- the two new conformance families.
- **Does not move:** any rendered text, prompt, `inputHash` or deliverable in the fixtures (none holds a line that begins a grid table, and none applies `plain` to a table); `sent-before.json` (`plan-13`); `markdown-escape-vectors`; any 31 file; any 31 or 5 to 30 PDF; `Toolchain.cs`. A moved prompt or render is a **block**.

**Earlier plans' tests this task turns:** the shared `tests/ConsultMarkdownTests.cs:71`, and `plan-05`'s test that `For(32)` gives `Pipeline31`; `plan-21-formatter.md`'s lock goldens; `plan-32-rerun-comparison.md`'s fixtures if they pin `versionsRan` (a rerun across this switch reports `engine_version`, by R690); the Web's preview tests at 32.

- [ ] **Step 1:** Write the failing tests: `For32_IsPipeline32_AndFor31_IsUnchanged`; `NoDocumentIsParsed_WithFor` (the reference test of *The pipeline for a document*); `AZeroWidthSpaceInsideARule_IsJudgedAfterItIsTakenOut`; `TheScreenAndThePage_UseOnePipeline_ForTheSameDocument` (a well-formed table: both draw it; the dose text: neither does, and the dose line is there once in both); `A32JobsPdf_DrawsAGridTable`; `EveryFixture_RendersTheSameText`; `WhenGridTablesAreTurnedOff_EachDrawingWritesOneLogLine_WithNoTextAndNoHash` (three attempts: three lines, each with its attempt's number); `ADeliverableWithNoPdfKind_WritesNoLine`; the preview goldens; in the browser run, `APreviewOfFiftyThousandCharacters_IsMeasured` (the time is reported; over 250 ms is a **block**).
- [ ] **Step 2:** Wire, move the pin, regenerate; read the diff against the list.
- [ ] **Step 3:** Full build and suite; `.github/scripts/run-e2e.sh`. Open the pull request into `m40-build` with the runbook's body. Under *Goldens to review*: each PDF page-text golden and each preview golden beside its text.

---

## Carried

- **Slice 6, area 18:** the bulk publish door republishes every 32 package after this switch (every lock moved).
- **Area 19:** Create and History at 32 use `ForDocument` through the two call sites; the Profile card's preview version (R757).
- **Area 20:** Owner action 2 joins the dev run. Whether a clinician is told when grid tables were turned off for a document (R754) is looked at again with the first real converted files.
- **`plan-05`'s table writer:** a cell whose text holds a `+` at a column boundary under a column span, and a hard break's backslash that the library leaves as text in a spanned row, each make the guard turn a document's grid tables off. Whether the writer pads such a cell is the writer's plan's; this plan's property test reports how often it happens.
- **Later:** a Markdig newer than 0.41.3 is weighed for every spec version together, with its release notes read; the guard stays whatever the version, since 1.8.0 still loses text.

## Points ruled after the revision (R753 to R755 and R757, 2026-12-27)

1. **R753.** Markdig stays at 0.41.3, and the guard is a comparison: a 32 document uses grid tables only when the words it renders with them equal the words it renders without them. It replaces the guard R745 described. Measured: 0 faulty of 500 generated texts on either version, and 200 well-formed tables still tables. **The comparison of words was since replaced by R857,** below; Markdig's version stays.
2. **R754.** When the guard trips, the whole document goes without grid tables, with one log line and nothing said on screen. To be looked at again with the first real converted files.
3. **R755.** A table that does not fit the page is drawn stacked: each row a short block, each cell a paragraph led by its column's heading.
4. **R757.** The Profile card's letter preview stays at 31 until area 20.

## Points ruled after the second independent read (R857 and R858, 2026-12-27)

1. **R857.** The guard compares every character that is not white space, outside rule lines and cell pipes. It replaces R753's comparison of words. It was measured again with symbols and with lists in cells: see *Measured for R857*. An ordered list in a cell does not trip it. It trips on 34 of 2,358 generated well-formed tables, and in each of those the library itself lost a `+` or left a backslash as text.
2. **R858.** The stacked form of R755 applies to every table at 32, pipe tables too, and to no older version.

## Verification (end to end)

1. `dotnet build Consultologist.sln`, the suite without E2E, and `.github/scripts/run-e2e.sh` are green.
2. The switch's golden diff holds only its "what moves" list.
3. On dev, Owner action 2.

## Not verified while planning (the builder reports, and stops where noted)

- Anything on 32's shape. `Pipeline32` was measured as `Pipeline31`'s thirteen extensions with `UseGridTables()` after `UsePipeTables()`, without the link-scheme extension; `plan-05`'s own builder may differ.
- Whether `plan-05`'s table writer's output keeps grid tables on. The generator of *Measured for R857* is the planning agent's, not the writer; the writer's own rate is the property test's to report, and over 2 in 100 is a **block** (Task 2).
- The time of one decision in the browser. **Block** over 250 ms (Task 5).
- Whether Markdig's reported faults differ inside a block quote or a list item under the new guard; the first review's texts there are in Task 2's tests, the second read's generated texts were top-level only.
- The 642 generated tables with a table in a cell were not checked against their cells one by one.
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
| The second read, finding 1; R857 | The guard compares characters, with table regions' rules, open corners, cell pipes, list markers and hard breaks taken out of the side without grid tables; defined in five points; measured again on 8,000 texts with symbols and 3,000 well-formed tables |
| The second read, finding 2 | An ordered list in a cell no longer trips the guard; the writer's property test allows a trip only where the library rendered unfaithfully, and blocks over 2 in 100 |
| The second read, finding 3; R858 | The stacked form for every table at 32, pipe tables too; the fit check behind the spec version, with a test that a 31 pipe table draws as before |
| The second read, finding 4 | Each word is checked against its own cell's box |
| The second read, finding 5 | The PDF maker judges the prepared text; a test with a zero-width space inside a rule |
| The second read, finding 10 | 32's channel writes the log line, one for each drawing; the preview keeps `For` until the switch and keeps the last decision; the browser's time is measured with a bound; each golden is made by the task that can generate it |
| The second read, finding 11 | The caller test is a reference test; the timing test is a count of renders; the generated-text test is judged by the generator's own count |
| The second read, finding 12 | D2, D3 and D7 cite R753, R755, R857 and R858; the Spec line cites R753 to R758 |
| R872, R873 | Ruled: the guard also leaves out a cell's leading list marker and its trailing hard-break backslash; the cost, a dropped cell that held only a list marker, is not seen (R872). The writer's property test blocks over 2 in 100; the log line is one for each drawing; a `+` at a spanned column's edge is not planned for and is asked again with the first real converted files (R873) |
