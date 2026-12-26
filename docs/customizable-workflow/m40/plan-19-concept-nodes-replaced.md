# specVersion 32 the concept nodes replaced, and no agent with a tool Implementation Plan (Milestone 40, area 10, second pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held all of area 10 in one plan. An independent reviewer read it and counted the fixtures by script; its fifteen findings are applied, and the owner's rulings R550 to R570 are in place of the draft's open points. R552 cut the area into two pull requests; this is the second. Five points are **not ruled** (see *Open points*); where the plan must choose to be written at all, it builds the recommendation and marks it. The section *Revisions* at the end lists what changed.

## Context

Area 07 gave every agent node a `using`. Area 08 built `retrieve` and `detect`. Area 09 built `quoted`. Area 11, built before this area (R551), gives the rule language its list operations. The first pull request of this area (`plan-18-concept-fields.md`) renamed `concept_list`'s two fields.

This plan closes slice 2's content work (`migration-round.md`, A14; part 09 § 4.11, step 61). The 22 nodes that ask a model with a SNOMED tool are rewritten by hand as `detect`, `retrieve`, agent and `computed` nodes, so that no concept id is ever written by a model (`producers.md`, round 9; part 04 § 6). Then the tool leaves 32 for good (R249). It ends the gap of R566: once it merges, a concept node runs live at 32 again.

**What is not here.** 31 keeps its two agents with the tool, and the MCP app keeps running, for as long as 31 runs (R250; area 20). Nothing under `agents/v31/` or `agents/*.yaml` changes.

The build is run by factoryctl as area 10 of build `m40`, on branch `m40-area-10b`, into `m40-build`. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** at 32 no node's agent has a tool; every concept's `id`, `type` and `is_active` come from the terminology service's reply; and the five fixtures that hold concept nodes publish and run offline at 32 with the new nodes.

