# specVersion 32 spreadsheet door Implementation Plan (Milestone 40, slice 1, after area 06: second pull request of three; area id `06c`)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-25 in planning. It is not approved.** A first draft held transcripts, spreadsheets and images in one plan. It was read by an independent reviewer; its twenty-six findings are applied, and the owner's rulings R444 to R478 are in place of the draft's open points. The section *Revisions* at the end lists what changed.

## Context

Slice 1 of specVersion 32 ends with three pull requests, placed after area 06 and before area 07, merged in a fixed order (`design-rulings.md`, R444, R445):

| Order | Plan | Holds |
|---|---|---|
| 1 | `plan-10-transcripts.md` | transcripts |
| **2** | **this file** | **the spreadsheet door** |
| 3 | `plan-12-images.md` | images |

This is the second. It assumes the first is merged, and uses two things of it by name: `ExtractionRows.TextHashOf` (R450) and the Web's `FileDrop32` (R475), with the parameters `plan-10-transcripts.md`, Task 5, gives it. It also uses two things of earlier areas by name: `FileIntake.KindOf` (`plan-04-file-inputs.md`, D22) and `DocumentExtraction.RunGatedAsync` (`plan-05-converter-word.md`).

**The door:** a CSV or XLSX file fills a list-of-objects input whose `source.extract` names its element's format. Each row of the sheet becomes one object; each column is matched to a property by its header (`input-kinds.md`, § The spreadsheet door; part 02 § 5; R112, R113). At 31 no extractor reads either kind (`Documents/DocumentExtraction.cs:226-238`).

The build is run by factoryctl as area `06c` of build `m40`, on branch `m40-area-06c`, into `m40-build`, in one pull request. Area 06's own plan is `plan-09-locale.md`; the three plans after it take `06b`, `06c` and `06d` in their merge order (R1012). The issue is titled `M40 build, area 06c: the spreadsheet door`. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a 32 package takes a spreadsheet as rows of its own format; a file that would lose, change or invent a value is refused with a sentence that names the row and the column and never the value; and a clinic's identifiers keep their leading zeros where the file still holds them. A workbook cell that only shows a zero through its number format is refused (R468); a number typed into an ordinary cell has already lost its zero in the file, and is accepted as the digits stored.

**Architecture:** the reader sits in the Api, `src/Consultologist.Api/V32/Convert/`. It has two fronts, CSV and XLSX, that each give a grid of raw cells, and one back that matches headers and turns each cell into a value **by the column's declared type** (R452). The back is shared, so the two kinds cannot drift apart. The reader is written and tested before anything calls it; one switch task wires it into the V32 starter and publish (R331, R332).

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright.

| Library | Version | Licence, read from its package | Use |
|---|---|---|---|
| CsvHelper | 34.1.0 (R462) | MS-PL or Apache 2.0 | reads a CSV file, with its strict options |
| `DocumentFormat.OpenXml` | 3.5.1, already in `Directory.Packages.props:67` | MIT | reads an XLSX file, with `OpenXmlReader` |

CsvHelper 34 is a new major version with a new interface, released in November 2026 (`csv-measurement.md`). The interface of earlier versions does not exist in it. The builder reads the package's own documentation file, not memory.

**Spec:** `docs/customizable-workflow/m40/design-32/02-formats-and-inputs.md` §§ 2.6 and 5; `08-record-and-patient-data.md` §§ 3 and 4; `input-kinds.md`, §§ The spreadsheet door, Arrays and limits; `csv-measurement.md`; `design-rulings.md`, R112, R113, R181, R206, R275, R296, R445, R450 to R455, R460, R462, R468 to R473, R475, R1028, R1068 and R1094; `open-decisions-proposals.md`, E15; `package-questions.md`, P15.

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes; `tests/V31FrozenTests.cs` holds it.
- **Shared code keeps 31's behaviour.** One shared file is touched: `Documents/DocxDocumentExtractor.cs`, where the bound `MaxXmlCharactersPerPart` (`:40`) changes from `private` to `internal` so the XLSX reader uses the same number. Its value and every use of it stay; `ADocx_IsBoundedAsBefore` pins it.
- **32 stays a preview**, admitted only through `WorkflowPackages__PreviewSpecVersions`.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.
- **Fictional inputs only.** Every spreadsheet in a test is invented. Tests call no live service.
- **No secret in the repository.**
- **Nothing of a cell's value, a file's name or a sheet's name is in a log, telemetry, Durable history, an exception's message or an answer to an email** (R96, R113). A refusal names the input's id, a row number and a column, and nothing else. CsvHelper's own exception is never passed on: its message names a record and a byte offset, and the reader maps it to a fault of its own.
- **Limits are checked before a file is read** (R206): bytes first, then a zip's entries and sizes, then each part within its character bound.
- **The reader runs under the shared parse gate and its clock:** four slots and the 20-second limit (`Documents/DocumentExtraction.cs:150,210`). `ParseGate` is private, so V32 code reaches it only through `DocumentExtraction.RunGatedAsync`, the accessor `plan-05-converter-word.md` adds. This plan cites it and does not edit `DocumentExtraction.cs`. A wait for a slot that runs out, and a stop at the clock, are that accessor's `busy` and `timed-out` (`GatedParse<T>.Refusal`), written with the shared sentences of `DocumentExtractionCopy.For`; neither is a `Reason` of the reader.
- **The loop over a job's inputs and files is not changed here.** The V32 starter reaches an input's files as `plan-04-file-inputs.md`, D19, says. Before it calls the delegate over the shared `ConsultGenerationJobStarter.ExtractInputFilesAsync`, it takes the file of a rows input in V32 code (`FileIntake.TakeRows`, then `RowsReader.Read`), as it takes a `document` input's files there, and hands the delegate a request without that file. No line of the shared method changes. A file on a text input still goes through the shared loop: a CSV file is text there and an XLSX file is refused there, as at 31.
- **Storage stays 13.** No record member is added here.

