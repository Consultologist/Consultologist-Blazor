# specVersion 32 `entry.default`, the email door and forms Implementation Plan (Milestone 40, area 05b: the second pull request of area 05)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-25 in planning. It is not approved.** A first draft of the whole of area 05 was read by an independent reviewer; its thirteen findings are applied, and the owner's rulings R403 to R423 are in place of the draft's open points. Area 05 is two pull requests, each with its own plan (R403). This is the second. The section *Revisions* at the end lists what changed.

## Context

The first pull request of area 05 (`plan-07-extraction-rows.md`) moved a 32 job to storage 13, gave each extraction its row, and built the record's shape for three new origins: `email_body`, `default` and `form_response`. No door supplies those origins yet.

This plan builds the package's side and the doors.

- **`entry.default`, macro choices and `email_body`** arrive in the package: rewriter steps 31, 32, 32a, 32b and 33d (R360).
- **Create shows an input's default** (R404), so a clinician does not pick every migrated choice by hand.
- **The email door fills a 32 package's inputs by 32's rules:** the body by `email_body`, a file by its name, a default where a required input is left out (`package-questions.md`, P10, P12 to P14; R54, R96, R111, R411, R417, R418).
- **A form-filled input is recorded `form_response`** (R405, R416).

It supplies origin values through the carrier the first pull request built, and **changes no record shape**.

Not here: a file on Create (Milestone 41; R183, R369, R412); the locale (area 06); transcripts, the spreadsheet door and images (a plan after area 05, R361, R372).

