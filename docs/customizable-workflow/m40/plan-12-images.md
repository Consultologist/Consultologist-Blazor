# specVersion 32 image inputs Implementation Plan (Milestone 40, slice 1, after area 06: third pull request of three; area id `06d`)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-25 in planning. It is not approved.** A first draft held transcripts, spreadsheets and images in one plan. It was read by an independent reviewer; its twenty-six findings are applied, and the owner's rulings R444 to R478 are in place of the draft's open points. The section *Revisions* at the end lists what changed.

## Context

Slice 1 of specVersion 32 ends with three pull requests, placed after area 06 and before area 07, merged in a fixed order (`design-rulings.md`, R444, R445):

| Order | Plan | Holds |
|---|---|---|
| 1 | `plan-10-transcripts.md` | transcripts |
| 2 | `plan-11-spreadsheets.md` | the spreadsheet door |
| **3** | **this file** | **images** |

This is the third. It assumes the first two are merged. With it, every plan of slice 1 is built. It uses three things of earlier areas by name: `FileIntake.KindOf` (`plan-04-file-inputs.md`, D22), `DocumentExtraction.RunGatedAsync` (`plan-05-converter-word.md`, D9) and `InputOriginFact` (`plan-07-extraction-rows.md`, D9).

An `image` input has been refused at publish since area 03, until a way to remove a picture's EXIF data was measured and ruled (R364). It is ruled: Magick.NET, limited to JPEG and PNG (R371, R474), with a limit of 50 million pixels (R463). This plan builds the intake and lifts the refusal (R372).

**What an image input can do in Milestone 40, said plainly.** It can be received by the API and by email, cleaned, stored for seven days and hashed for life. It can be read as `.value` in a rule or a template outside a prompt, and as text through OCR where `extract` is set. **It cannot be shown to a model:** no agent in the catalogue takes an image, and sending a file to a model is not built (R183, R363, R458). Create shows it as not fillable (R369).

The build is run by factoryctl as area `06d` of build `m40`, on branch `m40-area-06d`, into `m40-build`, in one pull request. Area 06's own plan is `plan-09-locale.md`; the three plans after it take `06b`, `06c` and `06d` in their merge order (R1012). The issue is titled `M40 build, area 06d: image inputs`. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a 32 package takes a JPEG or PNG picture as a file value; the stored file tells nothing of where, when or by whom it was taken; the uploaded bytes are never stored; and no file reaches the native decoder that the policy and the limits do not allow.

**Architecture:** one class, `ImageIntake`, in `src/Consultologist.Api/V32/Convert/`, is the only code that gives bytes to Magick.NET. It sets the library's policy itself, once, in a static initialiser, so no caller and no test can reach the library without it. Area 03's `FileIntake` calls it for an image before anything is stored. The intake is written and tested before anything calls it; one switch task then wires it into publish, the starter, the record and the email door (R331, R332).

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright.

| Library | Version | Licence | Use |
|---|---|---|---|
| `Magick.NET-Q8-x64` | 15.1.2 (R474) | Apache 2.0, read from the `Magick.NET-Q8-AnyCPU` package of the same release; the builder reads the x64 package's own and stops if it differs | cleans an image |
| `Azure.AI.DocumentIntelligence` | as area 04 and 05 use it | | OCR of an image's text, as today |

Measured (`exif-measurement.md`): the x64 package gives the same bytes as the one first measured, and ships three native libraries (Windows, Linux, Linux with musl), 103 MB in all. The Q8 build writes 8 bits for each colour.