## What is built, and what is not

| Thing | After the first plan (read) | After this plan | Ruling |
|---|---|---|---|
| A CSV or XLSX file on a rows input | no reader | rows of the input's element format | part 02 § 5; R112 |
| A rows input | a list-of-objects input, filled by typed rows | the same, and `source.extract` may name its element's format with `ocr: false` | R112; P15 |
| Headers | | the first row. Each is matched to a property's `title` exactly, after trimming; a `title` of `""` is matched by the property's id | part 02 § 5; E15 |
| A cell | | a value by the column's declared type (the table below) | R113, R452 |
| Caps | typed rows: 256 elements and 4,096 values (`Jobs/ConsultGenerationTransport.cs:53-57`) | the same two caps for a file's rows, counted as a typed structure is (D9), and `fileBytes` (10 MB) | R455, R471 |
| A row format with a nested object, a list or an `anyOf` property | | refused at publish for an input that sets `extract` | R473 (an object, a list); plan (an `anyOf`) |
| Two properties that match one header | | refused at publish | E15 |
| The extraction row | | area 05's row: `method: "engine"`, `parser` the library and its version, `pages: []`, counts 0, `reproducible: true`, `textHash` by `ExtractionRows.TextHashOf` | R181, R450 |
| The input's origin | | `document` | R180 |
| A spreadsheet on a text input | | an XLSX file is refused. A CSV file has no signature: on a text input it is text, as any text file | finding 19 |
| Create | a rows input is a data widget (`Consults.razor:206-216`) | the widget stays, and the first plan's `FileDrop32` is shown beside it | R460, R475 |
| Row and column limits of their own | | not built; asked again once R296's timing is done. This plan records the time | R296, R455 |

### What a cell becomes

A CSV cell is always text. An XLSX cell has a kind of its own. The column's declared type decides; the cell's content never does (R452).

| The cell | text column | number column | integer column | boolean column | date column | labelled choice |
|---|---|---|---|---|---|---|
| empty (CSV: nothing between separators, or `""`; XLSX: no cell or no value) | `null` | `null` | `null` | `null` | `null` | `null` |
| text (CSV; XLSX shared or inline string) | the text, unchanged and untrimmed. `0412345678` keeps its zero | a number where the text is a JSON number (`140`, `4.1`, `-2`, `1e3`); else it does not fit. `7,1` does not fit | as number, and whole: `4` and `4.0` fit, `4.5` does not | `true` or `false` in any letter case (R469); else it does not fit | `YYYY-MM-DD`; else it does not fit | the choice's `title`, exactly; else it does not fit |
| XLSX number, ordinary format (General) | its stored digits, written as the engine's canonical JSON writes that number (`CanonicalJson.Write`, the form the hashes use): the shortest digits that give the same number, with an exponent only below 1e-6 and from 1e21 (R468) | the stored number | the stored number, where whole | does not fit | does not fit | does not fit |
| XLSX number, any other number format | **refused, with the sentence "format the column as Text"** (R468) | the stored number | the stored number, where whole | does not fit | does not fit | does not fit |
| XLSX number with a date style | refused as the row above (R468) | **refused** (R470) | **refused** (R470) | does not fit | the date, where the stored serial is whole; a serial with a time part does not fit. The workbook's `date1904` flag is read | does not fit |
| XLSX boolean | does not fit | does not fit | does not fit | its value | does not fit | does not fit |
| XLSX formula with a stored value | judged as the stored value's own kind, by the rows above; never evaluated | | | | | |
| XLSX formula with no stored value; an error cell | refused (R453) | | | | | |

- **The declared type is read through a `$ref` and through `null`:** a property that names a scalar or text format by `$ref`, and the nullable form of any type, are judged as the type they come to. A plain `enum` with no titles is judged as its own type (text, number or integer) and the value is then validated as a typed value is, so a cell outside the list does not fit.
- **"Does not fit"** refuses the whole file; the sentence names the input's id, the row and the column and never quotes the cell (R113); its wording is in the refusal table below (R1094).
- **A number is checked as a typed number is:** the text or the stored value goes through the same validation a typed row's number does, so whole numbers past 2^53 and `-0` behave as they do for typed rows.
- **Rich text** is its plain text. Phonetic runs are left out. An `_x000D_` escape is decoded.
- **A property that is not nullable** refuses a `null` cell, as it does a typed `null`.