The build is run by factoryctl into `m40-build`, as area `05b` on branch `m40-area-05b` (R1012: the second plan of an area takes the area's id with a `b`). The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a migrated package keeps its macro choices and its email body; Create shows each default filled in; an email starts a 32 job by 32's rules and never repeats a file's name; and a form-filled input is recorded as what it was.

**Architecture:** only `V32` code changes, with listed additions to shared code, each chosen by the package's or the job's spec version and each with a test that pins what a job below 32 gets. The rewriter gains five steps. The source reader makes `entry.default` a required member in one switch task. The email door keeps its shared processor; where the account's pin is a 32 package it calls a new V32 resolver in place of `EmailAttachmentInputs.Resolve`, and it hands the starter the package it resolved. Origins go to the record through `ConsultGenerationJobOrigin.InputOrigins` (the first pull request, D9). New pieces are written and tested first, not called; then each is switched on (R331, R332).

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/02-formats-and-inputs.md` §§ 2.4, 2.5, 2.8 and 6; `01-files-and-members.md` § 5; `06-templates-and-macros.md` on a macro's choice; `09-migration-and-switch.md` § 4 (steps 31 to 33d); `package-questions.md`, P10, P12 to P14, P19 and P36; `design-rulings.md`, R54, R65, R96, R111, R152, R168, R180, R183, R331, R332, R360, R364, R369, R403 to R406, R411 to R413, R416 to R418, R1012, R1015, R1068 and R1087; `open-decisions-proposals.md`, E13, E82 and E83.

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes; `tests/V31FrozenTests.cs` holds it. No file under `external/…/v31/` changes.
- **Shared code keeps 31's behaviour, with ruled exceptions.** `Email/`, `Forms/`, `Jobs/`, `Models/`, `Workflow/` and the Web's Create page are used by 5 to 31. A change there is an addition chosen by spec version, and a test pins what a job or a package below 32 gets, byte for byte where it is a stored or served document. The ruled exceptions are R378, R401 and R414, all built before this plan; this plan adds none. The shared files this plan edits, each in its task's Files: the Web's `WorkflowEndpointService.cs`, `InputValue31.cs` and `Consults.razor` (Task 2); `Workflow/WorkflowPackageModels.cs` (Task 3); `Email/EmailIntakeProcessor.cs`, `Email/GraphMailClient.cs` and `Jobs/ConsultGenerationJobStarter.cs` (Tasks 4 and 5).
- **The starter's seam is cited, not built here.** The loop over inputs and files is the shared `ConsultGenerationJobStarter.ExtractInputFilesAsync`; `plan-04-file-inputs.md` says how the V32 starter reaches it (D19) and defines `FileIntake.KindOf` (D22). This plan uses both by name and redefines neither.
- **The record's shape does not change here.** No member is added to or taken from a 13 record. This plan writes only values the first pull request's shape already holds.
- **32 stays a preview**, admitted only through `WorkflowPackages__PreviewSpecVersions`.
- **No placeholder for a struct a later plan fills** (R168): `entry` holds `required` and `default`; `source` holds `channel` and `extract`.
- **Nothing of a document's text, and no file's name, is in a log, telemetry, Durable history, an exception's message, the record or an answer to an email** (R96; part 08 § 8). A sentence to a sender holds a count, a file's kind from a closed list of words, and input ids. It names an input by its id, never by its title (R1068).
- **Tests call no live service and send no email.** The mail client is a substitute.
- **Fictional inputs only.** No secret in the repository. Commits are signed by the build user's key; nothing is merged, tagged, released or deployed by the session.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.

## What is built, and what is not

File and line are 31's or shared code; the V32 copy of a V31 file is the one changed.

### The package

| Thing | Before | After | Ruling |
|---|---|---|---|
| `entry` | `{ required }` (area 01, R168) | `{ required, default }`, both always written; `default` is `null` where there is none | part 02 § 2.4; step 31 |
| A default | none | publish checks it fits the input's format. A `document` input, an `image` input, and a list of either are refused one, an empty list included | `input-kinds.md`; P19; E13; part 02 § 2.4 |
| A macro choice | an optional boolean, read as `=== true` or `!== false` | a required boolean with a default, read bare | steps 32, 32a, 32b; E82 |
| A bare read of a boolean as a condition | accepted for any boolean, optional ones included (`V31/ExpressionChecker.cs:81-85`) | **unchanged**: accepted for any boolean. A bare read is refused on a `judgement`'s `answer` only (R65; part 03 § 7), which is not this plan's; a nullable boolean of any other format keeps the plain `null` rules of part 03 § 5.1 | R65, R1015 |
| `source.channel` values | `ambient_note`, `form`, `transcript`, `null` | adds `email_body`: at most one in a package, only on a text input | P13; step 33d |
| `WorkflowPackages/Current` | `Extract` added by area 03 | adds `Entry` (`Required`, `Default`); `Required` stays; 31's answer byte for byte the same | R152 |

### The rewriter's effect on the 25 fixtures (counted)

| Step | Effect |
|---|---|
| 31 | every one of the 77 inputs gets `"default": null` first |
| 32, 32a | of the 14 optional booleans, in 8 packages, **six become required**: four with default `true` (read as `!== false`), two with `false` (read as `=== true`). Step 32a's four reads in a snippet's `if` exist only with the hand edits laid over |
| 32b | the other eight stay optional, each with a notice |
| 33d | 24 packages have a text input named `consult_draft` and get `email_body`; `test/general`'s is a list and gets no channel and a notice (R413) |

### The doors

| Thing | 31 (file:line) | 32 | Ruling |
|---|---|---|---|
| An email's body | fills the input named `consult_draft` (`Email/EmailAttachmentInputs.cs:36,196-203`) | fills the one input whose channel is `email_body`, with origin `email_body`; a package with none takes no body | P12, P13 |
| An attachment named after an input | fills it; case ignored (`:114`) | the same, for every input kind | P14; R54 |
| Numbered attachments | fill a list input in order; gaps and repeats refused (`:59,170-186`) | the same | R111 |
| A file named after the body's input | wins over the body (`:196-198`) | the same | R111 |
| Two files naming one single input | refused (`:130`) | refused; the sender is told how many files named it and the input's id: "<n> of your attachments are for <input id>, which takes one file, so nothing was run. Send one of them and send the message again." (a draft for slice 6, ruled 2027-01-02 (R1087)) | R111, R411, R1087 |
| One unnamed attachment | fills the first free input (`:230-251`) | removed: an attachment that matches no input refuses the whole message | P14; R54 |
| An attachment the sender did not choose | only one marked inline is skipped (`Email/GraphMailClient.cs:335-338`) | also ignored, by its bytes: a signature file, a calendar invite, a contact card (D11). A logo not marked inline is an image and is refused as any image | R417 |
| More attachments than the reader lists | the reader stops after twenty **pages** of Graph's attachment listing (`GraphMailClient.cs:274,364`, `MaxAttachmentPages`), and what lies past them is dropped silently. The bound is not twenty attachments: a message with 21 on one page is read whole | the message is refused when the reader could not list every attachment; the sender is told there are too many, with no number: "Your message has too many attachments, so nothing was run. Send fewer and send the message again." (a draft for slice 6, ruled 2027-01-02 (R1087)) | R418, as R1015 restates it; R1087 |
| What the sender is told | sentences naming input ids | a count, each unmatched file's kind, and the input ids the package accepts; never a name, never a position. For an attachment that matches no input: "<n> of your <total> attachments (<kinds>) don't match anything this workflow takes, so nothing was run. Name each file after what it is for (<input ids>) and send the message again." (a draft for slice 6, ruled 2027-01-02 (R1087)). <n> is the count of unmatched attachments and <total> the count of attachments, an ignored one in neither (D11); <kinds> is each unmatched file's kind in D8's words; <input ids> is the input ids the package accepts | R96; part 02 § 6.3; R1068, R1087 |
| A required input left out | refused at the start | takes its `default` where it has one, with origin `default`; refused where it has none: "This workflow needs <input id>, and the message didn't include it. Add it and send the message again." (a draft for slice 6, ruled 2027-01-02 (R1087)) | P10; R180; R1087 |
| A file on a `document` input, by email | not at 31 | the file is the input's value (area 03's file route), origin `file` | area 03 |
| A direct caller that omits a required input | refused | refused; no default is applied | P10 |
| The pin read twice | the processor reads the pin (`Email/EmailIntakeProcessor.cs:493-520`) and the starter reads it again (`Jobs/ConsultGenerationJobStarter.cs:338`) | the processor hands the starter the package it resolved (D10) | finding 8; R423 |
| A form-filled input | a 31 job records it `typed`: the form's ids are dropped (`ConsultGenerationJobStarter.cs:1222-1273`; `ConsultGenerationState.cs:2731`) | a 32 job records `form_response` with the two ids; a 31 job still records `typed` | P36; R405 |
| A questionnaire sent as a file | no ids (`ConsultGenerationJobStarter.cs:612-627`) | `form_response`, with `null` ids and the file's hash | R416 |
| Create, an input with a default | a required boolean left untouched blocks Start (`Pages/Consults.razor:4162`) | each `default` is shown filled in, and an untouched one is sent as shown | R404 |
| Create, a file input | unsupported, and blocks Start (area 03) | unchanged | R369, R412 |
| A transcript, HTML or audio file on a text input | as 31 | unchanged | area 03 |

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The rewriter's order becomes: area 01's list to 37a; 31; 32; 32a; 32b; 33d; 33a; 33b; 33c; then the tail, which is the derived-members step (`DerivedStep`), 59a, 59b and the write (R960; `plan-03-line-endings.md`, D4). Earlier this row put the steps after "area 02's list", so after 59b. Step 33d reads the 31 channel, so it runs before 33c writes `null`, and before step 34 when the plan after area 05 adds it (part 09 § 4.4, the row of step 33d). | part 09 § 4; A18 |
| D2 | Step 32's test for a macro choice is part 02 § 2.4's, word for word: an optional `boolean`; a macro's or macro folder's `if` reads it; every read of it in the package is `=== true`, or every read is `!== false`. | E82 |
| D3 | **Deleted (R1015).** It refused a bare read of an optional boolean. R65 and part 03 § 7 refuse a bare read on a `judgement`'s `answer` only, and part 03 § 5.1 has no required guards, so this plan adds no such check and does not change the V32 copy of `ExpressionChecker.cs`. `ABareReadOfAnOptionalBoolean_IsAccepted_AsAt31` holds it (Task 3). The number is kept so that D4 to D17 keep theirs. | R1015 |
| D4 | The check that refuses a default on an `image` input is written and tested on the check function alone. Through publish, an `image` input is refused first (R364), so a test of a whole package can show only that earlier refusal. | E13; R364 |
| D5 | **Create (R404).** The Web's package model gains `Entry` (`Services/Workflow/WorkflowEndpointService.cs:131-153`). An input's first value is its `Entry.Default` where one is given (`Shared/Create31/InputValue31.cs:52`; `Pages/Consults.razor:5284-5286`). Those two places set the first value of an input held in `Value31`. A text input and a list of text are not held there (`Consults.razor:5284-5286` leaves `Value31` null for them); their first value is set in the same constructor, where the slot's own tree (`Root`) is made. A default the clinician clears is sent as `null` (part 02 § 2.4: a cleared field is blank and reads `null`). A 31 answer holds no `Entry`, so a 31 package is drawn as before. The ground is the corrected one: Create never sends `false` for an untouched boolean; without this change a clinician picks every migrated choice by hand. | R404 |
| D6 | Create's change is built before the switch (Task 2), against a description in `Fixtures32` that holds `Entry`. The browser suite runs in the switch task (Task 3), where `default` becomes required. | finding 11 |
| D7 | The email door at 32 is a new class, `V32/EmailInputs32.cs`, with one function. `EmailIntakeProcessor` calls it where the account's pin loads as a 32 plan, and `EmailAttachmentInputs.Resolve` otherwise. Nothing in the 31 path changes. | P12 to P14; R54, R96, R111; plan |
| D8 | A file's kind in an answer is one of a closed list of words, from the bytes (area 03's `FileIntake.KindOf`, defined in `plan-04-file-inputs.md`): "a PDF", "a Word file", "an image", "a text file", "a file of another kind". `KindOf`'s words map to them in that order: `pdf`, `docx`, `image`, `text`, and both `html` and `other` to the last. | R96 |
| D9 | The email door applies a default only for a required input that no attachment and no body filled. It sends the default as a typed value with origin `default`. An optional input left out is `null`, as at every door. **Who sets the origins:** the processor sets `InputOrigins` on the `ConsultGenerationJobOrigin` it passes to the starter, one `InputOriginFact(origin, null, null)` for each entry of `Resolution32.Origins` (`email_body` and `default`). The V32 starter sets none of these two; it adds `form_response` (D14). | P10; R180; `plan-07-extraction-rows.md`, D9 |
| D10 | The processor passes the package reference it resolved to the starter by a server-side argument, never a member of the request, and the starter uses it in place of reading the pin again. It is passed for every spec version: for a pin that did not move, the start is the same as today, and a test pins it. | finding 8 |
| D11 | **Attachments ignored (R417),** each decided from the bytes and never the name or the declared type: **a signature file**, a DER structure that holds the PKCS#7 signed-data object id, or text that begins `-----BEGIN PGP SIGNATURE-----`; **a calendar invite**, text that begins `BEGIN:VCALENDAR`; **a contact card**, text that begins `BEGIN:VCARD`. A leading byte-order mark and white space are skipped. An ignored attachment is not counted, not stored and not named. | R417, R421; plan for the byte tests |
| D12 | **More attachments than the reader lists (R418, restated by R1015).** Today's bound is twenty pages of Graph's attachment listing, not twenty attachments (`GraphMailClient.cs:274,364`: `MaxAttachmentPages = 20`, and the loop stops after twenty pages). `GraphMailClient` reports that it could not list every attachment: a next link was still given after the last page it read. It reports nothing for a message whose listing ended, however many attachments it holds. Where the pin is a 32 package and that is reported, the processor refuses the message with a sentence that says there are too many attachments and gives no number: "Your message has too many attachments, so nothing was run. Send fewer and send the message again." (a draft for slice 6, ruled 2027-01-02 (R1087)). Where it is a 31 package the message is handled as today. No limit on the count of attachments is added. | R418, R420, R1015, R1087 |
| D13 | Where the pin is a 32 package and its plan cannot be loaded, the door resolves no input, as today (`EmailIntakeProcessor.cs:504-519`), and the start's own refusal is what the sender is told. | finding 8; plan |
| D14 | **Forms.** `InputFileExtraction` (`ConsultGenerationJobStarter.cs:1839-1851`) gains the form's id and the response's id, a shared change. The V32 starter adds them to the `InputOrigins` it was handed, with `form_response`, before the header is written. `ExtractFor31Async` still drops them, so a 31 job records `typed`. | R405; finding 6 |
| D15 | Between Task 3 and Task 4, a 32 package with a migrated choice can be started from Create and by a direct caller that sends the value, and not by email, where a required input left out is still refused. Task 4 ends that. It is inside one pull request. | finding 11 |
| D16 | New sentences and notices are drafts until slice 6's review, each listed in the pull request. **Four are ruled ahead of the build, 2027-01-02 (R1087, R1101),** and the builder builds them as worded in the table *The doors*: an attachment that matches no input (the row *What the sender is told*); two or more files naming one single input; a required input left out with no default; more attachments than the reader could list (also D12). They stay drafts for slice 6: a second pass follows the build. | K44; plan; R1087, R1101 |
| D17 | The switch for `entry` is one task (Task 3). | R331, R332 |

## Owner actions (not tasks)

1. Approve the plan once it is on `main`: `sudo factoryctl add area m40 05b`, then `sudo factoryctl add plan m40 05b <this file's path>`. The id is `05b` (R1012); `add plan` on `05` would replace the first plan's pin.
2. Create its issue (`M40 build, area 05b: entry.default and the doors`, label `m40-area`).
3. After the merge: deploy dev; publish the raised fixtures again; send one fictional signed email with a body and one named PDF to the dev mailbox and read the job's record.

## Review Focus

1. **A file's name reaching a sender, a log or the record** → `EmailInputs32Tests.NoAnswer_HoldsAFileName`: for every refusal the resolver can give, on attachments whose names hold a marker word, the sentence and every captured log line lack the word (Task 4).
2. **A 31 pin's email handled by 32's rules, or the reverse** → `EmailDoorTests.A31Pin_StillFillsTheFirstFreeInput` and `A32Pin_RefusesAnUnnamedAttachment`, on one message; `APinThatMovesAfterTheRead_StartsThePackageTheReaderResolved` (Task 4).
3. **A macro choice that changes meaning in migration** → `RewriterTests.Step32_ADefaultTrueChoice_LeftOut_StillPlacesItsMacro`, on a package whose macro's `if` was `!== false`: the 31 run with the input absent and the 32 run with the default place the same macro (Task 1).
4. **A 31 package drawn or answered differently** → `A31Description_IsByteEqualToTodays` (Task 3) and the browser test `A31Package_IsDrawnAsBefore` (Task 2).
5. **A record whose shape this plan changed** → `RecordShapeTests.NoGoldenRecord_GainsOrLosesAMember`: over the record goldens, the set of member names before and after this plan is the same; only values differ (Task 6).

---

### Task 1: The rewriter's steps and the package's contracts, not yet wired

**Files:**
- Create: `src/Consultologist.PackageFormat/Migration32/EntrySteps.cs` (31, 32, 32a, 32b), `EmailBodyStep.cs` (33d); `tests/V32Renames/RewriterTests.Entry.cs`
- Submodule, pushed and not pinned: `external/consultologist-package-format/v32/schemas/` (the input's schema: `entry.default` required; `source.channel` gains `email_body`), `v32/sentences.json` (the new refusals of Task 3 and Task 4, D16), `scripts/check-v32.py`

- [ ] **Step 1:** Tests, each on a small 31 package written inline: `Step31_WritesDefaultNull_OnEveryInput`; `Step32_AnOptionalBooleanReadAsTripleEqualsTrue_BecomesRequiredDefaultFalse_AndABareRead`; `Step32_ReadAsNotEqualFalse_BecomesDefaultTrue`; `Step32_InsideAnAnd_OnlyThatTermChanges`; `Step32a_ASnippetsIf_IsRewrittenTheSameWay`; `Step32b_AnOptionalBooleanReadAnotherWay_StaysOptional_WithANotice`; `Step32_ABooleanNoMacroReads_IsLeft` (D2); `Step33d_ATextInputConsultDraft_GetsEmailBody`; `Step33d_AListOrANonTextInput_GetsNoChannel_AndANotice` (R413); `Step33d_AnInputWithAnotherChannel_IsLeft_WithANotice`; `Step33d_RunsBefore33c` (D1); *Review Focus* 3. Run: fail.
- [ ] **Step 2:** Implement. Push the contract commit; do not pin.
- [ ] **Step 3:** Full suite, unchanged but for the new tests. Commit.

### Task 2: Create shows a default

Web only. No served description holds `Entry` yet, so no package is drawn differently.

**Files:**
- Modify: `src/Consultologist.Web/Services/Workflow/WorkflowEndpointService.cs` (`:131-153`, the input model gains `Entry` with `Required` and `Default`, read from the answer's `Entry: { Required, Default }`; Task 3's Interfaces), `Shared/Create31/InputValue31.cs` (`:52`), `Pages/Consults.razor` (`:5284-5286`, the first value of an input held in `Value31`; and in the same constructor the first value of a text input and of a list of text, D5)
- Modify, tests: `tests/Consultologist.Web.E2E.Tests/Fixtures32.cs` (a description whose inputs hold `Entry`), `Create32E2ETests.cs`; `tests/Consultologist.Web.Tests/`

- [ ] **Step 1:** Tests. Browser: `ADefault_IsShownFilledIn_AndCanBeChanged`, a theory with one row for each of a text, a choice, a number, a date, an object and a list of text; `AClearedDefault_IsSentAsNull` (part 02 § 2.4), on a text and on a number; `ARequiredBooleanWithDefaultTrue_Untouched_IsSentTrue_AndStartIsEnabled`; `ARequiredBooleanWithDefaultFalse_Untouched_IsSentFalse`; `ARequiredBooleanWithNoDefault_StillBlocksStart` (as today, `Consults.razor:4162`); `AFileInput_StillBlocksStart` (R369); *Review Focus* 4's `A31Package_IsDrawnAsBefore`. Render tests of the theory's rows and the two booleans. Run: fail.
- [ ] **Step 2:** Implement. Full suite and `.github/scripts/run-e2e.sh`. Commit and push.

### Task 3: The switch for `entry`

One task, by D17: `default` becomes a required member, so the reader, the rewriter and every test package change together.

**Files:**
- Modify: `V32/SourceParser.cs` and the input's reader (`entry.default`); the publish checks for an input (the default fits; a file input has none, D4; `email_body` once and on a text input); `ResolveCompiler.Entries.cs` (the entry mirrors `entry`); `WorkflowPackageMigration31To32.cs` (D1's order, held by the test `TheStepList_Runs31To33d_After37a_Then33aTo33c_AndThenTheDerivedStep` in `tests/V32Renames/RewriterTests.Entry.cs`); the package-format pin; `src/Consultologist.Api/Workflow/WorkflowPackageModels.cs` and `V32PackageDescription.cs` (`Entry`, by R152, with area 03's converter so a 31 answer is unchanged)
- Modify, tests: every `tests/V32*` package and golden; the 22 snapshots; `tests/V32Scaffold/Raised.cs` if the steps need the hand edits laid over first
- Create: `tests/V32Source/EntryDefaultTests.cs`, `tests/V32Source/EmailBodyChannelTests.cs`

**Interfaces:**
- Produces: `WorkflowPackageInputResponse.Entry : WorkflowPackageEntryResponse?`, appended last, with `WorkflowPackageEntryResponse(bool Required, JsonNode? Default)`. It is written `Entry: { Required, Default }`, and is absent on a 31 answer. Task 2's hand-written fixture in `Fixtures32` holds this shape, and Task 2's Web model reads it.

- [ ] **Step 1:** Write the failing tests.
  - `EntryDefaultTests`: `Default_IsRequired_AndMayBeNull`; `ADefault_ThatDoesNotFitTheFormat_IsRefused`; `ADocumentInput_WithADefault_IsRefused`; `AListOfDocuments_WithADefault_EvenEmpty_IsRefused` (E13); `TheDefaultCheck_RefusesAnImageInput_AndAListOfImages` (on the check function, D4); `ABareReadOfARequiredBoolean_IsACondition` (R65; it passes on the copied checker, which this plan does not change); `ABareReadOfAnOptionalBoolean_IsAccepted_AsAt31` (R1015; D3 is deleted); `ARequiredInputWithADefault_LeftOutByADirectCaller_IsRefused` (P10).
  - `EmailBodyChannelTests`: `EmailBody_OnATextInput_IsAccepted`; `TwoEmailBodyInputs_AreRefused`; `EmailBody_OnADocumentInput_OrAList_IsRefused` (P13).
  - The description: `ADescription_HoldsEntry_WithItsDefault`; *Review Focus* 4's `A31Description_IsByteEqualToTodays`.
  - The fixtures, raised with their hand edits laid over: `EveryFixtureThatPublishes_StillPublishes`; `OfTheFourteenOptionalBooleans_SixBecomeRequired_FourTrueAndTwoFalse` (the test lists each by package and id); `Step32a_RewritesTheFourSnippetReads_OfTheHandEdits`; `TwentyFourFixtures_GetEmailBody_AndTestGeneralGetsTheNotice` (R413).
- [ ] **Step 2:** Move the pin. Change the reader and the checks; build. Wire the steps; convert the test packages; regenerate snapshots and goldens and read the diff: `entry`, `email_body`, the rewritten reads and hashes only.
- [ ] **Step 3:** Full suite and `.github/scripts/run-e2e.sh`. Commit and push.

### Task 4: The email door at 32

**Files:**
- Create: `src/Consultologist.Api/V32/EmailInputs32.cs`, `V32/EmailIgnoredAttachments.cs` (D11); `tests/V32Engine/EmailInputs32Tests.cs`, `tests/V32Engine/EmailIgnoredAttachmentsTests.cs`, `tests/V32Engine/EmailDoorTests.cs`
- Modify, shared: `src/Consultologist.Api/Email/EmailIntakeProcessor.cs` (`:282`, the choice of resolver by the plan's version; `:493-520`, passes on the package it resolved, D10; the refusal of D12; sets `InputOrigins` from `Resolution32.Origins` on the `ConsultGenerationJobOrigin` it passes, D9); `Email/GraphMailClient.cs` (`:274,364`: reports that it could not list every attachment, D12); `Jobs/ConsultGenerationJobStarter.cs` (`:338`: uses the reference passed, D10)
- Modify: `src/Consultologist.Api/V32/V32JobStarter.cs`, only if the origins the processor set do not already reach the header through the first pull request's carrier; `A32EmailJob_RecordsEmailBodyAndDefaultOrigins` decides. The starter fills neither `email_body` nor `default` itself (D9)
- Earlier plans' tests this task turns: `plan-04-file-inputs.md`'s `AnEmailAttachment_DoesNotFillADocumentInput`, which now asserts the file value (`AFileForADocumentInput_IsAFileValue` below says the same of the resolver)

**Interfaces:**
- Consumes: the first pull request's `ConsultGenerationJobOrigin.InputOrigins`, `InputOriginFact` and `V32/Run/InputOrigins.cs`.
- Produces:
  ```csharp
  internal static class EmailInputs32
  {
      public static Resolution32 Resolve(RunPlan plan, string? body, IReadOnlyList<EmailInputAttachment> attachments, bool moreAttachmentsExist);
  }
  internal sealed record Resolution32(
      IReadOnlyDictionary<string, ConsultInputValue>? Inputs,
      IReadOnlyDictionary<string, IReadOnlyList<EmailInputAttachment>>? Files,
      IReadOnlyDictionary<string, string>? Origins,        // input id -> "email_body" | "default"
      string? RejectReason, int DiscardedBodyCharacters, int IgnoredAttachments);
  internal static class EmailIgnoredAttachments
  {
      public static bool IsIgnored(ReadOnlySpan<byte> bytes);   // D11
  }
  ```

- [ ] **Step 1:** Tests.
  - `EmailIgnoredAttachmentsTests`, one for each kind of D11 and each near miss: `APkcs7Signature_IsIgnored`; `APgpSignature_IsIgnored`; `ACalendarInvite_IsIgnored`; `AContactCard_IsIgnored`; `AByteOrderMarkAndSpaces_AreSkipped`; `APdfNamedSmimeP7s_IsNotIgnored` (the name does not decide); `ATextFileThatMentionsVCalendarLater_IsNotIgnored`; `ALogoNotMarkedInline_IsNotIgnored`.
  - `EmailInputs32Tests`, one for each row of part 02 § 6.3's table and each of its five worked emails: `TheBody_FillsTheEmailBodyInput`; `APackageWithNoEmailBodyInput_DropsTheBody`; `ANamedFile_FillsItsInput_CaseIgnored`; `ANameWithASpace_MatchesNoInput`; `NumberedFiles_FillAList_InOrder`; `AFileNamedAfterTheBodysInput_WinsOverTheBody`; `TwoFilesForOneSingleInput_RefuseTheMessage_WithTheCountAndTheInputsId` (R411; R1087's sentence); `AnUnmatchedFile_RefusesTheWholeMessage_WithCountKindAndInputIds` (R1087's sentence); `OneUnnamedFile_NoLongerFillsTheFirstFreeInput`; `ASignedEmail_WithOneNamedPdf_Starts` (R417); `AnIgnoredAttachment_IsNotCounted_InAnyAnswer`; `MoreAttachmentsThanTheReaderLists_RefuseTheMessage` (R418, R1015: `moreAttachmentsExist` is `true`; the sentence is R1087's and holds no number); `ARequiredInputLeftOut_TakesItsDefault_WithOriginDefault` (D9); `ARequiredInputLeftOut_WithNoDefault_IsRefused` (R1087's sentence, with the input's id); `AMacroChoice_TakesItsDefault`; `AnOptionalInputLeftOut_IsNull`; `AFileForADocumentInput_IsAFileValue`; `AFileForATextInputWithExtractNull_IsRefused`; `ABodyThatOnlyLinksToCloudStorage_IsRefused` (kept from 31, `EmailAttachmentInputs.cs:205-211`); *Review Focus* 1.
  - `EmailDoorTests`: *Review Focus* 2; `A31Pin_Unmoved_StartsAsToday` (D10); `A31Pin_WithMoreAttachmentsThanTheReaderLists_IsHandledAsToday` (D12); `TheReader_ReportsMore_OnlyWhenANextLinkRemainsAfterItsLastPage` and `AMessageOf21Attachments_WhoseListingEnds_IsReadWhole_AndReportsNoMore` (D12, on a stubbed Graph listing); `TheProcessor_SetsInputOrigins_FromTheResolution` (D9); `A32Pin_WhosePlanCannotLoad_ResolvesNothing_AsToday` (D13); `A32EmailJob_RecordsEmailBodyAndDefaultOrigins`; `ARefusedMessage_StoresNoFile_AndStartsNoJob`; `TheReply_IsSentThroughTheSubstitute_AndHoldsTheSentence`.
  Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 5: Forms' origin

**Files:**
- Modify, shared: `src/Consultologist.Api/Jobs/ConsultGenerationJobStarter.cs` (`InputFileExtraction`, `:1839-1851`, gains the form's id and the response's id, D14)
- Modify: `src/Consultologist.Api/V32/V32JobStarter.cs` (adds `form_response` and the two ids to the `InputOrigins` it was handed, keeping what a door set; for a questionnaire sent as a file, `null` ids)
- Create: `tests/V32Engine/FormOriginTests.cs`

- [ ] **Step 1:** Tests: `AFormFilledInput_IsRecordedFormResponse_WithBothIds_AndNoFieldOfTheForm` (P36); `AQuestionnaireSentAsAFile_IsFormResponse_WithNullIds_AndTheFilesHash` (R416); `A31Job_StillRecordsAFormFilledInputAsTyped` (D14); `AFormResponse_StillStartsNoJobByItself`; `AnEmailJobWithAFormFilledInput_KeepsTheDoorsOrigins_AndAddsFormResponse`. Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 6: The documents and the pull request

**Files:**
- Modify: `docs/customizable-workflow/engine-v32.md`; `docs/customizable-workflow/package-format-v32/index.md`; `external/consultologist-package-format/package-format-v32.md`
- Create: `tests/V32Scaffold/RecordShapeTests.cs`

- [ ] **Step 1:** *Review Focus* 5's test. Run: pass, or a **block** naming the member.
- [ ] **Step 2:** Write the documents: `entry.default` and macro choices; `email_body`; the email door's rules with part 02's five worked emails, the three kinds of attachment it ignores, and that a message whose attachments the reader could not all list is refused (no count is a limit); that a form-filled input is recorded `form_response`; that a file input still cannot be filled on Create (R369, R412).
- [ ] **Step 3:** Export conformance and re-pin. Full build and suite; `.github/scripts/run-e2e.sh`; each check script.
- [ ] **Step 4:** Open the pull request with the runbook's body. Under *Goldens to review*: each kind with its count, and that the changes are `entry`, `email_body`, the rewritten reads, origin values and hashes. Under *Decisions made during build*: every sentence's and notice's wording, each fixture input step 32 changed, and each shared file changed with the test that pins 31.

---

## Not in this plan

- **The record's shape,** the extraction rows and reruns: the first pull request (`plan-07-extraction-rows.md`).
- **A file on Create,** and its widgets: Milestone 41 (R183, R369, R412).
- **The locale** (`run.locale`, step 60a): area 06.
- **Transcripts, the spreadsheet door and images** (step 34, `transcript_text`, CSV, XLSX; an image attached to an email): the plan after area 05 (R361, R372).
- **`equalsDefault`** on an input's entry: area 15 (R407). **`jobCalls`:** area 08 (R409).
- **`events`, release and copy:** area 16. **Delivery rows:** area 17; nothing of the `form` origin is left for it (R405).
- **The intake mailbox's own retention:** the owner's, done (R121, R122).

## Verification (end to end)

1. The build, the suite and the browser suite are green on the pushed head; `V31FrozenTests` passes with its hash unchanged.
2. `EntryDefaultTests`, `EmailInputs32Tests`, `EmailIgnoredAttachmentsTests`, `EmailDoorTests`, `FormOriginTests` and `RecordShapeTests` pass.
3. `scripts/migrate-workflow-package.cs --to 32 <a 31 fixture with a macro choice>` writes a required boolean with a default and a bare read, and `check-workflow-package-v32.cs` on the result exits 0.
4. The owner's, on dev: one fictional signed email with a body and `referral_letter.pdf` starts a job; its record holds the origins `email_body` and `file`, and no file name; on Create the same package shows its macro choice ticked as its default says.

## Not verified while planning (the builder reports, and stops where noted)

- That the first pull request and areas 00 to 04 are built as planned: `InputOrigins`, `FileIntake`, the V32 file names.
- Graph's page size for a message's attachment listing, and so how many attachments twenty pages hold. D12 does not depend on it: the refusal is on a listing that did not end.
- How Graph hands over a signed or an encrypted email: whether the signature arrives as an attachment at all, and in which form. D11's byte tests are written from the formats' own headers, not from a real message.
- Whether an encrypted email's body can be read by the door. If it cannot, the message is handled as today; the builder states what happens.
- The forms code beyond its entry points, and the exact place a questionnaire file is told apart (`ConsultGenerationJobStarter.cs:612-627`).
- Whether passing the resolved package to the starter (D10) changes anything for a 31 pin beyond the race; `A31Pin_Unmoved_StartsAsToday` decides.
- Whether `EmailIntakeProcessor`'s log lines hold anything of a file's name on the paths 32 uses (`:271-277,290-296` log a reason that names input ids).
- Whether the Copilot agent or the Zoom app reads `WorkflowPackages/Current` and meets `Entry`.
- Parts 03, 04, 06 and 07 of the design were searched, not read in full; `patient-data.md`, `review-delivery.md` and `names.md` were read through part 08's citations only.

## Revisions (2026-12-25, after the independent review)

| What | Change |
|---|---|
| The open points N2, N3, N9 to N11 | ruled: R404, R405, R411, R412, R413 |
| Two pull requests | this plan is the package and the doors, and changes no record shape (R403) |
| Create | on its corrected ground; the Web model's `Entry` and the two files that set a first value; built before the switch, with the browser suite in the switch task (R404; finding 11) |
| A bare read of an optional boolean | a new check with its own sentence, since 31's checker accepts it (finding 12) |
| A default on a file input | `image` and a list of `image` refused too (E13) |
| Step order | 33d before 33c, and before step 34 when it comes |
| The fixtures | six of fourteen optional booleans become required; step 32a's reads need the hand edits laid over |
| The email door | the package the reader resolved is passed to the starter; a signature file, a calendar invite and a contact card are ignored by their bytes (R417); more than twenty attachments are refused (R418); two files naming one input are answered with the count and the id (R411) |
| Forms | `form_response` with the two ids through a listed shared change; a questionnaire file has `null` ids (R405, R416); a 31 job still records `typed` |
| The record | no member added here; `RecordShapeTests` holds it |

## Revisions (2026-12-28, after the fourth independent read, across the plans)

| Source | Change |
|---|---|
| The across-plans read, finding 1; R960 | D1: this plan's steps and 33a to 33c run after 37a and before the derived-members step, not after 59b; a test of the step list holds it |
| The across-plans read, finding 6 | Part 09 is cited by section and row, not by line |
| The fifth read, 2027-01-02 | Area `05b`, its branch, its issue title and its two commands (R1012). Finding 1: D3 is deleted with its check, its sentence and its test; a test holds that an optional boolean's bare read is accepted (R1015). Finding 2: R418 as restated, a listing the reader could not finish, with no number told and no limit on the count (R1015). Finding 3: plan 04's test this plan turns is named. Finding 4: the default's test is a theory over six kinds, a cleared default is sent as `null`, and where a text input's first value is set. Finding 5: `Entry`'s signature. Finding 6: the processor sets `email_body` and `default`; the starter adds `form_response`. `FileIntake.KindOf` and the starter's seam cited from plan 04 (the opening finding) |
| The first sentences sitting, 2027-01-02 (R1101) | The four answers to an email are written in as the drafts the builder builds (R1087): an attachment that matches no input, two or more files naming one single input, a required input left out with no default, and more attachments than the reader could list (the table *The doors*; D12; D16; Task 4's four tests). The constraint on a sentence to a sender says an input is named by its id, never its title (R1068). Each stays a draft for slice 6. R1106: `(<kinds>)` stands after "attachments", so that it reads as the unmatched files' kinds |
