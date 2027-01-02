# specVersion 32 documents on `Pipeline32`, with grid tables that never drop or repeat a line Implementation Plan (Milestone 40, area 17c: the third pull request of area 17)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-27 in planning. It is not approved.** A first draft held all of area 17 in one plan. The owner ruled its fifteen open points (R729 to R743), and R729 cut the area into three pull requests; this is the third. An independent reviewer, who did not write the draft, then read it against the sources and made its own measurements of the Markdown library and the PDF library; its findings are applied, and the owner ruled the nine points it raised (R744 to R752). The newest Markdig was then measured for R745. A second independent reader, who wrote none of it and saw no earlier review, read it on 2026-12-27 and measured the guard again; it found the guard of R753 blind to text made of symbols, and the owner ruled its points (R857 to R860). A third independent reader read it on 2026-12-27 as revised, wrote the guard again from this plan's words alone and measured it; it found that the guard passed a table in which a lone `+` of a cell had been lost, and the owner ruled its points (R889 and R890 for this plan). A fourth reader then measured the guard with a generator of its own and found three more kinds of document it passed with a fault; the owner ruled two more rules for it (R931), and this plan states what every later change of the guard costs. A fifth reader wrote the guard again on 2027-01-02 and found eight documents that passed R931's second rule with a repeat and a loss that cancel; the owner ruled a wider pattern for that rule (R1037) and one more accepted cost (R1038). The reviser then ran the corrected guard and found three more kinds of document it passed with a fault. The owner held the plan as not ready and asked for one study (R1046). The study measured the guards on 150,000 generated documents under two versions of the library, and the owner ruled a guard of another kind (R1051 to R1053): it compares the words of the two renderings in order, and it holds no pattern on the source. That guard was then written again from this plan's words alone and run on the study's documents. Nothing in any of it shows the guard safe. The sections *Revisions* at the end list what changed.

## Context

Area 17 is the last area of slice 5 (#1609); it is three pull requests (R729). This plan follows `plan-36-publish-rules-and-empty.md` and `plan-37-delivery-row-and-messages.md`. Area 04 built a 32 pipeline with grid tables for checking the converter's output only (R377; `plan-05-converter-word.md`, `plan-06-converter-service.md`), and its converters write a grid table wherever a table has a span (R299, R388). Until this plan a 32 document that places such a table shows its rules as text.

The build is run by factoryctl as area `17c` of build `m40`, on branch `m40-area-17c`, into `m40-build` (R1012: the third plan of an area takes the area's id with a `c`; `plan-36` is `17` and `plan-37` is `17b`). The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**What it holds:** `Pipeline32` for a 32 job's documents (R377, R740); the rule that the pipeline never drops or repeats a line (R745), held by a guard that compares the words of the two renderings in order (R1051, with R889's rule, R931's rule on an empty block, and R1052); the PDF walker drawing spans and blocks in a cell, and every table at 32 that does not fit drawn stacked (R755, R858); `plain()` 2.0.0 (R750); the Web's three call sites passing the job's own spec version (R751).

**Not this plan's:** everything in plans 36 and 37. **Slice 6:** areas 18 to 20. Nothing below 32 changes.

**Goal:** a 32 job's documents are parsed and drawn with grid tables, on the page and on the screen alike, and no text is ever lost, repeated or drawn off the page because of one.

**Architecture:** the pieces are written first and reached by no job, the contracts pushed and not pinned, then one task switches them on (R331, R332). Markdig stays at 0.41.3. Before a 32 document is parsed, one function decides whether grid tables are used for it: they are used only when the words the document renders with them are, in order, the words it renders without them once its table regions' rules and cell pipes are taken out, the words inside one table being allowed their cells' order, and only when three further tests find nothing (R1051, R1052, R889, R931). `ConsultMarkdown.For(32)` keeps giving 31's pipeline, so the pipeline with grid tables is reached only through that function (R890). At 32 any table, grid or pipe, that the PDF library cannot lay out inside the page and inside its cells is drawn in stacked form (R858); below 32 the walker draws as today.

**Tech Stack:** .NET 10, Markdig 0.41.3, PDFsharp-MigraDoc 6.2.4, PdfPig 0.1.15 (tests), xUnit, bUnit. No new package, and no package's version changes.

**Spec:** `design-32/02-formats-and-inputs.md` § 1.5 (the paragraph "The Markdown pipeline", with R745); `input-kinds.md`, § The converter; `design-rulings.md`, R25, R299, R331, R332, R377, R388, R683, R729, R740, R745, R750, R751, R753 to R758, R857, R858, R872, R873, R889, R890, R931; `plan-05-converter-word.md`, `plan-06-converter-service.md`, `plan-13-catalogues-and-using.md`, `plan-21-formatter.md`, `plan-01-scaffold.md`. Also `design-rulings.md`, R968; R1012, R1037 (since replaced) and R1038 (the fifth read); and R1046 and R1051 to R1053 (the study).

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

- **The newest version cures the repeated line and not the lost text.** So a guard is needed on either version. The study (R1046) ran the same 147,515 generated documents under both on 2027-01-02: of the 92,739 documents of words that are faulty under 0.41.3, 89,469 are still faulty under 1.8.0, all by a loss, and none has a repeat; no document of words that is sound under 0.41.3 is faulty under 1.8.0. The lone `+` after an empty cell, and the two paragraphs run together in a table in a cell, are the same on both.
- **The version is not changed (R1051).** One Markdig serves every spec version. With grid tables **off**, the two versions render 6,224 of the study's 147,515 documents differently (4.2%; and 1 of the 700 texts above): a definition written `: x` with one space is a definition list on 1.8.0 and a paragraph on 0.41.3; `1.+-` / `---` in a quote is a heading on 1.8.0; a no-break space at a line's start is kept. Those documents are dense in markers, so the rate is not a real document's. But it is 31's and older jobs' output that would move, and that is why a newer Markdig was not chosen as the way forward. It is also a new major version whose release notes were not read (they are on the project's site; only a package restore was allowed).

### The guards that were tried, and the one that is used (R1051)

| Guard | What it does | Measured |
|---|---|---|
| Comparison of words as a set (R753; **replaced**) | Render the document with and without grid tables; compare the runs of letters and digits | Blind to text made of symbols: of 3,295 generated texts it passed, 201 had a different count of a symbol (the second read) |
| Pattern (not chosen) | Before parsing, put a backslash before a rule line that no well-formed table follows | Inside a block quote the repeat and the loss both survive, and inside a code fence it writes a visible backslash |
| Comparison of characters (R857, with R889's rule; **replaced**) | The characters of the two renderings, white space dropped, counted | Blind to a repeat and a loss of the same text: it passes 12,408 of the study's 19,841 such documents |
| The same with R931's two rules, the second held to R1037's pattern on the source (**replaced**) | Also "not safe" for a line outside a table that holds `+-`, `+=` or `+:` after white space or `>` | It passes 2,323 of the 19,841, and it refuses all 23,059 sound tables that stand beside a line such as "K +: raised" |
| A newer Markdig (not chosen) | 1.8.0 repeats no line, so no check of order would be needed | 31's output would move: see *The Markdown library* |
| **Comparison of words in order (R1051; used)** | Defined under *The guard, exactly* | below |

### What the first five reads found of the library (2026-12-27 to 2027-01-02)

Each row is a fact of Markdig 0.41.3 with grid tables on, measured on fictional text by the read named. The guards those reads measured are replaced, and their numbers are not this guard's; their programs are under `/home/factory/Projects/M40/`: `scratch-second-read/area17/guard/`, `scratch-third-read/area17/g3/` and `g4/`, `scratch-fourth-read/area17/g5/`, `scratch-fifth-read/work-35-38/g6/` and `scratch-fifth-read/revise-38/`.

| Fact | Read |
|---|---|
| A cell beyond the rule's last column is dropped, symbols and all: `\| K \| 5.9 \| ↑↑ \|` under a two-column rule drops "↑↑". A line after `+-`, or after a rule that opens no table, is printed twice | the second |
| A `+` of a cell's text at a column boundary under a column span is taken as a rule's corner and lost ("+++" becomes "++"); a hard break's backslash in such a row is left as text | the second |
| A lone `+` at a column of the rule with a space on each side (`\| K   + Mg  \|` under `+-----+-----+`; "HIV    + today") is taken as a column boundary, and the `+` is gone | the third |
| A grid table typed inside a code fence is shown as typed; the two sides then differ, and the answer is "not safe" | the third |
| A `+` or a `-` that is the whole of a row's first cell is drawn as an empty bulleted list, and the mark is not shown | the fourth |
| A repeat and a loss of the same text cancel in any count: "Dose:" / `+-` / "5 mg" / a blank line / `+-----+-----+` / `\| a   \| b   \| 5 mg \|` / `+-----+-----+` prints "5 mg" twice and drops the cell "5 mg" | the fourth |
| On a line that holds a rule segment, a `+` at a remembered column (`+ K   + Mg  +-----+` under a three-column rule) is the corner of a rule left open: "K" and "Mg" are two cells that each span two rows, and nothing is lost | the fourth |
| Two row lines with no rule between them are one row, and the library prints each column's lines together | the fourth |
| A row, or a cell, whose whole text is `---`, `***`, `___`, a code fence or a footer mark (`^^`) is drawn as a line, an empty code block or an empty footer; `---` under a line of a cell makes that line a heading | the fifth |
| A repeat starts at a `+-` after many kinds of start of line: two list markers, a quote after a marker, a letter or roman marker, a definition, a footnote or a footer with or without a space, and the first line of a grid table's own cell | the fifth, and its reviser |

### Measured by the study (R1046), and for R1051 to R1053 (2027-01-02)

The study is a throwaway project outside the repository, `/home/factory/Projects/M40/scratch-fifth-read/study-38/` (`NOTES.md`, `src/`, `scripts/`, `out/`): Markdig 0.41.3 and 1.8.0 from the local package cache, no network, fictional text, HTML renderings only. Below, **the study's check** is the guard of *The guard, exactly* without its condition (d), and **this plan's guard** is all four conditions. The reviser wrote this plan's guard again from the words of *The guard, exactly* alone (`/home/factory/Projects/M40/scratch-fifth-read/revise-38b/src/Plan.cs`) and ran it beside the study's programs on the same documents; every number in the rows "this plan's guard" is from that run.

**Generator 1: 150,000 documents from seed 38, 147,515 distinct.** What it draws, and how a document is judged faulty by its twin, is written out under Task 2 (`GeneratedDocuments_PassNoFault_OutsideTheAcceptedKinds`). Most documents are faulty by construction, since the table drops a cell:

| Class | Documents | Sound | Loss only | Repeat only | Repeat and loss |
|---|---|---|---|---|---|
| words ("5 mg", "K 5.9", "(+)", "↑↑", "n/a", "Review in 6 weeks") | 106,511 | 13,772 | 69,632 | 3,266 | 19,841 |
| marks (the payload is a Markdown mark alone) | 26,782 | 3,746 | 18,872 | 443 | 3,721 |
| lone plus (a row with a lone `+` at a column of the rule) | 14,222 | 371 | 13,849 | 2 | 0 |

**Faulty documents passed**, of those 147,515:

| Guard | words: repeat and loss (19,841) | words: other faulty (72,898) | marks: faulty (23,036) | lone plus: faulty (13,851) |
|---|---|---|---|---|
| Characters alone (R857, R889) | 12,408 | 0 | 9,855 | 8,862 |
| Characters with R1037's pattern | 2,323 | 0 | 1,155 | 2,346 |
| The study's check | 0 | 0 | 2,146 | 6,796 |
| **This plan's guard** | **0** | **0** | **2,146** | **0** |

- The 2,323 are the fifth reviser's three kinds and no other: a footnote or footer opener with no space before the `+`, and a `+-` in a grid table's own cell.
- **The 6,796** are all a lone `+` after an empty cell (`|      + Mg   |` under `+------+------+`): the `+` is not shown, and both sides agree, because point 3 takes the `+` for a list marker at the start of a piece. Condition (d) refuses all of them (R1052). It also refuses one document of the 147,515 that the twin calls sound.
- **The 2,146 that this plan's guard passes,** by kind. None has a filler word or a payload's letter or digit lost or printed twice, but the last:
  - 1,984: a mark that is the whole of a cell, or of a row's only filled cell (`---`, `***`, a code fence), drawn as a line or an empty block. R1038's kind.
  - 155: a mark printed as characters after a `+-` line, where 31 draws a line, and the same mark drawn as a line in a table's first cell. The two cancel in the order of the words. R1053's kind (143 that the twin calls a repeat and a loss, 12 it calls a loss).
  - 6: a mark that is a later line of a cell: in 3 a `-` under a `+=` line, which makes that line a heading, as `---` does; in 3 a code fence under a `+-` line, which opens an empty code block. They are of R1038's kind but for "the whole text": see *What it does not see*.
  - 1: an unclosed code fence in a footnote (document 64640). With grid tables off the fence hides the words after it; with them on it does not. The twin calls it a repeat, and nothing is printed twice.
- What the order of the words alone misses, and the rectangle rule is there for: condition (a) alone passes 2,748 of the 19,841. In each an empty cell stands before a dropped extra cell (`|      | 5 mg |` under `+------+`), so that the repeated words and the dropped words are neighbours, or the extra cell is on the opener's own table.
- **How the twin can be wrong.** It judges the generator's words, not every character: among the 7,447 sound documents the study's check passes, 3 show the run's own characters differently, each a `+-|` in a pipe table. "Repeat" means "more often than with grid tables off" (the footnote above). A mark in a cell is always a "loss" by it. About 45 documents were read by eye with both renderings, and none contradicted its class.

**Sound documents: generator 2, 44,000 from seed 77, 40,526 distinct** (written out under Task 2, `GeneratedSoundTables_KeepGridTablesOn`). Sound means: every word once and in order, every character the generator wrote is in the rendering, and a table was made.

| Set | Documents | Refused by characters with R1037's pattern | Refused by this plan's guard |
|---|---|---|---|
| Prose only, two to seven blocks of ordinary Markdown | 3,839 | 2,385 (there is no table to lose) | 0 |
| A sound grid table with no prose, plain prose or rich prose | 13,628 | 0 | 0 |
| A sound grid table beside a line such as "K +: raised", "HIV +- today", "x +=2" | 23,059 | 23,059 | 0 |

**The second read's 3,000 well-formed tables** (seed 4321; 642 hold a table in a cell):

| What | Characters (R857) | The study's check | This plan's guard |
|---|---|---|---|
| Passed, of 3,000 | 2,932 | 2,566 | 2,533 |
| Of the 2,324 flat tables rendered faithfully: refused | 0 | 0 | 0 |
| Of the 34 flat tables rendered unfaithfully: passed | 0 | 0 | 0 |
| Of the 642 with a table in a cell: refused | 34 | 400 | 433 |

- The 366 more that the study's check refuses all hold a table in a cell. One was read by eye: two paragraphs of an inner cell were printed run together, with no space (the fault of *What it does not see*'s last point, which the guard of characters could not see). **The other 365 were not read one by one.**
- The 33 more that condition (d) refuses were not read: in each, by the rule's own words, a cell's text begins with `+` at a column where the rule of a table in a cell stands in another row. That costs those documents their grid tables and no text.
- One decision on a 54,465-character document: 4.0 to 4.3 ms for the guard of characters, 5.0 to 5.4 ms for the study's check, in a release build on the planning machine. Condition (d) reads the source once more and was not timed apart.

**The hand documents.** 101 documents: the fifth reader's 18, its reviser's 64 and 3, and the study's 16. 84 are faulty by the twin (for a hand document: the last "5 mg" changed to "7 kg"). The guard with R1037's pattern passes 10 of the 84. **This plan's guard passes none of them.** It passes 12 documents, each sound by the twin, and refuses 5 the twin calls sound: `b7`, `c1`, `p3`, `t5` and `f4` (`f4`'s lost `+` is not a word the twin judges). The documents that matter are written out under *The hand documents*, each with its answer.

