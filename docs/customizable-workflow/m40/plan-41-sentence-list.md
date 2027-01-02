# specVersion 32 the list for the sentence review Implementation Plan (Milestone 40, area 18, third pull request; area id `18c`)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-27 in planning. It is not approved.** A first draft held all of area 18 in one plan. The owner ruled its thirteen points (R759 to R771), and R759 cut the area into three pull requests; this is the third. An independent reviewer, who did not write the draft, then read it against the sources; its findings are applied (R772 to R779 rule the points it raised, none of them on this part). The section *Revisions* at the end lists what changed. A second independent reader, who wrote no plan and saw no earlier review, read it on 2026-12-27; its findings are applied (R861 to R864 rule its points, none of them on this part). A third independent reader read the plan as revised, on 2026-12-27; its findings are applied, each after its source was opened (R889 to R916 rule that read's points, none of them on this part). A fifth independent reader read it on 2027-01-02; its findings are applied, with R1012, and none needed a ruling. The drafts that the fifth read's revisions added to plans 04 to 40 were then searched for, and each is held to a source below.

## Context

Area 18 is three pull requests (R759): `plan-39-last-steps-and-proof.md`, `plan-40-republish-door.md`, and this plan. It is built after both.

`names.md`, ruling 19, is the sentence review (#1483): the agent checks every sentence the engine can say against the seven rules and proposes changes in a table; the owner rules each sentence a clinician reads and each author sentence proposed for change; it runs once, in slice 6. The owner ruled where it sits (R760): the list is gathered here; the owner rules the wordings at a sitting of the owner's choosing (R85, R87); the ruled wordings are applied in area 20; and the sentences area 19 adds are added to the list by area 19's plan.

The build is run by factoryctl into `m40-build`, as area `18c` on branch `m40-area-18c` (R1012: the third plan of an area takes the area's id with a `c`). The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Not this plan's:** rewording anything; the owner's sitting; applying the ruled wordings (area 20); area 19's sentences.

**Goal:** one document holds every sentence that 32 as built through `plan-40` can say or show, each with its audience, its wording as built, 31's wording where it had one, and a proposed wording where a rule is broken; and a test fails when the engine can say a sentence the document lacks.

**Architecture:** no engine behaviour changes. The document is written from what is built, and then reconciled against two checklists: each plan's own list of its drafts, and `clinician-sentences.md`. A machine-read index beside it lets a test hold the document to the code.

**Tech Stack:** .NET 10, xUnit. No new package.

**Spec:** `docs/customizable-workflow/m40/names.md`, ruling 19; `clinician-sentences.md`; the seven rules, `docs/customizable-workflow/package-format-v31/index.md` § 7 (read, not edited); `design-rulings.md` R85, R87, R339, R635, R664, R714, R723, R760, R892, R897, R1012, R1015, R1028, R1036, R1044; plans 01 to 40, each one's list of drafts.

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
| S04-005, a `while` that reaches its bound: R194 ruled what it does (as at 31). `clinician-sentences.md`, "Not sure", point 2, now says so in the same point, and offers a plainer wording | read, `design-rulings.md` R194; `clinician-sentences.md`, "Not sure", point 2 |
| Some sentences a person reads are not in `sentences.json` or a constant: lines drawn in the Web's markup (`RunView31.razor`, `DeliverableRow31.razor`, and `DeliveryRow31.razor`, which `plan-37` changes for a 32 job); the email reply composed in shared code (`EmailIntakeReply.Compose`, `plan-37`); the mail's own lines (`plan-37`); a row's reason (`plan-25`); the release page's fallback lines (`plan-35`) | read by the reviewer, by sampling plans 03, 04, 05, 09, 13, 15, 19, 21, 25, 27, 33 to 37 |
| Some notices are written by hand and not by a rewriter step: each hand-edit folder's `notices.json` (`plan-19` D7; `plan-39`), and R664's warning | read |
| `plan-40` drafts fifteen sentences for the door | read, as revised after the third read |
| **The operator alerts' sentences are in no sentence class and in no shared file:** they are the fixed sentences of `src/Consultologist.Api/V32/OperatorAlerts.cs`, 31's six as copied and the three `plan-34` adds (D25) | read, `plan-34-release.md`, "The alerts' kinds" and D25; `Api/V31/OperatorAlerts.cs` |
| The fifth read's revisions (2027-01-02) added drafts to plans 04 to 40, some with no text. The section *Drafts added by the fifth read* lists those found | searched on 2027-01-02: each plan's revisions rows of that date and the lines that revision added which say "draft", then the passage each names. The revisions of `plan-36`, `plan-37`, `plan-38` and `plan-40` held no such line at the time of the search, and may not have been finished |
| Help's note, the two Profile cards' notes and the locale card's note are drawn by a page and not by a job; the first three say "31" when this plan is built | read, `Pages/Help.razor`, `Shared/Profile/TimeZoneCard.razor`, `LetterDetailsCard.razor`; `plan-09-locale.md`, D17; `plan-42`, § 4 |
| A hand-edit folder may sit two levels down (`V32HandEdits/test/general/files/`), and a moved classifier's question is inside a macro header's `classifier` struct, not at the header's top | read by the fifth reader: `plan-19`, Task 4's files; `plan-23`, Task 5's files; `plan-26`, the table of the rewriter; `plan-39`, the table of the two macro packages |
| The rewriter's notices are plain sentences written by each step's builder (R339) and need not be in a sentence class; the scripts' lines are in `scripts/` and in the format library's script classes. Neither is in a folder a 32 job draws | read, `plan-39`, `plan-40`; the third read, finding 13 |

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
| Area sentences in V32's code | every constant and method of V32's sentence classes (the copies of 31's `…Sentences` classes and those the plans added), public or not. A method with parameters is a row whose wording is what the method returns when each parameter, a number too, stands as its own name in angle brackets (`<package>`, `<n>`) |
| Sentences in the Api's code, outside the sentence classes, that a 32 job reaches | in shared code: `EmailIntakeReply.Compose` and the email door's refusals (R1015's among them, where `plan-08` as built writes it there and not in the contract); the mail's subject and body lines; the failed job's message (`plan-37`); the address-check message. In V32's own code: the operator alerts' fixed sentences, `src/Consultologist.Api/V32/OperatorAlerts.cs`, which holds 31's six as copied and the three of `plan-34` (D25). That file is an entry of `files`, and the test fails when it is not |
| The Web's lines for a 32 job | text in the markup and code of the components a 32 job draws: the run view, the deliverable and delivery rows, the release and log screens (`plan-35`), the diagram's "not placed" and placement lines (`plan-28`), the Markdown preview. **Every file of those folders is accounted for:** each is in the index's `files`, or in its `filesWithNone` with no row. **And four notes that a page draws and no job does,** each in a file that is an entry of `files`: the three that say which versions use a page or a card (`Pages/Help.razor`, `Shared/Profile/TimeZoneCard.razor`, `Shared/Profile/LetterDetailsCard.razor`), in 31's words as built here, which `plan-42` rewords; and the locale card's note (`Shared/Profile/LocaleCard.razor`; `plan-09`, D17) |
| A row's reason and a log entry's words | each string the row writer or the events log writes as a reason (`plan-25`, `plan-33`, `plan-37`) |
| The rewriter's notices | each notice a step of `Migration32/` can write. The folder `src/Consultologist.PackageFormat/Migration32/` is one of the index's `folders`, so each of its files is in `files` or in `filesWithNone` |
| Hand-written notices | every `notices.json` under `tests/Fixtures/V32HandEdits/`, and R664's warning |
| Questions the agent wrote | every `question`, at the top of a header or inside its `classifier` struct (`plan-26`), in every file under a `files/` folder anywhere below `tests/Fixtures/V32HandEdits/`, at any depth (`test/general`'s folder is two levels down); `plan-23`, `plan-39` D4; audience `model` |
| The scripts' lines to an operator | `migrate-`, `format-`, `check-`, `snapshot-` and `republish-…-v32.cs`, and the format library's class behind each (`RepublishScript.cs` and its like). Each of those files is an entry of `files`, with its count of rows; the test fails when one is missing from the list. A line a later plan gives a script is gathered here (the line `migrate-workflow-package.cs` prints when `plan-39`'s reading list refuses a second entry; `plan-21`'s line for a drawing that was not compared, R1026) |

**For each row:** an id (the contract's, or `<file>#<name>` for one that has none); its audience (clinician, author, operator, model); 31's wording if it had one; the wording as built; the rule of the seven it breaks, if any; a proposed wording, if any; and two columns left empty for the sitting, `Ruling` and `Ruled wording`, which whoever holds the sitting with the owner fills (`plan-45`, D6). A sentence a clinician reads carries `clinician-sentences.md`'s draft beside it.

**Clinician rows come first,** in `clinician-sentences.md`'s own sections, so the owner's sitting reads one table from top to bottom.

**A sentence a model reads** (an instruction's marker sentence, a classifier's question written by the agent, the join text) is listed with audience `model`, and is not proposed for change by the seven rules, which are for people.

## The two reconciliations

The document is written from the code, and the code cannot say what a plan meant to add. So two lists are held against it, and each difference is written into the document's last section, *Not found*.

1. **Against each plan's own list of drafts.** For each of plans 02 to 40, the builder reads the plan's draft sentences (the lines it marks as drafts, its "Draft sentences" lists, the sentences in its decision on drafts, **and each row of its revisions tables that names a draft, with the passage that row points to**) and its pull request's description, and finds each in the document. A draft a plan lists that the code does not hold is a row of *Not found* with the plan's number. **A plan that gives no sentence text** (plans 05, 08, 12, 24 and 31 at least; and plans 26 and 30 for their refusal of a stored plan) is reconciled against its pull request's description alone; the builder lists every such plan in *Not found*'s preface, so the owner knows which plans this guard rests on a description for. A plan whose pull request lists none either is named there as "no list".
2. **Against `clinician-sentences.md`.** Each of the 63 rows is joined by its sentence id. Each of the 49 rows under "New at 32" has no id, so it is joined by hand: the builder writes, for each, the id of the document's row it matches, in a table in *Not found*'s first part, or "no match". The 2 withdrawn rows are listed as withdrawn and are not matched (R714).

A row of `clinician-sentences.md` with no match, or a clinician sentence in the code with no row there, is not a block. It is listed, since the owner's sitting is where it is settled.

## Drafts added by the fifth read (2027-01-02)

The fifth read's revisions added these to plans 04 to 40 after this plan was last read against them. Each is gathered by a source of the table above; the builder finds each as a row, or writes it into *Not found*. The list is what a search found, not a bound: the first reconciliation still reads every plan.

| Draft | Plan | The source that gathers it |
|---|---|---|
| The email door's refusal when the reader could not list every attachment: "too many", with no number; no text given | `plan-08`, D12 (R1015) | the contract, where its Task 1's `sentences.json` holds it; else the Api's code, the email door's refusals |
| "This input takes one spreadsheet. Send one CSV or XLSX file." | `plan-11`, D14 (R1028) | the contract (`sentences.json`, its D12's drafts) |
| A derived fault on an `agent` or `detect` node: each of `Read`'s five has its own sentence | `plan-22`, D3 | the contract |
| A stored plan that an earlier 32 build wrote is refused at a job's start, with a sentence that says to publish the package again: a flow entry with no `if`; a node entry with no `generatedFrom`; a placement site that begins `macro-folder.`. No text given | `plan-24`, D7; `plan-26`, D14; `plan-30`, Task 3 (R877, R963) | the contract (each plan's Task 1, `sentences.json`) |
| The start refusal for a stored plan with no `number`, and two new reply faults with the next two free `S05` ids | `plan-28`, D10 and Task 1 | the contract |
| The start refusal for `prompt.ordered` with no `markers`; and the refusal of an empty marker sentence, which now also refuses one that is blank once its snippets are filled | `plan-29`, D10, D12 (R1036) | the contract. R1036 adds no sentence: the row is the existing one, and its wording must suit both cases |
| A notice for two inline formats of one type with different descriptions; a notice only where a package's reads were renamed | `plan-14`, D3 (R1021); `plan-18`, D2 | the rewriter's notices |
| "A released document may have been sent and is not in the log."; "A release cannot be sent: its workflow cannot be read."; "A release could not be sent." | `plan-34`, "The alerts' kinds", D25 | the Api's code: `V32/OperatorAlerts.cs`; audience operator |
| "The log does not show whether this was sent to *destination*." | `plan-35`, the log's table and D7a (R1044) | the Web's lines, the release and log screens |
| The format script's line for a drawing that was not compared | `plan-21`, D8, D13 (R1026) | the scripts' lines |
| "'<package>' already has an entry with no version in '<file>'. Fill in its version before adding another.", which the migrate script prints before it exits 1 | `plan-39`, *The reading list* and Task 4 (D8) | the scripts' lines (`migrate-workflow-package.cs`) |
| Drafts the same revisions restated, each with its words or its case in its plan: `plan-06`, D18; `plan-12`, D11; `plan-14`, D10 ("'format' holds a whole schema. …"); `plan-16`, D15; `plan-17`, D9, D10 and D13 (the retry's text, audience `model`; "A quote in the reply was not found in the text it names."; the start refusal on a host that does not compose) | those plans | the contract or a V32 sentence class, as each plan's Task 1 builds it; found by the first reconciliation |

`plan-08`'s D3 and its sentence were deleted by R1015: no row is expected for a bare read of an optional boolean.

## Flagged for the sitting

Carried by earlier plans, each to be a marked row:

- every sentence that says "7 days" (R723);
- a retry that speaks of "placement <n> of macro '<id>'", words a model never sees (`plan-28`, `plan-29`);
- R635's statement on unused calls;
- the two drafts for a row that did not run (`plan-25`);
- the failed job's message, and whether it suits a job stopped by its time limit (`plan-37`);
- the retry wording of the release screen (`plan-35`);
- the door's fifteen sentences (`plan-40`);
- the link-only send's reason and its message, after a release to the chart only (R892; `plan-37` D14);
- R664's warning as R897 widened it ("or the macro's text is placed although the condition is false"), which is a source row of the rewriter's notices and is marked for the sitting too (`plan-29`);
- the plain notice for a rewrite that keeps its meaning ("rewritten, same meaning"; `plan-23`, the fourth read's finding 4);
- the formatter's ten sentences, five of them new (`plan-21`, D6);
- the operator's startup line on what the prompt and response lines carry (`plan-31`, Task 3; audience operator);
- the log's line for a release whose tries were spent, reason `tries_spent` (R964; `plan-35`'s log table);
- check sentence 3, which prints the read's path, the operation's name or "a literal" (`plan-36`);
- the release door's refusal when a deliverable's kinds cannot be read, `package_unavailable`, and the copy's stop on `seal_failed`, which reuses the "not available" sentence (`plan-34`, `plan-33`, `plan-35`; R933, R935);
- every row of *Drafts added by the fifth read*, and among them as **one group** the refusals that say to publish the package again (`plan-24` D7, `plan-26` D14, `plan-27` D8, `plan-28` D10, `plan-29` D10, `plan-30`; `plan-27`'s revisions count seven drafts of one meaning), so the owner can rule one wording for them;
- the two withdrawn sentences, which stay withdrawn (R714);
- S04-005, a `while` that reaches its bound: the rule is R194's (as at 31), so only its wording is before the owner; `clinician-sentences.md` offers "stopped after 3 passes, the most allowed; its condition still held".

## After this plan

- **Area 19's plan appends its sentences** to the document and the index, in the same form (R760). The test below then holds them too. So do `plan-44`, `plan-45` and `plan-47` of area 20, each in the task that adds a sentence. Every later plan names the test class at its one path, `tests/V32Scaffold/SentenceReviewTests.cs`. A later plan that moves a sentence out of a file `EveryFileTheSourcesNameOutsideTheFolders_IsInFiles` names puts the new file's path in that test (`plan-42`, Task 4, for the three notes).
- **The owner's sitting** rules the clinician rows and each author row proposed for change.
- **Area 20 applies the ruled wordings** in one change to `sentences.json`, the constants, the markup and the goldens that hold a sentence (R760).

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | One document, written from what is built, then reconciled against each plan's list and against `clinician-sentences.md`. | `names.md`, ruling 19; the check, finding 17 |
| D2 | The document's index is a data file, and a test holds it to the code. | judgement |
| D3 | Sentences outside `sentences.json` and the constants are found by a list of files the builder writes into the index, each with the count of rows taken from it. Every other file of the folders a 32 job draws, and of `Migration32/`, is listed as holding none, so a file added later fails the test until it is put in one list. The five scripts and their library classes are named in the test itself, so none can be left out of `files`; so are the five files the sources name that lie outside `folders` (`V32/OperatorAlerts.cs` and the four notes' files). | the check, finding 17; the second read, finding 12; the third read, finding 13; the fifth read, finding 41-2 |
| D6 | A parameterised sentence is indexed as its method called so that each parameter, a number too, stands as its name in angle brackets; members that are not public are read too. A sentence whose words change with a number has one row for each form, written by hand. | the second read, finding 12; the third read, finding 12 |
| D4 | Nothing is reworded here. | R760 |
| D5 | A sentence a model reads is listed and not proposed for change. | the seven rules are for people |

## Owner actions (not tasks)

1. **Approve the plan once it is on `main`:** `sudo factoryctl add area m40 18c`, then `sudo factoryctl add plan m40 18c <this file's path>`, and the area's issue (`M40 build, area 18c: …`). The id is `18c` (R1012); `add plan` on `18` or `18b` would replace `plan-39`'s or `plan-40`'s pin.
2. **The sitting,** at a time of the owner's choosing: rule each clinician row, each author row proposed for change, and each row of *Not found* (R85, R87).
3. **Area 20** applies the wordings; nothing is applied before the sitting.

## Review Focus

1. **A sentence the engine can say that the document lacks** → `EverySentenceTheEngineCanSay_IsInTheReview` (Task 1).
2. **A sentence in markup or shared code, missed because it is no constant** → `EveryListedFile_YieldsTheRowsTheIndexCounts`; `EveryFileA32JobDraws_IsListed_OrDeclaredToHoldNone`; `EveryFileTheSourcesNameOutsideTheFolders_IsInFiles` (Task 1).
3. **A clinician row with no draft beside it** → `EveryClinicianRow_CarriesItsDraft_OrIsListedNotFound` (Task 1).
4. **A hand-written notice or question left out** → `EveryHandEditNotice_IsInTheReview`; `EveryQuestionTheAgentWrote_IsInTheReview` (Task 1).
5. **A row for a withdrawn sentence proposed again** → `TheTwoWithdrawnRows_AreMarkedWithdrawn` (Task 1).

---

### Task 1: The document, its index and its test

**Files:**
- Create: `docs/customizable-workflow/package-format-v32/sentence-review.md`
- Create: `docs/customizable-workflow/package-format-v32/sentence-review.json` (a list of rows `{ id, audience, source, file, built, ruling, ruledText }`, the last two `null` as this plan builds them and filled from the document's two columns by `plan-45`'s Task 2; a list `files` of `{ path, rows }` for the sources that are not the contract or a sentence class; a list `folders` of the Web and shared folders a 32 job draws, and `src/Consultologist.PackageFormat/Migration32/`; a list `filesWithNone` of the paths under those folders that hold no sentence; and a list `readByHand` of the sentence methods the test cannot call, by name)
- Test: `tests/V32Scaffold/SentenceReviewTests.cs`

- [ ] **Step 1:** Write the failing tests.
  - `EverySentenceTheEngineCanSay_IsInTheReview`: every row of `v32/sentences.json`, and every constant and method of V32's sentence classes found by reflection, public or not (`BindingFlags.NonPublic` too), has a row in the index with the same wording. A method is called with each `string` parameter set to its own name in angle brackets and each number parameter set to a sentinel number no sentence holds; in what it returns, the sentinel's printed form is replaced by the parameter's name in angle brackets, and that text is what a row's `built` must equal. So `built` holds `<n>` in the index as in the document. **A method the test cannot call so** (a parameter that is neither a string nor a number; or a wording that changes with the number, one against many, which the builder finds by calling with 1 and with the sentinel and comparing) **is in the index's `readByHand` by name.** The test asserts that each name in `readByHand` is a method reflection found, that no method it could call is listed there, and that each listed method has at least one row whose `file` is its class; a wording that changes with the number has one row for each form. Naming those methods in the commit message is the builder's duty and no test's.
  - `EveryFileA32JobDraws_IsListed_OrDeclaredToHoldNone`: every `.razor`, `.razor.cs` and `.cs` file under each entry of `folders` (`Migration32/` among them) is in `files` or in `filesWithNone`, and in one only.
  - `EveryScriptOfTheFive_AndItsLibraryClass_IsInFiles`: the five script files and the format library's script classes, named in the test, are each an entry of `files`.
  - `EveryFileTheSourcesNameOutsideTheFolders_IsInFiles`: `src/Consultologist.Api/V32/OperatorAlerts.cs`, `Pages/Help.razor`, `Shared/Profile/TimeZoneCard.razor`, `Shared/Profile/LetterDetailsCard.razor` and `Shared/Profile/LocaleCard.razor`, named in the test, are each an entry of `files` with at least one row. The alerts' file has at least ten rows: 31's six kinds' sentences, the fallback "Something needs the operator.", and `plan-34`'s three. `EveryListedFile_YieldsTheRowsTheIndexCounts` holds each to the file.
  - `EveryQuestionTheAgentWrote_IsInTheReview`: every `question`, at the top of a header or inside its `classifier` struct, in every file under a `files/` folder anywhere below `tests/Fixtures/V32HandEdits/` (searched at every depth, so `test/general/files/` is read), is a row with audience `model`. The fixture of the test's own proof holds one question of each place.
  - `EveryListedFile_YieldsTheRowsTheIndexCounts`: for each entry of `files`, the file exists and the index holds that many rows whose `file` is its path, each `built` text found in the file. Where a `built` text holds a name in angle brackets, the pieces between the names are what is looked for, in order: an interpolated string in code holds the pieces and not the name.
  - `EveryHandEditNotice_IsInTheReview`: every `text` of every `notices.json` under `tests/Fixtures/V32HandEdits/` is a row.
  - `EveryClinicianRow_CarriesItsDraft_OrIsListedNotFound`, and `TheTwoWithdrawnRows_AreMarkedWithdrawn`, reading the document's tables.
  - `TheDocument_AndItsIndex_Agree`: the same ids, once each, **and for each id the document's "wording as built" cell equals the index's `built`,** character for character, after the cell's escapes are undone (`\|` for a bar, `<br>` for a line break; the document writes no other escape). The index's `built` is held to the code by the tests above; without this the document the owner reads at the sitting is held to nothing.
- [ ] **Step 2:** Write the document and the index from the nine sources. List in the commit message each file added to `files` and how it was found (a search for string literals in the components and classes a 32 job reaches).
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
- **What the method cannot see, said in the pull request:** a sentence in a file outside the listed `folders` and the named scripts; a file wrongly put in `filesWithNone`, which only a reader catches; a sentence built by joining strings; and a draft of a plan that gave no text and whose pull request did not list it. `EveryFileA32JobDraws…` makes a missed file inside the folders fail; the first reconciliation is the guard for the rest, and it is only as good as each plan's own list.
- Whether any 32 sentence method's wording changes with a number. 31 has such methods; none of 32's was read, since none exists. Each one found is a `readByHand` entry.
- Whether a later plan moves a sentence from one file to another after this plan's merge. `plan-42` moves three notes out of three `.razor` files: this plan builds their three rows in 31's words (the Web's lines, above), and that plan then moves the rows' `file`, and says so in its Task 4.
- Where each draft of *Drafts added by the fifth read* is as built: the table gives the source each plan's own text points to, and a plan may build it elsewhere. One the sources do not reach is a row of *Not found*.
- Whether a plan between `plan-34` and this one gives `V32/OperatorAlerts.cs` a further kind; its sentence is then a row too, found by reading the file.
- Any draft the fifth-read revisions of plans 36, 37, 38 and 40 add after this plan's search: none was there at the search, and those revisions may not have been finished. The first reconciliation reads each plan as built.
- How many rows there will be; `names.md` speaks of 412 for 31's contract alone.
- Whether each of the 49 "New at 32" rows was built as drafted, or at all.
- The plans' pull request descriptions, which do not exist until the plans are built.
- The seven rules at source: read through `clinician-sentences.md`'s copy.

## Names this plan invents

`sentence-review.md` and its columns `Ruling` and `Ruled wording`, `sentence-review.json`, its member names (`folders`, `filesWithNone`, `readByHand`, `ruling` and `ruledText` among them), `EveryScriptOfTheFive_AndItsLibraryClass_IsInFiles`, `EveryFileTheSourcesNameOutsideTheFolders_IsInFiles`, `SentenceReviewTests` and every test name, and the section name *Not found*. The branch `m40-area-18c` is R1012's form.

## Revisions

| Source | Change |
|---|---|
| R759, R760 | Area 18 cut into three plans; this one holds the list. Area 19 appends; area 20 applies |
| The check, finding 17 | The document is reconciled against each plan's own list of drafts and against `clinician-sentences.md`; the Web's markup, shared mail code, hand-written notices, mail lines, row reasons and fallback lines are sources; the "New at 32" rows are joined by hand; `names.md` ruling 19 and #1483 cited; "not from the plans" removed |
| The check, finding 20 | The count of plans that list drafts is given as searched, with the reviewer's three counts |
| The second read, finding 12 | Members that are not public and methods with parameters are read; every file of the folders a 32 job draws is listed or declared to hold none; the agent's classifier questions are a source; the plans that give no sentence text are named; the test class's one path is said for later plans; the count of plans is said to include prefaces |
| The second read, K42 | S04-005 is flagged for the sitting as a wording only, since R194 ruled the rule |

## Revisions (2026-12-27, after the third independent read)

| Source | Change |
|---|---|
| Finding 11 | The test no longer asserts a commit message: it asserts that each `readByHand` name is a method reflection found and could not call, and has a row |
| Finding 12 | One rule for a number parameter: `built` holds `<n>`; the test passes a sentinel and replaces it. A wording that changes with the number is read by hand, one row for each form |
| Finding 13 | `Migration32/` joins `folders`; the five scripts and their library classes are named in a test of their own |
| Finding 16 | Nine sources, not eight; the index's description names `readByHand` |
| Finding 21 | The fact on S04-005 says `clinician-sentences.md` now carries the correction; the door's sentences are fifteen |
| Area 19's reader, a guess | A `built` text with a name in angle brackets is matched in a file by its pieces; a later plan that moves a sentence moves its rows |
| The cross-plan pass after the third read | The document is built with two empty columns, `Ruling` and `Ruled wording`, and each index row with `ruling` and `ruledText`, both `null`, as `plan-45` D6 names them. Drafts of plans built after this one (`plan-42`'s ten, `plan-44`'s, `plan-47`'s) are appended by those plans, as before; this plan holds no count of them |

## Revisions (2026-12-28, after the fourth independent read)

| Source | Change |
|---|---|
| Finding 14 | `TheDocument_AndItsIndex_Agree` also compares each row's wording as built with the index's `built` |
| Finding 15 | *Flagged for the sitting* gains R892's two drafts and R664's warning as R897 widened it; the Spec line gains both rulings |
| Citations | `clinician-sentences.md` is cited by its point, not by line |
| Cross-plan pass after the fourth read (2026-12-28) | *Flagged for the sitting* gains the drafts of plans built before this one that the fourth read's revisions added: `plan-23`'s plain notice, `plan-21`'s ten, `plan-31`'s startup line, `plan-36`'s sentence 3, and the two codes of plans 33 to 35. This plan still holds no count of later plans' drafts |
| R964 | *Flagged for the sitting* gains `plan-35`'s line for a `failed` entry with `tries_spent`. `plan-47`'s history line (R970) is not listed here: that plan is built after this one and appends its own rows |

## Revisions (2027-01-02, after the fifth independent read)

| Source | Change |
|---|---|
| The fifth read, finding 41-1 | The agent's questions are read at the top of a header and inside its `classifier` struct, in every `files/` folder at any depth below `V32HandEdits/`; the source row and the test say the same |
| Finding 41-2 | The three notes `plan-42` rewords are rows here, in 31's words; the locale card's note (`plan-09`, D17) with them. Their files are named in a test |
| Finding 41-3 | `TheDocument_AndItsIndex_Agree` compares after the cell's two escapes are undone |
| R1012 | The area is `18c`: its own `add area` and `add plan` (Owner action 1), its issue; the note that the branch was unchecked is gone |
| The drafts the fifth read's revisions added to plans 04 to 40 (R1015, R1028, R1036, R1044; `plan-34`, D25) | A section lists each with the source that gathers it. The third source is widened to the Api's own V32 code for `V32/OperatorAlerts.cs`, which no source reached; the scripts' row names two later lines; the first reconciliation reads the plans' revisions rows; plans 26 and 30 join the plans that give no text; the drafts are flagged for the sitting, the publish-again refusals as one group. No source row is added: the sources stay nine |