**Spec:** `docs/customizable-workflow/m40/design-32/02-formats-and-inputs.md` §§ 2.3, 2.6 to 2.8; `08-record-and-patient-data.md` §§ 3, 4 and 7.5; `input-kinds.md`, § The file model; `exif-measurement.md`, all, and its section *Memory and time on large images*; `design-rulings.md`, R54, R96, R162, R180, R181, R183, R206, R363 to R366, R369, R371, R372, R408, R411, R414, R415, R417, R445, R456 to R459, R461, R463, R474, R1029; `open-decisions-proposals.md`, E11, E13.

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes; `tests/V31FrozenTests.cs` holds it.
- **Shared code keeps 31's behaviour.** Two shared files are touched, each by addition. The shared header arm for 32 in `Jobs/ConsultGenerationState.cs` gains one member. The record `InputOriginFact` in `Models/ConsultGenerationRequest.cs` gains one member, appended last with a default of `null`, which nothing below 32 sets or reads (Task 3, Interfaces). `SharedRecordTests.A31Header_IsByteEqualToTodays` pins 31 for both. `Documents/DocumentExtraction.cs` is not edited: the gate is reached through `DocumentExtraction.RunGatedAsync`, which `plan-05-converter-word.md` adds. The shared loop `ExtractInputFilesAsync` is not edited either: the V32 starter takes an `image` input's files before it calls the delegate, as it takes a `document` input's (`plan-04-file-inputs.md`, D19).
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
| `uploadedSha256` on a list of images | | one for each element, beside that element's `fileSha256`: two uploads that differ only in their metadata clean to the same bytes, so they hold one stored hash and two uploaded ones | R1029 |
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
| D4 | **One picture at a time.** `ImageIntake` holds a gate of one. A caller waits for it as it waits for a parse slot, and the 20-second clock starts only once both are held: the shared code keeps the wait apart from the clock on purpose (`Documents/DocumentExtraction.cs`, the remarks above `ExtractAsync`), and a 50-million-pixel PNG took 15.1 seconds when measured, so a second picture that waited inside the clock would be refused though it is sound. The one way in is `ImageIntake.RunOneAtATimeAsync<T>(Func<T> parse, TimeSpan gateWait, CancellationToken ct)`. It waits for the gate of one for at most `gateWait`, then returns `DocumentExtraction.RunGatedAsync(parse, gateWait, ct)` (`plan-05-converter-word.md`, D9), which waits for a parse slot and then starts the clock. It returns that accessor's `GatedParse<T>`. Where its own wait runs out it answers as the accessor answers a wait for a slot that runs out: a `Refusal` of `busy` and no value. The gate of one is released when `parse` itself ends, as the shared slot is, and at once where `parse` never ran; a picture stopped at the clock keeps the gate until its work ends, since it still holds the memory. The V32 starter takes each file of an `image` input through it, with `parse` the call of `FileIntake.Take` (D6) and the wait `ConsultGenerationJobStarter.GateWaitFor(origin)`, as plan 05's D9 has it. The worker has 2,048 MB and four parse slots; four pictures at once would need about 2 GB. A stop at the clock is the accessor's `timed-out`, the shared outcome. | R463; finding 4; read, `exif-measurement.md` |
| D5 | `ImageIntake.Clean(byte[] uploaded) : ImageRead`, where `ImageRead` is `Cleaned(byte[] Stored, string MediaType, int Width, int Height, string UploadedSha256, string StoredSha256)` or `Refused(string Reason)`. `Reason` is one word from a closed list of four: `not_an_image`, `more_than_one_frame`, `too_many_pixels`, `damaged`. `Clean` is synchronous and knows no gate and no clock. A stop at the clock and a wait that runs out are outcomes of the runner of D4 (`timed-out`, `busy`), written with the shared sentences of `DocumentExtractionCopy.For`, and are not a `Reason`. In `src/`, `FileIntake` is the only caller of `Clean` and the V32 starter's call through `RunOneAtATimeAsync` is the only way to it; `OnlyImageIntake_NamesImageMagick` holds that too. | R371, R456, R461, R463 |
| D6 | **`FileIntakeResult` changes shape.** Area 03's result holds no bytes (`FileIntakeResult(FileValue? Value, string? RefusalId, string? Refusal)`). It gains two members, appended last: `Stored`, the bytes to give the file store, and `UploadedSha256` (Task 3, Interfaces). For an image `Stored` is the cleaned bytes; for every other kind it is the upload itself and `UploadedSha256` is `null`. For an `image` input, or a list of it, `FileIntake.Take` (`src/Consultologist.Api/V32/FileIntake.cs`) checks the byte limit, hashes the uploaded bytes, calls `ImageIntake.Clean`, and returns the cleaned bytes with a value whose `sha256` and `size` are theirs; the file store is given only `Stored`. The kind on such an input is `ImageBytes.KindOf`'s, JPEG or PNG. This plan adds no value to `FileIntake.KindOf`'s list (`plan-04-file-inputs.md`, D22): `image` is already one, and still says what a file on any other input is. **One home for the pixel limit:** `FileLimits.MaxImagePixels` is a constant equal to `ImageIntake.MaxPixels`, not a member of the record's constructor and not a setting, since the policy is fixed for the life of the process; the policy's `area` (D2) is set from the same constant, and the header writes it. | R456; finding 3 |
| D7 | The OCR text of an `image` input is read from the stored bytes, so the row's file hash and the value's `sha256` name the same file. The confidence gate and the page confidences are area 05's, as for any scan (R414). | part 02 § 2.3; plan |
| D8 | Fixture pictures are committed under `tests/Fixtures/Images/`, with a `.gitattributes` of `* -text`, and `StoredHashes.json` beside them holds the SHA-256 of each one's cleaned bytes. `EachFixture_CleansToItsPinnedHash` fails when a library update changes a single byte. A new hash is accepted only by the owner, since it changes what a rerun's hash check compares. | finding 25 |
| D9 | A rerun copies the stored picture and checks the copy against `fileSha256` (R415). It writes `uploadedSha256` as the earlier job's entry has it, read from that job's header and carried in `InputOriginFact.UploadedSha256s` as a first run's is (Task 3, Interfaces): the uploaded bytes no longer exist. | R415, R477; plan |
| D10 | Area 03's `FileIntake` knows a JPEG and a PNG by their bytes, and `EmailInputs32` no longer refuses an image. `plan-08-entry-and-doors.md`'s closed list (its D8) is of words for an answer and already holds "an image"; it does not change. An image attachment is matched as any file (R54, R411). `R417`'s ignored kinds stay ignored. | R417, R459 |
| D11 | New refusal sentences are drafts until slice 6's review, each listed in the pull request: one for each of the four `Reason`s of D5; `extract` on an image with `ocr: false`. `timed-out` and `busy` keep the shared sentences and are not new. | K44; plan |
| D12 | The switch is one task (Task 3). | R331, R332 |

