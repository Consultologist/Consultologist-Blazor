# specVersion 32 converter, the Word route Implementation Plan (Milestone 40, area 04, first pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-25 in planning. It is not approved.** A first draft of the whole of area 04 was read by an independent reviewer; its thirty-three findings are applied, and the owner's rulings R374 to R401 are in place of the draft's open points. Area 04 is two pull requests, each with its own plan (R384). This is the first. The section *Revisions* at the end lists what changed.

## Context

Slice 1 of specVersion 32 is split into areas (`milestone-size.md`; `design-rulings.md`, R258, R359 to R361, R384):

| Area | Plan | State |
|---|---|---|
| 03 | File inputs, `mediaTypes`, and the narrowing of a named format | written (`plan-04-file-inputs.md`) |
| 04 (area 04's first pull request) | The converter's model and writer, and the Word route | **this plan** |
| 04b (its second; R1012) | The service route: a PDF, a scan, the text layer | written beside this one (`plan-06-converter-service.md`) |
| 05, 05b | The doors for a file, the extraction rows, storage 13, and steps 31, 32, 32a, 32b and 33d | written since (`plan-07-extraction-rows.md`, `plan-08-entry-and-doors.md`) |
| 06 | The locale | not written |
| after 05 | Transcripts, the spreadsheet door and images | not written (R361, R372) |

After area 03 every input says whether it takes a document (`source.extract`), and a document sent to such an input is still read by the extractor 31 uses, which gives plain text. This plan changes what a **Word file** yields where the extraction's format is block Markdown: the engine reads the file itself with the Open XML SDK and writes Markdown (part 02 § 3.1; `input-kinds.md`, § The converter). No service is called, and no type of the service route appears in this plan. A PDF, a scan and an image file keep today's plain-text routes until the second pull request. An extraction that gives `plaintext` keeps today's routes for every file.

The build is run by factoryctl as area 04 of build `m40`, on branch `m40-area-04`, into `m40-build`; the second pull request is area `04b`, on `m40-area-04b` (R1012). The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a Word file sent to a 32 input whose extraction gives block Markdown arrives as Markdown that keeps its headings, lists, tables, figures, footnotes and formulas as the rulings state; the same file gives the same bytes; and every count the extraction row will hold for a Word file is worked out and tested.

**Architecture:** the block model and the Markdown writer live in the format library, with no new package there: `src/Consultologist.PackageFormat/V32/Convert/`. The Web references that library (`Consultologist.Web.csproj:24`), so nothing that needs the Open XML SDK may sit in it. The Word reader lives in the Api, `src/Consultologist.Api/V32/Convert/`, beside the shared extractor whose package check it reuses. The V32 job starter picks the route after area 03's checks, for one file at a time, through a hook on the shared loop over inputs and files (D1); the Word parse runs inside the shared parse gate through a new accessor (D9). New pieces are written and tested first, not called; then the Word route is switched on in one task (R331, R332).

**Tech Stack:** .NET 10, xUnit, NSubstitute. `DocumentFormat.OpenXml` 3.5.1 (`Directory.Packages.props`, line 67), already referenced by the Api. `Markdig` 0.41.3 (line 21), already referenced by the format library, to check what the writer wrote. No new package, and no change to `Consultologist.PackageFormat.csproj`.

**Spec:** `docs/customizable-workflow/m40/design-32/02-formats-and-inputs.md` §§ 1.5, 2.6, 2.7 and 3; `08-record-and-patient-data.md` §§ 3, 4 and 5; `input-kinds.md`, §§ Extraction and The converter; `layout-model.md`; `docx-measurement.md`; `design-rulings.md`, R181, R203, R205, R267 to R270, R292 to R294, R299, R300, R331, R332, R341, R362, R374, R375, R377, R383, R384 and R386 to R395.

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes; `tests/V31FrozenTests.cs` holds it.
- **Shared code keeps 31's behaviour.** `src/Consultologist.Api/Documents/`, `Jobs/ConsultGenerationJobStarter.cs` and `ConsultMarkdown.cs` are used by 5 to 31. A change there is an addition, and a test pins what a job below 32 gets. The shared files this plan touches: `ConsultMarkdown.cs` (`Pipeline32`, Task 1), `Documents/DocumentExtraction.cs` (`RunGatedAsync`, D9) and `Jobs/ConsultGenerationJobStarter.cs` (the `convert` hook, D1).
- **32 stays a preview**, admitted only through `WorkflowPackages__PreviewSpecVersions`.
- **No test calls a live service,** and this plan's code calls none.
- **Fictional inputs only, never patient data,** in every fixture and golden.
- **No secret in the repository.** The repository is public.
- **Nothing of a document's text is in a log, telemetry, Durable history or an exception's message.** A fault names a reason from a closed list and a count, never text, a file name or a hash of text.
- **Nothing outside the file is fetched.** An external relationship (a linked picture, a remote template, a linked object) is never opened.
- **The stored form is `\r\n`.** The writer writes every line break through `LineEndings` (area 02).
- **Storage stays 12** (R362). Only the origin's `Converter` is recorded here (R374).
- Commits are signed by the build user's key; nothing is merged, tagged, released or deployed by the session.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.

## What is built, and what is not

| Thing | After area 03 (read at 31) | After this plan | Ruling |
|---|---|---|---|
| A Word file, to Markdown | plain text from the shared extractor (`Documents/DocxDocumentExtractor.cs`) | Markdown from `DocxReader`, element by element as the next table says | part 02 § 3.1 |
| A Word file, to `plaintext` | the shared extractor | **unchanged** | part 02 § 3.1 |
| A PDF, a scan, an image file, to Markdown | plain text, as at 31 | **unchanged here**; the second pull request | R384 |
| A text file on a Markdown extraction | part 02 § 2.7 not built (area 03) | taken as typed text: converted to `\r\n` as a typed input is, and not escaped | R383 |
| An HTML file on a Markdown extraction | part 02 § 2.7 not built | refused with a sentence | R383 |
| The record | the origin's `Converter` is always `null` (`Documents/ExtractionSteps.cs:44`) | for a Word file on a Markdown extraction, `Converter` is `consultologist-docx` with its version; `PageCount` is `null` | R374, R375 |
| The counts | none | worked out and tested on the reader's result; recorded from area 05 | R181, R292, R374 |
| `effectiveInputHash` 8 | over each input's value | the same number; `hash-definitions.md` says that the value of a Markdown extraction **of a Word file** is the converter's Markdown | R203 |
| Grid tables in the pipeline | 31's pipeline leaves them out (`ConsultMarkdown.cs:48-63`) | `ConsultMarkdown.Pipeline32` exists and parses them; it is used only to check the writer. `ConsultMarkdown.For(32)` still gives `Pipeline31` (`ConsultMarkdown.cs:70`) | R377 |
| The Web | nothing of an extraction is shown | **unchanged** | R25 |

### A Word file, element by element

"Count" is the member of `ExtractionCounts`. Each count is a count of elements in the file, not of Word's revisions.

| In the file | In the Markdown | Count | Ruling |
|---|---|---|---|
| a paragraph whose outline level is 1 to 6, found on the paragraph or through its style's `basedOn` chain | `#` to `######`. A style's name is never read | | R392 |
| a paragraph in the Title style (style id `Title`, type paragraph) | `#` | | R392 |
| a paragraph of outline level 7 to 9 | a paragraph | | R392 |
| a heading's number | not written | | R391 |
| a paragraph | a paragraph, its text escaped by the writer's rule | | R395 |
| an empty paragraph | nothing; two blocks are always one blank line apart | | plan |
| bold, italic | `**…**`, `*…*` | | R267 |
| a raised run | `^…^` (`10^9^/L`) | | R386 |
| a lowered run | the text, no mark | | R386 |
| underline, strikethrough, highlight, colour | the text, no mark | | R267 |
| all capitals or small capitals as formatting (`w:caps`, `w:smallCaps`) | the text as typed, not made capital | | plan |
| a tab | one space | | plan |
| a soft hyphen | nothing | | plan |
| a non-breaking space or hyphen | the character U+00A0 or U+2011 | | plan |
| a run in a symbol font, or `w:sym` | the Unicode character from a fixed table; a character not in the table is U+FFFD | `dropped.symbols` | R390, R399 |
| hidden text (`w:vanish`) | left out, as at 31 (`DocxDocumentExtractor.cs:210`) | | read |
| a link to `http`, `https` or `mailto`, as a relationship or a `HYPERLINK` field | a Markdown link | | R267, R389 |
| any other link (a bookmark, a file) | its text only | | R267 |
| a field | the result Word shows, never the instruction (as at 31, `DocxDocumentExtractor.cs:221`) | | R389 |
| a `PAGE` or `NUMPAGES` field in the body | left out | `dropped.pageNumbers` | R389 |
| a table of contents | its entries as paragraphs, without the tab and page number at each end | | R389 |
| a footnote or an endnote | a Markdown footnote, numbered in the order of the text | | R267 |
| a bulleted or numbered list | a real list, nested by its level (`w:ilvl`); a numbered list starts at the number Word works out, and is written in decimal whatever its format (`a)` is `1.`). Further paragraphs of one item are indented under it | | R391 |
| a table with no span, each cell one paragraph with no line break and no picture | a pipe table; its first row is the header | | part 02 § 3.2; R387 |
| a table with a span, or a cell holding a list, several paragraphs, a table, a line break or a picture | a grid table; a row is a header row (ruled with `=`) only where `w:tblHeader` marks it; a table in a cell is written in that cell by the same rule | | R299, R387, R388 |
| a picture, inline or floating | a figure block with its alt text and its caption, straight after the paragraph that holds it or its anchor | `figures` | R267, R293 |
| a picture's caption | the paragraph in the Caption style straight after, or straight before, the picture's paragraph. It is written in the figure block and not again as a paragraph | | plan |
| SmartArt, a chart, an embedded object | a figure block with its alt text; nothing inside it is read | `figures` | R393 |
| a text box | its paragraphs, once, straight after the paragraph that holds its anchor. Of `mc:AlternateContent` only the `mc:Choice` is read, never the `mc:Fallback` | | R267, R293 |
| a content control, around a run, a block, a row or a cell | what it shows; nothing while it shows its placeholder (`w:showingPlcHdr`) | | R294 |
| a check box control | `☒` or `☐` from `w14:checked` | | R300 |
| an old-style form check box (`w:ffData` with `w:checkBox`) | `☒` or `☐` from its state | | R389 |
| a line break inside a paragraph | a hard line break | | R267 |
| a tracked insertion, and a move's new place (`w:moveTo`) | kept | `trackedInsertions` | R268, R292 |
| a tracked deletion, and a move's old place (`w:moveFrom`) | left out | `dropped.trackedDeletions` | R268, R292 |
| a deleted paragraph mark | the two paragraphs are written as one | `dropped.trackedDeletions` | R268 |
| a deleted table row | left out | `dropped.trackedDeletions` | R268 |
| a comment | left out | `dropped.comments` | R269, R292 |
| an equation | one line: a fraction as `(a+b)/2`, a superscript with `^`, a subscript with `_`, a root as `√(…)`, any other construct as its characters in order | `formulas` | R270 |
| a header, a footer | left out; each header part and each footer part that holds text counts one | `dropped.headers`, `.footers` | part 02 § 3.2; R394 |
| a page break (`w:br` of type `page`, or `w:pageBreakBefore`) | left out. A section break and `w:lastRenderedPageBreak` are not counted | `dropped.pageBreaks` | part 02 § 3.2 |
| a file built from sub-documents (`w:subDoc`) or inserted chunks (`w:altChunk`) | the file is refused | | R393 |

A Word file writes `"pages": []` and no confidence (R205).

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The converter runs once for each file, before any node, inside the shared loop the V32 starter reaches through its delegate (`plan-04-file-inputs.md`, D19). It is chosen where the input's `extract.format` is block Markdown (`markdown_block` until slice 2's step 36 renames it). **The hook.** `ConsultGenerationJobStarter.ExtractInputFilesAsync` gains an optional last parameter, `Func<string, byte[], CancellationToken, Task<FileConversion?>>? convert = null` (the input's id, one file's bytes), called for each file before `DocumentExtraction.ExtractAsync`. `null` back means the shared extractor reads the file as before. An answer is used in its place: `FileConversion(DocumentExtractionResult Result, string? Refusal)`, a record beside `InputFileExtraction`. A `Result` that succeeded gives the text, the extractor id and the origin as an extracted file's does; for a refusal the loop writes `Refusal` where it would write `DocumentExtractionCopy.For(outcome)`, and the shared sentence where `Refusal` is `null`. The delegate handed to the V32 starter gains the hook as its fourth argument, and the private method under it passes it on; 31's delegate passes none. The V32 starter builds the hook: `null` where the input's extraction is not block Markdown; otherwise it calls `DocumentConversion.ConvertAsync` with `FileIntake.KindOf(bytes)` and maps `converted` to `DocumentExtractionResult.Extracted(markdown, DocxDocumentExtractor.ExtractorId, pageCount: null, trackedChangesResolved: <either tracked count above zero>)`, `typed` and `not_this_route` to `null` (the shared extractor reads a text file as area 03 had it, which is the typed text of R383), and `refused` to a refusal whose outcome is the `Reason` and whose sentence is D16's, or `null` for `busy` and `timed-out`, and for a shared outcome a later reader gives in place of a `Reason` (`password-protected`, `corrupt`, `too-many-pages`, `empty`: `plan-06-converter-service.md`), so the loop writes 31's own sentence for it. It keeps each file's `Counts` and `Converter` by the file's SHA-256, as `OcrModelVersions` is keyed, for D12 and area 05. | part 02 § 2.6; `plan-04-file-inputs.md`, D19; read (`ConsultGenerationJobStarter.cs:3038,3216`) |
| D2 | A file's kind is told by its bytes: `fileKind` is the word `FileIntake.KindOf` gives (`plan-04-file-inputs.md`, D22: `pdf`, `docx`, `image`, `html`, `text`, `other`). On a Markdown extraction: `docx` goes to `DocxReader`; `text` is taken as typed text; `html` is refused; every other word is `not_this_route` and keeps area 03's route until the second pull request. An encrypted Word file and a renamed `.doc` are not zips and are already refused by area 03, so the reader has no such case. | R383; part 02 § 2.7 |
| D3 | The model and the writer are in the format library; `DocxReader` and its helpers are in the Api, `V32/Convert/`. The format library's project file does not change. `PackageFormatReferencesTests.TheLibrary_ReferencesNoDocumentPackage` holds it. | `Consultologist.Web.csproj:24`; `Consultologist.PackageFormat.csproj` |
| D4 | **The writer's escape (R395).** A character is escaped with a backslash only where it would otherwise start Markdown at that place under either pipeline. Always, anywhere in text: `\`, `` ` ``, `*`, `_`, `[`, `]`, `<`, `^`, and `|` inside a table cell. At the start of a line of a block only: `#`, `>`, `+`, `-`, `=`, `~`, `:`, and a run of digits followed by `.` or `)` (the `.` or `)` is escaped). Both pipelines use `UseListExtras()`, so the same holds for one letter of either case, and for a run of only the letters `i`, `v` and `x` in one case (a Roman numeral as Markdig reads one, valid or not: `iiii`, `vx`), followed by `.` or `)` and then a space, a tab or the line's end: the `.` or `)` is escaped (measured with Markdig 0.41.3: `C. difficile was found.` is an ordered list of type `A` starting at 3, and `C\. difficile was found.` is a paragraph; `mix. x`, `ab. x` and `C.x` are paragraphs unescaped). `&` before a letter or `#`. `!` before `[`. A `"` beside another `"`, and a `+` beside another `+`. No other character is escaped: `7.1 %` and `3-5 mg` are written as they are. The property test below is the proof; a character it cannot prove safe is added to the "always" list, and the addition is listed in the pull request. | R395 |
| D5 | **The property test.** `WriterEscapeTests.RandomText_ReadsBackAsItself`: 20,000 texts from a fixed seed, drawn from every ASCII punctuation mark, digits, letters, spaces and `\r\n`, each placed as a paragraph, a list item, a pipe cell, a grid cell, a heading and a link's text. Each is written, parsed under `Pipeline31` and under `Pipeline32`, and the parsed document must hold exactly one block of the kind written, whose plain text is the text given. A second assertion counts backslashes: text with no mark of D4's lists is written with none. | R395, R377 |
| D6 | **The writer's other rules.** Emphasis: white space at either end of a bold or italic run is written outside its marks (`**x** `), and a run of only white space is written unmarked. A hard break is a backslash at the line's end, in a paragraph and in a grid cell; a pipe cell never holds one (R388). A link is `[text](<target>)`; in the target `<`, `>` and `\` are percent-encoded, and a line break ends the link as text only. A footnote reference is `[^n]`; the definitions are written at the end of the document, in order, each `[^n]: ` with further paragraphs of the note indented four spaces. A figure is Markdig's figure block: a line of `^^^`, the figure's blocks, and a closing line `^^^` followed by a space and the caption where there is one. Blocks are one blank line apart. | R267; Markdig 0.41.3, the Figure and Footnote extensions |
| D7 | **Tables.** A pipe table is a header row, a rule of `---`, and the body rows. A grid table is written with `+---+` rules and `|` cells, a span by leaving the inner rule out, a header row ruled with `=`. A grid cell's width is its longest line counted in UTF-16 code units, as Markdig counts columns; `AGridTable_WithWideCharacters_ParsesBack` holds it. | R299, R387, R388 |
| D8 | Every writer test that writes no grid table runs under both pipelines; a grid-table test runs under `Pipeline32` alone. `Pipeline31_IsUnchanged` pins its thirteen extensions. | R377; `ConsultMarkdown.cs:66` |
| D9 | **Bounds in the reader.** The file is opened as area 03 checks it, with `OpenSettings.MaxCharactersInPart` as the shared extractor sets it (`DocxDocumentExtractor.cs:64-76`) and the shared expansion bounds (`:52-58,81`). Nesting of tables, content controls and text boxes is bounded at 32 levels; a deeper file is refused. A `basedOn` chain and a numbering chain are followed with a set of visited ids; a cycle ends the chain. A part with a DOCTYPE is refused. The parse runs inside the shared gate and the shared wall clock of 20 seconds (`DocumentExtraction.cs:150,210`). `ParseGate` is `private` and the gated `ExtractAsync` runs only the shared `Extract`, so the gate is reached through an accessor, shared, by addition, used by nothing below 32: `DocumentExtraction.RunGatedAsync<T>(Func<T> parse, TimeSpan gateWait, CancellationToken ct) : Task<GatedParse<T>>`, with `GatedParse<T>(string? Refusal, T? Value)`. `Refusal` is `null`, `busy` (no slot within `gateWait`) or `timed-out` (past `MaxParseDuration`); the slot is freed when the work ends, not when the caller stops waiting, as `ExtractAsync` does it; a fault thrown by `parse` reaches the caller. A second overload takes the gate and the duration, for the tests, as `ExtractAsync`'s takes the gate. `ExtractAsync` is not changed. The wait is `ConsultGenerationJobStarter.GateWaitFor(origin)`, which is `internal static` (`:1874`) and which the V32 starter calls with the origin it was given. | `DocxDocumentExtractor.cs`; read (`DocumentExtraction.cs:210,265-314`); the fifth read, finding 2 |
| D10 | `DocxReader.Read` throws `UnreadableDocumentException` with a reason from a closed list: `corrupt`, `expands_too_large`, `nested_too_deep`, `sub_documents`. Its message is the reason alone. Each maps to one draft sentence. **The sentence for `corrupt` is the draft ruled 2027-01-02 (R1092):** "The file for <input id> couldn't be read. Check that it opens, then send it again." `<input id>` is the id of the input the file was sent for, never its title (R1068); the hook of D1 is given it and writes the sentence, and the exception still holds the reason alone. The other three reasons' sentences stay the builder's. This is the Word reader's `corrupt`; the shared outcome `corrupt` that a later reader hands back for a PDF keeps 31's sentence (D1; R1069). | R393, R1068, R1092; plan |
| D11 | The symbol table (R390) is one static table in `DocxSymbols.cs`: the Symbol font's 190 or so code points by Adobe's published Symbol encoding, and for Wingdings the check marks, boxes and arrows only. It is listed in the pull request. A run is "in a symbol font" when its font is `Symbol`, `Wingdings`, `Wingdings 2`, `Wingdings 3` or `Webdings`, or it is a `w:sym`. | R390; plan |
| D12 | The origin (R374). `ExtractionSteps.Of` is not changed. The V32 starter, after `Of`, sets `Converter` to `new ConsultExtractionStep("consultologist-docx", "<n>")`, where `<n>` is the whole number in `v32/constants.json` written as decimal digits; `Parser` stays `DocumentFormat.OpenXml` with its version; `PageCount` is `null` for a Word file. | R374, R375; `ExtractionSteps.cs:44`; `ConsultGenerationRequest.cs:148,183` |
| D13 | The version (R375). `v32/constants.json` gains `converters: { "consultologist-docx": 1 }`. `ConverterVersionTests.TheDocxGoldens_AreTheOnesPinnedForVersion1` holds, beside the number, the SHA-256 of the sorted names and bytes of every golden under `tests/V32Convert/Golden/docx/`. A golden that changes fails it until the number is raised and the hash recorded again. | R375 |
| D14 | Word fixtures are built in the tests with the Open XML SDK by one helper, `DocxFixture`, one small file for each row of the element table, and three larger ones. Where a real file holds a part the SDK's builders do not write (the `mc:Fallback` of a text box, a field's instruction and result, a DOCTYPE), the helper writes that part's XML itself. Files saved by Word are an owner action and are added as further goldens when given. | `layout-model.md`, "Limits of this step"; plan |
| D15 | Goldens: for each fixture file the Markdown written, under `tests/V32Convert/Golden/docx/`, marked `* -text` (R341), regenerated with `GOLDEN_UPDATE_V32=1`. The counts are asserted in the test's own text. | R341 |
| D16 | New refusal sentences are drafts until slice 6's review, each listed in the pull request: a Word file the reader cannot follow, one for each reason of D10, of which `corrupt`'s is worded by D10 (ruled 2027-01-02, R1092) and is still a draft for that review; an HTML file on a Markdown extraction. | R383, R393, R1092; plan |
| D17 | The Word route's switch is one task (Task 4). Contracts are pushed in Task 3 and pinned in Task 4. | R331, R332 |

## Owner actions (not tasks)

1. Approve the plan once it is on `main`: `sudo factoryctl add area m40 04`, then `sudo factoryctl add plan m40 04 <this file's path>`. The second pull request is area `04b`, with its own `add area` and `add plan`, in its own plan's owner actions (R1012).
2. Create the area's issue (`M40 build, area 04: the converter, the Word route`, label `m40-area`).
3. After the merge and the dev deploy: send one fictional Word file through a raised fixture, and read the note it gives.
4. Optional: fictional files saved by Word itself, for D14.

