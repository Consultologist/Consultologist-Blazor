# specVersion 32 documents on `Pipeline32`, with grid tables that never drop or repeat a line Implementation Plan (Milestone 40, area 17, third pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-27 in planning. It is not approved.** A first draft held all of area 17 in one plan. The owner ruled its fifteen open points (R729 to R743), and R729 cut the area into three pull requests; this is the third. An independent reviewer, who did not write the draft, then read it against the sources and made its own measurements of the Markdown library and the PDF library; its findings are applied, and the owner ruled the nine points it raised (R744 to R752). The newest Markdig was then measured for R745. A second independent reader, who wrote none of it and saw no earlier review, read it on 2026-12-27 and measured the guard again; it found the guard of R753 blind to text made of symbols, and the owner ruled its points (R857 to R860). A third independent reader read it on 2026-12-27 as revised, wrote the guard again from this plan's words alone and measured it; it found that the guard passed a table in which a lone `+` of a cell had been lost, and the owner ruled its points (R889 and R890 for this plan). A fourth reader then measured the guard with a generator of its own and found three more kinds of document it passed with a fault; the owner ruled two more rules for it (R931), and this plan states what every later change of the guard costs. The sections *Revisions* at the end list what changed.

## Context

Area 17 is the last area of slice 5 (#1609); it is three pull requests (R729). This plan follows `plan-36-publish-rules-and-empty.md` and `plan-37-delivery-row-and-messages.md`. Area 04 built a 32 pipeline with grid tables for checking the converter's output only (R377; `plan-05-converter-word.md`, `plan-06-converter-service.md`), and its converters write a grid table wherever a table has a span (R299, R388). Until this plan a 32 document that places such a table shows its rules as text.

Its branch is written as `m40-area-17c`, into `m40-build`; the name is not checked against factoryctl. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**What it holds:** `Pipeline32` for a 32 job's documents (R377, R740); the rule that the pipeline never drops or repeats a line (R745), held by a guard that compares characters (R857, narrowed by R889, with R931's two rules); the PDF walker drawing spans and blocks in a cell, and every table at 32 that does not fit drawn stacked (R755, R858); `plain()` 2.0.0 (R750); the Web's three call sites passing the job's own spec version (R751).

**Not this plan's:** everything in plans 36 and 37. **Slice 6:** areas 18 to 20. Nothing below 32 changes.

**Goal:** a 32 job's documents are parsed and drawn with grid tables, on the page and on the screen alike, and no text is ever lost, repeated or drawn off the page because of one.

**Architecture:** the pieces are written first and reached by no job, the contracts pushed and not pinned, then one task switches them on (R331, R332). Markdig stays at 0.41.3. Before a 32 document is parsed, one function decides whether grid tables are used for it: they are used only when the characters the document renders with them equal the characters it renders, without them, once its table regions' rules and cell pipes are taken out, and only when two further tests find nothing (R857, R889, R931). `ConsultMarkdown.For(32)` keeps giving 31's pipeline, so the pipeline with grid tables is reached only through that function (R890). At 32 any table, grid or pipe, that the PDF library cannot lay out inside the page and inside its cells is drawn in stacked form (R858); below 32 the walker draws as today.

**Tech Stack:** .NET 10, Markdig 0.41.3, PDFsharp-MigraDoc 6.2.4, PdfPig 0.1.15 (tests), xUnit, bUnit. No new package, and no package's version changes.

**Spec:** `design-32/02-formats-and-inputs.md` § 1.5 (the paragraph "The Markdown pipeline", with R745); `input-kinds.md`, § The converter; `design-rulings.md`, R25, R299, R331, R332, R377, R388, R683, R729, R740, R745, R750, R751, R753 to R758, R857, R858, R872, R873, R889, R890, R931; `plan-05-converter-word.md`, `plan-06-converter-service.md`, `plan-13-catalogues-and-using.md`, `plan-21-formatter.md`, `plan-01-scaffold.md`. Also `design-rulings.md`, R968.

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
| Of those, the 2,358 with no table in a cell, checked against what the generator put in the cells | Markdig's rendering holds other characters than the cells in 34: a `+` of a cell's text that stands at a column boundary under a column span is taken as a rule's corner and lost ("+++" becomes "++"), or a hard break's backslash is left as text. The guard trips on all 34, passes none of them, and trips on no table that rendered faithfully. **This is true of this generator only:** its cells hold `++`, `+++` and `(+)` and never a `+` standing alone, so the case of the next table was never drawn |
| The 642 with a table in a cell | trips on 34: in 6 Markdig leaves the inner table's rules as text, in the others a `+` is lost the same way. Not checked against the cells one by one |
| An ordered list in a cell (1,931 tables hold one) | never the cause of a trip |
| One decision on a 50,101-character document with tables | 4.5 ms, on the planning machine, in a release build. Not measured in the browser |