## Owner actions (not tasks)

1. Approve the plan once it is on `main`: `sudo factoryctl add area m40 06d`, then `sudo factoryctl add plan m40 06d docs/customizable-workflow/m40/plan-12-images.md` (R1012). The id is its own: `add plan` on `06`, `06b` or `06c` would replace that plan's pin. Create the area's issue (`M40 build, area 06d: image inputs`, label `m40-area`) before the build reaches it.
2. Merge the transcripts and spreadsheets pull requests first.
3. **The deployment.** The deploy workflow builds without naming a runtime (`.github/workflows/main_canada-east-ai-function.yml:58`), so the package ships three native libraries, 103 MB. `.github/` is protected from the builder. After the merge, deploy dev and confirm the Function App starts and cleans one fictional JPEG with planted EXIF data. If the package is too large for the plan, or the native library does not load, that is the owner's edit of the workflow, or a block.
4. Accept or refuse any change to `StoredHashes.json` in a later pull request (D8).

## Review Focus

1. **A picture that still tells where it was taken** → `ImageIntakeTests.NothingPlanted_IsLeft`: the fixtures hold planted EXIF (camera, artist, date, position, an embedded thumbnail's description), XMP, IPTC and a comment; the cleaned bytes are read back by a reader of the test's own and searched for each planted text (Task 2).
2. **The uploaded bytes stored** → `ImageInputTests.TheFileStore_IsGivenOnlyTheCleanedBytes`: the substitute store records every byte array it is given; none equals the upload, and none holds a planted text (Task 3).
3. **A hostile file reaching the native decoder** → `ImagePolicyTests.EveryOtherKind_IsRefused` (a GIF, an SVG, a TIFF, a text file, a built-in pattern name); `APictureOverTheLimit_IsRefused_BeforeDecoding` (in the probe's fresh process, after a small fixture has loaded the library, the peak working set rises by less than 50 MB across the refused call); `AHeaderThatLies_IsStoppedByTheLibrary`; `TheLibrary_IsNeverReached_WithoutItsPolicy` (the probe of Task 2, a fresh process, calls `Clean` as its first touch of the library, and a GIF it then gives the library itself is refused by the policy) (Task 2).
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
- Modify: `Directory.Packages.props` (`Magick.NET-Q8-x64` 15.1.2); `src/Consultologist.Api/Consultologist.Api.csproj` (the package; `InternalsVisibleTo` for the probe, beside the one it has); `tests/Consultologist.Api.Tests.csproj` (`<Compile Remove="ImagePolicyProbe/**" />`, and a `ProjectReference` to the probe with `ReferenceOutputAssembly="false"`, as `plan-09-locale.md`, Task 2, does for its probe); `Consultologist.sln`
- Create: `tests/ImagePolicyProbe/ImagePolicyProbe.csproj`, `Program.cs` (a small console project that references the Api project; see below); `src/Consultologist.Api/V32/Convert/ImageIntake.cs`, `ImageBytes.cs`; `tests/V32Convert/ImageIntakeTests.cs`, `ImagePolicyTests.cs`, `ImageBytesTests.cs`; `tests/Fixtures/Images/` with `.gitattributes` and `StoredHashes.json` (D8)

**The fixtures,** each invented and committed: the two JPEG and PNG pairs of `exif-measurement.md` (planted metadata; stored on its side); a JPEG and a PNG with no colour profile; a 16-bit PNG; a CMYK JPEG; a greyscale JPEG; a progressive JPEG; an interlaced PNG; a PNG with transparency; an animated PNG; a multi-picture JPEG; a PNG whose header says 60,000 by 60,000 over a few bytes of data; a JPEG of 8,000 by 6,000 (48 million pixels, the largest that passes); a truncated JPEG.

**The probe,** `tests/ImagePolicyProbe/`, gives the two tests that need a fresh process one. It takes a mode and file paths and prints one line of JSON. Mode `policy`: it calls `ImageIntake.Clean` on a JPEG fixture as its first touch of the library, then gives a GIF's bytes to Magick.NET itself, and prints whether the first was cleaned and whether the second was refused by the policy. Mode `memory`: it cleans a small fixture, reads the process's peak working set, calls `Clean` on the 60,000 by 60,000 fixture, and prints the refusal's `Reason` and the rise of the peak in bytes. The tests run its built assembly. The probe is the one place outside `ImageIntake` that names Magick.NET; `OnlyImageIntake_NamesImageMagick` reads `src/` and so allows it.

**Interfaces:**
- Produces: `ImageIntake.Clean` (D5); `ImageIntake.RunOneAtATimeAsync<T>(Func<T> parse, TimeSpan gateWait, CancellationToken ct)`, which returns `Task<GatedParse<T>>`, plan 05's type (D4); `ImageBytes.KindOf(ReadOnlySpan<byte>) : ImageKind?`; `ImageBytes.HasMoreThanOneFrame(ReadOnlySpan<byte>, ImageKind) : bool`; `ImageIntake.MaxPixels`, `50_000_000`, the one number the ping's check and the policy's `area` both read (D6); `ImageIntake.TempFolder`, a folder of the intake's own under the system's temporary folder, created in the static initialiser and given to the library with `MagickNET.SetTempDirectory`.

- [ ] **Step 1:** Tests. *Review Focus* 1, 3, 4 and 5. `APictureOnItsSide_IsTurnedUpright_AndItsSizeIsTheUprightOne` (both kinds); `AColourProfile_IsKept`, `APictureWithNone_GetsNone`; `APngsTimeStamp_IsRemoved`; `TwoRuns_GiveTheSameBytes`; `TheKind_IsTakenFromTheBytes`; `BothHashes_AreReturned_AndDiffer`; `A16BitPicture_IsStoredAt8Bits` (R474); `ACmykAGreyscaleAProgressiveAndAnInterlacedPicture_AreCleaned` (nothing planted left; one frame; the same colour kind); `Transparency_IsKept`; `ADamagedFile_IsRefused_AndTheLibrarysMessageIsNotKept`; `TwoCleanings_NeverRunAtOnce` (two calls of `RunOneAtATimeAsync` started together, each with a `parse` that records when it starts and ends: the two spans do not overlap), `AWaitForTheGateOfOne_IsNotCountedInTheClock` (a second call that waits behind a `parse` of the test's own, held for longer than it would have left of 20 seconds had the wait counted, still gives its result and not `timed-out`; the test holds the first `parse` by a signal and sleeps for no 20 seconds), `AWaitForTheGateOfOne_ThatRunsOut_IsBusy` (a gate wait of zero behind a held `parse`), `TheGateOfOne_IsReleased_WhenTheWorkEnds` (D4); `Clean_HasFourReasons_AndNoneIsTheClocks` (D5); `NoTemporaryFile_IsWritten` (`ImageIntake.TempFolder` holds no file after the largest fixture is cleaned); `OnlyImageIntake_NamesImageMagick`; `NoLogLine_HoldsAPlantedText`. Run: fail.
- [ ] **Step 2:** Implement (D1 to D5). Write `StoredHashes.json` from the first green run and read each cleaned fixture by eye once. Run `dotnet restore`; a downgrade warning is a **block**. Record the build output's size in the pull request.
- [ ] **Step 3:** Full suite. Commit and push.

### Task 3: The switch

**Files:**
- Modify: the pins; V32 publish (the refusal of an `image` input is removed; `extract` on an `image` input is `plaintext` with `ocr: true` only; a list of `image` is refused a `default` and an `extract`); `src/Consultologist.Api/V32/FileIntake.cs` (D6); `src/Consultologist.Api/V32/V32JobStarter.cs` (`imagePixels` in the limits, from `FileLimits.MaxImagePixels`; each file of an `image` input taken through `ImageIntake.RunOneAtATimeAsync`, D4; the uploaded hashes set in `InputOriginFact.UploadedSha256s`; OCR of the stored bytes); shared, by addition: `src/Consultologist.Api/Models/ConsultGenerationRequest.cs` (`InputOriginFact` gains `UploadedSha256s`, appended last) and `src/Consultologist.Api/Jobs/ConsultGenerationState.cs` (the 32 arm of `DocumentMembers` writes `uploadedSha256` beside each `fileSha256`); `src/Consultologist.Api/V32/ExtractionFactsOf.cs` (an image's OCR row); `src/Consultologist.Api/V32/EmailInputs32.cs` (D10); the rerun door (D9); `tests/V32ContractsTests.cs`; `tests/Consultologist.Web.E2E.Tests/Fixtures32.cs`, `Create32E2ETests.cs`; test packages and goldens
- Create: `tests/V32Engine/ImageInputTests.cs`

**Interfaces:**
- Changes, area 03's: `FileIntakeResult(FileValue? Value, string? RefusalId, string? Refusal, byte[]? Stored = null, string? UploadedSha256 = null)`. `Stored` is the bytes to give the file store, set for every file that is accepted (the upload itself for a document, the cleaned bytes for an image). `UploadedSha256` is `null` for every kind but an image. `FileLimits` gains the constant `MaxImagePixels` (D6).
- Changes, shared, area 05's: `InputOriginFact(string Origin, string? SourceFormId, string? SourceResponseId, IReadOnlyList<string?>? UploadedSha256s = null)`. The new member holds one hash for each file of the input (R1029), in the input's order, as the header's `elements` are in order; an input of one image holds a list of one. It is a list and not one text because an input may be a list of `image`, and not a map by stored hash because two uploads that differ only in their metadata clean to the same bytes. The V32 starter writes an entry in `ConsultGenerationJobOrigin.InputOrigins` for each `image` input, with `Origin` the word the input has without this plan (`file`, or `document` with `extract`). The 32 arm of `DocumentMembers` writes `uploadedSha256` beside `fileSha256`, on the entry for an input of one file and on each of `elements` for a list, and writes `null` where the member is `null` or absent. Nothing below 32 sets or reads the member.

**Earlier plans' tests that flip here**, each changed in this task and named in the pull request:
- `plan-04-file-inputs.md`: `FileInputTests.AnImageInput_IsRefused` now asserts that it publishes; its E13 test, which could only assert a second refusal under R364, asserts the real rule.
- `plan-07-extraction-rows.md`: `Storage13Tests.ImagePixels_IsNotWritten` now asserts `50000000`.
- `plan-08-entry-and-doors.md`: D4's test that an `image` and a list of `image` are refused a `default` now reaches that rule through a package that publishes; the email test that an image attachment is refused (R417) now asserts it is matched.

- [ ] **Step 1:** Tests: `AnImageInput_Publishes`; `TheStoredFile_IsTheCleanedOne_AndTheValuesHashIsItsHash`; *Review Focus* 2; `TheRecord_HoldsBothHashes` and `ADocumentsUploadedSha256_IsNull` (R456); `AListOfImages_HoldsEachElementsTwoHashes` (R1029), with two uploads that differ only in their metadata, so one stored hash and two uploaded ones; `AnImage_WaitsForTheGateOfOne_AndADocumentDoesNot` (D4); `TheHeader_HoldsImagePixels` (equal to `ImageIntake.MaxPixels`); `EffectiveInputHash_HoldsTheStoredHash_NotTheUploaded`; `AnImagesContent_IsItsOcrText_OfTheStoredBytes`, with a substitute OCR that records the bytes it is given; `AnImageWithExtract_HasItsRow_AndTheOriginDocument`, `WithoutExtract_HasNoRow_AndTheOriginFile`; `ExtractOnAnImage_WithOcrFalse_IsRefusedAtPublish`; `AValueReadInAPrompt_IsStillRefused` (R363, R458); `AValueRead_OutsideAPrompt_GivesTheThreeMembers` (R366); `ATiff_IsNeverAFileValue`, `AJpegOnATextInputWithOcr_IsAScan_AndIsNotCleaned`; `EachRefusal_HasItsSentence` (one for each of the four `Reason`s; a stop at the clock and a wait that runs out give 31's sentences); `AnImage_IsDeletedOnBothRetentionPaths_AndOnAccountClosure`; `ARerun_CopiesTheStoredImage_AndCarriesTheUploadedHash` (D9); `AnImageByEmail_IsMatchedAsAnyFile`, `ALogo_GetsNoRule` (R459); `SharedRecordTests.A31Header_IsByteEqualToTodays`, which still passes with both shared additions in place. Browser test: `AnImageInput_IsShownAsNotFillable_AndStartIsBlocked` (R369). Run: fail.
- [ ] **Step 2:** Move the pins; wire; change the earlier tests; regenerate goldens and read the diff. Full suite, then `.github/scripts/run-e2e.sh`. Commit and push.

### Task 4: The documents and the pull request

**Files:**
- Modify: `docs/customizable-workflow/engine-v32.md`; `docs/customizable-workflow/package-format-v32/index.md`; `docs/CONFIGURATION.md` (the native library and the worker's memory); `external/consultologist-package-format/package-format-v32.md`

- [ ] **Step 1:** Write the documents: what an image input can and cannot do in Milestone 40; the cleaning's six steps; the table of kinds and oddities; that a 16-bit picture is stored at 8 bits and a JPEG is encoded again with a small loss; the two hashes; the pixel limit and why pictures are cleaned one at a time; the deployment's size.
- [ ] **Step 2:** Export conformance and re-pin. Full build and suite; the browser suite; each check script. Open the pull request with the runbook's body. Under *Decisions made during build*: every sentence's wording, the library's version and licence as read, the build output's size, the peak memory of the largest fixture, and each earlier test changed.

---

## Not in this plan

- **Sending a picture to a model** (R458). It waits for the first agent that lists a media type.
- **Create's widget for an image** (Milestone 41; R183, R369).
- **Embedding a picture in a deliverable** (`input-kinds.md`: "comes later").
- **Other kinds:** TIFF as a file value, HEIC, WebP, GIF, DICOM.
- **Converting colour** (CMYK to RGB, a wide profile to sRGB).
- **The record's names, `leaves`, `equalsDefault`** (area 15; R407).

## Verification (end to end)

1. The build, the suite and the browser suite are green on the pushed head; `V31FrozenTests` passes with its hash unchanged; `SharedRecordTests.A31Header_IsByteEqualToTodays` passes; conformance is exported and its pin holds.
2. `EachFixture_CleansToItsPinnedHash` and `TheLimits_LeaveTheBytesAlone` pass.
3. The owner's, on dev: one fictional JPEG with planted EXIF data, stored on its side, sent by the API; the record shows two hashes that differ; the stored picture, downloaded within its seven days, is upright and holds nothing planted.

## Not verified while planning (the builder reports, and stops where noted)

- That areas 00 to 06 and the two plans before this one are built as their plans say; no V32 code exists.
- Ruled since (R476): a cleaned JPEG is written at quality 90, fixed.
- Ruled since (R477): a rerun carries over the earlier job's `uploadedSha256`.
- Ruled since (R1029): the uploaded hash is recorded once for each element of a list of images, beside that element's stored hash, which reads R456 onto lists. Task 3 already builds this (`InputOriginFact.UploadedSha256s`; `AListOfImages_HoldsEachElementsTwoHashes`).
- **Magick.NET on the Function App:** whether its native library loads on the Flex Consumption host, and whether 103 MB fits the plan's package limit. Not checked; see *Owner actions* 3.
- The x64 package's own licence text; it was read from the AnyCPU package of the same release.
- Whether Document Intelligence gives the same text for a cleaned JPEG as for the uploaded one. The engine never sends the uploaded one, so only the cleaned one's text exists.
- The service's own limit on a picture's dimensions for OCR (R183).
- Peak memory was measured on noise pictures, one day, one machine, with another process busy; the times are upper bounds.
- How `MagickImageInfo` behaves on each damaged fixture, and whether the area limit stops every lying header before memory is taken.
- Read 2027-01-02: `plan-08-entry-and-doors.md`'s closed list (its D8) is of words for an answer and already holds "an image", so D10 changes no list. Where `EmailInputs32` refuses an image is read from the built code.
- `FileIntake.KindOf`, `DocumentExtraction.RunGatedAsync` with `GatedParse<T>`, `GateWaitFor` and `InputOriginFact` are cited as plans 04, 05 and 07 give them. If the built code has one of them under another name or shape, that is a **block**: this plan adds no accessor to the gate of its own.
- **Where `MagickNET.Initialize` writes its configuration files.** As far as the planner knows it writes them to a folder of its own under the system's temporary folder, which is not `ImageIntake.TempFolder`; not run. The builder reports where they go. They hold the policy and nothing of a picture.
- Whether the peak working set is steady enough for the 50 MB bound of `APictureOverTheLimit_IsRefused_BeforeDecoding` on the build machine. The number is the reader's proposal; a bound the builder must raise is named in the pull request.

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
| The fifth read (2027-01-02) | findings 12.1 to 12.8 of the group's report, and 10.10 and 10.11: the wait for the gate of one is outside the clock, through `RunOneAtATimeAsync` over plan 05's `RunGatedAsync` (D4); `Clean` is synchronous with four reasons (D5); `FileIntakeResult`'s shape given, and one home for the pixel limit (D6); the uploaded hash travels in `InputOriginFact.UploadedSha256s`, in a second shared file with its pin (Task 3); a probe project, a temporary folder of the intake's own and a number for the memory test (Task 2); the conformance export (Task 4); D10's wording. From the report on plans 04 to 08: `FileIntake.KindOf` cited, with no value added. Area id `06d` (R1012) |
| The rulings after the fifth read (2027-01-02) | R1029: the uploaded hash is one for each element of a list of images. The plan already built it so; the ruling is now cited in the record's table, Task 3's Interfaces and its test, and listed as ruled |
