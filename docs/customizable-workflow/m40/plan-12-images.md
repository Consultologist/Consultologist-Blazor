# specVersion 32 image inputs Implementation Plan (Milestone 40, slice 1, after area 06: third pull request of three)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-25 in planning. It is not approved.** A first draft held transcripts, spreadsheets and images in one plan. It was read by an independent reviewer; its twenty-six findings are applied, and the owner's rulings R444 to R478 are in place of the draft's open points. The section *Revisions* at the end lists what changed.

## Context

Slice 1 of specVersion 32 ends with three pull requests, placed after area 06 and before area 07, merged in a fixed order (`design-rulings.md`, R444, R445):

| Order | Plan | Holds |
|---|---|---|
| 1 | `plan-10-transcripts.md` | transcripts |
| 2 | `plan-11-spreadsheets.md` | the spreadsheet door |
| **3** | **this file** | **images** |

This is the third. It assumes the first two are merged. With it, every plan of slice 1 is built.

An `image` input has been refused at publish since area 03, until a way to remove a picture's EXIF data was measured and ruled (R364). It is ruled: Magick.NET, limited to JPEG and PNG (R371, R474), with a limit of 50 million pixels (R463). This plan builds the intake and lifts the refusal (R372).

**What an image input can do in Milestone 40, said plainly.** It can be received by the API and by email, cleaned, stored for seven days and hashed for life. It can be read as `.value` in a rule or a template outside a prompt, and as text through OCR where `extract` is set. **It cannot be shown to a model:** no agent in the catalogue takes an image, and sending a file to a model is not built (R183, R363, R458). Create shows it as not fillable (R369).

The build is run by factoryctl on its own branch into `m40-build`. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a 32 package takes a JPEG or PNG picture as a file value; the stored file tells nothing of where, when or by whom it was taken; the uploaded bytes are never stored; and no file reaches the native decoder that the policy and the limits do not allow.

**Architecture:** one class, `ImageIntake`, in `src/Consultologist.Api/V32/Convert/`, is the only code that gives bytes to Magick.NET. It sets the library's policy itself, once, in a static initialiser, so no caller and no test can reach the library without it. Area 03's `FileIntake` calls it for an image before anything is stored. The intake is written and tested before anything calls it; one switch task then wires it into publish, the starter, the record and the email door (R331, R332).

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright.

| Library | Version | Licence | Use |
|---|---|---|---|
| `Magick.NET-Q8-x64` | 15.1.2 (R474) | Apache 2.0, read from the `Magick.NET-Q8-AnyCPU` package of the same release; the builder reads the x64 package's own and stops if it differs | cleans an image |
| `Azure.AI.DocumentIntelligence` | as area 04 and 05 use it | | OCR of an image's text, as today |

Measured (`exif-measurement.md`): the x64 package gives the same bytes as the one first measured, and ships three native libraries (Windows, Linux, Linux with musl), 103 MB in all. The Q8 build writes 8 bits for each colour.

**Spec:** `docs/customizable-workflow/m40/design-32/02-formats-and-inputs.md` §§ 2.3, 2.6 to 2.8; `08-record-and-patient-data.md` §§ 3, 4 and 7.5; `input-kinds.md`, § The file model; `exif-measurement.md`, all, and its section *Memory and time on large images*; `design-rulings.md`, R54, R96, R162, R180, R181, R183, R206, R363 to R366, R369, R371, R372, R408, R411, R414, R415, R417, R445, R456 to R459, R461, R463, R474; `open-decisions-proposals.md`, E11, E13.

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes; `tests/V31FrozenTests.cs` holds it.
- **Shared code keeps 31's behaviour.** The shared header arm for 32 in `Jobs/ConsultGenerationState.cs` gains one member by addition; `A31Header_IsByteEqualToTodays` pins 31.
- **32 stays a preview**, admitted only through `WorkflowPackages__PreviewSpecVersions`.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.
- **Fictional inputs only.** Every picture in a test is invented and committed as a fixture file. Tests call no live service: OCR is a substitute.
- **No secret in the repository.**
- **Nothing of a picture, its metadata or its file's name is in a log, telemetry, Durable history, an exception's message or an answer to an email** (R96). A log line holds a kind, a pixel count, a byte count and a duration. Magick.NET's exception is never passed on.
- **The uploaded bytes are never stored.** They hold the EXIF data. They are hashed in memory, cleaned, and only the cleaned bytes go to the file store, to OCR and to any later read.
- **Limits are checked before a picture is decoded** (R206): bytes, then the kind from the bytes, then the frame check from the bytes, then the size read from the header, then the decode.
- **Only `ImageIntake` calls Magick.NET.** `OnlyImageIntake_NamesImageMagick` reads the sources and holds it.
- **Storage stays 13.** One member is added to the input's entry, as R456 names it.