## Review Focus

1. **Text of the file read as Markdown, or text a model receives full of backslashes** → `WriterEscapeTests.RandomText_ReadsBackAsItself` and `TextWithNoMark_IsWrittenWithNoBackslash` (`7.1 %`, `3-5 mg`, `Dr. A. Example`) (Task 1).
2. **A number changed by lost formatting** → `DocxRunTests.ARaisedRun_IsWrittenBetweenCarets` (`10^9^/L`) and `ASymbolFontRun_IsItsUnicodeCharacter` (`≥`, `µ`, `±`), with `…_NotInTheTable_IsFFFD_AndCounted` (Task 3).
3. **Text written twice or not at all** → `ATextBox_WithBothForms_IsWrittenOnce`, on a fixture that holds the `mc:Choice` and the `mc:Fallback`; `AControlAroundARow_KeepsTheRow`, `…AroundACell…`, `…AroundABlock…` (Task 3).
4. **A hostile file** → `ADeeplyNestedTable_IsRefused`, `AStyleCycle_Ends`, `ANumberingCycle_Ends`, `APartWithADoctype_IsRefused`, `AnExternalPicture_IsNeverFetched` (Tasks 2 and 3).
5. **A job below 32 getting anything new** → `SharedExtractorTests.A31Job_GetsThePlainTextItGotBefore`, on one Word file, one text file and one HTML file (Task 4).

