# specVersion 32 converter, the service route Implementation Plan (Milestone 40, area 04b: the second pull request of the converter)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-25 in planning. It is not approved.** A first draft of the whole of area 04 was read by an independent reviewer; its thirty-three findings are applied, and the owner's rulings R374 to R401 are in place of the draft's open points. Area 04 is two pull requests, each with its own plan (R384). This is the second. The section *Revisions* at the end lists what changed.

## Context

The first pull request of area 04 (`plan-05-converter-word.md`) built the converter's block model (`ConvertedDocument`), its writer (`MarkdownWriter`), `ConsultMarkdown.Pipeline32`, the Word reader and `DocumentConversion`, and switched the Word route on. A PDF, a scan and an image file sent to a Markdown extraction still arrive as plain text, as at 31.

This plan changes what **a PDF, a scan and an image file** yield where the extraction's format is block Markdown. The file is sent to Content Understanding; the engine writes the Markdown itself from the service's structured result; and a PDF's characters are taken from its own text layer, read with PdfPig (part 02 § 3; `input-kinds.md`, § The converter; R302 to R306). An extraction that gives `plaintext` keeps today's routes.

The two outside services are **Content Understanding** (the Markdown route, new) and **Document Intelligence** (`prebuilt-read`, the plain-text OCR route, as today). This plan also makes the engine delete each result at both services as soon as it is read, for every spec version (R160, R378).

The build is run by factoryctl into `m40-build`, as area `04b` on branch `m40-area-04b` (R1012: the second plan of an area takes the area's id with a `b`). The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a PDF or a scan sent to a 32 input whose extraction gives block Markdown arrives as Markdown that keeps its headings, tables, figures and formulas as the rulings state; a PDF's characters are those of its own text layer; the result is the same bytes for the same file and the same service answer; nothing of the file stays at a service once it is read, whatever the ending; and every count the extraction row will hold is worked out and tested.

**Architecture:**
- In the format library, with no new package: `V32/Convert/LayoutResult` (the service's answer as the engine's own records, with the one parser), `TextLayerPage` (plain records), `LayoutMarkdown` (builds `ConvertedDocument` from a `LayoutResult` and the text-layer pages), `TextLayerMatch`, `TextLayerDiff`, and the interface `IDocumentLayout`.
- In the Api, `V32/Convert/`: `TextLayer` (PdfPig) and `ContentUnderstandingLayout` (the one class that calls the service). The client returns the service's final answer as raw JSON to `LayoutResult.Parse`, so a recording and a live answer take the same path.
- `DocumentConversion.ConvertAsync` gains the service route. New pieces are written and tested first, not called; then the route is switched on in one task (R331, R332).

**Tech Stack:** .NET 10, xUnit, NSubstitute. `PdfPig` 0.1.15 (`Directory.Packages.props`, line 64, pinned exactly) for a PDF's text layer. `Azure.AI.DocumentIntelligence` 1.0.0 (line 43) for `prebuilt-read`, as today, with its `DeleteAnalyzeResult`. `Azure.Identity` 1.17.1 (line 37). **New:** `Azure.AI.ContentUnderstanding` 1.1.0 (R376), which takes a `processingLocation` on each analysis and has `DeleteResult` (read on Microsoft Learn, 2026-12-25). `Markdig` 0.41.3 (line 21) to check what the writer wrote.

**Spec:** `docs/customizable-workflow/m40/design-32/02-formats-and-inputs.md` §§ 2.6, 2.7 and 3; `08-record-and-patient-data.md` §§ 3, 4, 5, 7 and 8; `input-kinds.md`, §§ Extraction and The converter; `layout-model.md`; `textlayer-measurement.md`; `package-questions.md`, P17, P22, P23 and P27; `design-rulings.md`, R89, R160, R181, R183, R203 to R206, R263, R299, R302 to R306, R331, R332, R341, R362, R370, R374 to R382, R384, R385, R387, R388, R396 to R398, R1012 and R1014.

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes; `tests/V31FrozenTests.cs` holds it.
- **Shared code keeps 31's behaviour, with two exceptions.** `src/Consultologist.Api/Documents/`, `Jobs/` and `Email/` are used by 5 to 31. A change there is an addition, and a test pins what a job below 32 gets. The exceptions are R378 and R401 (the shared OCR client's log lines hold the status and error code only, for every version). R378: the shared OCR client deletes its result for every version, and its log lines stop carrying the exception object (finding 22). The text a caller gets is pinned as unchanged. The shared files this plan edits, each in its task's Files: `Documents/PdfDocumentExtractor.cs` (Task 3); `Documents/AzureDocumentIntelligenceOcr.cs` (Task 4); `Documents/DocumentExtraction.cs`, `Documents/DocumentExtractionCopy.cs`, `Jobs/ConsultGenerationJobStarter.cs`, `Jobs/ConsultGenerationTransport.cs` and `Email/EmailIntakeProcessor.cs` (Task 5, D9).
- **The starter's seam is cited, not built here.** The loop over inputs and files is the shared `ConsultGenerationJobStarter.ExtractInputFilesAsync`. `plan-04-file-inputs.md` says how the V32 starter reaches it (D19) and defines `FileIntake.KindOf` (D22). `plan-05-converter-word.md` adds the accessor to the private parse gate, `DocumentExtraction.RunGatedAsync<T>(Func<T> parse, TimeSpan gateWait, CancellationToken ct)` (D9), and the loop's `convert` hook, which the V32 starter builds and in which it calls `DocumentConversion.ConvertAsync` (D1). This plan uses them by name and redefines none.
- **32 stays a preview**, admitted only through `WorkflowPackages__PreviewSpecVersions`.
- **No test calls a live service.** The service is behind `IDocumentLayout` and a stub transport; tests feed recorded answers. No session calls a service.
- **Fictional inputs only, never patient data,** in every fixture, recording and golden.
- **No secret and no resource name in the repository.** An endpoint is a setting. A recording holds no host name, key, operation id or resource name; `RecordingsTests.NoRecording_HoldsAHostAKeyOrAnId` holds it. The repository is public.
- **Nothing of a document's text is in a log, telemetry, Durable history or an exception's message.** A log line holds a status, an error code, counts and a duration, and never text, a file name, a hash of text, a response body or an exception object. A fault of the converter names a reason and numbers only.
- **`processingLocation=geography` is on every analysis request,** and a request is never sent without it (R204).
- **Each result is deleted at the service in every ending** (R160, R378): read, failed, timed out, cancelled. A failed delete is logged with a status and does not fail the job.
- **The service's API version is pinned to `2025-11-01`** and an answer that names another is not used (R398).
- **The stored form is `\r\n`** (area 02). **Storage stays 12** (R362); only the origin's `Converter` and `PageCount` are recorded (R374).
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.

## What is built, and what is not