**The guard was built from this plan's words, and agreed.** Round 1: conditions (a) to (c), written from this section alone, gave the study's check's answer on every one of the 150,000 generated documents and the 101 hand documents: 0 differences. No second round was needed. The reviser had read the study's code, so this shows the words can be built as measured, not that they can be read only one way. Eight other readings of single sentences were therefore run on the same documents, each changing at least one answer unless it says none: a tag taken out and not replaced by a space (112 of 147,515); only ASCII white space splitting words (1); a cell's words counted in the cell around it too (137 of the 3,000 tables); an empty piece written (76); entities decoded before the tags are taken out (65); the count of words not compared, only the cells' order (11 unfaithful tables of the 3,000 then pass); no blank line written after a region (none); and, for (d), only the columns of full rules remembered (none of the 147,515, but a lone `+` after an empty cell of a table in a cell then passes: `f6`). Each of those sentences is therefore stated in the definition.

**Not run:**

- Real text: none, by rule. How often a real document holds any of these shapes is not measured.
- The PDF writer, the browser and `plain()`: only HTML renderings were compared.
- `\r\n` line endings, but for one sound hand document that passes either way.
- Openers inside a grid table's cell beyond six kinds (first column, second column, in a quote, in a list item after `-` and after `1.`, last row of a one-column table); tabs inside rows beyond two hand documents; documents of more than two tables; a lone `+` with a twin.
- The earlier reads' other corpora (the 8,000 and 30,000 mixed texts, the 20,000 and 30,000 tables with a `+` in place of a pipe, the 60,000 tables of marks) against this plan's guard. Every document condition (a) passes, the guard of characters passes too (equal words give equal characters; 0 exceptions in 147,515), so a loss the earlier guard caught is still caught.
- **Markdig 1.8.0 as the way forward.** It was run on the same 147,515 documents, and the numbers are under *The Markdown library*; it was not chosen because 31's output would move (4.2% of these documents). Its PDF walker, the Web under it, its release notes, and 5 to 30's pipeline were not measured. No version other than 0.41.3 and 1.8.0 was run.

- **Measured, not proved. Nothing here shows the guard safe.** Five reads each found a kind of document that the guard of the day passed with a fault, each by drawing content the earlier generators did not. The study drew 84 kinds of block opener and found two more kinds besides (the lone `+` after an empty cell; the paragraphs run together). This guard passes no faulty document of the words class and none of the lone-plus class among 147,515, and it passes the four kinds listed above. A generator that draws other content may find another kind.
- **What it costs:** when any part of a document is answered "not safe", the whole document is parsed without grid tables (R754), and a real grid table in it is shown as its typed characters, as at 31. Nothing is lost. These documents lose their grid tables though a table in them may be sound: a rule line that opens no table; a grid table shown as typed inside a code fence; **a grid table typed inside a block quote** (`p3`: a quoted rule is not a full rule), or begun on a list item's own first line (a table indented under an item's text, after a blank line, passed: one document run); **a table region that is not a rectangle** (a row longer or shorter than its rule, or indented otherwise); **a table in a cell with two paragraphs in an inner cell**, and 400 of the 642 generated tables with a table in a cell; a list item, a heading or a quote that the rendering with grid tables leaves empty, wherever it stands (a line `#` alone: R968 rules that cost to stand); a cell whose text begins with `+` at a column remembered from a table in a cell (33 of 642). A line of prose that holds `+-`, `+=` or `+:` **no longer costs anything** (23,059 of 23,059 pass).
- **What it does not see.** Each of these is passed, and each is accepted:
  - **A mark that Markdown reads as a mark (R1038).** A cell, or every filled cell of a row, whose whole text is a thematic break (`---`, `***`, `___`), a code fence or a footer mark is drawn as a line or an empty block, and the characters are not shown; no word is lost. The study also met such a mark as a later line of a cell (6 documents: a `-` or `---` under a line makes that line a heading, and a fence under a line opens an empty code block). R1038's words say "whole text"; the 6 are recorded here as the same reading of the cell's own Markdown, and were told to the owner.
  - **A mark drawn as a line in one place and printed as characters in another (R1053).** `- >+-` / `  > ***`, then a table whose first cell is `***`: the two cancel in the order of the words, and no word differs (155 generated documents; `m1`).
  - **An unclosed code fence in a footnote** (`m2`): grid tables on show words that 31 hides inside the fence. Nothing is printed twice and nothing is lost.
  - A hard break's backslash that is the whole of a cell's line (R872): it is not shown.
  - The order of a table's words among its cells: that is what a table is, and condition (a) allows it and nothing more. A change of order outside a table, or inside one cell, is seen.
  - **Not among them any longer:** a dropped extra cell that held only a list marker (R872), only an image, or only a pipe in a code span (R931). Its row is longer than its rule, and the rectangle rule answers "not safe" (run on one document of each of the last two).
  - **Seen, and refused: two paragraphs in a cell of a table in a cell.** The library prints them run together: "Review" / a blank line / "5 mg" in the inner cell is printed "Review5 mg" (`f1`; on 0.41.3 and on 1.8.0). The guard of characters dropped white space before it compared and said safe. Condition (a) compares words, "Review5" is not "Review", and the answer is "not safe": the document is shown without grid tables, as typed, and the two paragraphs stay apart.
