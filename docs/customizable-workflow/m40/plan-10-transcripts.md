# specVersion 32 transcripts Implementation Plan (Milestone 40, slice 1, area 06b: after area 06, first pull request of three)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-25 in planning. It is not approved.** A first draft held transcripts, spreadsheets and images in one plan. It was read by an independent reviewer; its twenty-six findings are applied, and the owner's rulings R444 to R475 are in place of the draft's open points. The section *Revisions* at the end lists what changed.

## Context

Slice 1 of specVersion 32 ends with three pull requests, placed after area 06 and before area 07 (`design-rulings.md`, R361, R372, R444, R445). They merge in this fixed order, since all three edit the same contract files and the same starter:

| Order | Plan | Holds |
|---|---|---|
| **1** | **this file** | **transcripts** |
| 2 | `plan-11-spreadsheets.md` | the spreadsheet door |
| 3 | `plan-12-images.md` | images |

This is the first. It also builds two things the second plan uses by name: the text hash of a value that is not text (R450), and Create's file drop on an input that is not a text input (R475).

- **A subtitle file** (`.vtt`, `.srt`) fills a `transcript` input as a list of turns. The library libse reads the container; the engine keeps 31's rule for the speaker, the cleaning and the turns (`input-kinds.md`, § Transcripts, "Reading the files"; R446).
- **An audio file** fills a `transcript` input through speech-to-text, where it is set up (R9; part 02 § 4).
- **`transcript_text`** is the rule-language operation that turns the list into text for a model (R14; E10).
- **Rewriter step 34** turns a 31 input with `channel: transcript` into a `transcript` input and a node that flattens it (R5, R150, R465).

The format is named `transcript`. `transcript_text` is the operation. The two names are not the same thing.