| Thing | After the first pull request (read at 31) | After this plan | Ruling |
|---|---|---|---|
| A PDF with a text layer, to Markdown | plain text by PdfPig (`Documents/PdfDocumentExtractor.cs:41-112`) | structure from Content Understanding, characters from the PDF's own text layer | P23; R302 to R305 |
| A scan or an image file (PNG, JPEG, TIFF), to Markdown | OCR text from `prebuilt-read` | structure and characters from Content Understanding, where the input's `ocr` is `true` | part 02 § 3.1 |
| Any file, to `plaintext` | the shared extractor | **unchanged**, but for the delete | part 02 § 3.1 |
| The service's own Markdown | not used | used for one thing: a heading's level, the count of `#` at the paragraph's span. No text is taken from it | R379 |
| A heading's level on a scan | | as the service gives it; asked again once recordings show how often it is wrong | R385 |
| Where the service processes a file | `prebuilt-read` in its resource's region | Content Understanding with `processingLocation=geography` | R204 |
| What a service keeps | each result up to 24 hours; no delete | the engine deletes each result in every ending, at both services, for every spec version | R160, R378 |
| A page header, footer, page number, page break | in the text | dropped, and counted | part 02 § 3.2 |
| A figure | its detected words as text | a figure block with the text detected in it and its caption, no picture; counted | part 02 § 3.2 |
| A formula | as recognised | its characters, from the text layer where the PDF has one; the service's LaTeX is not used; counted | R304 |
| A table | cells as text | a pipe table, or a grid table by R299 and R388; a header row where the service marks a cell `columnHeader` | R299, R387, R388 |
| A list | paragraphs | one paragraph for each item, its marker as text | part 02 § 3.2 |
| `textLayerDiffers` | none | worked out for a PDF with a text layer; `null` for a scan | P22; R306 |
| Confidence | the mean, logged; the account's minimum refuses a file | the mean and the lowest for each OCR page; the account's minimum refuses a file on its OCR pages only; no gate on a text-layer page | R181, R381, R397 |
| A region on a text-layer page that holds no text-layer word (a stamp, a scanned signature, a picture with words) | | written with the service's own words; the page stays `text_layer` and the gate still does not apply | R1014 |
| An input with `ocr: false` | OCR off for that input (area 03, R370) | a PDF with any scanned page, and any image file, is refused before any request is sent | R370, R382 |
| A service error | | about the file itself: the file is refused. Any other: "the service is unavailable", try again | R396 |
| The record | `Converter` set for a Word file only | `Converter` is `consultologist-layout` with its version; `PageCount` is the file's pages | R374, R375 |
| `effectiveInputHash` 8 | the converter's Markdown for a Word file | the same number; `hash-definitions.md` says it for a PDF and a scan too | R203 |
| The Web | nothing of an extraction is shown | **unchanged** | R25 |

### The service's result, and what is written from it

The final response of an analysis, read on saved results of fictional PDFs (2026-12-25): `result.contents[0]` holds `markdown`; `pages` (each with `pageNumber`, `angle`, `width`, `height`, `unit` of `inch`, `words` with `content`, `confidence`, `span` and `source`, `lines`, `formulas`); `paragraphs` (`role` of `title`, `sectionHeading`, `pageHeader`, `pageFooter`, `pageNumber` or none, `span`, `source`); `tables` (`cells` with `rowIndex`, `columnIndex`, `rowSpan`, `columnSpan`, `kind`, `elements`, `source`); `sections` (`elements`, in reading order); `figures`. A `source` is a page number and a polygon in inches from the page's top left. A `span` counts Unicode code points into `markdown` (`stringEncoding` is `codePoint`, the default). No saved result holds a figure yet.

| In the result | In the Markdown | Count | Ruling |
|---|---|---|---|
| the order of blocks | the order of `sections[].elements`; a paragraph that a cell's `elements` names is written in that cell and not again | | read |
| a paragraph of role `title` or `sectionHeading` | a heading; its level is the count of `#` at the paragraph's span in `markdown`, 1 where there is none | | R379, R385 |
| a paragraph with no role | a paragraph; a list item stays one paragraph with its marker as text | | part 02 § 3.2 |
| a paragraph of role `pageHeader`, `pageFooter`, `pageNumber` | dropped | `dropped.headers`, `.footers`, `.pageNumbers` | part 02 § 3.2 |
| the end of a page that is not the last | nothing | `dropped.pageBreaks` | part 02 § 3.2 |
| a table | from its cells and spans; a row whose cells are `columnHeader` is a header row | | R299, R387, R388 |
| a figure | a figure block: the paragraphs its `elements` name, and its caption | `figures` | part 02 § 3.2 |
| a formula | its characters, in reading order | `formulas` | R304 |

**Characters, for a page with a text layer (R302 to R305).** A text-layer word belongs to the paragraph, cell or formula whose polygon holds the word's centre. Inside a paragraph, words are ordered by the service's line, then left to right. Text-layer words that fall inside one word of the service are joined with no space; all others with one space. A word broken at a line's end is left as the page has it. A text-layer word in no polygon refuses the file (R397).

**A region with no text-layer word (R1014).** A paragraph, cell or formula of the service that holds the centre of no text-layer word (a stamp, a scanned signature, a picture with words in it) is written with the service's own words, exactly as Task 2 writes it for a scanned page. A region that holds at least one text-layer word takes its characters from the layer alone, as above. The page stays `text_layer`: its confidences are `null`, the account's minimum does not apply to it (R381), and the region adds nothing to `textLayerDiffers` (D11). No member counts such regions.