---

### Task 1: The block model and the Markdown writer

Not called by anything yet.

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/Convert/ConvertedDocument.cs`, `MarkdownWriter.cs`, `MarkdownWriter.Tables.cs`, `ExtractionCounts.cs`
- Modify, shared: `src/Consultologist.PackageFormat/ConsultMarkdown.cs` (`Pipeline32`: `Pipeline31`'s builder with `UseGridTables()` added after `UsePipeTables()`; `For` is not changed, R377. This plan writes no list of extension names for 32: `plan-38` (its Task 5) adds `Extensions32` and builds `Pipeline32` from it, so the pipeline and the list are one thing from then)
- Create: `tests/V32Convert/WriterTests.cs`, `WriterEscapeTests.cs`, `PackageFormatReferencesTests.cs`; `tests/V32Convert/Golden/.gitattributes` (`* -text`)

**Interfaces:**
- Produces:
  ```csharp
  public sealed record ConvertedDocument(IReadOnlyList<Block> Blocks, IReadOnlyList<Footnote> Footnotes, ExtractionCounts Counts);
  // Block: Heading(int Level, Inlines) | Paragraph(Inlines) | ListBlock(bool Ordered, int Start, IReadOnlyList<ListItem> Items)
  //        | Table(IReadOnlyList<TableRow> Rows) | Figure(IReadOnlyList<Block> Blocks, Inlines? Caption)
  // ListItem(IReadOnlyList<Block> Blocks); TableRow(bool Header, IReadOnlyList<TableCell> Cells);
  // TableCell(int RowSpan, int ColumnSpan, IReadOnlyList<Block> Blocks); Footnote(int Number, IReadOnlyList<Block> Blocks)
  // Inline: Text(string) | Strong(Inlines) | Emphasis(Inlines) | Superscript(Inlines) | Link(string Target, Inlines) | HardBreak | FootnoteRef(int Number)
  public sealed record ExtractionCounts(
      int Headers, int Footers, int PageNumbers, int PageBreaks, int TrackedDeletions, int Comments, int Symbols,
      int Figures, int Formulas, int TrackedInsertions, int? TextLayerDiffers, IReadOnlyList<PageRead> Pages);
  public sealed record PageRead(string Read, double? MeanConfidence, double? MinConfidence);   // Read: "text_layer" | "ocr" (R205)
  public static class MarkdownWriter { public static string Write(ConvertedDocument document); }
  ```
  `Table.IsGrid` is worked out by the writer from R299 and R388, not set by a reader. In a pipe table the writer treats the first row as the header whatever `Header` says (R387).

- [ ] **Step 1:** Tests. *Review Focus* 1 (D4, D5). `ALineStartingWithALetterOrARomanNumeralAndADot_StaysAParagraph`, a theory over `C. difficile was found.`, `A. Example was seen today.`, `a) take with food`, `I. Assessment`, `ii. Plan`, `IV. fluids were given` and `x. y`, each as a paragraph, a list item and a grid cell, read back as the text given (D4). `ATableWithNoSpan_IsAPipeTable_WithItsFirstRowAsHeader` (R387); `ASpan_OrACellWithAList_TwoParagraphs_ATable_ALineBreak_OrAPicture_MakesAGridTable`, one row each (R299, R388); `AGridTable_RulesWithEquals_OnlyAMarkedHeaderRow` (R387); `ATableInACell_IsWrittenInThatCell`; `AGridTable_ParsesBack_WithItsSpans`; `AGridTable_WithWideCharacters_ParsesBack` (D7); `ANestedList_KeepsItsLevels`; `AnOrderedList_StartsAtItsNumber`; `AListItem_WithTwoParagraphs_KeepsBoth`; `ABoldRunEndingInASpace_ParsesAsBold` (D6); `ASuperscript_ParsesAsSuperscript` (R386); `AHardBreak_InAParagraph_AndInAGridCell_IsAHardBreak`; `ALinkTarget_WithAParenthesis_ASpace_OrAnAngleBracket_ParsesBack`; `Footnotes_AreNumberedInTheOrderOfTheText_AndDefinedAtTheEnd`; `AFootnoteOfTwoParagraphs_ParsesAsOneNote`; `AFigure_IsAFigureBlock_WithItsCaption`, with the exact text expected; `TheOutput_HoldsOnlyCrLf`; `TheSameDocument_GivesTheSameBytes`; `Pipeline31_IsUnchanged`; `Pipeline32_IsPipeline31WithGridTables`; `For32_StillGivesPipeline31` (R377); `TheLibrary_ReferencesNoDocumentPackage` (D3). Each test that writes no grid table is a theory over both pipelines (D8). Run: fail.
- [ ] **Step 2:** Implement. Where the property test finds a character D4's lists miss, add it to the "always" list and note it.
- [ ] **Step 3:** Full suite; no golden of another area moves. Commit and push.

### Task 2: The Word reader's blocks, written and not yet called

**Files:**
- Create: `src/Consultologist.Api/V32/Convert/DocxReader.cs`, `DocxStyles.cs` (outline levels through the styles part, R392), `DocxNumbering.cs` (lists through the numbering part, R391), `DocxTables.cs`, `UnreadableDocumentException.cs`
- Create: `tests/V32Convert/DocxFixture.cs`, `DocxBlockTests.cs`, `DocxBoundsTests.cs`; goldens under `tests/V32Convert/Golden/docx/`

**Interfaces:**
- Consumes: Task 1's model; area 03's package check on the shared extractor (`DocxDocumentExtractor`, `internal static` since area 03).
- Produces: `DocxReader.Read(byte[] bytes) : ConvertedDocument`, no I/O beyond the bytes given. It throws `UnreadableDocumentException(string Reason)` (D10). In this task runs are read as plain text; Task 3 adds the rest.

- [ ] **Step 1:** Tests, each on a file `DocxFixture` builds, each with the Markdown expected. `AHeading_IsFoundByOutlineLevel_NotByItsStylesName`, on a style named in another language; `AnOutlineLevel_ThroughABasedOnChain_IsResolved`; `TheTitleStyle_IsLevel1`; `Levels7To9_AreParagraphs`; `AHeadingsNumber_IsNotWritten` (R391, R392). `AList_IsNestedByItsLevel`; `ANumberedList_ThroughAStyle_IsARealList`; `AListThatRestarts_StartsAtTheNumberWordWorksOut`; `AListInLetters_IsWrittenInDecimal`; `AnItemOfTwoParagraphs_KeepsBoth` (R391). `ATable_WithNoSpan_IsAPipeTable`; `AHorizontalSpan_AndAVerticalMerge_MakeAGridTable`; `ARowMarkedAsHeader_IsRuledWithEquals`; `ATableInACell_IsWrittenInThatCell` (R299, R387, R388). `AnEmptyParagraph_WritesNothing`; `APageBreak_IsLeftOut_AndCounted`, and `ASectionBreak_IsNotCounted`; `Headers_AndFooters_AreLeftOut_AndCountedByPart` (R394); `Pages_IsEmpty_AndThereIsNoConfidence` (R205). *Review Focus* 4's bounds: `ADeeplyNestedTable_IsRefused` (33 levels), `AStyleCycle_Ends`, `ANumberingCycle_Ends`, `APartWithADoctype_IsRefused`, `AFileThatExpandsTooFar_IsRefused_BeforeItIsRead`, `ASubDocument_OrAnInsertedChunk_IsRefused` (R393), `NoFault_HoldsTextOfTheFile` (a marker word in the file is in no exception's message). Run: fail.
- [ ] **Step 2:** Implement (D9, D10).
- [ ] **Step 3:** Full suite. Commit and push.

### Task 3: Runs, fields, and what a file holds beside its text

Still not called. Contracts are pushed here and not pinned.

**Files:**
- Create: `src/Consultologist.Api/V32/Convert/DocxRuns.cs`, `DocxFields.cs` (R389), `DocxSymbols.cs` (D11), `DocxEquation.cs` (R270), `DocxDrawings.cs` (pictures, text boxes, SmartArt, charts, objects), `DocxRevisions.cs` (R268)
- Create: `tests/V32Convert/DocxRunTests.cs`, `DocxFieldTests.cs`, `DocxEquationTests.cs`, `DocxDrawingTests.cs`, `DocxRevisionTests.cs`, `ConverterVersionTests.cs`; three larger fixture files and their goldens
- Submodules, pushed and not pinned: `consultologist-package-format` (`v32/constants.json`: `converters`, D13; `v32/sentences.json`: D16's; `scripts/check-v32.py`); `consultologist-provenance` (`hash-definitions.md`, definition 8's words for a Word file; `provenance-record.md`, the origin's `converter` for a 32 job)

- [ ] **Step 1:** Tests, one for each remaining row of the Word table. Runs: `Bold_AndItalic`; *Review Focus* 2; `ALoweredRun_IsPlain`; `Underline_Strikethrough_Highlight_AndColour_AreTextOnly`; `Caps_AreWrittenAsTyped`; `ATab_IsOneSpace`; `ASoftHyphen_IsNothing`; `HiddenText_IsLeftOut`; `ALineBreak_IsAHardBreak`. Links and fields: `ALinkToHttp_Https_OrMailto_IsALink`, as a relationship and as a `HYPERLINK` field; `ALinkToABookmark_OrAFile_KeepsItsTextOnly`; `AField_WritesItsResult_NeverItsInstruction`, on a date field and a merge field, simple and complex; `APageNumberField_IsLeftOut_AndCounted`; `ATableOfContents_KeepsItsEntries_WithoutPageNumbers`; `AnOldFormCheckBox_IsWrittenFromItsState` (R389). Notes: `AFootnote_AndAnEndnote_AreMarkdownFootnotes_InTheOrderOfTheText`. Drawings: `APicture_IsAFigureBlock_WithItsAltText`, inline and floating (R293); `ACaption_IsInTheFigure_AndNotWrittenTwice`; `SmartArt_AChart_AndAnObject_AreFigures_WithAltText` (R393); *Review Focus* 3; `ATextBox_IsWrittenAfterItsAnchorsParagraph`; `AnExternalPicture_IsNeverFetched` (the fixture's relationship points at a host that does not exist; the test passes with no network). Controls: `AControlShowingItsPlaceholder_WritesNothing` (R294); `ACheckBox_IsWrittenFromItsState_NotItsCharacter` (R300). Revisions: `ATrackedInsertion_IsKept_AndCounted`; `ATrackedDeletion_IsLeftOut_AndCounted`; `AMove_IsKeptInItsNewPlace_AndDroppedFromItsOld`; `ADeletedParagraphMark_JoinsTheTwoParagraphs`; `ADeletedRow_IsLeftOut`; `AComment_IsLeftOut_AndCounted` (R268, R269, R292). Equations: one row for a fraction, a superscript, a subscript, a root and a matrix (R270). `ConverterVersionTests.TheDocxGoldens_AreTheOnesPinnedForVersion1` (D13), which reads the number from a constant in the test until Task 4 pins the contract. And three larger files as goldens. Run: fail.
- [ ] **Step 2:** Implement. No text is read from a picture. Run each submodule's check script; push each `m40-build`; do not move a pin.
- [ ] **Step 3:** Full suite. Commit and push.

### Task 4: The Word route is switched on

One task (D17).

**Files:**
- Create: `src/Consultologist.Api/V32/Convert/DocumentConversion.cs` (the route chooser of D2), `ConverterIdentity.cs`; `tests/V32Engine/WordRouteTests.cs`, `tests/V32Scaffold/SharedExtractorTests.cs`
- Modify, shared, by addition: `src/Consultologist.Api/Documents/DocumentExtraction.cs` (`RunGatedAsync` and `GatedParse<T>`, D9); `src/Consultologist.Api/Jobs/ConsultGenerationJobStarter.cs` (`ExtractInputFilesAsync`'s `convert` parameter, `FileConversion`, the fourth argument of the delegate handed to the V32 starter and the private method under it, D1)
- Modify: `src/Consultologist.Api/V32/V32JobStarter.cs` (it builds D1's hook, so a Word file, a text file and an HTML file on a Markdown extraction go to `DocumentConversion`, inside the shared gate and wall clock; `Converter` set after `ExtractionSteps.Of`, D12); the two submodule pins; `tests/V32ContractsTests.cs`; `tests/V32Convert/ConverterVersionTests.cs` (the number read from the pinned `constants.json`)

**Interfaces:**
- Produces:
  ```csharp
  internal static class DocumentConversion
  {
      public static Task<ConversionResult> ConvertAsync(byte[] bytes, string fileKind, TimeSpan gateWait, CancellationToken ct);
  }
  internal sealed record ConversionResult(string Outcome, string? Markdown, ExtractionCounts? Counts, ConverterIdentity? Converter, string? Reason);
  internal sealed record ConverterIdentity(string Name, int Version);
  ```
  `fileKind` is one of `FileKinds`' words (D2). `gateWait` is handed to `DocumentExtraction.RunGatedAsync`, inside which `DocxReader.Read` runs (D9). `Reason` is one of D10's four, `html_on_markdown`, `busy` or `timed-out`. Shared, from D1 and D9:
  ```csharp
  // DocumentExtraction
  internal static Task<GatedParse<T>> RunGatedAsync<T>(Func<T> parse, TimeSpan gateWait, CancellationToken ct);
  internal readonly record struct GatedParse<T>(string? Refusal, T? Value);
  // ConsultGenerationJobStarter
  internal sealed record FileConversion(DocumentExtractionResult Result, string? Refusal);
  // ExtractInputFilesAsync(…, Func<string, byte[], CancellationToken, Task<FileConversion?>>? convert = null), appended last
  ```
  `Outcome` is `converted`, `typed` (a text file, R383), `refused` (with `Reason`), or `not_this_route` (every kind the second pull request takes; the starter then keeps area 03's route). The second pull request adds three parameters to `ConvertAsync` (`bool ocr`, its layout client, `double? minConfidence`) and keeps `gateWait`; no service type exists yet.

- [ ] **Step 1:** Tests. `AWordFile_OnAMarkdownExtraction_ArrivesAsMarkdown`; `AWordFile_OnAPlaintextExtraction_ArrivesAsThePlainTextOf31`; `TheOrigin_NamesTheConverter_AndItsVersion`, and `PageCount_IsNull_ForAWordFile` (D12); `TheCounts_AreReturned_AndNotRecorded` (R374); `AWordFileOver256KiBOfMarkdown_IsRefused`; `EachReasonOfAnUnreadableFile_HasItsSentence` (D10, D16), which for `corrupt` asserts D10's ruled wording with the input's id in it (R1092); `ATextFile_OnAMarkdownExtraction_IsTakenAsTyped`, with a `#` at a line's start kept as it is; `AnHtmlFile_OnAMarkdownExtraction_IsRefused` (R383); `APdf_OnAMarkdownExtraction_StillArrivesAsPlainText` (until the second pull request); `ANoteFromAWordFile_HashesInto_effectiveInputHash8`; `TheWordParse_RunsInsideTheSharedGateAndClock`; `RunGated_WithNoFreeSlot_IsBusy`, `RunGated_PastItsDuration_IsTimedOut_AndKeepsTheSlotUntilTheWorkEnds` and `RunGated_AFaultInTheParse_ReachesTheCaller_AndFreesTheSlot`, each on the overload that takes the gate (D9); `AFileTheHookAnswers_IsNotReadByTheSharedExtractor`, `AFileTheHookPasses_IsReadAsBefore` and `AHooksRefusal_IsWrittenWithItsOwnSentence_AndItsPositionAmongSeveral`, each on `ExtractInputFilesAsync` (D1); `WithNoHook_TheLoopReadsEveryFileAsBefore`, in `SharedExtractorTests`; `NoLogLine_HoldsTextOfTheFile`; *Review Focus* 5. Earlier plans' tests this task turns: plan 04's `FileStartTests.AMigratedPackage_TakesAPdf_ADocx_AndAScan_AsAt31` and `AFileOnATextInput_WithExtract_IsReadAsAt31`, which from here assert the converter's Markdown for a Word file on a Markdown extraction and 31's text for every other file. In `V32ContractsTests`: `TheConverters_HoldTheDocxRoute_AtAWholeNumber`. Run: fail.
- [ ] **Step 2:** Implement; move the pins.
- [ ] **Step 3:** Full suite, then `.github/scripts/run-e2e.sh`. Commit and push.