### Every refusal, and how it is found

| Refusal | Kind | How it is found | Ruling |
|---|---|---|---|
| More than one file on the input | both | the V32 starter's count of the input's files, before any of them is read or measured (D14). Its own sentence, D14's, ruled clear as it stands (R1094); neither file reaches `FileIntake.TakeRows` or the reader | R1028, R1094 |
| Over `fileBytes` | both | the byte count, before reading. It is `FileIntake`'s check with area 03's sentence, and has no `Reason` of the reader | R206 |
| Over the zip bounds | XLSX | inside `Read`: area 03's bounds on entries and expanded size, before any part is read; each part within `MaxXmlCharactersPerPart` | `plan-04-file-inputs.md`, D12 |
| The old `.xls` kind, or an encrypted workbook | XLSX | the file starts with the OLE header (`D0 CF 11 E0`), found by `RowsReader.KindOf` (D2, D6), since such a file is no zip and never reaches `Read`. One sentence for both, since the two cannot be told apart from the bytes | R453; finding 18 |
| A macro workbook or a template | XLSX | the workbook part's content type is not the plain workbook's | R453 |
| A zip that is not a workbook (a DOCX) | XLSX | no workbook part | part 02 § 5 |
| More than one sheet, hidden ones counted | XLSX | the count of `sheet` entries in the workbook part. "The file for <input id> has more than one sheet, counting hidden ones. Keep one sheet and send it again." (a draft for slice 6, ruled 2027-01-02 (R1094)) | part 02 § 5; R453; R1094 |
| Merged cells | XLSX | a `mergeCells` element in the sheet | R453 |
| An active filter | XLSX | an `autoFilter` element in the sheet | R472 |
| Hidden rows | XLSX | a `row` with `hidden` set | R472 |
| An error cell | XLSX | a cell of type `e` | R453 |
| A formula with no stored value | XLSX | a cell with `f` and no `v` | R453 |
| A numeric cell under a text column, not in ordinary format | XLSX | the cell's style resolves to a number format other than General, read from the style table | R468 |
| A date-styled cell under a number or integer column | XLSX | the cell's style resolves to a date format (a built-in date id, or a custom format holding a date letter outside quotes) | R470 |
| Not UTF-8 | CSV | a UTF-16 byte-order mark, or bytes a strict UTF-8 decoder refuses. Its own sentence: "save the file as CSV UTF-8" | part 02 § 5; R454; finding 19 |
| A `sep=` first line | CSV | the engine's own check on the decoded text's first line, before CsvHelper sees it, which would remove the line silently (measured). Its own sentence | R462 |
| A semicolon file | CSV | the header line holds no comma and at least one `;`. Its own sentence: "the separator must be a comma" | R454; finding 19 |
| A quote never closed; a quote inside an unquoted field; text after a closing quote | CSV | CsvHelper with `MalformedData = Throw` (measured: each is refused) | R462 |
| Rows of unequal length | CSV | CsvHelper with `FieldCountMismatch = Throw` and `SkipEmptyLines = false` (measured). A blank line between records is such a row, where the format has more than one property (D3) | R454 |
| An empty header; a repeated header | both | the reader's own check on the first row | R454 |
| An unknown column | both | a header that matches no property. "The file for <input id> has a column this workflow doesn't use (column <letter or number>). Remove it and send the file again." (a draft for slice 6, ruled 2027-01-02 (R1094)). <letter or number> is D2's: the column's letter (XLSX) or number (CSV). The header itself is never quoted | part 02 § 5; R1094 |
| A missing column of a property that is not nullable | both | a property no header matches. "The file for <input id> has no '<column title>' column. Add it and send the file again." (a draft for slice 6, ruled 2027-01-02 (R1094)). <column title> is the header that property is matched by: its `title`, or its id where the `title` is `""` | part 02 § 5; R1094 |
| A cell that does not fit | both | the table above. "The file for <input id> has a value in row <n>, column '<column title>', that doesn't fit. Correct it and send the file again." (a draft for slice 6, ruled 2027-01-02 (R1094)). <n> is D2's `Row` and <column title> the header's text | R113; R1094 |
| Over 256 rows, or over 4,096 values | both | counted while reading, as D9 counts; the reader stops at the first row past a cap | R471 |
| A row format of more than 64 properties; a cell's text over 256 KB | both | the typed door's own bounds, `MaxObjectFields` and `MaxInputLength` (D9) | R471 |