**Positions.** The service's polygon is in inches from the top left of the page as shown. PdfPig gives points from the bottom left of the page's own space. `TextLayerMatch` converts the service's side: a point `(x, y)` in inches becomes `(72x, H − 72y)` in points, where `H` is the shown page's height in points; for a page whose `/Rotate` is 90, 180 or 270 the text-layer words are first turned into the shown page's space. The service's `angle` is a scan's skew and is not used on a page with a text layer.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | Routes, in `DocumentConversion`, for a Markdown extraction. A PDF: `TextLayer.Read` first, inside the shared gate and the shared 20-second clock (`DocumentExtraction.cs:150,210`). The gate is private; it is reached through `DocumentExtraction.RunGatedAsync`, which `plan-05-converter-word.md` adds (D9), with the `gateWait` that plan hands `ConvertAsync`; a gate that does not open or a clock that fires is `refused` with the reason `busy` or `timed-out`, as that plan answers it for a Word file. A PDF the text layer cannot open (locked, corrupt, too many pages, blank) is refused with the shared outcome and 31's sentence for it, and nothing is sent (Task 3, `TextLayerRead`). A page with no letter and at least one image is a scanned page. That is the shared extractor's rule for a whole file (`PdfDocumentExtractor.cs:97-104`: it sums letters and images over all pages and decides once); Task 3 makes it an `internal static` function of two counts, used there for the file and by `TextLayer` for each page. With `ocr: false` and any scanned page the file is refused and nothing is sent. Otherwise the service is called. An image file: the service where `ocr` is `true`; refused before any request where it is `false`. A file on this route never reaches the shared OCR client (`prebuilt-read`): the hook answers every PDF and image file on a Markdown extraction, so the loop does not call the shared extractor for it. | part 02 §§ 2.6, 3.1; R370, R382; the fifth read, findings 3, 4 and 8 |
| D2 | A scanned page that also holds invisible text over its image (text rendering mode 3) is a scanned page, and its text layer is not used. PdfPig 0.1.15 exposes it: a letter has `RenderingMode` (read back on file 15, 2026-12-25). | R397 |
| D3 | The client is `Azure.AI.ContentUnderstanding` 1.1.0, analyzer `prebuilt-layout`, constructed with the service version `2025-11-01`. It sends the file's bytes and nothing else: no file name, no account, no job id. | R376, R204, R398 |
| D4 | **One parse path.** The client takes the final response's raw JSON (the operation's raw response content) and gives it to `LayoutResult.Parse`. The SDK's typed result is not read. Tests run the client against a stub transport that serves the recordings, so a recording and a live answer are parsed by the same code. | finding 19; plan |
| D5 | **The pinned version (R398).** The request must carry `api-version=2025-11-01`; `LayoutClientTests.EveryRequest_NamesThePinnedVersion` asserts it. `LayoutResult.ApiVersion` other than `2025-11-01` gives `LayoutStatus.VersionChanged`: the answer is not used, the result is deleted, and the job is told the service is unavailable. The log line holds the version the service named. | R398 |
| D6 | **The delete in every ending (R160).** The analysis is started with `WaitUntil.Started` and its operation id kept at once. The answer is awaited under the converter's clock. In a `finally`, `DeleteResult(id)` runs with a fresh cancellation token of its own, 10 seconds. The client's retry policy is none, so a POST is never sent twice and no second result is orphaned. | R160, R378; finding 21 |
| D7 | The shared `AzureDocumentIntelligenceOcr` gets the same shape: `WaitUntil.Started` in place of `WaitUntil.Completed` (`AzureDocumentIntelligenceOcr.cs:88`), the result id kept, `DeleteAnalyzeResultAsync("prebuilt-read", id)` in a `finally`, for every spec version. `IDocumentOcr` does not change: the delete is inside the client. Its two log calls that pass the exception (`:106`, `:111`) pass the status and error code instead. Its retry policy is not changed (31's behaviour): a POST the library sent twice may leave one result to the service's 24-hour expiry, which is R160's fallback. | R378; finding 22 |
| D8 | Settings, each read as the OCR client reads its own (`AzureDocumentIntelligenceOcr.cs:10,28,113`; `docs/CONFIGURATION.md:559-562`): `DocumentExtraction__ConverterEndpoint`; `DocumentExtraction__ConverterTimeoutSeconds`, 60 by default. With no endpoint set, a file that needs the service is refused with a sentence, as an image is today with no OCR. There is no retry setting (D6). | plan |
| D9 | **Errors (R396).** Status 400, 413, 415 or 422 from the analysis: the file is refused (`LayoutStatus.RefusedFile`), with a sentence that says the file could not be read: the draft ruled 2027-01-02 (R1092), "The file for <input id> couldn't be read. Check that it opens, then send it again." `<input id>` is the id of the input the file was sent for, never its title (R1068); the hook the V32 starter builds is given it (`plan-05-converter-word.md`, D1) and writes the sentence. It is the sentence `plan-05-converter-word.md` gives a Word file it cannot read (its D10). Status 401, 403, 404, 408, 409, 429, any 5xx, any status not named here, a timeout and a transport fault: `LayoutStatus.Unavailable` or `TimedOut`. A final answer that does not parse, or whose `status` is not `Succeeded`, is `Unavailable` too; the builder lists in the pull request the error codes it met. Each of these is answered as a new outcome `converter-unavailable`, **503 at a job start**. No start answers 503 for a file today: every refused file is `ConsultGenerationJobStartError.InputFileUnreadable`, 422, `ocr-unavailable` included (`Jobs/ConsultGenerationTransport.cs`, `StatusFor`). The 503 for `ocr-unavailable` is the preview endpoint's alone (`Documents/DocumentExtractions.cs`, `StatusFor`), which this plan does not touch. So Task 5 makes three shared additions. (1) A start error `ConsultGenerationJobStartError.ConverterUnavailable`, appended last; in `ExtractInputFilesAsync`, the `InputFileExtraction` of a refused file carries it as its `ErrorKind` where the outcome is `converter-unavailable`, and `InputFileUnreadable` for every other outcome, as today. (2) An arm in the transport's `StatusFor` that answers it 503. (3) An arm in the email door's switch over `start.Error` (`Email/EmailIntakeProcessor.cs`) that records it `EmailIntakeOutcomes.RejectedAttachments`, as a start refused for `ocr-unavailable` is recorded today (R1030); the sender gets D18's sentence. `A31Start_WhoseOcrIsUnavailable_IsStill422` pins 31. | R396, R1030, R1068, R1092; the fifth read, findings 2 and 5 |
| D10 | **Confidence.** For each OCR page: the mean and the lowest of its words' confidences. The account's minimum is compared with the mean over the words of OCR pages only; a file with no OCR page is never refused by it. | R181, R381, R397 |
| D11 | `textLayerDiffers`: for each paragraph and cell on a text-layer page, the Levenshtein distance, in Unicode code points, between the service's text of it (its words joined by one space) and the text-layer text written for it; summed over the file. `null` where no page has a text layer. A region written with the service's own words (R1014) is not compared and adds 0. The numbers of `textlayer-measurement.md` came from another algorithm and word order, so they are not the expected values: Task 3 pins what this definition gives on the eight files, and lists them in the pull request beside the measured ones. | P22; R306; finding 27 |
| D12 | A span is in code points. `LayoutResult` keeps `markdown` and converts a span to a string range by counting code points; `ASpan_AfterAnAstralCharacter_PointsAtTheSamePlace` holds it, on a hand-written answer in the test: the service returned no character outside the Basic Multilingual Plane for any of four tried (`converter-recordings/README.md`), so no recording can. | finding 20 |
| D13 | **Recordings (R380).** The planning agent makes them, from fictional files, and keeps them in the planning folder (`docs/customizable-workflow/m40/converter-recordings/`, made 2026-12-25); Task 1 copies files and recordings in, byte for byte, and never makes one again. A recording is the whole final response of the analysis, as JSON, with the top-level `id` (and any other operation id) replaced by the text `recorded`; nothing else is edited. It sits beside its file as `<file name>.recorded.json` (`01-plain.pdf.recorded.json`). The planning folder holds it as `<file name>.json` (`01-plain.pdf.json`), so Task 1's copy gives each recording its new name and changes no byte. The list is under Task 1. | R380; finding 33 |
| D14 | Goldens: for each recorded file the Markdown written, under `tests/V32Convert/Golden/layout/`, marked `* -text` (R341), regenerated with `GOLDEN_UPDATE_V32=1`. Counts are asserted in the test's own text. | R341 |
| D15 | The version (R375). `v32/constants.json`'s `converters` gains `"consultologist-layout": 1`. `ConverterVersionTests.TheLayoutGoldens_AreTheOnesPinnedForVersion1` holds, beside the number, the SHA-256 of the sorted names and bytes of every golden under `Golden/layout/`. | R375 |
| D16 | The origin (R374). After `ExtractionSteps.Of`, the V32 starter sets `Converter` to `new ConsultExtractionStep("consultologist-layout", "<n>")` and leaves `PageCount` as the extraction gave it. **The extractor id (R1031).** The hook's `converted` result names `PdfDocumentExtractor.ExtractorId` for a PDF, with a text layer or scanned, and `ContentUnderstandingLayout.ExtractorId`, a new id `layout/<library version>`, for an image file; a Word file keeps `plan-05-converter-word.md`'s, D1. The file's kind is `FileIntake.KindOf`'s word, `pdf` or `image`. `Parser` is as `Of` leaves it: PdfPig and its version for a PDF; `null` for an image file, since `Of` knows no parser named `layout` and returns such an origin as it is (read 2027-01-02, `Documents/ExtractionSteps.cs`; that file is not edited). **The service's name (R1031)** is one constant, `ContentUnderstandingLayout.Service`, `Azure AI Content Understanding`, and no other place in `src/` holds those words. Where the service read a page by OCR, `Ocr` is set to that constant and `prebuilt-layout/2025-11-01`, in the member 31 already has (R400); `AnOcrPage_IsRecordedInTheOriginsOcrMember` and `ATextLayerPdf_RecordsNoOcr` in Task 5 hold it. | R374, R375, R400, R1031; `ExtractionSteps.cs:44` |
| D17 | **The live check (R398).** `scripts/check-converter-live.cs` sends each fixture file to the service named by a setting, and reports for each: whether `result.contents`, in canonical JSON, has the SHA-256 the recording's has; whether the Markdown built equals the golden; and the API version named. It deletes each result. It is run by the owner on dev before each release that touches the converter, never in CI and never by a session. | R89, R263, R398; P27 |
| D18 | New refusal sentences are drafts until slice 6's review, each listed in the pull request: the converter is not set up; the converter did not answer; the service could not read this file, worded by D9 (ruled 2027-01-02, R1092) and still a draft for that review; a text-layer word in no region of the page; a scan on an input that refuses scans (area 03's, reused). A PDF the text layer cannot open takes 31's sentence for its outcome; none is new. | R396, R397, R1092; plan |
| D19 | The route's switch is one task (Task 5). The package and the contracts arrive before it, unwired and unpinned. | R331, R332 |

