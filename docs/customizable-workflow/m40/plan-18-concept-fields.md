# specVersion 32 the concept fields renamed (step 25) Implementation Plan (Milestone 40, area 10, first pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held all of area 10 in one plan. An independent reviewer read it and counted the fixtures by script; its fifteen findings are applied, and the owner's rulings R550 to R575 are in place of the draft's open points. R552 cut the area into two pull requests; this is the first. A second independent reviewer then read the second plan with this one beside it; what it found here is applied (R576 to R580 rule its open points, none of them in this plan). The section *Revisions* at the end lists what changed.

## Context

Area 10 closes slice 2's content work (#1606). It is two pull requests (R552), built **after area 11** (R551):

| Pull request | Plan | Holds |
|---|---|---|
| **first** | **this plan** | rewriter step 25: `concept_list`'s two fields renamed; the id pattern held on every format; `terms_subset` version 2.0.0 |
| second, area `10b` (R1012) | `plan-19-concept-nodes-replaced.md` | the 22 concept nodes replaced by hand; the lookup by ids; `text_writer` without its tool; `concept_extraction` dropped; no agent with a tool at 32 |

This plan changes names only. Every concept node is still an agent node answered by `concept_extraction`, with its tool, when this plan is done.

The build is run by factoryctl as area 10 of build `m40`, on branch `m40-area-10`, into `m40-build`. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** at 32 a concept's two flags are `is_snomed_concept` and `is_active` everywhere a package, a renderer, an operation or a stored test names them; no format is exempt from the id pattern; and every fixture still publishes and runs offline.