## What is built, and what is not

| Thing | After the first two plans (read) | After this plan | Ruling |
|---|---|---|---|
| An `image` input | refused at publish (`plan-04-file-inputs.md`) | accepted: a file value `{ media_type, size, sha256 }`, JPEG or PNG | R364, R372; E11 |
| Intake | none | the kind is taken from the bytes; then the cleaning below | R371 |
| The value's `sha256` and `size` | | of the stored file, after cleaning | part 02 § 2.3 |
| The record's entry for the input | `fileSha256` (area 05) | `fileSha256` stays the stored file's hash; `uploadedSha256` is added: the hash of the bytes as they arrived | R456 |
| `uploadedSha256` on any other input | | written `null`: nothing is removed from a document | R456 |
| `effectiveInputHash` 8 | takes a file's value | the same: the value holds the stored hash, so the uploaded hash is not in it | part 02 § 2.3; `plan-04-file-inputs.md` |
| `imagePixels` in the header's limits | not written (R408) | `50000000` | R206, R408, R463 |
| `.content` of an image | | only where `extract` is `{ "format": "plaintext", "ocr": true }`: the OCR text of the stored file, by the plain-text OCR route, with area 05's row for "a scan or image to plain text" | part 02 § 2.6; E13 |
| `extract` on an image with `ocr: false`, or with another format | | refused at publish | E13 |
| The input's origin | | `file` with no `extract`; `document` with `extract` | R180; `plan-04-file-inputs.md` |
| A list of `image` | | accepted; refused a `default` and an `extract` | part 02 § 2.8; R365 |
| A `.value` read outside a prompt | | the closed object, as for a document | R366 |
| A `.value` read in a prompt | refused at publish (R363) | the same; nothing sends a picture to a model | R183, R458 |
| TIFF, and a JPEG or PNG on a text input with `ocr: true` | a scan, read by OCR; such an input holds no bytes | the same; never a file value, never cleaned, never stored | part 02 § 2.7; E11 |
| An image attached to an email | refused by the door (R417) | matched to an input as any file; a logo gets no rule of its own | R54, R411, R459 |
| Retention | a file's bytes go with the job's inputs, on both retention paths, and on account closure (area 03) | the same for the stored picture; both hashes are kept for life | R162; part 08 § 7.5 |
| A rerun | copies the stored files (R415) | the same; `uploadedSha256` is carried from the earlier job's entry (D9) | R415 |
| Create | a file input is not fillable, and Start is blocked (R369) | the same for an `image` input | R183, R369 |

### The cleaning, in order (R371)

1. The picture is read with its format given explicitly, from the kind found in the bytes.
2. It is turned upright by its orientation tag.
3. Every profile and every comment is removed. An embedded thumbnail goes with its profile.
4. A PNG's time-stamp chunk is removed.
5. The colour profile it had is put back. A picture that had none gets none.
6. It is written in its own kind. A JPEG is written at quality 90, fixed (R476); `AJpegIsWrittenAtQuality90_AndItsStoredHashIsPinned` holds it.

Measured: nothing planted is left, and two runs give the same bytes (`exif-measurement.md`).

### Kinds and oddities