## Owner actions (not tasks)

1. Approve the plan once it is on `main`: `sudo factoryctl add area m40 04b`, then `sudo factoryctl add plan m40 04b <this file's path>`. The id is `04b` (R1012); `add plan` on `04` would replace the first plan's pin.
2. Create the area's issue (`M40 build, area 04b: the converter, the service route`, label `m40-area`).
3. On dev: set `DocumentExtraction__ConverterEndpoint` to the Content Understanding resource in Canada Central, and give the function app's identity the role that lets it call the service.
4. After the merge and the dev deploy, and before each later release that touches the converter: run `scripts/check-converter-live.cs`; send one fictional PDF and one fictional scan through a raised fixture and read the note each gives; then ask the service for each deleted result and see "not found".
5. Later: fictional PDFs from Word, a records system and a print driver, for R397's first case and R385.

## Review Focus

1. **A character of a correct PDF changed on its way to a model** → `TextLayerTests.TheThreeMeasuredMisreadings_AreTheTextLayers` (`± 1`, `HbA1c`, `µg`) and `EveryTextLayerWord_IsInTheMarkdownOnce` (Task 3).
2. **A request leaving without `geography`, or a result left at the service** → `LayoutClientTests.EveryRequest_SaysGeography`; `AResult_IsDeleted_WhenRead`, `…_WhenTheAnswerDoesNotParse`, `…_WhenTheClockFires`, `…_WhenTheCallerCancels`; `ThePost_IsNeverSentTwice` (Task 4).
3. **Patient text in a log** → `LayoutClientTests.NoLogLine_HoldsAMarkerWord_OnAnyPath`: the stub's success body and its error body both hold a marker word, and no captured log line or exception message holds it; the same for the shared OCR client (Task 4).
4. **A scan sent to a service from an input that refuses scans** → `RoutesTests.AScannedPdf_OnOcrFalse_IsRefused_AndNoRequestIsSent`, `APdfWithOneScannedPage_OnOcrFalse_…`, `AnImageFile_OnOcrFalse_…`; and a file on the Markdown route read twice → `AFileOnTheMarkdownRoute_NeverReachesTheSharedOcr` (Task 5).
5. **A job below 32 getting other text, or another status** → `SharedExtractorTests.A31Job_GetsThePlainTextItGotBefore`, on one PDF and one scan, with the delete now made (Tasks 4 and 5); `RoutesTests.A31Start_WhoseOcrIsUnavailable_IsStill422` (Task 5).
6. **Words a clinician can see on the page dropped from a PDF with a text layer** → `TextLayerTests.ARegionWithNoTextLayerWord_IsWrittenWithTheServicesWords`, on file 11's picture (R1014; Task 3).

---

### Task 1: The recordings, and what they must hold

The gate of this pull request. Nothing else is built before it passes.

**Files:**
- Create: `tests/Fixtures/Converter/` — each fictional file with its recording beside it (the list below), and `.gitattributes` (`* -text`)
- Create: `src/Consultologist.PackageFormat/V32/Convert/LayoutResult.cs`; `tests/V32Convert/RecordingsTests.cs`

**The recordings** (D13). Each made with `prebuilt-layout`, API `2025-11-01`, `processingLocation=geography`, the bytes as the request body, the default string encoding, twice, with the two answers' `result.contents` equal:

| # | File | What it must hold |
|---|---|---|
| 1 to 8 | the eight PDFs of `textlayer-measurement.md`, the same bytes | as measured: two columns, a table, a formula, the three misread words |
| 9 | one page as a PNG scan | a heading, two paragraphs, a ruled table |
| 10 | the same page as a TIFF | the same |
| 11 | a PDF with a picture that has words in it, and a caption | a `figures` entry with its `elements` and caption |
| 12 | a PDF with a table that has a header row, a cell spanning two columns and a cell spanning two rows, and a cell of two paragraphs | `columnHeader` cells, spans, a cell with two `elements` |
| 13 | a PDF of three pages whose second page is a scanned image | text-layer pages and an OCR page in one result |
| 14 | a PDF with a text layer whose second page has `/Rotate 90` | a turned page |
| 15 | a one-page scan with invisible text laid over the image | for D2 |
| 16 | a PDF whose first paragraph shows U+1D6FC before a heading | the service returns `α` (U+03B1): a character the text layer and the service disagree on. It does not serve D12 |