**Architecture:** most of it is package content and contracts. The new nodes are files in one hand-edit folder for each package, laid over the package after the rewriter has run (R561). The engine gains one service entry's code, `SnomedConceptsById`, beside area 08's `SnomedSearch`, and a small class that lays a hand-edit folder over. It loses the stamp on a concept's `source` (R235) and P28's rule, and its catalogue loader refuses a definition with `tools`. Only `V32` code and the rewriter change; no shared file.

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/04-nodes-and-producers.md` §§ 3.3, 4, 5 and 6; `03-rule-language.md` §§ 3.3, 4.1 to 4.4, 5.2 and 5.4; `05-loops-functions-gates.md` §§ 2.3 to 2.5; `01-files-and-members.md` § 17; `09-migration-and-switch.md` §§ 4.11 (step 61) and 7; `producers.md`, rounds 9 and 10; `migration-round.md`, A14; `plan-13`, `plan-15`, `plan-16`; `design-rulings.md`, R39, R56, R71, R104, R138 to R140, R196, R221, R227, R235, R236, R249, R250, R264, R486, R489, R494, R496, R504, R511, R517 to R519, R523, R550 to R570.

**Operations of area 11 this plan's rules use:** `filter`, `map`, `first`, `some` and `merge` (part 03 §§ 4.2 to 4.4). From 31: `object`, `if`, `and`, `or`, `!`, `===`, `!==`, `in`, `lower`, `trim`. A rule here that needs any other operation is a **block**.

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under `src/Consultologist.PackageFormat/V31/`, `src/Consultologist.Api/V31/`, `external/…/v31/` or `external/consultologist-agents/agents/*.yaml` changes. 31's catalogue keeps its two agents with the tool (R141, R249).
- **Shared code is not changed by this plan.** The Web's concept schema stays (R562). A change the builder finds it needs in shared code is a **block**.
- **32 stays a preview.** Storage stays 13.
- **Fictional inputs only.** Tests call no live service and no model. The session deploys no agent.
- **No secret, no key, and no SNOMED CT content in the repository** (R154, R264, R504). Every concept id and term in a file this plan adds is invented: an id is `999` followed by digits and fails SNOMED's check digit (plan-15, D15; R523); a term is invented text. The check covers the files this plan adds, and no others (R570).
- **Only read requests are ever made to a terminology host,** and none by this build: the builder has no key.
- **A model never writes an id** (R554). No format an agent answers in this plan has an `id` member.
- **Nothing is dropped silently.** A proposed term with no match, a chosen term not in the list, a code the service does not hold and an inactive concept are each kept and marked (round 9; R221, R554).
- **A judgement change in content is made by the agent doing the work, and the author is told** (A14). Each is an entry of the package's `notices.json` (D7), reaches the migration report, and is listed in the pull request.
- **No match rate is set** (A14). No test asserts that a real term matches.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.

## What is built

| Thing | After the first pull request | After this plan | Ruling |
|---|---|---|---|
| A `concept_list` agent node | 22 in five fixtures, all `using: concept_extraction` | none: each is replaced (below) | A14; round 9; R550 |
| The service entry `snomed_concepts_by_id` | none | in `services.json`, version 1: one request, a list of ids, answering `concept_candidates` | R553, R564 |
| The catalogue format `concept_ids` | none | a list of plain strings | D2 |
| `text_writer` | version 48, with the SNOMED tool; instructions that name the MCP server | a new version with no tool and only its two rules about prose; version 48 leaves the 32 catalogue | R56, R560, R565 |
| `concept_extraction` | in the 32 catalogue, with the tool | dropped | R56 |
| Step 39, for a `concept_list` agent node | writes `using: concept_extraction` (plan-13) | writes no `using`, and a hand-edit notice | finding 5; plan-13's own rule for "any other format" |
| A definition with `tools` named by a 32 entry | allowed; P28's rule guards it | refused by the agents repository's check and at startup; P28's rule goes | R249 |
| The engine's stamp of a concept's `source` | stamped after the reply (the copy of `V31/Run/ConceptSources.cs`) | gone: a package's own rule writes every member | R235 |
| The snippet `snomed_tool_guidance` | in four packages, read by no file (counted) | deleted by the hand edits, with a notice | finding 9 |
| 31's two agents with the tool, the MCP app | running | unchanged here | R141, R250 |

### The nodes, counted

Counted twice by script over the 25 fixtures with their hand edits laid over (`/home/factory/Projects/M40/scratch-concepts-review/count.py`). Every one of the 22 is `onInvalid: fail`, `reproducible: false`, has a `failIfEmpty` sentence, and is outside every loop.

| Node | Packages | Reads | Route |
|---|---|---|---|
| `extract_patient_concepts` | `general`, `test/general`, `example-two-documents`, `example-v12-constructs` | the draft; in `test/general` the draft as a list of texts | detect |
| `extract_input_terms` | `composer-gates`, `example-v12-constructs` | the draft | detect |
| `extract_note_terms` | the same two | two rendered texts each | detect |
| `extract_copy_terms` | `composer-gates` | two rendered texts | detect |
| `extract_letter_terms` | `example-v12-constructs` | one rendered text | detect |
| `identify_problem` | the first four | `extract_patient_concepts`; in `test/general` also `input.consult_specialty` | choose |
| `create_patient_trajectory` | the first four | the three other concept nodes; in `test/general` also the specialty | choose |
| `create_typical_trajectory` | the first four | `identify_problem`; in `test/general` also the specialty | propose and look up |

Ten nodes take the detect route, eight the choose route and four the propose route. The readers that must not change: the 5 placements of `concept_context`, and the 8 operands of the 4 `terms_subset` checks. The 20 placements of `concept_bullets` are inside the bodies being rewritten.

**The last node of each group keeps the old id and the format `concept_list`,** so every reader, renderer placement and check is unchanged. Its `onEmpty` is `{ "action": "fail", "sentence": <the old node's failIfEmpty sentence> }`, so the 22 sentences are carried (`{ "concepts": [] }` is empty by P32's rule).

### The detect route (ten nodes)

```text
<id>_text       rendered   the texts the old node read, in its order, a blank line between   (four nodes only)
<id>_findings   detect     using health_text; with.text names <id>_text, or the one text
<id>_codes      computed   concept_ids: one SNOMED code for each finding kept
<id>_confirmed  retrieve   using snomed_concepts_by_id; with.ids names <id>_codes
<id>            computed   concept_list
```

- **`<id>_text` exists only where the old node read more than one text:** `extract_note_terms` and `extract_copy_terms` in `composer-gates`, `extract_note_terms` in `example-v12-constructs`, and `extract_patient_concepts` in `test/general`. A `with` holds one reference and never a rule (part 04 § 5.1), and a `detect` may read a rendered text (R557).
- **A finding is kept** when all of these hold (R568; the words are `health_findings`' as plan-16 spells them): `association` is `subject`; `conditionality` is `none`; `certainty` is not `negative` and not `negative_possible` (R571); it has at least one code whose `system` is SNOMED CT's (R572). `temporality` is not tested: past findings are kept.
- **One code for each finding kept:** its first SNOMED code in the reply's order. The rule language cannot remove repeats, so `<id>_codes` may hold one id several times. `SnomedConceptsById` sends each distinct id once (D3).
- **The assembly makes one concept for each finding kept,** in the findings' order. Two findings with one code give two concepts, each with its own `support`.

| Member | Code confirmed by the service | Code the service does not hold |
|---|---|---|
| `term` | the candidate's `term`, the service's preferred term (R569) | the finding's `span.text`, with `id` `null` (R573) |
| `type` | the candidate's `type` (R519) | `""` (R567) |
| `id` | the candidate's `id` | `null` |
| `is_snomed_concept` | `true` | `false` |
| `is_active` | the candidate's `is_active`, so an inactive concept is kept and marked | `false` |
| `source` | the literal the engine stamped at 31 for this node id: its well-known source (`WorkflowNodeDefaults.WellKnownConceptSources`), else the id | the same |
| `support` | the finding's `span.text` (R555) | the same |

`<id>_codes`, printed: `map(filter(findings, kept), first(map(filter(item.value.codes, item.value.system = S), item.value.code)))`, where `S` is the system's spelling that plan-16's recordings fix. Stored:

```json
{ "map": [
    { "filter": [ { "var": "node.extract_patient_concepts_findings.value.findings" }, "<the kept rule>" ] },
    { "first": [ { "map": [
        { "filter": [ { "var": "item.value.codes" }, { "===": [ { "var": "item.value.system" }, "<S>" ] } ] },
        { "var": "item.value.code" } ] } ] } ] }
```

A member of the matching candidate is read as `first(map(filter(candidates, item.value.id = <the finding's code>), item.value.<member>))`, since a rule may not read a member of what `first` gives (part 03 § 4.3). "Confirmed" is `some(candidates, item.value.id = <the finding's code>)`.

### The choose route (eight nodes)

```text
<id>_choice   agent      using custom_json, producer generated, format concept_choice: { chosen: [{ term, reason }] }
<id>          computed   concept_list
```

- **The pool** is the concept list the old node read: for `identify_problem`, `node.extract_patient_concepts.value.concepts`; for `create_patient_trajectory`, `merge` of the three lists it read, in the old prompt's order.
- **The prompt** keeps the old body's instruction and its `concept_bullets` placements, drops every sentence about the tool, and tells the agent to answer with terms copied exactly from the lists shown, each with a short reason. It ends with the format's schema (R486). `term` and `reason` are `string`, not `plaintext`: `===` on text is refused (part 03 § 4.1).
- **A chosen term is compared exactly** with the pool's `term`s, with no lower-casing and no trimming (R554). Several equal: the first in the pool's order.

| Member | Term found in the pool | Term not in the pool |
|---|---|---|
| `term` | the chosen term | the chosen term |
| `type`, `id`, `is_snomed_concept`, `is_active` | copied from the pool's concept | `""`, `null`, `false`, `false` (R554, R567) |
| `source` | the literal for this node id, as above | the same |
| `support` | the agent's `reason` (R555) | the same |

### The propose route (four nodes)

```text
<id>_terms    agent      using custom_json, producer generated, format proposed_terms: { terms: [string] }
<id>_lookup   for        over node.<id>_terms.value.terms; stop.max 32 (R556); parallel 4 (R575; a first value, measured on dev with the first reading)
   lookup     retrieve   using snomed_search; with.term names item.value; onEmpty accept
   match      computed   concept_entry: one concept                                          (returns)
<id>          computed   concept_list, from the loop's .items
```

- **The match is exact after `lower` and `trim` on both sides,** against a candidate's `term`, its `full_name` and each of its `synonyms`. Several equal: the first in the service's order. No fuzzy match and no agent (round 9).
- **`lookup`'s `onEmpty` is `accept`:** a search that finds nothing is an unmatched term and never a failed job.
- **`match`** gives the matched candidate's `term`, `type`, `id` and `is_active` with `is_snomed_concept` `true`; or, with no match, the proposed term with `""`, `null`, `false` and `false`. `source` is the literal for the outer node's id. `support` is `null` (R555).
- **A term beyond the bound is kept.** The loop leaves it `not_run` in `.items` (part 05 § 2.3), so the assembly reads `.items` and not `.value`: a completed item gives its `value`; any other gives an unmatched concept made from the item's own element.

`match`'s filter, stored (inside the loop, the filter's `item.parent.value` is the proposed term):

```json
{ "filter": [
    { "var": "node.lookup.value.candidates" },
    { "or": [
        { "===": [ { "lower": [ { "trim": [ { "var": "item.value.term" } ] } ] },
                   { "lower": [ { "trim": [ { "var": "item.parent.value" } ] } ] } ] },
        { "===": [ { "lower": [ { "trim": [ { "var": "item.value.full_name" } ] } ] },
                   { "lower": [ { "trim": [ { "var": "item.parent.value" } ] } ] } ] },
        { "in": [ { "lower": [ { "trim": [ { "var": "item.parent.value" } ] } ] },
                  { "map": [ { "var": "item.value.synonyms" },
                             { "lower": [ { "trim": [ { "var": "item.value" } ] } ] } ] } ] } ] } ] }
```

### Formats

| Format | Where | Shape |
|---|---|---|
| `concept_ids` | agents catalogue, new | a list of `string` |
| `concept_choice` | each package that has a choose node | `{ chosen: [{ term: string, reason: string }] }` |
| `proposed_terms` | each package that has a propose node | `{ terms: [string] }` |
| `concept_entry` | each package that has a propose node | one concept: `concept_list`'s seven members |
| a list of `concept_entry` | the same packages, only if the loop's own format must be named | the loop's `.value` |

### The entry `snomed_concepts_by_id` (R553, R564)

| Member | Value |
|---|---|
| `requests` | one: `POST /browser/MAIN/{edition}/concepts/bulk-load`, `contentType` `application/json`, fixed `body` `{}` |
| `inputs` | one argument, `ids`, format `concept_ids` |
| `format` | `concept_candidates` |
| `edition`, `logsQueries`, `retry`, `keyHeader` | as `snomed_search`'s: `2025-11-30`, `false`, both `null`, `X-Snowstorm-Key` |

- **The ids go in the body** (R104), under the member the other agent's list names (plan-15, D5; **waiting**).
- **Each distinct id is sent once,** in the order of its first place in the argument (D3).
- **The reply is mapped by `ConceptCandidatesMap`,** as `snomed_search`'s second reply is, to `{ candidates: [ … ] }` in the order the ids were sent.
- **An id the reply leaves out is "not held":** it has no candidate, and the reply is valid (R564). This differs from `snomed_search`, where an id of the first reply missing from the second is invalid (plan-15).
- **An empty list of ids sends nothing,** counts no call and gives `{ "candidates": [] }`.
- **The cap on ids in one request** is the constant `SnomedConceptsById.MaxIds`. It is a marked placeholder, `IDS-CAP-NOT-MEASURED`, until the other agent has measured a reply for 50 ids (`message-terminology-reply-shape.md`, point 5; R564). Above the cap the entry sends several requests, each of at most the cap and each a counted call; the node does not fail for the number of ids (R574). `RetrieveCall`'s `RequestIndex` then runs past one for this entry; plan-15's D5 carries the note.
- **Host settings:** `Services__snomed_concepts_by_id__Address`, `__Key` and `__Edition`, checked at a job's start as plan-15 checks an entry's.
- **Counted:** one call, or none for an empty list; one instance.

### Calls and instances

| Fixture | Calls with 11 proposed terms | Calls at the loop's bound of 32 |
|---|---|---|
| `general` | 27: extract 2, choose 1, propose 1 + 22, choose 1 | 69 |
| `example-v12-constructs` | 33 | 75 |
| `composer-gates` | 6: three detect routes | 6 |

No fixture comes near 500 calls or 10,000 instances (counted by the reviewer). The publish notes on calls may change for the five packages; the pull request lists each that does. **Not measured:** the number of terms a model proposes, other than the stand-in; the match rate on the two-request route; real notes.

### `text_writer`'s new version (R56, R560, R565)

`agents/v32/definitions/text_writer@<n>.yaml` is `agents/test-json.yaml` with `tools` and `tool_choice` removed and these instructions, and nothing else changed:

```text
You are an AI assistant that helps physicians write consult notes.

STRICT: When writing prose, do not use any formatting except for separating paragraphs, where appropriate. No bold, nor italics.

STRICT: When writing standard or draft consults, include placeholders where appropriate.
```

The sentence "You are connected to an MCP server for SNOMED concepts", the rule on writing SNOMED concepts and the rule on `search_concepts` are removed. `<n>` is the number the service gives the deployed version (Owner action 3); the placeholder `TEXT-WRITER-VERSION-NOT-DEPLOYED` is a **block**. This text answers all 75 prose nodes of the 25 fixtures.

**What moves at the switch, in every one of the 22 published fixtures:** `requires.agents` (`text_writer`'s version; `concept_extraction` gone from the five); each prose row's `agent.version`; the definition's hash where a row or the header carries it; `resolveHash`, `lockHash` and the record's hash. **Does not move:** any prompt's `inputHash` and `sentFormatHash` (instructions are the agent's, not the sent text); `SentBytesTests` passes unchanged. In the five packages, also: the entries, rows and hashes of every replaced and new node, `requires.kinds`, `requires.services`, `requires.detectors`, `requires.models` and `requires.operations`.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | One switch (Task 5). Before it: contracts pushed and not pinned (Task 1); the by-id code not called (Task 2); the lay-over and step 39's new answer not wired (Task 3); the node files not laid over (Task 4). | R331, R332 |
| D2 | The entry's name is `snomed_concepts_by_id`; its argument is `ids`; the id list's format is the catalogue format `concept_ids`, which the `<id>_codes` node also names. | R553; plan |
| D3 | `SnomedConceptsById` is code for this one entry, beside `SnomedSearch` (R74): it removes repeated ids, puts the ids in the body, and maps the reply. `ServiceClient`, the 30 seconds, the 1 MiB cap, the failures and the redirect rule are plan-15's, unchanged. | R74; plan-15, D6 |
| D4 | The hand-written nodes live in `tests/Fixtures/V32HandEdits/<package>/`: `files/` (new files and files that replace a rewritten one), `<path>.deleted` marks, `notices.json`, `snapshot.json` and a `README.md`. `HandEdits.LayOver` lays a folder over after the rewriter. `Raised.From31` calls it. Slice 6 lays the same folders over the public packages. | R561 |
| D5 | `HandEdits` is library code, `src/Consultologist.PackageFormat/Migration32/HandEdits.cs`, and `scripts/migrate-workflow-package.cs` takes `--hand-edits <folder>`. It refuses a `.deleted` mark for a file that is not there, and a notice with no text. | R561; plan |
| D6 | **A hand-edited package's snapshot is `snapshot.json` in its folder,** laid over like any file. Stubs made from a schema never match a term, so its `outputs` are written by hand: the detector's and both services' replies with invented ids and terms, and agent replies whose terms do and do not match. The snapshot script keeps `outputs` and recomputes `expect`. | R196, R504, R523; finding 10 |
| D7 | `notices.json` is a list of `{ file, change, reason }`. `HandEdits.LayOver` returns them, and the migration report carries them after the rewriter's own. Drafted wording, until slice 6's review: "`<node>` was an agent with a SNOMED tool. It is now `<n>` nodes: `<list>`."; "A concept's `source` is written by the package: `<literal>`."; "`<prompt>` was reworded: the sentences about the tool are removed, and the agent now names terms from the lists it is shown."; "The snippet `snomed_tool_guidance` was read by no file and is deleted." | A14; finding 15 |
| D8 | Judgement changes the builder makes, each a notice: the wording of each choosing and proposing prompt; the text `<id>_text` composes; `support` (R555) the bound (R556) and `term` for a code not held (R573) are ruled and are not judgement. | A14 |
| D9 | Every `retrieve` and `detect` node here is written with the per-leaf `expect.reproducible`, `onEmpty` and `onFailure` as area 08 built them: `onEmpty` `accept` on all of them; `onFailure` `retry`. `expect.reads` is `{}` on every new node. | R517, R518 |
| D10 | Step 39 gives a `concept_list` agent node no `using` and one hand-edit notice: "`<node>` produces a concept list. At 32 no agent does: replace it by hand (see the 32 design, part 04 § 6)." A raised package with such a node and no hand edits does not publish, by plan-13's rule that an agent node needs a `using`. | finding 5; R56 |
| D11 | The refusal is in two places: `consultologist-agents/scripts/check-v32.py` fails on a `tools` or `tool_choice` member in any definition a 32 entry lists; the engine's startup loader refuses the catalogue the same way, with a sentence that names the entry and never the tool's address. An entry gains no member. | R249 |
| D12 | P28's rule is removed from V32's publish, and `V32/Run/ConceptSources.cs` and its call are deleted, at the switch. | R235, R249 |
| D13 | New sentences and notices are drafts until slice 6's review, each listed in the pull request: the loader's refusal; `text_writer@48` named by a stored package (S09-style refusal at start, "published again" in its text); step 39's notice; D7's. | K44 |

## Owner actions (not tasks)

1. Rule the open points below.
2. Approve the plan once it is on `main`: `sudo factoryctl add plan m40 10 <this file's path>`.
3. Forward a message to the other agent: deploy `text_writer`'s new version with the instructions above and no tool, and report the number the service gave it (R489's pattern). Forward `message-terminology-reply-shape.md`, whose point 5 sets the cap.
4. Set on dev: `Services__snomed_concepts_by_id__Address`, `__Key` and `__Edition`.
5. **The reading on dev (R563, R565).** After the merge, with the service key and the detector set: publish again every dev package that uses `text_writer` (R560), run the five raised fixtures, and read one run of each against the reading list's line `concept_nodes` (R201, R211), and one prose node. No match rate is set (A14).

## Review Focus

1. **A concept id written by a model** → `NoAgentNodeOfTheFiveFixtures_ProducesAConceptList`; `NoFormatAnAgentAnswersHere_HasAnIdMember`; `AnIdInTheAssembledList_IsAlwaysOneTheServiceReturned`, on each fixture's snapshot (Tasks 4 and 5).
2. **A concept dropped silently** → `AnUnmatchedTerm_IsKept`; `AChoiceNotInThePool_IsKept_WithNoId`; `ACodeTheServiceDoesNotHold_IsKept_AndMarked`; `AnInactiveConcept_IsKept_WithIsActiveFalse`; `ATermBeyondTheBound_IsKept_Unmatched` (Task 4).
3. **A finding that is not the patient's made a concept** → `ANegatedFinding_IsNotAConcept`; `AFamilyMembersFinding_IsNotAConcept`; `AHypotheticalFinding_IsNotAConcept`; `APastFinding_IsAConcept` (Task 4).
4. **A tool left reachable at 32** → `TheV32Catalogue_NamesNoDefinitionWithTools`; `ACatalogueWithATool_IsRefusedAtStartup_AndTheSentenceHoldsNoAddress`; `Thirtyone_StillLoadsItsTwoAgentsWithTheTool` (Task 5).
5. **A reader broken by the rewrite** → `TheFiveConceptContextReaders_AreByteEqual`; `TheFourTermsSubsetChecks_AreByteEqual`; `ATermsSubsetCheck_OverReplacedNodes_Passes` and `…_Fails`, on two sets of stubs in `composer-gates` (Task 4).

---

### Task 1: The contracts, pushed and not pinned

**Files (submodules, on their `m40-build`):**
- `external/consultologist-agents/agents/v32/services.json` (the entry above), `formats/concept_ids.json`, `definitions/text_writer@<n>.yaml`, `agents.json` (`text_writer`'s `current` and its listed versions without 48; `concept_extraction` and its definition file removed; `text_writer`'s `formats` unchanged), `scripts/check-v32.py` (D11)
- `external/consultologist-package-format/v32/schemas/` (only if the services schema needs it), `v32/sentences.json` (D13), `v32/conformance/` (vectors for the by-id map: all held, one left out, an empty list)
- The hand-written bulk-load replies of plan-15's D15 are reused; nothing new is copied from the planning folder.

- [ ] **Step 1:** Edit, run each `check-v32.py`, push. Do not move a pin. Either placeholder still present (`TEXT-WRITER-VERSION-NOT-DEPLOYED`, plan-15's `MEMBERS-NOT-CONFIRMED`) is a **block**.
- [ ] **Step 2:** Full suite here, unchanged. Nothing is committed in this repository.

### Task 2: The lookup by ids, written and not called

**Files:**
- Create: `src/Consultologist.Api/V32/SnomedConceptsById.cs`; `tests/V32Engine/SnomedConceptsByIdTests.cs`
- Modify: the registration of entry code beside `SnomedSearch`, so the name is known. The pinned catalogue does not hold the entry yet, so no job reaches it.

**Interfaces:**
- Consumes: plan-15's `ServiceClient`, `ConceptCandidatesMap`, `RetrieveCall`, `RetrieveOutcome`.
- Produces: `SnomedConceptsById` with `const int MaxIds`, `IReadOnlyList<string> Distinct(IReadOnlyList<string> ids)`, and the request and map plan-15's host calls for an entry by name.

- [ ] **Step 1:** Tests, on a stub transport and plan-15's hand-written replies: `TheIds_GoInTheBody_EachOnce_InFirstSeenOrder`; `TheReply_IsMappedInTheOrderSent`; `AnIdLeftOut_HasNoCandidate_AndTheReplyIsValid`; `AnEmptyList_SendsNothing_AndCountsNoCall`; `MoreIdsThanTheCap_SendSeveralRequests_EachCounted` (R574); `TheCap_IsMeasured` (fails on `IDS-CAP-NOT-MEASURED`: a **block**); `AboveTheCap_…` as N4 is ruled; `TheKeyHeader_AndEdition_AreTheEntrys`; `NoId_IsInALogOrASentence`. Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 3: The lay-over and step 39's new answer, written and not wired

**Files:**
- Create: `src/Consultologist.PackageFormat/Migration32/HandEdits.cs`; `tests/V32Renames/HandEditsTests.cs`
- Modify: `src/Consultologist.PackageFormat/Migration32/` step 39's class, behind a constructor flag that the rewriter does not yet set; `scripts/migrate-workflow-package.cs` (`--hand-edits`)

**Interfaces:**
- Produces: `HandEdits.LayOver(IReadOnlyDictionary<string, byte[]> files, string folder) : HandEditsResult(Files, Notices, Refusals)`.

- [ ] **Step 1:** Tests: `LayOver_AddsReplacesAndDeletes`; `…_RefusesADeletedMark_ForAFileNotThere`; `…_ReturnsTheNotices_InFileOrder`; `…_LaysTheSnapshotOver`; `Step39_WithTheFlag_GivesAConceptListNodeNoUsing_AndOneNotice`; `Step39_WithoutTheFlag_IsUnchanged`. Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 4: The nodes written by hand, not yet laid over

**Files:**
- Create: `tests/Fixtures/V32HandEdits/<package>/` for `general`, `test/general`, `example-two-documents`, `example-v12-constructs` and `composer-gates`, as D4: the node files of the three routes, the formats, the `.deleted` marks (each old concept node's file where its id moves to a new kind is replaced, not deleted; `snippets/snomed_tool_guidance.md` is deleted in four), `notices.json`, `snapshot.json` (D6), `README.md`
- Create: `tests/V32Run/ConceptNodesTests.cs`, which raises each package with a test-only copy of the pushed contracts and `HandEdits.LayOver`; `Raised.From31` does not call it yet

- [ ] **Step 1:** Write the failing tests: *Review Focus* 1, 2, 3 and 5; `EachOfTheFivePackages_PublishesAt32_WithItsHandEdits`; `TheLookupLoop_HasMax32`; `TheMatch_IsExactAfterLowerAndTrim`, with a term that differs by case, by outer spaces and by one letter, and one equal to a synonym and one to a full name; `AChosenTerm_IsComparedExactly` (a term that differs only by case is not in the pool); `TwoFindingsWithOneCode_GiveTwoConcepts`; `AnEmptyAssembledList_FailsWithTheOldNodesSentence`, for one node of each route; `ASearchThatFindsNothing_DoesNotFailTheJob`; `EveryNewNode_HasExpectReadsEmpty_AndThePerLeafForm`; `Calls_OfGeneral_Are27_WithElevenTerms`; `NoFileUnderV32HandEdits_HoldsAnIdThatPassesTheCheckDigit`; `EveryNotice_NamesAFileInItsFolder`.
- [ ] **Step 2:** Write the files, one package at a time, `general` first. A rule that needs an operation outside the list under *Spec*, or that the checker refuses for a reason in *Not verified*, is a **block**.
- [ ] **Step 3:** Full suite. Commit and push.

### Task 5: The switch

**Files:**
- Modify: the two pins; `tests/V32Scaffold/Raised.cs` (calls `HandEdits.LayOver`); `WorkflowPackageMigration31To32.cs` (step 39 with its flag set; the report carries the hand edits' notices)
- Modify, engine: `V32/Run/PlanRunner.Agents.cs` and delete `V32/Run/ConceptSources.cs` (D12); V32 publish, P28's rule removed (D12); `src/Consultologist.Api/V32/V32AgentsCatalogue.cs` or its loader (D11); the start's refusal for a stored package that pins `text_writer@48` (D13)
- Modify, tests: every V32 golden and all 22 snapshots, regenerated; the test host's settings (`Services__snomed_search__*`, `Services__snomed_concepts_by_id__*`, `Detectors__health_text__Address`, `Models__health_text_model__Version`) for any start test over the fixtures; `tests/V32ContractsTests.cs`
- Create: `tests/V32Engine/NoToolsTests.cs`

**Earlier plans' tests this task turns, each changed here:**
- Plan-13: `EveryStartingAgent_DeclaresWhatTheTableSays` (the `concept_extraction` row goes; four entries); `ADefinitionFile_IsAByteCopyOf31s` (holds for an entry whose current version is 31's; `text_writer` is left out, with its own test `TextWritersDefinition_HasNoTools_AndTheRuledInstructions`); step 39's count (75 `text_writer`, 14 `custom_json`, 9 `judgement`, 0 `concept_extraction`, 22 notices); `Requires_ListsEachAgentOnce_AtItsCurrentVersion` (the new version).
- Plan-15 and plan-16: `A31Package_RaisedTo32_HasNoNewKind_AndRunsAsBefore` runs over the fixtures that have no hand-edit folder; a new `ARaisedPackageWithHandEdits_HasTheNewKinds` covers the five.
- Plan-13's P28 test for a node whose agent has a tool: deleted with the rule.
- Any test that starts a job on one of the five fixtures: it needs the settings above.

- [ ] **Step 1:** Write the failing tests: *Review Focus* 4; `ANodeUsingConceptExtraction_IsRefusedAtPublish_AsNamingNoEntry`; `APackagePinnedToTextWriter48_IsRefusedAtStart_WithASentence`; `P28sRule_IsGone`; `AConceptsSource_IsWrittenByThePackage_NotStamped`; `ARaisedPackageWithAConceptNode_AndNoHandEdits_DoesNotPublish` (D10); `TheReport_CarriesTheHandEditsNotices`; `WhatMoves_InAFixtureWithNoConceptNode_IsOnlyTextWritersVersionAndThePackageHashes`.
- [ ] **Step 2:** Move the pins. Make the engine changes; build. Set step 39's flag; make `Raised.From31` lay the folders over; turn the earlier tests listed above; build.
- [ ] **Step 3:** Regenerate goldens with `GOLDEN_UPDATE_V32=1` and all 22 snapshots; export conformance, push, re-pin. Read the diff against *What moves at the switch*. In the 17 fixtures without hand edits, anything but `text_writer`'s version, the definition's hash and the package's and record's hashes is a **block**. `SentBytesTests` must pass unchanged.
- [ ] **Step 4:** Full suite. Commit and push.

### Task 6: The Web, the documents and the pull request

- [ ] **Step 1:** Browser test `AConceptGroupsRows_AreShownInRunOrder`, on a fixture job with the new rows (a `detect`, two `retrieve` kinds, a loop). Expected: pass with no change to the Web (R515, R562); a failure that needs one is a **block**.
- [ ] **Step 2:** Documents: `engine-v32.md` (no agent with a tool at 32; the new entry's three settings; what 31 keeps until R250's step; dev packages published again), `package-format-v32/index.md`, the agents repository's README for the 32 folder, and each hand-edit folder's `README.md`.
- [ ] **Step 3:** Full build and suite; `.github/scripts/run-e2e.sh`; each check script. Open the pull request into `m40-build`. Its first paragraph says the gap of R566 is closed. Under *Decisions made during build*: every notice of D7, every judgement change of D8, each publish note that changed, and the hashes that moved.

---

## Points ruled after the revision (R571 to R575, 2026-12-26)

1. **R571 (was N1).** A finding is dropped when its certainty is `negative` or `negative_possible`. A `future` finding is kept.
2. **R572 (was N2).** A finding with no SNOMED code gives no concept. In the trial 316 of 544 findings had none (measured).
3. **R573 (was N3).** A code the service does not hold gives a concept with `id` `null` and `term` the note's words. An id is only ever copied from the service's reply.
4. **R574 (was N4).** More distinct ids than the cap: several requests, each a counted call. Step 1 of Task 2 gains the test `MoreIdsThanTheCap_SendSeveralRequests_EachCounted`.
5. **R575 (was N5).** The lookup loop's `parallel` is 4, a first value, to be measured on dev with the first reading (R563).

## Not in this plan

- **The two fields renamed, `terms_subset` 2.0.0, the id pattern:** the first pull request.
- **31's two agents with the tool, and the MCP app:** slice 6's last step (R250).
- **The rule operations and the formatter:** area 11, built before this.
- **Classifiers, and the per-leaf record:** area 12.
- **The public packages raised:** slice 6 (A15, A17), which lays these same folders over.
- **The real SNOMED ids already in the repository:** left until Infoway answers (R264, R570).

## Verification (end to end)

1. The build, the suite and the browser suite are green on the pushed head; `V31FrozenTests` passes.
2. `ConceptNodesTests`, `SnomedConceptsByIdTests`, `HandEditsTests` and `NoToolsTests` pass.
3. Each of the five fixtures, raised with its hand edits, publishes and runs offline; its snapshot is read.
4. The owner's, on dev: Owner action 5.

## Not verified while planning (the builder reports, and stops where noted)

- Anything under the `v32` folders; they do not exist yet. Line numbers are 31's.
- **Whether a rule may read `item.value.nodes.<id>.value`, `item.value.state` and `item.value.item.value` over a loop's `.items` inside `map`.** The propose route's assembly needs it. If the checker refuses it, **block**: the planning agent brings the choice.
- **Whether `plaintext` fits a `string` member.** `support` and R573's `term` take a finding's `span.text`, which is `plaintext`, into `concept_list`'s `string` members. If it does not fit, **block**.
- Whether a `rendered` node's text fits the detector's `text` argument of format `string` (R557 allows the read; the fit is plan-16's).
- Whether a `computed` node may name a catalogue format (`concept_ids`), and whether `lower` and `trim` on a `string` give a `string` at 32 as at 31 (`V31/ExpressionChecker.Operations.cs:423-431`).
- Whether a loop must name a format for its own list.
- The spelling of SNOMED CT's `system` in a finding's `codes`, which plan-16's recordings fix.
- Whether a contract test ties an agent's built-in schema to its format.
- Which fixture the browser tests run.
- The number of terms, the match rate and the calls on any model but the stand-in, and on real notes.
- `producers.md` rounds 1 to 8 and 11, and `names.md` beyond rulings 18 to 24: read at the passages cited, not in full.
- That areas 00 to 09 and 11 are built as planned.

## Revisions (2026-12-26, after the independent review)

| Finding | What changed |
|---|---|
| 1 | Task 2 builds the lookup by ids; the entry, its format, its settings, its count and its cap are stated (R564) |
| 2 | The detect route has `<id>_text` for the four nodes that read more than one text, and `<id>_codes`; one code for each finding, repeats kept in the rule and removed by the entry's code |
| 3 | `text_writer`'s new instructions are written out (R565), with a prose node on the dev reading |
| 4 | This plan closes the gap the first one opens (R566) |
| 5 | Each earlier plan's test that goes red is named in Task 5; step 39 writes no `using` for a concept node (D10); the test host gains the settings |
| 6 | One switch; it regenerates all 22 fixtures and lists what moves and what must not |
| 8 | An unmatched choice is kept with no id; `support` follows R555; the bound and `support` are no longer judgement; the Calls table has one request for all codes |
| 9 | Stated: `type` `""` (R567); `term` (R569); which findings (R568); the pools; `.items` for the bound; `onEmpty` `accept` on the lookup; the 22 sentences; the snippet; the formats; `string` terms. N1 to N5 were left open and are ruled as R571 to R575 |
| 10 | The snapshot is a file in the hand-edit folder (D6) |
| 12 | The readers that must not change are 5 and 8; a check both passes and fails |
| 13 | Calls are 69 and 75 at the bound |
| 14 | The check-digit test covers this plan's files only, with the `999` marker (R570) |
| 15 | Notices are `notices.json`, carried into the report (D7), with wording drafted; the dev reading publishes every package that uses `text_writer` |
