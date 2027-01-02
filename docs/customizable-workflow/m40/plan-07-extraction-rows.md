# specVersion 32 extraction rows and the start of storage 13 Implementation Plan (Milestone 40, area 05, first pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-25 in planning. It is not approved.** A first draft of the whole of area 05 was read by an independent reviewer; its thirteen findings are applied, and the owner's rulings R403 to R423 are in place of the draft's open points. Area 05 is two pull requests, each with its own plan (R403). This is the first. The section *Revisions* at the end lists what changed.

## Context

Area 03 gave 32 file inputs and `source.extract`. Area 04 gave it the converter, in two pull requests. Neither changed the record: a 32 job is still written as storage 12, with one new origin value, `file` (`design-rulings.md`, R362), and the converter's counts are worked out and thrown away, apart from `Converter`, `PageCount` and the OCR member (R374, R400).

This plan is where the record starts to change.

- **A 32 job is written as storage 13** (R27, R362).
- **Each extraction gets its own row,** in a new section `extractions`, with every count the converter worked out (R181, R205, R292, R306, R399).
- **The input's entry is trimmed,** and the record's shape is built for the three new origins `email_body`, `default` and `form_response` (R405, R406). This plan builds the shape and tests it by feeding origins in. The second pull request (`plan-08-entry-and-doors.md`) supplies the values and changes no record shape.
- **The eight file limits are written in the header** (R206).
- **A rerun of a job that has a file runs** while its files are held, and is refused with a sentence when they are gone (R368, R410, R415).
- **The shared OCR result gains confidences for each page** (R414), so the plain-text OCR route can fill its row.

Not here: `entry.default`, the email door, forms and Create (the second pull request); the locale (area 06); transcripts, the spreadsheet door and images (a plan after area 05, R361, R372); the rest of storage 13 (areas 15, 16 and 17).

The build is run by factoryctl into `m40-build`, as area 05 on branch `m40-area-05`. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a 32 job's record is storage 13 and says how each file was read, with every count; its header holds the file limits that were enforced; its shape is ready for the three new origins; and a rerun of a job with a file runs on its own copy of the files, or is refused with a sentence that says why.