A hidden column is read as any other. Empty rows after the last filled row are dropped; an empty row between filled rows is a row of `null`s. In a CSV file a line with nothing on it is not such a row: D3 says what becomes of it. A byte-order mark on a UTF-8 file is accepted and removed (R454).

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The reader is `src/Consultologist.Api/V32/Convert/RowsReader.cs`, with `RowsReader.Csv.cs`, `RowsReader.Xlsx.cs` and `RowsReader.Cells.cs` (the shared back). No package is added to `Consultologist.PackageFormat.csproj`. | `plan-05-converter-word.md` |
| D2 | `RowsReader.Read(byte[] bytes, RowsKind kind, FormatReference elementFormat, FormatSet formats) : RowsRead`, where `RowsRead` is `Rows(JsonArray)` or one `RowsFault(string Reason, int? Row, string? Column)`. `Reason` is one word from a closed list, one for each row of the refusal table; `more_than_one_file` is in the list and is the starter's, never `Read`'s (D14). `Row` is counted from 1 below the header. `Column` is the header's text for a known column and the column's letter (XLSX) or number (CSV) for an unknown one. No fault holds a cell's value. `RowsKind` is `Csv` or `Xlsx`. `RowsReader.KindOf(ReadOnlySpan<byte> bytes) : RowsKind?` gives `Xlsx` for a zip, `Csv` for anything else, and `null` for an OLE header, which `FileIntake.TakeRows` refuses with the `Reason` `old_or_encrypted` (D6). The byte limit is `FileIntake.TakeRows`'s check and has no `Reason`. The zip bounds are checked inside `Read`, with area 03's bounds. | R113; finding 20 for `FormatSet` |
| D3 | **CSV.** The bytes are decoded by a strict UTF-8 decoder of the reader's own; a byte-order mark is removed; the `sep=` and semicolon checks run on the decoded text; then CsvHelper reads it with `Separator = ','`, `HasHeader = false`, `SkipEmptyLines = false`, `MalformedData = Throw`, `FieldCountMismatch = Throw`. A line break inside a quoted field is kept and converted to the stored form (`\r\n`, area 02). `CsvFormatException` is caught and mapped to a fault; its message is not kept. **Blank lines:** lines that are empty after the last record are removed before the library reads the text. A blank line between records is left to the library, which gives a row of one empty field (measured): it is refused as rows of unequal length, or is a row of one `null` where the format has one property. | R454, R462; `csv-measurement.md` |
| D4 | **XLSX.** Opened read-only with the SDK, inside area 03's bounds, and read with `OpenXmlReader`, never by loading a sheet's whole tree. Cells are placed by their reference (`B7`), so a row that leaves out empty cells is read right. The style table and the shared strings are read first, each within its bound. | finding 17 |
| D5 | The bound on a part's characters is the DOCX reader's own number: `DocxDocumentExtractor.MaxXmlCharactersPerPart` becomes `internal`. Nothing else in that file changes. | finding 17 |
| D6 | The kind of a file on a rows input is `RowsReader.KindOf`'s (D2): an OLE header is the refused old kind; a zip is XLSX, so a DOCX on a rows input gets the "not a workbook" sentence from `Read`; anything else is read as CSV. The `ContentType` a caller sends is not used. `FileIntake` gains `TakeRows(byte[] bytes, FileLimits limits) : RowsIntake`, where `RowsIntake(RowsKind? Kind, string? RefusalId, string? Refusal)`: it checks `fileBytes` with area 03's sentence, then calls `RowsReader.KindOf`, and refuses a `null`. A rows file is no file value and is not stored. **`FileIntake.KindOf` (`plan-04-file-inputs.md`, D22) gains no word here.** Its six words cannot say a rows file's kind: an OLE file, a workbook and a plain zip are all `other` to it. It still answers for every other input, where a CSV file is `text` and an XLSX file is `other`, and plan 04's tests of it stay as they are. | `plan-04-file-inputs.md`, D12; finding 19 |
| D7 | A boolean cell under a text column, and a number cell under a boolean, date or choice column, do not fit. Text is never trimmed inside a cell; a header is. | part 02 § 5; plan |
| D8 | A formula's stored value is judged by its own kind. Comments, pictures and charts on a sheet are not row data and are not read. A cell whose value came from another workbook is its stored value, as any formula. | part 02 § 5; plan (see *Not verified*) |
| D9 | The caps are those of typed rows, read from the same constants (`ConsultGenerationTransport.cs:53-57`), so they cannot differ. A file's values are counted as `ValidateValue` counts a typed structure: one for the list, one for each row, one for each cell, against `MaxStructureNodes` (4,096). So 256 rows of 15 columns are 4,097 and are refused, and 255 rows of 15 columns are 4,081 and pass. A row format with more than `MaxObjectFields` (64) properties, and a cell's text over `MaxInputLength` (256 KB), are refused as a typed row's are. The constants are `internal` and are read, not copied; the shared file is not edited. | R471; read (`ValidateValue`) |
| D10 | **Publish.** For a list-of-objects input that sets `extract`: `format` names the element's format; `ocr` is `false`; no property of the element format is an object, a list or an `anyOf`; no two properties match one header. | R112, R473 (an object, a list); plan (an `anyOf`, which R473 does not name); E15; P15 |
| D11 | **Create.** The first plan's `FileDrop32` is placed beside a 32 rows input's data widget. A dropped file is sent as the file itself, with no call to the shared preview, which refuses XLSX and reads CSV as text (`Consults.razor:3703`). A 31 rows input is drawn as before. | R475; finding 26 |
| D12 | New refusal sentences are drafts until slice 6's review, each listed in the pull request: one for each `Reason` of D2. **Five are ruled ahead of the build, 2027-01-02 (R1094, R1101),** and the builder builds them as worded: a missing column, an unknown column, more than one sheet and a cell that does not fit (each in its row of the refusal table), and D14's sentence. Each names the input by its id (R1068), but D14's, which names none. They stay drafts for slice 6: a second pass follows the build. Every other `Reason`'s sentence is the builder's own draft. | K44; plan; R1068, R1094, R1101 |
| D13 | The switch is one task (Task 4). | R331, R332 |
| D14 | **Two files on one rows input are refused.** A rows input takes one file. Where a start holds more than one file for a rows input, the V32 starter refuses the start before it calls `FileIntake.TakeRows` for any of them: no file of the input is read, counted against `fileBytes` or handed to the shared loop, and no rows are joined. The `Reason` is `more_than_one_file`, and the refusal travels as every other rows refusal does, with the input's id and no row or column. Its sentence is its own, a draft under D12, ruled clear as it stands on 2027-01-02 (R1094): "This input takes one spreadsheet. Send one CSV or XLSX file." It names no file. | R1028, R1094 |