- **The guard is a contract, and a correction to it is not free.** `plain()` uses `ForDocument`, so the guard's answer is in a prompt's text, and Task 1 puts its definition in the format's contract with vectors. It was corrected after each of five reads and rewritten after the study. After the switch every further correction is a new `plain_conversion` version: every 32 lock moves again and every 32 package is published again (R931). It is carried to *Carried*.
- **A fault in the library that the guard catches and does not cure:** a `+` in a cell's text at a spanned column boundary; a lone `+` of a row at a column of the rule (R889, R1052); two paragraphs in a cell of a table in a cell. `plan-05`'s writer can avoid the first two by padding such a cell by one column; that is the writer's, and it is carried to *Carried*.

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
| No fixture, test or contract file holds a line that begins `+-`, `+=` or `+:` | searched twice; the study searched `tests/` and `src/` for a rule line and found no grid table |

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

## The pipeline for a document (R745; the guard by R1051)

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

**The guard, exactly** (R1051, with R1052 and R1053. Points 1 to 3 are R857's, as R872 and R889 changed them. Points 4 to 6 replace R857's comparison of characters, R931's second rule and R1037's pattern; R931's rule on an empty block is kept. It holds no pattern on the source outside a table region). Throughout: a column and a length are counted in UTF-16 code units, as .NET counts a `string`; "white space" is what `char.IsWhiteSpace` answers; "trimmed" is `string.Trim()`; the text's lines are what splitting at `\n` gives once every `\r\n` is read as `\n`.

1. **A rule segment** is `+`, then one or more of: an optional `:`, one or more of `-` or `=`, an optional `:`, and `+`. As a pattern: `\+(?::?[-=]+:?\+)+`. **A full rule** is a line that, trimmed, is one rule segment and nothing else.
2. **A table region** is a full rule and every line after it, up to the first line that, trimmed, does not both begin with `+` or `|` and end with `+` or `|` (an empty line ends it). Regions are found reading downward; a line inside a region begins none.
3. **`WithoutTableRules`** copies the text, and in each table region:
   - reads the region's lines downward, and on each line first takes out every rule segment, wherever it stands on the line, and remembers the column of each `+` in it, counted from the line's start. A column is remembered from the line it stands on and for every line below it in the region, not for a line above, and not in another region;
   - **only on a line that holds a rule segment (R889):** takes out a `+` that stands at a column remembered so far, when the character on each side of it, read on the line as typed, before anything is taken out, is a space, a tab, `-`, `=`, `|`, `:`, or there is no character on that side, the line's start or its end (the corner of a rule left open by a row span). On a line with no rule segment a `+` is never taken out: it is a cell's text, and if the library drops it the two sides differ;
   - takes out every `|` that no backslash stands before;
   - in each piece that these leave (a piece is a longest run of characters of the line that were not taken out), trimmed: takes out a list marker at its start (`-`, `*` or `+`, or one to nine digits and `.` or `)`, then white space, then something more; as a pattern, `^(?:[-*+]|\d{1,9}[.)])\s+(?=\S)`), and then one backslash at its end (a hard break);
   - writes the pieces of a line joined by one space, as one line; a piece that is empty after these steps is not written. A line with no piece left is written as an empty line. It writes a blank line after the region's last line.
4. **The words of an HTML text.** Every tag (each match of `<[^>]*>`) is replaced by one space; then the entities are decoded (`WebUtility.HtmlDecode`), in that order; then the text is split at white space. A word is a longest run of characters that are not white space. Two words are equal when they are the same code units (an ordinal comparison): no case is folded and nothing is normalised.
5. **The parts of the rendering with grid tables.** The HTML is read from its start as tags (point 4's pattern) and the text between them. A tag's name is the ASCII letters and digits straight after its `<` or its `</`, read without regard to case. A count of open tables starts at zero; a `table` opening tag raises it by one, and a `table` closing tag lowers it by one when it is above zero.
   - A `table` opening tag met while the count is zero begins **a top-level table**. One met while the count is above zero begins nothing: it is a table in a cell, and its cells are cells of the top-level table it stands in.
   - A `td` or `th` opening tag met while the count is above zero begins **a cell** of the current top-level table. A `td` or `th` closing tag closes the innermost open cell.
   - Text between tags belongs: while the count is zero, to **a text part** (the text before the first top-level table, between two of them, or after the last); while a cell is open, to the innermost open cell, so that a cell's words are those directly in it and not those of a cell inside it; and, while the count is above zero and no cell is open, to one further cell of that top-level table, when that text holds a word.
   
   So the rendering is a list of parts in order, text parts and top-level tables, and a table is a set of cells. The words of a text part, and of a cell, are the words of its text in order, each tag inside it being a space.
6. **`GridTablesAreSafe(text)`** renders `text` with `Pipeline32` to HTML, `A`, and `WithoutTableRules(text)` with `Pipeline31` to HTML, and takes the words of the second, `B`. It answers `true` only when all four of these hold. **A render that throws answers `false`** ("not safe").
   - **(a) The words agree, in order (R1051).** Walk `A`'s parts in order, with a place in `B` that starts at `B`'s first word.
     - For a text part: each of its words in turn must equal the word of `B` at the place, and the place moves on by one. A word that differs, or no word left in `B`, answers `false`.
     - For a top-level table whose cells hold `n` words in all: the next `n` words of `B` from the place are taken as `X`, and the place moves on by `n`. Fewer than `n` words left in `B` answers `false`. `X` must be **the cells' words dealt out**, which is two tests and no search: `X` holds the same words the same number of times as all the cells together; and each cell, taken alone, finds its words in `X` in the cell's own order, not necessarily side by side (reading `X` from its start, each word of the cell takes the first equal word of `X` after the one its word before took). Two cells may take the same word of `X`. A table with no word takes none.
     - When the parts are done, the place must stand after `B`'s last word.
     
     This is what a sound grid table does to the order: the source reads a row line by line and the rendering reads it cell by cell, so the words inside one top-level table come in another order, and each cell keeps its own. Nothing else may move.
   - **(b) Every table region is a rectangle (R1051).** In each table region of `text`, every line has the same leading white space as the region's first line, character for character, and the same length once trailing white space is taken off.
   - **(c) The rendering with grid tables holds no empty block (R931).** `A` answers `false` when it holds a list item, a heading or a block quote with nothing but white space in it. As a pattern on `A`: `<li>\s*</li>|<h[1-6][^>]*>\s*</h[1-6]>|<blockquote>\s*</blockquote>`. This is what catches a `+` or a `-` that is the whole of a row's first cell.
   - **(d) No row holds a lone `+` at a column of the rule after an empty cell (R1052).** In each table region, with the columns remembered line by line as point 3 remembers them: a line that holds no rule segment answers `false` when a `+` on it stands at a column remembered from a line above, and every character between the nearest `|` before that `+` on the line and the `+` is white space, or there is none between them. **"A column of the rule"** is such a remembered column, whichever rule segment gave it. **"An empty cell"** is that stretch of white space after a `|`, whether or not a backslash stands before the `|`. A `+` with no `|` before it on its line is not judged by this rule. The library takes such a `+` as a column boundary and does not show it, and (a) cannot see it, because point 3 takes `+` and white space at a piece's start for a list marker (`f4`: `|      + Mg   |` under `+------+------+`).
7. Line endings are read as plan 03 stores them: `\r\n` is read as `\n` before both renders and before conditions (b) and (d), so the function gives the same answer for `\r\n` and `\n`.

- **Still two renders.** Conditions (b) and (d) read the source and (c) reads `A`; none adds a render.
- **Every place that parses a 32 document calls `ForDocument`:** the PDF maker, the Web's preview, 32's `PlainConversion` and 32's `MarkdownLineEndings`. Today `For` has two callers, and both have the text in hand (`Email/ConsultDocumentPdf.cs:92`, `Web/Shared/WorkflowEditor/MarkdownPreview.cs:24`, read); both move to `ForDocument`.
- **`For(32)` keeps giving `Pipeline31` (R890).** After the switch no product code calls `For` for a 32 document, so a `For(32)` that gave `Pipeline32` would be an unguarded way to the pipeline that can drop and repeat text, kept shut by a test alone. It is not opened: `For` is not changed by this plan, and the shared test at `tests/ConsultMarkdownTests.cs:71` stays as it is.
- **A reference test, `NoProductCode_NamesPipeline32_OutsideConsultMarkdown`,** reads the three product assemblies (the format library, the Api, the Web) for every method that reads the field `ConsultMarkdown.Pipeline32`, and holds that each is a member of `ConsultMarkdown` or of a type nested in it (`ForDocument`, `GridTablesAreSafe`, and the compiler-made class of a lambda written in them: the two render functions of the seam below are such lambdas, and they are what reads the field). The test assembly is not read: this plan's own tests and `plan-05`'s writer tests parse with `Pipeline32` directly, and say so. **Where and how:** the test sits in `tests/Consultologist.Web.Tests`, the one test project that references both the Web and the Api (and through them the format library). It walks every method and constructor of the three assemblies, reads the body with `MethodBase.GetMethodBody().GetILAsByteArray()`, and resolves the operand of each `ldsfld` and `ldsflda` with `Module.ResolveField`. No test in the repository reads a method's body today, so this is new test code; if a body cannot be read that way for a compiler-made method (an iterator's or a lambda's class), the walk covers those classes' methods too, since they are types of the same assembly.
- **A seam for counting renders.** `GridTablesAreSafe(string)` calls an internal overload `GridTablesAreSafe(string markdown, Func<string, string> withGridTables, Func<string, string> withoutGridTables)`, the two functions being the renders to HTML under `Pipeline32` and `Pipeline31`. The one-argument form is what product code calls; a test passes two functions that count their calls.
- **The PDF maker judges the text it draws.** It prepares the text first (`Email/RenderableText.Prepare`, which takes out three zero-width characters and folds some spaces, `RenderableText.cs:62-72`) and passes the prepared text to `ForDocument`; today the pipeline is chosen before that (`ConsultDocumentPdf.cs:92`, with the parse at `:154`). The screen judges the text as typed: it has no font in hand to prepare with. So the two can differ only for a text that holds one of the characters `Prepare` changes; the test of agreement says so, and such a text is safe on each.
- **When grid tables are turned off for a document that is drawn,** the code that calls the PDF maker for a 32 job (`V32/DeliveryChannels.cs`, which has the logger, the job id and the deliverable's key) writes one log line for that drawing: the job id, the deliverable's key and the attempt's number, no text, no hash. `ForDocument` is static and writes nothing; the PDF maker answers whether grid tables were used, **through a new overload of `Render` with one more `out bool` argument. The existing overloads keep their signatures,** since 31's frozen channel calls the five-argument one and uses the bytes it returns (`Api/V31/DeliveryChannels.cs:216`, read); they call the new one and drop the answer. A deliverable with no `pdf` kind is not drawn and writes no line. The clinician is not told in Milestone 40; the document looks as it would at 31 (R754).
- **A converter's own tables must pass, or lose nothing.** A property test runs `plan-05`'s table writer over generated tables with spans, lists, two paragraphs, a hard break and a table in a cell, and holds for each: either `GridTablesAreSafe` is true; or the words (point 4) of the rendering with `Pipeline32` are not, cell by cell and in each cell's order, the words the generator gave the writer (the library's faults above, which the guard is there to catch: a `+` lost, a backslash left as text, two paragraphs of an inner cell run together); or condition (d) alone gave the answer. A table answered "not safe" for any other reason is a **block**. The test also reports how many were answered "not safe", and how many of those hold a table in a cell; more than 2 in 100 is a **block** for the owner, since R857 sends the point back if the converter's own tables trip the guard. **That bound was ruled for the guard of characters, and stands unchanged under this guard (R1054); the builder does not change it.** Under this guard 433 of 642 generated tables with a table in a cell are answered "not safe" (the second read's generator, not the writer), so the bound may well be passed only where such tables are rare: see *Not verified*.

## The hand documents

Task 2 writes each of these as a named string constant in `tests/GridTableGuardDocuments.cs`, byte for byte: the lines as given, each ended by `\n`, the last too. In `t1` and `t2` each `→` stands for one tab character. All are fictional. "T" after a name means the document ends with a blank line and then these three lines, whose third cell the library drops:

```text
+-----+-----+
| a   | b   | 5 mg |
+-----+-----+
```

Each answer is `GridTablesAreSafe`'s, run by the reviser with the guard built from *The guard, exactly* (2027-01-02). Where one condition alone gives a "not safe", it is named. A line `== name` begins a document and is not part of it; no line has trailing white space, and no document ends with a blank line.

~~~text
== a1 T (not safe)
- - +-
    5 mg
== a2 T (not safe)
- > +-
  > 5 mg
== a3 T (not safe)
a. +-
   5 mg
== a4 T (not safe)
i. +-
   5 mg
== a5 T (not safe)
> - > +-
>   > 5 mg
== a7 T (not safe)
1. 2. +-
      5 mg
== a6 T (not safe)
Term
:   +-
    5 mg
== a8 T (not safe)
[^1]: +-
    5 mg

See[^1]
== n22 T (not safe)
[^1]:+-
    5 mg

See[^1]
== n25 T (not safe)
^^+-
^^5 mg
== n56 T (not safe)
- ^^+-
  ^^5 mg
== n51 (not safe)
Dose:
+-----+
5 mg

+-----+-----+
| a   | b   | ++----- 5 mg |
+-----+-----+
== n53 T (not safe)
+------+------+
| +-   | b    |
| 5 mg | c    |
+------+------+
== n54 T (not safe)
+------+------+
| b    | +-   |
| c    | 5 mg |
+------+------+
== n61 T (not safe)
Dose

+------+
| > +- |
| > 5 mg |
+------+
== n62 (not safe, by (b) alone)
+------+------+
| +-   | b    | 5 mg |
| 5 mg | c    |
+------+------+
== t8 (not safe, by (b) alone)
Dose:
+-
5 mg
+------+
|      |
+------+
|      | 5 mg |
== f1 (not safe: "Review5" is one word)
+--------------+------+
| +----------+ | Na   |
| | Review   | |      |
| |          | |      |
| | 5 mg     | |      |
| +----------+ |      |
+--------------+------+
== f2 (not safe)
Dose

+------------+------+
| [x]: 5mg   | K    |
+------------+------+
== f3 (not safe)
Dose

+------+------------+
| K    | [x]: 5mg   |
+------+------------+
== f4 (not safe, by (d) alone)
Dose

+------+------+
|      + Mg   |
+------+------+
== f5 (not safe, by (d) alone)
Dose

+------+------+
| K    | Na   |
|      + Mg   |
+------+------+
== f6 (not safe, by (d) alone)
+--------------+------+
| +----+-----+ | Na   |
| |    + Mg  | |      |
| +----+-----+ |      |
+--------------+------+
== f7 (not safe, by (d) alone)
Dose

+---+------+------+
| a |      + Mg   |
+---+------+------+
== t1 (not safe)
+-
5 mg

+----+-----+
|→|→| 5 mg |
+----+-----+
== t2 (not safe)
Dose:
+-
5 mg

+------+
|→| 5 mg→|
+------+
== t3 (not safe)
Dose:
+-
5 mg

+------+
|      |
+------+
5 mg
== t4 (not safe)
Dose:
+-
5 mg

+------+------+
|      | [x]: |
|      | 5mg  |
+------+------+
== t6 (not safe)
Dose:
+-
5 mg

+------+
|      |
+------+ 5 mg
== t7 (not safe)
Dose:
+-
5 mg

 +------+
|      | 5 mg
 +------+
== p3 (not safe; nothing is lost)
> +-----+
> | a   |
> +-----+
== b7 (not safe; nothing is lost)
+-------+--------+
| HIV   | ---    |
+-------+--------+
== c1 (not safe)
+-----------+-----+
|     + K   + Mg  |
+-----------+-----+
== p1 (safe)
K +: raised

+-----+-----+
| a   | b   |
+-----+-----+
== p2 (safe)
HIV +- today

+-----+-----+
| a   | b   |
+-----+-----+
== s1 (safe)
K +: raised

HIV +- today

+-----+-----+
| a   | b   |
+-----+-----+
== s2 (safe)
+-----+-----+
| a   | b   |
+=====+=====+
| - c | 1. e|
| - d | 2. f|
+-----+-----+
== s3 (safe)
Intro line.

+------------+-------+
| +----+---+ | K     |
| | a1 | b | | Na    |
| | a2 |   | |       |
| +----+---+ |       |
+------------+-------+

After.
== wf (safe)
Intro

+-----+-----+
| a   | b   |
+=====+=====+
| c d       |
+-----+-----+
| e   | 1. f|
|     | 2. g|
+     +-----+
|     | ++  |
|     | ↑↑  |
+-----+-----+
== b1 (safe; R1038)
+-------+-----+
| Test  | HIV |
+-------+-----+
| ---   | --- |
+-------+-----+
== b5 (safe; R1038)
+-----+
| ``` |
+-----+
| b   |
+-----+
== c2 (safe; "Na" and "K" are headings)
+-----+-----+
| Na  | K   |
| --- | --- |
+-----+-----+
== m1 (safe; R1053)
- >+-
  > ***

+------+------+
| ***  | wabq |
+------+------+
== m2 (safe; the unclosed fence in a footnote)
waaq wabq

[^1]: +---+---
```

+------+
| ```  |
+------+

wacq wadq
== oc (safe; the open corner)
+-----+-----+-----+
| a   | b   | c   |
+ K   + Mg  +-----+
|     |     | d   |
+-----+-----+-----+
~~~

- In `n61` the row `| > 5 mg |` is longer than its rule, so (b) refuses it too; (a) already does.
- `c1` was recorded by the fifth read as passing the guard of characters (the cell is drawn as code "+ K", the `+` before "Mg" is lost, and the two cancel); the order of the words does not cancel.
- Not written out: the study's `s4`, a generated table of 3,981 characters with a table in a cell, answered "not safe" for `f1`'s reason; and the study's `t5`, which repeats a word in its own source.

## The generated tests of the guard

Two generators, each written in the test project from this section. Fictional text only. **In every generated test of this plan, a red result is never mended by changing the guard or by narrowing the generator:** the builder does what the test's own paragraph says, and where it says **block**, reports the document with both renderings and stops.

### `GeneratedDocuments_PassNoFault_OutsideTheAcceptedKinds` (30,000 documents from `new Random(38)`)

**What a document is.** A block (an opener's lines), and a table that holds the block's payload again in a cell the library drops, merges or keeps. The table comes after the block (4 in 5) or before it, with a blank line between the two (9 in 10) or none. Before both, 1 in 3: a line of two filler words and a blank line. After both, 1 in 3: a blank line and a line of two filler words. A filler word is `w`, two letters that count up, and `q` (`waaq`, `wabq`, …); each is written once in a document. Below, `w`, `a`, `b`, `c`, `d` are each a new filler word.

**The payload `X` and its twin `Y`,** by class. Words (72 in 100): "5 mg" and "7 kg"; "K 5.9" and "P 3.1"; "(+)" and "(~)"; "↑↑" and "↓↓"; "n/a" and "y/b"; "Review in 6 weeks" and "Recall on 9 month". Marks (18 in 100): `---` and `***`; `+` and `-`; `-` and `+`; `#` and `##`; `1.` and `2.`; `***` and `___`; three backticks and `~~~`. Lone plus (10 in 100): `+`, with no twin.

**`R` is a separator and then a run.** Separator: none (38 in 100), one space (38), or one of two spaces, three spaces, a tab, a no-break space. Run, one of 16: `+-`, `+--`, `+---`, `+----------`, `+=`, `+===`, `+:`, `+:-`, `+:---`, `+-:`, `+-+`, `+---+---`, `+-----+`, `+=====+`, `+-|`, `+-` and a space.

**The 84 openers,** one drawn evenly. ` / ` parts lines; `{…|…}` is one of, drawn evenly, with `·` for a space; `∅` is nothing.

~~~text
top: R / X                para: w: / R / X          word: wR / X           word-mid: wR w / X
each of - * +             : mR / {∅|··|····}X
1. and 1) and a. and i.   : mR / {∅|···|····}X
7. and A. and b)          : mR / {∅|···}X
10. and IV. and ii) and (1) and (a) : mR / {∅|····}X
- -     : mR / {∅|··|····}X          1. 2. : mR / {∅|···|······}X
- 1. and - a. and 1. -  : mR / {∅|·····}X      * - + : mR / {∅|······}X
nested-under: - w / ··-R / {∅|····|··}X
>       : >R / {∅|>·|>}X             > >   : > >R / {∅|>·>·|>·}X
- >     : - >R / {∅|··>·|··}X        > -   : > -R / {∅|>·|>···}X
> - >   : > - >R / {∅|>·|>···>·}X    > 1.  : > 1.R / {∅|>····}X
definition: Term / :R / {∅|····}X    definition-3: Term / :··R / {∅|····}X
footnote: [^1]:R / {∅|····}X / (blank) / w[^1]       footnote-unreferenced: [^1]:R / {∅|····}X
footnote-ref-first: w[^1] / (blank) / [^1]:R / {∅|····}X
footer: ^^R / {∅|^^·|^^}X            figure: ^^^ / R / X / ^^^
figure-caption: ^^^R / X / ^^^       figure-end-caption: ^^^ / w / ^^^R / X
alert: > [!NOTE] / >R / {>·|∅|>}X    alert-same-line: > [!NOTE]R / {>·|∅}X
- [ ]   : mR / {∅|··|······}X        - [x] : mR / {∅|··}X       1. [ ] : mR / {∅|···}X
each of # ## ######     : mR / X
setext: R / X / ===     R / X / ---     w / R / X / ===     w / === / R / X
html: <div> / R / X / </div>    <div>R / X    <!-- / R / X / -->    <p>R / X    <pre> / R / X / </pre>
code: ····R / {····|∅}X    ``` / R / X / ```    ~~~ / R / X / ~~~    ``` / R / X    ```R / X / ```
[x]:R / {∅|····}X       [x]: /u / R / X       *[HTML]:R / X
each of "" ** \ `       : mR / X
w\ / R / X              w·· / R / X           {---|***|___} / R / X
pipe: |R | w | / |---|---| / | X | w |        | w |R | / |---|---| / | X | w |
      | w | w | / |---|---| / |R | w | / | X | w |
      |R / {∅|||·}X     R, its leading white space taken off, then " | w" / ---|--- / X | w