**Architecture:**
- The extraction row is built in the format library (`V32/Run/ExtractionRows`) from an `ExtractionFacts` value the Api fills. The library holds no reader and no new package reference.
- The storage number, the header and the input entries are written in **shared** code, `src/Consultologist.Api/Jobs/ConsultGenerationState.cs`. Each gets an arm for a job of spec version 32, and a 31 header is pinned byte for byte.
- A door's origins reach the header by a server-side member on `ConsultGenerationJobOrigin`, never by a member of the request.
- The rows are written by the V32 starter before the orchestration is scheduled. The V32 record document gains the section `extractions`.
- New pieces are written and tested first, not called; then the switch to storage 13 is one task (R331, R332).

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright. `Azure.AI.DocumentIntelligence` 1.0.0, as today, for R414. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/08-record-and-patient-data.md` §§ 1.2, 3, 4, 7.4, 7.5, 10.1 and 11; `02-formats-and-inputs.md` § 2.8; `package-questions.md`, P26, P36 and P37; `design-rulings.md`, R27, R96, R162, R168, R180, R181, R183, R203, R205, R206, R212, R216, R292, R306, R331, R332, R362, R368, R374, R381, R397, R399, R400, R403, R405 to R410, R414 to R416, R1012, R1014 and R1017.

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes; `tests/V31FrozenTests.cs` holds it. No file under `external/…/v31/` changes.
- **Shared code keeps 31's behaviour, with ruled exceptions.** `Jobs/`, `Models/` and `Documents/` are used by 5 to 31. A change there is an arm chosen by the job's spec version, and a test pins what a job below 32 gets, byte for byte where it is a stored or served document. The ruled exceptions are R378 and R401 (built by area 04) and **R414** (built here): the shared OCR result gains an optional list of confidences for each page, filled for every version. The text and the mean a caller gets today are pinned as unchanged. The shared files this plan edits, each in its task's Files: `Documents/ExtractionSteps.cs` (Task 2); `Documents/IDocumentOcr.cs` and `AzureDocumentIntelligenceOcr.cs` (Task 3); `Jobs/ConsultGenerationState.cs`, `Jobs/ConsultGenerationJobStarter.cs`, `Models/ConsultGenerationRequest.cs`, `Documents/DocumentExtraction.cs` and the Web's `RecordCheck31.cs` (Task 4); `Jobs/ConsultGenerationTransport.cs` (Task 5).
- **The starter's seam is cited, not built here.** The loop over inputs and files is the shared `ConsultGenerationJobStarter.ExtractInputFilesAsync`; `plan-04-file-inputs.md` says how the V32 starter reaches it (D19) and defines `FileIntake.KindOf` (D22). This plan adds members to what that loop hands back (Task 4) and redefines neither.
- **32 stays a preview**, admitted only through `WorkflowPackages__PreviewSpecVersions`.
- **One storage version, changing in place** (P37; R27). A 32 job is storage 13 from this plan on. Areas 15, 16 and 17 change 13 again. A dev record written by an earlier area is not promised to open after a later one; dev records are deleted (P37). No member says which area's shape a 13 record has.
- **No placeholder for a struct a later plan fills** (R168). A member this plan does not build is not written as an empty stand-in; the tables below say which.
- **Nothing of a document's text, and no file's name, is in a log, telemetry, Durable history, an exception's message, the record or an answer to an email** (R96; part 08 § 8). No member of an extraction row holds free text: each is a count, a number, a closed word, a name and version of software, or a hash.
- **Tests call no live service and send no email.** The OCR client and the converter's layout client are substitutes.
- **Fictional inputs only.** No secret in the repository. Commits are signed by the build user's key; nothing is merged, tagged, released or deployed by the session.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.

## What is built, and what is not

File and line are 31's or shared code; the V32 copy of a V31 file is the one changed.

### The record

| Thing | Before this plan | After | Ruling |
|---|---|---|---|
| Storage version of a 32 job | 12, stamped in shared code (`Jobs/ConsultGenerationState.cs:46,353`: `PackageSpecVersion >= 31 ? 12`) | 13 for a job of spec version 32; 12 for 31, unchanged | R27, R362 |
| The shared list of storage versions | ends at 12 (`ConsultGenerationState.cs:2190`) | gains 13 (D1) | R27, R422 |
| The record document's sections | two arrays and two objects, four in all (`V31/Run/RecordDocument.cs:107-128`); an unknown section is refused (`:64-66`) | a fifth, `extractions`, an **array**, ordered by the input's place in the header and then by element number as a number | R181; finding 4 |
| An extraction row's key | none | `extraction.<input id>`, with `:<n>` for an element of a list input | R181 |
| Which inputs get a row | none | each element whose text was read from a file under `source.extract`. Typed text, an earlier run's deliverable and a file read as `.value` get none | part 08 § 4 |
| An input's entry | written by `RecordInputs`, `OriginOf` and `DocumentMembers` (`ConsultGenerationState.cs:2717-2790`); the origin holds `kind`, `extractor`, `pageCount`, `converter`, `parser`, `ocr`, `fileSha256`, `textSha256` | the table *The input's entry* below | R181 |
| Origin values | `typed`, `document`, `previous-run`, `transcript`, `file` | the header can also write `email_body`, `default` and `form_response`. No door supplies them until the second pull request. `previous-run` keeps its spelling until area 15 | R180, R405, R406, R312 |
| The header's `limits` | 31's ten; the header takes any integer member (`ConsultGenerationState.cs:379`) | adds `fileBytes` (10 MB), `jobFileBytes` (20 MB), `inputFiles` (256), `filePages` (100), `fileCharacters` (256 KiB), `ocrPages` (the setting, 100 by default), `archiveBytes` (100 MB), `archiveEntries` (512) | R183, R206 |
| The shared OCR result | one mean confidence for the file; the lowest word is only logged (`Documents/IDocumentOcr.cs:53-54`; `AzureDocumentIntelligenceOcr.cs:160-190`) | also an optional list, one entry for each page, with the mean and the lowest; for every spec version | R414 |
| A rerun of a job with a file | refused (area 03, R368) | runs on its own copy of the files; refused with a sentence when a file is gone | R410, R415 |
| Extracted text | held with the job's inputs, dropped after seven days | the same; the row holds `textHash` for life | part 08 §§ 4, 7.5 |
| History | shows an input's `origin` and `hash` (`Web/Shared/History31/Inputs31.razor:21-22`) | the same two, for a 13 record. The extraction row is in the downloaded record and shown from Milestone 41 | R25 |
| The Web's record check | its sentence says "storage 12" (`Web/Services/Provenance/V31/RecordCheck31.cs:33`) | the sentence names the record's own storage number | finding 10 |

### An extraction row, member by member

Every member is always written. "Kept" is how long the record holds it.

| Member | Type | Null rule | What fills it | Kept | Ruling |
|---|---|---|---|---|---|
| `key` | string | never | `ExtractionRows.KeyOf` | for life | R181 |
| `producer` | string | never | `"extracted"` | for life | R181 |
| `method` | `"engine"` or `"service"` | never | the route (table under Task 2) | for life | R181 |
| `converter` | `{ name, version }` | `null` on a plain-text route | area 04's `ConverterIdentity`; its whole-number version written in decimal as a string | for life | R181, R375 |
| `parser` | `{ name, version }` | `null` where no parser read the file, an image file on the Markdown route among them (R1031) | Open XML, PdfPig, or the parser 31 names | for life | R181, R1031 |
| `service` | `{ name, version }` | `null` where no service was called | `Azure AI Content Understanding` (the constant `ContentUnderstandingLayout.Service`, R1031) with `prebuilt-layout/2025-11-01`; Document Intelligence with its model and dated version; or, for an audio file, the name `speech` with the client library's version (R1017) | for life | R181, R400, R1017, R1031 |
| `bestEffort` | boolean | never | `true` exactly where a service's result was converted to Markdown | for life | part 08 § 4 |
| `pages` | array of `{ read, meanConfidence, minConfidence }` | `[]` for a file with no pages (Word, text, HTML) | `read` is `text_layer` or `ocr`; the two confidences are numbers on an `ocr` page that has words, and `null` on an `ocr` page with no word (D10) and on a `text_layer` page. A `text_layer` page may hold regions the service read (`plan-06-converter-service.md`, R1014); it stays `text_layer` and no member counts them | for life | R205, R381, R414, R1014 |
| `dropped` | `{ headers, footers, pageNumbers, pageBreaks, trackedDeletions, comments, symbols }`, seven whole numbers | never; a count is 0 where it does not apply | the converter's counts | for life | R181, R292, R399 |
| `figures`, `formulas`, `trackedInsertions` | whole numbers | never; 0 where it does not apply | the converter's counts | for life | R181, R292 |
| `textLayerDiffers` | whole number | `null` where no text layer was compared with a service's reading | area 04's count | for life | R306 |
| `gateMinPercent` | number, 0 to 100 | `null` where the gate is off, where the engine's own code read the file, or where no page was read by OCR (R381: no gate on a text layer) | the account's minimum mean confidence in force for the job, as the whole percent the setting holds. The code holds the minimum as a fraction (`OcrConfidenceSettings.EffectiveMinConfidence`, `percent / 100.0`); the row writes that fraction times 100 **rounded to the nearest whole number**, never the bare product (57 gives 56.99999999999999) | for life | R181, R381, R397 |
| `reproducible` | boolean | never | `true` | for life | R181 |
| `textHash` | string, `sha256:…` | never | the SHA-256 of the extracted text in the stored form; where the input's value is the text, it equals what `effectiveInputHash` 8 takes for that element (for a `document` input with an `extract` the hash takes the file's value and not its `.content`; `plan-04-file-inputs.md`, the row *`effectiveInputHash` 8*) | for life | R205; `plan-03-line-endings.md`, D1 |

### The input's entry at storage 13

The table is the whole entry: the 32 arm writes these members and no other.

| Member | Type | Null rule | Kept | Ruling |
|---|---|---|---|---|
| `id` | string | never; as at 31 | for life | part 08 § 3 |
| `origin` | one of `typed`, `document`, `previous-run`, `transcript`, `file`, `email_body`, `default`, `form_response` | never | for life | R180, R362, R405, R406 |
| `hash` | string | as at 31 | for life | part 08 § 3 |
| `fileSha256` | string | `null` where no file was given; on an input of several elements it is on each element and not on the entry | for life | R181; D7 |
| `elements` | array, one object for each element in order, each `{ origin, fileSha256 }` | written only for an input of several elements, as at 31 (`ConsultGenerationState.cs`, `RecordInputs`) | for life | R181; part 08 § 3 |
| `jobId`, `resultId`, `modelDerived` | two strings and `true` | written only on an entry, or an element, that an earlier run's deliverable filled, as at 31 (`DocumentMembers`), until area 15 | for life | R312 |
| `sourceFormId`, `sourceResponseId` | strings | written only where `origin` is `form_response`; each `null` where the form gave none (a questionnaire sent as a file) | for life | P36; R405, R416; D8 |
| `kind`, `extractor`, `converter`, `parser`, `ocr`, `pageCount`, `textSha256` | | **not written** by a 32 job: the last five are on the extraction row | | R181, R374, R400 |
| `equalsDefault`, `leaves` | | not here: an input's `equalsDefault` and `leaves` are area 15's (R407) | | R407 |

### Not here

| Thing | Where | Ruling |
|---|---|---|
| `equalsDefault` and an input's `leaves` | area 15 | R407 |
| `imagePixels` in the header | the plan for images | R408 |
| `jobAgentCalls` renamed `jobCalls` | area 08 | R409 |
| `title`, `dependsOn`, `loops`, snake_case values on rows, `previous_run`, `rerunOfJobId` | area 15 | R173, R174, R195, R312 |
| `events`, release, copy | area 16 | part 08 § 9 |
| Delivery rows | area 17 | |
| A file's second hash | the plan for images; only an image has one | R371 |

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The storage number is stamped in shared code. `ConsultGenerationState.cs:46` and `:353` gain an arm: spec version 32 or more gives 13; 31 gives 12 as today. The shared list at `:2190` gains 13. Nothing in `src/` reads that list (searched 2027-01-02). Two tests do, and Task 4 changes both: `ProvenanceVersionSetTests.TheRecordStorageVersions_AreThePublishedOnes` asserts the list equals the contract's main ladder and that the ladder's highest is 12; `tests/V31Engine/V31JobStartTests.cs` asserts the list's last entry is 12. `V31/RecordSealer.cs:71` is a floor (`>= 12`) and its V32 copy is not changed. Every shared reader already tests `>= 12` (`Jobs/ConsultGenerationTransport.cs:700-701`; `Web/Pages/History.razor:2019`; `Web/Pages/Consults.razor:2027`; `Web/Shared/PreviousRunPicker.razor:202`). | R27, R362; finding 1 |
| D2 | `provenance-versions.json`'s `preview` block gains storage 13, and `provenance-record.md` gains "§ 7. Storage 13 (specVersion 32, preview)", begun here with the parts this plan changes and extended by areas 15, 16 and 17. The check script changed is the scaffold's `scripts/check-v32.py`; `check-v31.py` is as R358 left it. | R27, R203, R216; finding 13 |
| D3 | The extraction row is a JSON object built by `ExtractionRows.Build` in the format library from an `ExtractionFacts` value the Api fills. | area 04's finding 2 |
| D4 | The section `extractions` is an array. Its order is the input's place in the header's `inputs`, then the element's number compared as a number, so `:2` comes before `:10`. The stored row's section name is `extractions`, and the V32 `RecordDocument.Assemble` accepts it. | R181 ("run order"); finding 4 |
| D5 | The rows are written by the V32 starter, once, before the orchestration is scheduled, with the same insert-if-absent store as every row. A job refused at its start writes none. | part 08 §§ 1.1, 4 |
| D6 | The header and the input entries are written by `ToRecordHeader` (`ConsultGenerationState.cs:2661`), `RecordInputs`, `OriginOf` and `DocumentMembers` (`:2717-2790`). Each gains an arm for spec version 32 that writes the table *The input's entry* above. The limits are passed by the V32 starter from the same `FileLimits` and settings the checks use (area 03, D11), so a number in the header is the number that was enforced. | R181, R206; finding 1 |
| D7 | The file's hash stays on the input's entry under 31's member name, `fileSha256`. | R181 |
| D8 | A form's two ids are written as `sourceFormId` and `sourceResponseId`, the names 31's origin already has in code (`Models/ConsultGenerationRequest.cs:176-177`), in the record's camel case. | P36; R405; R419 |
| D9 | A door's origins reach the header by a server-side member, `ConsultGenerationJobOrigin.InputOrigins`: a map from input id to `InputOriginFact(string Origin, string? SourceFormId, string? SourceResponseId)`. It is never read from a request. Where it has no entry for an input, `OriginOf` answers as today. `InheritedInputOrigins` (`Jobs/ConsultGenerationJobStarter.cs:42-44`) stays for previous-run origins. `ConsultGenerationJobOrigin` is in `Jobs/ConsultGenerationJobStarter.cs` (`:28-44`), so `InputOrigins` is added there, last; `InputOriginFact` is in `Models/ConsultGenerationRequest.cs`. Area 06d appends one member to it, `UploadedSha256s`, and writes `uploadedSha256` beside an image element's `fileSha256` (`plan-12-images.md`); nothing here waits for it. | finding 7 |
| D10 | **R414.** `IDocumentOcr`'s result gains `Pages`, an optional list of `OcrPage(int Number, double? MeanConfidence, double? MinConfidence)`; the two are `null` for a page with no words, which has no mean. `AzureDocumentIntelligenceOcr` fills it from the words it already reads to work out the mean (`:160-190`), for every version. The text, the mean and the gate a caller gets are unchanged. The list reaches the V32 starter as `OcrModelVersion` reached the 31 starter: `DocumentExtractionResult.OcrPages` (`Documents/DocumentExtraction.cs`) and `InputFileExtraction.OcrPages`, by the file's hash as `OcrModelVersions` is (`Jobs/ConsultGenerationJobStarter.cs`), each appended last and `null` by default (Task 4). | R414 |
| D11 | **A rerun of a job that has a file (R415).** "A rerun" in D11 to D14 is a rerun through the Rerun door, `POST ConsultGenerationJobs/{jobId}/Rerun`; a start that names an earlier job and gives its inputs again is not one, and `plan-32` tells the two apart (`origin.RerunInputsGiven`). The V32 starter, on a rerun: for each input whose value is a file value, copies the blob `{appUserId}/{sourceJobId}/files/{sha256}` to the new job's key (area 03, D8), reads the copy back and checks its SHA-256 against the value's `sha256`. The input is then started through area 03's file route and recorded `file`. An input of the `document` format with an `extract` is read again from the copy and gets a new extraction row. | R415 |
| D12 | A text input with an `extract` holds no bytes (`plan-04-file-inputs.md`, *What is built, and what is not*, the row *A document sent to a text input*). On a rerun its held text is replayed as typed text, recorded `typed`, with no extraction row, as R212 has it. | R212, R415 |
| D13 | Where a copy cannot be made, or its hash differs: every file already copied for the new job is deleted in the same request, nothing is started, and the rerun is refused with a sentence that says the files were deleted and the job must be started again. The check is the blob itself. The shared refusal tests only `InputsDroppedAtUtc` (`ConsultGenerationTransport.cs:718-727`), and a file is also deleted on the text drop (area 03, D9), so a flag alone is not enough. | R410, R415; finding 3 |
| D14 | The rerun door sends held values as typed inputs (`ConsultGenerationTransport.cs:827-832`), and area 03 refuses a typed object on a file input. The V32 rerun path takes a file input's value from the source's held inputs on the server and never from the request. A rerun of a rerun copies from the rerun's own files. | R415; finding 3 |
| D15 | `NameVersion` is `record NameVersion(string Name, string Version)`. `ExtractionDropped` is `record ExtractionDropped(int Headers, int Footers, int PageNumbers, int PageBreaks, int TrackedDeletions, int Comments, int Symbols)`. Both are defined in `ExtractionFacts.cs`. | finding 13 |
| D16 | New sentences are drafts until slice 6's review, each listed in the pull request. | K44; plan |
| D17 | The switch to storage 13 is one task (Task 4). | R331, R332 |

## Owner actions (not tasks)

1. Approve the plan once it is on `main`: `sudo factoryctl add area m40 05`, then `sudo factoryctl add plan m40 05 <this file's path>`.
2. Create area 05's issue (`M40 build, area 05: the extraction rows and storage 13`, label `m40-area`).
3. The second pull request of area 05 is area `05b` (R1012), with its own `add area`, `add plan` and issue; they are in `plan-08-entry-and-doors.md`. `add plan` on `05` for that plan would replace this plan's pin.
4. After the merge: deploy dev; delete the dev 32 records written before it (P37); publish the raised fixtures again; start one job with a fictional PDF by the API and read its record.