### Task 5: The documents and the pull request

**Files:**
- Modify: `docs/customizable-workflow/engine-v32.md` (the Word route; what is dropped and counted; that a PDF is unchanged until the next pull request), `docs/customizable-workflow/package-format-v32/index.md`; `external/consultologist-package-format/package-format-v32.md` (what a Word file yields, element by element)

- [ ] **Step 1:** Write the documents. Full build and suite; `.github/scripts/run-e2e.sh`; each check script of the submodules.
- [ ] **Step 2:** Open the pull request with the runbook's body. Under *Goldens to review*: each Markdown golden beside its fixture's description. Under *Decisions made during build*: every sentence's wording, the symbol table, each character added to D4's lists, and each element of a Word file the reader met that no row names.

---

## Not in this plan

- **The service route:** a PDF, a scan, an image file, the text layer, the recordings, the client, the delete of results, the live check. The second pull request (`plan-06-converter-service.md`).
- **The extraction row,** `extractions`, storage 13, the limits in the header, the doors, and steps 31, 32, 32a, 32b and 33d: area 05 (R360, R362).
- **Drawing a grid table** in the PDF and the Web, and `Pipeline32` for a 32 job's documents: area 17 (R377). (Corrected 2026-12-27: this said "the PDF, the Word file and the Web"; no Word file is made anywhere in the product.)
- **Images as inputs,** EXIF removal, transcripts, the spreadsheet door: the plan after area 05 (R361, R371, R372).
- **History showing how a file was read:** Milestone 41 (R25).

