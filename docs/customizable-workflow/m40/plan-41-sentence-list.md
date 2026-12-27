# specVersion 32 the list for the sentence review Implementation Plan (Milestone 40, area 18, third pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-27 in planning. It is not approved.** A first draft held all of area 18 in one plan. The owner ruled its thirteen points (R759 to R771), and R759 cut the area into three pull requests; this is the third. An independent reviewer, who did not write the draft, then read it against the sources; its findings are applied (R772 to R779 rule the points it raised, none of them on this part). The section *Revisions* at the end lists what changed. A second independent reader, who wrote no plan and saw no earlier review, read it on 2026-12-27; its findings are applied (R861 to R864 rule its points, none of them on this part).

## Context

Area 18 is three pull requests (R759): `plan-39-last-steps-and-proof.md`, `plan-40-republish-door.md`, and this plan. It is built after both.

`names.md`, ruling 19, is the sentence review (#1483): the agent checks every sentence the engine can say against the seven rules and proposes changes in a table; the owner rules each sentence a clinician reads and each author sentence proposed for change; it runs once, in slice 6. The owner ruled where it sits (R760): the list is gathered here; the owner rules the wordings at a sitting of the owner's choosing (R85, R87); the ruled wordings are applied in area 20; and the sentences area 19 adds are added to the list by area 19's plan.

Its branch is written as `m40-area-18c`, into `m40-build`; the name is not checked against factoryctl. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Not this plan's:** rewording anything; the owner's sitting; applying the ruled wordings (area 20); area 19's sentences.

**Goal:** one document holds every sentence that 32 as built through `plan-40` can say or show, each with its audience, its wording as built, 31's wording where it had one, and a proposed wording where a rule is broken; and a test fails when the engine can say a sentence the document lacks.

**Architecture:** no engine behaviour changes. The document is written from what is built, and then reconciled against two checklists: each plan's own list of its drafts, and `clinician-sentences.md`. A machine-read index beside it lets a test hold the document to the code.

**Tech Stack:** .NET 10, xUnit. No new package.

**Spec:** `docs/customizable-workflow/m40/names.md`, ruling 19; `clinician-sentences.md`; the seven rules, `docs/customizable-workflow/package-format-v31/index.md` § 7 (read, not edited); `design-rulings.md` R85, R87, R339, R635, R664, R714, R723, R760; plans 01 to 40, each one's list of drafts.

## Counted and read for this plan (2026-12-27)

| Fact | Basis |
|---|---|
| `clinician-sentences.md` holds 63 of 31's sentences with a 32 draft each, and 49 rows under "New at 32". 2 rows are withdrawn (R714). That is the 112 `milestone-size.md` counts | counted by the reviewer; the 63 is the file's own heading |
| The rows under "New at 32" have no sentence id | read by the reviewer |
| `names.md`, ruling 19, speaks of all 412 sentences of 31's contract | read |
| Nearly every plan lists its new sentences as drafts for slice 6; the phrase differs from plan to plan, and `plan-01` adds none | searched: the word "draft" is in 37 of 38 plans, but that count includes each plan's own preface, so it says little; the reviewer counted 24, 30 or 35 by phrase |
| **Some plans give no sentence text at all,** only "listed in the pull request": plans 05, 08, 12, 24 and 31, of ten sampled by the second reader (05, 08, 12, 20, 24, 28, 31, 34, 35, 37) | read by the second reader |
| A classifier's question that the agent writes is in a hand-edit folder's `files/`, in a header's `question` member, and not in its `notices.json` | read by the second reader; `plan-23` D6, `plan-39` D4 |
| 31's sentence classes hold 32 members that are not public, and some sentences are methods with parameters, whose wording reflection cannot read | counted by the second reader |
| S04-005, a `while` that reaches its bound: R194 ruled what it does (as at 31). `clinician-sentences.md`, "Not sure", point 2, still says the rule is left to slice 6 and offers a plainer wording | read, `design-rulings.md` R194; `clinician-sentences.md` lines 287-290 |
| Some sentences a person reads are not in `sentences.json` or a constant: lines drawn in the Web's markup (`RunView31.razor`, `DeliverableRow31.razor`, and `DeliveryRow31.razor`, which `plan-37` changes for a 32 job); the email reply composed in shared code (`EmailIntakeReply.Compose`, `plan-37`); the mail's own lines (`plan-37`); a row's reason (`plan-25`); the release page's fallback lines (`plan-35`) | read by the reviewer, by sampling plans 03, 04, 05, 09, 13, 15, 19, 21, 25, 27, 33 to 37 |
| Some notices are written by hand and not by a rewriter step: each hand-edit folder's `notices.json` (`plan-19` D7; `plan-39`), and R664's warning | read |
| `plan-40` drafts thirteen sentences for the door | read |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `scripts/m39-build/`, the runbook, every approved plan's file, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen,** and no shared file changes. This plan writes one document, one data file and one test.
- **Nothing is reworded.** No row of `sentences.json`, no constant, no markup and no golden changes.
- **The owner rules every sentence a clinician reads** (R85). The document proposes; it decides nothing.
- **The document is in a public repository.** It holds sentences and ids only: no account id, no run's text, nothing from production.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"`.
- **Fictional inputs only.**

## The document

`docs/customizable-workflow/package-format-v32/sentence-review.md`, with `sentence-review.json` beside it as its index.

**One row for each sentence, from each of these sources:**

| Source | How the builder finds its rows |
|---|---|
| The contract | every row of `v32/sentences.json` |
| Area sentences in V32's code | every constant and method of V32's sentence classes (the copies of 31's `…Sentences` classes and those the plans added), public or not. A method with parameters is a row whose wording is what the method returns when each parameter is given its own name in angle brackets (`<package>`, `<n>`) |
| Sentences in shared code that a 32 job reaches | `EmailIntakeReply.Compose`; the mail's subject and body lines; the failed job's message (`plan-37`); the address-check message; an operator alert's lines |
| The Web's lines for a 32 job | text in the markup and code of the components a 32 job draws: the run view, the deliverable and delivery rows, the release and log screens (`plan-35`), the diagram's "not placed" and placement lines (`plan-28`), the Markdown preview. **Every file of those folders is accounted for:** each is in the index's `files`, or in its `filesWithNone` with no row |
| A row's reason and a log entry's words | each string the row writer or the events log writes as a reason (`plan-25`, `plan-33`, `plan-37`) |
| The rewriter's notices | each notice a step of `Migration32/` can write |
| Hand-written notices | every `notices.json` under `tests/Fixtures/V32HandEdits/`, and R664's warning |
| Questions the agent wrote | every `question` member of a header under a hand-edit folder's `files/` (`plan-23`, `plan-39` D4), audience `model` |
| The scripts' lines to an operator | `migrate-`, `format-`, `check-`, `snapshot-` and `republish-…-v32.cs` |

**For each row:** an id (the contract's, or `<file>#<name>` for one that has none); its audience (clinician, author, operator, model); 31's wording if it had one; the wording as built; the rule of the seven it breaks, if any; a proposed wording, if any. A sentence a clinician reads carries `clinician-sentences.md`'s draft beside it.

**Clinician rows come first,** in `clinician-sentences.md`'s own sections, so the owner's sitting reads one table from top to bottom.

**A sentence a model reads** (an instruction's marker sentence, a classifier's question written by the agent, the join text) is listed with audience `model`, and is not proposed for change by the seven rules, which are for people.

## The two reconciliations

The document is written from the code, and the code cannot say what a plan meant to add. So two lists are held against it, and each difference is written into the document's last section, *Not found*.

1. **Against each plan's own list of drafts.** For each of plans 02 to 40, the builder reads the plan's draft sentences (the lines it marks as drafts, its "Draft sentences" lists, and the sentences in its decision on drafts) and its pull request's description, and finds each in the document. A draft a plan lists that the code does not hold is a row of *Not found* with the plan's number. **A plan that gives no sentence text** (plans 05, 08, 12, 24 and 31 at least) is reconciled against its pull request's description alone; the builder lists every such plan in *Not found*'s preface, so the owner knows which plans this guard rests on a description for. A plan whose pull request lists none either is named there as "no list".
2. **Against `clinician-sentences.md`.** Each of the 63 rows is joined by its sentence id. Each of the 49 rows under "New at 32" has no id, so it is joined by hand: the builder writes, for each, the id of the document's row it matches, in a table in *Not found*'s first part, or "no match". The 2 withdrawn rows are listed as withdrawn and are not matched (R714).

A row of `clinician-sentences.md` with no match, or a clinician sentence in the code with no row there, is not a block. It is listed, since the owner's sitting is where it is settled.

## Flagged for the sitting

Carried by earlier plans, each to be a marked row:

- every sentence that says "7 days" (R723);
- a retry that speaks of "placement <n> of macro '<id>'", words a model never sees (`plan-28`, `plan-29`);
- R635's statement on unused calls;
- the two drafts for a row that did not run (`plan-25`);
- the failed job's message, and whether it suits a job stopped by its time limit (`plan-37`);
- the retry wording of the release screen (`plan-35`);
- the door's thirteen sentences (`plan-40`);
- the two withdrawn sentences, which stay withdrawn (R714);
- S04-005, a `while` that reaches its bound: the rule is R194's (as at 31), so only its wording is before the owner; `clinician-sentences.md` offers "stopped after 3 passes, the most allowed; its condition still held".

## After this plan

- **Area 19's plan appends its sentences** to the document and the index, in the same form (R760). The test below then holds them too. So do `plan-44`, `plan-45` and `plan-47` of area 20, each in the task that adds a sentence. Every later plan names the test class at its one path, `tests/V32Scaffold/SentenceReviewTests.cs`.
- **The owner's sitting** rules the clinician rows and each author row proposed for change.
- **Area 20 applies the ruled wordings** in one change to `sentences.json`, the constants, the markup and the goldens that hold a sentence (R760).

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | One document, written from what is built, then reconciled against each plan's list and against `clinician-sentences.md`. | `names.md`, ruling 19; the check, finding 17 |
| D2 | The document's index is a data file, and a test holds it to the code. | judgement |
| D3 | Sentences outside `sentences.json` and the constants are found by a list of files the builder writes into the index, each with the count of rows taken from it. Every other file of the folders a 32 job draws is listed as holding none, so a file added later fails the test until it is put in one list. | the check, finding 17; the second read, finding 12 |
| D6 | A parameterised sentence is indexed as its method called with each parameter's name in angle brackets; members that are not public are read too. | the second read, finding 12 |
| D4 | Nothing is reworded here. | R760 |
| D5 | A sentence a model reads is listed and not proposed for change. | the seven rules are for people |

## Owner actions (not tasks)

1. **The sitting,** at a time of the owner's choosing: rule each clinician row, each author row proposed for change, and each row of *Not found* (R85, R87).
2. **Area 20** applies the wordings; nothing is applied before the sitting.

## Review Focus

1. **A sentence the engine can say that the document lacks** → `EverySentenceTheEngineCanSay_IsInTheReview` (Task 1).
2. **A sentence in markup or shared code, missed because it is no constant** → `EveryListedFile_YieldsTheRowsTheIndexCounts`; `EveryFileA32JobDraws_IsListed_OrDeclaredToHoldNone` (Task 1).
3. **A clinician row with no draft beside it** → `EveryClinicianRow_CarriesItsDraft_OrIsListedNotFound` (Task 1).
4. **A hand-written notice or question left out** → `EveryHandEditNotice_IsInTheReview`; `EveryQuestionTheAgentWrote_IsInTheReview` (Task 1).
5. **A row for a withdrawn sentence proposed again** → `TheTwoWithdrawnRows_AreMarkedWithdrawn` (Task 1).

---

### Task 1: The document, its index and its test

**Files:**
- Create: `docs/customizable-workflow/package-format-v32/sentence-review.md`
- Create: `docs/customizable-workflow/package-format-v32/sentence-review.json` (a list of rows `{ id, audience, source, file, built }`; a list `files` of `{ path, rows }` for the sources that are not the contract or a sentence class; a list `folders` of the Web and shared folders a 32 job draws; and a list `filesWithNone` of the paths under those folders that hold no sentence)
- Test: `tests/V32Scaffold/SentenceReviewTests.cs`

- [ ] **Step 1:** Write the failing tests.
  - `EverySentenceTheEngineCanSay_IsInTheReview`: every row of `v32/sentences.json`, and every constant and method of V32's sentence classes found by reflection, public or not (`BindingFlags.NonPublic` too), has a row in the index with the same wording. A method is called with each `string` parameter set to its own name in angle brackets and each number to a fixed marker; a method whose parameters reflection cannot fill is listed by name in the index's `readByHand` and the test asserts that list is what the commit message names.
  - `EveryFileA32JobDraws_IsListed_OrDeclaredToHoldNone`: every `.razor`, `.razor.cs` and `.cs` file under each entry of `folders` is in `files` or in `filesWithNone`, and in one only.
  - `EveryQuestionTheAgentWrote_IsInTheReview`: every `question` line of every header under `tests/Fixtures/V32HandEdits/*/files/` is a row with audience `model`.
  - `EveryListedFile_YieldsTheRowsTheIndexCounts`: for each entry of `files`, the file exists and the index holds that many rows whose `file` is its path, each `built` text found in the file.
  - `EveryHandEditNotice_IsInTheReview`: every `text` of every `notices.json` under `tests/Fixtures/V32HandEdits/` is a row.
  - `EveryClinicianRow_CarriesItsDraft_OrIsListedNotFound`, and `TheTwoWithdrawnRows_AreMarkedWithdrawn`, reading the document's tables.
  - `TheDocument_AndItsIndex_Agree`: the same ids, once each.
- [ ] **Step 2:** Write the document and the index from the eight sources. List in the commit message each file added to `files` and how it was found (a search for string literals in the components and classes a 32 job reaches).
- [ ] **Step 3:** Make the two reconciliations and write *Not found*.
- [ ] **Step 4:** Check each row against the seven rules and write the proposed wordings. Mark the rows of *Flagged for the sitting*.
- [ ] **Step 5:** Full build and suite. Open the pull request into `m40-build`. Its description is: the count of rows by audience; the rows proposed for change, clinician rows first; *Not found*; the files of D3; and what the method cannot see (below).

---

## Verification (end to end)

1. `dotnet build Consultologist.sln` and the suite are green.
2. Adding a row to a scratch copy of `v32/sentences.json` makes `EverySentenceTheEngineCanSay_IsInTheReview` fail; the builder shows this once and does not commit it.
3. A reader can go from any row of `clinician-sentences.md` to a row of the document, or to *Not found*.

## Not verified while planning (the builder reports, and stops where noted)

- That V32's sentences are all in classes reflection can list; a sentence built by joining strings in a method is found only by reading. The builder says which classes it read by hand.
- **What the method cannot see, said in the pull request:** a sentence in a file outside the listed `folders`; a file wrongly put in `filesWithNone`, which only a reader catches; a sentence built by joining strings; and a draft of a plan that gave no text and whose pull request did not list it. `EveryFileA32JobDraws…` makes a missed file inside the folders fail; the first reconciliation is the guard for the rest, and it is only as good as each plan's own list.
- How many rows there will be; `names.md` speaks of 412 for 31's contract alone.
- Whether each of the 49 "New at 32" rows was built as drafted, or at all.
- The plans' pull request descriptions, which do not exist until the plans are built.
- The seven rules at source: read through `clinician-sentences.md`'s copy.

## Names this plan invents

`sentence-review.md`, `sentence-review.json`, its member names (`folders`, `filesWithNone`, `readByHand` among them), `SentenceReviewTests` and every test name, the section name *Not found*, and the branch `m40-area-18c`. None is checked against factoryctl.

## Revisions

| Source | Change |
|---|---|
| R759, R760 | Area 18 cut into three plans; this one holds the list. Area 19 appends; area 20 applies |
| The check, finding 17 | The document is reconciled against each plan's own list of drafts and against `clinician-sentences.md`; the Web's markup, shared mail code, hand-written notices, mail lines, row reasons and fallback lines are sources; the "New at 32" rows are joined by hand; `names.md` ruling 19 and #1483 cited; "not from the plans" removed |
| The check, finding 20 | The count of plans that list drafts is given as searched, with the reviewer's three counts |
| The second read, finding 12 | Members that are not public and methods with parameters are read; every file of the folders a 32 job draws is listed or declared to hold none; the agent's classifier questions are a source; the plans that give no sentence text are named; the test class's one path is said for later plans; the count of plans is said to include prefaces |
| The second read, K42 | S04-005 is flagged for the sitting as a wording only, since R194 ruled the rule |