## Review Focus

1. **A 31 job's record changed by a shared arm** → `SharedRecordTests.A31Header_IsByteEqualToTodays`, on a stored 31 header; `A31Job_IsStillStorage12` (Task 4).
2. **A count lost between the converter and the record** → `ExtractionRowsTests.EveryCountOfAConversion_IsOnTheRow`, over area 04's Word fixtures and recordings: each member of `ConversionResult` equals the row's (Task 2).
3. **A record that 31's views cannot open** → `History32E2ETests.AStorage13Record_Opens_AndShowsEachInputsOriginAndHash`, and `RecordCheck32Tests.TheRecordHash_CoversExtractions` (Task 4).
4. **Free text or a file's name on a row** → `ExtractionRowsTests.NoMember_HoldsAMarkerWord`: a conversion of a fixture whose file name, title property, caption and alt text hold a marker word gives a row without it (Task 2).
5. **A rerun running on another job's files, or on a wrong copy** → `RerunWithAFileTests.ACopyWhoseHashDiffers_IsDeleted_AndTheRerunRefused` and `TheCopy_IsTheNewJobsOwn_AndIsDeletedOnItsClock` (Task 5).

---

### Task 1: The contract for storage 13, pushed and not pinned

**Files (submodule, on its `m40-build`):**
- `external/consultologist-provenance`: `provenance-versions.json` (`preview` gains storage 13); `provenance-record.md` (§ 7 begun: the five sections with `extractions` as an array and its order; the extraction row and the input's entry, member by member, as the two tables above; the origins `email_body`, `default` and `form_response` with the two form ids; the eight limits; what areas 15 to 17 still change); `scripts/check-v32.py` (D2).

- [ ] **Step 1:** Edit; run the repository's check scripts; commit and push `m40-build`. Do not move the pin.
- [ ] **Step 2:** Full suite in this repository, unchanged. Nothing is committed here by this task.

### Task 2: The extraction row, built and not yet written

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/Run/ExtractionRows.cs`, `ExtractionFacts.cs`; `src/Consultologist.Api/V32/ExtractionFactsOf.cs`; `tests/V32Run/ExtractionRowsTests.cs`, `tests/V32Engine/ExtractionFactsOfTests.cs`
- Modify, shared: `src/Consultologist.Api/Documents/ExtractionSteps.cs` (`Split` made `internal`, so `ExtractionFactsOf` splits an extractor id as 31 does; no change of behaviour, and the file's own tests pass unchanged)

**Interfaces:**
- Consumes: area 04's `ConversionResult` and `ConverterIdentity(string Name, int Version)`; `ContentUnderstandingLayout.Service` and `ContentUnderstandingLayout.ExtractorId` (`plan-06-converter-service.md`, Task 4; R1031); the shared extractor's result for a plain-text extraction; area 03's `FileIntake` and its `FileIntake.KindOf` (`plan-04-file-inputs.md`).
- Produces:
  ```csharp
  public sealed record NameVersion(string Name, string Version);
  public sealed record ExtractionDropped(int Headers, int Footers, int PageNumbers, int PageBreaks, int TrackedDeletions, int Comments, int Symbols);
  public sealed record ExtractionPage(string Read, double? MeanConfidence, double? MinConfidence);   // Read: "text_layer" | "ocr"
  public sealed record ExtractionFacts(
      string InputId, int InputPosition, int? Element, string Method,   // "engine" | "service"
      NameVersion? Converter, NameVersion? Parser, NameVersion? Service, bool BestEffort,
      IReadOnlyList<ExtractionPage> Pages, ExtractionDropped Dropped,
      int Figures, int Formulas, int TrackedInsertions,
      int? TextLayerDiffers, double? GateMinPercent, string TextHash);
  public static class ExtractionRows
  {
      public static string KeyOf(string inputId, int? element);            // "extraction.consult_draft", "extraction.prior_notes:2"
      public static JsonObject Build(ExtractionFacts facts);
      public static IReadOnlyList<JsonObject> InOrder(IEnumerable<ExtractionFacts> facts);   // D4
  }
  ```

What fills each member, for each route:

| Route | `method` | `converter` | `parser` | `service` | `bestEffort` | `pages` | counts | `textLayerDiffers` |
|---|---|---|---|---|---|---|---|---|
| a Word file to Markdown | `engine` | `consultologist-docx` and its version | Open XML and its version | `null` | `false` | `[]` | as the reader returns them | `null` |
| a PDF, with a text layer or scanned, or an image file, to Markdown | `service` | `consultologist-layout` and its version | for a PDF, PdfPig and its version: the result's extractor id is `PdfDocumentExtractor.ExtractorId`. For an image file, `null`: the id is `ContentUnderstandingLayout.ExtractorId`, `layout/<library version>`, which names no parser (R1031) | `{ name: ContentUnderstandingLayout.Service, version: "prebuilt-layout/2025-11-01" }`; the name is `Azure AI Content Understanding` (R1031) | `true` | one for each page | as the result gives them; the three Word counts are 0 | a number where a text layer was read, else `null` |
| a PDF with a text layer to plain text | `engine` | `null` | PdfPig and its version | `null` | `false` | one for each page, `text_layer`, confidences `null` | all 0 | `null` |
| a scan or image to plain text | `service` | `null` | PdfPig for a PDF, else `null` | Document Intelligence, model and dated version | `false` | one for each page, `ocr`, with the confidences of Task 3 | all 0 | `null` |
| a Word, text or HTML file to plain text | `engine` | `null` | the parser 31 names (`Documents/ExtractionSteps.cs:13-21`) | `null` | `false` | `[]` | all 0 | `null` |
| a `.vtt` or `.srt` file on a text input, as at 31 | `engine` | `null` | the parser 31 names (`ExtractionSteps.cs:16-25`) | `null` | `false` | `[]` | all 0 | `null` |
| an audio file on a text input, as at 31 | `service` | `null` | `null` | `{ name: "speech", version }` (R1017): the version is the shared result's `ExtractorId` (`speech/<version>`, the client library's; `AzureSpeechToText.cs:34-35`) as `ExtractionSteps.Split` splits it | `false` | `[]` | all 0 | `null` |

Names, as 31 records them. A parser's name is the one `ExtractionSteps` holds for the extractor (`PdfPig`, `DocumentFormat.OpenXml`, `AngleSharp`, `text`, `vtt`, `srt`), with the version `ExtractionSteps.Split` gives; "Open XML" above is `DocumentFormat.OpenXml`. Document Intelligence is `AzureDocumentIntelligenceOcr.Service` with the version `prebuilt-read/<dated version>`, or `prebuilt-read` alone where the service gave none, as 31's `ocr.model` is written. 31's steps name nothing for a recording (`ExtractionSteps.cs`: "a recording's transcription is neither a parse nor OCR, so it records neither"), so the audio row's `service` is R1017's and nothing more. Content Understanding's recorded name is the constant `ContentUnderstandingLayout.Service`, `Azure AI Content Understanding`, which `plan-06-converter-service.md` adds to the layout client (its D16 and Task 4; R1031). `ExtractionFactsOf` reads the constant and holds no copy of the words; it does not read the name from the origin's `Ocr` member, which is empty for a PDF whose every page has a text layer. The extractor ids on this route are that plan's too (its D16): `PdfDocumentExtractor.ExtractorId` for a PDF and `ContentUnderstandingLayout.ExtractorId` for an image file. A name `ExtractionSteps` holds no parser for, `layout` among them, gives a `null` `parser`.

- [ ] **Step 1:** Tests. `KeyOf_AnElement_HasItsNumber`; `Build_WritesExactlyTheMembersOfTheTable` (the member names of *An extraction row*, as a set: none missing, none extra; from `plan-32`'s switch the row gains `rerun` as its last member, `null` on a job that is not a rerun, and `plan-32` turns this test); one test for each route's row of the table above; *Review Focus* 2 and 4; `ARow_IsReproducibleTrue_AndProducerExtracted`; `AConvertersVersion_IsWrittenAsAString`; `TextHash_IsTheHashOfTheStoredText`; `GateMinPercent_IsNull_WhenTheGateIsOff_WhenTheEngineRead_AndWhenNoPageIsOcr` (three cases; R381); `GateMinPercent_OfAMinimumOf57_IsWritten57` (in `ExtractionFactsOfTests`, from the fraction 0.57); `AnAudioFilesRow_NamesSpeech_WithTheExtractorIdsVersion` (R1017); `APdfToMarkdown_NamesPdfPig_AndTheServicesConstant`, on a text-layer PDF and on a scanned one, and `AnImageFileToMarkdown_HasNoParser_AndTheServicesConstant`, from the id `layout/<library version>`; both assert the `service` name equals `ContentUnderstandingLayout.Service` and its version `prebuilt-layout/2025-11-01` (R1031); `AnOcrPageWithNoWords_HasNullConfidences_OnTheRow` (D10); `TheWordCounts_AreZero_ForAFileThatIsNotWord` (R292); `Symbols_IsInsideDropped` (R399); `InOrder_SortsByInputPlace_ThenElementAsANumber` (elements 2 and 10 of one input; two inputs in the header's order). Run: fail.
- [ ] **Step 2:** Implement. Nothing calls `Build` yet.
- [ ] **Step 3:** Full suite. Commit and push.

### Task 3: Confidences for each page in the shared OCR result (R414)

**Files:**
- Modify: `src/Consultologist.Api/Documents/IDocumentOcr.cs` (the result gains `Pages`, D10), `AzureDocumentIntelligenceOcr.cs` (`:160-190`: fills it)
- Modify or create: the OCR client's tests beside the existing ones; `tests/V32Scaffold/SharedExtractorTests.cs` (area 04's)

- [ ] **Step 1:** Tests: `AnOcrResult_HoldsOneEntryForEachPage_WithItsMeanAndLowest`, on a stubbed two-page answer; `ThePagesMeans_WeightedByWords_GiveTheFilesMean`; `APageWithNoWords_HasNullConfidences`; `A31Caller_GetsTheSameTextMeanAndGate_AsBefore` (the three pinned against today's values); `NoLogLine_HoldsAConfidenceWord_OrText` (the marker-word test of area 04 still passes). Run: fail.
- [ ] **Step 2:** Implement. No caller reads `Pages` yet.
- [ ] **Step 3:** Full suite. Commit and push.

### Task 4: The switch to storage 13

One task, by D17. The storage number, the header's arms, the document's section, the starter, the goldens and the contract pin change together.

**Files:**
- Modify, shared: `src/Consultologist.Api/Jobs/ConsultGenerationState.cs` (`:46`, `:353`, `:2190` by D1; `ToRecordHeader` `:2661` and `RecordInputs`, `OriginOf`, `DocumentMembers` `:2717-2790` by D6); `src/Consultologist.Api/Jobs/ConsultGenerationJobStarter.cs` (`ConsultGenerationJobOrigin.InputOrigins`, D9; `InputFileExtraction.OcrPages`, filled in `ExtractInputFilesAsync` beside `OcrModelVersions`, D10); `src/Consultologist.Api/Models/ConsultGenerationRequest.cs` (`InputOriginFact`, D9); `src/Consultologist.Api/Documents/DocumentExtraction.cs` (`DocumentExtractionResult.OcrPages`, set where `OcrModelVersion` is, D10); `src/Consultologist.Web/Services/Provenance/V31/RecordCheck31.cs` (`:33`, the sentence)
- Modify, V32: `src/Consultologist.PackageFormat/V32/Run/RecordDocument.cs` (the section `extractions`, D4; `Assemble`'s list of sections, `:64-66`; the order rule in place of ordinal key order, `:86`); `src/Consultologist.Api/V32/V32JobStarter.cs` (builds `ExtractionFacts` for each extracted element, writes the rows by D5, passes the limits by D6, stops writing `Converter`, `PageCount` and `Ocr` on the origin); `RecordRoutes.cs` (the rows and the document serve the new section); `RecordRowStore.cs` if a section name is listed there
- Modify: the provenance pin; `tests/V32ContractsTests.cs`; two shared tests, by the scaffold's D14. `tests/ProvenanceVersionSetTests.cs`, `TheRecordStorageVersions_AreThePublishedOnes`: it asserts that `StorageVersions` equals the main ladder followed by `preview.recordStorageVersions`, and that the main ladder still ends at 12. `tests/V31Engine/V31JobStartTests.cs`: its last assertion, that `StorageVersions`' last entry is 12, becomes that the list holds 12 (and 13 as its last in any `tests/V32Engine` copy the scaffold made)
- Modify, tests: every `tests/V32*` golden that holds a record document or a header; `tests/Consultologist.Web.E2E.Tests/Fixtures32.cs`, `History32E2ETests.cs`; `tests/Consultologist.Web.Tests/` (the 32 render tests)
- Create: `tests/V32Engine/Storage13Tests.cs`, `tests/V32Engine/OriginShapeTests.cs`, `tests/V32Run/RecordCheck32Tests.cs`, `tests/V32Scaffold/SharedRecordTests.cs`

**Interfaces:**
- Consumes: Task 1's pushed contract; Task 2's `ExtractionRows`; Task 3's `Pages`.
- Produces, for the second pull request: `ConsultGenerationJobOrigin.InputOrigins` and `InputOriginFact(string Origin, string? SourceFormId, string? SourceResponseId)`; the origin words `email_body`, `default`, `form_response` as constants in `V32/Run/InputOrigins.cs`.

- [ ] **Step 1:** Write the failing tests.
  - `SharedRecordTests`: *Review Focus* 1; `A31Jobs_InputEntry_StillHoldsKindExtractorAndTheRest`; `TheSharedStorageList_Holds13`; `A31Start_GetsTheSameOriginsAndOcrModelVersions_WithOcrPagesBesideThem` (the two new members change nothing a 31 start reads).
  - `Storage13Tests`: `A32Job_IsStorage13`; `TheDocument_HasFiveSections_AndExtractionsIsAnArray`; `Extractions_AreOrderedByInputThenElementNumber`; `AnExtractedInput_HasOneRow_AndATypedOneHasNone`; `AListInput_HasOneRowForEachFileElement_KeyedByNumber`; `AFileReadAsValue_HasNoRow` (origin `file`); `TheInputsEntry_HoldsIdOriginHashAndFileSha256_AndNoExtractionMember` (D6, D7); `AListInputsEntry_HoldsEachElementsOriginAndFileHash`; `AnEntryAnEarlierRunFilled_KeepsJobIdResultIdAndModelDerived`; `TheHeadersLimits_HoldTheEightFileLimits_WithTheEnforcedNumbers`; `ImagePixels_IsNotWritten` (R408); `JobAgentCalls_KeepsItsName` (R409); `ARefusedStart_WritesNoRow`; `TheRowsAreWrittenOnce_OnAReplay`; `AnOcrPageOnThePlainTextRoute_HasItsConfidences` (R414).
  - `OriginShapeTests`, each feeding `InputOrigins` to the header with no door: `AnEmailBodyOrigin_IsWritten_WithNoDocumentMember`; `ADefaultOrigin_IsWritten_WithNoFileHash`; `AFormResponseOrigin_HoldsBothIds`; `AFormResponseOrigin_OfAFile_HoldsNullIds_AndTheFilesHash` (R416); `AnInputWithNoFact_IsAsBefore`; `PreviousRun_KeepsItsHyphen` (R406).
  - `RecordCheck32Tests`: `TheRecordHash_CoversExtractions` (changing one count changes `recordHash`); `ASealedRecord_ChecksOut`.
  - Shared ladders: `ARerunOfAStorage13Job_ReadsItsInputsDocument` and `TextRetention_AStorage13Job_DropsItsText`, on the shared code that tests `>= 12`.
  - Web: *Review Focus* 3; `TheRecordChecksSentence_NamesStorage13_ForA13Record_And12ForA12Record`.
- [ ] **Step 2:** Move the pin. Change the shared arms, the document and the starter; build.
- [ ] **Step 3:** Regenerate the goldens with `GOLDEN_UPDATE_V32=1` and read the diff: the storage number, the new section, the input entries, the limits and `recordHash` only.
- [ ] **Step 4:** Full suite and `.github/scripts/run-e2e.sh`. A Web view that cannot open a 13 record is a **block**. Commit and push.

### Task 5: A rerun of a job that has a file

**Files:**
- Modify: `src/Consultologist.Api/V32/V32JobStarter.cs` (the rerun path, D11 to D14); area 03's `IJobFileStore` (`CopyAsync(accountKind, appUserId, sourceJobId, targetJobId, sha256)`, and `DeleteJobAsync` as area 03 has it); `src/Consultologist.Api/Jobs/ConsultGenerationTransport.cs` only where the rerun door must hand the V32 starter the source's held file values on the server (`:690-695`, `:827-832`)
- Modify: `external/consultologist-package-format/v32/sentences.json` (area 03's refusal of a rerun goes; R410's sentence comes), pushed and pinned here
- Create: `tests/V32Engine/RerunWithAFileTests.cs`

- [ ] **Step 1:** Tests: `ARerun_WithTheSourcesFilesHeld_Starts_AndCopiesEachFile`; `AFileInput_OnARerun_IsRecordedFile` (R415); `ADocumentInputWithExtract_IsReadAgain_AndHasANewRow`; `ATextInputWithExtract_IsReplayedAsTypedText_WithNoRow` (D12, R212); *Review Focus* 5; `ARerun_WithAFileGone_IsRefused_WithItsSentence_AndWritesNothing` (D13), with `InputsDroppedAtUtc` unset and the blob absent; `APartialCopy_IsDeleted_WhenALaterFileIsGone`; `ARerunOfARerun_CopiesFromTheRerunsOwnFiles`; `AFileValue_SentAsATypedInputOnARerun_IsStillRefused` (area 03's rule, D14); `ARerun_OfAJobWithNoFile_IsAsBefore`; `A31Rerun_IsAsBefore`; `TheRefusalOfArea03_IsGone`. Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 6: The documents and the pull request

**Files:**
- Modify: `docs/customizable-workflow/engine-v32.md`; `docs/customizable-workflow/package-format-v32/index.md`; `external/consultologist-provenance/provenance-record.md` (§ 7, checked against what was built)

- [ ] **Step 1:** Write the documents: storage 13 and that it changes again in areas 15 to 17; the extraction row; that a dev record from before this area is deleted; what a rerun of a job with a file does; that the three new origins are in the record's shape and that no door supplies them until the second pull request.
- [ ] **Step 2:** Export conformance and re-pin. Full build and suite; `.github/scripts/run-e2e.sh`; each check script.
- [ ] **Step 3:** Open the pull request with the runbook's body. Under *Goldens to review*: each kind with its count, and that the changes are the storage number, the new section, input entries, limits and hashes. Under *Decisions made during build*: every sentence's wording, and each shared file changed with the test that pins 31.

---

## Not in this plan

- **`entry.default`, macro choices, `email_body`, the email door, forms and Create:** the second pull request of area 05 (`plan-08-entry-and-doors.md`).
- **The locale** (`run.locale`, step 60a): area 06.
- **Transcripts, the spreadsheet door and images** (step 34, `transcript_text`, CSV, XLSX, EXIF removal, an image's two hashes, `imagePixels`): the plan after area 05 (R361, R371, R372, R408).
- **`jobCalls`:** area 08 (R409).
- **The rest of storage 13:** names on rows, `loops`, snake_case values, `previous_run`, an input's `leaves`, `equalsDefault`, `rerunOfJobId` (area 15; R407); a node row's `leaves` (area 12, `plan-22-leaves.md`; corrected 2026-12-26, R605: R407 names an input's only); `events`, release and copy (area 16); delivery rows and the PDF (area 17).
- **History showing the extraction row:** Milestone 41 (R25).

## Verification (end to end)

1. The build, the suite and the browser suite are green on the pushed head; `V31FrozenTests` passes with its hash unchanged.
2. `Storage13Tests`, `OriginShapeTests`, `ExtractionRowsTests`, `SharedRecordTests` and `RerunWithAFileTests` pass.
3. The owner's, on dev: a job started by the API with one fictional PDF has a downloaded record of storage 13, with one extraction row holding its counts and no file name; a rerun of it runs; a rerun after its files are deleted is refused with the sentence.

## Not verified while planning (the builder reports, and stops where noted)

- That areas 00 to 04 are built as planned: the V32 file names, `ConversionResult`'s members, `IJobFileStore`, `FileIntake` and `FileLimits`, and how area 03 writes `file` through the shared `OriginOf`.
- Read 2027-01-02: the shared list at `ConsultGenerationState.cs:2190` is read by nothing in `src/`. Its readers are tests: `ProvenanceVersionSetTests` and `tests/V31Engine/V31JobStartTests.cs`, both changed in Task 4 (D1), and `DagInterpreterTests`, which asserts only that it holds 9. Any other reader that breaks on 13 is a **block**.
- Whether `RecordRowStore` or the rows route lists section names in code.
- Read 2027-01-02: 31's steps fill nothing for an audio file (`Documents/ExtractionSteps.cs`, its summary and `Of`, which returns a `speech/…` origin as it is). The audio row's `service` is R1017's.
- Ruled since (R1031): Content Understanding's recorded name is `Azure AI Content Understanding`, one constant in the layout client; a PDF it read names the PDF extractor's id and an image file the `layout/<library version>` id. If the built code lacks `ContentUnderstandingLayout.Service` or `ContentUnderstandingLayout.ExtractorId` under those names, that is a **block**: this plan writes no copy of either.
- A job in flight across the deploy: a job stamped 12 before the deploy keeps 12 (`ConsultGenerationState.cs:353`); whether its rows are then written in the 13 shape was not read. The builder states which, and a mixed record is a **block**.
- Whether the rerun door can hand the starter the source's file values on the server without a change to the request (D14).
- The count of goldens that hold a header.
- Parts 03, 04, 06 and 07 of the design were searched, not read in full.

## Revisions (2026-12-25, after the independent review)

| What | Change |
|---|---|
| The open points N1, N4 to N8 and N10 | ruled: R403, R406 to R410, R412 |
| Two pull requests | this plan is the record; the package and the doors are `plan-08-entry-and-doors.md` (R403) |
| Where the storage number and the header are written | shared `ConsultGenerationState.cs`, with arms for 32 and a 31 header pinned byte for byte (finding 1) |
| The plain-text OCR route's pages | the shared OCR result gains confidences for each page (R414) |
| Reruns | a file is copied, its hash checked, and recorded `file`; a `document` input is read again; a text input replays as typed text; a failed copy is deleted and the rerun refused (R410, R415) |
| The `extractions` section | an array with a stated order and a named section (finding 4) |
| The cut | this plan builds the record's shape for all three new origins and the carrier for them; the second only supplies values (finding 5) |
| `form_response` | built here in the record, with `sourceFormId` and `sourceResponseId`; a questionnaire file has null ids (R405, R416) |
| The History test | asserts `origin` and `hash`, which the view shows (finding 10) |
| The Web's record check | its sentence names the record's own storage number |
| Types and scripts | `NameVersion` and `ExtractionDropped` defined; the converter's version written as a string; `check-v32.py`; rows for `.vtt`, `.srt` and audio files; `gateMinPercent`'s third `null` case cites R381 (finding 13) |

## Revisions (2026-12-27, cross-plan pass after the third read)

| Source | Change |
|---|---|
| Area 15's third read, findings 5 and 13 | D11 to D14 are said to be the Rerun door's path alone; the member test is noted as turned by `plan-32`, which adds `rerun` last |

## Revisions (2026-12-28, after the fourth independent read, across the plans)

| Source | Change |
|---|---|
| The across-plans read, finding 6 | `plan-04` is cited by section and row, not by line |
| The fifth read, 2027-01-02 | Finding 1: the storage list's readers are two tests, both changed in Task 4. Finding 2: `InputOrigins` is in `Jobs/ConsultGenerationJobStarter.cs`. Finding 3: `OcrPages` on `DocumentExtractionResult` and `InputFileExtraction`. Finding 4: the entry's `id`, `elements`, `jobId`, `resultId` and `modelDerived`, with two tests. Finding 5 and `report-09-12`, 10.6: the audio row's `service` is `speech` and the library's version (R1017); the parser and service names written out. Finding 6: `gateMinPercent` is the whole percent. Finding 7: a page with no words has `null` confidences. Finding 8: `textHash` and `effectiveInputHash` 8. The second pull request is area `05b` (R1012). A `text_layer` page may hold regions the service read (R1014). The starter's seam cited from plan 04 (the opening finding) |
| The rulings after the fifth read, 2027-01-02 | R1031: the `service` row, the route table and the names paragraph use plan 06's words: the name is the constant `ContentUnderstandingLayout.Service`, a PDF's `parser` is PdfPig whether or not it has a text layer, and an image file's is `null` from the `layout/<library version>` id; two tests in Task 2; the open line on the name is removed |