~~~

In the last line but one, `{∅|||·}` is nothing, a `|`, or a `|` and a space. Where a line reads `mR`, `m` is the mark named at its left. The other six openers put the block inside a grid table of their own:

- **grid-cell-first, -second, -quote, -item, -number:** a two-column, one-row table of two lines. One cell's first line is the mark and `R` (the mark is nothing, nothing, `>`, `-`, `1.`), and its second line is a space, then the continuation (nothing; for `>`, `> `; for `-` and `1.`, spaces to the mark's length and one more), then `X`. The other cell's two lines are a space and a filler word each. The cell is the first column (first, quote), the second (second), or either (item, number). The column width is the longest of the cell's two lines and 6, and one more; the rule is `+`, that many `-`, `+`, that many `-`, `+`; each row line is `|`, a cell padded to the width, `|`, the other, `|`.
- **grid-cell-last-row:** a one-column table of the same width rule: the rule, a row of a space and a filler word, the rule, a row `R`, a row of a space and `X`, the rule.
- For the first five, and not for a lone plus, 1 in 5: the document takes no table of the kinds below, and a space, the payload (in the twin, `Y`) and ` |` are added at the end of the opener's first or second row line.

**The table,** with `R2` for `+------+------+`, `R1` for `+------+`, `H2` for `+======+======+`, and `p` for the payload (in the twin, `Y`; `p4` is `p` padded to four characters):

