# specVersion 32 catalogues, `using` and one `markdown` Implementation Plan (Milestone 40, area 07, first pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-25 in planning. It is not approved.** It was read by an independent reviewer twice: the first draft whole (fourteen findings), then the tasks for step 36, the order of the two switches and the definition files, which were new (the second check's findings on this plan). Every finding is applied, and the owner's rulings R479 to R502 are in place of the open points. The section *Revisions* at the end lists what changed. It was read again in the fifth read (2027-01-02); that read's findings and R1012 and R1022 are applied.

## Context

Slice 1 is planned in twelve plans. This plan opens slice 2, "producers, and the nodes that name what answers them" (`triage.md`; parent #1606). Area 07 is two pull requests, split by step number (`design-rulings.md`, R479, R492, R493):

| Pull request | Plan | Holds |
|---|---|---|
| first, area `07` | **this plan** | the catalogues, `using`, the end of `bindings`, model pinning, step 39, and step 36: one `markdown` format with a layout mark |
| second, area `07b` (R1012) | `plan-14-formats-always-named.md` | steps 35, 35a and 35b: a format is always named |

Areas 08 to 10 are not written: `retrieve` and `detect` (08), `quoted` and the evidence list (09), the concept nodes replaced (10).

At 31 a node cannot name what answers it. `agents/v31/bindings.json` chooses an agent by the node's format and producer, publish copies the choice into `resolve.json`'s `bindings` with a `via` (`format` or `custom`), and the run reads it back (`V31/AgentBindings.cs:11-17`; `V31/CompiledFormats.cs:271-312`; `V31/Templates/AgentTurn.cs:63,77,143-153`; `V31/Run/PlanRunner.cs:910-927`; `Api/V31/RunAgentNodeV31Activity.cs:143-165`). At 32 each agent node names its catalogue entry with `using`, the entry declares what it serves, and `bindings.json`, `bindings` and `via` go (`producers.md`, rounds 10 and 11; R277, R337). The catalogue's `text_writer` entry must name the one `markdown` format with its layout mark (R236), so step 36 comes with it (R493).

The build is run by factoryctl as area 07 of build `m40`, on branch `m40-area-07`, into `m40-build`. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** every agent node of a 32 package names the catalogue entry that answers it; publish checks the entry and fixes the entry's version and its model's version; the run calls the agent by its deployed name and records the model; a job whose package pinned another model version than the host serves is refused at its start; Markdown is one format, `markdown`, with `x-layout` on every reference; a 31 package is rewritten to all of this without asking; and no fixture's prompt, sent format, render or deliverable changes by one byte.

**Architecture:** two switches in one pull request, each with its pieces written and tested first and not called (R331, R332). **The catalogue switch:** `agents/v32/` holds `agents.json` and `models.json`, each `{ version, current, <map> }`. A reader in the format library (`V32/Catalogue/`) parses them. Publish resolves each `using` through it and writes exact versions in `resolve.json`'s `requires.agents` and `requires.models`. `lock.json` keeps 31's shape (R277). The Api loads and attests the catalogue at startup from bundled files and reads one setting for each model entry. The run takes the agent's name from the node's entry, its version from `requires`, and learns from the pinned entry whether the prompt ends with the format's schema (R486). **The `markdown` switch:** the two built-in formats `markdown_block` and `markdown_inline` become one, `markdown`, and the layout is a keyword, `x-layout`, on the reference, read through area 03's narrowing.

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/04-nodes-and-producers.md` §§ 1, 2.1, 3 and 12; `01-files-and-members.md` §§ 1.2, 6.2, 14.1 and 17; `02-formats-and-inputs.md` §§ 1.4 and 1.5; `08-record-and-patient-data.md` §§ 5.2 and 12; `09-migration-and-switch.md` § 4.4 (step 36) and § 4.5 (step 39); `producers.md`, rounds 5, 10 and 11; `design-rulings.md`, R29, R56, R57, R71, R72, R75, R76, R134, R176, R177, R183, R230, R236, R277, R280, R297, R310, R319, R337, R362, R479 to R497, R502, R1012 and R1022; `package-questions.md`, P25, P29 and P33.

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes; `tests/V31FrozenTests.cs` holds it. `agents/v31/`, its reader and 31's definition files `agents/<deployedName>.yaml` stay as they are (`producers.md`, round 5; R494).
- **Shared code keeps 31's behaviour, with a test.** `Agents/AgentSectionGenerator.cs`, `Agents/AgentAttempt.cs` and `ConsultMarkdown` are shared. A change there is an addition, and `A31Job_SendsAndRecordsWhatItDidBefore` pins what a job below 32 sends and writes.
- **32 stays a preview.** A defective `agents/v32/` must not stop a host that does not admit 32 (the scaffold's Review Focus 2). Startup calls no model service: attestation compares bundled files.
- **No address, key or setting's value of the owner's service is in the repository** beyond an agent's `deployedName` (R134, R230). No refusal sentence or log line shows a setting's value. Tests call no live model and no live service.
- **The deployed agent definitions are not changed by the session.** If one must change, that is a **block**.
- **No node has a `model` member, and `using` holds a name only, never a version** (`producers.md`, rounds 10 and 11).
- **What a model is sent does not change.** A prompt, an `inputHash`, a `sentFormatHash`, a render, an output or a deliverable of a fixture that moves in either switch is a **block**.
- **Storage 13 changes in place** while 32 is a preview (P37, R362, R484). Dev records are deleted after this area.
- **Fictional inputs only.** Commits are signed by the build user's key; nothing is merged, tagged, released or deployed by the session.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.

## What is built

### The catalogue files

| File | After area 01 | After this plan | Ruling |
|---|---|---|---|
| `agents/v32/agents.json` | 31's shape with `deployedName` and the three new names (R310); `mediaTypes` since area 03 | `{ version, current, agents }`; every entry has every member of the table below | R71, R72, R134, R183 |
| `agents/v32/models.json` | none | new: `{ version, current, models }`, with the one entry `standin_model` | R75, R280, R496 |
| `agents/v32/definitions/<entry name>@<version>.yaml` | none | new: one definition file for each version of each entry, a byte copy of 31's `agents/<deployedName>.yaml` as it stands at that version | R494, R502 |
| `agents/v32/bindings.json` | 31's shape | **removed** | `producers.md`, rounds 10 and 11 |
| `agents/v32/detectors.json`, `services.json` | none | not here: area 08 | R483 |
| `agents/v32/formats/` | 31's catalogue formats, with titles (R322) | unchanged | |
| `v32/schemas/agents.schema.json`, `models.schema.json` (package-format repository) | 31's `agents` and `bindings` schemas | `agents` in the new shape; `models` added; `bindings.schema.json` and the cases under `conformance/schemas/bindings/` deleted | finding 8 |

The two files carry one `version` between them, checked as 31 checks its two (`V31/AgentBindings.cs:48-51`). Both sit under one release tag, `agents@…`, which `lock.json` already pins (part 08 § 12.4; R277).

### An agent entry (`agents.<name>.<version>`)

| Member | Type | Null | What this plan does with it | Ruling |
|---|---|---|---|---|
| `title` | string, never `""` | no | written by the builder, listed in the pull request; failure sentences take it | R71, R322 |
| `description` | array of lines | yes | written `null` | R71 |
| `producers` | array of `generated`, `quoted` | no, never empty | `["generated"]` on all five; `quoted` is area 09's | R72, R480 |
| `formats` | array of format names or narrowed references | no; may be `[]` | publish checks the node's `format` is listed, written as a node writes it | R72, R76 |
| `anyPackageFormat` | boolean | no | `true`: a format the package or one of its functions defines is also served | R72 |
| `model` | a `models.json` name | no | resolved to the model entry's current version at publish | R75; `producers.md`, round 11 |
| `definitionHash` | `sha256:` followed by 64 lower-case hex digits, as every other hash of the format is written (`CanonicalJson.cs:39`; part 01 § 17.1's example) | no | the SHA-256 of the bytes of `definitions/<name>@<version>.yaml`; attested at startup | R57, R487, R494, R502 |
| `strictRejects` | array of keywords | no; may be `[]` | as 31: left out of the format sent | 31, schema `agents` |
| `retry` | `{ error: { attempts }, capacity: { waitMinutes } }` | both numbers `null` | a number is refused by the catalogue's check | `names.md`, G25, G27, H14; R490 |
| `mediaTypes` | array of media types | no | `[]`; area 03's refusal reads it | R183 |
| `deployedName` | string of letters, digits and hyphens | no | the name the run passes to the model service | R134, R230 |

**What each starting agent declares** (R236, R480, R489, R491; values carried from `agents/v31/agents.json` and `bindings.json`, read 2026-12-25):

| Entry | Version | `formats` after the catalogue switch | `formats` after the `markdown` switch | `anyPackageFormat` | `strictRejects` | `deployedName` |
|---|---|---|---|---|---|---|
| `text_writer` | 48 | `plaintext`, `markdown_block`, `markdown_inline` | `plaintext`, `{ "$ref": "markdown", "x-layout": "block" }`, `{ "$ref": "markdown", "x-layout": "inline" }` | `false` | `["format"]` | `test-json` |
| `judgement` | 1 | `judgement` | the same | `false` | `["format"]` | `judgement` |
| `classification` | 1 | `classification` | the same | `false` | `["format"]` | `classification` |
| `concept_extraction` | 1 | `concept_list` | the same | `false` | `["format"]` | `concept-extraction` |
| `custom_json` | 1 | `[]` | the same | `true` | `["format"]` | `custom-json` |

All five name `"model": "standin_model"`. An entry's members change in place while 32 is a preview; changing `formats` makes no new version, since the version is the definition's in the model service (R489).

### A model entry (`models.<name>.<version>`)

| Member | Type | Null | Ruling |
|---|---|---|---|
| `title` | string, never `""` | no; written by the builder | R71, R496 |
| `description` | array of lines | yes | R71 |
| `identity` | `{ name, version }`, both strings | no | R75 |
| `weights` | `{ open, hash, source, quantisation }` | `open` never `null`; the other three may be | R75 |
| `software` | `{ name, version }` | both may be `null` | R75 |

The one entry is `standin_model`, version 1, closed weight: `weights.open` `false`, the other weights members and `software` `null` (R75, R280, R496). Its `identity.name` and `identity.version` are given by the owner (R297, R496); until then both hold the placeholder `OWNER-TO-GIVE`, which the catalogue's check refuses.

### `using`, from the node to the record

| Place | At 31 | At 32 | Ruling |
|---|---|---|---|
| An `agent` node's header | no member | `"using": "<entry name>"`, required, a name only | `producers.md`, rounds 10 and 11 |
| Any other kind's header | no member | `using` refused (`detect` and `retrieve` are area 08's) | `producers.md`, round 10 |
| Publish | the binding is looked up by format and producer (`V31/SourceTypes.Nodes.cs:31,119-158`, S02-012, A07-014) | the entry is looked up by name in `current`; refused when the name is unknown, when the entry does not list the node's `producer`, or when it lists neither the node's `format` nor `anyPackageFormat` for a package's own format | part 04 § 3.1; R72 |
| Publish, on a host | nothing | a note, and the package still publishes, where the host's setting for a model names another version than the one pinned | R495 |
| `resolve.json`, an agent node's entry | no member | `using`, as written | R277 |
| `resolve.json` `requires.agents` | name to version, from the bindings | name to the version `current` named at publish | `producers.md`, round 5; R71 |
| `resolve.json` `requires.models` | none | name to exact version; `{}` for a package with no agent node | R277 |
| `resolve.json` `bindings` | `{ <format>: { generated: { agentName, agentVersion, via } } }` | **removed** | R277, R337 |
| `lock.json` | pins `catalogues.agents` by tag | unchanged in shape; `documentVersion` stays 2 | R277, R319 |
| The prompt's end | the format's schema is appended where `via` is `custom` (`AgentTurn.cs:77-78`) | appended **exactly when the pinned entry's `formats` does not list the node's format** | R486 |
| The row's `agent` | `{ name, version, binding: { format, producer, via } }` (`PlanRunner.cs:927`; `RecordRows.cs:25-36`) | `{ name, version }` | R176, R484 |
| The row's `model` | none | on an agent row `{ name, version, identity: "declared", reported }`; `null` on every other kind | R177, R484, R485 |
| `model.reported` | the reply's model string is returned and dropped (`AgentSectionGenerator.cs:300-314`, `132-151`) | the string of the last completed attempt, else `null`; recorded, never compared. It may be a deployment's name | R485 |
| The model service call | the catalogue name and version | `deployedName` and the pinned version | R134 |
| A job's start | the engine holds every `requires.agents` entry or refuses | also refused when the setting for a required model is absent, is not a whole number, or names another version than the one pinned | P25, R488 |

### Step 36: one `markdown`

| Thing | At 31 and after area 06 | After this plan | Ruling |
|---|---|---|---|
| The built-in formats | `markdown_block.json`, `markdown_inline.json`, each with `x-markdown` | one `markdown.json`; the two are retired | `input-kinds.md`, § Text formats |
| `markdown.json`'s members | | `$schema`, `$id`, `title` (the builder's, R322), `"type": "string"` and `"contentMediaType": "text/markdown"`, which both retired files hold and by which `FormatTypes.KindOf` finds a Markdown text (`V31/FormatTypes.cs:271-279`). **No `description`, no `x-markdown` and no `x-layout`.** At 31 the two files hold no other member; one that areas 01 to 06 added to both is carried over and listed in the pull request | part 02 § 1.4; the second check, finding 6 |
| A reference's full form | the target's own description, joined with the site's as `<target>\n<site>` (`FormatTypes.cs`, `Site`) | the description `keywords.json` gives for the reference's `x-layout` value stands in the target's place, then the site's as before. So `formatHash` covers the layout's description, with no pin in `lock.json` (R277), and the sent copy, built from the full form (`SentFormat.cs:54`), is 31's bytes for `block` | part 02 § 1.4; the second check, finding 6 |
| The layout | the format's name | `x-layout`, `block` or `inline`, required on every reference to `markdown`; a bare `markdown` is refused | part 02 § 1.5 |
| `keywords.json` | `properties.media_type.enum` (area 03) | gains `x-layout`, with the description sent for each value | part 02 §§ 1.4, 1.5 |
| The description a model is sent | 31's for each format | `block`: 31's, unchanged. `inline`: the new wording of part 02 § 1.5 | `formats.md`, #1522 |
| A format file that holds `x-markdown` | allowed | `x-layout` in its place; `x-markdown` refused | part 09, step 36 |
| Where each layout is refused | 31's rules | unchanged, in the three places this plan holds: inline refused on a deliverable and on an input; `extract.format` states `block`. The fourth, `prompt.format`, is area 14's (R482) | part 02 § 1.5 |
| A deliverable row's `format` | a string, the format's name (`PlanRunner.Deliverables.cs:145-149`) | the reference as the source wrote it: `{ "$ref": "markdown", "x-layout": "block" }` for a note; a name for every other format | part 08 § 5.1 |

**What step 36 rewrites in the 25 fixtures** (hand edits laid over; counted by the first reviewer and again by the second's own script, 2026-12-25): 346 references, **counted on the 31 fixtures as they stand, fed to the step alone.**

| Kind | Count |
|---|---|
| bare `format` names: 105 leaf nodes (66 agent, 39 rendered), 64 deliverables, 39 snippets, 27 macros, 26 inputs, 14 flow nodes, 4 renderers | 279 |
| a renderer's `accepts` (31's `input`) | 4 |
| `$ref`s inside inline schemas | 63 |
| `markdown_inline`, anywhere | 0 |
| `x-markdown` in a package's format file | 0 |

**What step 36 also meets in the pipeline,** beyond the 346, because earlier steps write 31's names: the 40 `extract.format` names step 33a wrote (plan-04, D6; all 40 are Markdown: 26 on a bare input, 14 on a list), each rewritten to `{ "$ref": "markdown", "x-layout": "block" }`; and the `format` of each heading node step 29a added (plan-02, D8). So the report line of a raised fixture shows more than its share of 346; `Step36_InThePipeline_AlsoRewritesExtractFormat_AndTheHeadingNodes` pins the 40 and the heading nodes on the fixtures. After the second pull request the 63 inline `$ref`s are 35 inside 46 format files, and the base count is 318 (`plan-14-formats-always-named.md`).

**Hashes.** Moves: `sourceHash`, `resolveHash`, `lockHash`; `formatHash` and `typeHash` on every Markdown site, since both keep the keyword. Does not move: `sentFormatHash` for a block site (the description is 31's); every prompt's `inputHash`; every output and deliverable hash. `using` moves `sourceHash`, `resolveHash`, `lockHash` and the record's hash, and no row hash: `inputHash` is the sent text (`AgentTurn.cs:262`) and `sentFormatHash` covers `strictRejects` only.

### The rewriter

| Step | What it writes | Count on the fixtures | Ruling |
|---|---|---|---|
| 36 | `markdown_block` becomes `{ "$ref": "markdown", "x-layout": "block" }` and `markdown_inline` the same with `inline`, wherever a format is written: a `format` member, `accepts`, `extract.format`, and a `$ref` at any depth of an inline schema or a format file. `x-markdown` in a format file becomes `x-layout`. Mechanical, one report line with its count | 346 | part 09, step 36; R436's form |
| 39 | `using` on every agent node, from its format read as a `FormatReference`: `plaintext`, `markdown`, `markdown_block` or `markdown_inline` gives `text_writer`; `judgement`; `classification`; `concept_list` gives `concept_extraction`; a format the package or one of its functions defines gives `custom_json`. Any other format: no `using`, and a hand-edit notice. Mechanical, one report line with its count | 120 agent nodes, all `generated`: 75 `text_writer` (66 block Markdown, 9 plain text), 22 `concept_extraction`, 14 `custom_json`, 9 `judgement`, 0 `classification` | part 09, step 39; R29, R56 |

**Order:** by number, step 36 before step 39. Until Task 8 wires step 36, step 39 runs alone and meets 31's two names; after it, step 39 meets `markdown`. Its map holds all four spellings, so its result is the same.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | `agents/v32/` holds `agents.json`, `models.json` and `definitions/` after this plan. `bindings.json` is deleted in the catalogue switch. The catalogue's schemas are in the package-format repository, `v32/schemas/`. | R71, R277, R494; finding 8 |
| D2 | The catalogue's reader is in the format library, `V32/Catalogue/`, since publish and the offline harness need it without the Api. It replaces the V32 copy of `AgentBindings.cs`. | plan |
| D3 | `current` picks the version at publish. A `using` whose name `current` does not hold is refused; so is an entry whose `model` names no `models.json` entry with a current version. | R71; `producers.md`, round 11 |
| D4 | Entry versions stay 48 and 1. The run passes the version with `deployedName`. | R489 |
| D5 | A definition file is `agents/v32/definitions/<entry name>@<version>.yaml` (R502), a byte copy of 31's bundled `agents/<deployedName>.yaml`; no service is called to make it. Startup checks, for every version the catalogue lists, that the file exists, that `sha256:` plus the hex of its bytes' SHA-256 is the entry's `definitionHash`, that the version the file states is the entry's, and that the file's `name` is the entry's `deployedName`. 31's `agents/<deployedName>.yaml` and its check (`V31AgentsCatalogue.cs:69-70,104-112`) are untouched. | R487, R494, R502 |
| D6 | Publish compares a node's `format` with each `formats` item by area 03's `FormatReference`: a name with a name, a narrowed reference with the same narrowed reference. A format the package or one of its functions defines matches only `anyPackageFormat`. | R76; part 04 § 3.1 |
| D7 | `requires.models` lists each model entry named by an agent in `requires.agents`, with the version `current` named at publish. The runner finds a node's model through the pinned agent entry's `model`. | R277; finding 5 |
| D8 | The catalogue's own check, in `scripts/check-v32.py` of the agents repository and at startup: both files parse to R71's shape and carry one `version`; every `current` name has that version; every entry has every member; `producers` is not empty; `deployedName` holds letters, digits and hyphens only; `model` names a `models.json` entry; a `formats` item that needs a keyword carries it, **checked on each agent's `current` version only** (R1022: an older version's entry never changes, R71, so a format that gains a required keyword later does not make its listed item a fault; a package pinned to that version is published again); a `retry` number is refused (R490); `OWNER-TO-GIVE` is refused (R496); each listed version has its definition file with the right hash, version and `name` (D5). | R72, R134, R230, R490, R494, R496, R1022 |
| D9 | The setting for a model entry is `Models__<entry name>__Version`, a whole number, with no default. Absent, malformed or different, it refuses a 32 job that requires that model at the job's start, with a sentence that names the model entry and never the setting's value. **Where the setting names another version than the one pinned, the sentence is the draft ruled 2027-01-02 (R1071):** "This workflow (<package>@<version>) was published for another version of <model title> than this engine runs. Run it again; if it is refused again, tell the operator." `<model title>` is the pinned model entry's `title`; `<package>` and `<version>` are the plan's own (`RunPlan.Package`, `RunPlan.Version`). Where the setting is absent or malformed no ruling words the sentence, and it stays the builder's. The check is one function, `ServedModels.Check` (Task 3), which gives a `StartRefusal` for each such model; the start checks of plans 15 and 16 give the same type. What the host serves is read there and nowhere else: `RequiresCheck`, which runs when a compiled package is loaded, asks only whether the bundled catalogue holds the pinned model version (Task 5). The offline harness and the publish script have no setting and make no check. | R488, R1071; finding 9; the fifth read, findings 3 and 4 |
| D10 | R486's rule is one function, `AgentCatalogue.EndsWithSchema(AgentEntry entry, FormatReference nodeFormat)`: true exactly when the entry's `formats` does not list the format. `AgentTurn.Prepare` takes the entry. The offline host (`Harness/OfflineHost.cs:54`) uses the catalogue bundled with the engine, the same files the Api loads. A pinned version the engine lacks stays a `plan` failure (`RunAgentNodeV31Activity.cs:68-73`). | R486; finding 6 |
| D11 | The new startup loader is a new class, `V32AgentCatalogueLoader`, exercised on test copies until the catalogue switch, which swaps the registration from the copied `V32AgentsCatalogue`'s old reading. | finding 3 |
| D12 | `x-layout` is read through area 03's narrowing: `FormatReference("markdown", { "x-layout": … })`. One function, `MarkdownLayout.Of(FormatReference)`, replaces the three `x-markdown` readers (`FormatTypes.cs:271-279`, `FormatDialect.cs:56`, `FormatValues.cs:23`). **Four more readers are not `x-markdown` readers and would lose the layout:** `Run/PlanFormats.cs:252-253` takes the text kind from the bundle entry's `$id`, which at 32 is `markdown` for both layouts (`:273` uses it for inline); `Api/V32/DeliveryChannels.cs` (31 line 246) then falls through to fenced JSON; `src/Consultologist.Web/Shared/Create31/RunView31.razor:66` compares a deliverable row's `format` with the text `"markdown_block"`, so a note would be drawn as plain text; `Web/Services/Workflow/V31/InputShape.cs:112` tests the `$id`'s suffix. Each takes the layout from the reference, through `MarkdownLayout` in the engine and its twin in the Web. The full form of a reference is built as the table above says. | part 02 §§ 1.4, 1.5; part 08 § 5.1; the second check, findings 6 and 7 |
| D13 | Proof that nothing sent changes: `tests/V32Catalogue/sent-before.json`, written in Task 1 from the suite as area 06's last plan left it, holds for each of the 22 fixtures that publish every prompt's `inputHash`, every `sentFormatHash`, and every render, output and deliverable hash. `SentBytesTests` compares it with the same run after each switch. | plan |
| D14 | New sentences and notices are drafts until slice 6's review, each listed in the pull request: an agent node with no `using`; `using` on another kind; `using` that is not a name; an unknown entry; an entry that does not serve the node's producer; an entry that does not write the node's format; a model the host serves at another version, whose draft is D9's wording, ruled 2027-01-02 (R1071), and not the builder's; a model with no setting or a malformed one, in the builder's words; the publish note of R495; a bare `markdown`; `x-markdown` at 32; step 39's hand-edit notice. | K44; R339; R1071 |
| D15 | Each switch is one task (Tasks 5 and 8). | R331, R332 |

## Owner actions (not tasks)

1. Approve the plan once it is on `main`: `sudo factoryctl add area m40 07`, then `sudo factoryctl add plan m40 07 <this file's path>`. The second pull request is its own area, `07b`, added with its own plan (R1012): `add plan` on `07` for it would replace this plan's pin.
2. Create area 07's issue (`M40 build, area 07: the catalogues, using and one markdown`, label `m40-area`).
3. Before Task 1: ask the other agent to read the stand-in deployment's model name and version in Azure, and give both to the builder for `standin_model`'s `identity` (R297, R496). Until they are given, Task 1 is a **block**.
4. After the merge, before the dev deploy: set `Models__standin_model__Version` on dev to `1`. Then deploy dev, delete dev's 32 records, publish the raised fixtures again, and read one run.

## Review Focus

1. **A node answered by an entry that does not serve it** → `UsingTests.AnEntry_ThatDoesNotListTheProducer_IsRefused`, `…ThatDoesNotWriteTheFormat_IsRefused`, `APackagesOwnFormat_NeedsAnyPackageFormat` (Task 5).
2. **A package running on a model it did not pin** → `ModelPinTests.AJob_IsRefused_WhenTheHostServesAnotherVersion`, `…WhenNoSettingNamesTheModel`, `…WhenTheSettingIsNotAWholeNumber`; each asserts the sentence, that no node ran, and that the setting's value is in no sentence and no log line (Task 5). The first asserts D9's ruled wording (R1071), with the package, its version and the model entry's `title` filled in.
3. **A catalogue release moving a published package** → `UsingTests.APublishedPackage_KeepsItsVersions_WhenCurrentMoves`: the same `resolve.json` runs against a two-version catalogue whose `current` has moved, and calls the pinned version, whose own definition file attests (Task 5).
4. **A defective 32 catalogue stopping a production host** → `AHostNotAdmitting32_DoesNotReadTheV32Catalogue` still passes; `AHostAdmitting32_WithABadCatalogue_DoesNotStart` gains a row for each of D8's checks, and `AnOlderVersionsFormatsItem_IsNotHeldToTheKeywordCheck` passes (R1022) (Tasks 3, 5 and 8).
5. **A model sent something else** when `via` goes or `markdown_block` is renamed → `SentBytesTests.AfterTheCatalogueSwitch_NothingSentDiffers` and `…AfterTheMarkdownSwitch…`, over all 120 fixture agent nodes; and `PackageFormatRouteTests.ThePrompt_EndsWithTheSchema_ExactlyWhere31sDid`, over the 14 nodes on a package's own format and the 106 that are not (Tasks 5 and 8).

---

### Task 1: The catalogue's contracts, pushed and not pinned; and what is sent today

**Files (submodules, on their `m40-build`):**
- `external/consultologist-agents/agents/v32/`: `agents.json` in R71's shape with the five entries, `formats` in 31's names; `models.json` with `standin_model`; `definitions/text_writer@48.yaml` and the other four `@1.yaml`, each a byte copy of 31's `agents/<deployedName>.yaml` (`test-json.yaml` for `text_writer`), with `definitionHash` in each entry as `sha256:` plus the hex of that file's bytes; `scripts/check-v32.py` (D8). `bindings.json` stays in this commit and is deleted in Task 5's.
- `external/consultologist-package-format/v32/`: `schemas/agents.schema.json` (the new shape), `schemas/models.schema.json` (new), `schemas/node-agent.schema.json` (`using`, required), the other node schemas (`using` refused), `schemas/resolve.schema.json` (no `bindings`; `requires.models`; a node entry's `using`), their conformance cases, `sentences.json` (D14), `scripts/check-v32.py`. `bindings.schema.json` and `conformance/schemas/bindings/` stay in this commit and go in Task 5's.
- `external/consultologist-provenance/provenance-record.md` (lines 320 to 328 and 647 at 31: the row's `agent` and `model`, R484, R485).
- Create: `tests/V32Catalogue/sent-before.json`, `tests/V32Catalogue/SentBytesTests.cs` (D13)

- [ ] **Step 1:** If `standin_model`'s `identity` has not been given, **block** (Owner action 3).
- [ ] **Step 2:** Edit, and run each repository's `check-v32.py`. The agents repository's fails on each of D8's faults, shown by a fixture file for each. Commit and push each `m40-build`. Move no pin.
- [ ] **Step 3:** Write `sent-before.json` from the 22 fixtures as the suite now runs them, and `SentBytesTests.TheFixtures_SendWhatTheRecordedFileHolds`, which passes now. Full suite. Commit and push.

### Task 2: The catalogue's reader, written and not yet called

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/Catalogue/AgentCatalogue.cs`, `ModelCatalogue.cs`, `CatalogueFile.cs`; `tests/V32Catalogue/CatalogueTests.cs`, with test copies of the two files

**Interfaces:**
- Produces:
  ```csharp
  public sealed record AgentEntry(string Name, int Version, string Title, IReadOnlyList<string> Producers,
      IReadOnlyList<FormatReference> Formats, bool AnyPackageFormat, string Model, string DefinitionHash,
      IReadOnlyList<string> StrictRejects, IReadOnlyList<string> MediaTypes, string DeployedName);
  public sealed record ModelEntry(string Name, int Version, string Title, string IdentityName, string IdentityVersion, bool OpenWeights);
  public sealed class AgentCatalogue
  {
      public static AgentCatalogue Parse(string agentsJson, string modelsJson);   // throws FormatException naming the file and the member
      public string Version { get; }
      public AgentEntry? Current(string name);
      public AgentEntry? At(string name, int version);
      public IReadOnlyList<AgentEntry> Every { get; }                              // every listed version, for attestation
      public ModelEntry? CurrentModel(string name);
      public ModelEntry? ModelAt(string name, int version);
      public UsingVerdict Serves(AgentEntry entry, string producer, FormatReference format, bool packageFormat);   // Serves, WrongProducer, WrongFormat
      public static bool EndsWithSchema(AgentEntry entry, FormatReference nodeFormat);                              // D10
  }
  ```
  `Parse` checks every member of both files, the ones `ModelEntry` does not carry among them (`description`, the three other `weights` members, `software`).
- Consumes: area 03's `FormatReference`.

- [ ] **Step 1:** Tests: `Parse_ReadsBothFiles`; one `Parse_Refuses…` for each of D8's faults that the two files alone show, each naming the file and the member (`ARetryNumber`, `ThePlaceholder`, `TwoVersionsThatDiffer` among them); `Current_IsTheMapsVersion_NotTheHighest`; `At_FindsAnOlderVersion`; `Serves_ANameAgainstAName`, `…ANarrowedReferenceAgainstTheSame`, `…ADifferentLayout_IsWrongFormat`, `…APackageFormat_OnlyThroughAnyPackageFormat`, `…AProducerNotListed_IsWrongProducer`; `EndsWithSchema_IsTrue_ExactlyWhenTheFormatIsNotListed`. Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 3: The loader and the model setting, not yet used by a job

**Files:**
- Create: `src/Consultologist.Api/V32/V32AgentCatalogueLoader.cs` (D11: reads a folder, calls `AgentCatalogue.Parse`, attests every version by D5); `src/Consultologist.Api/V32/ServedModels.cs`; `tests/V32Engine/V32AgentCatalogueLoaderTests.cs`, `ServedModelsTests.cs`, with a test copy of the folder that holds two versions of one entry
- Modify: `docs/CONFIGURATION.md` (the setting); `src/Consultologist.Api/V32/V32StartChecks.cs` (the record `StartRefusal`, added and not yet used by the starter)

**Interfaces:**
- Produces: `V32AgentCatalogueLoader.Load(string folder) : AgentCatalogue` (throws on any fault of D8); `ServedModels.VersionOf(string modelEntryName) : ServedVersion` (`Absent`, `Malformed`, or a whole number), read from `Models__<entry name>__Version`; `public sealed record StartRefusal(string Sentence)`, in `V32StartChecks.cs`; `ServedModels.Check(RunPlan plan, AgentCatalogue catalogue) : IReadOnlyList<StartRefusal>`, one refusal for each model of the plan's `requires.models` (read from `plan.Document`) whose setting is absent, malformed or another version than the one pinned, in the order of the names, and none for a plan with no `requires.models`. The catalogue gives the pinned model entry, which the sentence names: by its `title`, in D9's ruled wording (R1071), where the setting names another version. `Check` needs no job. Plans 15 and 16 consume `StartRefusal` for `ServedServices.Check` and `ServedDetectors.Check`, and plan 40's `V32StartChecks.OnResolve` calls all three.

- [ ] **Step 1:** Tests: `Load_AttestsEveryListedVersion_AgainstItsOwnFile`; `ADefinitionWhoseHashDiffers_Throws`; `AMissingDefinitionFile_Throws`; `AnEntryWhoseVersionIsNotTheFilesVersion_Throws`; `ADefinitionWhoseNameIsNotTheDeployedName_Throws`; `Load_CallsNoNetwork` (the loader takes no client); `ServedModels_ReadsOneSettingForEachEntry`, `…IsAbsent_WhenTheSettingIsNotSet`, `…IsMalformed_ForAValueThatIsNotAWholeNumber`; `Check_GivesOneRefusal_ForEachRequiredModel_AbsentMalformedOrAnotherVersion`, three rows; `Check_GivesNone_WhenEverySettingIsThePinnedVersion`, and `…ForAPlanWithNoRequiresModels`; `Check_NamesTheModelEntry_AndNeverTheSettingsValue`; `Check_ForAnotherVersion_SaysTheRuledSentence_WithThePackageItsVersionAndTheModelsTitle` (D9; R1071). Run: fail.
- [ ] **Step 2:** Implement. The registration in `ApiServices.cs` is not changed: the V32 job path still reads `bindings`. Full suite. Commit and push.

### Task 4: Step 39, written and not yet wired

**Files:**
- Create: `src/Consultologist.PackageFormat/Migration32/UsingStep.cs` (39); `tests/V32Renames/RewriterTests.Using.cs`

- [ ] **Step 1:** Tests: `Step39_WritesUsing_OnEveryAgentNode`, one row for each name with each format spelling that leads to it (`markdown_block`, `markdown_inline`, and `{ "$ref": "markdown", "x-layout": … }` among them); `Step39_APackagesOwnFormat_IsCustomJson`, and `…AFunctionsOwnFormat…`; `Step39_AFormatWithNo31Binding_WritesNoUsing_AndAHandEditNotice`; `Step39_WritesNoUsing_OnAnyOtherKind`; `Step39_ReportsOneLine_WithItsCount` (R436's form); `Step39_OnTheFixtures_Gives75_22_14_9_0`. Run: fail.
- [ ] **Step 2:** Implement. The step holds its map as data and reads no 32 catalogue (part 09 § 4.5). Full suite. Commit and push.

### Task 5: The catalogue switch

One task, by D15. The order of its steps keeps `dotnet build` passing after each; the suite is green at its end.

**Files:**
- Modify, reader and publish: `V32/SourceMembers.cs`, `SourceParser.Nodes.cs`, `SourceShapes.cs`, `SourceTypes.cs` (31 lines 17, 107), `SourceTypes.Nodes.cs` (31 lines 31, 119-158: the binding check becomes the `using` check; S02-012 and A07-014 change or go; the strict limits stay), `TypeRegistry.cs` (31 line 16), `PublishedTypeRegistry.cs` (the library's, at `V32/`, not under `Publish/`; 31 line 30) and `src/Consultologist.Api/V32/PublishedTypeRegistry.cs`, `FormatSentences.cs` (31 line 177), `RequiresCheck.cs` (31 lines 28, 168: `EngineCapabilities.Models`, a last member of the record: the model versions the bundled catalogue holds, name to set of versions, as `Agents` is; a `requires.models` entry the catalogue lacks is refused as a missing agent is. What the host serves is never read here: that is `ServedModels`, at a job's start only, D9), `EngineToolchain.cs`, `ResolveCompiler.cs` (no `bindings`), `ResolveCompiler.Entries.cs` (`using` on an agent entry), `ResolveCompiler.Requires.cs` (`agents` from `using` and `current`; `models`), `CompiledFormats.cs` (the whole `BindingsOf`, 31 lines 271-312, and the record member at line 25, go), `ResolveSentences.cs`, `Publish/PackagePublish.cs` (the toolchain hands publish an `AgentCatalogue`; R495's note where the caller gives the served versions as `IReadOnlyDictionary<string, int>?`, model entry name to version: the Api fills it from `ServedModels`, leaving out a model whose setting is absent or malformed, and the offline harness and the publish script give `null`. The format library has no reference to the Api, so publish never takes `ServedModels` itself); `scripts/check-workflow-package-v32.cs`
- Delete: `V32/AgentBindings.cs`; `tests/V32Types/AgentBindingsTests.cs`; `agents/v32/bindings.json`; `v32/schemas/bindings.schema.json` and `conformance/schemas/bindings/` (in the submodules, then the pins)
- Modify, run: `V32/Templates/AgentTurn.cs` (`Via` goes; `Prepare` takes the entry, D10), `V32/Run/PlanRunner.cs` (`AgentOf`; the row's `agent` and `model`), `V32/Run/RecordRows.cs` (31 lines 25-36: the row's member list), `V32/Run/RunPlan.cs`, `V32/Run/IRunHost.cs` (`AgentOutcome` gains an optional `ReportedModel`, last; it is the V32 copy's record, and 31's, in the frozen `V31/Run/IRunHost.cs`, is not touched), `Harness/OfflineHost.cs`, `Harness/OfflineStubs.cs`
- Modify, shared, by addition: `src/Consultologist.Api/Agents/AgentSectionGenerator.cs` (the reply's model string, returned at 300-314, is no longer dropped at 132-151), `Agents/AgentAttempt.cs` (line 17: an optional `ReportedModel`)
- Modify, shared, by addition: `src/Consultologist.Api/Consultologist.Api.csproj` (lines 65 to 79 list what is bundled by explicit globs, and the scaffold's four v32 links hold none for `agents\v32\definitions\*.yaml`: one link is added, beside them)
- Modify, Api: `src/Consultologist.Api/V32/V32AgentsCatalogue.cs` (serves entries from `V32AgentCatalogueLoader`), `ApiServices.cs` (the registration swapped, still only when 32 is admitted), `RunAgentNodeV32Activity.cs` (name from the entry, version from `requires`, `deployedName` to the service, the reported model back), `V32JobStarter.cs` and `V32StartChecks.cs` (the starter calls `ServedModels.Check` of Task 3 and refuses the job with its sentences, D9), `EngineCapabilitiesFactory.cs` (agents by catalogue name; `Models` from the bundled catalogue)
- Modify: `WorkflowPackageMigration31To32.cs` (step 39 in its place by number), `tests/V32Scaffold/Raised.cs`; the pins; `tests/V32ContractsTests.cs` (`bindings` leaves its schema list; `models` joins); every `tests/V32*` folder whose packages hold an agent node, their goldens and the 22 snapshots
- Create: `tests/V32Source/UsingTests.cs`, `tests/V32Engine/ModelPinTests.cs`, `tests/V32Run/PackageFormatRouteTests.cs`, `tests/V32Run/AgentRowTests.cs`

**Interfaces:**
- Consumes: Tasks 1 to 4.
- Produces: an agent entry of `resolve.json` with `using`; `requires.agents`, `requires.models`; the row's `agent { name, version }` and `model { name, version, identity, reported }`; `EngineCapabilities.Models : IReadOnlyDictionary<string, IReadOnlySet<int>>`; `AgentOutcome.ReportedModel : string?` and `AgentAttempt.ReportedModel : string?`, each `null` by default.

- [ ] **Step 1:** Write the failing tests.
  - Publish: the three of *Review Focus* 1; `AnAgentNode_WithoutUsing_IsRefused`; `Using_OnARenderedComputedOrCallNode_IsRefused`; `Using_NamingNoEntry_IsRefused`; `Using_ThatIsNotAName_IsRefused` (`"text_writer@48"`, `{ "name": … }`); `Requires_ListsEachAgentOnce_AtItsCurrentVersion`; `Requires_ListsEachModel_ItsAgentsName`; `Requires_Models_IsEmpty_ForAPackageWithNoAgentNode`; `Resolve_HasNoBindings_AndNoVia`; `ANodesEntry_CarriesUsing`; `TheLock_KeepsItsShape`; `DocumentVersion_Stays2`; `Publish_OnAHostServingAnotherVersion_AddsANote_AndPublishes` (R495); `Publish_Offline_AddsNoNote`; `Publish_WhereTheSettingIsAbsentOrMalformed_AddsNoNote`; `ARequiredModelVersion_TheBundledCatalogueLacks_IsRefusedAtLoad_AsAMissingAgentIs`; `APackageWhoseModelTheHostServesAtAnotherVersion_StillLoads` (`RequiresCheck` does not read the setting).
  - Run and Api: *Review Focus* 2, 3 and 5; `TheAgentIsCalled_ByItsDeployedName_AndPinnedVersion`; `A31Job_SendsAndRecordsWhatItDidBefore`; `AgentRowTests.AnAgentRow_HasAgentNameAndVersion_AndNoBinding`, `…ItsModel_IsTheEntrysModel_WithIdentityDeclared`, `…Reported_IsTheLastCompletedAttemptsString`, `…Reported_IsNull_WhenNoAttemptCompleted`, `ARowOfAnotherKind_HasModelNull`.
  - Contracts: `NoV32CatalogueFile_IsNamedBindings`; `EveryStartingAgent_DeclaresWhatTheTableSays`, row by row, `strictRejects` among the members; `TheStandInModel_IsTheOneModelEntry_AtVersion1`; `EveryListedVersion_HasItsDefinitionFile`; `TheBuiltOutput_HoldsEveryDefinitionFile` (reads the Api's output folder and finds `agents/v32/definitions/<entry name>@<version>.yaml` for every listed version); `ADefinitionHash_IsSha256ColonAnd64HexDigits`; `ADefinitionFile_IsAByteCopyOf31s`, for each entry against `agents/<deployedName>.yaml`.
- [ ] **Step 2:** Move the pins and delete the V32 copy of the bindings reader. Change the reader and publish; build.
- [ ] **Step 3:** Change the run, the shared seam, the activity and the start checks; build. Swap the registration. Wire step 39; convert the test packages (R328); regenerate the 22 snapshots and the goldens with `GOLDEN_UPDATE_V32=1`, and read the diff: `using` in agent headers and entries, `requires`, no `bindings`, the row's `agent` and `model`, and `sourceHash`, `resolveHash`, `lockHash` and the record's hash.
- [ ] **Step 4:** Full suite, then `.github/scripts/run-e2e.sh`. `SentBytesTests` must pass unchanged; a difference is a **block**. Commit and push.

### Task 6: The contracts for one `markdown`, pushed and not pinned

**Files (submodules, on their `m40-build`):**
- `external/consultologist-package-format/v32/`: `formats/markdown.json` (new, with exactly the members of the step 36 table: no `description`, no `x-layout`); `formats/markdown_block.json` and `markdown_inline.json` (deleted); `formats/index.json` (the two entries leave, `markdown` joins); `keywords.json` (`x-layout`, with `descriptions.block`, which is `markdown_block.json`'s `description` byte for byte, and `descriptions.inline`, part 02 § 1.5's wording); `schemas/dialect.schema.json`; `profile.json`; the nine schemas that name a Markdown format or `x-markdown`; the two built-in renderers; the ten sentences that name either format; `scriban-dialect.md`; conformance (1,220 conformance files hold one of the names at 31, by search; they are regenerated by the export of Task 9, not edited by hand); `scripts/check-v32.py`; `package-format-v32.md`.
- `external/consultologist-agents/agents/v32/agents.json`: `text_writer`'s `formats` in the narrowed form (the table above); `scripts/check-v32.py`.

- [ ] **Step 1:** Edit; list in the pull request each schema, sentence and renderer changed. `check-v32.py` of the package-format repository gains two checks: `markdown.json` holds no `description`; `keywords.json`'s `x-layout` has a description for `block` and for `inline`, and `block`'s equals 31's `markdown_block.json` description byte for byte. The agents repository's `check-v32.py` refuses a bare `markdown` in a `formats` item of a `current` version, and not in one of an older version (D8, R1022), shown by a fixture file for each. Run each check script. Commit and push. Move no pin; run the suite to show it is unchanged.

### Task 7: The layout reader and step 36, written and not yet wired

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/MarkdownLayout.cs` (D12); `src/Consultologist.PackageFormat/Migration32/MarkdownStep.cs` (36); `tests/V32Types/MarkdownLayoutTests.cs`; `tests/V32Renames/RewriterTests.Markdown.cs`

**Interfaces:**
- Produces: `MarkdownLayout.Of(FormatReference reference) : Layout?` (`Block`, `Inline`, or `null` for a format that is not Markdown); `MarkdownLayout.Reference(Layout) : FormatReference`.

- [ ] **Step 1:** Tests: `Of_ReadsBlockAndInline`; `Of_ABareMarkdown_Throws` (publish's refusal is Task 8's); `Of_AnotherFormat_IsNull`; `Step36_RewritesABareName`, one row for each kind of the count table; `Step36_RewritesAccepts_AndExtractFormat`; `Step36_RewritesARef_AtAnyDepth_OfAnInlineSchemaAndAFormatFile`; `Step36_RewritesXMarkdown_InAFormatFile`; `Step36_LeavesEveryOtherFormat`; `Step36_ReportsOneLine_WithItsCount`; `Step36_OnTheFixtures_Rewrites346`, which feeds each of the 25 fixtures as it stands at 31, hand edits laid over, to this step alone and sums the report lines to 346, by the kinds of the count table; `Step36_InThePipeline_AlsoRewritesExtractFormat_AndTheHeadingNodes` (the 40 of step 33a, and step 29a's nodes). Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 8: The `markdown` switch

One task, by D15.

**Files:**
- Modify: the pins; `V32/FormatTypes.cs` (31 lines 271-279), `FormatDialect.cs` (line 56), `FormatValues.cs` (line 23), all through `MarkdownLayout`; `V32/Run/PlanFormats.cs` (31 lines 252-253, 273), `src/Consultologist.Api/V32/DeliveryChannels.cs` (31 line 246), `V32/Run/PlanRunner.Deliverables.cs` (31 lines 145-149: the row's `format` is the reference), by D12; every other file of the two V32 trees that names `markdown_block`, `markdown_inline` or `x-markdown`, found by search (44 files at 31: 43 in the format library, 12 of them under `V31/Migration/`, which the scaffold did not copy, and `DeliveryChannels.cs`) and listed in the pull request with what each did with the name; publish's rules (a bare `markdown` refused; `x-markdown` refused; the three places a layout is ruled, unchanged); the Web, for 32 only: `src/Consultologist.Web/Shared/Create31/RunView31.razor` (line 66) and `Services/Workflow/V31/InputShape.cs` (line 112), which test the format's name. `Create31/MarkdownInput.razor` holds the name in a comment only and is not changed. `A31MarkdownInput_IsDrawnAsBefore` and `A31Note_IsDrawnAsMarkdown` pin 31
- Modify: `WorkflowPackageMigration31To32.cs` (step 36 before step 39); `tests/V32Scaffold/Raised.cs`; `tests/V32ContractsTests.cs`; every `tests/V32*` folder, their goldens and the 22 snapshots
- Create: `tests/V32Types/OneMarkdownTests.cs`, `tests/V32Run/MarkdownHashTests.cs`

- [ ] **Step 1:** Write the failing tests.
  - `OneMarkdownTests`: `ABareMarkdown_IsRefused`, one row for each place a format is written: a `format` member, a renderer's `accepts`, `extract.format`, a `$ref` nested in a format file, and an item of the catalogue's `formats` on a `current` version (the last by the catalogue's check, D8); `AnOlderVersionsFormatsItem_IsNotHeldToTheKeywordCheck` (R1022: a test copy of the catalogue with two versions of one entry, the older listing a bare `markdown`, loads, and the same item on the `current` version does not); `XLayout_OnAnotherFormat_IsRefused`; `XMarkdown_IsRefused_At32`; `MarkdownBlock_AndMarkdownInline_AreUnknownNames`; `InlineIsRefused_OnADeliverable_AndAnInput`; `ExtractFormat_StatesBlock`; `TextWriter_ServesBothLayouts`; `TheBlockDescription_IsThe31Bytes`; `TheInlineDescription_IsPart02s`; `MarkdownJson_HasNoDescription`; `MarkdownJson_KeepsContentMediaType`; `TheFullForm_HoldsTheLayoutsDescription_InTheTargetsPlace_ThenTheSites`; `ADeliverableRowsFormat_IsTheReference`; `AnInlineValue_IsStillTreatedAsInline` (`PlanFormats`); `ANote_IsStillDeliveredAsMarkdown_NotFencedJson` (`DeliveryChannels`).
  - Web, render tests: `ANote_IsStillDrawnAsMarkdown_At32` (`RunView31`, on a row whose `format` is the reference) and `A31Note_IsDrawnAsMarkdown`; `AMarkdownInput_IsDrawn_At32` (`InputShape`).
  - `MarkdownHashTests`, over the 22 fixtures against the goldens of Task 5: `SourceResolveAndLockHashes_Move`; `FormatHashAndTypeHash_Move_OnEveryMarkdownSite_AndNowhereElse`; `SentFormatHash_DoesNotMove_OnABlockSite`; `FormatHash_CoversTheLayoutsDescription` (a changed `descriptions.block` in a test copy of `keywords.json` moves `formatHash` and `sentFormatHash`); `NoPromptOutputOrDeliverableHash_Moves`.
  - *Review Focus* 5's second test.
- [ ] **Step 2:** Move the pins. Change the readers and publish; build. Wire step 36; convert the test packages (R328); regenerate the snapshots and goldens, and read the diff: the format's spelling, the three package hashes, `formatHash` and `typeHash` on Markdown sites.
- [ ] **Step 3:** Full suite, then `.github/scripts/run-e2e.sh`. `SentBytesTests` must pass unchanged. Commit and push.

### Task 9: The Web, the documents and the pull request

**Files:**
- Modify: `tests/Consultologist.Web.E2E.Tests/Fixtures32.cs`, `History32E2ETests.cs`, `Create32E2ETests.cs`; `tests/Consultologist.Web.Tests/`; `docs/customizable-workflow/engine-v32.md`, `package-format-v32/index.md`; `external/consultologist-agents/agents/v32/README.md`

- [ ] **Step 1:** Add to `Fixtures32` a job whose record has an agent row in the new shape. Browser test `AnAgentRow_ShowsItsAgentAndVersion`, with a render test: the one reader of a row's `binding` (`Shared/History31/NodeRow31.razor:63-66`) is conditional, so the row shows the agent and version alone. `ANote_IsDrawnAsMarkdown`, in the browser, on a 32 job whose deliverable row holds the reference. Expected: pass with no change to the Web beyond Task 8's; a failure that needs one is a **block**.
- [ ] **Step 2:** Write the documents: the two files and every member; `using` and what publish checks; that a catalogue release reaches a package only when it is published again; the model setting, the publish note and the refusal at a job's start; that at a model swap every package in use is published again (P25); one `markdown` and `x-layout`.
- [ ] **Step 3:** Export conformance and re-pin. Full build and suite; `.github/scripts/run-e2e.sh`; each check script. Open the pull request with the runbook's body. Under *Decisions made during build*: every sentence's and title's wording, each test package converted by hand, the count of nodes step 39 and references step 36 changed in each fixture, and the list of files that named a Markdown format.

---

## Not in this plan

- **The second pull request of area 07, which is area `07b` (R1012):** steps 35, 35a and 35b, a format always named (`plan-14-formats-always-named.md`; R493).
- **Area 08:** `detect` and `retrieve`, `detectors.json` and `services.json` (R483), `requires.detectors`, `requires.services`, the address and key settings (R230), the edition (R224, R226), `jobCalls` (R409).
- **Area 09:** `quoted` in the entries (R480), the `evidence` format, `x-evidence` and step 37, `expect.reads` and step 41 (R481).
- **Area 10:** the four concept nodes replaced, `concept_extraction` dropped, step 25 (R317), `text_writer` without its tool, the catalogue refusing a definition with tools (R249).
- **Area 11:** the formatter and step 46 (R481; P42).
- **Area 14:** `prompt.format` (R482); the dialect's version (R432).
- **Area 15:** the rest of the record's names and values (R173 to R180), beyond the two members R484 brings here.
- **The choice of open-weight models** (Milestone 43, R88), and checking a model by its behaviour (#1613).
- **The Editor's display of an entry** (Milestone 41).

## Verification (end to end)

1. The build, the suite and the browser suite are green on the pushed head; `V31FrozenTests` passes with its hash unchanged.
2. `UsingTests`, `ModelPinTests`, `PackageFormatRouteTests`, `AgentRowTests`, `CatalogueTests`, `OneMarkdownTests`, `MarkdownHashTests` and `SentBytesTests` pass.
3. `scripts/migrate-workflow-package.cs --to 32 <a 31 fixture>` writes `using` on every agent node and no `markdown_block`; `check-workflow-package-v32.cs` on the result exits 0; a search of the published `resolve.json` finds no `bindings`, no `via` and no `markdown_block`.
4. The owner's, on dev: one raised fixture is published and run; its record names `text_writer` at 48 and `standin_model` at 1, with what the service reported; with `Models__standin_model__Version` moved to another number the next job is refused with the sentence, and no node runs.

## Not verified while planning (the builder reports, and stops where noted)

- What the model service's reply names as its model: a model's name or a deployment's (R485). The row records what it gives.
- Whether the deployed definitions' versions are still 48 and 1, and their bytes: Task 1 copies them, and a version that differs is a **block**.
- The exact list of the nine schemas, ten sentences and 44 code files that name a Markdown format: counted by search by the two reviewers and again in the fifth read (nine schemas, ten sentence lines, 1,220 conformance files, 43 library files of which 12 are under `V31/Migration/`, and `DeliveryChannels.cs`), listed by the builder.
- Whether area 03's narrowing, built for `properties.media_type.enum`, takes a keyword at the reference's top level (`x-layout`) with no change. If it needs one, Task 7 makes it and says so.
- Whether areas 01 to 06 added a member to both retired format files. At 31 each holds `$schema`, `$id`, `type`, `contentMediaType`, `x-markdown` and `description`, and nothing else (read in the fifth read: `v31/formats/markdown_block.json`, `markdown_inline.json`); `contentMediaType` is in the step 36 table.
- How the V32 `RunPlan` gives `requires.models` to `ServedModels.Check` in Task 3, before the catalogue switch: 31's `RunPlan` holds the whole `resolve.json` as `Document`, and the tests build a plan from a `resolve.json` that states the member.
- What `V32/Run/PlanFormats.cs` and `DeliveryChannels.cs` are after areas 01 to 06; the lines cited are 31's.
- This pull request holds two switches and nine tasks. It is the largest of slice 2 so far; R492 rules it one.
- `producers.md` rounds 1 to 9, `formats.md`, `names.md` and `package-questions.md` were read through the design's citations, not in full.
- That areas 00 to 06 and the three closing plans of slice 1 are built as planned; no V32 code exists.
- That the V32 `RunPlan` keeps 31's `Package` and `Version` members (read at 31, `V31/Run/RunPlan.cs`), from which `ServedModels.Check` fills D9's ruled sentence (R1071). If it does not, the builder says in the pull request where the two are read.

## Revisions (2026-12-25, after the independent review)

| What | Change |
|---|---|
| The open points N1 to N14 | ruled: R479 to R492, with R493 correcting which step is which |
| Step 36 | in this plan, with tasks from the reviewer's inventory: 346 references, not "about 155" |
| Steps 35, 35a, 35b | the second pull request (R493) |
| The task order | two switches; the catalogue first, since 31's bindings match by the old format names |
| The startup loader | a new class on test copies until the switch (finding 3) |
| Older versions of an agent | a definition file for each version (R494) |
| The row | `binding` gone, `model` added, with the shared files that carry the reply's model string (R484, R485; finding 5) |
| R486's rule | written down, as one function, with a test over all 120 agent nodes |
| Files | `SourceTypes.Nodes.cs` and ten more added; the whole `BindingsOf`; the bindings tests deleted (finding 7) |
| The catalogue's schemas | in the package-format repository; `models.schema.json` added (finding 8) |
| Model pinning | a malformed setting; the offline harness; the publish note (R495; finding 9) |
| The stand-in entry | version 1, a placeholder the check refuses (R496) |
| The catalogue's check | a retry number refused; one `version` across the two files (R490; finding 11) |
| Step 39 | its order, "a package's own" defined, a format with no binding (finding 12) |
| The values table | `strictRejects`; titles by the builder (finding 13) |
| Proof that nothing sent changes | a recorded file from before, compared after each switch (D13) |
| **The second check** (the new tasks only; R498 to R502) | |
| The count of 346 | pinned on the raw 31 fixtures, fed to the step alone; what step 36 also meets in the pipeline is stated and tested (finding 5) |
| `markdown.json` and the layout's description | the file's members given; the description sits in the reference's full form, so `formatHash` covers it and the sent copy holds (finding 6) |
| Readers that are not `x-markdown` readers | `PlanFormats`, `DeliveryChannels`, `RunView31`, `InputShape`; the deliverable row's `format` is the reference; a render test that a note is still drawn as Markdown (finding 7) |
| The definition files | bundled by a link in the Api's project file, with a test on the built output; named and hashed as R502 has it; a byte copy of 31's file, with its `name` checked (findings 9 and 10) |
| Smaller points | 44 code files, not "about 38"; `formats/index.json` and `scriban-dialect.md`; three places, not four; `ABareMarkdown_IsRefused` names its places (finding 12) |
| **The fifth read** (2027-01-02) | findings 1 to 7 of the report on plans 13 to 16, and the points the reports on plans 17 to 19 and 27 to 30 name: `AgentOutcome` is the V32 copy's, in `V32/Run/IRunHost.cs`, not shared code (1); publish takes the served versions as a map, not the Api's `ServedModels` (2); `EngineCapabilities.Models` is what the bundled catalogue holds, and the setting is read at a job's start only (3); `StartRefusal` and `ServedModels.Check`, which plans 15, 16 and 40 build on (4; D9, Task 3); `markdown.json` keeps `contentMediaType` (5); `RunView31.razor` is under `Shared/Create31/`, and the library's `PublishedTypeRegistry.cs` is not under `Publish/` (6); 12 files under `V31/Migration/` (7). The catalogue's keyword check runs on `current` versions only (R1022; D8, Tasks 6 and 8). The second pull request is area `07b` (R1012) |
| **The first sentences sitting, 2027-01-02 (R1101)** | R1071: the refusal of a job whose model the host serves at another version has its ruled wording as the draft, naming the model by its entry's `title` and ending "Run it again; if it is refused again, tell the operator." (D9, D14, Review Focus 2, Task 3 with one test, one *Not verified* line). The refusals for a setting that is absent or malformed stay the builder's: no ruling words them |