| The file | What happens | How it is found | Ruling |
|---|---|---|---|
| A JPEG or a PNG | cleaned and stored | the first bytes | R371 |
| JPEG bytes with a `.png` name, or the reverse | read as what the bytes are | the first bytes; the name and the `ContentType` are not used | `plan-04-file-inputs.md`, D12 |
| Any other kind: GIF, TIFF, WebP, HEIC, SVG, BMP, a text file | refused before the library sees it; the policy would also refuse it | the first bytes | R371 |
| An animated PNG | refused | an `acTL` chunk before the first `IDAT`, read from the bytes: under the policy the library reports one frame | R461 |
| A multi-picture JPEG | refused | an `APP2` segment that starts `MPF`, or picture data after the end marker | R461 |
| Over 50,000,000 pixels | refused before decoding | the size read from the header by a ping, about 70 ms for a 100-million-pixel file | R463 |
| A header that lies about its size | stopped by the library's own area limit, 50 million pixels | the policy | R463 |
| Over `fileBytes` | refused before anything is read | the byte count | R206 |
| A 16-bit picture | stored at 8 bits for each colour | the build | R474 |
| A CMYK JPEG, a greyscale picture, a progressive JPEG, an interlaced PNG | cleaned and stored as the library writes it, with no conversion of colour | | R461, as recommended |
| A picture with transparency | kept in a PNG | | R461, as recommended |
| A picture on its side | stored upright; its width and height are the upright ones | the orientation tag | R371 |
| A damaged file | refused with one sentence; the library's message is not kept | the library's refusal | R96 |

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | `ImageIntake` is `src/Consultologist.Api/V32/Convert/ImageIntake.cs`, with `ImageBytes.cs` for the checks made on bytes alone (kind, frames). No package is added to `Consultologist.PackageFormat.csproj`. | `plan-05-converter-word.md` |
| D2 | **The policy fails closed.** A static initialiser of `ImageIntake` calls `MagickNET.Initialize` once with a `ConfigurationFiles` whose policy: denies `delegate` for `*`; denies `coder` for `*`; allows `coder` read and write for `{JPEG,JPG,PNG}`; sets the resources `area` to 50 million pixels, `memory` to 1 GiB, and `map` and `disk` to 0, so pixels never reach a temporary file. A rule on `module` is not used: it also denied JPEG (measured). It is not set in `ApiServices`, and not only when 32 is admitted. | R371, R463; finding 21; `exif-measurement.md` |
| D3 | **The memory limit sits well above what the pixel limit needs.** 50 million pixels need about 510 MB; the limit is 1 GiB. Measured: a limit set too low does not fail, it changes the output's bytes, and so the stored hash. `TheLimits_LeaveTheBytesAlone` cleans the largest fixture under the policy and under no resource limit and asserts equal bytes. | R463; `exif-measurement.md` |
| D4 | **One picture at a time.** `ImageIntake` holds a gate of one, taken inside the shared `ParseGate` slot and its 20-second clock (`Documents/DocumentExtraction.cs:150,210`). The worker has 2,048 MB and four parse slots; four pictures at once would need about 2 GB. A stop at the clock is the shared `took_too_long` outcome. | R463; finding 4 |
| D5 | `ImageIntake.Clean(byte[] uploaded) : ImageRead`, where `ImageRead` is `Cleaned(byte[] Stored, string MediaType, int Width, int Height, string UploadedSha256, string StoredSha256)` or `Refused(string Reason)`. `Reason` is one word from a closed list: `not_an_image`, `more_than_one_frame`, `too_many_pixels`, `damaged`, `took_too_long`. | R371, R456, R461, R463 |
| D6 | **`FileIntakeResult` changes shape.** Area 03's result named the bytes it was given. It now names the bytes to store, which for an image are the cleaned ones, and gains `UploadedSha256`, `null` for every other kind. `FileIntake` (`src/Consultologist.Api/V32/FileIntake.cs`) hashes the uploaded bytes, calls `ImageIntake.Clean`, and returns the cleaned bytes; the file store is given only those. `FileLimits` gains `MaxImagePixels`. | R456; finding 3 |
| D7 | The OCR text of an `image` input is read from the stored bytes, so the row's file hash and the value's `sha256` name the same file. The confidence gate and the page confidences are area 05's, as for any scan (R414). | part 02 § 2.3; plan |
| D8 | Fixture pictures are committed under `tests/Fixtures/Images/`, with a `.gitattributes` of `* -text`, and `StoredHashes.json` beside them holds the SHA-256 of each one's cleaned bytes. `EachFixture_CleansToItsPinnedHash` fails when a library update changes a single byte. A new hash is accepted only by the owner, since it changes what a rerun's hash check compares. | finding 25 |
| D9 | A rerun copies the stored picture and checks the copy against `fileSha256` (R415). It writes `uploadedSha256` as the earlier job's entry has it, read from that job's header: the uploaded bytes no longer exist. | R415; plan (see *Not verified*) |
| D10 | The email door's closed list of file kinds gains JPEG and PNG. An image attachment is matched as any file (R54, R411). `R417`'s ignored kinds stay ignored. | R417, R459 |
| D11 | New refusal sentences are drafts until slice 6's review, each listed in the pull request: one for each `Reason` of D5; `extract` on an image with `ocr: false`. | K44; plan |
| D12 | The switch is one task (Task 3). | R331, R332 |

## Owner actions (not tasks)

