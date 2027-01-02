# specVersion 32 the concept nodes replaced, and no agent with a tool Implementation Plan (Milestone 40, area 10b, the second pull request of area 10)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held all of area 10 in one plan. An independent reviewer read it and counted the fixtures by script; its fifteen findings are applied, and the owner's rulings R550 to R575 are in place of the draft's open points. R552 cut the area into two pull requests; this is the second. A second independent reviewer, who wrote neither plan, then read this one after its revision: twenty findings, three high. All are applied, with the owner's rulings R576 to R580. No point is open. Area 11's plans were then written (`plan-20-list-operations.md`, `plan-21-formatter.md`), and what this plan carried to them is settled (R583, R585 to R587): the propose route's assembly is rewritten for R586, and the hand-written files are in the formatter's stored form. **Three blocks wait on the other agent and are needed before this plan is approved (R580):** see *Owner actions*. The section *Revisions* at the end lists what changed.

## Context

Area 07 gave every agent node a `using`. Area 08 built `retrieve` and `detect`. Area 09 built `quoted`. Area 11, built before this area (R551), gives the rule language its list operations. The first pull request of this area (`plan-18-concept-fields.md`) renamed `concept_list`'s two fields.

This plan closes slice 2's content work (`migration-round.md`, A14; part 09 § 4.11, step 61). The 22 nodes that ask a model with a SNOMED tool are rewritten by hand as `detect`, `retrieve`, agent and `computed` nodes, so that no concept id is ever written by a model (`producers.md`, round 9; part 04 § 6). Then the tool leaves 32 for good (R56, R560). It ends the gap of R566: once it merges, a concept node runs live at 32 again.

**What is not here.** 31 keeps its two agents with the tool, and the MCP app keeps running, for as long as 31 runs (R250; area 20). Nothing under `agents/v31/` or `agents/*.yaml` changes.