The build is run by factoryctl as area `06b` of build `m40`, on branch `m40-area-06b`, into `m40-build` (R1012: area 06's plan is `plan-09-locale.md`; this is the second plan after it, and the two that follow are `06c` and `06d`). The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a 32 package takes a transcript as turns with their speakers and times; a 31 package with a plain-text transcript input is rewritten without asking; and no turn's words, no speaker's name and no file's name leaves the places the rulings allow.

**Architecture:** the reader sits in the Api, `src/Consultologist.Api/V32/Convert/`, beside area 04's Word reader, because the format library is referenced by the Web (`plan-05-converter-word.md`). The `transcript` format is a catalogue file. `transcript_text` is an operation of the V32 rule language, in the format library, with no library behind it. New pieces are written and tested before anything calls them; one switch task then wires them into the V32 starter, publish and the rewriter (R331, R332). The shared extractor (`src/Consultologist.Api/Documents/`) changes in one ruled place: a cue gains optional times (R449).

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright.

| Library | Version | Licence, read from its package | Use |
|---|---|---|---|
| libse (Subtitle Edit) | 5.4.0, the version measured (R446) | MIT | reads the WebVTT and SubRip container |
| UTF.Unknown | 2.8.0, a dependency of libse | MPL 1.1; accepted (R464) | not called by this plan's code |
| SkiaSharp | 3.119.4, a dependency of libse | MIT | **its native files are left out of the build** (R464), by excluding its two `NativeAssets` packages (Task 2); not called |
| `Azure.AI.Speech.Transcription` | 1.0.0, already there (`Directory.Packages.props:46`) | not read | speech-to-text, as today |

**Spec:** `docs/customizable-workflow/m40/design-32/02-formats-and-inputs.md` §§ 2.5 to 2.7 and 4; `03-rule-language.md` § 4.5; `08-record-and-patient-data.md` §§ 3, 4 and 7.2; `09-migration-and-switch.md` § 4 (step 34); `input-kinds.md`, § Transcripts; `design-rulings.md`, R5, R8, R9, R14, R34, R50, R150, R180, R181, R245, R325, R326, R361, R444 to R450, R460, R464 to R467, R475; `open-decisions-proposals.md`, E10.

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes; `tests/V31FrozenTests.cs` holds it.
- **Shared code keeps 31's behaviour, with one ruled exception.** `src/Consultologist.Api/Documents/` is used by 5 to 31. R449: `TranscriptCue` gains optional start and end times, for every spec version. They are optional members; 31's renderer ignores them, and a test pins that a job below 32 gets today's text and today's `textSha256`.
- **32 stays a preview**, admitted only through `WorkflowPackages__PreviewSpecVersions`.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.
- **Fictional inputs only.** Every transcript in a test is invented. Tests call no live service: speech-to-text is a substitute.
- **No secret in the repository.**
- **Nothing of a turn's words, a speaker's name or a file's name is in a log, telemetry, Durable history, an exception's message or an answer to an email** (R96). libse is given a constant name, never the file's (D3). A log line holds counts and a duration.
- **The subtitle reader runs under the shared parse gate and its clock:** `ParseGate` (four slots) and the 20-second limit (`Documents/DocumentExtraction.cs:150,210`), on a worker of one core and 2,048 MB (`docs/CONFIGURATION.md:520`), reached through `DocumentExtraction.RunGatedAsync` (`plan-05-converter-word.md`; D13). The call to speech-to-text is outside both, as at 31 (D5).
- **One file of an earlier area is changed.** `src/Consultologist.PackageFormat/Migration32/ExtractSteps.cs` is area 03's (steps 33a and 33b) and is changed in Task 6 (D11). It is 32's own code; no version below 32 runs it. `DocumentExtraction.RunGatedAsync` is plan 05's and is only called here, not changed.
- **Storage stays 13.** No record member is added here; the row is area 05's.

## What is built, and what is not

| Thing | At 31, and after areas 03 to 06 (read) | After this plan | Ruling |
|---|---|---|---|
| The `transcript` format | none | a catalogue format: a list of turns, each `{ speaker, text, start_ms, end_ms }`, all four always written, no others | part 02 § 4; R8 |
| A `.vtt` or `.srt` file on a `transcript` input | no such input | turns: libse reads the cues; the engine's rule gives the speaker, the cleaning and the merge | `input-kinds.md`, "Reading the files"; R446 |
| A turn spread over several cues | joined with one space (`Documents/TranscriptTurns.cs:314`) | the same; its `start_ms` is its first cue's start and its `end_ms` its last cue's end | R447 |
| A corrupt file | refused (`TranscriptTurns.cs:86-101`) | refused when libse returns fewer cues than the file has timing lines, a cue has a negative time, or a cue's text holds a blank line | `input-kinds.md` |
| A file with no cues | refused as `empty` | refused as empty, as at 31. libse returns no cue for a file that is only a `WEBVTT` header (probe) | finding 11 |
| A transcript file on a text input | accepted and flattened; area 05 gives it a row "as at 31" (`plan-07-extraction-rows.md`, Task 2's table of rows, the two rows for a `.vtt` or `.srt` file and for an audio file on a text input) | refused, with a sentence pointing to a `transcript` input (D14) | part 02 § 2.7; R1092 |
| Text typed into a `transcript` input | no such input | each line that is not blank is one turn; a `Name:` prefix is the speaker; times are `null`; lines are not merged. Origin `typed`, no extraction row | part 02 § 4; R467; D7 |
| A typed list of turns | | taken as it is, where it fits the format; origin `typed` | part 02 § 4 |
| An audio file on a `transcript` input | on a text input: transcribed where `SpeechToText__Endpoint` is set, then flattened (`Documents/DocumentExtraction.cs:383-418`) | the V32 starter calls speech-to-text itself and builds turns with times (D5) | R9, R449 |
| The shared cue | `TranscriptCue(Speaker, Text)`, a positional record struct (`TranscriptTurns.cs:15`) | gains optional `StartMs` and `EndMs`, filled from the service's `OffsetMilliseconds` and `DurationMilliseconds`, for every version | R449 |
| A transcript's character count | | the sum of its turns' texts, against `fileCharacters` (256 KiB) | R448 |
| `transcript_text(x)` | none | a custom operation, version `1.0.0`: one `Speaker: text` line for each turn, `\r\n` between turns; `null` on `null`; `""` on an empty list; a turn with no speaker is its text alone | R14; E10; part 03 § 4.5 |
| `channel: transcript` | a text input's or a list of text's channel (`V31/SourceTypes.cs:37-38`, S02-043); kept by area 03 with `extract: null` and a hand-edit notice (`plan-04-file-inputs.md`, D7) | gone: publish refuses the value | part 02 § 2.5; R5 |
| Rewriter step 34 | not built | a plain-text input with the channel becomes a `transcript` input and a node `<input id>_text`; a list or a `markdown_block` input gets a hand-edit notice | R5, R150, R465 |
| The extraction row of a transcript file | none | area 05's row (D8) | R181, R450, R466 |
| A row's `textHash` | "the SHA-256 of the extracted text" (`plan-07-extraction-rows.md`) | for a value that is not text: the SHA-256 of the value's canonical JSON, the bytes `effectiveInputHash` 8 takes | R450 |
| The input's origin | `transcript` | `document`; a 32 job never writes `transcript` | R180 |
| Model-derived | | a `transcript` input is, whatever a job sent | R50 |
| What is kept | | turns and speakers are dropped with the job's inputs after seven days; the row's hash and counts are kept for life | R34; part 08 § 7.2 |
| Create | a transcript input is a text box with a file drop (`Consults.razor:620-635,5289-5362`) | a 32 `transcript` input shows the same box and drop; a dropped file is sent as the file itself, with no call to the shared preview | R460, R475 |

### An extraction row for a transcript

Members are those of `plan-07-extraction-rows.md`, *An extraction row, member by member*.

| Route | `method` | `parser` | `service` | `pages` | counts | `gateMinPercent` | `textHash` |
|---|---|---|---|---|---|---|---|
| a `.vtt` or `.srt` file | `engine` | libse and `5.4.0` | `null` | `[]` | all 0 | `null` | of the turns' canonical JSON (R450) |
| an audio file | `service` | `null` | `{ name: "speech", version }`: the name `speech` and the client library's version, which is the service result's `ExtractorId` (`speech/<version>[+commit]`, `AzureSpeechToText.cs:34-35`) with the name before the `/` and the version after it, a `+commit` dropped, as 31's `ExtractionSteps.Split` reads an extractor id (R1017) | `[]` | all 0 | the speech gate's minimum in force, `null` where the gate is off (R466) | the same |

`converter` is `null`, `bestEffort` is `false`, `textLayerDiffers` is `null`, `reproducible` is `true` on both. 31 records no step for a recording (`ExtractionSteps.cs`, its summary: a transcription "is neither a parse nor OCR, so it records neither"), and the service reports no model version here, so the audio row holds no more than R1017 names.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The reader is `src/Consultologist.Api/V32/Convert/TranscriptReader.cs`, with `TranscriptTurns32.cs` and `AudioTranscripts32.cs`. No package is added to `Consultologist.PackageFormat.csproj`. | `plan-05-converter-word.md` |
| D2 | `formats/transcript.json` goes in the agents catalogue, `external/consultologist-agents/agents/v32/formats/`, beside `document` and `image`. Its `title`s are written from the ids. | part 02 § 1; R322 |
| D3 | libse is called so: the file's bytes are decoded by the shared `TextDocumentDecoder.Decode`; the text is split into lines; the lines go to the format's `LoadSubtitle` with the constant name `"transcript"`. libse's own file loader and its encoding detection are never called. The syntax (WebVTT or SubRip) comes from `VttDocumentExtractor.Matches` and `SrtDocumentExtractor.Matches`, reused. | finding 6 |
| D4 | The speaker rule, the cleaning and the merge are 31's (`Documents/TranscriptTurns.cs`), copied into `TranscriptTurns32.cs` and changed only to keep each turn's first start and last end. The corrupt check counts timing lines with 31's own pattern (`TranscriptTurns.TimingLine`, `:51`), reused. The shared file's rule is not changed. | `input-kinds.md`; R447 |
| D5 | **Audio.** The shared edge returns flattened text only (`DocumentExtraction.cs:405-418`), so `AudioTranscripts32.ReadAsync` calls `ISpeechToText` itself, outside the parse gate and its 20-second clock, as the shared edge does (`DocumentExtraction.cs`, the comment above the audio branch); the speech reader keeps its own clock (`SpeechToText__TimeoutSeconds`, 120 by default). It repeats what the shared edge does around the call: the confidence gate, and the outcomes `TooLong`, `Empty`, `Busy` and `Unavailable` (the service's fault or time-out; 31's outcome `stt-unavailable`), each with 31's sentence. It then applies R448's character limit. It builds turns with 31's merge and the cue's times, and returns the service result's `ExtractorId` for the row (R1017). | finding 9; R448, R449, R1017 |
| D6 | `TranscriptCue` gains two optional members at the end, `long? StartMs = null` and `long? EndMs = null`. `AzureSpeechToText` fills them from `OffsetMilliseconds` and `OffsetMilliseconds + DurationMilliseconds`. `TranscriptTurns.Render` is not changed. The only reader of a cue is `DocumentExtraction.cs:383-412`. | R449; finding 10 |
| D7 | **A typed string.** Split on line ends; a blank line is dropped (R467); each other line is one turn, trimmed at both ends; a `Name:` prefix by 31's speaker pattern is the speaker; lines of one speaker are not merged. A migrated package's typed text can then differ from 31's flattened text in its blank lines only; the documents of Task 7 say so. | part 02 § 4; R467; plan for "not merged" and "trimmed" |
| D8 | `ExtractionRows.TextHashOf(JsonNode value)` gives a row's `textHash` for a value that is not a string: the SHA-256 of its canonical JSON. `ExtractionRows.Build` takes it for a transcript; the second plan uses it for rows. The contract's words on `textHash` change with it. | R450 |
| D9 | `transcript_text` is written in `V32/JsonLogicFunctions.cs` (Task 4). In Task 6 it joins `V32/JsonLogicOperations.All` as `Custom("transcript_text", 1, 1)`, added last, under the one shared `OperationVersion`, `"1.0.0"`; `ResolveCompiler.Requires`, `LockCompiler` and `Run/VersionsRan` read that list, so it is in `requires.operations` when used. The contract's `operations` gains it last too, since `JsonLogicOperationsTests` holds the two lists equal in order; S03-006's list of allowed operations is built from the list, so that sentence's text changes. `lock.json` keeps its shape. | E10; part 03 § 4.5; R277 |
| D10 | **Step 34** runs after step 33d and before 33a (`plan-08-entry-and-doors.md`, D1). It acts on an input whose format is `plaintext`, not a list, with `channel: transcript`: the input becomes `{ "$ref": "transcript" }` with `"extract": { "format": "transcript", "ocr": false }` and `"channel": null`; a `computed` node `<input id>_text` is added, format `plaintext`, expression `{ "transcript_text": [ { "var": "input.<id>.value" } ] }`; each read of the input in a rule or a template is pointed at the node, keeping the member it read: `input.<id>.value` becomes `node.<id>_text.value` and `input.<id>.content` becomes `node.<id>_text.content` (a text input is read either way, S03-015, and 31's own rewriter writes `.content` for text); one notice names the node and the count of reads moved. The node's derived members are worked out by the derived-members step (`DerivedStep`, `plan-02-renames.md`, D8), as publish derives them. That step runs after step 34: step 34 and its neighbours stand after 37a and before the rewriter's tail, which is `DerivedStep`, 59a, 59b and the write (R960; `plan-08-entry-and-doors.md`, D1, as corrected). Under the earlier wording of `plan-08` D1 step 34 would have run after `DerivedStep`, and this node would have had no derived members. A taken id is a hand edit. An optional input gives the node `null`, which `transcript_text` passes on: `transcript_text` types as `plaintext`, nullable where its operand is, as `lower` and `trim` are (`V31/ExpressionChecker.Operations.cs`, its summary), and for an optional input the node's `format` is written `{ "anyOf": [ { "$ref": "plaintext" }, { "type": "null" } ] }`, the one way a nullable reference is written (part 02, "Nullable is written one way"). For a required input it is `{ "$ref": "plaintext" }`. | R150, R325, R326 |
| D11 | Step 34 on any other shape (a list of text, or a `markdown_block` input) sets `"channel": null`, writes `"extract": null` on the input itself, leaves it a text input, and writes a hand-edit notice. It replaces area 03's notice. **Steps 33a and 33b run after step 34** and tell a transcript input by its channel, which step 34 has by then set to `null`. So both are changed in Task 6 to leave any input that already holds an `extract` member (`Migration32/ExtractSteps.cs`): 33b does not write `null` over D10's `{ "format": "transcript", "ocr": false }`, and 33a does not give this row's input an `ocr: true` extraction. No fixture has the channel; three conformance manifests do, on `markdown_block`. | R465 |
| D12 | **Create.** `InputShape` gains a branch for the catalogue id of `transcript`: it is drawn as 31 draws a transcript input, a text box with a file drop. For a 32 package the drop does not call the shared preview (`Consults.razor:3703`); the file's bytes travel in `InputFiles` as they do today (`:4134-4144`). Typed text is sent as a string (D7). The branch is taken only for a 32 package; `A31TranscriptInput_IsDrawnAndSentAsBefore` pins 31. The second plan reuses the drop by the name `FileDrop32`. | R460, R475; finding 26 |
| D13 | The subtitle reader takes a slot of `ParseGate` and is stopped by its 20-second clock. `ParseGate` is private (`DocumentExtraction.cs:210`), so the V32 starter runs `TranscriptReader.Read` through plan 05's accessor, `DocumentExtraction.RunGatedAsync<T>(Func<T> parse, TimeSpan gateWait, CancellationToken ct)` (`plan-05-converter-word.md`), with the wait `ConsultGenerationJobStarter.GateWaitFor(origin)`, as plan 05's D9 has it. A wait that runs out is the shared `busy` outcome; a stop at the clock is the accessor's `timed-out`, the shared outcome; each with 31's sentence. The audio route holds no parse slot while the service is called (D5). | finding 4 |
| D14 | New refusal sentences and notices are drafts until slice 6's review, each listed in the pull request: a transcript file on a text input; `channel: transcript` at 32; step 34's two notices. **The first is the draft ruled 2027-01-02 (R1092):** "<input id> takes text, and this file is a transcript. Send it under <transcript input id> instead." `<input id>` is the id of the text input the file was sent for, and `<transcript input id>` the id of the package's `transcript` input; each is an id, never a title (R1068). The V32 starter, which refuses the file before the delegate is called (Task 6), holds both. No ruling says what is written where the package has no `transcript` input or more than one; the builder drafts that and reports it in the pull request. | K44; R1068, R1092; plan |
| D15 | The switch is one task (Task 6). | R331, R332 |

## Owner actions (not tasks)

1. Approve the plan once it is on `main`: `sudo factoryctl add area m40 06b`, then `sudo factoryctl add plan m40 06b <this file's path>` (R1012).
2. Create the area's issue (`M40 build, area 06b: transcripts`, label `m40-area`).
3. Merge this pull request before the spreadsheets plan's is opened.
4. After the merge: deploy dev and send one fictional `.vtt` file by the API to a package with a `transcript` input; read the record's turns and its row.

## Review Focus

1. **Speech dropped or given to the wrong speaker** → `TranscriptReaderTests.EachMalformedFixture_IsRefusedAsCorrupt` (fewer cues than timing lines; a negative time; a blank line in a cue) and `TheTurns_OfEveryFixture_AreThe31Turns_WithTimes` (Task 2).
2. **A name or a word in a log** → `TranscriptReaderTests.NoLogLine_HoldsAMarkerWord_OrTheFilesName`: a fixture with a marker word in a cue and a marker file name; no captured log line, exception message or refusal holds either (Tasks 2 and 6).
3. **31 changed by the shared cue** → `SharedCueTests.A31Job_GetsTodaysText_AndTodaysTextSha256` on a stored fixture answer (Task 3).
4. **A 31 package's transcript reads left pointing at a list** → `RewriterTests.Step34_MovesEveryRead_ToTheNewNode`, and a raised inline package that publishes and renders the flattened text in its prompt (Tasks 4 and 6).
5. **A file flattened by Create before it is sent** → `Create32E2ETests.ADroppedVtt_IsSentAsTheFile_AndNoPreviewIsCalled` (Task 5).

---

### Task 1: Contracts, pushed and not pinned

**Files (submodules, on their `m40-build`):**
- `external/consultologist-agents/agents/v32/formats/transcript.json` (D2); `scripts/check-v32.py`
- `external/consultologist-package-format/v32/`: `constants.json` (`channels` without `transcript`, v31 lines 102 to 107; the operation `transcript_text` `1.0.0`, the last member of `operations`, D9); `schemas/manifest.schema.json` (`source.channel` without `transcript`); `schemas/resolve.schema.json` (`requires.operations`); `schemas/test.schema.json` (a test may pin a list of turns as an input's value, part 02 § 2.6); `sentences.json` (S02-042's list of channels; D14's drafts); the conformance vectors for S02-042 and S02-043 rewritten for 32; `scripts/check-v32.py`
- `external/consultologist-provenance/`: `provenance-record.md` (a transcript's row; `textHash` for a value that is not text, R450; audio's gate in `gateMinPercent`, R466), `hash-definitions.md` (what `effectiveInputHash` 8 takes for a list of turns)

- [ ] **Step 1:** Edit; run each repository's check script; commit and push each `m40-build`. List the commits for the pull request.
- [ ] **Step 2:** Do not move a pin. Run the suite to show it is unchanged. Nothing is committed in this repository.

### Task 2: The transcript reader, written and not yet called

**Files:**
- Modify: `Directory.Packages.props` (libse 5.4.0); `Directory.Packages.props` also (`SkiaSharp.NativeAssets.Win32` and `SkiaSharp.NativeAssets.macOS`, each at 3.119.4); `src/Consultologist.Api/Consultologist.Api.csproj` (the reference to libse; and direct references to `SkiaSharp.NativeAssets.Win32` and `SkiaSharp.NativeAssets.macOS`, each with `ExcludeAssets="all"`, which is what keeps `libSkiaSharp` out of the output. `SkiaSharp` 3.119.4 holds no native file of its own; they are in those two packages, its dependencies. Measured 2027-01-02: excluding `native` on `SkiaSharp` itself leaves `runtimes/win-x64/native/libSkiaSharp.dll`, `osx/native/libSkiaSharp.dylib` and two more in the output)
- Create: `src/Consultologist.Api/V32/Convert/TranscriptReader.cs`, `TranscriptTurns32.cs`; `tests/V32Convert/TranscriptReaderTests.cs`; `tests/Fixtures/Transcripts/` (the inputs of `tests/DocumentExtractionTests.cs`, `scripts/fixtures/meeting.vtt`, and the ten probe files, each written as a fictional file)

**Interfaces:**
- Produces: `TranscriptReader.Read(byte[] bytes) : TranscriptRead`, where `TranscriptRead` is `Turns(IReadOnlyList<Turn>)`, `Corrupt`, `Empty` or `NotATranscript`; `Turn(string? Speaker, string Text, long? StartMs, long? EndMs)`; `TranscriptReader.FromTypedText(string text) : IReadOnlyList<Turn>` (D7); `TranscriptReader.Parser : (string Name, string Version)`, `("libse", "5.4.0")`; `TranscriptReader.Characters(IReadOnlyList<Turn>) : int` (R448).

- [ ] **Step 1:** Tests.
  - The two of *Review Focus* 1, and *Review Focus* 2.
  - `ATurn_StartsAtItsFirstCue_AndEndsAtItsLast`; `ConsecutiveCuesOfOneSpeaker_Merge_WithOneSpace` (R447); `UnlabelledCues_BreakAtASentencesEnd`; `Times_AreWholeMilliseconds`; `AVoiceTag_AndANamePrefix_GiveTheSpeaker`.
  - The probe's facts: `AnEmptyCue_IsKept`; `TimesPast24Hours_AndPast100Hours_Parse`; `AVoiceTagLeftInACuesText_IsRemovedByTheEnginesCleaning`; `CuesStayInFileOrder` (a merged turn whose `start_ms` is after its `end_ms` is written as it is); `ACueWithTwoVoices_GivesTwoTurns_WithEqualTimes`; `ANoteHoldingATimingLine_IsRefusedAsCorrupt` (31 accepted it; listed as a difference).
  - Part 02 § 4's two accepted differences from 31, so that neither is taken for a fault: `AnEscapedTag_IsRemoved_WhereThe31RuleKeptIt` (a cue holding `&lt;b&gt;` gives a turn without it) and `CueSettings_DoNotShowInATurnsText`.
  - `AFileWithNoCues_IsEmpty`; `AFileThatIsNeither_IsNotATranscript`.
  - `Text_IsInTheStoredForm` (`\r\n`, area 02); `Characters_IsTheSumOfTheTurnsTexts` (R448).
  - `TypedText_EachLineIsATurn_WithNullTimes`; `TypedText_BlankLinesAreDropped` (R467); `TypedText_LinesOfOneSpeaker_AreNotMerged` (D7).
  - `Parsing_Works_WithNoSkiaSharpNativeFile`: the test's output folder holds no `libSkiaSharp` file, and every fixture still reads (R464). A failure is a **block**.
  - `TheReader_NeverCallsLibsesFileLoader`: the test gives bytes with no file on disk, and a fixture in Windows-1252 is read as `TextDocumentDecoder` reads it (D3).
  Run: fail.
- [ ] **Step 2:** Implement (D3, D4). Run `dotnet restore`; a downgrade warning is a **block**.
- [ ] **Step 3:** Full suite. Commit and push.

### Task 3: The shared cue's times, the audio reader and the text hash

Nothing here is called by a 32 start. The shared cue's two members are live from this task, for every version.

**Files:**
- Modify, shared: `src/Consultologist.Api/Documents/TranscriptTurns.cs` (`:15`, D6), `AzureSpeechToText.cs` (`:131-154`, the two members filled)
- Modify: `src/Consultologist.PackageFormat/V32/Run/ExtractionRows.cs` (`TextHashOf`, D8)
- Create: `src/Consultologist.Api/V32/Convert/AudioTranscripts32.cs`; `tests/SharedCueTests.cs`; `tests/V32Convert/AudioTranscriptsTests.cs`; `tests/V32Run/TextHashOfTests.cs`

**Interfaces:**
- Produces: `AudioTranscripts32.ReadAsync(byte[] bytes, string mediaType, ISpeechToText speech, double? minConfidence, CancellationToken ct) : Task<AudioRead>`, where `AudioRead` is `Turns(IReadOnlyList<Turn>, double? GateMinPercent, string ExtractorId)`, `LowConfidence`, `TooLong`, `Empty`, `Busy`, `Unavailable`, `NotSetUp` or `OverTheCharacterLimit`; `ReadAsync` takes no parse slot and sets no clock of its own (D5); `ExtractionRows.TextHashOf(JsonNode value) : string`.

- [ ] **Step 1:** Tests. *Review Focus* 3; `ACue_HasItsTimes_FromOffsetAndDuration`; `Render_IgnoresTimes` (31's text for cues with and without times is equal). `AudioTranscriptsTests`: `Turns_HaveTheCuesTimes`; one test for each of `LowConfidence`, `TooLong`, `Empty`, `Busy`, `Unavailable` (the substitute answers `SpeechToTextStatus.Unavailable`; 31's outcome `stt-unavailable`) and `NotSetUp`, each asserting 31's outcome and sentence id; `TheExtractorId_IsReturned_ForTheRow` (R1017); `OverTheCharacterLimit_IsRefused` (R448); `TheGate_IsReturned_ForTheRow` (R466); `NoLogLine_HoldsAMarkerWord`. `TextHashOfTests`: `IsTheHashOfTheCanonicalJson`; `EqualsWhatEffectiveInputHash8Takes_ForAListOfTurns` (R450). Run: fail.
- [ ] **Step 2:** Implement (D5, D6, D8).
- [ ] **Step 3:** Full suite. Commit and push.

### Task 4: `transcript_text` and step 34, not yet wired

**Files:**
- Modify: `src/Consultologist.PackageFormat/V32/JsonLogicFunctions.cs` (the function, not yet in the list publish allows)
- Create: `src/Consultologist.PackageFormat/Migration32/TranscriptStep.cs`; `tests/V32Logic/TranscriptTextTests.cs`; `tests/V32Renames/RewriterTests.Transcripts.cs`

- [ ] **Step 1:** Tests. `TranscriptTextTests`: `OneLineForEachTurn_JoinedWithCrLf` (R14); `ATurnWithNoSpeaker_IsItsTextAlone`; `Null_GivesNull`; `AnEmptyList_GivesAnEmptyString` (E10). `RewriterTests`: `Step34_MakesATranscriptInput` (`extract` `{ transcript, false }`, `channel` `null`); `Step34_AddsTheNode_NamedFromTheInput` (R150); *Review Focus* 4; `Step34_ATakenId_IsAHandEdit`; `Step34_WritesOneNotice_WithTheNodeAndTheCount`; `Step34_OnAList_AndOnMarkdownBlock_IsAHandEdit_AndLeavesATextInput` (R465, D11); `Step34_AnOptionalInput_GivesANodeThatPassesNullOn` (the node's `format` is D10's `anyOf`); `Step34_KeepsTheMemberARead_Read` (a `.value` read and a `.content` read each keep their member, D10). Each test here runs the step alone; the two tests that need the step in the rewriter's list and publish's derivation are in Task 6. Run: fail.
- [ ] **Step 2:** Implement (D9, D10, D11). Full suite. Commit and push.

### Task 5: Create's drop for a transcript input

Web only. A 32 package with a `transcript` input does not publish until Task 6, so the tests use fixture descriptions.

**Files:**
- Modify: `src/Consultologist.Web/Services/Workflow/V31/InputShape.cs` (the branch of D12); `src/Consultologist.Web/Pages/Consults.razor` (`:620-635`, `:3703`, `:5548-5549`: the drop on a 32 `transcript` input, with no preview call); a small shared piece `src/Consultologist.Web/Shared/Create31/FileDrop32.razor` holding the drop's 32 behaviour
- Modify: `tests/Consultologist.Web.E2E.Tests/Fixtures32.cs`, `Create32E2ETests.cs`; `tests/Consultologist.Web.Tests/`

**Interfaces:**
- Produces: the component `FileDrop32`, used by `plan-11-spreadsheets.md` by this name. Parameters: `InputId : string` (the input the file is for); `Accept : string` (the file picker's `accept` list; here `.vtt,.srt` and the audio types 31's drop offers); `Disabled : bool`; `OnFile : EventCallback<IBrowserFile>`, raised once for a dropped or picked file. It reads no bytes and calls no endpoint: the page puts the file in `InputFiles` as it does today (D12).

- [ ] **Step 1:** Tests. *Review Focus* 5; `ATranscriptInput_At32_ShowsATextBoxAndADrop`; `TypedText_IsSentAsAString`; `A31TranscriptInput_IsDrawnAndSentAsBefore` (the preview is called, the text is sent); render tests of the first and the last. Run: fail.
- [ ] **Step 2:** Make the change. Full suite and `.github/scripts/run-e2e.sh`. Commit and push.

### Task 6: The switch

**Files:**
- Modify: the three pins; `V32/SourceTypes.cs` (`transcript` leaves the channels); `V32/JsonLogicOperations.cs` (`transcript_text`, one operand, added last, D9); `V32/ExpressionChecker.Operations.cs` (`transcript_text` allowed, its operand a `transcript`, its result `plaintext`, nullable where its operand is, D10); `V32/ResolveCompiler.Requires.cs` (`requires.operations`); `V32/SourceDerived.Flags.cs` (a `transcript` input is model-derived, R50); `V32/Publish/PackageTestFile.cs` (a test's pinned turns); `src/Consultologist.Api/V32/V32JobStarter.cs` (before the delegate's call, `plan-04-file-inputs.md`, D19: a file is a subtitle where the shared `VttDocumentExtractor.Matches` or `SrtDocumentExtractor.Matches` holds, and a recording where `AudioDocumentExtractor.Matches` holds; `FileIntake.KindOf` gains no word and `FileIntake.cs` is not changed (`plan-04`, D22). On a `transcript` input a subtitle goes to `TranscriptReader.Read` through `DocumentExtraction.RunGatedAsync` with the wait `ConsultGenerationJobStarter.GateWaitFor(origin)`, D13; a recording goes to `AudioTranscripts32.ReadAsync`, outside the gate, D5; the file is left out of the request handed to the delegate. On a text input a subtitle or a recording is refused before the delegate is called; typed values by D7; R448's limit); `src/Consultologist.Api/V32/ExtractionFactsOf.cs` and `PackageFormat/V32/Run/ExtractionRows.cs` (the two rows of the table above); `WorkflowPackageMigration31To32.cs` (step 34 by D10 and D11; area 03's notice for `channel: transcript` removed); `src/Consultologist.PackageFormat/Migration32/ExtractSteps.cs` (steps 33a and 33b leave an input that already holds an `extract` member, D11); `tests/V32ContractsTests.cs`; `tests/V32Renames/RewriterTests.Transcripts.cs` and `RewriterTests.Extract.cs` (the tests below); test packages and goldens
- Create: `tests/V32Engine/TranscriptInputTests.cs`

**Earlier plans' tests that flip here**, each changed in this task and named in the pull request:
- `plan-04-file-inputs.md`'s rewriter test of a `channel: transcript` input (`ATranscriptChannel_…`, D7): it now asserts step 34's result.
- `plan-07-extraction-rows.md`'s two route tests, "a `.vtt` or `.srt` file on a text input, as at 31" and "an audio file on a text input, as at 31" (its Task 2's table of rows): each now asserts a refusal, and the rows are asserted on a `transcript` input.
- `plan-08-entry-and-doors.md`'s statement "a transcript file on a text input is unchanged": its test, where one exists, asserts the refusal.

- [ ] **Step 1:** Tests: `AVttFile_FillsATranscriptInput_AsTurns`; `ATranscriptFile_OnATextInput_IsRefused_WithItsSentence` (D14's ruled wording, with the text input's id and the `transcript` input's id in it; R1092); `AnAudioFile_OnATextInput_IsRefused_At32` (part 02 § 2.7); `ChannelTranscript_IsRefusedAtPublish`; `ATranscriptFile_HasItsRow` and `AnAudioFile_HasItsRow` (each column of the table; `service` is `speech` and the version of the substitute's `ExtractorId`, R1017); `TypedTurns_AndTypedText_HaveNoRow`; `TheOrigin_IsDocument_NeverTranscript` (R180); `ATranscriptInput_IsModelDerived`; `TranscriptText_IsListedInRequiresOperations_WhenUsed`; `ARaised31Package_SendsItsAgentsTheFlattenedText`; `AnAudioFile_FillsATranscriptInput_WhenSpeechIsSetUp_AndIsRefusedOtherwise`; `ATranscriptOverTheCharacterLimit_IsRefused` (R448); `TheSubtitleReader_TakesAParseSlot_AndStopsAtTheClock` (D13: with every slot held the start answers `busy`; a parse held past the clock answers `timed-out`); `TheAudioRoute_HoldsNoParseSlot_WhileTheServiceIsCalled` (with every slot held, an audio file is still read; a substitute service that answers after more than the parse clock is not stopped by it) (D5); `AnAudioFile_WhenTheServiceIsUnavailable_IsRefused_WithItsSentence`; `ATest_PinsATranscriptInputsValue` (R245); `TurnsAndSpeakers_AreDroppedWithTheJobsInputs` (R34). The rewriter, moved here from Task 4 since they need the step in `Steps` and publish's derivation: `Step34_RunsAfter33d_AndBefore33a_AndBeforeTheDerivedStep`; `TheNodesDerivedMembers_AreThosePublishDerives` (R326); and new: `Steps33aAnd33b_LeaveAnInputThatHoldsExtract` (on `null` and on an object; an input with no `extract` member is written as before, and area 03's fixture counts 40, 37 and none stand); `AfterTheWholeRewriter_Step34sExtract_Stands` (a plain-text input with the channel ends with `{ "format": "transcript", "ocr": false }`, and a list with the channel ends with `"extract": null`, D11); `TranscriptText_OfANullableOperand_IsNullable`; and `ARaised31Package_WithAnOptionalTranscriptInput_Publishes_AndRunsWithNone` (the node is `null` and its readers get `null`, D10). Run: fail.
- [ ] **Step 2:** Move the pins; wire; change the three earlier tests; regenerate goldens and read the diff. Full suite, then `.github/scripts/run-e2e.sh`. Commit and push.

### Task 7: The documents and the pull request

**Files:**
- Modify: `docs/customizable-workflow/engine-v32.md`; `docs/customizable-workflow/package-format-v32/index.md`; `external/consultologist-package-format/package-format-v32.md`

- [ ] **Step 1:** Write the documents: the format and the operation; libse, its version and its two dependencies; the differences from 31's transcript text (a `NOTE` holding a timing line is corrupt; typed blank lines are dropped; a transcript file on a text input is refused; and part 02 § 4's two accepted ones: a spoken `&lt;b&gt;` is decoded before the tags are stripped, so it is removed where 31 kept the characters, and cue settings reach the cleaning in a form it removes, so nothing shows); what is kept and for how long; that the spreadsheets and images plans follow.
- [ ] **Step 2:** Export conformance and re-pin (Task 1 wrote the S02-042 and S02-043 vectors by hand, and `RefusalPackagesTests.ThePinnedSuite_IsWhatTheCheckerSays` holds the pin to what the engine says). Full build and suite; the browser suite; each check script. Open the pull request with the runbook's body. Under *Decisions made during build*: every sentence's and notice's wording, libse's version, the result of the SkiaSharp test, and each earlier test changed.

---

## Not in this plan

- **The spreadsheet door** and **images**: the next two plans (R445).
- **A widget for turns on Create** (Milestone 41; R183). Create offers 31's text box and drop.
- **A recording as an upload** (#1566, a later milestone).
- **The rule language's other operations** (area 11), `first` and `last` among them, with which a rule reaches one turn.
- **The record's names, `leaves`, `equalsDefault`** (area 15; R407).

## Verification (end to end)

1. The build, the suite and the browser suite are green on the pushed head; `V31FrozenTests` passes with its hash unchanged; `SharedCueTests` passes.
2. `scripts/migrate-workflow-package.cs --to 32` on an inline 31 package with a plain-text `channel: transcript` input gives a package that `check-workflow-package-v32.cs` passes, with the node `<input id>_text`.
3. The owner's, on dev: one fictional `.vtt` file sent by the API; the record shows turns with times and one row whose `parser` is libse.

## Not verified while planning (the builder reports, and stops where noted)

- That areas 00 to 06 are built as their plans say; no V32 code exists. File names under `V32/` are those the earlier plans give.
- Verified since (the fifth read, measured on Linux 2027-01-02): with the two `SkiaSharp.NativeAssets` packages excluded as Task 2 says, the output holds no `libSkiaSharp` file, and libse 5.4.0 still parses a WebVTT and a SubRip text (`new WebVTT().LoadSubtitle(subtitle, lines, "transcript")`, three cues with their times; `new SubRip()` the same). Two small texts were run, not the fixtures; `Parsing_Works_WithNoSkiaSharpNativeFile` holds it over every fixture, and a failure is a **block**.
- **Audio on a text input at 32.** Part 02 § 2.7 was read by the reviewer as implying a refusal; the plan follows that. If § 2.7 says otherwise when the builder reads it, that is a **block**.
- libse's format classes are `WebVTT` and `SubRip`, and the call is `LoadSubtitle(subtitle, lines, "transcript")` (run by the fifth read); D3 states the rule the call must keep.
- Verified since (the fifth read): custom operations are the `Custom(…)` entries of `V31/JsonLogicOperations.All` (`:27-68`), with one shared `OperationVersion = "1.0.0"`; `ResolveCompiler.Requires.cs:33`, `LockCompiler.cs:102` and `Run/VersionsRan.cs:27` read that list (D9).
- How a `computed` node whose format is an `anyOf` with a `null` branch passes publish and the run was not traced (D10); no fixture has the channel. `ARaised31Package_WithAnOptionalTranscriptInput_Publishes_AndRunsWithNone` decides; a failure that cannot be mended inside `V32/ExpressionChecker.Operations.cs` is a **block**.
- Whether any stored package in production has a `channel: transcript` input; no fixture has one (R150), and three conformance manifests do.
- Ruled since (R1017): an audio row's `service` is the name `speech` and the client library's version. `ExtractionSteps.cs:16-25` are the parser names; 31 writes no step for a recording.
- The email intake's matching for a `transcript` input.
- `layout-model.md`, `patient-data.md`, `triage.md` and `formats.md` were searched, not read in full.

## Revisions (2026-12-25, after the independent review)

| What | Change |
|---|---|
| One plan | three, in a fixed order; this is the first (R445; finding 1) |
| The open points on transcripts | ruled: R444, R446 to R450, R460, R464 to R467, R475 |
| libse's dependencies | UTF.Unknown accepted; SkiaSharp's native files left out, with a test (R464; finding 5) |
| How libse is called | decoded text and a constant name; never its file loader (finding 6) |
| Step 34 | a plain-text input only; a list or `markdown_block` is a hand edit (R465; finding 7) |
| Contracts | `channels`, S02-042's list and vectors, the test schema added (finding 8) |
| The audio route | designed: the starter calls speech-to-text itself and repeats its gates (finding 9; R466) |
| The shared cue | optional times, with a test that 31 is unchanged (R449; finding 10) |
| Empty and typed cases | an empty file refused; typed blank lines dropped; two voices in one cue (finding 11; R467) |
| The probe's facts | each a test (finding 12) |
| The gate and clock | the readers run under `ParseGate` and its 20 seconds (finding 4) |
| Paths | `FileIntake.cs`, `ExtractionRows.cs` and `ExtractionFactsOf.cs` in their real places (finding 3) |
| Earlier plans' tests | each named in the switch task (finding 2) |
| `textHash` for a value that is not text | built here, used by the next plan (R450) |
| Create | a Web task of its own, for 32 only (R475; finding 26) |

## Revisions (2026-12-28, after the fourth independent read, across the plans)

| Source | Change |
|---|---|
| The across-plans read, finding 1; R960 | D10: step 34 runs before the derived-members step, which is what works out the added node's derived members; the order test's name says so |
| The across-plans read, finding 6 | `plan-07` is cited by task and row, not by line |
| 2027-01-02, the fifth read, findings 10.1 to 10.12; R1012, R1017 | The area is `06b`, with its branch, issue and owner commands. SkiaSharp's native files are kept out by excluding its two `NativeAssets` packages. Speech-to-text is called outside the parse gate and its clock; only the subtitle reader runs under them, through plan 05's `DocumentExtraction.RunGatedAsync`; the gate's test is split in two. `AudioRead` gains `Unavailable` and the extractor id. An audio row's `service` is `speech` and the client library's version. Steps 33a and 33b leave an input that holds an `extract` member; `ExtractSteps.cs` joins Task 6. The order test and the derived-members test move from Task 4 to Task 6. `transcript_text` is nullable where its operand is, and an optional input's node has a nullable format. A moved read keeps its member. The operation joins `JsonLogicOperations.All` last. Conformance is exported in Task 7. Part 02 § 4's two accepted differences are tested and documented. `FileDrop32` has an Interfaces line. Four *Not verified* lines replaced. |
| The first sentences sitting, 2027-01-02 (R1101) | R1092, with R1068: the refusal of a transcript file on a text input has its ruled wording as the draft, "<input id> takes text, and this file is a transcript. Send it under <transcript input id> instead.", naming both inputs by id (D14; the table of what is built; Task 6's test). What is written where the package has no `transcript` input, or several, is not ruled and is the builder's to draft and report. `channel: transcript` at 32 and step 34's two notices stay the builder's. R1069: nothing changed; a recording where speech-to-text is off, `busy`, `timed-out`, an empty file and the audio outcomes already take 31's sentences (D5, D13) |