**Measured by the third reader, and for R889** (2026-12-27; two throwaway projects, `/home/factory/Projects/M40/scratch-third-read/area17/g3/`, the reader's own `WithoutTableRules` written from this plan's five points alone, and `g4/`, the second read's program with one switch added; Markdig 0.41.3 from the local cache, no network, generated fictional text; the planning agent ran both again):

| Case | Result |
|---|---|
| The five points, built from this plan's words alone | the same numbers on the 8,000 texts as the second read's program. So the definition can be built as measured |
| **A lone `+` at a column of the rule, with a space on each side:** rule `+-----+-----+`, row `\| K   + Mg  \|` | Markdig takes the `+` as a column boundary and makes two cells, "K" and "Mg"; the `+` is gone. **The guard as R857 defined it says safe,** because its second step takes the same `+` out of the other side. "HIV    + today" under a two-column rule loses its `+` the same way |
| 20,000 generated tables with words in cells and, at some column boundaries of a row, a lone `+` in place of the pipe | Markdig makes a table of all 20,000. By the generator's own count 9,408 lost a `+`. The guard as R857 defined it passed 8,280 of those |
| **The same 20,000 with R889's rule** (a lone `+` at a remembered column is taken out only on a line that also holds a rule segment) | the guard passes 10,592, and **none of them lost a `+`** |
| The earlier corpora with R889's rule | the same numbers as before: 3,000 well-formed tables, 68 trips, 34 of 34 unfaithful caught, no faithful table tripped (13 of the 745 with a row span trip); 8,000 texts, 2,253 of 2,256 |
| The 8,000 texts inside a block quote | 2,261 faulty by the measure, all 2,261 caught. No table is ever kept there: a quoted rule is not a full rule |
| The 8,000 texts inside a list item | 2,255 faulty by the measure, 2,253 caught; the other 2 are the measure's false alarms, as before |
| A grid table typed inside a code fence | "not safe": the document goes without grid tables. Nothing is lost. A document with one sound table and, elsewhere, a fence that shows a table as typed is "not safe" too, so its sound table is shown as characters |
| A backslash doubled at a cell's end, read as this plan words it and as the earlier program did | no decision differs, of 24,000 |
| One decision on the 50,101-character document | 4.2 to 4.9 ms |

**Measured by the fourth reader, and for R931** (2026-12-28; a throwaway project, `/home/factory/Projects/M40/scratch-fourth-read/area17/g5/`, the guard written from this plan's five points alone with R889's rule; Markdig 0.41.3 from the local cache, no network, generated fictional text, the seeds in the program; the planning agent ran it again with and without the two rules of R931 and got the same numbers):

| Case | Result |
|---|---|
| **A `+` or a `-` that is the whole of a row's first cell:** rule `+-----+-----+`, row `\| +   \| HIV \|`; the same with `-`; a row whose every cell is such a mark | Markdig makes the cell an empty bulleted list, and the mark is not shown. **The guard as R889 left it says safe,** because the other side reads the line `+ HIV` as a list item too. Where the mark is not the row's first cell (`\| HIV \| +   \|`) the guard trips. The same row typed as a pipe table shows the mark as text, at 31 and at 32 |
| **A repeat and a loss of the same characters:** "Dose:" / `+-` / "5 mg" / a blank line / `+-----+-----+` / `\| a   \| b   \| 5 mg \|` / `+-----+-----+` | "5 mg" is printed twice after the `+-` line and the third cell "5 mg" is dropped. Each half alone trips the guard. Together the two sides hold the same characters the same number of times, and **the guard as R889 left it says safe** |
| 5,000 generated documents, each with one line Markdig repeats and one cell Markdig drops | in 2,664 the cell's text was the line's text, and the guard as R889 left it passed all 2,664 |
| A dropped extra cell that holds only an image, or only a pipe in a code span | passes: the image is in a tag's attribute, which point 4 takes out, and the pipe is taken out by point 3. **Accepted by R931,** with R872's dropped cell that held only a list marker |
| 30,000 generated tables: 2 to 4 columns, 1 to 3 rows, a `=` header rule, alignment colons, a text line before or after; cells of words and a lone `+ - = :`, code spans with `\|` and `+`, escaped characters, entities, `<` and `&`, wide, accented, combining and astral characters, a tab, emphasis, inserted text, superscript, a link; between cells, at times, `+ : - = \ *` or a space in place of the pipe; at times an extra cell or a rule left open with text in it | Markdig makes a table of 28,336. The guard as R889 left it passes 15,337. In about 109 of those a cell held only `+` or `-`, first in its row, and was drawn as an empty bullet |
| The same 30,000: what passes with **no** loss, repeat or change of order | every pass with a code span holding `\|` or `+` (1,430), an escaped character, an entity, a `=` header rule, alignment colons (5,700), a tab (773), wide characters (1,589), an astral character (822), a combining mark (757), or another single character at a column of the rule (`:`, `-`, `=`, `\`, `*`, about 2,500 passes each; the library splits a row only at `\|` and `+`) |
| **R889's unmeasured case, measured:** a line with a rule segment and a lone `+` at a remembered column, `+ K   + Mg  +-----+` under a three-column rule | the guard passes, and the `+` between "K" and "Mg" is not shown: by the grid-table syntax it is the corner of a rule left open, and the library puts "K" and "Mg" in two cells that each span two rows. All 14 such lines among the 30,000 tables read this way. The same line begun with `\|` trips |
| 30,000 generated mixed texts (a four-word vocabulary so that texts collide; rules with `=` and colons, indented by a space or a tab, or followed by a no-break space; `+-`, `+---`, `+=` lines; blank lines), at the top level, in a block quote and in a list item, judged against 31's rendering by characters and by the order of the words | the guard as R889 left it passes 8,141, 17,790 and 9,533; in the block quote none of those is faulty |
| **With R931's two rules:** the 30,000 tables | the guard passes 15,228, and none of the first-cell marks is among them. The measure still flags 91, each read by the reader: 77 hold a marker followed by text across a separator that is not a pipe, which is a list item by Markdown's own reading, and 14 are the open corner of the row above |
| With R931's two rules: the 5,000 documents with a repeat and a drop | none passes |
| With R931's two rules: the 30,000 mixed texts | the guard passes 5,735 at the top level, 5,312 in a block quote and 5,563 in a list item. The measure flags 9, 0 and 8 of them, each read by the reader or of a kind it read: a `+` token at a line's start, which is a list marker on both sides; the order of a multi-line cell; R931's accepted cost; and one kind whose loss does not come from grid tables, which was told to the owner and is not written here. The generator writes a stray `+-` line in about one line of nine, far more than a real document |
| The third reader's program run again (`g4 --restrict`) | the same numbers as before: 8,000 texts, 2,253 of 2,256 |
| One decision on the 50,101-character document | 5.1 ms |

- **Measured, not proved.** Three reads have each found a kind of document the guard of the day passed with a fault, each by drawing content the earlier generators did not. The guard as it stands passes none of the cases any reader has found, on generated text. That is all the measurements show. Whether R931's two rules have holes of their own was measured on one reader's generators only.
- **What it costs:** when any part of a document trips it, the whole document is parsed without grid tables (R754), and a real grid table in it is shown as its typed characters, as at 31. Nothing is lost. A stray rule line that opens no table costs the document its grid tables, and so does a grid table shown as typed inside a code fence: the guard knows nothing of a fence (measured). **By R931** a line anywhere outside a table that only begins a rule (`+-`, `+=`, `+:`) costs the document its grid tables too, even where nothing was repeated; and so does a list item, a heading or a quote that the rendering with grid tables leaves empty, wherever it stands: a line `#` alone, outside any table, is rendered as an empty heading and costs the document its grid tables (read in planning). That cost is ruled to stand (R968).
- **What it does not see:** a change of order. Two row lines with no rule between them are one row, and the library prints each column's lines together, so the words then come in another order than at 31 (4 of 8,141 passing texts; it is the library's reading of the table, and the only change of order found). A hard break's backslash that is the whole of a cell. A dropped extra cell that held only a list marker (R872), only an image, or only a pipe in a code span (R931): these are accepted.
- **The guard is a contract, and a correction to it is not free.** `plain()` uses `ForDocument`, so the guard's answer is in a prompt's text, and Task 1 puts its definition in the format's contract with vectors. It was corrected after each of three reads. After the switch every further correction is a new `plain_conversion` version: every 32 lock moves again and every 32 package is published again (R931). It is carried to *Carried*.
- **A fault in the library that the guard catches and does not cure:** a `+` in a cell's text at a spanned column boundary, and a lone `+` of a row at a column of the rule (R889). `plan-05`'s writer can avoid it by padding such a cell by one column; that is the writer's, and it is carried to *Carried*.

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
- **The Web changes only what R751 allows:** which spec version the call sites pass, and the parameter that carries it down to them. Nothing a view draws changes for a 31 job.
- **Fictional inputs only.**

## The pipeline for a document (R745, R857)

```csharp
public static class ConsultMarkdown
{
    public static readonly MarkdownPipeline Pipeline32;   // plan-05's: Pipeline31's extensions, GridTable after PipeTable
    // The pipeline for one document of a job or package of specVersion.
    // Below 32: For(specVersion), as today. From 32: Pipeline32 when GridTablesAreSafe(markdown); otherwise Pipeline31.
    // For(32) itself stays Pipeline31 (R890): this function is the only way to Pipeline32 outside tests.
    public static MarkdownPipeline ForDocument(int specVersion, string markdown);
    internal static bool GridTablesAreSafe(string markdown);
    internal static string WithoutTableRules(string markdown);
}
```

**The guard, exactly** (R857, as R872 and R889 changed it; it replaces R753's comparison of words):

1. **A rule segment** is `+`, then one or more of: an optional `:`, one or more of `-` or `=`, an optional `:`, and `+`. As a pattern: `\+(?::?[-=]+:?\+)+`. **A full rule** is a line that, with white space trimmed, is one rule segment and nothing else.
2. **A table region** is a full rule and every line after it, up to the first line that, trimmed, does not both begin with `+` or `|` and end with `+` or `|`.
3. **`WithoutTableRules`** copies the text, and in each table region:
   - reads the region's lines downward, and on each line first takes out every rule segment and remembers the column of each `+` in it, counted from the line's start. A column is remembered from the line it stands on and for every line below it in the region, not for a line above;
   - **only on a line that holds a rule segment (R889):** takes out a `+` that stands at a column remembered so far, when the character on each side of it is a space, a tab, `-`, `=`, `|`, `:` or the line's end (the corner of a rule left open by a row span). On a line with no rule segment a `+` is never taken out: it is a cell's text, and if the library drops it the two sides differ;
   - takes out every `|` that no backslash stands before;
   - in each piece of a line that these leave, trimmed: takes out a list marker at its start (`-`, `*` or `+`, or one to nine digits and `.` or `)`, then white space, then something more), and one backslash at its end (a hard break);
   - writes the pieces of a line joined by one space, and a blank line after the region.
4. **`GridTablesAreSafe(text)`** renders `text` with `Pipeline32` and `WithoutTableRules(text)` with `Pipeline31`, each to HTML, and answers `true` only when all three of these hold. **A render that throws answers `false`.**
   - **The characters agree.** With the tags taken out, the entities decoded and every white-space character dropped, the two hold the same characters the same number of times.
   - **No line outside a table region begins a rule without being one (R931).** A line that is in no table region and is not a full rule answers `false` when, after any white space and `>` at its start and then at most one list marker (`-`, `*` or `+`, or one to nine digits and `.` or `)`, with white space after it), it begins with `+` followed by `-`, `=` or `:`. As a pattern on the line: `^[\s>]*(?:(?:[-*+]|\d{1,9}[.)])\s+)?\+[-=:]`. Every repeat any reader saw starts at such a line; this rule is what stops a repeat and a loss of the same characters from cancelling.
   - **The rendering with grid tables holds no empty block (R931).** The HTML of `text` under `Pipeline32`, the one already rendered, answers `false` when it holds a list item, a heading or a block quote with nothing but white space in it. As a pattern on that HTML: `<li>\s*</li>|<h[1-6][^>]*>\s*</h[1-6]>|<blockquote>\s*</blockquote>`. This is what catches a `+` or a `-` that is the whole of a row's first cell.
5. Line endings are read as plan 03 stores them; the function gives the same answer for `\r\n` and `\n`.

- **The two rules of R931 add no render:** the decision is still two renders of the text.
- **Every place that parses a 32 document calls `ForDocument`:** the PDF maker, the Web's preview, 32's `PlainConversion` and 32's `MarkdownLineEndings`. Today `For` has two callers, and both have the text in hand (`Email/ConsultDocumentPdf.cs:92`, `Web/Shared/WorkflowEditor/MarkdownPreview.cs:24`, read); both move to `ForDocument`.
- **`For(32)` keeps giving `Pipeline31` (R890).** After the switch no product code calls `For` for a 32 document, so a `For(32)` that gave `Pipeline32` would be an unguarded way to the pipeline that can drop and repeat text, kept shut by a test alone. It is not opened: `For` is not changed by this plan, and the shared test at `tests/ConsultMarkdownTests.cs:71` stays as it is.
- **A reference test, `NoProductCode_NamesPipeline32_OutsideConsultMarkdown`,** reads the three product assemblies (the format library, the Api, the Web) for every method that reads the field `ConsultMarkdown.Pipeline32`, and holds that each is a member of `ConsultMarkdown` itself (`ForDocument` and `GridTablesAreSafe`). The test assembly is not read: this plan's own tests and `plan-05`'s writer tests parse with `Pipeline32` directly, and say so. **Where and how:** the test sits in `tests/Consultologist.Web.Tests`, the one test project that references both the Web and the Api (and through them the format library). It walks every method and constructor of the three assemblies, reads the body with `MethodBase.GetMethodBody().GetILAsByteArray()`, and resolves the operand of each `ldsfld` and `ldsflda` with `Module.ResolveField`. No test in the repository reads a method's body today, so this is new test code; if a body cannot be read that way for a compiler-made method (an iterator's or a lambda's class), the walk covers those classes' methods too, since they are types of the same assembly.
- **A seam for counting renders.** `GridTablesAreSafe(string)` calls an internal overload `GridTablesAreSafe(string markdown, Func<string, string> withGridTables, Func<string, string> withoutGridTables)`, the two functions being the renders to HTML under `Pipeline32` and `Pipeline31`. The one-argument form is what product code calls; a test passes two functions that count their calls.
- **The PDF maker judges the text it draws.** It prepares the text first (`Email/RenderableText.Prepare`, which takes out three zero-width characters and folds some spaces, `RenderableText.cs:62-72`) and passes the prepared text to `ForDocument`; today the pipeline is chosen before that (`ConsultDocumentPdf.cs:92`, with the parse at `:154`). The screen judges the text as typed: it has no font in hand to prepare with. So the two can differ only for a text that holds one of the characters `Prepare` changes; the test of agreement says so, and such a text is safe on each.
- **When grid tables are turned off for a document that is drawn,** the code that calls the PDF maker for a 32 job (`V32/DeliveryChannels.cs`, which has the logger, the job id and the deliverable's key) writes one log line for that drawing: the job id, the deliverable's key and the attempt's number, no text, no hash. `ForDocument` is static and writes nothing; the PDF maker answers whether grid tables were used, **through a new overload of `Render` with one more `out bool` argument. The existing overloads keep their signatures,** since 31's frozen channel calls the five-argument one and uses the bytes it returns (`Api/V31/DeliveryChannels.cs:216`, read); they call the new one and drop the answer. A deliverable with no `pdf` kind is not drawn and writes no line. The clinician is not told in Milestone 40; the document looks as it would at 31 (R754).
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
| `Shared/Create31/RunView31.razor:68` | 31, through `V31.PublishedStamp.SpecVersion` | the job's own spec version, from the view's `Detail.PackageSpecVersion` (`Services/AI/AIEndpointService.cs:749`, an `int?`); where it is `null`, today's constant |
| `Shared/Create31/MarkdownInput.razor:28` | the same | the package's own spec version, from a new parameter `SpecVersion` (`int`, `EditorRequired`). The component has none today (`:57-67`, read) |
| `Shared/Profile/LetterDetailsCard.razor:119` | `PreviewSpecVersion = 31` | unchanged in this plan: it previews no job and no package (R757) |

- **`MarkdownInput` has two hosts, and both must pass the version (read):** `Shared/Create31/Input31.razor:194`, which has no such parameter either and gains `SpecVersion` to pass down, from each place that draws an `Input31` (the builder lists them in the pull request); and `Pages/Consults.razor:1447`, which holds `packageSpecVersion` (`:4165`). So the Web change is in four views and one class, not two views.
- `MarkdownPreview.Render(text, specVersion)` calls `ConsultMarkdown.ForDocument` from the switch on (Task 5), so the screen turns grid tables off for the same documents as the page. Until the switch it keeps `For`: `ForDocument` would already give `Pipeline32` for a 32 package, and the screen would draw a grid table before the page does.
- **The cost in the browser.** `MarkdownInput`'s preview renders on each change of the text (`MarkdownInput.razor:28`), and the guard adds two renders. `MarkdownPreview` keeps the decision for the last text it was given, so a re-render of unchanged text decides nothing. `MarkdownPreview` is a static class, so that is one remembered text for the page: with two previews open, each render of one forgets the other's, and both are decided again at every render. That is accepted; the bound below is measured with one preview, and the builder reports the time with two. One decision took 4.5 ms for 50,101 characters on the server; the browser was not measured. The builder measures a 50,000-character text in the browser run and reports it; over 250 ms is a **block**.
- A column's width reaches the screen as `<col style="width:…">`.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | `For` is not changed: `For(32)` gives `Pipeline31`. `ForDocument` decides for one document and is the only way to `Pipeline32` in product code; nothing below 32 changes | R377, R740, R745, R890 |
| D2 | Markdig stays at 0.41.3 | R753; measured |
| D3 | The guard is the comparison of characters, with table regions' rules and pipes taken out of the side without grid tables, for the whole document; a lone `+` at a remembered column is taken out only on a line that holds a rule segment; and it also answers "not safe" for a line outside a table that begins a rule without being one, and for a rendering with grid tables that holds an empty list item, heading or quote | R745, R857, R872, R889, R931; measured |
| D3a | Every later change of the guard's definition is a new `plain_conversion` version, with every 32 lock moved and every 32 package published again | R931; `plain()` uses `ForDocument` |
| D4 | One log line for each drawing of a document with grid tables turned off, written by 32's channel; no text, no hash | R754, as read by R873; R683's rule; the second read's finding 10 |
| D5 | `MarkdownEscape` is not changed; `markdown_escape` stays 1.0.0 | the review's finding 3 |
| D6 | `plain_conversion` is 2.0.0 at 32, with its own writer for a table | R750 |
| D7 | The walker draws spans and blocks in a cell; at 32 any table, pipe tables too, that cannot be laid out inside the page and its cells is drawn stacked; below 32 nothing | R299, R388, R755, R858; finding 2 |
| D8 | A grid table's PDF widths are the rule's | finding 5 |
| D9 | The walker's standard path is chosen by spec version | read, `ConsultDocumentPdf.cs:154` |
| D10 | Two Web call sites pass the job's or package's spec version, through a new parameter on `MarkdownInput` and `Input31` and from `Consults.razor`; the Profile card is left | R751; R757; read |
| D11 | Shared code changed: `PackageFormat/ConsultMarkdown.cs` (`Pipeline32` is `plan-05`'s; `ForDocument`, `GridTablesAreSafe`, `WithoutTableRules`; `For` is not changed); `Email/ConsultDocumentPdf.cs` (the walker, the fit check behind the spec version, the standard path, `ForDocument` on the prepared text, a new overload that answers whether grid tables were used, the existing overloads' signatures kept); `Web/Shared/WorkflowEditor/MarkdownPreview.cs`; `Shared/Create31/RunView31.razor`, `MarkdownInput.razor`, `Input31.razor` and `Pages/Consults.razor`. Guards: `Pipeline31_IsUnchanged` (`plan-05`), `Pdf30GoldenTests`, the 31 PDF tests, `A31PipeTable_WithACellTooLongForThePage_DrawsAsBefore`, `V31FrozenTests` | read |

## Owner actions (not tasks)

1. After the switch on dev: publish the dev packages again (every 32 lock moves), and delete the dev 32 records written before it.
2. After the deploy, on dev: send one fictional Word file with a merged-cell table through a raised fixture; read the table on the screen and in the PDF, and check they agree.

## Review Focus

1. **A line or a symbol dropped or repeated** → `TheMeasuredTexts_LoseAndRepeatNothing` (the first review's texts and the second read's three, each in a document, a block quote and a list item); `GeneratedTexts_LoseAndRepeatNothing` (8,000 from a fixed seed, with symbol tokens, **judged by the generator's own count of what it wrote and not by the guard's comparison**); `ASymbolOnlyCell_ThatIsDropped_TurnsGridTablesOff`; `APlusAtASpannedBoundary_TurnsGridTablesOff`; `ALonePlusAtAColumnOfTheRule_TurnsGridTablesOff` (the two measured rows, "K + Mg" and "HIV + today"); `GeneratedTables_WithALonePlusAtAColumn_NeverPassWithALoss` (20,000 from a fixed seed, judged by the generator's own count). **The generators of `GeneratedTexts_LoseAndRepeatNothing` and of the writer's property test draw a lone `+` among their tokens.** For R931: `AMarkAloneInARowsFirstCell_TurnsGridTablesOff` (`+` and `-` as the whole first cell, and a row whose every cell is one; with the mark in the second cell the guard already tripped, and the test pins that too); `ARepeatAndADropOfTheSameText_TurnsGridTablesOff` (the measured "5 mg" document; each half alone, and both together); `ALineThatBeginsARule_OutsideATable_TurnsGridTablesOff` (`+-`, `+=`, `+:` at the top level, in a block quote and in a list item); `GeneratedDocuments_WithARepeatAndADrop_NeverPass` (5,000 from a fixed seed). **Since R931 the generators also draw a lone `+` and a lone `-` as a row's first cell, a `=` header rule, alignment colons, a code span holding `|` or `+`, an escaped character, a tab, and a wide, a combining and an astral character,** and `GeneratedTexts_LoseAndRepeatNothing` is **judged by the generator's own count and by the order of its lines**, since a count alone cannot see a repeat and a loss that cancel. In the generator's count a cell that begins with a list marker and then holds text is a list by Markdown's own reading, so its marker is not counted; a mark that is the whole of a cell is counted. These tests can end green only because R931's two rules are in the definition: without them a generator that puts a lone `+` first in a row fails the count.
2. **Text off the page or over another cell** → `EveryWordOfEveryCell_IsInsideThePagesBody_AndItsOwnCell`, with the named cases `ARowTallerThanAPage`, `ASpanGroupTallerThanAPage`, `AWordWiderThanItsColumn_InAMiddleColumn`, `APipeTable_WithACellTooLongForThePage_At32_IsDrawnStacked`.
3. **The screen and the page disagreeing** → `TheScreenAndThePage_UseOnePipeline_ForTheSameDocument` (the same text through `MarkdownPreview.Render` and the PDF maker: both with a table, or both without; on texts with none of the characters `Prepare` changes); `AZeroWidthSpaceInsideARule_IsJudgedAfterItIsTakenOut` (`+`, U+200B, `-`, then a line: the line is once in the PDF's text).
4. **31 and 5 to 30 changed by accident** → `For_IsNotChanged_AndFor32_IsPipeline31` (R890); `NoProductCode_NamesPipeline32_OutsideConsultMarkdown`; `Pdf30GoldenTests`; `A31Note_DrawsAsBefore`; `A31PipeTable_WithACellTooLongForThePage_DrawsAsBefore`; `V31FrozenTests`.
5. **A converter's table turned off by the guard** → `EveryTableTheWriterMakes_KeepsGridTablesOn_OrWasRenderedUnfaithfully`.
6. **A render that throws** → `ATextTheRendererRefuses_GoesWithoutGridTables`.

---

### Task 1: The contracts, pushed and not pinned

**Files:**
- `external/consultologist-package-format` (`m40-build`): `v32/constants.json` (`markdig.extensions`: fourteen names, `GridTable` after `PipeTable`; `plain_conversion` 2.0.0), `package-format-v32.md` (the rule that grid tables are used for a document only when its characters agree both ways, with the five numbered points of *The guard, exactly*; `plain()` for a table), `v32/conformance/`: a family of `plain` vectors with a grid table, a pipe table, two blocks in a cell and a text that trips the guard; a family of document vectors (a text, its text without table rules, and whether grid tables are used for it), holding the measured texts of all four reads: the two lone-`+` rows, the three first-cell marks, the "5 mg" document with a repeat and a drop, a `+-` line in a block quote and in a list item, and the open-corner line `+ K   + Mg  +-----+` (grid tables used, by the syntax's own reading). The contract's text states the guard with point 4's three conditions and both patterns, and says that a change to any of it is a new `plain_conversion` version
- Create: `tests/Fixtures/V32Delivery/_contracts/` (deleted in Task 5). The PDF page-text goldens (`tests/Golden/Pdf32/`) are made in Task 3 and the preview's HTML goldens (`tests/Consultologist.Web.Tests/Golden/Preview32/`) in Task 5, each by the task whose code can generate it

- [ ] **Step 1:** Write and push; no pin moves. Full suite. Commit.

### Task 2: `ForDocument`, written and called by nothing

**Files:**
- Modify: `src/Consultologist.PackageFormat/ConsultMarkdown.cs` (`ForDocument`, `GridTablesAreSafe`, `WithoutTableRules`; `For` is not changed in this task)
- Test: `tests/ConsultMarkdownDocumentTests.cs`

- [ ] **Step 1:** Tests: `Below32_ForDocument_IsFor`; *Review Focus* 1, 5 and 6; `WithoutTableRules_OnEachCaseOfItsDefinition` (a full rule; a row; a rule left open by a row span, on a line that holds a rule segment; **a lone `+` at a remembered column on a line with no rule segment is kept** (R889); a `+` at a column that only a rule line below it names is kept; a `+` of text beside another `+` is kept; an escaped pipe is kept; a list marker and a hard break in a cell; a table in a cell; a rule line inside a block quote is left); `AWellFormedTable_KeepsGridTablesOn` (a header rule, a column span, a row span, an ordered list in the second column, `++` and `↑↑` in cells); `AStrayRuleLine_TurnsGridTablesOff_AndLosesNothing`; `AGridTableShownInACodeFence_TurnsGridTablesOff_AndLosesNothing` (the five points know nothing of a fence, and the measured answer is "not safe"; the test pins that the fence's text is in the rendering once, as typed); `CrLfAndLf_GiveOneAnswer`; `EveryTableTheWriterMakes_KeepsGridTablesOn_OrWasRenderedUnfaithfully` (`plan-05`'s writer, 2,000 generated tables; the count that tripped is written to the test's output and asserted at most 40); `TheDecision_RendersTheTextTwice_AndNoMore` (through the internal overload that takes the two render functions, each counting its calls: the cost is bounded by the number of renders, not by a clock, and R931's two rules add none); `AnOpenCornerOnALineWithARuleSegment_KeepsGridTablesOn` (the measured `+ K   + Mg  +-----+`: the `+` is a corner by the syntax, and the test pins the two spanning cells); `AnEmptyHeadingOutsideAnyTable_TurnsGridTablesOff_AndLosesNothing` (a line `#` alone, then a sound table: the library renders an empty heading, and the rule on an empty block does not ask where the block stands, so the sound table is shown as typed; a line `-` alone renders as a paragraph and costs nothing. Both renderings were read in planning). Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit.

### Task 3: The walker draws a grid table, reached by no job

**Files:**
- Modify: `src/Consultologist.Api/Email/ConsultDocumentPdf.cs` (`AppendTable`, `AppendCell`; the check of each table's boxes against the body area and of each word against its cell, and the stacked form, both behind `specVersion >= 32`; the standard path by spec version). A document parsed with `Pipeline31` holds no span and no block in a cell, and below 32 the fit check does not run, so no 31 or 5 to 30 PDF changes
- Create: `tests/Golden/Pdf32/` (page-text goldens for a grid table: plain, spans, a list in a cell, the stacked form, a pipe table drawn stacked), written by this task's tests under `GOLDEN_UPDATE_V32=1`
- Test: `tests/Pdf32GridTableTests.cs`, parsing with `Pipeline32` directly

- [ ] **Step 1:** Tests, each on a fictional table: `AColumnSpan_IsOneMergedCell`; `ARowSpan_IsOneMergedCell`; `ACellWithAList_DrawsTheList`; `ACellWithTwoParagraphs_DrawsBoth`; `ATableInACell_IsDrawnInsideIt`; `AHeaderRow_RuledWithEquals_IsAHeading`; `TheColumnWidths_AreTheRules`; `APipeTable_ThatFits_IsDrawnAsBefore`; *Review Focus* 2 (PdfPig: each word's box against the page's body area, and against its column's span worked out from the table's left edge and its column widths); `ARowTallerThanAPage_IsDrawnStacked_AndEveryWordIsInside`; `ASpanGroupTallerThanAPage_…`; `AWordWiderThanItsColumn_InAMiddleColumn_…`; `APipeTable_WithACellTooLongForThePage_At32_IsDrawnStacked`; `A31PipeTable_WithACellTooLongForThePage_DrawsAsBefore` (the same text at 31: the bytes of today's drawing, pinned before the change); `TheStackedForm_LeadsEachCellWithItsHeading`; `TheFooter_StillMovesNoWord_OnAPageWithATable` (`plan-37`'s footer); this task's own page-text goldens under `tests/Golden/Pdf32/`; `The30Golden_IsUnchanged`; `A31Note_DrawsAsBefore`; `HowManyOfTheWritersTables_AreDrawnStacked_IsReported` (`plan-05`'s writer, 2,000 generated tables: the count drawn stacked is written to the test's output and into the pull request, and nothing is asserted of it; see *Not verified*). Run: fail.
- [ ] **Step 2:** Implement with MigraDoc's `MergeRight` and `MergeDown` and cell elements. If MigraDoc gives no way to read a table's laid-out boxes before rendering, **block**. Full suite. Commit.

### Task 4: 32's text code and the Web take the document's pipeline, still at 31's

**Files:**
- Modify: `src/Consultologist.PackageFormat/V32/PlainConversion.cs` (a parameter for the pipeline chooser, `For` until Task 5; its own writer for a table behind `bool tableWriter`, `false` until Task 5), `V32/Templates/MarkdownLineEndings.cs` (the same parameter); `src/Consultologist.Web/Shared/WorkflowEditor/MarkdownPreview.cs` (`Render(text, specVersion)` takes its pipeline from a chooser that is `For` until Task 5, and keeps the last text's decision); `Shared/Create31/RunView31.razor` (passes `Detail.PackageSpecVersion`), `MarkdownInput.razor` (the new parameter `SpecVersion`), `Shared/Create31/Input31.razor` (the same parameter, passed down) and each place that draws an `Input31`, and `Pages/Consults.razor` (passes `packageSpecVersion`); for a 31 job that is 31, so nothing a 31 job shows changes
- Not changed: `V32/Templates/MarkdownEscape.cs` (D5); `Shared/Profile/LetterDetailsCard.razor` (R757)
- Test: `tests/V32Logic/PlainConversionTests.cs`, `tests/V32Templates/…`, `tests/Consultologist.Web.Tests/`

- [ ] **Step 1:** Tests: `EscapedText_ReadsBackAsItself_UnderPipeline32` (20,000 texts from a fixed seed, as `plan-05`'s D5, with `+`, `-`, `=`, `|` and line starts weighted: the property holds with no change to the escape); `AGridTable_ToPlain_IsItsCellsText_OneRowALine`; `TwoBlocksInACell_AreTwoLines`; `AParagraphAfterATable_StartsItsOwnLine`; `APipeTable_ToPlain_DiffersFrom1_0_0_OnlyByTheLineAfterIt`; `ATextThatTripsTheGuard_ToPlain_IsAsAt1_0_0`; `ABodyWithAGridTable_KeepsItsLineEndings`; bUnit: `TheRunView_PassesTheJobsSpecVersion`, `TheMarkdownInput_PassesThePackagesSpecVersion`, `Input31_PassesItsSpecVersionDown`, `Consults_PassesThePackagesSpecVersion`, `A31Job_DrawsAsBefore`. With the parameters at their Task 4 values every existing test is unchanged. Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit.

### Task 5: The switch

**Files:**
- Modify: `src/Consultologist.PackageFormat/ConsultMarkdown.cs` (**adds** `Extensions32`, the fourteen names in order, beside `Extensions31`: no earlier plan creates it, and `plan-05` adds `Pipeline32` alone; `For` is not changed, R890); V32's `PlainConversion.cs` (`Version` 2.0.0; the chooser is `ForDocument`; the table writer on), `V32/LockCompiler.cs` (the builtin's version), `V32/Templates/MarkdownLineEndings.cs`; `Email/ConsultDocumentPdf.cs` (asks `ForDocument` with the prepared text, and answers whether grid tables were used through the new overload); `V32/DeliveryChannels.cs` (calls the new overload; the log line of D4); `Web/Shared/WorkflowEditor/MarkdownPreview.cs` (the chooser is `ForDocument`). **Not changed:** `tests/ConsultMarkdownTests.cs:71`, which asserts `For(32)` is `Pipeline31` and stays true (R890)
- Create: `tests/Consultologist.Web.Tests/Golden/Preview32/` (HTML goldens for the texts of `tests/Golden/Pdf32/`)
- The package-format pin moves; `_contracts/` deleted
- Regenerate: every 32 `lock.json` and what hashes it; the 32 conformance export

**What moves, and nothing else:**
- every 32 `lock.json` and `lockHash`, by `plain_conversion` 2.0.0, which every lock writes; `publish.json` where it names the lock; the record's versions for a 32 job;
- `v32/constants.json`'s `markdig.extensions`;
- the two new conformance families.
- **Does not move:** any rendered text, prompt, `inputHash` or deliverable in the fixtures (none holds a line that begins a grid table, and none applies `plain` to a table); `sent-before.json` (`plan-13`); `markdown-escape-vectors`; any 31 file; any 31 or 5 to 30 PDF; `Toolchain.cs`. A moved prompt or render is a **block**.

**Earlier plans' tests this task turns:** every V32 golden that holds a `lock.json` (`plan-21` names none of its own; the lock's `plainConversion` version moves, and the builder finds the goldens by search and lists them); `plan-32-rerun-comparison.md`'s fixtures if they pin `versionsRan` (a rerun across this switch reports `engine_version`, by R690); the Web's preview tests at 32.

- [ ] **Step 1:** Write the failing tests: `For_IsNotChanged_AndFor32_IsPipeline31` (green before and after; it is here so that the switch cannot move it); `Extensions32_AreTheFourteenOfTheContract_AndPipeline32IsBuiltFromThem` (the names equal `v32/constants.json`'s `markdig.extensions` in order, and `Extensions31` is still the thirteen); `NoProductCode_NamesPipeline32_OutsideConsultMarkdown` (the reference test of *The pipeline for a document*); `TheFrozenChannelsRender_KeepsItsSignature` (the five-argument overload is still there and returns the bytes); `AZeroWidthSpaceInsideARule_IsJudgedAfterItIsTakenOut`; `TheScreenAndThePage_UseOnePipeline_ForTheSameDocument` (a well-formed table: both draw it; the dose text: neither does, and the dose line is there once in both); `A32JobsPdf_DrawsAGridTable`; `EveryFixture_RendersTheSameText`; `WhenGridTablesAreTurnedOff_EachDrawingWritesOneLogLine_WithNoTextAndNoHash` (three attempts: three lines, each with its attempt's number); `ADeliverableWithNoPdfKind_WritesNoLine`; the preview goldens; in the browser run, `APreviewOfFiftyThousandCharacters_IsMeasured` (the time is reported, with one preview and with two open; over 250 ms with one is a **block**).
- [ ] **Step 2:** Wire, move the pin, regenerate; read the diff against the list.
- [ ] **Step 3:** Full build and suite; `.github/scripts/run-e2e.sh`. Open the pull request into `m40-build` with the runbook's body. Under *Goldens to review*: each PDF page-text golden and each preview golden beside its text.

---

## Carried

- **Slice 6, area 18:** the bulk publish door republishes every 32 package after this switch (every lock moved).
- **Area 19:** Create and History at 32 use `ForDocument` through the two call sites; the Profile card's preview version (R757).
- **Area 20:** Owner action 2 joins the dev run. Whether a clinician is told when grid tables were turned off for a document (R754) is looked at again with the first real converted files.
- **`plan-05`'s table writer:** a cell whose text holds a `+` at a column boundary under a column span, and a hard break's backslash that the library leaves as text in a spanned row, each make the guard turn a document's grid tables off; so does a row in which a lone `+` stands at a column of the rule (R889). Whether the writer pads such a cell is the writer's plan's; this plan's property test reports how often it happens.
- **Every plan after the switch, and Milestone 41:** a change to the guard's definition is a new `plain_conversion` version, every 32 lock moves and every 32 package is published again (R931, D3a). A fault found in the guard after the switch is weighed against that cost before it is corrected.
- **Later:** a Markdig newer than 0.41.3 is weighed for every spec version together, with its release notes read; the guard stays whatever the version, since 1.8.0 still loses text.

## Points ruled after the revision (R753 to R755 and R757, 2026-12-27)

1. **R753.** Markdig stays at 0.41.3, and the guard is a comparison: a 32 document uses grid tables only when the words it renders with them equal the words it renders without them. It replaces the guard R745 described. Measured: 0 faulty of 500 generated texts on either version, and 200 well-formed tables still tables. **The comparison of words was since replaced by R857,** below; Markdig's version stays.
2. **R754.** When the guard trips, the whole document goes without grid tables, with one log line and nothing said on screen. To be looked at again with the first real converted files.
3. **R755.** A table that does not fit the page is drawn stacked: each row a short block, each cell a paragraph led by its column's heading.
4. **R757.** The Profile card's letter preview stays at 31 until area 20.

## Points ruled after the second independent read (R857 and R858, 2026-12-27)

1. **R857.** The guard compares every character that is not white space, outside rule lines and cell pipes. It replaces R753's comparison of words. It was measured again with symbols and with lists in cells: see *Measured for R857*. An ordered list in a cell does not trip it. It trips on 34 of 2,358 generated well-formed tables, and in each of those the library itself lost a `+` or left a backslash as text.
2. **R858.** The stacked form of R755 applies to every table at 32, pipe tables too, and to no older version.

## Points ruled after the third independent read (R889 and R890, 2026-12-27)

1. **R889.** The guard takes a lone `+` at a remembered column out only on a line that also holds a rule segment. It changes the definition of R857 and R872. Measured: of 20,000 generated tables with a lone `+` at a column, none passes with a `+` lost, where 8,280 did; every number measured for R857 holds. Its unmeasured case, a line with both a rule segment and a lone content `+`, was measured by the fourth reader: the guard passes, and the `+` is a corner by the syntax.
2. **R890.** `ConsultMarkdown.For(32)` gives 31's pipeline. The grid-table pipeline is reached only through `ForDocument`, the guard itself and tests.

## Points ruled after the fourth independent read (R931, 2026-12-28)

1. **R931.** The guard gains two rules: "not safe" when the rendering with grid tables holds an empty list item, heading or quote; and when a line outside every table region begins a rule and is not a full rule. A dropped cell that held only an image, or only a pipe in a code span, joins R872's accepted cost. Measured on one reader's generators: no real case then passes. After the switch each change of the guard is a new `plain_conversion` version and every package published again.

## Verification (end to end)

1. `dotnet build Consultologist.sln`, the suite without E2E, and `.github/scripts/run-e2e.sh` are green.
2. The switch's golden diff holds only its "what moves" list.
3. On dev, Owner action 2.

## Not verified while planning (the builder reports, and stops where noted)

- Anything on 32's shape. `Pipeline32` was measured as `Pipeline31`'s thirteen extensions with `UseGridTables()` after `UsePipeTables()`, without the link-scheme extension; `plan-05`'s own builder may differ.
- Whether `plan-05`'s table writer's output keeps grid tables on. The generator of *Measured for R857* is the planning agent's, not the writer; the writer's own rate is the property test's to report, and over 2 in 100 is a **block** (Task 2).
- The time of one decision in the browser. **Block** over 250 ms (Task 5).
- ~~Whether Markdig's reported faults differ inside a block quote or a list item under the new guard.~~ **Measured by the third reader:** the 8,000 texts in a block quote, all 2,261 faulty caught; in a list item, 2,253 of 2,255, the other 2 the measure's false alarms.
- ~~A line that holds both a rule segment and a lone content `+` (R889's unmeasured case).~~ **Measured by the fourth reader:** the guard passes, and the `+` is the corner of a rule left open, by the syntax's own reading (see *Measured by the fourth reader*).
- Whether R931's two rules have holes of their own. They were measured on the fourth reader's generators only.
- Whether `Module.ResolveField` reads every method body of the Web's assembly as the reference test needs; if a body cannot be read, the builder says which and how it was covered.
- **A guess, not measured:** a grid table's declared column widths have no floor. The walker takes a declared width as given, and its 2 cm floor is for undeclared columns only (`ConsultDocumentPdf.cs:504-510`, read); Markdig declares every grid column from its dashes, so a three-dash column of an 80-character rule is about 0.6 cm. With D8 and the "word wider than its cell" check, ordinary converter tables with one short column may often be drawn stacked. Task 3's `HowManyOfTheWritersTables_AreDrawnStacked_IsReported` gives the number, and the builder brings it to the owner before the switch.
- Where each `Input31` is drawn, and that each such place can give the package's spec version (Task 4).
- The time of a decision with two previews open on one page.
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

## Revisions (2026-12-27, after the third independent read)

Each finding's source was opened before the change, and the planning agent ran the reader's two programs again.

| Finding or ruling | Change |
|---|---|
| Finding 1; R889 | The guard passed a table that had lost a lone `+` at a column of the rule: 8,280 of 20,000 generated. Point 3 of the definition takes such a `+` out only on a line that holds a rule segment; the measurement, its numbers and what was not measured are stated; two named tests, and a lone `+` in both generators' tokens; the contract's document vectors hold the two rows |
| Finding 5; R890 | `For` is not changed, and `For(32)` stays `Pipeline31`; the shared test at `tests/ConsultMarkdownTests.cs:71` and `plan-05`'s do not turn. The reference test is over the product assemblies and the field `Pipeline32`, which could not be held as the earlier one was worded |
| Finding 6 | `ATextInACodeFence_IsLeftAsItIs` had no rule behind it. Replaced by a test of the measured answer; the fence is named under what the guard costs |
| Finding 9 | The Web change is four views and one class: `MarkdownInput` and `Input31` gain a parameter, `Consults.razor` and `RunView31` pass a version they hold. The constraint on the Web's markup is reworded |
| Finding 10 | Whether grid tables were used is answered by a new overload of `Render`; the overload 31's frozen channel calls keeps its signature, with a test |
| Finding 16 | A guess, kept as one: declared widths have no floor, so tables may often be drawn stacked. The builder reports the count from the writer's tables before the switch |
| Finding 17 | Columns are remembered downward as the region is read; the preview's one remembered text is stated, with two previews measured |
| The block quote and the list item | Measured by the third reader; the *Not verified* line is struck |
| Finding 12 | Not this plan's: reported to the planning agent |

## Revisions (2026-12-28, after the fourth independent read)

Each finding's source was opened before the change, and the planning agent ran the reader's program again, with and without R931's two rules.

| Finding or ruling | Change |
|---|---|
| Findings 1, 2 and 3; R931 | The guard passed a `+` or `-` that was the whole of a row's first cell (drawn as an empty bullet), and a repeat and a loss of the same characters. Point 4 of the definition has three conditions now: the characters agree; no line outside a table begins a rule without being one; the rendering with grid tables holds no empty list item, heading or quote. Both patterns are written out. A dropped cell that held only an image or a pipe in a code span is an accepted cost. The measurement and its numbers are a new table |
| Finding 4 | The generators draw the new content, the text test is judged by count and by the order of lines, and the plan says the tests end green only with R931's rules in the definition; four named tests |
| Finding 5 | R889's unmeasured case is measured: the three "not measured" lines are replaced, and a test pins the open corner |
| Finding 7 | Task 5 adds `Extensions32`, with its test; no earlier plan creates it |
| Finding 12; R931 | The guard is a contract: a later correction is a new `plain_conversion` version with every package published again. D3a, *Carried*, and the contract's text say so; the vectors hold this read's cases |
| Finding 13 | "The goldens of Task 1" is this task's own; the counting test has a seam, an internal overload that takes the two render functions; the reference test names its project and its means; "Why it holds" is reworded as measured, not proved; the order of a multi-line cell is named under what the guard does not see |
| Findings 6, 8 to 11, 14, 15 | `plan-36` and `plan-37`'s |
| Part 02 § 1.5 and R889's sentence in the rulings | Not this plan's: reported to the planning agent |
| Cross-plan pass after the fourth read (2026-12-28) | The lock goldens this task turns are found by search, since `plan-21` names none; `plan-05` is told that `Extensions32` is this plan's and that `Pipeline32` is built from it |
| R968 | The cost of R931's empty-block rule, a line holding only `#` costing a document its grid tables, is ruled to stand |