## Verification (end to end)

1. The build, the suite and the browser suite are green on the pushed head; `V31FrozenTests` passes with its hash unchanged.
2. `WriterTests`, `WriterEscapeTests`, the `Docx…Tests` classes, `WordRouteTests` and `ConverterVersionTests` pass, and every golden under `tests/V32Convert/Golden/docx/` holds only `\r\n`.
3. No file of this pull request names a service type: a search for `IDocumentLayout`, `LayoutResult` and `ContentUnderstanding` under `src/` and `tests/` finds nothing.
4. The owner's, on dev: one fictional Word file sent to a raised fixture gives a note whose input text is the Markdown of its golden.

## Not verified while planning (the builder reports, and stops where noted)

- Whether a real Word file holds an element the table lacks. No file saved by Word was read; the measured file was built by hand.
- How the Open XML SDK 3.5.1 treats a DTD in a part. `APartWithADoctype_IsRefused` settles it; if the SDK already refuses, the reader adds nothing.
- Whether Markdig's grid tables parse every table D7 writes, a span in a header row among them. A table it cannot parse back is a **block**.
- Whether D4's lists are complete. The property test decides; additions are listed.
- The exact names of Markdig's figure and footnote syntax as D6 states them: read from the extensions' behaviour in the earlier grid-table run, not from a run of each. A test that cannot pass as D6 words it is a **block**, not a change of syntax by the builder.
- Read in the fifth read: the V32 starter reaches the shared extractor only through the delegate over `ExtractInputFilesAsync` (`plan-04-file-inputs.md`, D19), and `GateWaitFor` is `internal static`. What is not read is the name area 00 gave 32's lambda and the private method under it; the builder reads them, and if the V32 starter is handed no delegate that is a **block**.
- Whether `UseListExtras` reads any line start as a list beyond D4's (a letter, a run of `i`, `v`, `x`): the measured set is D4's and Task 1's seven texts with `mix.`, `ab.`, `iiii.`, `vx.`, `z)` and `MCMXC.`. The property test decides the rest.
- The email and forms code, which reach the same starter.