**Interfaces:**
- Produces: `LayoutResult` — `ApiVersion`, `AnalyzerId`, `Markdown`, `Pages` (`Number`, `Angle`, `Unit` (`inch` for a PDF, `pixel` for an image file, as the recordings show), `Width`, `Height`, `Words` with `Content`, `Confidence`, `Span`, `Polygon`; `Lines`; `Formulas`), `Paragraphs` (`Role`, `Span`, `Page`, `Polygon`), `Tables` (`Cells` with `RowIndex`, `ColumnIndex`, `RowSpan`, `ColumnSpan`, `Kind`, `Elements`, `Polygon`), `Figures` (`Elements`, `Caption`), `Sections` (`Elements`) — and `LayoutResult.Parse(string finalResponseJson)`, and `LayoutResult.Slice(Span span) : string` (D12).

- [ ] **Step 1:** Tests: `EveryRecording_Parses`; `EveryRecording_NamesThePinnedVersion_AndPrebuiltLayout`; `EveryRecording_HoldsWhatThePlanReads` — a word has a confidence, a span and a polygon; a paragraph a span and a polygon; a cell its indexes, spans and elements; a result its sections; `TheFigureFile_HoldsAFigure_WithItsCaption`; `AHeadingsSpan_StartsAtItsHashMarks` (R379); `ASpan_AfterAnAstralCharacter_PointsAtTheSamePlace` (D12, on a hand-written answer); `AnImageFilesPositions_AreInPixels` (files 9 and 10); `NoRecording_HoldsACarriageReturn`; `NoRecording_HoldsAHostAKeyOrAnId` (no `https://`, no `Ocp-Apim`, no GUID but in file names). Run: fail.
- [ ] **Step 2:** Copy the files and recordings in from the planning folder. Write `LayoutResult`.
- [ ] **Step 3:** A member the plan reads that no recording holds, or a recording that is missing, is a **block**, reported with its number. Full suite. Commit and push.

### Task 2: Markdown from the service's result alone