~~~text
words class, one of these 27 draws:
  none (no table)
  extra, four draws:  R2 / | a | b | p | / R2
  extra-empty, two:   R1 / |      | p | / R1
  extra-nopipe:       R2 / | a | b | p / R2            extra-tight: R2 / | a | b |p| / R2
  extra-line2:        R2 / | a | b | / | c | d | p | / R2
  extra-line1of2:     R2 / | a | b | p | / | c | d | / R2
  extra-row2:         R2 / | a | b | / R2 / | c | d | p | / R2
  extra-head:         R2 / | a | b | p | / H2 / | c | d | / R2
  extra-1col:         R1 / | a | p | / R1
  extra-indent, extra-quote, extra-item: extra, with one space before each line; with "> " before each line; with "- " before the first line and two spaces before the others
  extra-after-rule:   R2 / | a | b | / R2 p          short-rule-row: R2 / | a | b | / R2 / | c | p / R2
  extra-empty-nopipe: R1 / |      | p / R1            extra-empty-2col: R2 / |      |      | p | / R2
  extra-empty-row2:   R1 / | a | / R1 / |      | p | / R1
  extra-empty-line2:  R1 / |      | / |      | p | / R1
  extra-empty-indent: extra-empty with one space before each line
  empty-then-rule-text: R1 / |      | / R1 p
  sound-cell:  a rule "+------+", then "-" to the payload's length (at least 4) and two more, "+" / | a | p, padded to that width less two, | / the rule
  same-length: the row | a | b | p | under and over a rule "+------+", "-" to the row's length less nine, "+"
marks class, one of these 10 draws: mark-first (two), mark-only (two), mark-second, mark-after-empty, extra, extra-empty, none, sound-cell
  mark-first: R2 / | p4 | b | / R2      mark-second: R2 / | a | p4 | / R2
  mark-only:  R1 / | p4 | / R1          mark-after-empty: R2 / |      | p4 | / R2
lone-plus class, one of these 4:
  R2 / | a + b | / R2                   R2 / |      + b | / R2
  R2 / | a | b | / R2 / |      + c | / R2
  +------+------+------+ / |      + b | c | / the same rule
~~~

**The twin and the truth.** The twin is the same document from the same draws, with the table's copy of the payload written as `Y`; so every word of the twin is written once. Where there is no table, and for a lone plus, the twin is the document. The vocabulary is the document's filler words, `X`'s words, and, where there is a table, `Y`'s. The twin is rendered to HTML with `Pipeline32` ("on") and, as typed, with `Pipeline31` ("off"). A vocabulary word is counted in a text where it stands whole: no letter or digit straight before or after it where its own end is a letter or digit, and otherwise no character but white space or `|`. The "off" text is the HTML with every tag a space and the entities decoded. The "on" text is the same, read as the parts of point 5, each cell on a line of its own.