The build is run by factoryctl as area `10b` of build `m40`, on branch `m40-area-10b`, into `m40-build` (R1012: the second plan of an area takes the area's id with a `b`; the first, `plan-18`, is area `10`). The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** at 32 no node's agent has a tool; every concept's `id`, `type` and `is_active` come from the terminology service's reply; and the five fixtures that hold concept nodes publish and run offline at 32 with the new nodes.

**Architecture:** most of it is package content and contracts. The new nodes are files in one hand-edit folder for each package, laid over the package after the rewriter has run (R561). The engine gains one service entry's code, `SnomedConceptsById`, beside area 08's `SnomedSearch`, and a small class that lays a hand-edit folder over. It loses the stamp on a concept's `source` (R235), and its catalogue loader refuses a definition with `tools`. `ConceptCandidatesMap` gains a mode in which an id the reply leaves out is valid (R564). Only `V32` code and the rewriter change; no shared file.

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/04-nodes-and-producers.md` §§ 3.3, 4, 5 and 6; `03-rule-language.md` §§ 3.3, 4.1 to 4.4, 5.2 and 5.4; `05-loops-functions-gates.md` §§ 2.3 to 2.5; `01-files-and-members.md` § 17; `09-migration-and-switch.md` §§ 4.11 (step 61) and 7; `producers.md`, rounds 9 and 10; `migration-round.md`, A14; `plan-13`, `plan-15`, `plan-16`; `design-rulings.md`, R39, R56, R71, R104, R138 to R140, R196, R221, R227, R235, R236, R249, R250, R264, R486, R489, R494, R496, R504, R511, R517 to R519, R523, R550 to R599, R976, R980 to R983, R1012, R1023, R1024.

**What this plan needs from area 11, and where it is met.** Area 11 is two plans, built before this one (R551, R584): `plan-20-list-operations.md` and `plan-21-formatter.md`. Each line below is met there; one that area 11's build does not supply is a **block** here.

- The operations `filter`, `map`, `first`, `some` and `merge` (part 03 §§ 4.2 to 4.4), with `first` listed in `requires.operations` (plan-20, Tasks 2 to 6). From 31: `object`, `if`, `and`, `or`, `!`, `===`, `!==`, `in`, `lower`, `trim`. A rule here that needs any other operation is a **block**.
- `object` as the inner rule of a `map`, with the target's item format passed through the `map`, and through an `if` inside it (plan-20, D6).
- `item.parent` across two nested list operations: a `map` over findings, a `filter` over candidates, and a `filter` over `item.parent.value.codes` (plan-20, D3 and D7).
- `in` with a `map`'s result as its list, the `match` filter below (plan-20, Task 3; no code change is expected).
- `onEmpty` on a `computed` node, and P32's empty-object rule for a computed value (R583; plan-20, D13). The 22 final nodes write `accept` (R576).
- The limits of part 03 § 12: the detect assembly nests to about 26 JSON levels against a bound of 32 (counted by hand by area 11's reviewer; plan-20 tests a rule of depth 32).
- **The formatter's stored form** (plan-21). Every hand-written file here is written in it, with its derived members: step 46 does not reach these files (R561, R579).

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under `src/Consultologist.PackageFormat/V31/`, `src/Consultologist.Api/V31/`, `external/…/v31/` or `external/consultologist-agents/agents/*.yaml` changes. 31's catalogue keeps its two agents with the tool (R141, R249).
- **Shared code is not changed by this plan.** The Web's concept schema stays (R562). A change the builder finds it needs in shared code is a **block**.
- **32 stays a preview.** Storage stays 13.
- **Fictional inputs only.** Tests call no live service and no model. The session deploys no agent.
- **No secret, no key, and no SNOMED CT content in the repository** (R154, R264, R504). Every concept id and term in a file this plan adds is invented: an id is `999` followed by digits and fails SNOMED's check digit (plan-15, D15; R523); a term is invented text. The check covers every file this plan adds, and no others (R570): the hand-edit folders, the conformance vectors and the new test files. It reads whole id values, not runs of digits: a run inside a SHA-256 hex string can pass the check digit. No test can show that a term is invented; that rests on this constraint alone.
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
| A definition with `tools` named by a 32 entry | allowed | refused by the agents repository's check and at startup. No publish rule about a node's agent is built or removed: no plan builds P28's rule (R577) | R56, R560, R577 |
| The engine's stamp of a concept's `source` | stamped after the reply (the copy of `V31/Run/ConceptSources.cs`) | gone: a package's own rule writes every member | R235 |
| The snippet `snomed_tool_guidance` | in four packages, placed in all four concept node bodies of each (16 files, counted) and listed in each `snippets/index.json` | deleted by the hand edits, with a notice, once those bodies are rewritten; the index entry goes too | second read, finding 9 |
| 31's two agents with the tool, the MCP app | running | unchanged here | R141, R250 |

### The nodes, counted

Counted twice by script over the 25 fixtures with their hand edits laid over (`/home/factory/Projects/M40/scratch-concepts-review/count.py`). Counted again by the second reviewer (`/home/factory/Projects/M40/scratch-concepts-review2/count.py`). Every one of the 22 is `onInvalid: fail`, `reproducible: false`, `if: null`, and outside every loop. **16 have a `failIfEmpty` sentence; 6 have `null`:** the `extract_…_terms` nodes (`extract_input_terms`, `extract_note_terms`, `extract_copy_terms` in `composer-gates`; `extract_input_terms`, `extract_note_terms`, `extract_letter_terms` in `example-v12-constructs`).

| Node | Packages | Reads | Route |
|---|---|---|---|
| `extract_patient_concepts` | `general`, `test/general`, `example-two-documents`, `example-v12-constructs` | the draft; in `test/general` the draft as a list of texts | detect |
| `extract_input_terms` | `composer-gates`, `example-v12-constructs` | the draft | detect |
| `extract_note_terms` | the same two | two texts each; in `composer-gates` one is `note_body`, an agent node's text and not a rendered one | detect |
| `extract_copy_terms` | `composer-gates` | two rendered texts | detect |
| `extract_letter_terms` | `example-v12-constructs` | one rendered text | detect |
| `identify_problem` | the first four | `extract_patient_concepts`; in `test/general` also `input.consult_specialty` | choose |
| `create_patient_trajectory` | the first four | the three other concept nodes; in `test/general` also the specialty | choose |
| `create_typical_trajectory` | the first four | `identify_problem`; in `test/general` also the specialty | propose and look up |

Ten nodes take the detect route, eight the choose route and four the propose route. The readers that must not change: the 5 placements of `concept_context`, and the 8 operands of the 4 `terms_subset` checks. The 20 placements of `concept_bullets` are inside the bodies being rewritten.

**The last node of each group keeps the old id and the format `concept_list`,** so every reader, renderer placement and check is unchanged. **Its `onEmpty` is `accept`, on all 22 (R576).** A note with no kept finding that carries a SNOMED code gives `{ "concepts": [] }` and the job goes on, as at 31, where an object was never empty (`V31/Run/PlanRunner.Agents.cs:246-252`). The 16 old `failIfEmpty` sentences are not carried as a failure: each goes into its package's `notices.json` (D7). No sentence is written for the six that had none.

### The detect route (ten nodes)

```text
<id>_text       rendered   the texts the old node read, in its order, joined as below        (four nodes only)
<id>_findings   detect     using health_text; with.text names <id>_text, or the one text
<id>_codes      computed   concept_ids: one SNOMED code for each finding kept
<id>_confirmed  retrieve   using snomed_concepts_by_id; with.ids names <id>_codes
<id>            computed   concept_list
```

- **`<id>_text` exists only where the old node read more than one text:** `extract_note_terms` and `extract_copy_terms` in `composer-gates`, `extract_note_terms` in `example-v12-constructs`, and `extract_patient_concepts` in `test/general`. A `with` holds one reference and never a rule (part 04 § 5.1), and a `detect` may read a rendered text (R557). An agent node's text (`note_body`) is read through `<id>_text` too, so R557 covers it. **The join is the builder's judgement under D8, with a notice:** a blank line between the texts, except in `test/general`, whose old prompt joined its drafts with `"\n\n---\n\n"`, which is kept.
- **A finding is kept** when all of these hold (R568; the words are `health_findings`' as plan-16 spells them): `association` is `subject`; `conditionality` is `none`; `certainty` is not `negative` and not `negative_possible` (R571); it has at least one code whose `system` is SNOMED CT's (R572). `temporality` is not tested: past and `future` findings are kept. `positive_possible` and `neutral_possible` findings are kept.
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

- **`span.text` is `plaintext` and fits `concept_list`'s `string` members** (`V31/FormatTypes.cs:755-756`).
- **The `if` wraps the whole `object`, never one member.** An `if`'s branches must have one type (`OneType`, `V31/ExpressionChecker.Operations.cs:180-253`): `if(confirmed, candidate.term, span.text)` mixes `string` and `plaintext` and is refused. With the `if` around two `object`s, both branches take the target's item format.

`<id>_codes`, printed: `map(filter(findings, kept), first(map(filter(item.value.codes, item.value.system = S), item.value.code)))`, where `S` is the system's spelling that plan-16's recordings fix. `S` is compared with `===`, one spelling. Plan-16's D13 says a SNOMED source "begins `SNOMEDCT`"; if the recordings show more than one spelling, findings would be dropped silently and `starts_with` is not in this plan's operations: a **block**. Stored:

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

The assembly is a `map` over `chosen` whose inner rule is an `if` around two `object`s, as in the detect route.

### The propose route (four nodes)

```text
<id>_terms    agent      using custom_json, producer generated, format proposed_terms: { terms: [string] }
<id>_lookup   for        over node.<id>_terms.value.terms; stop.max 32 (R556); parallel 4 (R575; a first value, measured on dev with the first reading)
   lookup     retrieve   using snomed_search; with.term names item.value; onEmpty accept
   match      computed   concept_entry: one concept                                          (returns)
<id>_lookup's own format is concept_entry_list
<id>          computed   concept_list: a merge of two maps, each concept built with object (R586)
```

- **The match is exact after `lower` and `trim` on both sides,** against a candidate's `term`, its `full_name` and each of its `synonyms`. Several equal: the first in the service's order. No fuzzy match and no agent (round 9).
- **`lookup`'s `onEmpty` is `accept`:** a search that finds nothing is an unmatched term and never a failed job.
- **`match`** gives the matched candidate's `term`, `type`, `id` and `is_active` with `is_snomed_concept` `true`; or, with no match, the proposed term with `""`, `null`, `false` and `false`. `source` is the literal for the outer node's id. `support` is `null` (R555).
- **A term beyond the bound is kept.** The loop leaves it `not_run` in `.items` (part 05 § 2.3), and it is no part of the loop's `.value`.
- **The assembly is a `merge` of two lists (R586).** The first is a `map` over the loop's `.value`, the list of completed `match` values: its elements are not nullable, so each member is read plainly as `item.value.term` and so on. The second is a `map` over `filter(<loop>.items, item.value.state !== "completed")`, which builds an unmatched concept from the item's own element, `item.value.item.value`, the proposed term, which is not nullable. So the matched concepts come first, in the loop's order, and the terms the loop did not reach, or whose item was skipped, come last (an item's states are `completed`, `skipped` and `not_run`, part 05 § 2.5; a failed item fails the job). No rule reads through an item's nullable `value`: the checker does not narrow a type by a test beside it (plan-20, D5).
- **Each concept is built member by member with `object`.** `match`'s value is typed by the name `concept_entry`, and `concept_list`'s item is an unnamed object. Two names fit only when equal, and a named value does not fit an unnamed object of the same shape (plan-14, D8 and D9; `V31/FormatTypes.cs:75-83, 736-760`). So neither `map` places a value whole: each writes `object` with the seven members. An unmatched concept's are the term, `""`, `null`, `false` and `false`, the literal `source`, and `support` `null` (R554, R555, R567).

The assembly, stored (`<loop>` is `node.<id>_lookup`; the second `object` is abridged to two members here):

```json
{ "object": { "concepts": { "merge": [
    { "map": [ { "var": "node.<id>_lookup.value" },
               { "object": { "term": { "var": "item.value.term" }, "type": { "var": "item.value.type" } } } ] },
    { "map": [ { "filter": [ { "var": "node.<id>_lookup.items" },
                             { "!==": [ { "var": "item.value.state" }, "completed" ] } ] },
               { "object": { "term": { "var": "item.value.item.value" }, "type": "" } } ] } ] } } }
```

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
| `concept_entry_list` | the same packages. **Required:** a loop names a format for its own list (part 01 § 8.1; part 02 § 1.1 refuses an inline list; plan-14 names all 41 fixture loops). Named after what it holds (R499) | a list of `concept_entry`; the loop's `.value` |

### The entry `snomed_concepts_by_id` (R553, R564)

| Member | Value |
|---|---|
| `requests` | one route, index 0: `POST /browser/MAIN/{edition}/concepts/bulk-load`, `contentType` `application/json`, fixed `body` `{}` |
| `inputs` | one argument, `ids`, format `concept_ids` |
| `format` | `concept_candidates` |
| `edition`, `logsQueries`, `retry`, `keyHeader` | as `snomed_search`'s: `2025-11-30`, `false`, both `null`, `X-Snowstorm-Key` |

- **The ids go in the body** (R104), under the member `conceptIds` (confirmed 2026-12-28; `lookup-replies/reply-members.md`). The reply is a list of concepts, not in the order sent; the map writes the candidates in the order the ids were sent, each found by its `conceptId`.
- **Each distinct id is sent once,** in the order of its first place in the argument (D3).
- **The reply is mapped by `ConceptCandidatesMap`,** as `snomed_search`'s second reply is, to `{ candidates: [ … ] }` in the order the ids were sent.
- **A concept of the reply that the map refuses makes the whole reply invalid, in both modes, and the node fails (R1023).** The map refuses a concept whose preferred term is no active English synonym (R982) and one whose full name has no closing bracket at its end (R519), as plan-15 has it. A `retrieve` node has no `onInvalid`, so an invalid reply fails the node and the job (part 04 § 10.2). Unlike `snomed_search`, this entry sends whatever codes the detector gave, so one such concept among up to 25 stops the job. That is ruled for now, not dropped silently and not downgraded to "not held"; it is read for on dev (Owner action 6) and ruled again when item 6 of `message-synonym-words.md` is answered.
- **An id the reply leaves out is "not held":** it has no candidate, and the reply is valid (R564). The server does leave such an id out, with status 200, and answers a malformed id with an empty list (the other agent's read, 2026-12-28); an empty list is then every id of the batch not held. Plan-15's `Map` answers `Invalid` for an omitted id, which `snomed_search` needs. So `Map` gains a parameter, `OmittedId` (`Invalid`, the default, or `NotHeld`), in `V32/Retrieve/ConceptCandidatesMap.cs`; Task 2 makes the change and Task 1's conformance vectors cover both modes.
- **An empty list of ids sends no request** and gives `{ "candidates": [] }`. The runner has already counted the call before the host is asked (plan-15, D4 and line 120), and no runner change is made: an empty list counts one call.
- **Every batch uses route 0.** `ServiceClient.SendAsync(entry, requestIndex, body, ct)` takes its route from the entry's `requests`; for this entry the host's `RequestIndex` is the batch's number and the route sent is always `requests[0]`. `Carried` holds the candidates mapped so far; the batch's ids are worked out again from the argument and `RequestIndex`.
- **The argument's hash** (plan-15, D11) is the hash of the list's canonical JSON, as written in the node's row; `ids` is a list and has no text hash.
- **The cap on ids in one request** is the constant `SnomedConceptsById.MaxIds`, **25** (R976). Measured by the other agent on 2026-12-28: fifty ids gave a reply of 1,140,058 bytes, about 23,000 a concept, which is over plan-15's 1 MiB cap (its D8); 25 is about 570,000 bytes. `TheCap_Is25` holds the number, and `ABatchOf25_OfTheMeasuredSize_IsInsideTheReplyCap` holds 25 times 23,000 under the cap. A batch whose reply still passes the cap is `server_error`, as plan-15's D8 has it. Above the cap the entry sends several requests, each of at most the cap and each a counted call; the node does not fail for the number of ids (R574). `RetrieveCall`'s `RequestIndex` then runs past one for this entry; plan-15's D5 carries the note. `After` answers "carry on" while ids remain, so the runner counts each request as it counts `snomed_search`'s two.
- **Host settings:** `Services__snomed_concepts_by_id__Address`, `__Key` and `__Edition`, checked at a job's start as plan-15 checks an entry's.
- **Counted at a run:** one call for each request, and one for an empty list; one instance.
- **Counted at publish: one call (R578).** `CallEstimates.CallsOf` gives the count of the entry's `requests`, which is 1. A run with more distinct ids than the cap makes more. This is a known limit, and it narrows R138 for this entry: a note carried about 14 distinct codes (measured) against a cap of 25 (R976).

### Calls and instances

| Fixture | Calls with 11 proposed terms | Calls at the loop's bound of 32 |
|---|---|---|
| `general` | 27: extract 2, choose 1, propose 1 + 22, choose 1 | 69 |
| `example-v12-constructs` | 33 | 75 |
| `composer-gates` | 6: three detect routes | 6 |

No fixture comes near 500 calls or 10,000 instances (counted by the reviewer). The publish notes on calls may change for the five packages; the pull request lists each that does. **Not measured:** the number of terms a model proposes, other than the stand-in; the match rate on the two-request route; real notes.

### `text_writer`'s new version (R56, R560, R565)

`agents/v32/definitions/text_writer@49.yaml` is `agents/test-json.yaml` with `tools` and `tool_choice` removed, `version` set to `"49"` (as plan-17's D5 does for `judgement@2`), and these instructions. Nothing else changes, and the header comment is kept as it is:

```text
You are an AI assistant that helps physicians write consult notes.

STRICT: When writing prose, do not use any formatting except for separating paragraphs, where appropriate. No bold, nor italics.

STRICT: When writing standard or draft consults, include placeholders where appropriate.
```

The sentence "You are connected to an MCP server for SNOMED concepts", the rule on writing SNOMED concepts and the rule on `search_concepts` are removed. **The version is 49:** the other agent deployed it on the owner's word on 2026-12-28 (`other-agent-replies-2026-12-28.md`). The file is `agents/v32/definitions/text_writer@49.yaml`: `agents/test-json.yaml` at `consultologist-agents` 0d9e70d2 with exactly the three changes above, UTF-8, LF line ends, a final line end, the header comment as it is. **Its SHA-256 is `6e0b2448ae111ae2591ad99f160eedb5377b834a2b8e9605ef0687d0870fdf73`,** the hash of the file the other agent deployed; `TextWritersDefinition_IsTheDeployedBytes` holds it (Task 5), and a different hash is a **block**. The model service's `latest` for `test-json` is now 49 (R983). This text answers all 75 prose nodes of the 25 fixtures.

**What moves at the switch, in every one of the 22 published fixtures:** `requires.agents` (`text_writer`'s version; `concept_extraction` gone from the five); each prose row's `agent.version`; the definition's hash where a row or the header carries it; `resolveHash`, `lockHash` and the record's hash. **Does not move, in the 17 fixtures with no hand edits:** any prompt's `inputHash` and `sentFormatHash` (instructions are the agent's, not the sent text); `SentBytesTests` passes unchanged for them. **In the five packages `sent-before.json` (plan-13, D13) no longer holds:** 22 agent nodes go and 12 come (8 `_choice`, 4 `_terms`), and the five `concept_context` readers' prompts take hand-written concept values (D6), so their `inputHash` moves. Task 5 replaces the five packages' entries in `sent-before.json`, and the pull request lists them. In the five packages, also: the entries, rows and hashes of every replaced and new node, `requires.kinds`, `requires.services`, `requires.detectors`, `requires.models` and `requires.operations`.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | One switch (Task 5). Before it: contracts pushed and not pinned (Task 1); the by-id code not called (Task 2); the lay-over and step 39's new answer not wired (Task 3); the node files not laid over (Task 4). | R331, R332 |
| D2 | The entry's name is `snomed_concepts_by_id`; its argument is `ids`; the id list's format is the catalogue format `concept_ids`, which the `<id>_codes` node also names. | R553; plan |
| D3 | `SnomedConceptsById` is code for this one entry, beside `SnomedSearch` (R74): it removes repeated ids, puts the ids in the body, and maps the reply. `ServiceClient`, the 30 seconds, the 1 MiB cap, the failures and the redirect rule are plan-15's, unchanged. | R74; plan-15, D6 |
| D4 | The hand-written nodes live in `tests/Fixtures/V32HandEdits/<package>/`: `files/` (new files and files that replace a rewritten one, at the package's own paths), `<path>.deleted` marks, `notices.json` and a `README.md`. `HandEdits.LayOver` lays a folder over after the rewriter. `Raised.From31` calls it. **A package's folder is one that holds `notices.json`, at any depth** (`test/general` is two levels down). **A folder whose name begins with `_` is no package's, nor is anything under it:** `Raised.From31` and `EveryHandEditFolder_IsValidAtTheCurrent32` skip it, so a plan may keep test-only copies and hand edits not yet in place there (`_contracts/` here; later plans add their own). Slice 6 lays the same folders over the public packages. **No later rewriter step reaches these files** (about 70, in five folders): each later plan that adds a member to a node header edits them by hand, and `EveryHandEditFolder_IsValidAtTheCurrent32` turns red until it does. **Every file under `files/` is written in the formatter's stored form, with its derived members** (plan-21): step 46 does not reach it, and the same test asserts that `PackageFormatter.Format` would change none of them. The folders need no `* -text`: a file is judged after intake's line-end conversion (R596). Each folder's `README.md` says so. | R561, R579, R596 |
| D5 | `HandEdits` is library code, `src/Consultologist.PackageFormat/Migration32/HandEdits.cs`, and `scripts/migrate-workflow-package.cs` takes `--hand-edits <folder>`. It refuses a `.deleted` mark for a file that is not there, and a notice with no text. | R561; plan |
| D6 | **A hand-edited package's snapshot is a file under `files/`, at the package's own snapshot path** (at 31 `tests/migration_snapshot.json`, listed in `tests/index.json`; at 32 whatever the earlier plans made of both), and is laid over like any file. Stubs made from a schema never match a term, so its `outputs` are written by hand. They are **the value each node returns** (R196), not a service's raw reply: the detector's findings and both services' candidates with invented ids and terms, and agent values whose terms do and do not match. So a stubbed run never reaches `Distinct`, the map or the cap; those are Task 2's tests and the runner's. The snapshot script keeps `outputs` and recomputes `expect`. | R196, R504, R523; finding 10 |
| D7 | `notices.json` is a list of `{ file, text }`. `HandEdits.LayOver` returns them, and the migration report carries each as one string, "`<file>`: `<text>`", in its `handEdits` list (the report's three lists are lists of strings: `notices`, `handEdits`, `refusals`), after the rewriter's own. Drafted wording, until slice 6's review: "`<node>` was an agent with a SNOMED tool. It is now `<n>` nodes: `<list>`."; "A concept's `source` is written by the package: `<literal>`."; "`<prompt>` was reworded: the sentences about the tool are removed, and the agent now names terms from the lists it is shown."; "The snippet `snomed_tool_guidance` was placed only by the four concept nodes, which are replaced. It is deleted."; "`<node>` stopped the job when it found no concept, saying: `<the old sentence>`. It now gives an empty list and the job goes on." (16 of these, R576) | A14; finding 15 |
| D8 | Judgement changes the builder makes, each a notice: the wording of each choosing and proposing prompt; the text `<id>_text` composes and its join. `support` (R555), the bound (R556), `term` for a code not held (R573) and `onEmpty` (R576) are ruled, and are not judgement. | A14 |
| D9 | Every `retrieve` and `detect` node here is written with the per-leaf `expect.reproducible`, `onEmpty` and `onFailure` as area 08 built them: `onEmpty` `accept` on all of them; `onFailure` `retry`. `expect.reads` is `{}` on every new node. A `computed` node here (`<id>_codes`, `match`, the final node) takes `onEmpty` `accept`; area 11 builds the member (R576, R583; see *What this plan needs from area 11*). The `…_choice` and `…_terms` agent nodes take `onEmpty` `accept` too: under R623 `{ "chosen": [] }` and `{ "terms": [] }` count as empty (R625). | R517, R518, R576, R583, R625 |
| D10 | Step 39 gives a `concept_list` agent node no `using` and one hand-edit notice: "`<node>` produces a concept list. At 32 no agent does: replace it by hand (see the 32 design, part 04 § 6)." A raised package with such a node and no hand edits does not publish, by plan-13's rule that an agent node needs a `using`. | finding 5; R56 |
| D11 | The refusal of a definition with a tool is in two places: `consultologist-agents/scripts/check-v32.py` fails on a `tools` or `tool_choice` member in any definition a 32 entry lists; the engine's startup loader refuses the catalogue the same way, with a sentence that names the entry and never the tool's address. An entry gains no member. This is a check on the catalogue, not P28's publish rule on a node, which no plan builds (R577). The guard stays (R582). | R56, R560, R582 |
| D12 | `V32/Run/ConceptSources.cs` and its call are deleted at the switch. Nothing is removed from V32's publish: P28's rule was never built (R577). | R235, R577 |
| D13 | New sentences and notices are drafts until slice 6's review, each listed in the pull request: the loader's refusal; `text_writer@48` named by a stored package (S09-style refusal at start, "published again" in its text); step 39's notice; D7's. | K44 |

## Owner actions (not tasks)

**Needed before this plan is approved (R580).** All three are answered (2026-12-28).

1. ~~`text_writer`'s new version number.~~ **Deployed 2026-12-28 as version 49** (`message-text-writer-version.md`), with the SHA-256 `6e0b2448ae111ae2591ad99f160eedb5377b834a2b8e9605ef0687d0870fdf73`. Version 48 is deployed and unchanged, and answered after the deploy. **The deployed file is in the planning folder,** `agent-definitions/test-json@49.yaml`, 983 bytes, written from the other agent's copy on 2026-12-28 and checked against the hash. This plan's first task copies it byte for byte as `definitions/text_writer@49.yaml`. **Not done by this plan or by any build session (R1024):** version 49 is not in the public `agent-definitions` registry, and the agents repository's `publish-agent-definition.sh` reads 31's file paths only. 32's definitions (`judgement@2`, `judgement@3`, `text_writer@49`) reach that registry at the contracts' release, published by the other agent through a script change made in `plan-46`.
2. ~~The terminology reply's member names.~~ **Answered 2026-12-28:** `lookup-replies/reply-members.md`. The words of a description's `type` were given the same day (R980; R981, R982 in plan-15).
3. ~~The cap on ids.~~ **Ruled 2026-12-28:** 25 (R976), from the measured reply for fifty ids.

**Then:**

4. Approve the plan once it is on `main`: `sudo factoryctl add area m40 10b`, then `sudo factoryctl add plan m40 10b <this file's path>` (R1012). `add plan` on `10` would replace `plan-18`'s pin. Create the area's issue (`M40 build, area 10b: the concept nodes replaced, and no agent with a tool`, label `m40-area`).
5. Set on dev: `Services__snomed_concepts_by_id__Address`, `__Key` and `__Edition`.
6. **The reading on dev (R563, R565).** After the merge, with the service key and the detector set: publish again every dev package that uses `text_writer` (R560), run the five raised fixtures, and read one run of each against the reading list's line `concept_nodes` (R201, R211), and one prose node. Three things to read for: a note with nothing coded now gives an empty list where the job goes on (R576); the lookup loop's `parallel` of 4 (R575); and a `<id>_confirmed` node that fails as invalid because the map refused one concept of the reply (R1023), which is reported to the owner with the job's id and no term. No match rate is set (A14).

## Review Focus

1. **A concept id written by a model** → `NoAgentNodeOfTheFiveFixtures_ProducesAConceptList`; `NoFormatAnAgentAnswersHere_HasAnIdMember`; `AnIdInTheAssembledList_IsAlwaysOneTheServiceReturned`, on each fixture's snapshot (Tasks 4 and 5).
2. **A concept dropped silently** → `AnUnmatchedTerm_IsKept`; `AChoiceNotInThePool_IsKept_WithNoId`; `ACodeTheServiceDoesNotHold_IsKept_AndMarked`; `AnInactiveConcept_IsKept_WithIsActiveFalse`; `ATermBeyondTheBound_IsKept_Unmatched` (Task 4).
3. **A finding that is not the patient's made a concept** → `ANegatedFinding_IsNotAConcept`; `ANegativePossibleFinding_IsNotAConcept`; `APositivePossibleFinding_IsAConcept`; `ANeutralPossibleFinding_IsAConcept` (R571); `AFamilyMembersFinding_IsNotAConcept`; `AHypotheticalFinding_IsNotAConcept`; `AConditionalFinding_IsNotAConcept`; `APastFinding_IsAConcept`; `AFutureFinding_IsAConcept`; `AFindingWithNoSnomedCode_IsNotAConcept` (R572) (Task 4).
4. **A tool left reachable at 32** → `TheV32Catalogue_NamesNoDefinitionWithTools`; `ACatalogueWithATool_IsRefusedAtStartup_AndTheSentenceHoldsNoAddress`; `Thirtyone_StillLoadsItsTwoAgentsWithTheTool` (Task 5).
5. **A reader broken by the rewrite** → `TheFiveConceptContextReaders_AreByteEqual`; `TheFourTermsSubsetChecks_AreByteEqual`; `ATermsSubsetCheck_OverReplacedNodes_Passes` and `…_Fails`, on two sets of stubs in `composer-gates` (Task 4).

---

### Task 1: The contracts, pushed and not pinned

**Files (submodules, on their `m40-build`):**
- `external/consultologist-agents/agents/v32/services.json` (the entry above), `formats/concept_ids.json` and its line in `formats/index.json`, `definitions/text_writer@49.yaml`, `agents.json` (`text_writer`'s `current` and its listed versions without 48; `concept_extraction` and its definition file removed; `text_writer`'s `formats` unchanged), `scripts/check-v32.py` (D11)
- `external/consultologist-package-format/v32/schemas/` (only if the services schema needs it), `v32/sentences.json` (D13), `v32/conformance/` (vectors for the map in its `NotHeld` mode: all held, one left out, an empty list; and one left out in the `Invalid` mode, as plan-15's)
- The hand-written bulk-load replies of plan-15's D15 are reused; nothing new is copied from the planning folder.

- [ ] **Step 1:** Edit, run each `check-v32.py`, push. Do not move a pin. `definitions/text_writer@49.yaml` is copied byte for byte from the planning folder's `agent-definitions/test-json@49.yaml`, and its SHA-256 must be `6e0b2448ae111ae2591ad99f160eedb5377b834a2b8e9605ef0687d0870fdf73`: a different hash is a **block**. Plan-15's `MEMBERS-NOT-CONFIRMED` is gone (2026-12-28).
- [ ] **Step 2:** Full suite here, unchanged. Nothing is committed in this repository.

### Task 2: The lookup by ids, written and not called

**Files:**
- Create: `src/Consultologist.Api/V32/Calls/SnomedConceptsById.cs`, beside plan-15's `SnomedSearch.cs`; `tests/V32Engine/SnomedConceptsByIdTests.cs`
- Modify: `src/Consultologist.PackageFormat/V32/Retrieve/ConceptCandidatesMap.cs` (the `OmittedId` parameter, default `Invalid`, so plan-15's callers and tests are unchanged); `tests/V32Run/ConceptCandidatesMapTests.cs`
- Modify: the registration of entry code beside `SnomedSearch`, so the name is known. The pinned catalogue does not hold the entry yet, so no job reaches it. If a plan-15 test requires every registered entry code to have a catalogue entry, the registration moves to Task 5 (not determined in planning).

**Interfaces:**
- Consumes: plan-15's `ServiceClient.SendAsync`, `ServiceEntry`, `StepResult`, `RetrieveCall`, `RetrieveOutcome`.
- Produces, in plan-15's shape for an entry's code:
  - `ConceptCandidatesMap.Map(IReadOnlyList<string> ids, JsonNode loadReply, OmittedId omitted = OmittedId.Invalid) : MapResult`
  - `SnomedConceptsById.MaxIds : int` (a `const`, `25`; R976)
  - `SnomedConceptsById.Distinct(IReadOnlyList<string> ids) : IReadOnlyList<string>`
  - `SnomedConceptsById.RequestsFor(int distinctIds) : int` (0 for none)
  - `SnomedConceptsById.BodyOf(ServiceEntry entry, int requestIndex, JsonObject arguments, JsonNode? carried) : JsonObject`
  - `SnomedConceptsById.After(int requestIndex, JsonNode reply, JsonNode? carried) : StepResult`

- [ ] **Step 1:** Tests, on a stub transport and plan-15's hand-written replies: `TheIds_GoInTheBody_EachOnce_InFirstSeenOrder`; `TheReply_IsMappedInTheOrderSent`; `AnIdLeftOut_HasNoCandidate_AndTheReplyIsValid`; `Map_InItsDefaultMode_StillRefusesAnIdLeftOut`; `AnEmptyList_SendsNoRequest_AndGivesNoCandidates`; `MoreIdsThanTheCap_AreSentInBatches_EachOnRouteZero` and `…_TheCandidatesAreCarried_InTheOrderSent` (R574; with a cap passed in by the test); `TheCap_Is25` and `ABatchOf25_OfTheMeasuredSize_IsInsideTheReplyCap` (R976); `AnEmptyReplyList_IsEveryIdNotHeld`; `AConceptWhosePreferredTermIsNoEnglishSynonym_MakesTheReplyInvalid_InNotHeldModeToo`, on plan-15's `bulk-load-french-preferred-term.json`, and `AFullNameWithNoClosingBracket_MakesTheReplyInvalid_InNotHeldModeToo` (R1023); `TheKeyHeader_AndEdition_AreTheEntrys`; `NoId_IsInALogOrASentence`. Nothing here counts a call: a stub transport has no counter. The counting tests are Task 5's, in the runner's tests. Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 3: The lay-over and step 39's new answer, written and not wired

**Files:**
- Create: `src/Consultologist.PackageFormat/Migration32/HandEdits.cs`; `tests/V32Renames/HandEditsTests.cs`
- Modify: `src/Consultologist.PackageFormat/Migration32/UsingStep.cs` (step 39, plan-13's), behind a constructor flag that the rewriter does not yet set and that Task 5 removes; `scripts/migrate-workflow-package.cs` (`--hand-edits`)

**Interfaces:**
- Produces: `HandEdits.LayOver(IReadOnlyDictionary<string, byte[]> files, string folder) : HandEditsResult(Files, Notices, Refusals)`.

- [ ] **Step 1:** Tests: `LayOver_AddsReplacesAndDeletes`; `…_RefusesADeletedMark_ForAFileNotThere`; `…_ReturnsTheNotices_InFileOrder`; `…_LaysTheSnapshotOver_AtThePackagesOwnPath`; `…_RefusesANotice_WithNoText`; `Step39_WithTheFlag_GivesAConceptListNodeNoUsing_AndOneNotice`; `Step39_WithoutTheFlag_IsUnchanged`. Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 4: The nodes written by hand, not yet laid over

**Files:**
- Create: `tests/Fixtures/V32HandEdits/<package>/` for `general`, `test/general`, `example-two-documents`, `example-v12-constructs` and `composer-gates`, as D4: the node files of the three routes, the formats, the index files that must be replaced (`nodes/index.json` for the new node ids and the loop's folder, `formats/index.json`, and in four packages `snippets/index.json`), the `.deleted` marks (each old concept node's file where its id moves to a new kind is replaced, not deleted; `snippets/snomed_tool_guidance.md` is deleted in four), `notices.json`, the snapshot at its own path under `files/` (D6), `README.md` (what the folder is; that later plans edit these files by hand, R579)
- Create: `tests/V32Run/ConceptNodesTests.cs`, which raises each package with `HandEdits.LayOver` and a test-only copy of the contract files Task 1 pushed, kept in `tests/Fixtures/V32HandEdits/_contracts/` and deleted by Task 5; `Raised.From31` does not call the lay-over yet

- [ ] **Step 1:** Write the failing tests: *Review Focus* 1, 2, 3 and 5; `EachOfTheFivePackages_PublishesAt32_WithItsHandEdits`; `TheLookupLoop_HasMax32`; `TheMatch_IsExactAfterLowerAndTrim`, with a term that differs by case, by outer spaces and by one letter, and one equal to a synonym and one to a full name; `AChosenTerm_IsComparedExactly` (a term that differs only by case is not in the pool); `TwoFindingsWithOneCode_GiveTwoConcepts`; `AnEmptyAssembledList_IsAccepted_AndTheJobGoesOn`, for one node of each route (R576); `NoFinalConceptNode_FailsOnAnEmptyList`, 22 (it holds `onEmpty` `accept` where a `computed` node has the member, and holds no `fail` in either case); `TheSixteenOldSentences_AreEachInANotice`; `EveryHandEditFolder_IsValidAtTheCurrent32` (R579: each folder, laid over its raised package, passes 32's checker; it names the folder and the member when it fails); `AFolderWhoseNameBeginsWithAnUnderscore_IsNoPackages_NorIsAnythingUnderIt` (D4: the folder test and `Raised.From31` skip `_contracts/`, and a `notices.json` placed under a `_` folder is not read); `ASearchThatFindsNothing_DoesNotFailTheJob`; `EveryNewNode_HasExpectReadsEmpty_AndThePerLeafForm`; `Calls_OfGeneralsConceptGroups_Are27_WithElevenTerms` (the concept groups' calls only; `general` has prose nodes too); `TheIfOfAnAssembly_WrapsTheWholeObject`; `NoFileThisPlanAdds_HoldsAConceptIdThatPassesTheCheckDigit`, over the hand-edit folders, this plan's conformance vectors and its new test files, on whole id values; `EveryNotice_NamesAFileInItsFolder`.
- [ ] **Step 2:** Write the files, one package at a time, `general` first. A rule that needs an operation outside the list under *Spec*, or that the checker refuses for a reason in *Not verified*, is a **block**.
- [ ] **Step 3:** Full suite. Commit and push.

### Task 5: The switch

**Files:**
- Modify: the two pins; `tests/V32Scaffold/Raised.cs` (calls `HandEdits.LayOver`); `WorkflowPackageMigration31To32.cs` (step 39 with its flag set; the report carries the hand edits' notices)
- Modify, engine: `V32/Run/PlanRunner.Agents.cs` and delete `V32/Run/ConceptSources.cs` (D12); `Migration32/UsingStep.cs` (the flag and the old path for a `concept_list` node removed); `src/Consultologist.Api/V32/V32AgentCatalogueLoader.cs` (D11: plan-13's loader, its D11 and Task 3, refuses a definition with `tools` or `tool_choice`); `src/Consultologist.Api/V32/V32StartChecks.cs`, called by `V32JobStarter.cs` as plan-13's start checks are (the start's refusal for a stored package that pins `text_writer@48`, D13; plan-13's `plan` failure at the run for a pinned version the engine lacks stays behind it)
- Modify, tests: every V32 golden and all 22 snapshots, regenerated; the test host's settings (`Services__snomed_search__*`, `Services__snomed_concepts_by_id__*`, `Detectors__health_text__Address`, `Models__health_text_model__Version`) for any start test over the fixtures; `tests/V32ContractsTests.cs`; `tests/V32Catalogue/sent-before.json` (the five packages' entries replaced); `tests/V32Run/CallNodesRunTests.cs` (plan-15's)
- Delete: `tests/Fixtures/V32HandEdits/_contracts/`
- Create: `tests/V32Engine/NoToolsTests.cs`

**Earlier plans' tests this task turns, each changed here:**
- Plan-13: `EveryStartingAgent_DeclaresWhatTheTableSays` (the `concept_extraction` row goes; four entries); `ADefinitionFile_IsAByteCopyOf31s` (holds for an entry whose current version is 31's; `text_writer` is left out, with its own test `TextWritersDefinition_HasNoTools_AndTheRuledInstructions`); step 39's count (75 `text_writer`, 14 `custom_json`, 9 `judgement`, 0 `concept_extraction`, 22 notices); `Requires_ListsEachAgentOnce_AtItsCurrentVersion` (the new version).
- Plan-15 and plan-16: `A31Package_RaisedTo32_HasNoNewKind_AndRunsAsBefore` runs over the fixtures that have no hand-edit folder; a new `ARaisedPackageWithHandEdits_HasTheNewKinds` covers the five.
- Plan-13: `Step39_WritesUsing_OnEveryAgentNode`: its row for `concept_list` (which gave `concept_extraction`) becomes "no `using`, one notice"; the flag is gone.
- Plan-13: `SentBytesTests`: unchanged for the 17 fixtures with no hand edits; the five packages' entries in `sent-before.json` are replaced, and the pull request lists them.
- Plan-18: `NoV32ContractFile_HoldsAnOldConceptFieldName` loses its exemption of the definitions folder, since `concept_extraction`'s definition is gone. If plan-18 limited a contract test that ties an agent's built-in schema to its format, the limit is lifted. `Step25HashesTests`: if it pins a value of one of the five packages that moves again here, the pinned value is regenerated and listed (not determined in planning).
- The V32 copy of `tests/V31Migration/OfflineRunTests.cs:328-331`, if the scaffold made one: it calls `ConceptSources.Stamp` and is changed when the class is deleted.
- Any test that starts a job on one of the five fixtures: it needs the settings above.

- [ ] **Step 1:** Write the failing tests: *Review Focus* 4; in `tests/V32Engine/NoToolsTests.cs`, `TextWritersDefinition_IsTheDeployedBytes` (the pinned file's SHA-256 is the one above) and `TextWritersDefinition_HasNoTools_AndTheRuledInstructions`; `ANodeUsingConceptExtraction_IsRefusedAtPublish_AsNamingNoEntry`; `APackagePinnedToTextWriter48_IsRefusedAtStart_WithASentence`; `AConceptsSource_IsWrittenByThePackage_NotStamped`; in `CallNodesRunTests`, on a stub host: `AnEmptyIdList_CountsOneCall_AndSendsNothing`, `MoreIdsThanTheCap_CountOneCallForEachRequest` (R574), `Publish_CountsOneCall_ForTheLookupByIds` (R578); `ARaisedPackageWithAConceptNode_AndNoHandEdits_DoesNotPublish` (D10); `TheReport_CarriesTheHandEditsNotices`; `WhatMoves_InAFixtureWithNoConceptNode_IsOnlyTextWritersVersionAndThePackageHashes`.
- [ ] **Step 2:** Move the pins. Make the engine changes; build. Set step 39's flag; make `Raised.From31` lay the folders over; turn the earlier tests listed above; build.
- [ ] **Step 3:** Regenerate goldens with `GOLDEN_UPDATE_V32=1` and all 22 snapshots; export conformance, push, re-pin. Read the diff against *What moves at the switch*. In the 17 fixtures without hand edits, anything but `text_writer`'s version, the definition's hash and the package's and record's hashes is a **block**. `SentBytesTests` passes for the 17 with `sent-before.json`'s entries for them untouched; the five packages' entries are replaced from the regenerated run and listed in the pull request.
- [ ] **Step 4:** Full suite. Commit and push.

### Task 6: The Web, the documents and the pull request

- [ ] **Step 1:** Browser test `AConceptGroupsRows_AreShownInRunOrder`, on a fixture job with the new rows (a `detect`, two `retrieve` kinds, a loop). Expected: pass with no change to the Web (R515, R562); a failure that needs one is a **block**.
- [ ] **Step 2:** Documents: `engine-v32.md` (no agent with a tool at 32; the new entry's three settings; what 31 keeps until R250's step; dev packages published again), `package-format-v32/index.md`, the agents repository's README for the 32 folder, and each hand-edit folder's `README.md` (R579).
- [ ] **Step 3:** Full build and suite; `.github/scripts/run-e2e.sh`; each check script. Open the pull request into `m40-build`. Its first paragraph says the gap of R566 is closed. Under *Decisions made during build*: every notice of D7, every judgement change of D8, each publish note that changed, the hashes that moved, the five packages' replaced entries of `sent-before.json`, and the known limit of R578.

---

## Points ruled after the revision (R571 to R575, 2026-12-26)

1. **R571 (was N1).** A finding is dropped when its certainty is `negative` or `negative_possible`. A `future` finding is kept.
2. **R572 (was N2).** A finding with no SNOMED code gives no concept. In the trial 316 of 544 findings had none (measured).
3. **R573 (was N3).** A code the service does not hold gives a concept with `id` `null` and `term` the note's words. An id is only ever copied from the service's reply.
4. **R574 (was N4).** More distinct ids than the cap: several requests, each a counted call. Task 2 tests the batches; Task 5 tests the count in the runner.
5. **R575 (was N5).** The lookup loop's `parallel` is 4, a first value, to be measured on dev with the first reading (R563).

## Points ruled after the second independent read (R576 to R580, 2026-12-26)

1. **R576.** All 22 final concept nodes take `onEmpty: accept`. The 16 old `failIfEmpty` sentences go into the migration notices.
2. **R577.** P28's rule, which refuses an agent with a tool, is dropped from 32's plans. No plan built it.
3. **R578.** Publish counts one call for the lookup by ids; a run may make more (R574). A known limit.
4. **R579.** R561 stays. Each later plan edits the hand-written files itself, and a test checks every hand-edit folder at the current 32.
5. **R580.** The three blocks that wait on the other agent are needed before this plan is approved.
6. **R581.** An empty id list sends no request and still counts one call; plan-15's runner is not changed.
7. **R582.** The guard on a definition with `tools` stays (D11). Its ground is R56 and R560.
8. **R583.** Area 11's plan builds `onEmpty` on a `computed` node.

## Not in this plan

- **The two fields renamed, `terms_subset` 2.0.0, the id pattern:** the first pull request.
- **31's two agents with the tool, and the MCP app:** slice 6's last step (R250).
- **The rule operations and the formatter:** area 11, built before this.
- **Classifiers, and the per-leaf record:** area 12.
- **The public packages raised:** slice 6 (A15, A17), which lays these same folders over.
- **A later rewriter step applied to the hand-written files.** The folders are laid over after the rewriter (R561), so steps that later areas add (among them step 38's `alwaysRun` and a flow node's `if`, step 40's per-leaf `expect` on `computed`, step 42's `onEmpty` on `computed`, and steps 45, 48 and 49's `prompt.markers`) never reach them. Each later plan edits the five folders by hand, and `EveryHandEditFolder_IsValidAtTheCurrent32` is red until it has (R579).
- **A publish rule that refuses a node whose agent has a tool (P28):** dropped (R577).
- **The real SNOMED ids already in the repository:** left until Infoway answers (R264, R570).

## Verification (end to end)

1. The build, the suite and the browser suite are green on the pushed head; `V31FrozenTests` passes.
2. `ConceptNodesTests`, `SnomedConceptsByIdTests`, `HandEditsTests` and `NoToolsTests` pass.
3. Each of the five fixtures, raised with its hand edits, publishes and runs offline; its snapshot is read.
4. The owner's, on dev: Owner action 6.

## Not verified while planning (the builder reports, and stops where noted)

- Anything under the `v32` folders; they do not exist yet. Line numbers are 31's.
- Whether a `rendered` node's text fits the detector's `text` argument of format `string`. `V31/FormatTypes.cs:755-756` says a text kind fits `string`, if `CallNodes.Check` uses that fit; plan-16 does not say it does.
- Whether publish treats `node.<id>_codes.value` as possibly `null` for R114, where `with.ids` reads it.
- Whether a plan-15 test requires every registered entry code to have a catalogue entry (Task 2).
- What the terminology server answers for an id in the body that is not a number. A `rejected` would fail the node. `<id>_codes` holds only what the detector gave as a SNOMED code.
- The spelling of SNOMED CT's `system` in a finding's `codes`, which plan-16's recordings fix; more than one spelling is a **block**.
- Whether `Step25HashesTests` pins a value that moves again here.
- Which fixture the browser tests run.
- The number of terms, the match rate and the calls on any model but the stand-in, and on real notes.
- Whether deploying a new version of the `test-json` agent affects 31 or the 5 to 30 engine, which name their agents by version.
- `producers.md` rounds 1 to 8 and 11, and `names.md` beyond rulings 18 to 24: read at the passages cited, not in full.
- That areas 00 to 09 and 11 are built as planned.

**Decided by the sources, and no longer open:** `plaintext` fits a `string` member (`V31/FormatTypes.cs:755-756`); a loop must name a format for its own list; `lower` and `trim` on a `string` give a `string` (`V31/ExpressionChecker.Operations.cs:423-431`, `LowerOrTrim`); an `if`'s branches must have one type.

### Carried to area 11's plans, and settled

1. Whether `first` gives a nullable type: **no** (R585; plan-20, D4).
2. How the checker types a member read through a loop item that may be `null`: **it is nullable, and there is no narrowing** (plan-20, D5). The propose assembly is rewritten so that it reads none (R586).
3. Whether a `computed` node may name a catalogue format: **yes**, settled by the code read with no ruling (`V31/SourceTypes.Nodes.cs:113-128`; plan-20, D15, pinned by a test).
4. `onEmpty` is built on a `computed` node (R583) and on a `call` node (R587), in plan-20.
5. Everything else under *What this plan needs from area 11*: met in plan-20 at the places cited there. Plan-20 is built before this plan (R551), so its Task 3 types these rules as copied from this plan's text, not from files (`In_OverAMapsResult`, `ItemParent_AcrossTwoListOperations`, `TheDetectAssembly_Types`, `TheProposeAssembly_Types`); the hand-edit files do not exist then. **When this plan is built, each rule it stores must equal the rule the matching plan-20 test holds.** The builder compares the four and lists the result in the pull request; a rule that differs is corrected here, or, where the difference is meant, the plan-20 test is turned in this plan's switch and named.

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
| 9 | Stated: `type` `""` (R567); `term` (R569); which findings (R568); the pools; `.items` for the bound; `onEmpty` `accept` on the lookup; the old sentences (16, not 22, and no longer carried: see the second read); the snippet; the formats; `string` terms. N1 to N5 were left open and are ruled as R571 to R575 |
| 10 | The snapshot is a file in the hand-edit folder (D6) |
| 12 | The readers that must not change are 5 and 8; a check both passes and fails |
| 13 | Calls are 69 and 75 at the bound |
| 14 | The check-digit test covers this plan's files only, with the `999` marker (R570) |
| 15 | Notices are `notices.json`, carried into the report (D7), with wording drafted; the dev reading publishes every package that uses `text_writer` |

## Revisions (2026-12-26, after the second independent read)

A reviewer who wrote neither plan read this one after its revision. Counts were made again by script (`/home/factory/Projects/M40/scratch-concepts-review2/`). No service was called.

| Finding | What changed |
|---|---|
| 1 | `SentBytesTests` holds for the 17 fixtures with no hand edits; the five packages' entries of `sent-before.json` are replaced in Task 5 and listed |
| 2, 17, 19 | 16 nodes had a sentence, not 22. All 22 final nodes take `onEmpty` `accept`, and the 16 sentences go into notices (R576) |
| 3 | The propose route's assembly rebuilds each concept with `object`; the nullable read is a block and is carried to area 11 |
| 4 | `plaintext` into `string`, a loop's format (`concept_entry_list`) and `lower`/`trim` are stated as decided; the `if` wraps the whole `object` |
| 5 | The lookup by ids fits plan-15's host: route 0 for every batch, the map's `OmittedId` mode, the path under `Calls/`, signatures, the cap as `0` with a marker, the list's hash; an empty list counts one call; the counting tests are in `CallNodesRunTests` at Task 5 |
| 6 | P28's rule, D12's first half and the two test lines are gone (R577) |
| 7 | What area 11 must supply is listed in full |
| 8 | R561 stays; a test over every hand-edit folder, and a line in *Not in this plan* and each README (R579) |
| 9 | The snippet was placed by 16 files; the notice is reworded; the index files are in Tasks 1 and 4 |
| 10 | Stale text from before R571 to R575 removed |
| 11 | Tests for R571 and R572 added to Review Focus 3 |
| 12 | The definition file's `version` and header comment |
| 13 | The snapshot's path; notices as strings in `handEdits`; the test-only contracts folder; step 39's flag removed in Task 5; the calls test renamed; D6 says values, not replies |
| 14 | Plan-18's tests that change here are named in Task 5 |
| 15 | `test/general`'s join; `note_body`; one spelling of the system, else a block |
| 16 | The invented-id check covers every file this plan adds, on whole id values |
| 18 | Publish counts one call for the lookup by ids, a known limit (R578) |
| 20 | The three blocks are owner actions needed before approval (R580); the branch's name is marked as unchecked |

## Revisions (2026-12-26, after area 11's plans were written)

| Ruling or finding | What changed |
|---|---|
| R586 | The propose route's assembly is a `merge` of a `map` over the loop's `.value` and a `map` over the items not completed, reading `item.value.item.value`; matched concepts first. The block on a nullable read is gone |
| Area 11's review, finding 2 | The hand-written files are in the formatter's stored form with derived members; `EveryHandEditFolder_IsValidAtTheCurrent32` also asserts formatted; no `* -text` (R596) |
| R583, R585, R587; the code read | *What this plan needs from area 11* names plans 20 and 21 and where each line is met; the carried points are marked settled |
| | The Spec's range is R550 to R599; the nesting depth is about 26, as counted by area 11's reviewer |

## Revisions (2026-12-28, after the fourth independent read, across the plans)

| Source | Change |
|---|---|
| The across-plans read, finding 8 | The four rules are typed in plan-20 from this plan's text, since plan-20 is built first; this plan's stored rules must equal what those tests hold, and the builder compares them |
| The other agent's replies (2026-12-28); R976, R980 | The body member is `conceptIds` and the reply is a list not in the order sent; the cap on ids in one request is 25, with two tests in place of the placeholder; two of the three blocks before approval are answered |

## Revisions (2026-12-28, after the text-writer version was deployed)

| Source | Change |
|---|---|
| The other agent's report | `<n>` is 49; the file's SHA-256 is `6e0b2448ae111ae2591ad99f160eedb5377b834a2b8e9605ef0687d0870fdf73`; the placeholder and its block are gone; the hash is the new block |
| R983 | The 5 to 30 path's retry without a version now reaches 49; accepted, with its counts |
| R580 | All three points needed before approval are answered |
| The other agent's copy of the file | `agent-definitions/test-json@49.yaml` in the planning folder, its hash checked; the first task copies it |

## Revisions (2027-01-02, the fifth read)

| Source | Change |
|---|---|
| The fifth read, finding 19-1; R1012 | The area is `10b`: its own `add area` and `add plan`, its issue; the note that the branch was unchecked is gone |
| Finding 19-2; R1024 | Owner action 1: no build session publishes to the public registry; the other agent does at the contracts' release, by `plan-46`'s script change |
| Finding 19-3; R1023 | A concept the map refuses makes the lookup by ids invalid and the node fails: said, two tests in Task 2, read for on dev |
| Findings 19-4 to 19-6, 19-8, 19-9 | The header comment kept as it is and `<n>` written as 49; the cap of 25; `TextWritersDefinition_IsTheDeployedBytes` in Task 5; the loader's and the start check's files named; "skipped" for "failed" |
| Finding 19-7; the fifth read of plan 39, outside its group | D4: which folder is a package's, and that a folder whose name begins with `_` is none, with a test |