## Owner actions (not tasks)

1. Approve the plan once it is on `main`: `sudo factoryctl add area m40 06c`, then `sudo factoryctl add plan m40 06c docs/customizable-workflow/m40/plan-11-spreadsheets.md` (R1012). The id is its own: `add plan` on `06` or `06b` would replace that plan's pin. Create the area's issue (`M40 build, area 06c: the spreadsheet door`, label `m40-area`) before the build reaches it.
2. Merge the transcripts pull request first, and this one before the images plan's is opened.
3. After the merge: deploy dev and send one fictional CSV file and one fictional XLSX file by the API; read the record's rows and its row of extraction.
4. Read the time this pull request records for R296, and rule the row and column limits (R455).

## Review Focus

1. **A cell's value in a refusal** → `RowsReaderTests.NoFault_HoldsAMarkerCell`: every refusing fixture holds a marker word in the cell at fault; no fault, sentence, log line or exception message holds it (Tasks 2, 3 and 4).
2. **A lost leading zero** → `CellsTests.ATextColumn_KeepsACsvsLeadingZero`; `ANumericCell_InOrdinaryFormat_UnderATextColumn_IsItsStoredDigits`; `ANumericCell_WithACustomFormat_UnderATextColumn_IsRefused_WithItsSentence` (a cell formatted `0000000000` that shows a zero it does not store) (Task 3).
3. **A date read as a number** → `CellsTests.ADateStyledCell_UnderANumberColumn_IsRefused` (R470), with a built-in date format and a custom one (Task 3).
4. **A hostile workbook** → `RowsReaderTests.AZipBomb_IsRefused_BeforeAnySheetIsRead`; `AHugeSharedStringsPart_IsRefusedAtItsBound`; `ADoctype_IsRefused` (Task 3).
5. **Rows the clinician cannot see** → `RowsReaderTests.AFilteredSheet_AndASheetWithHiddenRows_AreRefused` (R472) (Task 3).

---

### Task 1: Contracts, pushed and not pinned

