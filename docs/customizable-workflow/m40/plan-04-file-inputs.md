# specVersion 32 file inputs, `mediaTypes` and narrowing Implementation Plan (Milestone 40, area 03)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-25 in planning. It is not approved.** A first draft was read by an independent reviewer; its twenty findings are applied, and the owner's rulings R359 to R373 are in place of the draft's open points. The section *Revisions* at the end lists what changed.

## Context

Slice 1 of specVersion 32 is "files and the converter" (`triage.md`; parent #1605). The working order splits it into areas (`milestone-size.md`; `design-rulings.md`, R258, R359 to R361):

| Area | Plan | State |
|---|---|---|
| 03 | File inputs, `mediaTypes`, and the narrowing of a named format | **this plan** |
| 04 | The converter and its outside services | not written |
| 05 | The doors for a file (Create, email, forms), the extraction rows, storage 13, and steps 31, 32, 32a, 32b and 33d | not written |
| 06 | The locale | not written |
| after 05 | Transcripts, the spreadsheet door and images, a plan of their own | not written (R361, R372) |

**This plan is not the converter.** It builds what the converter and the doors stand on: a `format` member may narrow a named format; a file is a value; every input says whether it takes a document (`source.extract`); an agent says which files it takes. A document sent to a text input is still read by the extractor 31 uses, until area 04.

It is also the area that **deletes the comparison with 31** (R340). From here a result is proved by the suite, the goldens, each fixture's regenerated snapshot, and a read of one run on dev (`migration-round.md`, A7 and A20; R201).

The build is run by factoryctl as area 03 of build `m40`, on branch `m40-area-03`, into `m40-build`, in one pull request (R367). The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a 32 package can declare a `document` input, narrow it to some media types, and say on every input whether a document is taken; a job stores such a file under its account, gives the run its value `{ media_type, size, sha256 }`, and deletes the bytes with the job's held inputs; publish refuses a file sent to an agent that does not take it, and refuses an `image` input; and a migrated 31 package takes the documents it took before.

**Architecture:** `V32` code changes, with one reader in the Web and four additions to shared code, each for a 32 job alone (the file store beside the job-inputs store, account closure, the two retention drops, and a per-input OCR switch on the extractor). The format library gains `FormatReference` (a name, or a name with keywords) and `KeywordRegistry` (the registry file `keywords.json`), and the walkers of `FormatTypes` read a narrowed reference as a reference with its keywords applied. The source reader requires `source.extract` on every input. The V32 job starter splits a request's `InputFiles` in two: a file for a `document` input becomes a file value and its bytes go to `JobFileStore`; a file for a text input goes to the shared extractor as at 31, but only where the input has an `extract`. The new pieces are written and tested first, unwired and with the contracts unpinned; one task then switches the reader, the starter and the rewriter together (R331, R332).

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright. `Azure.Storage.Blobs` 12.26.0, already in `Directory.Packages.props`, for the file store. `DocumentFormat.OpenXml` 3.5.1, already there, through the shared DOCX extractor's own package check and no other use. No new package: Magick.NET (R371) arrives with images, in the plan after area 05.

**Spec:** `docs/customizable-workflow/m40/design-32/02-formats-and-inputs.md` §§ 1.1, 1.2, 1.4, 2.1 to 2.3, 2.5 to 2.8 and 6.2; `01-files-and-members.md` §§ 1.3, 5, 14.1, 14.3 and 17.1; `08-record-and-patient-data.md` §§ 3.2, 3.4, 7.5 and 12.4; `09-migration-and-switch.md` §§ 4.4, 4.10 and 7; `input-kinds.md`, §§ The file model, Extraction, Arrays and limits, Text formats; `design-rulings.md`, R3, R5, R6, R8, R31, R50, R62, R96, R110, R112, R151, R152, R162, R164, R168, R180, R182 to R184, R201, R203, R206, R277, R279, R340 and R359 to R372; `open-decisions-proposals.md`, E11 to E14.

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes; `tests/V31FrozenTests.cs` holds it. No file under `external/…/v31/` changes.
- **Shared code keeps 31's behaviour.** A shared file is changed only by addition, for a 32 job alone. The shared files this plan touches are named in D8, D9, D12 and D17, and each has a test that a 31 job and a 31 answer are as before.
- **32 stays a preview**, admitted only through `WorkflowPackages__PreviewSpecVersions`.
- **No placeholder for a struct a later plan fills** (R168). After this plan `source` holds `channel` and `extract`; `entry` still holds `required` alone, until area 05 builds `default` (R360).
- **Only what this plan builds is accepted.** A `$ref` with a keyword that `keywords.json` does not list is refused. An `image` input is refused (R364). `extract` on a list of documents is refused (R365).
- **The record keeps storage 12 and 31's member names** (R314, as R362 changes it). This plan adds one value, the origin `file`, in a member 31 already has. Storage 13 starts in area 05.
- **Line endings are `\r\n`** in every stored text, through `LineEndings` (area 02).
- **Fictional inputs only, and never patient data.** Every test file is made for the test.
- **No test calls a live service,** and this plan's code calls none: the file store is reached in tests through `InMemoryJobFileStore`, and OCR stays behind the existing `IDocumentOcr` substitute. Recorded response fixtures are area 04's.
- **File bytes are never logged, never in telemetry, never in Durable history and never in the held-inputs document** (`input-kinds.md`, § The file model). A log line or a sentence holds a file's size, media type and hash at most.
- Commits are signed by the build user's key; nothing is merged, tagged, released or deployed by the session.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.

## What is built, and what is not

File and line are 31's; the V32 copy of each file is the one changed, unless the row says "shared".

| Thing | At 31 (read) | After this plan | Ruling |
|---|---|---|---|
| A `format` member | a name or an inline schema; a `$ref` with a keyword beside it other than `title` and `description` is refused, and is not read as a reference (`V31/FormatDialect.cs:247`; `FormatTypes.cs:441,463-465`) | also `{ "$ref": "<name>", <keywords> }`, with keywords from the closed list, read as a reference. An inline schema is still accepted, until slice 2 (step 35) | `formats.md`, #1426; R182 |
| The closed list | none | the registry file `v32/keywords.json`, under the `package-format@` tag: entries of `format`, `keyword`, `kind`, `values`, `descriptions`. Two entries: `properties.media_type.enum` on `document` and on `image`, kind `restricting` | R151, R164, R182; part 01 § 14.1; part 08 § 12.4 |
| The three kinds | none | `distinguishing`, `restricting` and `mark` are built in the comparison code and tested with a test-only registry; only `restricting` has an entry | `input-kinds.md`, § Text formats; R164; R31 |
| Type identity | type equality and full equality (`V31/FormatTypes.cs:63-161`); `TypeHash` and the entry hashes branch on "is a reference" (`FormatTypes.cs:99-104`; `ResolveCompiler.Entries.cs:503-512`) | the same two, over the base format with its keywords applied; a narrower `restricting` type fits where the wider is expected; a `mark` is outside `typeHash` | part 02 § 1.4; R31 |
| A type string | braces for a list of values (`V31/TypeStrings.cs`) | also `document {application/pdf}` | part 02 § 1.4 |
| `lock.json` | pins the registry's formats | **unchanged**: no pin of `keywords.json`; a format's full hash covers the keywords written at its use | R277; part 08 § 12.4 |
| The catalogue's formats | `classification`, `concept_list` (`agents/v31/formats/`), with ids `urn:consultologist:format:…@…` | also `document` and `image`: closed objects of `media_type`, `size`, `sha256`, with titles | part 02 §§ 1.2 and 2.3; R8; E11; P34 |
| An agent's entry | `strictRejects`, and `deployedName` since area 01 | also `mediaTypes`, always written; `[]` on all five | R183; part 01 § 17.1 |
| An input's `source` | `channel` alone, since area 01 | `channel` and `extract`: `null`, or `{ format, ocr }`, always written | `names.md`, H11; part 01 § 5.3; R359 |
| `channel` values | `transcript`, `image`, `ambient_note`, `form`, `null` | `image` is gone (step 33c). `transcript` stays until the plan after area 05 | R5; R361 |
| A document sent to a text input | read by the shared extractor, on any text input, with one OCR setting for the request (`Jobs/ConsultGenerationJobStarter.cs:1213-1275`, `:3038-3043`, `:3097`) | read by the same extractor, only where the input has an `extract`. With `extract: null` the file is refused before any parse. With `ocr: false` the extractor is called with OCR off for that input, so the scan is never sent to the service, and a file with no text layer is refused | part 02 § 2.6; P17; R370 |
| A transcript, HTML or audio file on a text input | as the shared door has it | **unchanged**: part 02 § 2.7 is not built here | R361 |
| A file sent to a `document` input | no such input | a file value; the bytes are checked, stored under the account and the job, and deleted with the job's held inputs | part 02 § 2.3; part 08 §§ 3.4, 7.5 |
| A typed value sent to a `document` input | any value that fits the format is taken (`V31/Run/RunInputsBuilder.cs:63-78`) | refused at the start: a file value comes only from a file | part 02 § 2.3 |
| How the file arrives | `InputFiles`, bytes inline in the start request; cleared before the orchestration is scheduled (`Models/ConsultGenerationRequest.cs:132`; `ConsultGenerationJobStarter.cs:3399-3412`) | the same member. V32 stores the bytes, then clears them. The email door does not fill a file input until area 05 | R369 |
| An `image` input | no such input | refused at publish, with a sentence | R364, R372 |
| A file in a prompt | none | publish works out the file part and refuses it where the agent's `mediaTypes` lacks the type. Sending a file part is not built | part 02 § 2.3; R183, R363 |
| A file's `.value` outside a prompt | none | allowed: the object and its three members are read | E12; R366 |
| `extract` on a list of documents or images | none | refused at publish | R365 |
| A model-derived input | by channel | where `ocr` is `true`, or the extraction gives Markdown | R50, R62, R110 |
| A test's file input | none | the object `{ value, content }` | R184; part 01 § 14.3 |
| `requires.features` | the values area 01 left; the Api's list of features it serves (`Api/V31/EngineCapabilitiesFactory.cs:26`) | also `file_inputs` and `extraction`, in both | R279 |
| The origin of an input | `ConsultInputOrigin`, with `FileSha256` (`Models/ConsultGenerationRequest.cs:145`) | a file read as `.value` with no extraction: `file`, with the stored hash. A document read by the extractor, on a text input or a `document` input with `extract`: `document`, as at 31 | R180, R362 |
| `effectiveInputHash` 8 | covers each input's value (`Api/V31/V31JobStarter.cs:401-409`) | covers a file's value `{ media_type, size, sha256 }` as canonical JSON, and not its `.content`. The number does not change | R203 |
| A rerun of a job with a file | a rerun reads an input's value only (`V31/RunInputsStore.cs:37-52`) | refused with a sentence, until area 05 | R368 |
| `WorkflowPackages/Current` | `WorkflowPackageInputResponse`, shared, written with nulls (`Workflow/WorkflowPackageModels.cs:127`) | a 32 answer gains `Extract` (`Format`, `Ocr`), `null` for none. A 31 answer is byte-equal to today's | R152 |
| Create | follows `$ref` and ignores what is beside it; draws `document` as a group of three fields (`Web/Services/Workflow/V31/InputShape.cs:82-89,106-117,132`) | `document` and `image`, alone or in a list, are `Unsupported`: shown as not fillable here, and Start is blocked, even when the input is optional (`Pages/Consults.razor:5576`) | R369 |
| The comparison with 31 | kept through area 02 | deleted | R340 |

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The comparison with 31 goes in Task 1: `Stage2DifferencesTests`, `HeadingNodeTests.EveryDeliverable_IsByteEqualTo31s`, `LineEndingMap`, `LineEndingHashes`, `NameMap`, `name-map.json`, `RenamesDifferences` and `ScaffoldDifferences.cs`. Kept, as direct tests that state what they expect: the three fixtures that do not publish are refused with their sentence ids (`RefusedFixturesTests`); each of stage 2's per-entry tests of 32's own behaviour (item names, the heading node's rows, a loop row's `outputHash` with no heading); `HeadingNodeTests.TheThreeCases…`; `Raised.From31` and the rewriter's own tests. | R340; A7 |
| D2 | After Task 1 a result is proved by: the engine's suite; the goldens; each of the 22 fixtures' snapshot, regenerated by `scripts/snapshot-workflow-package-v32.cs` and read in the pull request; and one run on dev read by an agent against R201's list. | A7, A20; R153, R201 |
| D3 | A format reference is parsed once, into `FormatReference(Name, Keywords)`. `FormatSet.NameOf` returns the name of a narrowed reference too, and a new `FormatSet.ReferenceOf` returns the whole reference; its 27 call sites in 14 files are each read and listed in the pull request as "name is enough" or "moved to `ReferenceOf`". | part 02 § 1.1; plan |
| D4 | The walkers change, not only gain overloads: `FormatTypes.Walk.Type` and `Walk.Full` treat a `$ref` whose other keywords are all in the registry as a reference with those keywords applied; `Fitter` compares two references by kind, at the top and at a list's element; `TypeHash` and the entry hashes take the keywords by kind. The registry reaches them through `FormatSet`, which holds it (`FormatSet.Keywords`), set where the set is built from the type registry. | part 02 § 1.4; R31, R164 |
| D5 | The `media_type` list is the keyword path `properties.media_type.enum`. It is written exactly as `{ "$ref": "document", "properties": { "media_type": { "enum": [ … ] } } }`; any other member under `properties` beside a `$ref` is refused. The list is non-empty, has no repeats, and is a subset of the catalogue format's. The mechanism holds no keyword's name in code but this one path. | part 02 § 2.3; part 01 § 14.1; R182 |
| D6 | The rewriter gains steps 33a, 33b and 33c, after step 37a and before the derived-members step (`DerivedStep`, `plan-02-renames.md`, D8), then 59a, 59b and the `\r\n` write (`plan-03-line-endings.md`, D4) (R960). Earlier this row said "before its final write", which put them after 59b; a step placed there runs after the derived members are worked out, and later plans' steps that must come after 33a (step 36) and before the derived members could then have no place. Step 33a writes `"extract": { "format": "<name>", "ocr": true }`, where `<name>` is the input's own format name as a string (`"markdown_block"`, `"plaintext"`), and on a list, named or inline, the element's format name as a string; never a `$ref` object. Slice 2's step 36 later rewrites the name. Step 33b writes `"extract": null` on every other input. Step 33c turns `channel: image` into `channel: null` with `ocr: true`. On the fixtures: 33a changes 40 inputs, 33b 37, 33c none (counted). | part 09 § 4.4; R112; R359 |
| D7 | An input with `channel: transcript` is left with `"extract": null` and a hand-edit notice, until the plan after area 05. No fixture has one. | R361 |
| D8 | A file's bytes are one blob, `{appUserId}/{jobId}/files/{sha256}`, in the job-inputs container of the account's kind (`Jobs/JobOutputsBlobStore.cs:278,301-303,363`). Account closure, which deletes by the prefix `{appUserId}/` (`Auth/AccountClosure.cs:147-149`), then deletes them; the plan adds a test and no closure code unless the test fails. | part 08 §§ 3.4, 7.5; plan |
| D9 | File bytes go on the inputs' clock. The shared job entity's `DropInputs` and `DropText` (`Jobs/ConsultGenerationState.cs:1126,1150,1190-1206`), for a job whose `PackageSpecVersion` is 32 or more, also call `IJobFileStore.DeleteJobAsync`; whichever runs first deletes, and the second finds nothing. 31's text drop (`V31/RecordBlobStore.cs:112,152`) is not changed. | part 08 § 7.5; R162 |
| D10 | A start that is refused after a file was stored deletes the job's files in the same request (R162). `JobFileSweep`, a timer function on the literal schedule `0 30 4 * * *`, deletes file blobs older than 24 hours whose job has no job entity. A parked or scheduled job has an entity, so its bytes stay. | R162; plan |
| D11 | Limits. `FileLimits(MaxFileBytes: 10 MB, MaxJobBytes: 20 MB, MaxFilesPerInput: 256)`. The door already refuses a request over 10 MB a file and 20 MB in all (`Jobs/ConsultGenerationTransport.cs:1606-1620`). `FileIntake.Take` checks one file; `FileIntake.TakeAll`, which sees the whole request, checks the job's total and each input's count. Pages are not counted for a file that is not read. The limits are not written into the job's header until area 05. | R183, R206, R362 |
| D12 | A file's kind is taken from its bytes, never from the `ContentType` a caller sends. A PDF by its header. A DOCX by opening the package inside the shared extractor's expansion bounds and finding the main document part (`Documents/DocxDocumentExtractor.cs:46-58,81`); that check is made reachable as `internal static`, with no change of behaviour. An XLSX, a DOCM, a plain zip and a zip that expands past the bounds are refused. | part 02 §§ 2.1, 2.7; P18 |
| D13 | The shared extractor gains one optional argument, OCR off for one input (R370): `DocumentExtraction` takes a set of input ids for which `IDocumentOcr` is not called. A request that passes none behaves as today. | R370 |
| D14 | `resolve.json` writes a narrowed reference on an input as the reference written, with the base format expanded beside it as 31 expands a named format; `propertyOrder` is written from the base format's `properties`, not from the narrowing's. `resolve.schema.json` allows it. | `CompiledFormats.cs:240-241`; R373 |
| D15 | `requires.features` lists `file_inputs` when an input's format, or its element's, is `document`, and `extraction` when any input has an `extract`. `EngineCapabilitiesFactory` serves both. | R279; plan |
| D16 | New refusal sentences and notices are drafts until slice 6's review, each listed in the pull request: an unlisted keyword; a media type outside the catalogue's; an `image` input; `extract` on a list of files; a `.content` read with `extract: null`; a file part the agent does not take; a typed value on a file input; a file of the wrong kind; a document on an input with `extract: null`; a scan on `ocr: false`; a rerun of a job with a file. | `names.md`, ruling 19; R339 |
| D17 | `WorkflowPackageInputResponse` gains `Extract`. Since the worker writes every member, nulls included, the 31 description is written through a converter that leaves the member out, and `A31Description_IsByteEqualToTodays` pins it on a stored fixture answer. A 32 answer's `Format` is the compound document as today, whose root is the narrowed reference, with the base under `$defs`. | R152; AGENTS.md, "JSON response casing" |
| D18 | The switch is one task (Task 6): `extract` becomes required on every input, so the reader, the rewriter and every test package change together. | R331, R332 |

## Owner actions (not tasks)

1. Approve the plan once it is on `main`: `sudo factoryctl add area m40 03`, then `sudo factoryctl add plan m40 03 <this file's path>`.
2. Create area 03's issue (`M40 build, area 03: file inputs, mediaTypes and narrowing`, label `m40-area`).
3. After the merge: deploy dev, publish the raised fixtures again, start one job with a fictional PDF on a `document` input through the API, and read its record.

## Review Focus

1. **File bytes outliving their job, their account or a refused start** → `JobFileStoreTests.ARefusedStart_LeavesNoBlob`, `TheSweep_DeletesBytesWithNoJobEntity_AndKeepsAParkedJobs`; `FileRetentionTests.DropInputs_DeletesAFilesBytes_BeforeTheOutputsClock` (with `inputDays < outputDays`) and `DropText_DeletesThem_IfStillThere`; `AccountClosure_DeletesFileBytes` (Tasks 4 and 6).
2. **Bytes where they must not be** → `FileStartTests.TheDurableInput_And_TheHeldInputsDocument_HoldNoBytes`, which searches both serialised documents for a marker string inside the test file; `FileIntakeTests.ARefusalSentence_HoldsOnlyKindSizeAndInputTitle`; `NoLogLine_HoldsTheMarker`, on a captured logger (Tasks 4 and 6).
3. **A scan sent to OCR against the input's word** → `FileStartTests.OcrFalse_TheOcrSubstitute_ReceivesNoCall` and `ExtractNull_NoExtractorIsCalled` (Task 6).
4. **A narrowing that widens, or a value that is no file** → `NarrowingTests.AMediaTypeOutsideTheCatalogues_IsRefused`, `AnUnlistedKeywordBesideARef_IsRefused`, `ANarrowerType_FitsTheWider_AndNotTheReverse`, each also on a list's element and a function's parameter; `FileStartTests.ATypedObject_OnAFileInput_IsRefused` (Tasks 3 and 6).
5. **A 31 job or answer changed by a shared edit, or a migrated package taking fewer documents** → `V31FrozenTests`; `SharedDoorsTests.A31Job_ItsInputFiles_AreReadAsBefore`, `A31Job_WritesNoFileBlob`, `A31Job_ItsOcr_IsCalledAsBefore`; D17's test; `StartTests.AMigratedPackage_TakesAPdf_ADocx_AndAScan_AsAt31` over the 22 fixtures (Tasks 4 and 6).

---

### Task 1: The comparison with 31 is deleted

**Files:**
- Delete: `tests/V32Renames/Stage2DifferencesTests.cs`, `LineEndingMap.cs`, `LineEndingHashes.cs`, `NameMap.cs`, `name-map.json`, `RenamesDifferences.cs`; `tests/V32Scaffold/ScaffoldDifferences.cs`; in `HeadingNodeTests.cs`, `EveryDeliverable_IsByteEqualTo31s`
- Create: `tests/V32Scaffold/RefusedFixturesTests.cs`; `tests/V32Run/Stage2BehaviourTests.cs`
- Modify: `tests/V32Renames/HeadingNodeTests.cs` (`TheThreeCases…` states the headings it expects); `docs/customizable-workflow/package-format-v32/index.md` (the comparison ended here; D2)

- [ ] **Step 1:** Write the kept tests first (D1). `RefusedFixturesTests.EachOfTheThree_IsRefused_WithItsSentenceIds`: `example-macros`, `example-macros-warnings`, `example-nested-note`, each with the ids its 32 publish gives today, written out. `Stage2BehaviourTests`: `ALoopNamedFromData_HasItsTitleAndPosition`, `AHeadingNode_HasOneRenderedRow`, `AForRowsOutputHash_IsOfContentWithNoHeading`, each on an inline package with the expected values written out. Run: pass, beside the old ones.
- [ ] **Step 2:** Delete the files. A test elsewhere that used `NameMap` or the lists is rewritten to state its expectation and listed in the pull request.
- [ ] **Step 3:** Full suite. `V31FrozenTests` passes. Commit and push.

### Task 2: Contracts, pushed and not pinned

**Files (submodules, on their `m40-build`):**
- `external/consultologist-package-format/v32/`: create `keywords.json` and `schemas/keywords.schema.json`; `schemas/common.schema.json` (a format reference: a name, a narrowed reference, or, until slice 2, an inline schema); `schemas/manifest.schema.json` (`source.extract`); `schemas/resolve.schema.json` (an input's `format` as a narrowed reference, D14; `source.extract` on each input); `schemas/test.schema.json` (a file input's `{ value, content }`); `constants.json` (`features` gains `file_inputs`, `extraction`; `channels` loses `image`); `sentences.json` (D16); `scripts/check-v32.py`. `schemas/lock.schema.json` is not changed (R277).
- `external/consultologist-agents/agents/v32/`: `formats/document.json`, `formats/image.json`, `formats/index.json`; `agents.json` and its schema (`mediaTypes: []` on the five)
- `external/consultologist-provenance`: `hash-definitions.md` (§ 6: where it says a file's bytes are never kept, that a 32 file input's bytes are kept with the held inputs and its hash for life; § 7.7: the keywords in `typeHash` and the full hash, by kind; definition 8 of `effectiveInputHash`: a file's value, not its `.content`); `provenance-record.md` (the origin `file`, R362); `registry-layout.md` (`keywords.json`)

**Interfaces:**
- Produces `keywords.json`:
  ```json
  { "version": "…", "keywords": [
    { "format": "document", "keyword": "properties.media_type.enum", "kind": "restricting",
      "values": ["application/pdf", "application/vnd.openxmlformats-officedocument.wordprocessingml.document"] },
    { "format": "image", "keyword": "properties.media_type.enum", "kind": "restricting",
      "values": ["image/jpeg", "image/png"] } ] }
  ```
  and `document.json`: `title` "Document"; `type` object; `additionalProperties` false; `required` all three; `media_type` an `enum` of the two values, title "Media type"; `size` an integer, title "Size in bytes"; `sha256` a string, title "SHA-256". `image.json` likewise, title "Image".

- [ ] **Step 1:** Write the files. Run each repository's check script, `check-v32.py` among them against the changed schemas. Commit and push each `m40-build`.
- [ ] **Step 2:** Do not move a pin. Run the suite to show it is unchanged. Nothing is committed in this repository.

### Task 3: The narrowing mechanism, behind a registry that is still empty

The walkers change here (D4), but `FormatSet.Keywords` is the empty registry until Task 6 pins `keywords.json`, so every `$ref` with a keyword is refused as before and no golden moves.

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/FormatReference.cs`, `KeywordRegistry.cs`, `FormatNarrowing.cs`; `tests/V32Types/NarrowingTests.cs`, `KeywordRegistryTests.cs`
- Modify: `V32/FormatTypes.cs` (`Walk.Type`, `Walk.Full`, `Fitter`, `TypeHash`), `FormatSet.cs` (`NameOf`, `ReferenceOf`, `Keywords`), `TypeStrings.cs`, `FormatSentences.cs`, `ResolveCompiler.Entries.cs` (the entry hashes), and each of `NameOf`'s call sites that D3 moves

**Interfaces:**
- Produces:
  ```csharp
  public sealed record FormatReference(string Name, JsonObject Keywords)   // Keywords is empty for a bare name
  {
      public static FormatReference? TryRead(JsonNode? format);            // null for an inline schema
      public JsonNode Write();                                             // the name, or { "$ref", …keywords }
  }
  public sealed record KeywordEntry(string Format, string Keyword, KeywordKind Kind,
      IReadOnlyList<string> Values, IReadOnlyDictionary<string, string>? Descriptions);
  public enum KeywordKind { Distinguishing, Restricting, Mark }
  public sealed class KeywordRegistry
  {
      public static readonly KeywordRegistry Empty;
      public static KeywordRegistry Read(JsonNode file);
      public KeywordEntry? Find(string format, string keyword);
  }
  internal static class FormatNarrowing
  {
      public static IEnumerable<FormatFault> Check(FormatReference reference, FormatSet formats);
      public static JsonNode Apply(FormatReference reference, FormatSet formats);   // the base schema with the keywords applied
      public static bool Fits(FormatReference value, FormatReference expected, FormatSet formats);
      public static string Braces(FormatReference reference, FormatSet formats);    // "{application/pdf}"
  }
  // on FormatSet:
  public KeywordRegistry Keywords { get; }
  public static FormatReference? ReferenceOf(JsonNode? format);
  ```

- [ ] **Step 1:** Tests, on a `FormatSet` built with a test-only registry that also holds one `distinguishing` and one `mark` entry: the three narrowing tests of *Review Focus* 4; `ABareName_HasNoKeywords`; `Read_Then_Write_GivesTheSameJson`; `TheMediaTypeList_IsWrittenInOneForm` (D5: an empty list, a repeat, and another member under `properties`, each refused); `ADistinguishingKeyword_MustMatchExactly`; `AMark_FitsBothWays`; `TypeHash_DiffersWithARestriction_AndNotWithAMark` (R31); `FullHash_CoversEveryKeyword`; `Braces_ShowTheValues_InTheOrderWritten`; `AListsElement_IsShown_AsList<document {application/pdf}>` and `AListsElement_FitsByItsKind`; `NameOf_GivesTheName_OfANarrowedReference`; `TheRegistry_RefusesAnEntryWithAnUnknownKind`; `WithTheEmptyRegistry_AKeywordBesideARef_IsRefused_AsBefore`. Run: fail.
- [ ] **Step 2:** Implement.
- [ ] **Step 3:** Full suite. Expected: no golden changes; one that does is a **block**. Commit and push.

### Task 4: File values, their store and the shared additions, not yet called by a start

**Files:**
- Create: `src/Consultologist.Api/V32/FileValue.cs`, `FileIntake.cs`, `FileLimits.cs`, `IJobFileStore.cs`, `JobFileStore.cs`, `JobFileSweep.cs`; `tests/V32Engine/FileIntakeTests.cs`, `JobFileStoreTests.cs`, `FileRetentionTests.cs`, `InMemoryJobFileStore.cs`
- Modify, shared, by addition: `src/Consultologist.Api/Jobs/ConsultGenerationState.cs` (`DropInputs`, `DropText`: D9); `Documents/DocumentExtraction.cs` (D13) and `Documents/DocxDocumentExtractor.cs` (the package check as `internal static`, D12); `ApiServices.cs` (registrations); `tests/FunctionRegistrationTests.cs` (`JobFileSweep`); `tests/V32Scaffold/SharedDoorsTests.cs`

**Interfaces:**
- Produces:
  ```csharp
  public sealed record FileValue(string MediaType, long Size, string Sha256)   // written as { media_type, size, sha256 }
  { public JsonObject Write(); }
  public sealed record FileLimits(long MaxFileBytes, long MaxJobBytes, int MaxFilesPerInput)
  { public static readonly FileLimits Default; }   // 10 MB, 20 MB, 256
  internal sealed record FileIntakeResult(FileValue? Value, string? RefusalId, string? Refusal);
  internal static class FileIntake
  {
      public static FileIntakeResult Take(byte[] bytes, FormatReference inputFormat, FormatSet formats, FileLimits limits);
      public static string? TakeAll(IReadOnlyDictionary<string, IReadOnlyList<byte[]>> filesByInput, FileLimits limits);  // a refusal, or null
  }
  public interface IJobFileStore
  {
      Task PutAsync(string? accountKind, string appUserId, string jobId, FileValue file, byte[] bytes, CancellationToken ct);
      Task<byte[]?> GetAsync(string? accountKind, string appUserId, string jobId, string sha256, CancellationToken ct);
      Task DeleteJobAsync(string? accountKind, string appUserId, string jobId, CancellationToken ct);
      Task<int> DeleteOrphansAsync(TimeSpan olderThan, Func<string, Task<bool>> jobEntityExists, CancellationToken ct);
  }
  ```
  `DocumentExtraction`'s entry gains `IReadOnlySet<string>? ocrOffInputs = null`.

- [ ] **Step 1:** Tests.
  - Intake: `APdf_GivesItsValue_WithSizeAndHash`; `ADocx_OnAPdfOnlyInput_IsRefused`; `AnXlsx_ADocm_AndAPlainZip_AreRefused`; `AZipThatExpandsPastTheBounds_IsRefused_WithoutBeingExpanded`; `ALegacyDoc_IsRefused` (part 02 § 2.1); `APlainTextFile_AHtmlFile_ATiff_AreNeverAFileValue`; `TheKind_IsFromTheBytes_NotTheContentType` (D12); `AFileOver10MB_IsRefused`; `TakeAll_AJobOver20MB_IsRefused`, `…AnInputOver256Files…` (D11); `ARefusalSentence_HoldsOnlyKindSizeAndInputTitle`.
  - Store, on the in-memory store and on the blob-name function: `TheBlobName_Is_AppUser_Job_files_Sha256`; `Put_Then_Get_GivesTheBytes`; `DeleteJob_LeavesAnotherJobsFiles`; the two store tests of *Review Focus* 1.
  - Retention: the two of *Review Focus* 1, driving the shared entity with a 32 job; `A31Job_DropInputs_CallsNoFileStore`.
  - Extractor: `OcrOffForOneInput_ThatInputsScan_IsNotSentToOcr_AndAnotherInputsIs`; `SharedDoorsTests.A31Job_ItsOcr_IsCalledAsBefore`.
  Run: fail.
- [ ] **Step 2:** Implement. `JobFileStore` uses the job-inputs containers and D8's name. `JobFileSweep` is a timer function named `JobFileSweep` on D10's literal schedule.
- [ ] **Step 3:** Full suite. Commit and push.

### Task 5: The rewriter's steps, written and not yet wired

**Files:**
- Create: `src/Consultologist.PackageFormat/Migration32/ExtractSteps.cs` (33a, 33b, 33c); `tests/V32Renames/RewriterTests.Extract.cs`

- [ ] **Step 1:** Tests, each on a small package written inline in the form area 02 leaves it: `Step33a_EveryTextInput_GetsExtract_WithOcrTrue_AndItsOwnFormatsName`; `Step33a_OnANamedList_AndAnInlineList_WritesTheElementsName_AsAString` (D6); `Step33b_ANonTextInput_GetsExtractNull` (a boolean, a date, an object, a list of objects); `Step33c_AnImageChannel_BecomesOcrTrue_AndChannelNull`; `ATranscriptChannel_GetsExtractNull_AndAHandEditNotice` (D7); `EveryInput_HasAnExtractMember_Afterwards`; `TheSteps_ReportOneLineEach_WithACount`; `OnTheFixtures_33aChanges40_33bChanges37_33cNone`. Run: fail.
- [ ] **Step 2:** Implement. Notices are draft sentences (R339).
- [ ] **Step 3:** Full suite. Commit and push.

### Task 6: The switch

One task, by D18. Its steps keep `dotnet build` passing after each; the suite is green at its end.

**Files:**
- Modify, reader and publish (PackageFormat): `V32/SourceParser.cs`, `SourceShapes.cs`, `SourceTypes.cs`, `SourceTypes.Nodes.cs`, `FormatDialect.cs` (a keyword beside a `$ref`, through `FormatNarrowing.Check`), `TypeRegistry.cs` and `SourceRegistry.cs` (read `keywords.json` into `FormatSet.Keywords`), `Publish/PublishedTypeRegistry.cs`, `FormatReads.cs`, `SourceExpressions.cs` and `ExpressionChecker.Operations.cs` (`.value` and `.content` of a file), `ScopeTree.cs`, `SourceDerived.Flags.cs` (R50, R110), `SourceSentences.cs`, `RenamedMembers.cs` (`image`, a channel value that is gone), `SentFormat.cs`, `Templates/SourceTemplates.cs`, `SourceTemplates.Macros.cs`, `SourceTemplates.Renderers.cs`, `SourceTemplates.Snippets.cs` and `SiteReads.cs` (a file part in a prompt), `Publish/PackageTestFile.cs`, `TestExpectations.cs` (R184)
- Modify, compiler and run (PackageFormat): `V32/ResolveCompiler.cs`, `ResolveCompiler.Entries.cs`, `ResolveCompiler.Requires.cs` (D15), `CompiledFormats.cs` (D14), `AgentBindings.cs` (`mediaTypes`), `Run/PlanFormats.cs`, `Run/RunInputsBuilder.cs` (a typed value on a file input), `Run/RunInputsStore.cs` (R368), `Run/RecordRows.cs` (the origin `file`). `LockCompiler.cs` is not changed (R277).
- Modify, Api: `src/Consultologist.Api/V32/V32JobStarter.cs` (the split of `InputFiles`; `FileIntake`; store, then clear; delete on a refused start; `ocrOffInputs`; refuse a document before any parse where `extract` is `null`; the rerun's refusal), `V32AgentsCatalogue.cs`, `V32PackageDescription.cs` and the shared `Workflow/WorkflowPackageModels.cs` (D17), `V32/PublishedTypeRegistry.cs`, `V32/EngineCapabilitiesFactory.cs` (D15), `Consultologist.Api.csproj` (a `<None Include>` link for `package-format\v32\keywords.json`, beside lines 80 and 81)
- Modify: `WorkflowPackageMigration31To32.cs` (D6's order, held by the test `TheStepList_Runs33aTo33c_After37a_AndBeforeTheDerivedStep` in `tests/V32Renames/RewriterTests.Extract.cs`); the three submodule pins; `tests/V32ContractsTests.cs`; every `tests/V32*` package and golden; the 22 snapshots
- Create: `tests/V32Source/ExtractTests.cs`, `FileInputTests.cs`; `tests/V32Engine/FileStartTests.cs`

**Interfaces:**
- Consumes: Tasks 2 to 5.
- Produces: on the input's source model, `Extract : (FormatReference Format, bool Ocr)?`; `WorkflowPackageInputResponse.Extract : WorkflowPackageExtractResponse(JsonNode Format, bool Ocr)?`.

- [ ] **Step 1:** Write the failing tests.
  - `ExtractTests` (publish): `Extract_IsRequired_AndMayBeNull`; `OnATextInput_ItsFormat_MustBeTheInputsOwn` (R112); `OnAList_ItNamesTheElement`; `OnADocument_ItIsPlaintextOrBlockMarkdown` (R3); `OcrMustBeFalse_WhereNoPageIsRead` (P15: a list of objects); `AListOfDocuments_IsRefusedAnExtract` (R365); `ExtractSet_AndContentNeverRead_IsANote`; `AnInputWithOcrTrue_IsModelDerived`, `…WithAMarkdownExtract…`, `APlaintextInput_WithOcrFalse_IsNot` (R50, R110); `AComputedNode_ReadingSuchAnInput_DependsOnTheModel` (R62).
  - `FileInputTests` (publish): `ADocumentInput_Publishes`; `ItsNarrowing_IsChecked`; `ContentOfAFile_WithExtractNull_IsRefused`; `ValueOfAFile_OutsideAPrompt_IsTheObject` and `…ItsMembersAreRead` (R366); `ValueOfAFile_InAPrompt_IsRefused`, one row for each of the five agents (R183, R363); `AListOfDocuments_IsAFormatFile`; `AnImageInput_IsRefused`, alone and in a list (R364); `ATestsFileInput_Is_ValueAndContent` and `Content_IsRequiredExactlyWithExtract` (R184); `Features_ListFileInputs_AndExtraction` (D15); `TheLock_IsAs31s_WithNoKeywordsPin` (R277); `Resolve_WritesTheNarrowedReference_AndFitsItsSchema` (D14); `KeywordsJson_IsShippedWithTheApi`, which reads the built output folder.
  - `FileStartTests`: `AFileOnADocumentInput_BecomesItsValue_AndItsBytesAreStoredUnderTheAccount`; `AFileOnADocumentInput_WithExtract_HasContent_AndTheOriginDocument` (R180); `TheOrigin_OfAFileReadAsValue_IsFile_WithTheStoredHash` (R362); `TheRecord_IsStorage12` (R362); `AFileOnATextInput_WithExtract_IsReadAsAt31`; `AScan_OnOcrTrue_IsRead`; the two of *Review Focus* 3, and `AScan_OnOcrFalse_IsRefused`; `ATypedObject_OnAFileInput_IsRefused`; `ARefusedStart_DeletesItsFiles` (R162); *Review Focus* 2's first; `TheInputHash_TakesTheFilesValue_AndNotItsContent` (two jobs, one file, two extracted texts, one hash); `ARerun_OfAJobWithAFile_IsRefused_WithItsSentence` (R368); `Current_Shows_Extract`, `Current_AFormatsRoot_IsTheNarrowedReference`, and D17's test; `AnEmailAttachment_DoesNotFillADocumentInput` (R369); *Review Focus* 5's tests.
- [ ] **Step 2:** Move the pins. Change the reader, publish and the compiler; build. Change the run, the starter and the Api; build.
- [ ] **Step 3:** Wire the rewriter's steps. Convert the test packages: by the rewriter where they hold a folder, by hand where a package is written inline (R328); each one converted by hand is listed. Regenerate the 22 snapshots, then the goldens with `GOLDEN_UPDATE_V32=1`. Read the diff: `source.extract` on every input, `requires.features`, `dependsOn.model` on nodes that read a text input, and the hashes that cover those; no prompt, render or deliverable text changes.
- [ ] **Step 4:** Full suite. A golden change outside Step 3's list is a **block**. Commit and push.

### Task 7: The Web, the documents and the pull request

**Files:**
- Modify: `src/Consultologist.Web/Services/Workflow/V31/InputShape.cs` (beside lines 106 to 117: the ids `urn:consultologist:format:document@…` and `…:image@…`, at the root or as a list's `items`, give `Unsupported`); `tests/Consultologist.Web.Tests/`, `tests/Consultologist.Web.E2E.Tests/Fixtures32.cs`, `Create32E2ETests.cs`
- Modify: `docs/customizable-workflow/engine-v32.md`, `package-format-v32/index.md`; `external/consultologist-package-format/package-format-v32.md`

- [ ] **Step 1:** Render and browser tests: `ADocumentInput_IsShownAsNotFillableHere`, with the page's existing words for an input it cannot draw; `AListOfDocuments_IsShownTheSame`; `Start_IsBlocked_ByAFileInput_EvenWhenOptional` (R369); `ANarrowedFormat_IsReadByItsBase`; `A31Input_IsDrawnAsBefore`; `ATextInputWithExtractNull_StillOffersAFile_AsToday`: Create is not changed for it, and the start then refuses the file with its sentence. Run: the first three fail. Make the change.
- [ ] **Step 2:** Write the documents: the narrowing and its closed list; a file as a value; `source.extract`; what a migrated package gains; that a package with a file input starts by the API only, until area 05 adds email and Milestone 41 adds Create (R369); that a rerun of such a job is refused (R368); that the comparison with 31 ended and what proves a result (D2); what is not built yet.
- [ ] **Step 3:** Export conformance and re-pin. Full build and suite; `.github/scripts/run-e2e.sh`; each check script. Open the pull request with the runbook's body. Under *Goldens to review*: each kind with its count and Task 6 Step 3's statement. Under *Decisions made during build*: every sentence's and notice's wording, the titles written in the two catalogue formats, D3's list of call sites, and each test converted by hand.

---

## Not in this plan

- **The converter,** the Open XML reading of a DOCX's content, Content Understanding, the text layer, grid tables, and the service checks: area 04.
- **The doors for a file** (email, forms), the extraction rows, storage 13, the file's two hashes on the record, the limits in the header, a rerun with a file, `WorkflowPackages/Current`'s other new members: area 05 (R362, R368).
- **`entry.default`, macro choices, the `email_body` channel** (steps 31, 32, 32a, 32b, 33d): area 05 (R360).
- **Transcripts, the spreadsheet door and images** (step 34, `transcript_text`, CSV, XLSX; EXIF removal with Magick.NET): a plan of their own after area 05 (R361, R371, R372).
- **The locale,** `run.locale` and step 60a: area 06 (R210).
- **`x-layout` and one `markdown`** (step 36), **`x-evidence`** (step 37), a format always named (step 35): slice 2. **`x-patientData`:** slice 5.
- **Sending a file to a model** (R363). **Create's widgets for a file** (Milestone 41; R183, R369).
- **The image dimension limit,** which has no number (R183).

## Verification (end to end)

1. The build, the suite and the browser suite are green on the pushed head; `V31FrozenTests` passes with its hash unchanged.
2. `NarrowingTests`, `ExtractTests`, `FileInputTests`, `FileStartTests`, `FileRetentionTests`, `JobFileStoreTests` and `NoBareLineBreakTests` pass. No test of the comparison with 31 exists.
3. `scripts/migrate-workflow-package.cs --to 32 <a 31 fixture>` writes `source.extract` on every input; `check-workflow-package-v32.cs` on the result exits 0.
4. The owner's, on dev: a package with a `document` input narrowed to PDF is published; a job started through the API with a fictional PDF records the value and the origin `file`; a DOCX on the same input is refused; a rerun of the job is refused; when the inputs' clock runs out the bytes are gone and the hash is still in the record.

## Not verified while planning (the builder reports, and stops where noted)

- Ruled since (R373): the shape `resolve.json` gives a narrowed reference (D14).
- That areas 00 to 02 are built as their plans say, and the names of the V32 files this plan lists.
- Every place that reads a `format` member. D3's count of 27 call sites in 14 files is the reviewer's; a reader found outside it goes through `FormatReference` too, and is reported.
- Whether account closure's prefix delete reaches the new blobs with no code change (D8). The test decides; if it fails, closure is changed by addition.
- Whether the shared job entity's two drops can call the file store by addition only (D9), since the entity is replayed. If not, that is a **block**.
- The email intake and forms code were not read. `AnEmailAttachment_DoesNotFillADocumentInput` states the expected behaviour; if the email door today would route an attachment to a `document` input, the builder reports how.
- History's display of a file value: not read. A file value is an object of three members and is expected to be drawn as any object.
- Whether `WorkflowPackageInputResponse` can gain `Extract` without breaking the Copilot agent or the Zoom app; R152 says addition only is safe, and neither client was read.
- Blob lifecycle rules on the job-inputs containers, if any.
- How many test packages under `tests/V32*` write an input inline, and so are converted by hand.
- The media type strings the extractor's byte check reports; only the DOCX and PDF strings were found in `src/`.

## Revisions (2026-12-25, after the independent review)

| What | Change |
|---|---|
| The open points N1 to N9 | ruled: R359 to R367 |
| The area's neighbours | steps 31 to 33d in area 05 (R360); transcripts, spreadsheets and images in a plan after it (R361, R372) |
| The record | only the origin `file`; storage 12 until area 05 (R362) |
| Images | refused here; no EXIF code and no new package (R364, R371, R372) |
| A rerun, Create, OCR off | R368, R369, R370 |
| The file store | keyed by account and job in the job-inputs container; account closure; both retention drops, on the inputs' clock; "started" means a job entity exists; a literal daily schedule |
| A typed object on a file input | refused at the start |
| Bytes | stored, then cleared; a test that the Durable input and the held-inputs document hold none |
| A DOCX's kind | by opening the package within bounds; an XLSX and a zip bomb refused |
| `FileLimits` | defined; per-job totals checked where the whole request is seen |
| The narrowing | the walkers, `Fitter`, the hashes and `NameOf`'s call sites change; the registry is reached through `FormatSet`, empty until the switch |
| `lock.json` | no pin of `keywords.json` (R277) |
| Contracts | `resolve.schema.json`; `hash-definitions.md` §§ 6 and 7.7; the origin `file` in `provenance-record.md` |
| Task 6's files | eight more in the format library, both published registries, the Api's project file for `keywords.json`, the capabilities list |
| The shared answer | a 31 description byte-equal to today's, with a test |
| The Web | a branch on the two catalogue ids, also in a list; Start blocked |
| Deleting the comparison | three kinds of direct test kept; `ScaffoldDifferences.cs` removed |
| Tests that could not fail | replaced: a marker string searched for in sentences, logs and stored documents |
| Step 33a | the format's name as a string, on a list too; the fixture counts 40, 37 and none |
| What is unchanged | a transcript, HTML or audio file on a text input; the email door and a file input |

## Revisions (2026-12-28, after the fourth independent read, across the plans)

| Source | Change |
|---|---|
| The across-plans read, finding 1; R960 | D6: steps 33a to 33c run after 37a and before the derived-members step, not after 59b; a test of the step list holds it |