Not called by anything yet. A scan's route in full; no text layer yet.

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/Convert/LayoutMarkdown.cs`, `TextLayerPage.cs`
- Create: `tests/V32Convert/LayoutMarkdownTests.cs`; goldens under `tests/V32Convert/Golden/layout/`

**Interfaces:**
- Consumes: `LayoutResult`; the first pull request's `ConvertedDocument`, `ExtractionCounts`, `PageRead` and `MarkdownWriter.Write`.
- Produces: `TextLayerPage(int Number, double WidthPoints, double HeightPoints, int Rotation, bool IsScanned, IReadOnlyList<TextLayerWord> Words)`; `TextLayerWord(string Text, double Left, double Bottom, double Right, double Top)`; `LayoutMarkdown.Build(LayoutResult result, IReadOnlyList<TextLayerPage>? textLayer) : ConvertedDocument`, pure. With `textLayer` null every page is read from the service's words. It throws `LayoutFaultException(string Reason, int Page)` with `Reason` from a closed list (`word_in_no_region`); its message is the reason and the page number.

- [ ] **Step 1:** Tests, each on a recording, with `textLayer` null: `Blocks_AreInTheOrderOfTheSections`; `AParagraphInACell_IsWrittenInTheCell_AndNotAgain`; `ATitle_And_ASectionHeading_AreHeadings_AtTheLevelOfTheirHashMarks` (R379); `AHeadingWithNoHashMark_IsLevel1`; `PageHeaders_Footers_And_Numbers_AreDropped_AndCounted`; `PageBreaks_AreCounted`; `AListItem_StaysAParagraph_WithItsMarker`; `ARuledTable_IsAPipeTable`; `ASpan_OrACellOfTwoParagraphs_MakesAGridTable`; `AColumnHeaderRow_IsAHeaderRow` (R387); `AFigure_IsAFigureBlock_AndIsCounted`; `AFormula_IsCounted_AndIsNotLatex` (R304); `EachPage_SaysOcr_WithItsMeanAndLowestConfidence` (R205, D10); `TextLayerDiffers_IsNull_ForAScan`; `ThePng_AndTheTiff_GiveTheSameMarkdown`. Goldens: the Markdown of files 9 and 10. Files 11 and 12 are PDFs with a text layer: the tests above read their recordings with `textLayer` null and assert in their own text, and their goldens are Task 3's, made through the text-layer arm (R1014). Each golden parses under `Pipeline32` to the structure of its model. Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 3: The text layer

Still not called.

**Files:**
- Create: `src/Consultologist.Api/V32/Convert/TextLayer.cs` (PdfPig); `src/Consultologist.PackageFormat/V32/Convert/TextLayerMatch.cs`, `TextLayerDiff.cs`
- Modify, shared: `src/Consultologist.Api/Documents/PdfDocumentExtractor.cs` (`Options`, line 35, made `internal static`; the rule of lines 97 to 104, no letter and at least one image, made an `internal static` function of two counts, `IsScanned(int letters, int images)`, used there for the whole file and by `TextLayer` for each page; no change of behaviour)
- Modify: `LayoutMarkdown.cs` (the text-layer arm); `tests/V32Convert/TextLayerTests.cs`; more goldens

**Interfaces:**
- Produces: `TextLayer.Read(byte[] pdf) : TextLayerRead`, with the shared extractor's parsing options, so a hostile PDF is bounded as it is today (`PdfDocumentExtractor.cs:29-63`); words already turned into the shown page's space where the page is rotated. `TextLayerRead(IReadOnlyList<TextLayerPage>? Pages, string? Outcome)`, in `TextLayer.cs`, holds exactly one of the two. `Outcome` is the shared outcome the shared extractor gives the same bytes, one of `password-protected`, `corrupt`, `too-many-pages` and `empty` (`DocumentExtractionOutcomes`); a scan is not an outcome here, its pages are `IsScanned`. `ConvertAsync` (Task 5) answers an `Outcome` as `refused` with that reason and 31's sentence. `TextLayerMatch.Assign(LayoutResult, IReadOnlyList<TextLayerPage>)`; `TextLayerDiff.Count(LayoutResult, …) : int?` (D11).

- [ ] **Step 1:** Tests, on the recordings. *Review Focus* 1. `Words_AreOrderedByTheServicesLine_ThenLeftToRight` (R302, the two-column file); `WordsInsideOneServiceWord_AreJoinedWithNoSpace` (R303); `AFormulaRegion_TakesTheTextLayersCharacters` (R304); `AWordBrokenAtALinesEnd_IsLeftAsThePageHasIt` (R305); `APolygonInInches_IsMatchedToPointsFromTheBottomLeft`, on a word at a known place; `ARotatedPage_MatchesEveryWord` (file 14); `AMixedFile_ReadsItsScannedPageFromTheService_AndTheOthersFromTheLayer` (file 13), with each page's `Read`; `AScanWithInvisibleText_IsAScannedPage` (D2, file 15); `AWordInNoRegion_RefusesTheFile` — file 1's recording paired with file 2's text layer gives `LayoutFaultException("word_in_no_region", page)`, and the message holds no word (R397); *Review Focus* 6, with `ARegionWithNoTextLayerWord_LeavesItsPageTextLayer_WithNullConfidences` and `ARegionWithNoTextLayerWord_AddsNothingToTextLayerDiffers` (R1014, file 11: the paragraphs the service read from the picture are in the figure block); `ALockedPdf_ACorruptPdf_APdfOfTooManyPages_AndABlankPdf_GiveTheSharedOutcome_AndNoPages`, each on a small fictional file made in the test; `TheSharedExtractor_StillAnswersNoTextLayerForAScan_AndEmptyForABlankPdf` (the pin of 31 for `IsScanned`); `TextLayerDiffers_IsZero_WhereTheMeasurementFoundNoDifference` (the files measured 0), `…_IsNotZero_WhereItFoundSome`, and `…_IsThePinnedNumber`, one row for each of the eight (D11); `TheSameFileAndAnswer_GiveTheSameBytes`. Goldens: the Markdown of files 1 to 8 and 11 to 16; files 11 and 12 through the text-layer arm (R1014). Run: fail.
- [ ] **Step 2:** Implement. Work out D11's eight numbers, write them into the test, and keep the list for the pull request.
- [ ] **Step 3:** Full suite. Commit and push.

### Task 4: The client, and the delete at both services

The layout client is not called by a job yet. The shared OCR client's delete is live from this task, for every version.

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/Convert/IDocumentLayout.cs`; `src/Consultologist.Api/V32/Convert/ContentUnderstandingLayout.cs`; `tests/V32Engine/LayoutClientTests.cs`, `tests/V32Engine/StubTransport.cs`; `tests/OcrDeleteTests.cs`
- Modify: `Directory.Packages.props`, `src/Consultologist.Api/Consultologist.Api.csproj` (the new package); `src/Consultologist.Api/ApiServices.cs` (registered only where 32 is admitted and the endpoint is set); `docs/CONFIGURATION.md` (D8's two settings)
- Modify, shared: `src/Consultologist.Api/Documents/AzureDocumentIntelligenceOcr.cs` (D7)
- Submodules, pushed and not pinned: `consultologist-package-format` (`v32/constants.json`: `consultologist-layout`, D15; `v32/sentences.json`: D18's; `scripts/check-v32.py`); `consultologist-provenance` (`hash-definitions.md`, definition 8's words for a PDF and a scan; `provenance-record.md`)

**Interfaces:**
- Produces:
  ```csharp
  public interface IDocumentLayout
  {
      bool IsConfigured { get; }
      Task<LayoutAnswer> ReadAsync(ReadOnlyMemory<byte> file, CancellationToken ct);
  }
  public sealed record LayoutAnswer(LayoutStatus Status, LayoutResult? Result);
  public enum LayoutStatus { Read, RefusedFile, Unavailable, TimedOut, VersionChanged }
  ```
- Produces, on `ContentUnderstandingLayout` (R1031, D16): `internal const string Service = "Azure AI Content Understanding";`, the service's recorded name, as `AzureDocumentIntelligenceOcr.Service` is the other service's; and `internal static string ExtractorId { get; }`, built as the shared clients build theirs, `ExtractorIdentity.For("layout", <the assembly of Azure.AI.ContentUnderstanding>)`, so it reads `layout/<library version>`. Nothing reads either until Task 5.

- [ ] **Step 1:** Add the package and restore. A downgrade warning (NU1605), or a move of `Azure.Core` (1.56.0 today) or `System.ClientModel` (1.12.0 today) that breaks another package, is a **block**. Build.
- [ ] **Step 2:** Tests, against `StubTransport`, which serves the recordings and counts requests. *Review Focus* 2 and 3. `EveryRequest_NamesThePinnedVersion` (D5); `TheRequest_HoldsTheBytes_AndNoNameOrId`; `AnAnswerOfAnotherVersion_IsVersionChanged_AndIsDeleted` (R398); `EachStatus_GivesItsOutcome`, one row for each status of D9 (R396); `AStatusNotNamed_IsUnavailable` (418); `AFinalAnswerThatDoesNotParse_OrWhoseStatusIsNotSucceeded_IsUnavailable_AndIsDeleted` (D9); `ATimeout_IsTimedOut`; `AFailedDelete_IsLogged_AndTheResultIsStillReturned`; `ARecording_AndTheClientsAnswer_ParseToTheSameResult` (D4); `WithNoEndpoint_IsConfigured_IsFalse`; `TheServicesName_IsAzureAIContentUnderstanding` (the constant's value, letter for letter) and `TheExtractorId_IsLayout_AndTheLibrarysVersion` (it starts `layout/` and equals `ExtractorIdentity.For("layout", <that assembly>)`; `ExtractionSteps.Of` returns an origin naming it unchanged; `Split` is private until `plan-07`, Task 2, and is not called here) (R1031). In `OcrDeleteTests`, for the shared client: `TheOcrResult_IsDeleted_WhenRead`, `…_WhenTheClockFires`, `…_WhenTheCallerCancels`; `TheTextReturned_IsWhatItWasBefore`; `NoLogLine_HoldsAMarkerWord_OnAnyPath`. Run: fail.
- [ ] **Step 3:** Implement (D3 to D9). Run each submodule's check script; push each `m40-build`; do not move a pin.
- [ ] **Step 4:** Full suite. Commit and push.

### Task 5: The service route is switched on

One task (D19).

**Files:**
- Modify: `src/Consultologist.Api/V32/Convert/DocumentConversion.cs` (D1's routes), `src/Consultologist.Api/V32/V32JobStarter.cs` (D16; the hook of `plan-05-converter-word.md`, D1, hands `ConvertAsync` its three new arguments, names a `converted` result's extractor id by the file's kind (R1031: `PdfDocumentExtractor.ExtractorId` for `pdf`, `ContentUnderstandingLayout.ExtractorId` for `image`), and maps `converter_unavailable` to a refusal whose outcome is `converter-unavailable` and whose sentence is D18's); the two submodule pins; `tests/V32ContractsTests.cs`; `tests/V32Convert/ConverterVersionTests.cs`
- Modify, shared: `src/Consultologist.Api/Documents/DocumentExtraction.cs` and `DocumentExtractionCopy.cs` (one new outcome, `converter-unavailable`; an addition); `src/Consultologist.Api/Jobs/ConsultGenerationJobStarter.cs` (`ConsultGenerationJobStartError.ConverterUnavailable`, appended last; in `ExtractInputFilesAsync`, the `ErrorKind` of a refused file where its outcome is `converter-unavailable`); `src/Consultologist.Api/Jobs/ConsultGenerationTransport.cs` (`StatusFor`: the arm, 503); `src/Consultologist.Api/Email/EmailIntakeProcessor.cs` (the switch over `start.Error`: the arm) — D9's three additions
- Create: `tests/V32Engine/RoutesTests.cs`
- Modify: `tests/V32Scaffold/SharedExtractorTests.cs`

**Interfaces:**
- Consumes: the first pull request's `DocumentConversion.ConvertAsync(byte[] bytes, string fileKind, TimeSpan gateWait, CancellationToken ct)`, `ConversionResult`, `ConverterIdentity`, `DocumentExtraction.RunGatedAsync` and the `convert` hook.
- Produces: `ConvertAsync(byte[] bytes, string fileKind, TimeSpan gateWait, bool ocr, IDocumentLayout? layout, double? minConfidence, CancellationToken ct)`. `Outcome` gains `converter_unavailable`; `not_this_route` is no longer returned for a PDF or an image file. The caller is the hook the V32 starter builds (`plan-05-converter-word.md`, D1). It passes the `ocr` of the input whose id the hook is given; the registered `IDocumentLayout`, `null` where none is registered; and the account's OCR minimum, a fraction, which the V32 starter works out once for the start from its own `IAccountSettingsStore` as the shared starter does (`ConsultGenerationJobStarter.cs:1260-1265`: the settings `OcrConfidenceGate` and `OcrMinConfidence` through `OcrConfidenceSettings.EffectiveMinConfidence`). The file's kind is `FileIntake.KindOf`'s word (`plan-04-file-inputs.md`, D22): `pdf` and `image` take this plan's routes. A `refused` result whose reason is a shared outcome (`password-protected`, `corrupt`, `too-many-pages`, `empty`, `busy`, `timed-out`) is handed back with no sentence of its own, so the loop writes 31's.

- [ ] **Step 1:** Tests, with a stub `IDocumentLayout` that serves the recordings and counts calls. `APdfWithATextLayer_TakesItsCharactersFromTheLayer`; `AScan_OnOcrTrue_IsReadByTheService`; *Review Focus* 4; `APdf_OnAPlaintextExtraction_NeverReachesTheConverter`; `AFileOnTheMarkdownRoute_NeverReachesTheSharedOcr` (a scan, an image file and file 13: the `IDocumentOcr` substitute receives no call); `ALockedPdf_ACorruptPdf_OnAMarkdownExtraction_AreRefusedWith31sSentence_AndNoRequestIsSent` (D1); `OverOcrMaxPages_IsRefused_BeforeAnyRequest`; `Over100Pages_IsRefused`; `Over256KiBOfMarkdown_IsRefused`; `TheServiceDown_IsConverterUnavailable_503` (a start through the transport: the start error is `ConverterUnavailable` and `StatusFor` answers 503; D9); `A31Start_WhoseOcrIsUnavailable_IsStill422` (the start error is still `InputFileUnreadable`); `AnEmailStart_WhoseConverterIsUnavailable_IsRecordedRejectedAttachments_AndA31EmailStartIsRecordedAsBefore` (R1030); `AFileTheServiceRefuses_IsRefusedWithItsSentence_NotTryAgain` (R396; the sentence is D9's ruled wording with the input's id in it, R1092, and not the sentence of `converter-unavailable`); `AVersionChange_IsConverterUnavailable` (R398); `WithNoEndpoint_AFileThatNeedsTheService_IsRefusedWithItsSentence`; `UnderTheAccountsMinimum_AScanIsRefused`; `…_ATextLayerPdfIsNot` (R381); `…_AMixedFile_IsJudgedOnItsScannedPagesOnly` (R397); `…_ATextLayerPageWithARegionTheServiceRead_IsNot` (R1014, file 11); `AWordInNoRegion_IsRefusedWithItsSentence` (R397); `TheTextLayerParse_RunsInsideTheSharedGateAndClock`; `TheOrigin_NamesTheLayoutConverter_AndThePageCount` (D16); `AConvertedPdf_NamesThePdfExtractorsId_AndItsParserIsPdfPig`, on a text-layer PDF and on a scanned one, and `AConvertedImageFile_NamesTheLayoutId_AndHasNoParser` (R1031); `AnOcrPage_IsRecordedInTheOriginsOcrMember`, whose name is `ContentUnderstandingLayout.Service` and whose model is `prebuilt-layout/2025-11-01`, and `ATextLayerPdf_RecordsNoOcr` (D16); `TheCounts_AreReturned_AndNotRecorded` (R374); `ARefusedStart_LeavesNoResultAtTheService`; `ANoteFromAPdf_HashesInto_effectiveInputHash8`; `TheLayoutGoldens_AreTheOnesPinnedForVersion1` (D15); *Review Focus* 5. Run: fail.
- [ ] **Step 2:** Implement; move the pins.
- [ ] **Step 3:** Full suite, then `.github/scripts/run-e2e.sh`. Commit and push.

### Task 6: The live check, the documents and the pull request

**Files:**
- Create: `scripts/check-converter-live.cs` (D17); `tests/V32Engine/LiveCheckScriptTests.cs`
- Modify: `docs/customizable-workflow/engine-v32.md` (the routes; the two settings; the live check and when the owner runs it; what is deleted and when; what a log line holds), `docs/customizable-workflow/package-format-v32/index.md`; `external/consultologist-package-format/package-format-v32.md`

- [ ] **Step 1:** Write the script. `LiveCheckScriptTests` runs it against `StubTransport`: `AnUnchangedService_ReportsEveryFileEqual`; `AChangedContents_IsReported_WithTheFilesNumber`; `AChangedVersion_IsReported`; `EveryResult_IsDeleted`. No session runs it against a service.
- [ ] **Step 2:** Write the documents. Full build and suite; `.github/scripts/run-e2e.sh`; each check script of the submodules.
- [ ] **Step 3:** Open the pull request with the runbook's body. Under *Goldens to review*: each Markdown golden beside its file's description. Under *Decisions made during build*: every sentence's wording; D11's eight numbers beside the measured ones; what D2 found; how often a heading's level on files 9, 10 and 13 differs from the file's own (R385).

---

## Not in this plan

- **The model, the writer and the Word route:** the first pull request (`plan-05-converter-word.md`).
- **The extraction row,** `extractions`, storage 13, the limits in the header, the doors, and steps 31, 32, 32a, 32b and 33d: area 05 (R360, R362).
- **Drawing a grid table** in the PDF and the Web, and `Pipeline32` for a 32 job's documents: area 17 (R377). (Corrected 2026-12-27: this said "the PDF, the Word file and the Web"; no Word file is made anywhere in the product.)
- **Images as inputs,** EXIF removal, transcripts, the spreadsheet door: the plan after area 05 (R361, R371, R372).
- **`prebuilt-read` for `plaintext`** stays as it is, but for the delete and its log lines.
- **A packaged PDF converter** and a rule that rebuilds a list from a PDF: #1565, a later milestone.
- **History showing how a file was read:** Milestone 41 (R25).

## Verification (end to end)

1. The build, the suite and the browser suite are green on the pushed head; `V31FrozenTests` passes with its hash unchanged.
2. `RecordingsTests`, `LayoutMarkdownTests`, `TextLayerTests`, `LayoutClientTests`, `OcrDeleteTests`, `RoutesTests` and `ConverterVersionTests` pass, and every golden under `tests/V32Convert/Golden/layout/` holds only `\r\n`.
3. The owner's, on dev: `scripts/check-converter-live.cs` reports every file equal; one fictional PDF and one fictional scan sent to a raised fixture give a note whose input text is the golden's.
4. The owner's, on dev: after those runs, a request for each deleted result at each service answers "not found".

## Not verified while planning (the builder reports, and stops where noted)

- `Azure.AI.ContentUnderstanding` 1.1.0's own dependencies: it is not in the local package cache. Task 4's first step decides.
- How the library gives the final response's raw JSON and the operation's id after `WaitUntil.Started`, by member name. Its page on Microsoft Learn says the operation's `Id` is used with `DeleteResult`. If the raw JSON cannot be had, that is a **block**: D4's one parse path is not given up by the builder.
- Whether the library lets the service version be pinned to `2025-11-01`, and what its default is.
- Read on the recordings, 2026-12-25 (`converter-recordings/README.md`): a figure has `id`, `elements`, `span`, `source` and a `caption` with its own `elements`, and its caption comes before the image in the Markdown; a header cell's `kind` is `columnHeader`; a cell of two paragraphs has two `elements`; a turned page has `angle` 90 and its width and height swapped; an image file's positions are in pixels; **nothing in an answer says which page was read by OCR**, so that is decided from the file (D1). Task 1 stops if a recording lacks what the plan reads.
- Read back with PdfPig 0.1.15 on the recorded files: a letter has `RenderingMode` and a page has `Rotation` (90 on page two of file 14).
- Ruled again (R402): the level the service gives is kept. In files 9 to 16, 3 of 12 headings have the wrong level, all after page one; `AHeadingsLevel_IsTheServices` pins the levels the recordings hold, wrong ones included, and the documents of Task 6 say a level after page one is not reliable.
- The service's own limits on file size, pages and image dimensions, and its prices.
- Heading levels on a scan (R385), and real PDFs: every measured file was made by the engine's own PDF library.
- Whether the service answers a locked PDF with a status of D9's first list. From this plan on a locked PDF is refused by `TextLayer.Read` before any request (D1), so only an image file can show it.
- Whether the text layers of files 11 and 12 hold what their goldens need: no PDF reader was on the planning machine, and file 11's picture was read in its HTML source only. Task 3 reads them; a word in no region on either file is a **block**, reported with the file's number.
- The error codes a failed analysis holds in the body of its final answer (D9); the service's documentation was not opened for them.
- Ruled since (R1031): a converted PDF names `PdfDocumentExtractor.ExtractorId` and a converted image file names the new `layout/<library version>` id; the service's recorded name is the constant `ContentUnderstandingLayout.Service` (D16; Tasks 4 and 5).
- Ruled since (R1030): at the email door a start refused as `converter-unavailable` is recorded as rejected attachments (D9).
- The name of a public type in `Azure.AI.ContentUnderstanding` whose assembly `ExtractorIdentity.For` is given: the package is not in the local cache. The builder takes the client type the layout client constructs.
- Whether Durable's history ever holds an extraction's text: the conversion runs in the starter, before the orchestration, as area 03's extraction does; not read in area 03's code, which is not built.
- The email and forms code, which reach the same starter.

## Revisions (2026-12-25, after the independent review)

| What | Change |
|---|---|
| The open points N1 to N3, N5 to N9, N12 | ruled: R374 to R376, R378 to R382, R385 |
| The cut | this plan holds the recordings, the client, the text layer, the service route and the live check; it consumes the first plan's model and writer by name |
| Where things live | `TextLayer` and the client in the Api; `LayoutResult`, `LayoutMarkdown`, the match and the diff in the library, with no new package there |
| One parse path | the final response's raw JSON, for a recording and a live answer; the version pinned and asserted (R398) |
| `LayoutResult` | polygons in inches, sections, a cell's elements, spans in code points |
| Positions | the conversion between inches from the top left and points from the bottom left, and a rotated page |
| The delete | in every ending, with the id kept from the start, a clock of its own, and no retry of the POST; the same in the shared OCR client, for every version (R378) |
| Logs | a status and an error code only, with a marker-word test on every path |
| Errors | a file error is a refusal; the rest is "unavailable" (R396) |
| A scan on `ocr: false` | decided from the file, before any request (R370, R382) |
| The text layer's three cases | a word in no region refuses the file; the gate on OCR pages only; invisible text over an image is a scan (R397) |
| `textLayerDiffers` | defined; its expected numbers are pinned in Task 3, not taken from the measurement |
| The text-layer parse | inside the shared gate and clock, with the shared options |
| Recordings | sixteen, listed, each the whole final response, made in planning (R380) |
| The version | a hash of the goldens pinned beside the number (R375) |
| The live check | compares `result.contents` in canonical form, the Markdown and the version; run before each release that touches the converter (R398) |
| 2027-01-02, the fifth read | Area `04b`, its branch, its issue title and its two commands (R1012). A region with no text-layer word is written with the service's words, and files 11 and 12 get their goldens through the text-layer arm (R1014; findings 1 and 6). `converter-unavailable` is 503 at a start through three listed shared additions, with 31's `ocr-unavailable` pinned at 422 (finding 2). `TextLayer.Read` gives a shared outcome for a PDF it cannot open (finding 3). A file on the Markdown route never reaches the shared OCR (finding 4). An answer that does not parse or did not succeed, and a status not named, are `Unavailable` (finding 5). The recordings' names (finding 7). The scanned rule as a function of two counts (finding 8). The shared OCR client's retry policy (finding 9). The gate accessor and the starter's seam cited from plans 05 and 04 (the opening finding; `report-09-12`, 10.11) |
| 2027-01-02, the rulings after the fifth read | R1030: the email door's record of a `converter-unavailable` start is ruled, and D9 and its test cite it. R1031: the extractor id of a converted PDF and of a converted image file, and the service's name as one constant in the layout client (D16; Task 4's Interfaces and two tests; Task 5's Files and tests); the open line on the extractor id is removed |
| The first sentences sitting, 2027-01-02 (R1101) | R1092, with R1068: the refusal of a file the service could not read has its ruled wording as the draft, "The file for <input id> couldn't be read. Check that it opens, then send it again.", written by the hook, which is given the input's id (D9, D18; Task 5's test). The sentences for the converter not set up, the converter not answering, a text-layer word in no region and a scan on `ocr: false` stay the builder's. R1069: nothing changed; a PDF the text layer cannot open, `busy` and `timed-out` already take 31's sentences (D1, D18; Task 5's Interfaces) |