## Revisions (2026-12-25, after the independent review)

| What | Change |
|---|---|
| The open points N1, N2, N4, N10, N11 | ruled: R374, R375, R377, R383, R384 |
| The cut | this plan holds the model, the writer, the Word reader, R383 and its own documents, and names no service type |
| Where the reader lives | the Api, `V32/Convert/`; the format library gains no package |
| The Word table | rows for R386 to R394; hidden text, moves, a deleted paragraph mark and row; tabs, soft hyphens, capitals, empty paragraphs, page breaks and captions as stated decisions; the unit of each count |
| A text box | the `mc:Choice` only, with a fixture that holds both forms |
| Content controls | tests at block, row and cell level |
| The escape | minimal, with a property test under both pipelines (R395), not 31's full escape |
| The writer | emphasis at a space, hard breaks, link targets, footnotes, the figure block and grid widths are written out |
| The pipelines | every non-grid test under both (R377) |
| `password_protected` | removed: area 03 refuses such a file by its bytes |
| Bounds | a depth of 32, cycle checks, `MaxCharactersInPart`, a DOCTYPE fixture, no external fetch |
| The version | a hash of the goldens pinned beside the number (R375) |
| The origin | `Converter` set by the starter after `ExtractionSteps.Of`; `PageCount` null (R374) |
| Cross-plan pass after the fourth read (2026-12-28) | `Pipeline32` is built here from `Pipeline31`'s builder with no list of its own; `plan-38` adds `Extensions32` and builds the pipeline from it |
| The fifth read (2027-01-02; `report-04-08`, plan 05's findings 1 to 4 and the starter's seam; `report-09-12`, the gate's accessor); R1012 | D4 and Task 1: a letter or a run of `i`, `v`, `x` before `.` or `)` at a line's start is escaped, with its test. D9 and Task 4: `DocumentExtraction.RunGatedAsync` and `GatedParse<T>`, shared, by addition; the wait from `GateWaitFor`. D1 and Task 4: the `convert` hook on the shared loop and `FileConversion`; `ConvertAsync` takes `gateWait`. D2: `fileKind` is `FileIntake.KindOf`'s word. The two tests of plan 04 this plan turns are named. The second pull request is area `04b`. The commit rule of plan 03 is stated |
| The first sentences sitting, 2027-01-02 (R1101) | R1092, with R1068: the sentence for the Word reader's reason `corrupt` has its ruled wording as the draft, "The file for <input id> couldn't be read. Check that it opens, then send it again.", written by D1's hook, which is given the input's id (D10, D16; Task 4's test). The sentences for `expands_too_large`, `nested_too_deep`, `sub_documents` and an HTML file stay the builder's. R1069: nothing changed; a shared outcome already takes 31's sentence (D1) |
