# specVersion 32 the publish rules on a check and on a delivery folder, and a deliverable's `onEmpty` Implementation Plan (Milestone 40, area 17: the first pull request of area 17)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-27 in planning. It is not approved.** A first draft held all of area 17 in one plan. The owner ruled its fifteen open points (R729 to R743), and R729 cut the area into three pull requests; this is the first. An independent reviewer, who did not write the draft, then read it against the sources and made its own measurements; its findings are applied, and the owner ruled the nine points it raised (R744 to R752). A second independent reader, who wrote none of it and saw no earlier review, read it on 2026-12-27; its findings are applied, and the owner ruled the area's points (R857 to R860, none of them this plan's). A third independent reader read it on 2026-12-27 as revised; its findings are applied, each checked against the code first, and none of the owner's rulings on that read (R889 to R916) is this plan's. A fifth independent reader read it on 2027-01-02; its one finding is applied, with R1012. The section *Revisions* at the end lists what changed.

## Context

Area 17 is "Delivery: email, PDF, the `form` origin" (`milestone-size.md`), the last area of slice 5 (#1609). Nothing of the `form` origin is left for it (R405). It is three pull requests (R729):

| Pull request | Plan | Holds |
|---|---|---|
| First | this plan | The publish rule on a check built with `object`, and the literal its row keeps; the refusal of a folder that lists both `email` and `pdf`, with a rewriter step; an object-format deliverable that can be empty; a deliverable's `empty` on its row |
| Second | `plan-37-delivery-row-and-messages.md` | `bodyHash` and `attachments`; what a message names; a failed job's message; Sent Items off; the PDF's footer; the hashes in History |
| Third | `plan-38-grid-tables.md` | `Pipeline32` with grid tables for a 32 job's documents |

It is built on area 16 (`plan-33-events-log-and-copy.md`, `plan-34-release.md`, `plan-35-release-and-log-screens.md`) and area 15 (`plan-30-record-names.md`, `plan-31-kept-values.md`). The build is run by factoryctl as area `17` of build `m40`, on branch `m40-area-17`, into `m40-build` (R1012: this is the area's first plan and keeps the area's own id; `plan-37` is `17b` and `plan-38` is `17c`, each with its own branch, `add area` and `add plan`). The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Not this plan's:** everything in the other two plans. **Slice 6:** the migration's last steps, step 62 and the bulk publish door (area 18); Create and History at 32 (area 19); turning 32 on (area 20); the wording of every sentence (#1483). **Milestone 41:** History's line for a deliverable's `empty` (R46, R25).

**Goal:** a 32 package cannot put data into what a check's row keeps for life, cannot list both `email` and `pdf` in one folder, and records on a deliverable's row what its `onEmpty` did, for an object-format deliverable as for a text one.

**Architecture:** the pieces are written first and unreached, the contracts pushed and not pinned, then one task switches them on (R331, R332). The rule on a check is a test of the rule's written form: it needs no types, and it runs in the publish step that already reads a check's expression as written. The row writer keeps its safeguard: it reads a literal from the rule, never the value.

**Tech Stack:** .NET 10, xUnit. No new package.

**Spec:** `docs/customizable-workflow/m40/review-delivery.md`; `design-32/07-checks-deliverables-delivery.md` §§ 1.3, 2.5, 2.7, 3; `08-record-and-patient-data.md` §§ 7 and 13; `design-rulings.md`, R24, R32, R46, R67, R106, R120, R177, R191, R237, R331, R332, R585, R623, R683, R689, R698, R715, R729 to R758; `plan-30-record-names.md`, `plan-31-kept-values.md`, `plan-34-release.md`, `plan-20-list-operations.md`, `plan-15-retrieve.md`, `plan-23-classifiers-and-null.md`, `plan-02-renames.md`, `plan-01-scaffold.md`. Also `design-rulings.md`, R925 (ruled after the third read's revisions) and R956 (after the fourth read). Also R1012.

## Counted and read for this plan (2026-12-27)

Counts are on 31's shape (the planning script, and the reviewer's own script, which agree). Nothing of 32 exists.

| Fact | Basis |
|---|---|
| 25 fixture packages hold 64 deliverables, all on `markdown_block`. `whenEmpty` is `release` on 62, `fail` on 1 (`example-nested-note`, `deliverables/note.md`), `hold` on 1 (`test/general`, `deliverables/consult.md`). Neither of those two packages has a record golden | counted twice |
| 4 checks in two packages (`composer-gates`, `example-v12-constructs`), all `terms_subset` with a literal `failWith`. None is built with `object` | counted twice |
| **A check's row does not keep the value's `message`.** It writes `failWith`, which is the literal in the `failWith` position of `all_pass`, `count_pass` or `terms_subset` when `pass` is `false`, and `null` otherwise. The code's comment: "Never the value's own `message`: the record is kept for life, and a value that types as `check_result` may carry model-written text." So for a check built with `object` the row's `failWith` is `null` today | read, `V31/Run/RecordRows.cs:168-205` |
| A check's row keeps `passed` and `total` by name, for life | read, `RecordRows.cs:179-180`; R32 |
| Of `uncovered` and `untested` the row keeps a hash and a size each; the lists go to the settled text only. A hash of a one-term list is a small-value hash; this is as at 31 and this plan adds nothing to it | read, `RecordRows.cs:183-193`; part 08 § 7.3 |
| 31 has no rule on what an `object`-built check may hold | read, `V31/ExpressionChecker.Operations.cs` |
| Publish runs `SourceChecks.Check` twice, before `SourceTypes` and after `SourceResolve`, both before `SourceExpressions.Check` types any rule | read, `V31/SourceCheck.cs:58-86` |
| At 31 an object-format deliverable is never empty | read, `V31/Run/PlanRunner.Deliverables.cs:54-59` |
| A held deliverable's row reason is `held: empty`; a failed one's is the job's sentence | read, `V31/Run/RunSentences.cs:68-72` |
| One conformance package lists both kinds: `v31/conformance/compiled-documents/checked-note`, folder `deliverables/patient` | searched twice |
| That package's origin is inline in the tests: `tests/V31Resolve/ResolveFixture.cs:540`, `CheckedNote`, with `["email","pdf"]`, used by about twenty test classes in `V31Resolve`, `V31Publish`, `V31Engine`, `V31Run` and `V31Migration` | read |
| Tests that assert `email` and `pdf` together on that package, and so are rewritten at 32 and not regenerated: `tests/V31Engine/OrchestratorV31Tests.cs:861` (the two sends), `:932` (the retry order `email, pdf, email, email`), `:1014` (the `"email, pdf"` row of a theory); `tests/V31Engine/RecordSealerTests.cs:275` (the two delivery keys); `tests/V31Run/DeliverableRowTests.cs:47`; `tests/V31Engine/RecordRoutesTests.cs:153` (it runs `checked-note` and reads the row `delivery:deliverable.patient.patient_letter/email`). Tests whose goldens move: `tests/V31Run/RunGoldenTests.cs:105`, `tests/V31Migration/OfflineRunTests.cs:134`. `tests/V31Resolve/CompiledGoldenTests.cs:99` holds the package's description, "delivered by email and pdf". **Not among them:** `tests/V31Run/RecordDocumentTests.cs:58` builds its rows by hand (`:28-38`) and publishes nothing, so its V32 copy does not turn | read by the second reader; corrected by the third (one entry was wrong and two were missing), and each of the three lines opened again |
| `tests/V31Resolve/ResolveCompilerTests.cs:479-488` asserts `["email","pdf"]` with `bundle: zip`; `tests/V31Source/SourceDeliverablesTests.cs:133` asserts that `["email","pdf","emr","zip"]` publishes | read |
| The six record goldens hold 8 deliverable rows: 5 released, 2 blocked, 1 held (`checked-note-outcomes`), none failed | counted by the reviewer |
| The refusal family is one folder for each sentence id, with `valid/` and `invalid/`. **It is an export of cases held in the tests,** and three tests bind it: `EverySentence_TheCheckerCanSay_HasACase` reflects over every method of `CheckSentences` and `DeliverableSentences` (and six more classes) and demands a case for each id not on a not-shipped list; `EveryCase_SaysWhatItClaims` requires each case's invalid package to be refused, with that one id, by the real check; `ThePinnedSuite_HoldsEveryCase` compares the cases with the pinned folders | read, `v31/conformance/refusal-packages/`; `tests/V31Source/RefusalPackagesTests.cs:133-173, 252` |
| A source refusal's type is `SourceRefusal(Id, Sentence, Path)`; there is no type `Refusal` | read, `V31/SourceRefusal.cs:8` |
| `check_result` requires all six members and allows no other | read, `v31/formats/check_result.json:6-14` |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md`, the whole `docs/customizable-workflow/package-format-v31/` folder.
- **The freeze:** nothing under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes. `V31FrozenTests` holds it.
- **31's three log lines stay as they are, on one condition (R683):** real patient data is not processed until R250's step is done and no 31 job can start (part 08 §§ 8 and 13; part 09 § 10). This plan adds no log line that holds a hash or a value.
- **What is kept, from part 08, word for word:**
  - "`kept` means 'the value cannot hold free text'. It does not mean 'the value says nothing about the patient'." (§ 7.1)
  - "The record as a whole is handled as patient data for its life." (§ 7.1)
  - "Retained text is never in a row: it is in the job's text blobs, and the row holds a hash." (§ 1.1)
  - "The sweep deletes text blobs and never rewrites a row." (§ 7.5)
  - "A hash of a small value is patient data. A hash of a boolean, a date, a number or an enum can be reversed by trying every value." (§ 7.3)
  - "No kept value and no per-leaf hash is sent to telemetry." (§ 8)
- **A check's row never copies a value's `message`.** It writes a literal read from the rule (R746). The publish rule exists so that a literal is there to read, and so that the four members the row keeps by name cannot hold a patient's value (R747).
- **Shared code is not changed by this plan.** Every change is under the two `V32` folders, `Migration32/` and the tests.
- **Explicit over default.** `empty` is always written on a deliverable's row; `null` only when the deliverable was not empty.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.
- **Contracts are pushed and not pinned until the switch.** `SourceShapes.cs`, `StoredOrder.cs` and any constant tied to a pinned file change only in the switch task. This plan adds no header member, so neither table changes at all.
- **The Web is not changed.** A deliverable's `empty` is in the downloaded record; History shows it from Milestone 41 (R25).
- **Fictional inputs only.** Commits are signed by the build user's key and their subjects follow the runbook's; nothing is merged, tagged, released or deployed by the session.

## A check built with `object` (R106, R237, R730, R746 to R748)

A check is a `computed` leaf under `checks/`, or a body leaf of a check loop. Publish judges its `expression` as written:

| A check's `expression` | Publish | Ruling |
|---|---|---|
| `all_pass`, `count_pass`, `terms_subset` | accepted | as at 31 |
| `object` with the six members, where `message` is a literal string or `null`, and `passed`, `total`, `uncovered` and `untested` are each the literal `null`. `pass` is any rule: this test does not type it, and typing judges it afterwards (`plan-34`'s `release` fixture takes its `pass` with `first` from a list, which can be `null`) | accepted | R237, R746, R747 |
| `object` whose `message` is anything else: `cat`, a read, `plain`, an `if`, any operation | refused, sentence 1 | R106, R746 |
| `object` in which `passed`, `total`, `uncovered` or `untested` is not the literal `null` | refused, sentence 2 | R747 |
| a read of another check's whole value, `check.<id>.value` (or a check loop's body leaf, by its own path) | accepted | R748 |
| `if` whose every branch is a read of another check's whole value (the row above); the condition may read anything | accepted | R748's use: choosing between two checks; R956 |
| `if` with a branch that is anything else: an `object`, an operation, a literal, another `if` | refused, sentence 3 | R956 |
| a read of the whole value of a node that is not a check, of an `.items` element, or `first`, `last` or `merge` over values; and any other rule | refused, sentence 3 | R730 |

- **It is a test of the rule's form.** `V32/CheckMessages.cs` reads the JSON of the expression and needs no types. It is called from V32's `SourceChecks.Check`, in its first run, for each check leaf. So when a check's rule also fails to type, this refusal is the one a refusal package's `expect.json` pins: `SourceChecks` runs before `SourceExpressions` (read).
- **It judges the members that are there.** An `object` with a member missing, or with a seventh, is not this rule's to refuse: `check_result` requires the six and allows no other (read), so typing refuses it. `CheckMessages` refuses only a `message`, or one of the four, that is present and not as the table says.
- **What `<source>` prints in sentence 3:** the path, for a rule that is a read; the operation's name (`first`, `last`, `merge`, `cat`, …) for any other operation; and the words "a literal" for a literal. This is the plan's choice and a draft, as the sentence is.
- **Ruled (R925):** a body leaf of a check loop over `check.<loop>.items` whose rule is `{"var":"item.value"}` is refused, with sentence 3. It is an `.items` element, which the last row refuses; R748 stands for a read of a check's whole result. Task 2 pins it in one test.
- **Whether a path names a check, and how the first run puts a read off.** `SourceChecks.Check` runs twice at 31, first with no tree and again with the resolver's (`V31/SourceCheck.cs`, the two calls of `SourceChecks.Check`, read), and V32's copy does the same. `isCheckPath` therefore has three answers, `bool?`: `true`, `false`, and `null` for "this run cannot tell". In the first run it answers from the path's root alone: `check.` is `true`, `node.`, `input.` and the other roots are `false`, and a path that begins `item.` is `null`, since only the tree says what the loop is over. In the second run it answers from the tree and never `null`: **a path that begins `item.` is `false` there, whatever the loop is over.** Over a list that is no check's, the element is no check (R730); over a check's `.items`, it is an `.items` element, which R925 refuses. A check's whole value is read by its own `check.` path and no other way (R748), so no `item.` read is accepted. `Check` takes `bool placedReadsOnly`: `false` in the first run, where it says sentences 1 and 2, and sentence 3 for every rule but a read that answered `null`, which it passes over; `true` in the second, where it judges only the reads the first run would have passed over and says sentence 3 for those. So no sentence is said twice and none is lost. A refusal package's `expect.json` for a check loop's body leaf is therefore pinned at the second run.
- **It does not run on a `computed` node outside `checks/`.** Such a node keeps neither `passed`, `total` nor a sentence (R689; `plan-31-kept-values.md`).
- **Draft sentences, for slice 6:**
  1. "Check '<id>' builds its message from data. A check's message is one fixed sentence, or null."
  2. "Check '<id>' sets '<member>'. In a check built with object, passed, total, uncovered and untested are null."
  3. "Check '<id>' takes its result from '<source>'. A check builds its own result with all_pass, count_pass, terms_subset or object, or reads another check's."
- **The migration:** no fixture check is refused (4 checks, all `terms_subset`). A migrated package that is refused gets the sentence in its report as a hand edit (R120).

### What the row writes (R746)

| The check's rule | The row's `failWith` |
|---|---|
| one of the three operations | the literal in its `failWith` position when `pass` is `false`, else `null`; as at 31 |
| `object` | its `message` literal when `pass` is `false`, else `null`. Never the value's `message` |
| a read of another check, or an `if` | `null`. The sentence is on the row of the check that was read (see *Choices this plan makes*) |

- **Where:** `FailWithLiteral` in `V32/Run/RecordRows.cs` gains the `object` case. Nothing else of a check's row changes: `passed`, `total`, the two hashes and sizes are written as at 31, and for an `object`-built check `passed` and `total` are `null` by R747.
- **What this closes:** at 31 an `object`-built check shows no sentence on its row at all. After this plan it shows its fixed sentence, for life, and that sentence cannot hold data.

## A folder that lists both `email` and `pdf` (R191, R731)

- **Publish refuses it,** in V32's `SourceDeliverables`, beside S06-026. Draft sentence 4: "Deliverables folder '<path>' lists both email and pdf. The pdf message already carries the link that email sends; list one."
- **A migrated 31 package that lists both** has `email` taken out of that folder by a new rewriter step, `EmailAndPdfStep`, with a notice: "Folder '<path>' listed both email and pdf. 32 allows one; email was taken out, since the pdf message carries the same link." No fixture package has the case; the conformance package `checked-note` does.
- **The step reads the 32 shape.** It runs after the rename that turns 31's two folder members into `delivery: { kinds, bundle }` (part 07 § 3.1; `plan-02-renames.md`), as its number says, and takes `email` out of `delivery.kinds`.
- **The step's number is 63** (R770; part 09 § 4.9).

## An object-format deliverable that is empty (R24, R67, R623)

- **Empty** is `EmptyValue.IsEmpty(value)` (`plan-15-retrieve.md`, D7; `plan-23-classifiers-and-null.md` for R623): `null` as a whole, or every member `null`, blank text or an empty list; a boolean, a number and a choice never are. A text deliverable keeps 31's rule (blank after white space is trimmed).
- **Where:** V32's `PlanRunner.Deliverables.cs`, the line that today says `null => false`, behind the parameter `objectDeliverablesCanBeEmpty`, `false` until the switch.
- **Then `onEmpty` acts** as for a text deliverable: `release`, `hold` or `fail`.
- **No fixture changes:** all 64 fixture deliverables are on a text format.

## A deliverable's `empty` on its row (R46, R732)

The deliverable's row gains one member, always written:

| `empty` | When |
|---|---|
| `null` | the composed value was not empty, or the deliverable was skipped or blocked before it was judged |
| `{ "action": "release", "sentence": null }` | empty, and released as it is |
| `{ "action": "hold", "sentence": "<text>" }` | empty and held |
| `{ "action": "fail", "sentence": "<text>" }` | empty, and the job failed naming the deliverable |

- **The sentence is the author's literal string, copied as written and never rendered,** or the engine's own when the header says `true`. `onEmpty.sentence` on a deliverable is a plain string: the snippet placement of R193 is the marker sentence's, a different member.
- **The engine's own sentence** is the draft in `clinician-sentences.md` (the section *Deliverables and checks*): for `hold`, "<Deliverable title> came out empty, so it was not sent."; for `fail`, "<Deliverable title> came out empty, so the job stopped. Check the inputs and run the workflow again." Both go to slice 6's review.
- **Two members are named `empty`, and they differ.** Every node row has `empty: { action, attempts }` (`plan-30-record-names.md`, its row table; R177, R514). A deliverable's row has `empty: { action, sentence }` (R732). Both are ruled. Task 1's contract text says so in one sentence, under each.
- **It replaces nothing** (R46): `state`, `stateReason` and the job's failure stay as `plan-30-record-names.md` leaves them.
- **Can it hold free text or name a patient?** No: package text, and a title from a header literal.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The rule on a check is the first thing built in this area | R715 |
| D2 | The rule is a test of the rule's written form, in `SourceChecks`, and wins over a typing refusal | the review's finding 9; read |
| D3 | The rule runs on a check leaf only | R106, R689 |
| D4 | `message` is a literal string or `null`; an `if` between sentences is not allowed inside `object` | R746 |
| D5 | The four other members are the literal `null` | R747 |
| D6 | A read of another check is accepted; of anything else refused | R730, R748 |
| D7 | The row's `failWith` is read from the rule for `object` too; `null` for a read and for an `if` | R746; R756 for the last two |
| D8 | `empty: { action, sentence }` on a deliverable's row | R46, R732 |
| D9 | The engine's own two sentences are `clinician-sentences.md`'s drafts until slice 6 | the review's finding 16 |
| D10 | One new rewriter step, with a notice | R731 |
| D11 | The 32 copy of `checked-note` lists `["pdf"]` in that folder | R191 |

## Choices this plan makes

- **A check that is a read of another check, or an `if`, has `failWith: null` on its own row.** Publish cannot know which branch a run takes, and the row writer never reads the value. The check that was read has its own row with its own sentence. Ruled: R756. **By R956 every branch of such an `if` is a read of a check,** so a check was always read and "the sentence is on the row of the check that was read" holds for every accepted `if`: an `if` between two `object` branches, which would have had two literal sentences and shown neither, is refused.

## Owner actions (not tasks)

1. Approve the plan once it is on `main`: `sudo factoryctl add area m40 17`, then `sudo factoryctl add plan m40 17 <this file's path>`. The second and third plans are added on their own, as areas `17b` and `17c` (R1012).
2. Create the area's issue (`M40 build, area 17: the publish rules on a check and on a delivery folder, and a deliverable's onEmpty`, label `m40-area`).
3. After the switch on dev: delete the dev 32 records written before it and publish the dev packages again (`plan-07-extraction-rows.md`, P37; as plans 30 to 34).

## Review Focus

1. **A check's row that holds data** → each row of the table; `TheRowsFailWith_IsTheRulesLiteral_NeverTheValues` (a stub value whose `message` holds a marker word; the row holds the rule's literal).
2. **A patient's number kept by name** → `AnObjectCheck_WithPassedFromARead_IsRefused`.
3. **A way round through another node** → `ACheckThatReadsANodesWholeValue_IsRefused`, `…AnItemsElement_IsRefused`, `…FirstOfAList_IsRefused`; and `ACheckThatReadsAnotherCheck_IsAccepted`.
4. **31 changed by accident** → `V31FrozenTests`; no 31 golden moves.
5. **A migrated package silently changed** → `Step_TakesEmailOut_AndWritesANotice`.

---

### Task 1: The contracts, pushed and not pinned

**Files:**
- `external/consultologist-package-format` (`m40-build`): `v32/sentences.json` (the four draft sentences, next free ids); `package-format-v32.md`. **No refusal folder is written here:** the family is an export of the cases the tests hold (read), and Task 4 exports it, as `plan-31-kept-values.md` does in its switch
- `external/consultologist-provenance` (`m40-build`): `provenance-record.md`, storage 13: a deliverable row's `empty`, with the sentence that a node row's `empty` holds `attempts` where a deliverable's holds `sentence`; a check row's `failWith` for a check built with `object`
- Create: `tests/Fixtures/V32Delivery/_contracts/` (a test-only copy, deleted in Task 4)

- [ ] **Step 1:** Write and push; do not move a pin. `scripts/check-v32.py` of each repository passes.
- [ ] **Step 2:** Full build and suite. Commit.

### Task 2: The check rule and the folder rule, written and not called

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/CheckMessages.cs`; `tests/V32Types/CheckMessagesTests.cs`
- Modify: `V32/SourceDeliverables.cs` (the R191 rule behind `bool refuseEmailAndPdf`, `false` until Task 4); `V32/CheckSentences.cs`, `V32/DeliverableSentences.cs`; `tests/V32Source/RefusalPackagesTests.cs` (the four new ids go on the V32 copy's not-shipped lists, the three of a check on the checks' list and the folder's on the one its neighbour S06-026 would be on; without this `EverySentence_TheCheckerCanSay_HasACase` is red the moment the four methods exist, and no case can pass `EveryCase_SaysWhatItClaims` before the rules are called)

**Interfaces:**
- Produces: `public static class CheckMessages { public static IReadOnlyList<SourceRefusal> Check(string checkId, JsonNode expression, string path, Func<string, bool?> isCheckPath, bool placedReadsOnly); public static string? Literal(JsonNode expression); }`. `Literal` gives the `message` literal of an `object`-built check, and is what Task 3's row writer calls.

- [ ] **Step 1:** Tests, one for each row of the table: `AnOperation_IsAccepted`; `AnObject_WithALiteralMessage_AndFourNulls_IsAccepted`; `AnObject_WithMessageNull_IsAccepted`; `AMessageBuiltWithCat_IsRefused`; `AMessageThatIsARead_IsRefused`; `AMessageThatIsAnIf_IsRefused` (D4); `AnObjectCheck_WithPassedFromARead_IsRefused`, and the same for `total`, `uncovered`, `untested`; `ACheckThatReadsAnotherCheck_IsAccepted`; `AnIfBetweenTwoChecks_IsAccepted_WhateverItsConditionReads`; `ACheckThatReadsANodesWholeValue_IsRefused`; `…AnItemsElement_IsRefused`; `…FirstOfAList_IsRefused`; `ACheckInACheckLoopsBody_IsJudgedTheSame`; `ACheckLoopsBodyLeaf_ThatIsItemValueOverAnotherChecksItems_IsRefused` (R925); `AnIfBetweenTwoObjectChecks_IsRefused`, `AnIfWithOneBranchThatIsNoReadOfACheck_IsRefused` (R956); `AReadTheFirstRunCannotPlace_IsPassedOverThere_AndJudgedOnceInTheSecond`; `AnItemPath_IsNeverACheck_InTheSecondRun_WhateverTheLoopIsOver` (a loop over a node's `.items` and one over a check's; both refused with sentence 3); `NoSentence_IsSaidInBothRuns`; `AnObject_WithAMemberMissing_IsNotRefusedHere` (typing's); `SentenceThree_NamesThePath_TheOperation_OrALiteral`; `AComputedNodeOutsideChecks_IsNotJudged`; `Literal_OfAnObject_IsItsMessage`, `Literal_OfARead_IsNull`; `AFolderWithEmailAndPdf_IsRefused_WhenTheRuleIsOn`, `…_IsAccepted_WhenItIsOff`. Run: fail.
- [ ] **Step 2:** Implement. Run the classes, then the full suite. Commit.

### Task 3: The row's literal, the empty object deliverable, the row's `empty` and the rewriter step, written and not wired

**Files:**
- Modify: `V32/Run/RecordRows.cs` (`FailWithLiteral` calls `CheckMessages.Literal` for an `object`, behind `bool objectCheckLiteral`; the deliverable row's `empty`, behind `bool deliverableEmpty`; both `false` until Task 4), `V32/Run/PlanRunner.Deliverables.cs` (`objectDeliverablesCanBeEmpty`; what `onEmpty` did, handed to the row)
- Create: `src/Consultologist.PackageFormat/Migration32/EmailAndPdfStep.cs`, following `plan-02-renames.md`'s `IRewriterStep`; not in the step list until Task 4
- Test: `tests/V32Run/CheckRowTests.cs`, `tests/V32Run/DeliverableEmptyTests.cs`, `tests/V32Renames/EmailAndPdfStepTests.cs`

- [ ] **Step 1:** Tests: `TheRowsFailWith_IsTheRulesLiteral_NeverTheValues`; `AnObjectCheckThatPassed_HasFailWithNull`; `ACheckThatReadsAnotherCheck_HasFailWithNull`; `AnOperationsRow_IsAsAt31`; `AnObjectDeliverable_AllNull_IsEmpty_AndHeld` / `…Fails` / `…IsReleased`; `ANullWholeValue_IsEmpty_NotInvalid` (R67); `ABoolean_ANumber_OrAChoice_IsNeverEmpty`; `ATextDeliverable_IsJudgedAsAt31`; `TheRowsEmpty_IsNull_WhenNotEmpty`; `…HoldsTheAuthorsSentence_AsWritten`; `…HoldsTheEnginesSentence_WhenTheHeaderSaysTrue`; `…IsReleaseWithNullSentence`; `WithTheParametersOff_NoRowChanges`; `Step_TakesEmailOut_AndWritesANotice`; `Step_LeavesAFolderWithOneOfThem`. Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit.

### Task 4: The switch

**Files:**
- Modify: V32's `SourceChecks.cs` (calls `CheckMessages.Check`); the four parameters on; the rewriter's step list (`EmailAndPdfStep`, before `DerivedStep`); `tests/V32Source/RefusalPackages*.cs` (four new cases, one for each new sentence id: a valid `object` check with a literal `message` and four `null`s against one whose `message` is a `cat`; the same against one whose `passed` is a read; a check that reads another check against one that reads a node; a folder with `["pdf"]` against one with both), and `RefusalPackagesTests.cs` (the four ids come off the not-shipped lists)
- Modify, the V32 copies of 31's tests: `tests/V32Resolve/ResolveFixture.cs` (`CheckedNote`: `deliverables/patient` lists `["pdf"]`); `tests/V32Resolve/ResolveCompilerTests.cs` (the copy of `:479-488`, which asserts `["email","pdf"]` with `bundle: zip`: it asserts `["pdf"]`, and the bundle case moves to a folder that lists `["pdf","emr"]` or the builder's choice of two kinds that may stand together); `tests/V32Resolve/CompiledGoldenTests.cs` (the copy of `:99`: the package's description says "delivered by pdf"); `tests/V32Source/SourceDeliverablesTests.cs` (the copy of `:133`: `["email","pdf","emr","zip"]` is now refused; the test of "every kind publishes" uses two lists)
- The submodule pins of `consultologist-package-format` and `consultologist-provenance` move; `tests/Fixtures/V32Delivery/_contracts/` is deleted
- Regenerate: the 32 conformance export; every 32 record golden

**What moves, and nothing else:**
- the 32 copy of `checked-note`: its source (one line), `resolve.json`, `lock.json`, `publish.json`, and its run goldens, from which the `email` delivery row leaves; every golden of the about twenty test classes in `tests/V32Resolve`, `tests/V32Publish`, `tests/V32Engine`, `tests/V32Run` and the offline-run tests that build on `CheckedNote`;
- every 32 record golden: each deliverable row gains `empty`. Of the 8 deliverable rows in the six goldens, 7 gain `null` and 1, the held one in `checked-note-outcomes`, gains the struct; every `recordHash`;
- the conformance families `refusal-packages` (four new folders, exported from the four new cases) and `compiled-documents` (`checked-note`, its description with it);
- **Does not move:** any prompt; any `resolveHash` but `checked-note`'s; `sent-before.json` (`plan-13-catalogues-and-using.md`); any 31 golden; any check's row in the fixtures (all four are operations).

**Earlier plans' tests this task turns:**
- `plan-30-record-names.md`'s member-list test for a deliverable row (the contract's list gains `empty`);
- the V32 copies of the three refusal-suite tests: `EverySentence_TheCheckerCanSay_HasACase` (four ids leave the not-shipped lists and gain cases), `EveryCase_SaysWhatItClaims` (four more cases, each refused through the real check) and `ThePinnedSuite_HoldsEveryCase` (the pin moves to the export that holds them);
- the V32 copies of `V31ContractsTests.TheRecordContract_NamesEveryMemberTheEngineWrites` and `EveryFileKind_HasItsSchema`, if they read the pinned folders;
- every V32 test class built on `CheckedNote` (the builder lists each class in the pull request). **Rewritten by hand, since each asserts `email` and `pdf` together:** the V32 copies of `OrchestratorV31Tests.cs:861`, `:932` and `:1014`, `RecordSealerTests.cs:275`, `DeliverableRowTests.cs:47` and `RecordRoutesTests.cs:153` (it reads the `email` row of `checked-note`; it reads the `pdf` row). The V32 copy of `RecordDocumentTests.cs:58` does **not** turn: its rows are made by hand. The retry-order test (`:932`) keeps its meaning with the one kind the folder now lists: a failed `pdf` send is tried again in order. **Regenerated:** the goldens of the V32 copies of `RunGoldenTests.TheCheckedNoteOutcomes_AreWhatTheRunnerGives` and `OfflineRunTests.AnOfflineRun_GivesWhatTheComposingHostGives_OnCheckedNote`;
- the six record goldens then hold 4 delivery rows, not 6: the two `email` rows of `checked-note` leave (`plan-37` counts from there);
- `plan-34-release.md`'s example package `tests/Fixtures/V32/release/`: its check is built with `object`, so it joins `EveryFixture_PublishesWithTheCheckRule`, and its row now holds its literal. If it was written before this plan with a `message` that is not a literal, or a member that is not `null`, it is corrected here by hand, in the stored form.
- `DeliveryRunnerTests` and `DeliveryChannelsTests` build sends directly and publish nothing; they stay.

- [ ] **Step 1:** Write the failing tests: `EveryFixture_PublishesWithTheCheckRule` (the 22 that publish, and the example packages of plans 17, 22, 23, 25, 26, 28, 31 and 34); `CheckedNote_ListsPdfOnly_AndPublishes`; `TheHeldDeliverable_RecordsItsEmpty`; `TheReleaseFixturesCheckRow_HoldsItsLiteral`.
- [ ] **Step 2:** Wire, move the pins, regenerate. Read the golden diff against the list above; anything else is a **block**.
- [ ] **Step 3:** Full build and suite; `.github/scripts/run-e2e.sh`. Open the pull request into `m40-build` with the runbook's body. Under *Decisions made during build*: each test class changed for `CheckedNote`, and the two kinds chosen for the bundle test.

---

## Carried

- **`plan-37-delivery-row-and-messages.md` and `plan-38-grid-tables.md`:** the rest of area 17.
- **Slice 6, the sentence review (#1483):** the four refusal sentences; the engine's two sentences for an empty deliverable; the step's notice.
- **Area 18:** step 62; the bulk publish door. `EmailAndPdfStep`'s number is 63, written in part 09 § 4.9 (R770).
- **Area 19:** History at 32; a deliverable's `empty` is drawn only from Milestone 41 (R25).
- **Area 20:** the dev run reads a check's `failWith` on the `release` fixture's row.

## Point ruled after the revision (R756, 2026-12-27)

**R756.** The row of a check that reads another check, or chooses between checks with an `if`, has `failWith: null`: such a rule holds no literal of its own. The row of the check it read shows that check's sentence.

## Verification (end to end)

1. `dotnet build Consultologist.sln`, the suite without E2E, and `.github/scripts/run-e2e.sh` are green.
2. The switch's golden diff holds only its "what moves" list.

## Not verified while planning (the builder reports, and stops where noted)

- Anything on 32's shape. Every count and code fact is 31's.
- Whether V32's `SourceChecks` first run can tell a `check.` path from a node's for a check loop's body leaf; the plan lets the second run judge it.
- How many of the V32 test classes built on `CheckedNote` hold a golden that names the `email` row.
- Whether any V32 example package of plans 17 to 34 lists both kinds or builds a check with `object` other than `release`.
- Whether any of those example packages holds a check that is an `if` with a branch that is not a read of a check. R956 refuses it; no fixture of the 25 has an `if` check (all four checks are `terms_subset`). The switch's `EveryFixture_PublishesWithTheCheckRule` shows it, and such a package is the plan's that made it to correct.
- Production packages: whether any lists both kinds or builds a check with `object`.
- Which not-shipped list of the V32 copy each of the four ids belongs on; the lists' names are 31's.

## Revisions (2026-12-27, after the owner's rulings and the independent review)

| Finding or ruling | Handled |
|---|---|
| R729 | Cut from the draft's Part A; one switch |
| R730, R748; the review's O4 | A read of a node that is not a check is refused; a read of another check, and an `if` between checks, are accepted |
| R731 | `EmailAndPdfStep`, with its notice |
| R732 | `empty: { action, sentence }` |
| R746; findings 7 and O2 | The draft said a check's row keeps `message` for life. It does not: it keeps a literal `failWith`. The plan states the fact, the row writer reads the `object`'s literal, and publish requires one |
| R747; O3 | The four other members are the literal `null` |
| Finding 8 | The three test files and the about twenty classes built on `CheckedNote` are named; `plan-34`'s `release` package joins the fixture test |
| Finding 9 | The rule is a test of form, in `SourceChecks`, and wins over a typing refusal |
| Finding 10 | 8 deliverable rows: 7 gain `null`, 1 the struct; the refusal family is one folder for each sentence id |
| Finding 16 | The engine's two sentences are `clinician-sentences.md`'s drafts; `onEmpty.sentence` is copied unrendered |
| The second read, finding 9 | The tests the `["pdf"]` change turns are listed in full: six rewritten by hand, two whose goldens are regenerated; the record goldens hold 4 delivery rows after it |
| The second read, finding 12 | `fail` is on `example-nested-note` and `hold` on `test/general` (they were swapped); the step's number is 63 (R770); R756 is cited as ruled |

## Revisions (2026-12-27, after the third independent read)

Each finding's source was opened before the change.

| Finding or ruling | Change |
|---|---|
| Finding 3 | The refusal family is an export of in-test cases, bound by three tests. Task 1 pushes the sentences only; Task 2 puts the four ids on the V32 copy's not-shipped lists; Task 4 takes them off, adds the four cases and exports. The three tests are named among those the switch turns. The interface names `SourceRefusal` |
| Finding 7 | `RecordDocumentTests.cs:58` is taken off the hand-rewrite list (its rows are hand-made); `RecordRoutesTests.cs:153` and `CompiledGoldenTests.cs:99` are added |
| Finding 11 | Sentence 3 prints a path, an operation's name or "a literal"; `CheckMessages` judges the members present and leaves a missing or extra one to typing; `pass` is "any rule"; the `item.value` leaf over another check's `.items` is stated as not ruled, refused until it is, with a test |
| Finding 13 | The two shapes named `empty` are said to differ, in the plan and in Task 1's contract text |
| Finding 14 | `EmailAndPdfStep` reads `delivery.kinds`, after the rename |
| Finding 12 | Not this plan's: the design's passages that still say a check's row keeps `message` are reported to the planning agent |
| R925 | Ruled after the revision: the `item.value` leaf over another check's `.items` is refused; the "not ruled" wording is removed |

## Revisions (2026-12-28, after the fourth independent read)

Each finding's source was opened before the change.

| Finding or ruling | Change |
|---|---|
| Finding 9 | How the first run puts a read off is written: `isCheckPath` answers `bool?`, `null` for a path the first run cannot place; `Check` takes `placedReadsOnly`, so each sentence is said in one run only. Two tests |
| Finding 10; R956 | In an `if` between checks every branch is a read of a check; any other branch is refused with sentence 3. So an accepted `if` always has a check that was read, and "the sentence is on that check's row" holds. Two tests; one *Not verified* line for the example packages |
| Finding 14 | The test `…_IsRefused_UntilRuled` is renamed: R925 ruled it |
| Findings 1 to 8, 11 to 13, 15 | `plan-37`'s and `plan-38`'s |
| Part 09's "all 63 fixture deliverables" against this plan's 64 | Not this plan's and not recounted here: reported to the planning agent |

## Revisions (2027-01-02, after the fifth independent read)

The finding's sources were opened before the change (R730, R748, R925; this plan's table).

| Finding or ruling | Change |
|---|---|
| 36-1 | The second run answers `false` for every path that begins `item.`, with the reason for each kind of loop; one test. No `item.` read is accepted |
| R1012 | This plan is area `17`; `plan-37` and `plan-38` are `17b` and `17c`. The "not checked" note on the branch name is gone; Owner actions 1 and 2 give the two commands and the issue; commits as `plan-03` words them |