**Files (submodules, on their `m40-build`, after the first plan's commits):**
- `external/consultologist-package-format/v32/`: `schemas/manifest.schema.json` (`extract` on a list-of-objects input); `schemas/test.schema.json` (a test may pin rows as an input's value); `sentences.json` (D12's drafts); `scripts/check-v32.py`
- `external/consultologist-provenance/`: `provenance-record.md` (a rows file's row), `hash-definitions.md` (what `effectiveInputHash` 8 takes for a list of rows)

- [ ] **Step 1:** Edit; run each repository's check script; commit and push each `m40-build`. List the commits for the pull request.
- [ ] **Step 2:** Do not move a pin. Run the suite to show it is unchanged. Nothing is committed in this repository.

### Task 2: The CSV front and the shared back, written and not yet called

**Files:**
- Modify: `Directory.Packages.props` (CsvHelper 34.1.0); `src/Consultologist.Api/Consultologist.Api.csproj`
- Create: `src/Consultologist.Api/V32/Convert/RowsReader.cs`, `RowsReader.Csv.cs`, `RowsReader.Cells.cs`; `tests/V32Convert/RowsReaderCsvTests.cs`, `CellsTests.cs`, `CsvLibraryTests.cs`; `tests/Fixtures/Rows/` (fictional CSV files)

**Interfaces:**
- Produces: `RowsReader.Read` and `RowsReader.KindOf` (D2); `RowsReader.Parser(RowsKind) : (string Name, string Version)`, `("CsvHelper", "34.1.0")` or `("DocumentFormat.OpenXml", "3.5.1")`; `RawCell(RawKind Kind, string? Text, double? Number, bool? Boolean, CellStyle Style)`, the grid both fronts give the back.

- [ ] **Step 1:** Tests.
  - `CsvLibraryTests`, which pin CsvHelper 34.1.0 on each case measured in `csv-measurement.md`, with the options of D3: a quoted comma, a doubled quote, a line break inside quotes kept; empty fields and a trailing comma; lone `\r` line ends; no final line end; leading zeros and spaces kept; a quote never closed, a quote inside an unquoted field and text after a closing quote each throw; rows of unequal length throw; a blank line inside the file throws as a row of one field; **a `sep=,` first line is removed by the library** (the reason for the engine's own check).
  - `RowsReaderCsvTests`: part 02 § 5's worked example gives its value; `Headers_MatchTitles_AfterTrimming`; `AnEmptyTitle_IsMatchedByTheId` (E15); `AnUnknownColumn_RefusesTheFile`; `AMissingColumn_IsRefused_UnlessNullable`; `AnEmptyHeader_AndARepeatedHeader_AreRefused`; `ASepLine_IsRefused_WithItsSentence`; `ASemicolonFile_IsRefused_WithItsSentence`; `ALatin1File_AndAUtf16File_AreRefused_WithTheUtf8Sentence`; `AByteOrderMark_IsAccepted_AndNotInTheFirstHeader`; `ALineBreakInAField_IsInTheStoredForm`; `BlankLinesAtTheEnd_AreDropped_AndOneBetweenRecords_IsRefused`, with a one-property format where the blank line between records is a row of one `null` (D3); `KindOf_IsXlsxForAZip_CsvForAnythingElse_AndNullForAnOleHeader` (D2); `ARow257_RefusesTheFile`, `Over4096Values_RefusesTheFile`, `AFileAtTheCap_IsAcceptedAsTypedRowsAre_AndOneValueMoreIsRefused` (255 rows of 15 columns pass and 256 rows of 15 columns are refused; the same rows sent typed get the same two answers from the door), `ARowFormatOfMoreThan64Properties_AndACellOver256Kb_AreRefused` (R471; D9); `TheLibrarysException_IsNeverPassedOn`; *Review Focus* 1.
  - `CellsTests`, one test for each filled square of the table *What a cell becomes* that a text cell can reach, among them `7Comma1_DoesNotFitANumber`, `1e3_IsANumber`, `4Point0_FitsAnInteger`, `TRUE_InAnyCase_IsTrue` (R469), `AChoice_IsMatchedByItsTitle` (R113), `AQuotedEmptyField_IsNull`, `ATypeBehindARef_AndANullableType_AreJudgedAsTheTypeTheyComeTo`, `APlainEnum_IsJudgedAsItsOwnType_AndACellOutsideTheList_DoesNotFit`, and the first test of *Review Focus* 2.
  Run: fail.
- [ ] **Step 2:** Implement (D2, D3, D7, D9). Run `dotnet restore`; a downgrade warning is a **block**.
- [ ] **Step 3:** Full suite. Commit and push.

### Task 3: The XLSX front, written and not yet called

**Files:**
- Modify, shared: `src/Consultologist.Api/Documents/DocxDocumentExtractor.cs` (`:40`, visibility only, D5)
- Create: `src/Consultologist.Api/V32/Convert/RowsReader.Xlsx.cs`; `tests/V32Convert/RowsReaderXlsxTests.cs`; fixtures built in the test by the SDK, with hand-written XML where the SDK cannot make a case (a strict-OOXML workbook; a part with a DOCTYPE; a formula with no stored value)

- [ ] **Step 1:** Tests. `ADocx_IsBoundedAsBefore`. One test for each XLSX row of the refusal table that `Read` finds, each asserting its `Reason`; the byte limit is `FileIntake`'s and is tested in Task 4, and the OLE header is `KindOf`'s and is tested in Task 2. `AWholeNumberOf17Digits_UnderATextColumn_IsWrittenAsCanonicalJsonWritesIt` (no exponent; equal to `CanonicalJson.Write` of the stored number). The rest of *What a cell becomes*: `CellsArePlacedByReference` (a row that leaves out empty cells); `RichText_IsItsPlainText`; `APhoneticRun_IsLeftOut`; `AnEscapedCarriageReturn_IsDecoded`; `AFormula_GivesItsStoredValue_ByItsOwnKind`; `ADateStyledCell_UnderADateColumn_IsTheDate`, with `date1904` on and off; `ASerialWithATimePart_DoesNotFitADate`; `AHiddenColumn_IsRead`; `EmptyRowsAtTheEnd_AreDropped_AndOneInside_IsARowOfNulls`; `AStrictOoxmlWorkbook_IsReadOrRefused` (the test pins which the SDK does; see *Not verified*); *Review Focus* 2 to 5; `TheSheet_IsReadWithoutLoadingItsWholeTree` (a sheet over the tree's memory but inside the bounds is read). Run: fail.
- [ ] **Step 2:** Implement (D4 to D8).
- [ ] **Step 3:** Full suite. Commit and push.

### Task 4: The switch

**Files:**
- Modify: the pins; V32 publish (D10); `src/Consultologist.Api/V32/FileIntake.cs` (area 03's: `TakeRows`, D6; `KindOf` is not changed); `src/Consultologist.Api/V32/V32JobStarter.cs` (before the delegate's call, a rows input with more than one file is refused with `more_than_one_file`, D14; otherwise its one file goes to `FileIntake.TakeRows` and then to `RowsReader.Read`, run through `DocumentExtraction.RunGatedAsync` with the wait `ConsultGenerationJobStarter.GateWaitFor(origin)`, as `plan-05-converter-word.md`, D9, has it, and is left out of the request handed to the delegate; an XLSX file on a text input stays refused by the shared loop); `src/Consultologist.Api/V32/ExtractionFactsOf.cs` and `PackageFormat/V32/Run/ExtractionRows.cs` (the row; `textHash` by `TextHashOf`); `V32/Publish/PackageTestFile.cs` (a test's pinned rows); `src/Consultologist.Web/Pages/Consults.razor` and `InputShape.cs` (D11); `tests/Consultologist.Web.E2E.Tests/Fixtures32.cs`, `Create32E2ETests.cs`; `tests/V32ContractsTests.cs`; test packages and goldens
- Create: `tests/V32Engine/RowsInputTests.cs`

**Earlier plans' tests that flip here:** area 03's publish test that refuses `extract` on an input that is neither text nor a document, in its case of a list of objects (`plan-04-file-inputs.md`, Task 6, `ExtractTests`); its cases of a boolean and an object stay. The builder finds any other such test by a search for `extract` under `tests/V32Engine` and `tests/V32Source`, changes it, and names it in the pull request. `plan-04-file-inputs.md`'s refusal of `extract` on a list of documents or images (R365) stays.

- [ ] **Step 1:** Tests: `ACsvFile_AndAnXlsxFile_FillARowsInput`; `TheRows_AreValidatedAgainstTheFormat_AsTypedRowsAre`; `TheSameRows_TypedAndFromAFile_GiveTheSameValue` (so a rerun or a test can replay them, R471); `AnXlsxFile_OnATextInput_IsRefused` and `ACsvFile_OnATextInput_IsText` (finding 19); `ExtractOnARowsInput_WithOcrTrue_IsRefusedAtPublish` (P15); `ANestedRowFormat_IsRefusedAtPublish` (R473: an object, a list and an `anyOf` property); `TwoPropertiesForOneHeader_AreRefusedAtPublish` (E15); `ARowsFile_HasItsRow` (`method`, `parser`, `pages: []`, `reproducible: true`, `textHash` equal to `TextHashOf` of the value); `TheOrigin_IsDocument`; `ARefusal_NamesTheInputTheRowAndTheColumn_AndNothingElse`; `TheReader_TakesAParseSlot_AndStopsAtTheClock` (through `RunGatedAsync`; the wait for a slot is not counted in the 20 seconds); `TwoFiles_OnARowsInput_AreRefusedWithTheirSentence_AndNeitherIsRead` (R1028, D14: two good CSV files; the `Reason` is `more_than_one_file`, `FileIntake.TakeRows` and the reader receive no call, and the sentence holds neither file's name); `AFileOverFileBytes_IsRefusedByFileIntake_AndTheReaderIsNotCalled`; `AnOleFile_OnARowsInput_IsRefusedWithItsSentence`; `ADocx_OnARowsInput_IsNotAWorkbook`; `ARowsFile_IsNotHandedToTheSharedLoop_AndIsNotStored`; `ATenMegabyteCsv_WithTheCapsLifted_RecordsItsTime` (it writes the time for R296 to the test output and fails only over the 20-second clock); `ATest_PinsARowsInputsValue` (R245). Browser tests: `ARowsInput_At32_ShowsItsWidgetAndADrop`; `ADroppedXlsx_IsSentAsTheFile_AndNoPreviewIsCalled`; `A31RowsInput_IsDrawnAsBefore`. Run: fail.
- [ ] **Step 2:** Move the pins; wire; regenerate goldens and read the diff. Full suite, then `.github/scripts/run-e2e.sh`. Commit and push.

### Task 5: The documents and the pull request

**Files:**
- Modify: `docs/customizable-workflow/engine-v32.md`; `docs/customizable-workflow/package-format-v32/index.md`; `external/consultologist-package-format/package-format-v32.md`

- [ ] **Step 1:** Write the documents: the table of what a cell becomes; the table of refusals in an author's words; the advice for identifiers ("declare the column as text; in Excel, format the column as Text before typing"); CsvHelper and its version; the caps.
- [ ] **Step 2:** Export conformance and re-pin. Full build and suite; the browser suite; each check script. Open the pull request with the runbook's body. Under *Decisions made during build*: every sentence's wording, the time recorded for R296, what the SDK does with a strict-OOXML workbook, and each earlier test changed.

---

## Not in this plan

- **Images:** the next plan (R445).
- **Row and column limits of their own** (R296, R455): ruled after this pull request's timing.
- **A semicolon separator, a decimal comma, other encodings** (R454). A file from a French-locale Excel is refused with its sentence.
- **More than one sheet, or a named sheet** (part 02 § 5).
- **Writing a spreadsheet out.** Nothing here writes a cell, so formula injection does not arise; a later plan that writes one must escape a leading `=`, `+`, `-` or `@`.
- **A proper widget for a rows file on Create** (Milestone 41; R183).

## Verification (end to end)

1. The build, the suite and the browser suite are green on the pushed head; `V31FrozenTests` passes with its hash unchanged; `ADocx_IsBoundedAsBefore` passes; conformance is exported and its pin holds.
2. `CsvLibraryTests` passes: the library still behaves as measured.
3. The owner's, on dev: one fictional CSV file and one fictional XLSX file, each with an identifier column that starts with a zero, sent by the API; the record's rows hold the zero.

## Not verified while planning (the builder reports, and stops where noted)

- That areas 00 to 06 and the transcripts plan are built as their plans say; no V32 code exists.
- **CsvHelper 34.1.0's interface beyond what was measured:** `CsvReader.FromText`, `CsvReaderOptions` and its members `Separator`, `HasHeader`, `SkipEmptyLines`, `MalformedData` and `FieldCountMismatch`, `Read`, `FieldCount`, `GetString` (`csv-measurement.md`). Its behaviour on a field of many megabytes, on cancellation, and its `MaxRecordSize` option were not run.
- **Whether the Open XML SDK 3.5.1 reads a strict-OOXML workbook.** The test pins what it does. If it cannot be read, the file is refused with the "not a workbook" sentence, and the pull request says so.
- Ruled since (R478): comments, pictures and charts on a sheet are left unread, and the sheet is accepted.
- How the SDK reports a part with a DOCTYPE.
- Which area 03 tests refuse `extract` on a list of objects, beyond the one Task 4 names.
- `FileIntake.KindOf`, `DocumentExtraction.RunGatedAsync` with `GatedParse<T>`, and `GateWaitFor` are cited as plans 04 and 05 give them (their D22, D19 and D9). If the built code lacks one of them under that name, that is a **block**: this plan adds no accessor to the gate of its own.
- Read 2027-01-02: the typed door's count is `ValidateValue`'s (`Jobs/ConsultGenerationTransport.cs`), one for each list, row and cell against `MaxStructureNodes`; `CanonicalJson.Write` prints a number as ECMAScript does, in exponent form only below 1e-6 and from 1e21.
- The email intake's matching for a rows input.
- Whether a real clinic export has merged title rows above its header; such a file is refused by this plan.

## Revisions (2026-12-25, after the independent review)

| What | Change |
|---|---|
| One plan | three, in a fixed order; this is the second (R445; finding 1) |
| The open points on spreadsheets | ruled: R451 to R455, R462, R468 to R473, R475 |
| The CSV library | CsvHelper 34.1.0 with strict options, after a measurement; the engine's own check for `sep=` (R462) |
| A cell's form | the column's declared type decides, so a text column keeps a leading zero (R452; finding 13) |
| Leading zeros in a workbook | stored digits in ordinary format; refused in any other number format (R468; finding 14) |
| Dates, booleans | a date-styled cell under a number column refused; `TRUE` in any case (R469, R470; finding 15) |
| Caps | those of typed rows (R471; finding 16) |
| The XLSX reader | `OpenXmlReader`, cells by reference, the DOCX reader's bound shared by visibility only (finding 17) |
| Refusals | each with how it is found; filtered sheets and hidden rows added (R472; finding 18) |
| CSV refusals | three sentences of their own; a CSV on a text input is text (finding 19) |
| Publish | a nested row format refused; the reader given the format set (R473; finding 20) |
| The gate and clock | the reader runs under `ParseGate` and its 20 seconds (finding 4) |
| Create | the first plan's drop beside the rows widget (R475; finding 26) |
| The fifth read (2027-01-02) | findings 11.1 to 11.7 of the group's report, and 10.10 to 10.12 where they name this plan: the count of values and the typed door's two other bounds (D9); who finds the kind, the byte limit and the zip bounds (D2, D6); blank lines in a CSV file (D3); a number under a text column as canonical JSON writes it; types behind a `$ref`, `null` and a plain `enum`; the conformance export (Task 5); the gate through plan 05's `RunGatedAsync`; the Goal's sentence on zeros; `anyOf` marked as the plan's. From the report on plans 04 to 08: `FileIntake.KindOf` cited, with no word added (D6); the rows file's place before plan 04's seam (D19 there); plan 04's test named. Area id `06c` (R1012) |
| The rulings after the fifth read (2027-01-02) | R1028: two files on one rows input are refused with a sentence of their own, by the starter, before either is read (D14; the refusal table; D2's `Reason`; Task 4's Files and its test) |
| The first sentences sitting, 2027-01-02 (R1101) | R1094: four refusals' wordings are written in as the drafts the builder builds (a missing column, an unknown column named by its letter or number, more than one sheet, a cell that does not fit: the refusal table and D12), each naming the input by its id (R1068); D14's sentence is ruled clear as it stands. Every other refusal's wording stays the builder's. Each stays a draft for slice 6 |