1. Approve the plan once it is on `main`: `sudo factoryctl add area m40 <id>`, then `sudo factoryctl add plan m40 <id> <this file's path>`. **The id is not chosen:** as with R384 and R403, what form of id factoryctl accepts was not checked.
2. Merge the transcripts and spreadsheets pull requests first.
3. **The deployment.** The deploy workflow builds without naming a runtime (`.github/workflows/main_canada-east-ai-function.yml:58`), so the package ships three native libraries, 103 MB. `.github/` is protected from the builder. After the merge, deploy dev and confirm the Function App starts and cleans one fictional JPEG with planted EXIF data. If the package is too large for the plan, or the native library does not load, that is the owner's edit of the workflow, or a block.
4. Accept or refuse any change to `StoredHashes.json` in a later pull request (D8).

## Review Focus

1. **A picture that still tells where it was taken** → `ImageIntakeTests.NothingPlanted_IsLeft`: the fixtures hold planted EXIF (camera, artist, date, position, an embedded thumbnail's description), XMP, IPTC and a comment; the cleaned bytes are read back by a reader of the test's own and searched for each planted text (Task 2).
2. **The uploaded bytes stored** → `ImageInputTests.TheFileStore_IsGivenOnlyTheCleanedBytes`: the substitute store records every byte array it is given; none equals the upload, and none holds a planted text (Task 3).
3. **A hostile file reaching the native decoder** → `ImagePolicyTests.EveryOtherKind_IsRefused` (a GIF, an SVG, a TIFF, a text file, a built-in pattern name); `APictureOverTheLimit_IsRefused_BeforeDecoding` (peak memory does not rise); `AHeaderThatLies_IsStoppedByTheLibrary`; `TheLibrary_IsNeverReached_WithoutItsPolicy` (a fresh process calls `Clean` first, and the policy is in force) (Task 2).
4. **A stored hash that depends on a setting or a library version** → `TheLimits_LeaveTheBytesAlone` (D3) and `EachFixture_CleansToItsPinnedHash` (D8) (Task 2).
5. **An animation or a second picture hidden in one file** → `ImageBytesTests.AnAnimatedPng_AndAMultiPictureJpeg_AreRefused`, with a fixture of each made by hand (R461) (Task 2).

---

### Task 1: Contracts, pushed and not pinned

**Files (submodules, on their `m40-build`, after the second plan's commits):**
- `external/consultologist-package-format/v32/`: `constants.json` (the limit `imagePixels`, 50000000); `schemas/manifest.schema.json` (an `image` input; `extract` on it); `sentences.json` (D11's drafts; the sentence that refused an `image` input is removed, its id never reused); `scripts/check-v32.py`
- `external/consultologist-provenance/`: `provenance-record.md` (`uploadedSha256` on an input's entry; `imagePixels`; the origin of an image with and without `extract`), `hash-definitions.md` (that `effectiveInputHash` 8 holds the stored hash and not the uploaded one)

- [ ] **Step 1:** Edit; run each repository's check script; commit and push each `m40-build`. List the commits for the pull request.
- [ ] **Step 2:** Do not move a pin. Run the suite to show it is unchanged. Nothing is committed in this repository.

### Task 2: Image intake, written and not yet called

**Files:**
- Modify: `Directory.Packages.props` (`Magick.NET-Q8-x64` 15.1.2); `src/Consultologist.Api/Consultologist.Api.csproj`
- Create: `src/Consultologist.Api/V32/Convert/ImageIntake.cs`, `ImageBytes.cs`; `tests/V32Convert/ImageIntakeTests.cs`, `ImagePolicyTests.cs`, `ImageBytesTests.cs`; `tests/Fixtures/Images/` with `.gitattributes` and `StoredHashes.json` (D8)

**The fixtures,** each invented and committed: the two JPEG and PNG pairs of `exif-measurement.md` (planted metadata; stored on its side); a JPEG and a PNG with no colour profile; a 16-bit PNG; a CMYK JPEG; a greyscale JPEG; a progressive JPEG; an interlaced PNG; a PNG with transparency; an animated PNG; a multi-picture JPEG; a PNG whose header says 60,000 by 60,000 over a few bytes of data; a JPEG of 8,000 by 6,000 (48 million pixels, the largest that passes); a truncated JPEG.

**Interfaces:**
- Produces: `ImageIntake.Clean` (D5); `ImageBytes.KindOf(ReadOnlySpan<byte>) : ImageKind?`; `ImageBytes.HasMoreThanOneFrame(ReadOnlySpan<byte>, ImageKind) : bool`; `ImageIntake.MaxPixels`, `50_000_000`.

- [ ] **Step 1:** Tests. *Review Focus* 1, 3, 4 and 5. `APictureOnItsSide_IsTurnedUpright_AndItsSizeIsTheUprightOne` (both kinds); `AColourProfile_IsKept`, `APictureWithNone_GetsNone`; `APngsTimeStamp_IsRemoved`; `TwoRuns_GiveTheSameBytes`; `TheKind_IsTakenFromTheBytes`; `BothHashes_AreReturned_AndDiffer`; `A16BitPicture_IsStoredAt8Bits` (R474); `ACmykAGreyscaleAProgressiveAndAnInterlacedPicture_AreCleaned` (nothing planted left; one frame; the same colour kind); `Transparency_IsKept`; `ADamagedFile_IsRefused_AndTheLibrarysMessageIsNotKept`; `TwoCleanings_NeverRunAtOnce` (D4); `NoTemporaryFile_IsWritten` (the temp folder is empty after the largest fixture); `OnlyImageIntake_NamesImageMagick`; `NoLogLine_HoldsAPlantedText`. Run: fail.
- [ ] **Step 2:** Implement (D1 to D5). Write `StoredHashes.json` from the first green run and read each cleaned fixture by eye once. Run `dotnet restore`; a downgrade warning is a **block**. Record the build output's size in the pull request.
- [ ] **Step 3:** Full suite. Commit and push.

### Task 3: The switch

**Files:**
- Modify: the pins; V32 publish (the refusal of an `image` input is removed; `extract` on an `image` input is `plaintext` with `ocr: true` only; a list of `image` is refused a `default` and an `extract`); `src/Consultologist.Api/V32/FileIntake.cs` (D6); `src/Consultologist.Api/V32/V32JobStarter.cs` (`imagePixels` in the limits; the uploaded hash to the origin's carrier; OCR of the stored bytes); `src/Consultologist.Api/Jobs/ConsultGenerationState.cs` (the 32 arm of `DocumentMembers` writes `uploadedSha256`, by addition); `src/Consultologist.Api/V32/ExtractionFactsOf.cs` (an image's OCR row); `src/Consultologist.Api/V32/EmailInputs32.cs` (D10); the rerun door (D9); `tests/V32ContractsTests.cs`; `tests/Consultologist.Web.E2E.Tests/Fixtures32.cs`, `Create32E2ETests.cs`; test packages and goldens
- Create: `tests/V32Engine/ImageInputTests.cs`

**Earlier plans' tests that flip here**, each changed in this task and named in the pull request:
- `plan-04-file-inputs.md`: `FileInputTests.AnImageInput_IsRefused` now asserts that it publishes; its E13 test, which could only assert a second refusal under R364, asserts the real rule.
- `plan-07-extraction-rows.md`: `Storage13Tests.ImagePixels_IsNotWritten` now asserts `50000000`.
- `plan-08-entry-and-doors.md`: D4's test that an `image` and a list of `image` are refused a `default` now reaches that rule through a package that publishes; the email test that an image attachment is refused (R417) now asserts it is matched.

- [ ] **Step 1:** Tests: `AnImageInput_Publishes`; `TheStoredFile_IsTheCleanedOne_AndTheValuesHashIsItsHash`; *Review Focus* 2; `TheRecord_HoldsBothHashes` and `ADocumentsUploadedSha256_IsNull` (R456); `TheHeader_HoldsImagePixels`; `EffectiveInputHash_HoldsTheStoredHash_NotTheUploaded`; `AnImagesContent_IsItsOcrText_OfTheStoredBytes`, with a substitute OCR that records the bytes it is given; `AnImageWithExtract_HasItsRow_AndTheOriginDocument`, `WithoutExtract_HasNoRow_AndTheOriginFile`; `ExtractOnAnImage_WithOcrFalse_IsRefusedAtPublish`; `AValueReadInAPrompt_IsStillRefused` (R363, R458); `AValueRead_OutsideAPrompt_GivesTheThreeMembers` (R366); `ATiff_IsNeverAFileValue`, `AJpegOnATextInputWithOcr_IsAScan_AndIsNotCleaned`; `EachRefusal_HasItsSentence` (one for each `Reason`); `AnImage_IsDeletedOnBothRetentionPaths_AndOnAccountClosure`; `ARerun_CopiesTheStoredImage_AndCarriesTheUploadedHash` (D9); `AnImageByEmail_IsMatchedAsAnyFile`, `ALogo_GetsNoRule` (R459); `A31Header_IsByteEqualToTodays`. Browser test: `AnImageInput_IsShownAsNotFillable_AndStartIsBlocked` (R369). Run: fail.
- [ ] **Step 2:** Move the pins; wire; change the earlier tests; regenerate goldens and read the diff. Full suite, then `.github/scripts/run-e2e.sh`. Commit and push.

### Task 4: The documents and the pull request

**Files:**
- Modify: `docs/customizable-workflow/engine-v32.md`; `docs/customizable-workflow/package-format-v32/index.md`; `docs/CONFIGURATION.md` (the native library and the worker's memory); `external/consultologist-package-format/package-format-v32.md`

- [ ] **Step 1:** Write the documents: what an image input can and cannot do in Milestone 40; the cleaning's six steps; the table of kinds and oddities; that a 16-bit picture is stored at 8 bits and a JPEG is encoded again with a small loss; the two hashes; the pixel limit and why pictures are cleaned one at a time; the deployment's size.
- [ ] **Step 2:** Full build and suite; the browser suite; each check script. Open the pull request with the runbook's body. Under *Decisions made during build*: every sentence's wording, the library's version and licence as read, the build output's size, the peak memory of the largest fixture, and each earlier test changed.

---

## Not in this plan

- **Sending a picture to a model** (R458). It waits for the first agent that lists a media type.
- **Create's widget for an image** (Milestone 41; R183, R369).
- **Embedding a picture in a deliverable** (`input-kinds.md`: "comes later").
- **Other kinds:** TIFF as a file value, HEIC, WebP, GIF, DICOM.
- **Converting colour** (CMYK to RGB, a wide profile to sRGB).
- **The record's names, `leaves`, `equalsDefault`** (area 15; R407).

## Verification (end to end)

1. The build, the suite and the browser suite are green on the pushed head; `V31FrozenTests` passes with its hash unchanged.
2. `EachFixture_CleansToItsPinnedHash` and `TheLimits_LeaveTheBytesAlone` pass.
3. The owner's, on dev: one fictional JPEG with planted EXIF data, stored on its side, sent by the API; the record shows two hashes that differ; the stored picture, downloaded within its seven days, is upright and holds nothing planted.

## Not verified while planning (the builder reports, and stops where noted)

- That areas 00 to 06 and the two plans before this one are built as their plans say; no V32 code exists.
- Ruled since (R476): a cleaned JPEG is written at quality 90, fixed.
- Ruled since (R477): a rerun carries over the earlier job's `uploadedSha256`.
- **Magick.NET on the Function App:** whether its native library loads on the Flex Consumption host, and whether 103 MB fits the plan's package limit. Not checked; see *Owner actions* 3.
- The x64 package's own licence text; it was read from the AnyCPU package of the same release.
- Whether Document Intelligence gives the same text for a cleaned JPEG as for the uploaded one. The engine never sends the uploaded one, so only the cleaned one's text exists.
- The service's own limit on a picture's dimensions for OCR (R183).
- Peak memory was measured on noise pictures, one day, one machine, with another process busy; the times are upper bounds.
- How `MagickImageInfo` behaves on each damaged fixture, and whether the area limit stops every lying header before memory is taken.
- The email intake's code where the closed list of kinds is held.

## Revisions (2026-12-25, after the independent review)

| What | Change |
|---|---|
| One plan | three, in a fixed order; this is the third (R445; finding 1) |
| The open points on images | ruled: R456 to R459, R461, R463, R474 |
| The package | `Magick.NET-Q8-x64`, measured to give the same bytes (R474; finding 22) |
| The policy | set once inside `ImageIntake`, with `disk` and `map` at 0 and the format given explicitly (finding 21) |
| The pixel limit | 50 million, by a ping before decoding; one picture at a time; memory limit 1 GiB (R463) |
| More than one frame | found from the bytes, since the library reports one under the policy (finding 23) |
| 16 bits | stored at 8; no profile added where none was (R474; finding 24) |
| Fixtures | committed, each stored hash pinned (finding 25) |
| The two hashes | `fileSha256` and `uploadedSha256`; the uploaded bytes never stored; `FileIntakeResult`'s new shape (R456; finding 3) |
| The gate and clock | under `ParseGate` and its 20 seconds (finding 4) |
| Earlier plans' tests | each named in the switch task (finding 2) |