**Architecture:** contracts and one rewriter step. The agents repository's `concept_list` format and the package-format repository's two concept renderers take the new names. In the engine, only `V32` code changes: `terms_subset` reads the new names, the exemption of #1523 goes from `V32/FormatDialect.cs`, and step 25 joins the rewriter. No shared file changes.

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/01-files-and-members.md` § 17; `04-nodes-and-producers.md` § 6; `09-migration-and-switch.md` § 4.3 (step 25); `names.md`, rulings 18 and 23; `design-rulings.md`, R235, R317, R328, R331, R332, R550 to R552, R559, R562, R566, R570, with R550 to R580 as the area's whole range; #1523.

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under `src/Consultologist.PackageFormat/V31/`, `src/Consultologist.Api/V31/`, `external/…/v31/` or `external/consultologist-agents/agents/*.yaml` changes; `tests/V31FrozenTests.cs` holds it.
- **Shared code is not changed by this plan.** `src/Consultologist.PackageFormat/ConceptRenderers.cs` and the Web's concept schema (`src/Consultologist.Web/Services/Workflow/WorkflowEndpointService.cs:320-341`) serve versions 5 to 30 and keep the old names (R562). A change the builder finds it needs there is a **block**.
- **32 stays a preview**, admitted only through `WorkflowPackages__PreviewSpecVersions`.
- **No deployed agent changes here.** No definition file under `agents/v32/definitions/` is edited, and nothing is deployed.
- **Fictional inputs only.** Tests call no live service and no model.
- **No SNOMED CT content is added.** Every concept id and term in a file this plan adds or regenerates is invented; an invented id is `999` followed by digits and fails SNOMED's check digit (plan-15, D15; R523). The real ids already in the repository from before this milestone are left as they are (R570).
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.

## What is built

| Thing | After area 11 | After this plan | Ruling |
|---|---|---|---|
| `concept_list`'s fields `isSnomedConcept`, `isActive` | camelCase, in `agents/v32/formats/concept_list.json` | `is_snomed_concept`, `is_active`; the other five members unchanged; `type` stays a string that is never `null` | `names.md`, ruling 23; R235, R317 |
| A read of either field in a package | none in the 25 fixtures' own files (counted twice) | rewritten by step 25, with one notice for each package in which it renamed a read | `names.md`, ruling 18 |
| The two names inside a stored test's values | two snapshots hold them: `general` and `example-two-documents` (counted) | rewritten by step 25, with no notice | D2 |
| The built-in renderers `concept_bullets`, `concept_context` | read `c.isSnomedConcept`, `c.isActive` | read the new names; their hashes move | R317 |
| The operation `terms_subset` | version `1.0.0`; reads both fields in code (the copy of `V31/JsonLogicFunctions.cs:474`) | reads the new names; version `2.0.0` | R317, R559 |
| The id pattern on a registry or catalogue format's fields | exempt (the copy of `V31/FormatDialect.cs:309`) | held; the exemption is gone | `names.md`, ruling 23; #1523 |
| The 22 concept nodes | agent nodes, `using: concept_extraction` | unchanged | R552 |
| The engine's stamp of a concept's `source` | stamped after the reply | unchanged here; it goes in the second plan | R235 |

**Counted** (`/home/factory/Projects/M40/scratch-concepts-review/count.py`, over the 25 fixtures with their hand edits laid over): 22 `concept_list` agent nodes, eight names, five packages; no package file reads either old name; the two renderers are placed 25 times (20 `concept_bullets`, 5 `concept_context`). Across the thirteen format files at 31, only `concept_list`'s two fields fail the id pattern.

### What moves at the switch (D3)

A hash outside these two classes that moves is a **block**.

| Class | Moves | Where |
|---|---|---|
| A, by the rename | `concept_list`'s `typeHash`, `sentFormatHash` and `formatHash`; the two renderers' hashes; the `outputHash` of every concept row and of every row whose text a concept renderer wrote; `resolveHash` and `lockHash` of every package that names `concept_list` or places a concept renderer | the five packages with concept nodes, and any other that places a renderer |
| B, by the catalogue's version | the agents catalogue has one version, a format's `$id` carries it (as `check-v31.py:62` checks at 31), and every `lock.json` pins `agents@<version>`. The version moves with this push, as with every push of the agents repository since plan-13. So what plan-13's and plan-15's switches moved for the version alone moves again: at least every package's `lockHash` | all 22 published fixtures |

**`sent-before.json` (plan-13, D13) holds some of class A.** It records, for every agent node of the 22 fixtures that publish, every prompt's `inputHash`, every `sentFormatHash` and every render, output and deliverable hash. Here the 22 concept nodes' `sentFormatHash` and `outputHash` move (their stub values take the new names), and so does the output hash of any row downstream whose value holds a concept. Task 3 replaces those entries and the pull request lists them. No prompt's `inputHash` and no render hash is expected to move, since the renderers print a concept's values and never a field's name: one that moves is a **block**. `SentBytesTests` must pass with every other entry untouched.

`Step25HashesTests` pins class A by name. For class B the builder reads the diff of the last switch that moved only the version, lists the same members in the pull request, and the test holds that nothing outside A and B moved.

### Between this pull request and the next (R566)

**A concept node fails on a live run at 32 on dev from this merge until the second pull request merges.** The deployed `concept-extraction` agent replies under its own built-in strict schema, with the old names (`external/consultologist-agents/agents/concept-extraction.yaml:44-66`); the engine checks the reply against the format (the copy of `V31/Run/PlanRunner.Agents.cs:181-186`), which now has the new names. The reply is invalid, and every concept node is `onInvalid: fail`. Tests with no live service stay green, since their stubs are made from the format. No throwaway agent version is deployed for the gap. 31 is untouched. The pull request says this in its first paragraph.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | One switch (Task 3). Contracts are pushed and not pinned first (Task 1); step 25 is written and not wired (Task 2). | R331, R332 |
| D2 | Step 25 rewrites a read of `isSnomedConcept` or `isActive` on a value whose format is `concept_list`, in rules and templates, and the two names as keys inside a stored test's `outputs` under a row whose format is `concept_list`. It writes one notice for each package in which it renamed a read in a rule or a template, and none for a package in which only a stored test's values changed; so it writes none on the fixtures. It is mechanical. It runs after step 60a and before step 35, its place in the one order of part 09 § 5 (25 before 39 is fixed there; its place against 5, 60a and the 35s is by number, R962), held by a test. On the 25 fixtures it changes no package file and two snapshots. | `names.md`, rulings 18 and 23; R317 |
| D3 | The hashes that move are the two classes above, and no other. | R317; finding 7 |
| D4 | The exemption goes in `V32/FormatDialect.cs`. Every built-in and catalogue format must then pass the id pattern. One that does not is a **block**, since no ruling renames it; planning found none. | `names.md`, ruling 23 |
| D5 | `terms_subset` is `2.0.0` in `v32/constants.json`. A package lists the operation in `requires.operations` with that version, as it lists `1.0.0` today. The operation treats a concept that has the old names as invalid for its format, as any value that does not fit. | R559 |
| D6 | Test packages written inline in `tests/V32*` that hold a concept value are converted by hand to the new names (R328), in the switch. | R328 |
| D7 | The step's notice is a draft until slice 6's review: `"concept_list's fields are is_snomed_concept and is_active at 32. <n> reads were renamed."` | K44 |
| D8 | The check for invented ids covers only files this plan adds or regenerates. | R570 |

## Owner actions (not tasks)

1. Approve the plan once it is on `main`: `sudo factoryctl add area m40 10`, then `sudo factoryctl add plan m40 10 <this file's path>`.
2. Know the gap of R566 before merging: on dev, a 32 package with a concept node fails on a live run until the second pull request merges.

## Review Focus

1. **An old name left where 32 reads it** → `NoV32ContractFile_HoldsAnOldConceptFieldName`, over `agents/v32/` and `v32/` (Task 3); `TermsSubset_ReadsTheNewNames`.
2. **A package's own field of the same name, on another format, renamed by mistake** → `Step25_LeavesAFieldOfThatName_OnAnotherFormat` (Task 2).
3. **A hash that moves and is not listed** → `Step25HashesTests.NothingOutsideTheTwoClasses_Moves` (Task 3).
4. **31 or the 5 to 30 code changed by the rename** → `V31FrozenTests`; `TheSharedConceptRenderers_KeepTheOldNames` (Task 3).
5. **Licensed content added by a regenerated file** → `NoFileThisPlanAdds_HoldsAnIdThatPassesTheCheckDigit` (Task 3).

---

### Task 1: The contracts, pushed and not pinned

**Files (submodules, on their `m40-build`):**
- `external/consultologist-agents/agents/v32/formats/concept_list.json` (the two renames in `required` and `properties`); the catalogue's version, in every catalogue file of `agents/v32/` (four after area 08: `agents.json`, `models.json`, `services.json`, `detectors.json`) and every format's `$id`, as the repository's own release step writes it
- `external/consultologist-package-format/v32/renderers/concept_bullets.md`, `concept_context.md`
- `v32/constants.json` (`terms_subset` `2.0.0`); `v32/sentences.json` (D7's notice)
- `v32/conformance/`: the 31 files that hold either name: `renderer-goldens` 24, `compiled-documents` 4, `dialect-goldens` 1, `null-vectors` 1, `operation-goldens` 1
- `scripts/check-v32.py` in both repositories (the id pattern held on every format)

- [ ] **Step 1:** Edit. `grep -rn "isSnomedConcept\|isActive"` over `agents/v32/` and `v32/` must then find only `agents/v32/definitions/concept_extraction@*.yaml`, which is not edited (R566).
- [ ] **Step 2:** Run each repository's `check-v32.py`. A format that fails the id pattern is a **block** (D4). Push. Do not move a pin.
- [ ] **Step 3:** Full suite in this repository, unchanged. Nothing is committed here.

### Task 2: Step 25, written and not wired

**Files:**
- Create: `src/Consultologist.PackageFormat/Migration32/ConceptFieldsStep.cs`; `tests/V32Renames/RewriterTests.ConceptFields.cs`

**Interfaces:**
- Produces: `ConceptFieldsStep : IRewriterStep`, number `"25"`, not in the rewriter's list of steps.

- [ ] **Step 1:** Tests, on packages written inline: `Step25_RewritesARead_InARule_AndInATemplate`; `Step25_RewritesARead_InsideAListOperation` (`item.value.isActive` over `node.x.value.concepts`); `Step25_LeavesAFieldOfThatName_OnAnotherFormat`; `Step25_RewritesAStoredTestsValues_UnderAConceptRowOnly`; `Step25_WritesOneNotice_ForAPackageWhoseReadsItRenamed_AndNoneForAStoredTestAlone`; `Step25_RunTwice_ChangesNothingTheSecondTime`. Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 3: The switch

**Files:**
- Modify: `V32/JsonLogicFunctions.cs` (`terms_subset` reads `is_snomed_concept` and `is_active`), `V32/JsonLogicOperations.cs` (`terms_subset`'s `Version` becomes `2.0.0`: since `plan-20-list-operations.md`, D11, which is built before this plan, each operation holds its own version there and the four places that write a version read it), `V32/ExpressionChecker.Operations.cs` (only if it names a field), `V32/FormatDialect.cs` (D4), `WorkflowPackageMigration31To32.cs` (step 25 after 60a and before 35, D2); the two pins
- Modify, tests: the copies of the test files that hold a concept value inline, about twelve, found by `grep -rln "isSnomedConcept\|isActive" tests/V32*` (`tests/V32Logic/JsonLogicFunctionsTests.cs` among them); the 24 files of `tests/V32Templates/Golden/renderer-goldens/`; the one file under `tests/V32Templates/Golden/dialect-goldens/pipe-renderer/` (`scope.json`), which holds the old names as a test's input and is edited by hand, not regenerated; `tests/V32BuiltInRenderersTests.cs`; every V32 golden and the 22 snapshots, regenerated; `tests/V32Catalogue/sent-before.json` (the concept nodes' entries)
- Create: `tests/V32Types/Step25HashesTests.cs`

**Earlier plans' tests this task turns, each changed here:**
- `tests/V32BuiltInRenderersTests.cs` (the scaffold's copy): its expected text and hashes for the two concept renderers.
- `tests/V32ContractsTests.cs`: the operations' versions (`terms_subset`), and the catalogue's version.
- Any V32 golden test that pins a `lock.json` or a concept row, by regeneration.
- Plan-13's `SentBytesTests`: the entries of `tests/V32Catalogue/sent-before.json` named under *What moves at the switch* are replaced; every other entry is untouched.
- `tests/V32Migration` tests that count the rewriter's steps or its report lines (plans 02 to 17, 20 and 21 add theirs, area 11 being built before this plan): one more step, and no report line and no notice on the fixtures (D2).

- [ ] **Step 1:** Write the failing tests: `TermsSubset_ReadsTheNewNames`; `TermsSubset_GivenAConceptWithTheOldNames_FailsAsAnInvalidValue`; `TermsSubset_IsVersion2_InRequires`; `ARegistryOrCatalogueFormatsField_IsHeldToTheIdPattern`; `NoV32ContractFile_HoldsAnOldConceptFieldName` (the definitions folder left out, with the reason in the test; the second plan removes the exemption); `SentBytesTests_OnlyTheConceptNodesEntries_Moved`; `TheSharedConceptRenderers_KeepTheOldNames`; `Step25_OnTheFixtures_ChangesNoPackageFile_AndTwoSnapshots_AndWritesNoNotice`; `TheStepList_Runs25_After60a_AndBefore35`, in `tests/V32Renames/RewriterTests.ConceptFields.cs`; `Step25HashesTests.ClassA_Moves`, `…NothingOutsideTheTwoClasses_Moves`; `NoFileThisPlanAdds_HoldsAnIdThatPassesTheCheckDigit`.
- [ ] **Step 2:** Move the pins. Make the three engine changes; wire the step; convert the inline packages (D6). Build.
- [ ] **Step 3:** Regenerate goldens with `GOLDEN_UPDATE_V32=1` and the snapshots with the snapshot script; export conformance with `CONFORMANCE_EXPORT_V32`, push, re-pin. Read the diff against D3's two classes. A hash outside them is a **block**. Replace the concept nodes' entries in `sent-before.json` from the regenerated run; a prompt's `inputHash` or a render hash that differs is a **block**.
- [ ] **Step 4:** Full suite. Commit and push.

### Task 4: The Web, the documents and the pull request

- [ ] **Step 1:** Run the Web suite and `.github/scripts/run-e2e.sh`. Expected: pass with no change to the Web (R562: no Web view reads a concept's member by name). A failure that needs a Web change is a **block**.
- [ ] **Step 2:** Documents: `docs/customizable-workflow/package-format-v32/index.md` (the two names under *Changes from 31*; `terms_subset` 2.0.0; the exemption gone), `engine-v32.md` (the gap of R566, in the operator's words).
- [ ] **Step 3:** Open the pull request into `m40-build`. Its first paragraph is the gap of R566. Under *Decisions made during build*: the hashes of class A and class B, the notice's wording (D7), the test files converted by hand, and the replaced entries of `sent-before.json`.

---

## Not in this plan

- **The 22 nodes replaced, the lookup by ids, `text_writer` without its tool, `concept_extraction` dropped, the refusal of a definition with tools, the engine's stamp removed:** the second plan.
- **31's two agents with the tool, and the MCP app:** slice 6's last step (R250).
- **The real SNOMED ids already in the repository:** left until Infoway answers (R264, R570).
- **The record's names:** area 15.

## Verification (end to end)

1. The build, the suite and the browser suite are green on the pushed head; `V31FrozenTests` passes.
2. `Step25HashesTests` passes, and the pull request lists both classes.
3. Each of the 22 fixtures publishes and runs offline at 32 with its concept nodes unchanged in kind.

## Not verified while planning (the builder reports, and stops where noted)

- Anything under the `v32` folders; they do not exist yet. Line numbers are 31's.
- Whether the catalogue's version moves a hash beyond `lockHash` (class B). The builder reads it from an earlier switch's diff.
- Whether a contract test ties an agent definition's built-in schema to its format. If one does, it fails at Task 3 for `concept_extraction`; it is then limited to entries other than `concept_extraction`, with R566 as the reason, and the pull request says so. The second plan lifts the limit.
- Whether `Step25HashesTests` pins a value that the second plan moves again; if it does, the second plan regenerates it.
- Which fixture the browser tests run.
- That areas 00 to 09 and 11 are built as planned.

## Revisions (2026-12-26, after the independent review)

| Finding | What changed |
|---|---|
| 4 | The gap between the two pull requests is stated (R566), in the plan and as the pull request's first paragraph |
| 7 | D3 is two classes; the catalogue's version and the 22 locks are in it |
| 11 | Task 1 lists the 31 conformance files; Task 3 lists the inline test files and the 24 renderer goldens |
| 12 | The renderer count is 25 |
| 14 | The check-digit test covers only files this plan adds (R570), with plan-15's `999` marker |
| R552 | The draft's Tasks 1 to 3 are this plan; `terms_subset` 2.0.0 is here, since the operation must read the new names at this switch |

## Revisions (2026-12-26, after the second independent read)

The second reviewer read `plan-19-concept-nodes-replaced.md` with this plan beside it. What touches this plan:

| Finding | What changed |
|---|---|
| 1 | Class A moves hashes that `sent-before.json` holds. Task 3 replaces the concept nodes' entries, `SentBytesTests` is named among the earlier tests this task turns, and a prompt or render hash that moves is a block |
| 14 | The exemption of the definitions folder in `NoV32ContractFile_HoldsAnOldConceptFieldName`, and any limit on a contract test for `concept_extraction`, are lifted by the second plan; `Step25HashesTests` is noted as possibly pinning a value that moves again there |

## Revisions (2026-12-28, after the fourth independent read, across the plans)

| Source | Change |
|---|---|
| The fourth read of area 11 (names that cross plans) | Task 3's files gain `V32/JsonLogicOperations.cs`, where `plan-20` D11 puts each operation's version; `constants.json` alone would leave the engine giving `1.0.0` |

## Revisions (2027-01-02, the fifth read)

| Source | Change |
|---|---|
| The fifth read, finding 18-1 | D2: a notice only for a package whose reads were renamed, none for a stored test alone, so none on the fixtures; the test renamed |
| Findings 18-2 to 18-5 | Four catalogue files; plans 20 and 21 among the earlier step tests; the `pipe-renderer` input named; `sent-before.json` holds the 22 fixtures that publish |
| Finding 18-6; the fifth read of plan 39, outside its group | Step 25's place is after 60a and before 35, with a test of the step list |
| R1012 | This plan stays area `10`; the second pull request is area `10b` |