- **Repeat:** a vocabulary word stands more often "on" than "off". **Loss:** less often.
- **Order,** judged only when there is neither and no vocabulary word stands twice "off": the vocabulary words "on", each given its place "off", must rise from first to last, once the words of each top-level table are sorted among themselves.
- **A lone plus** has no twin. Let `D0` be the document without its table. It is faulty when the document, judged as above on itself with its filler words, is faulty; or when `D0`, judged on itself with `+` added to its filler words, has a repeat or a loss; or when the document's "on" rendering holds more top-level tables than `D0`'s and their cells hold no more words `+` than `D0`'s tables' cells do (the row's `+` is not shown).

**What the test asserts,** for each document, with `GridTablesAreSafe` asked of the document and the truth of its twin:

- **Words class, and lone-plus class:** no faulty document is answered "safe". One that is, is a **block**.
- **Marks class:** a faulty document answered "safe" is accepted, and counted, when every vocabulary word whose count differs is one of the marks above or their twins (R1038 and R1053's kinds), or when the payload is a code fence and the opener is one of the three footnote openers (the unclosed fence in a footnote). Any other is a **block**.
- The test writes to its output: the documents of each class, the faulty ones, the accepted passes of the marks class, and the sound documents answered "safe". Nothing is asserted of those counts. The study's own generator, from this seed, gave for its first 30,000 documents: 21,559 words, 5,417 marks and 3,024 lone plus; faulty 18,814, 4,684 and 2,941; passed with a fault 0, 451 and 0; and 1,486 of 3,561 sound documents answered "safe". The builder's generator will not draw the same stream, so its counts will differ; a count far from these (no faulty document at all, or no sound document answered "safe") means the generator is not the one described, and is mended there.

### `GeneratedSoundTables_KeepGridTablesOn` (10,000 documents from `new Random(77)`)

**What a document is.** Every tenth document is prose only: two to seven blocks, each with a blank line after it, drawn evenly from a heading; a paragraph of two lines; a nested bullet list; an ordered list; a quote of two lines; a pipe table; a fenced code block; a definition; a line with bold, emphasis and a code span; a line with a link and a hard break; a heading, a paragraph and a thematic break; "K +: `w`"; "HIV +- `w`"; two list items "`w` +=2" and "Na +: 140"; "`w` 5 + 3 - 1 = 7"; two items lettered `a.` and `b.`. The others are a well-formed grid table and one prose block, the prose first or last (1 in 2), with a blank line between.

- **The table's shape,** one of 12, evenly: single, wrapped, bullets, ordered, paras, header, align, colspan, rowspan, mixed, onecol, wide. Columns: 1 for onecol, 5 to 7 for wide, otherwise 2 to 4. Rows: 1 to 4, and at least 2 for header and rowspan.
- **A cell** is one line of one word, or of two (1 in 3). A word is a filler word, or (1 in 7) one of `++`, `(+)`, `↑↑`, `5.9`, `n/a`, `±2`, `≥10`, `+/-`, `→`, `HIV+`, `K+`, `120/80`, `<5`, `A&B`. One cell in three takes the table's shape where that is wrapped (two or three lines), bullets (two or three lines begun `- `), ordered (two or three lines begun `1. `, `2. `, `3. `) or paras (a line, an empty line, a line); for mixed, one of single, wrapped, bullets, ordered, paras is drawn for each cell. One cell in twelve is empty.
- **The lines.** A column is as wide as its longest line (at least 3) and two more. A row line is `|`, then for each cell a space, the cell's line padded to the width less one, and `|`. Rules are `+` and `-` to each width; the rule under the first row is of `=` for header, and 1 in 6 otherwise. For align, each segment of the first rule may begin with `:` in place of its first `-`, and may end with one (1 in 2 each). For colspan, in one row a cell not in the last column has a space where its closing `|` would be. For rowspan, the rule under one row that is not the last has spaces for one column's dashes.
- **The prose block,** one of 8, evenly: none; "`w` `w` `w`."; rich (a heading, a paragraph of two lines with bold and emphasis, a bullet list, an ordered list, a quote, a pipe table, with blank lines between); "K +: `w`"; "HIV +- `w`"; "`w` +=2 `w`"; two list items "K +: `w`" and "`w` +-5"; "Na +: 140, K +: 5.9 `w`", a blank line, "`w` +- `w` +-- `w`".

**What the test asserts.** A document is sound when its rendering with `Pipeline32` holds every filler word once and in the order written (judged as the truth above judges order), holds, white space apart, exactly the characters of the words, symbols and fixed text the generator wrote, and, where a table was written, holds one `<table` more than its rendering with `Pipeline31`. For every sound document `GridTablesAreSafe` is `true`; a sound document answered "not safe" is a **block**. A document that is not sound is the generator's fault (a row written off its rule), is counted, and is mended in the generator; in the study every one of 40,526 distinct documents was sound, and this plan's guard refused none.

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
| D2 | Markdig stays at 0.41.3 | R753, R1051; measured: with grid tables off, 1.8.0 renders 4.2% of the study's documents otherwise |
| D3 | The guard is the comparison of words in order: the words of the rendering with grid tables against the words of the rendering, without them, of the text without its table regions' rules and pipes. The words inside one top-level table need only be its cells' words, each cell in its own order; every table region is a rectangle; the rendering with grid tables holds no empty list item, heading or quote; no row holds a lone `+` at a column of the rule after an empty cell; a render that throws answers "not safe". A lone `+` at a remembered column is taken out only on a line that holds a rule segment. No pattern is held on the source outside a table region. Accepted as drawn: a mark in a cell that Markdown reads as a mark; a mark drawn as a line in one place and printed in another, which cancel; the unclosed fence in a footnote | R745, R872, R889, R931 (its rule on an empty block), R1038, R1051, R1052, R1053; measured. R857's comparison of characters, R931's second rule and R1037's pattern are replaced |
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
3. **Before the build, and so first in time:** approve the plan once it is on `main`: `sudo factoryctl add area m40 17c`, then `sudo factoryctl add plan m40 17c <this file's path>`. The id is `17c` (R1012); `add plan` on `17` or `17b` would replace that plan's pin.
4. Create the area's issue (`M40 build, area 17c: documents on Pipeline32, with grid tables that never drop or repeat a line`, label `m40-area`).

## Review Focus

1. **A line, a word or a symbol dropped, repeated or moved** → three groups of tests. **The hand documents,** each answered as *The hand documents* says: `TheFifthReadsEightOpeners_TurnGridTablesOff` (`a1` to `a8`); `AFootnoteOrFooterOpener_WithNoSpace_TurnsGridTablesOff` (`n22`, `n25`, `n56`); `ARuleStartInAGridTablesOwnCell_TurnsGridTablesOff` (`n53`, `n54`, `n61`); `AStrayFullRule_AndACraftedCell_TurnsGridTablesOff` (`n51`); `ATableRegionThatIsNotARectangle_TurnsGridTablesOff` (`n62`, `t8`); `TwoParagraphsInACellOfATableInACell_TurnsGridTablesOff` (`f1`: the document then renders with `Pipeline31`, and "Review" and "5 mg" are apart in it); `ALinkDefinitionInACell_TurnsGridTablesOff` (`f2`, `f3`, `t4`); `ALonePlusAfterAnEmptyCell_TurnsGridTablesOff` (`f4` to `f7`, R1052); `ATabInARow_OrTextBesideATable_TurnsGridTablesOff` (`t1`, `t2`, `t3`, `t6`, `t7`); `AContrivedCancelOfALonePlus_TurnsGridTablesOff` (`c1`); `AMarkBesideAWord_TurnsGridTablesOff_AndLosesNothing` (`b7`); `AGridTableInABlockQuote_TurnsGridTablesOff_AndLosesNothing` (`p3`); `ProseWithAPlusRun_BesideASoundTable_KeepsGridTablesOn` (`p1`, `p2`, `s1`: "K +: raised" and "HIV +- today" cost nothing now); `AWellFormedTable_KeepsGridTablesOn` (`wf`, `s2`, `s3`: a header rule, a column span, a row span, lists in cells, `++` and `↑↑`, a table in a cell); `AMarkThatMarkdownReadsAsAMark_KeepsGridTablesOn_AsAccepted` (`b1`, `b5`, `c2`, `m1`, `m2`: R1038, R1053 and the fence in a footnote, pinned so that a later change of them is seen); `AnOpenCornerOnALineWithARuleSegment_KeepsGridTablesOn` (`oc`: the `+` is a corner by the syntax, and the test pins the two spanning cells). **The earlier reads' texts:** `TheMeasuredTexts_LoseAndRepeatNothing` (the first review's texts and the second read's three, each in a document, a block quote and a list item); `ASymbolOnlyCell_ThatIsDropped_TurnsGridTablesOff`; `APlusAtASpannedBoundary_TurnsGridTablesOff`; `ALonePlusAtAColumnOfTheRule_TurnsGridTablesOff` (`| K   + Mg  |` under `+-----+-----+`, and "HIV    + today" under a two-column rule); `AMarkAloneInARowsFirstCell_TurnsGridTablesOff` (`+` and `-` as the whole first cell, and a row whose every cell is one: condition (c); with the mark in the second cell condition (a) answers, and the test pins that too); `ARepeatAndADropOfTheSameText_TurnsGridTablesOff` ("Dose:" / `+-` / "5 mg" / a blank line / the table "T" of *The hand documents*; each half alone, and both together). Each of these was answered "not safe" by the guard of characters or by condition (c), and so is by this guard: every document condition (a) passes, the comparison of characters passes. **The generated:** `GeneratedDocuments_PassNoFault_OutsideTheAcceptedKinds` and `GeneratedSoundTables_KeepGridTablesOn` (*The generated tests of the guard*); `GeneratedTables_WithALonePlusAtAColumn_NeverPassWithALoss` (20,000 from `new Random(20)`: tables of 2 to 4 columns and 1 to 3 rows; each column is ruled `+------`, each cell is a space, a filler word and a space, and a rule follows every row; after each cell but a row's last, 1 in 3, a `+` stands in place of the pipe; judged by the generator's own count of the `+` it wrote against the words `+` of the rendering with `Pipeline32`; a table answered "safe" that shows fewer is a **block**. Run by the reviser as worded: 14,203 tables had a `+` written and every one lost it; the guard answered "safe" for 5,797 tables, none of them with a `+` written). **Taken out with R1051:** `ALineThatBeginsARule_OutsideATable_TurnsGridTablesOff` (the rule is gone), and `GeneratedTexts_LoseAndRepeatNothing` and `GeneratedDocuments_WithARepeatAndADrop_NeverPass`, whose generators this plan never wrote out and whose documents were not run against this guard; the first generated test above draws their content.
2. **Text off the page or over another cell** → `EveryWordOfEveryCell_IsInsideThePagesBody_AndItsOwnCell`, with the named cases `ARowTallerThanAPage`, `ASpanGroupTallerThanAPage`, `AWordWiderThanItsColumn_InAMiddleColumn`, `APipeTable_WithACellTooLongForThePage_At32_IsDrawnStacked`.
3. **The screen and the page disagreeing** → `TheScreenAndThePage_UseOnePipeline_ForTheSameDocument` (the same text through `MarkdownPreview.Render` and the PDF maker: both with a table, or both without; on texts with none of the characters `Prepare` changes); `AZeroWidthSpaceInsideARule_IsJudgedAfterItIsTakenOut` (`+`, U+200B, `-`, then a line: the line is once in the PDF's text).
4. **31 and 5 to 30 changed by accident** → `For_IsNotChanged_AndFor32_IsPipeline31` (R890); `NoProductCode_NamesPipeline32_OutsideConsultMarkdown`; `Pdf30GoldenTests`; `A31Note_DrawsAsBefore`; `A31PipeTable_WithACellTooLongForThePage_DrawsAsBefore`; `V31FrozenTests`.
5. **A converter's table turned off by the guard** → `EveryTableTheWriterMakes_KeepsGridTablesOn_OrWasRenderedUnfaithfully`.
6. **A render that throws** → `ATextTheRendererRefuses_GoesWithoutGridTables`.

---

### Task 1: The contracts, pushed and not pinned

**Files:**
- `external/consultologist-package-format` (`m40-build`): `v32/constants.json` (`markdig.extensions`: fourteen names, `GridTable` after `PipeTable`; `plain_conversion` 2.0.0), `package-format-v32.md` (the rule that grid tables are used for a document only when the words of its two renderings agree in order, with the seven numbered points of *The guard, exactly* and its opening paragraph on columns, white space and lines; `plain()` for a table), `v32/conformance/`: a family of `plain` vectors with a grid table, a pipe table, two blocks in a cell and a text that is answered "not safe"; a family of document vectors (a text, its text without table rules, and whether grid tables are used for it), holding every document of *The hand documents* with its answer, and the earlier reads' texts with theirs: the two lone-`+` rows, the three first-cell marks, the "5 mg" document with a repeat and a drop and each of its halves, a `+-` line and a text line in a block quote and in a list item (grid tables not used: the line is printed twice), and `p1` written with `\r\n` line endings (grid tables used). The contract's text states: point 3's two readings (an empty piece is not written; a lone `+`'s neighbours are read on the line as typed); point 4's order (every tag a space, then the entities, then the split at white space; an ordinal comparison, nothing folded); point 5's cells (a table in a cell gives its cells to the top-level table; a cell's words are those directly in it); point 6's four conditions, with "the cells' words dealt out" as two tests, the pattern of (c), the two definitions of (d), and "not safe" for a render that throws; that no pattern is held on the source outside a table region; what is accepted as drawn (R1038, R1053, the unclosed fence in a footnote); what the guard costs (a table region that is not a rectangle, a grid table in a block quote, two paragraphs in a cell of a table in a cell: the document loses its grid tables and no text); and that a change to any of it is a new `plain_conversion` version
- Create: `tests/Fixtures/V32Delivery/_contracts/` (deleted in Task 5). The PDF page-text goldens (`tests/Golden/Pdf32/`) are made in Task 3 and the preview's HTML goldens (`tests/Consultologist.Web.Tests/Golden/Preview32/`) in Task 5, each by the task whose code can generate it

- [ ] **Step 1:** Write and push; no pin moves. Full suite. Commit.

### Task 2: `ForDocument`, written and called by nothing

**Files:**
- Modify: `src/Consultologist.PackageFormat/ConsultMarkdown.cs` (`ForDocument`, `GridTablesAreSafe`, `WithoutTableRules`; `For` is not changed in this task)
- Test: `tests/ConsultMarkdownDocumentTests.cs`; `tests/GridTableGuardDocuments.cs` (the constants of *The hand documents*); `tests/GridTableGuardGenerators.cs` (the two generators of *The generated tests of the guard*, the twin's truth, and the third, small generator of `GeneratedTables_WithALonePlusAtAColumn_NeverPassWithALoss`, which that test's own words give)

- [ ] **Step 1:** Tests: `Below32_ForDocument_IsFor`; *Review Focus* 1, 5 and 6; `WithoutTableRules_OnEachCaseOfItsDefinition` (a full rule; a row; a rule left open by a row span, on a line that holds a rule segment; **a lone `+` at a remembered column on a line with no rule segment is kept** (R889); a `+` at a column that only a rule line below it names is kept; a `+` of text beside another `+` is kept; an escaped pipe is kept; a list marker and a hard break in a cell; an empty piece is not written; a table in a cell; a rule line inside a block quote is left); `TheWordsOfAnHtmlText_OnEachCaseOfTheirDefinition` (`a<b>b</b>` is two words; `&amp;lt;` is the one word `&lt;`; a no-break space parts two words; "Mg" is not "mg"); `TheCellsWordsDealtOut_OnEachCaseOfItsDefinition` (cells "a c" and "b d" against "a b c d": yes; against "a b d c": yes, since each cell keeps its order; cell "a c" against "c a": no; the same words with one more "a": no; a table with no word against nothing: yes); `TheParts_OnEachCaseOfTheirDefinition` (text, a table, text: three parts; `s3`: one table of four cells, the outer cell that holds the inner table having no word of its own; a `td` outside any table begins no cell); `ATextPartsWordOutOfOrder_TurnsGridTablesOff` and `WordsLeftOverAtTheEnd_TurnGridTablesOff` (through the seam, with two render functions that return fixed HTML); `AStrayRuleLine_TurnsGridTablesOff_AndLosesNothing` ("Result" / a blank line / `+-----+` / a blank line / "Text"); `AGridTableShownInACodeFence_TurnsGridTablesOff_AndLosesNothing` (the points know nothing of a fence, and the measured answer is "not safe"; the test pins that the fence's text is in the rendering once, as typed); `CrLfAndLf_GiveOneAnswer` (`a1`, `p1`, `s3`, `f4` and `n62`, each written both ways: run 2027-01-02); `EveryTableTheWriterMakes_KeepsGridTablesOn_OrWasRenderedUnfaithfully` (`plan-05`'s writer, 2,000 generated tables; the count answered "not safe", and the count of those with a table in a cell, are written to the test's output, and the first is asserted at most 40); `TheDecision_RendersTheTextTwice_AndNoMore` (through the internal overload that takes the two render functions, each counting its calls: the cost is bounded by the number of renders, not by a clock); `AnEmptyHeadingOutsideAnyTable_TurnsGridTablesOff_AndLosesNothing` (a line `#` alone, a blank line, then a sound table: the library renders an empty heading, and the rule on an empty block does not ask where the block stands, so the sound table is shown as typed. A line `-` alone in its place is an empty list item and costs the same. Both run 2027-01-02; an earlier text of this plan said the `-` line was a paragraph, which it is not at a document's start). Run: fail.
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

- Test: the files that hold this task's tests, each named in Step 1 beside its test: `tests/ConsultMarkdownDocumentTests.cs` and the V32 test folders for the Api's, and `tests/Consultologist.Web.Tests/` for the Web's (`NoProductCode_NamesPipeline32_OutsideConsultMarkdown` among them). Where Step 1 names a test and no file, the builder puts it beside the tests of the code it holds and lists the file in the pull request (added after the independent build of 2027-01-02, which found no test file in this task's list).

**Earlier plans' tests this task turns:** every V32 golden that holds a `lock.json` (`plan-21` names none of its own; the lock's `plainConversion` version moves, and the builder finds the goldens by search and lists them); `plan-32-rerun-comparison.md`'s fixtures if they pin `versionsRan` (a rerun across this switch reports `engine_version`, by R690); the Web's preview tests at 32.

- [ ] **Step 1:** Write the failing tests: `For_IsNotChanged_AndFor32_IsPipeline31` (green before and after; it is here so that the switch cannot move it); `Extensions32_AreTheFourteenOfTheContract_AndPipeline32IsBuiltFromThem` (the names equal `v32/constants.json`'s `markdig.extensions` in order, and `Extensions31` is still the thirteen); `NoProductCode_NamesPipeline32_OutsideConsultMarkdown` (the reference test of *The pipeline for a document*); `TheFrozenChannelsRender_KeepsItsSignature` (the five-argument overload is still there and returns the bytes); `AZeroWidthSpaceInsideARule_IsJudgedAfterItIsTakenOut`; `TheScreenAndThePage_UseOnePipeline_ForTheSameDocument` (a well-formed table: both draw it; the dose text: neither does, and the dose line is there once in both); `A32JobsPdf_DrawsAGridTable`; `EveryFixture_RendersTheSameText`; `WhenGridTablesAreTurnedOff_EachDrawingWritesOneLogLine_WithNoTextAndNoHash` (three attempts: three lines, each with its attempt's number); `ADeliverableWithNoPdfKind_WritesNoLine`; the preview goldens; in the browser run, `APreviewOfFiftyThousandCharacters_IsMeasured` (the time is reported, with one preview and with two open; over 250 ms with one is a **block**).
- [ ] **Step 2:** Wire, move the pin, regenerate; read the diff against the list.
- [ ] **Step 3:** Full build and suite; `.github/scripts/run-e2e.sh`. Open the pull request into `m40-build` with the runbook's body. Under *Goldens to review*: each PDF page-text golden and each preview golden beside its text.

---

## Carried

- **Slice 6, area 18:** the bulk publish door republishes every 32 package after this switch (every lock moved).
- **Area 19:** Create and History at 32 use `ForDocument` through the two call sites; the Profile card's preview version (R757).
- **Area 20:** Owner action 2 joins the dev run. Whether a clinician is told when grid tables were turned off for a document (R754) is looked at again with the first real converted files.
- **`plan-05`'s table writer:** a cell whose text holds a `+` at a column boundary under a column span, and a hard break's backslash that the library leaves as text in a spanned row, each make the guard turn a document's grid tables off; so does a row in which a lone `+` stands at a column of the rule (R889, R1052), and a cell of a table in a cell that holds two paragraphs (the library prints them run together). Whether the writer pads such a cell is the writer's plan's; this plan's property test reports how often it happens.
- **Every plan after the switch, and Milestone 41:** a change to the guard's definition is a new `plain_conversion` version, every 32 lock moves and every 32 package is published again (R931, D3a). A fault found in the guard after the switch is weighed against that cost before it is corrected.
- **Later:** a Markdig newer than 0.41.3 is weighed for every spec version together, with its release notes read. Under 1.8.0 no document of the study has a repeat, so the guard could then be far simpler; but 1.8.0 still loses text, and with grid tables off it renders 4.2% of the study's documents otherwise than 0.41.3, so every pinned rendering of 31 and older would have to be looked at.

## Points ruled after the revision (R753 to R755 and R757, 2026-12-27)

1. **R753.** Markdig stays at 0.41.3, and the guard is a comparison: a 32 document uses grid tables only when the words it renders with them equal the words it renders without them. It replaces the guard R745 described. Measured: 0 faulty of 500 generated texts on either version, and 200 well-formed tables still tables. **The comparison of words was since replaced by R857,** below; Markdig's version stays.
2. **R754.** When the guard trips, the whole document goes without grid tables, with one log line and nothing said on screen. To be looked at again with the first real converted files.
3. **R755.** A table that does not fit the page is drawn stacked: each row a short block, each cell a paragraph led by its column's heading.
4. **R757.** The Profile card's letter preview stays at 31 until area 20.

## Points ruled after the second independent read (R857 and R858, 2026-12-27)

1. **R857.** The guard compares every character that is not white space, outside rule lines and cell pipes. It replaces R753's comparison of words. It was measured again with symbols and with lists in cells (that table is no longer in this plan). An ordered list in a cell does not trip it. It trips on 34 of 2,358 generated well-formed tables, and in each of those the library itself lost a `+` or left a backslash as text. **The comparison of characters was since replaced by R1051,** below.
2. **R858.** The stacked form of R755 applies to every table at 32, pipe tables too, and to no older version.

## Points ruled after the third independent read (R889 and R890, 2026-12-27)

1. **R889.** The guard takes a lone `+` at a remembered column out only on a line that also holds a rule segment. It changes the definition of R857 and R872. Measured: of 20,000 generated tables with a lone `+` at a column, none passes with a `+` lost, where 8,280 did; every number measured for R857 holds. Its unmeasured case, a line with both a rule segment and a lone content `+`, was measured by the fourth reader: the guard passes, and the `+` is a corner by the syntax.
2. **R890.** `ConsultMarkdown.For(32)` gives 31's pipeline. The grid-table pipeline is reached only through `ForDocument`, the guard itself and tests.

## Points ruled after the fourth independent read (R931, 2026-12-28)

1. **R931.** The guard gains two rules: "not safe" when the rendering with grid tables holds an empty list item, heading or quote; and when a line outside every table region begins a rule and is not a full rule. A dropped cell that held only an image, or only a pipe in a code span, joins R872's accepted cost. Measured on one reader's generators: no real case then passes. After the switch each change of the guard is a new `plain_conversion` version and every package published again. **Its second rule was since replaced by R1051,** below; its rule on an empty block stands.

## Points ruled after the fifth independent read and the study (R1037, R1038, R1046, R1051 to R1053, 2027-01-02)

1. **R1037.** R931's second rule was held to a wider pattern on the source. **Replaced by R1051.**
2. **R1038.** A row, or a cell, whose whole text is a thematic break, a code fence or a footer mark is accepted as drawn. It stands.
3. **R1046.** The plan was held as not ready, its pattern patched no further, and one study asked for: a generator of every kind of block opener, a check on the order of the words, and the same documents under the newer Markdig.
4. **R1051.** The guard compares the words of the two renderings in order, grid tables on and off, and holds no pattern on the source: the words inside one table need only be its cells' words, each cell in its own order, and every line of a table region has the same indent and length. R931's rule on an empty block is kept. It replaces R1037's pattern and R931's second rule. Measured by the study; nothing in it shows a guard safe.
5. **R1052.** A table row with a lone `+` at a column of the rule, after an empty cell, turns grid tables off for the document: the `+` is otherwise not shown (6,796 generated documents).
6. **R1053.** A mark drawn as a line in one place and printed as characters in another, which cancel in the order of the words, is accepted (143 generated documents that the twin calls a repeat and a loss; no word differs).

## Verification (end to end)

1. `dotnet build Consultologist.sln`, the suite without E2E, and `.github/scripts/run-e2e.sh` are green.
2. The switch's golden diff holds only its "what moves" list.
3. The pull request gives the counts that the generated tests of the guard and the writer's property test wrote to their output.
4. On dev, Owner action 2.

## Not verified while planning (the builder reports, and stops where noted)

- Anything on 32's shape. `Pipeline32` was measured as `Pipeline31`'s thirteen extensions with `UseGridTables()` after `UsePipeTables()`, without the link-scheme extension; `plan-05`'s own builder may differ.
- Whether `plan-05`'s table writer's output keeps grid tables on. The generators measured for this plan are the planning agent's and the study's, not the writer; the writer's own rate is the property test's to report, and over 2 in 100 is a **block** (Task 2).
- The time of one decision in the browser. **Block** over 250 ms (Task 5).
- ~~Whether Markdig's reported faults differ inside a block quote or a list item under the new guard.~~ **Measured by the third reader, under the guard of that day:** the 8,000 texts in a block quote, all 2,261 faulty caught; in a list item, 2,253 of 2,255, the other 2 the measure's false alarms.
- ~~A line that holds both a rule segment and a lone content `+` (R889's unmeasured case).~~ **Measured by the fourth reader:** the guard passes, and the `+` is the corner of a rule left open, by the syntax's own reading (see *What the first five reads found of the library*).
- ~~Whether R931's two rules have holes of their own.~~ **They had:** the fifth reader's eight documents and its reviser's three kinds. R931's second rule and R1037's pattern are gone (R1051), and all of those documents are answered "not safe" by this guard (run; *The hand documents*). **Whether this guard has holes of its own is not known:** see *Measured, not proved* and *Not run*.
- What white space is. `char.IsWhiteSpace`, `string.Trim()` and the patterns' `\s` were run in .NET only, where each takes a no-break space; they were not compared character by character. One generated document of 147,515 turns on a no-break space parting two words. Whether the contract's other implementations split the same way was not checked.
- The two readings of a lone `+`'s neighbours (point 3) against each other: no decision differed on 82 hand documents under the guard of characters; it was not run again under this guard.
- Whether `Module.ResolveField` reads every method body of the Web's assembly as the reference test needs; if a body cannot be read, the builder says which and how it was covered.
- **A guess, not measured:** a grid table's declared column widths have no floor. The walker takes a declared width as given, and its 2 cm floor is for undeclared columns only (`ConsultDocumentPdf.cs:504-510`, read); Markdig declares every grid column from its dashes, so a three-dash column of an 80-character rule is about 0.6 cm. With D8 and the "word wider than its cell" check, ordinary converter tables with one short column may often be drawn stacked. Task 3's `HowManyOfTheWritersTables_AreDrawnStacked_IsReported` gives the number, and the builder brings it to the owner before the switch.
- Where each `Input31` is drawn, and that each such place can give the package's spec version (Task 4).
- The time of a decision with two previews open on one page.
- Of the 433 generated tables with a table in a cell that this guard answers "not safe", one was read by eye (two paragraphs of an inner cell run together); the others were not checked against their cells.
- Condition (d): whether the library loses a lone `+` after an empty cell in every shape the rule names. It was run on `f4` to `f7` and on the generator's three table kinds. Its cost was seen on one document of 147,515 and on 33 of 642 tables with a table in a cell.
- R1038's words are "whole text". Six generated documents hold a mark as a later line of a cell and are passed (*What it does not see*); they are the same kind and are accepted with it (R1054).
- The writer's bound of 2 in 100 (Task 2) against this guard. It was ruled for the guard of characters; how many of `plan-05`'s own tables this guard answers "not safe" is the property test's to report.
- The time of one decision with condition (d), and any time in the browser.
- The earlier reads' corpora against this guard, and everything else under *Not run*.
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

## Revisions (2027-01-02, after the fifth independent read)

Each finding's source was opened before the change. The reviser copied the reader's program, changed the guard to this plan's corrected words and ran it again (`/home/factory/Projects/M40/scratch-fifth-read/revise-38/`).

| Finding or ruling | Change |
|---|---|
| 38-1; R1037 | Point 4's second condition holds the wider pattern, `(?:^\|[\s>])\+[-=:]`, in the definition, in D3 and in Task 1's contract text and vectors, with its cost under *What it costs*. All eight of the reader's documents now trip (run). Two of them and a line of prose are in `ALineThatBeginsARule_OutsideATable_TurnsGridTablesOff` |
| 38-2; R1038 | A row or a cell whose whole text is a thematic break, a fence or a footer mark is named under *What it does not see*, in D3 and in the contract, as accepted |
| 38-3 | Point 3: an empty piece is not written |
| 38-4 | Point 3: a lone `+`'s neighbours are read on the line as typed. No decision differs on the hand cases |
| 38-5 | The reference test holds members of `ConsultMarkdown` or of a type nested in it |
| "Also measured" | The reader's two cases and its 60,000 tables are in the new measured table |
| The reviser's own run | Three kinds of document that the corrected guard passes with a repeat and a loss are written in the measured table and under *Measured, not proved*: a footnote or footer with no space before the `+`; a `+-` as the first line of a grid table's cell; a stray full rule with a crafted cell. The guard is not changed for them: they are for the owner to rule |
| R1012 | Area `17c`: the title, the branch, and Owner actions 3 and 4 |

## Revisions (2027-01-02, after the study and R1051 to R1053)

The study's notes, its programs and its numbers were read whole. The guard was then written again from *The guard, exactly* alone and run beside the study's programs on its documents (`/home/factory/Projects/M40/scratch-fifth-read/revise-38b/`).

| Finding or ruling | Change |
|---|---|
| R1051 | *The guard, exactly* is the comparison of words in order: points 4 to 6, with how a rendering is turned into words, how tables and cells are found in the HTML, "the cells' words dealt out", the rectangle rule and "not safe" for a render that throws. R1037's pattern and R931's second rule are taken out of the definition, D3, the header, the Architecture, Task 1's contract text and vectors, the tests, *What it costs*, *What it does not see*, *Review Focus* and *Not verified*. R931's rule on an empty block and point 3 are kept |
| R1052 | Condition (d), with "a column of the rule" and "an empty cell" defined; four hand documents (`f4` to `f7`). The rule reads the columns point 3 remembers, from any rule segment: with full rules' columns alone a lone `+` after an empty cell of a table in a cell (`f6`) would pass. The cost of that reading (33 of 642 generated tables with a table in a cell) is stated |
| R1053 | Named under *What it does not see*, beside R1038's kind and the unclosed fence in a footnote; `m1` and `m2` pin them |
| The study, section 4(b) | The measured tables of the earlier guards are replaced by the study's numbers, each with what was run and on how many documents, and a *Not run* list; the facts the earlier reads found of the library are kept in one table. The table-in-a-cell fault (two paragraphs printed run together) is stated as refused |
| Tests | The hand documents are written out with their answers (45 documents). Two generators are written out, with seed, count, the twin's truth and what a red result means. `ALineThatBeginsARule_OutsideATable_TurnsGridTablesOff` and two generated tests with no written generator are taken out |
| The reviser's run | Round 1: 0 differences from the study's check on 150,000 generated and 101 hand documents. Eight other readings of single sentences were run to see which words carry the answer (*Measured by the study*). Found on the way: six passed documents that R1038's words do not quite name; a dropped extra cell that held only an image or a pipe in a code span is no longer passed (the rectangle rule); a line `-` alone before a table is an empty list item, not a paragraph as Task 2 said |
| The writer's property test | "Rendered unfaithfully" is by words, cell by cell, so that two paragraphs run together count as the library's fault; a "not safe" by condition (d) alone is allowed. The bound of 2 in 100 is not changed, and is named under *Not verified* |
| Plans 43 and 45 | They cite this plan by "The Web's three call sites (R751)" and D10. Both are unchanged |
| The independent build (2027-01-02): a guard written from this plan's text alone, by a reader who saw none of the study's code | It gave the recorded answer on all 150,000 stored documents and all 101 hand files, and the stated answer on all 45 written out here. Five sentences that left it a choice are made exact: a `+` with no character on one side (point 3); a line with no piece left is written empty (point 3; 87 answers of 150,000 turn on it); a further cell only when its text holds a word (point 5); regions are found reading downward (point 2); `\r\n` read as `\n` (point 7). Task 2's generators file names the third generator; Task 5 has a Test line. Not proved safe |
| R1054 | The three points the rewrite left are ruled: condition (d) reads the columns point 3 remembers, from any rule segment; a mark as a later line of a cell is accepted with R1038's kind; the writer's bound of 2 in 100 stands |
