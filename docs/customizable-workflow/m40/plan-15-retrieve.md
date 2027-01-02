# specVersion 32 `retrieve`, and what the two new node kinds share, Implementation Plan (Milestone 40, area 08, first pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held `retrieve` and `detect` in one plan. It was read by an independent reviewer; its nineteen findings are applied, and the owner's rulings R503 to R524 are in place of the draft's open points. The section *Revisions* at the end lists what changed.

## Context

Area 07 gave every agent node a `using` and built `agents.json` and `models.json` (`plan-13-catalogues-and-using.md`, `plan-14-formats-always-named.md`). Area 08 builds the two node kinds a model has no hand in. It is two pull requests, each with its own plan (`design-rulings.md`, R503):

| Order | Plan | Holds |
|---|---|---|
| 1 | this plan | everything the two kinds share, and `retrieve` |
| 2 | `plan-16-detect.md` | `detect`, built on this plan alone |

**This is the first of the two.** It keeps the area's id, `08`. The second is area `08b`, with its own branch, issue and owner commands (R1012).

- **`retrieve`:** the engine itself asks a service for stored data and records exactly what came back (`producers.md`, round 4; part 04 § 5). The first service is the SNOMED CT server, entry `snomed_search`.
- **Shared, built here so the goldens move once:** the generic catalogue reader for both new entry kinds; `requires.detectors` and `requires.services`; `detector` and `service` on every row; the job's calls limit renamed `jobCalls`; counting at publish and at the run; the failure kind `redirected`; the `on…` handling for the new kinds; the stubs of the offline harness; the publish checks that do not depend on the kind.

**No fixture gains a `retrieve` node in this area.** The four concept nodes that will use one (16 agent nodes in `general`, `test/general`, `example-two-documents` and `example-v12-constructs`, counted) are rewritten by hand in area 10 (`migration-round.md`, A14; R249). The rewriter gains no step here: no 31 package can hold the kind.

The build is run by factoryctl as area 08 of build `m40`, on branch `m40-area-08`, into `m40-build`. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a 32 package may hold a `retrieve` node; publish checks it against its `services.json` entry and fixes the entry's version and edition; the run makes each request itself, in the request's body only, to a configured `https` address under `.consultologist.ai`, follows no redirect, and records what was asked by hash, what answered by name, version and edition, and what came back; each request counts against the job's one limit, now named `jobCalls`; and a 31 package raised to 32 behaves as before.

**Architecture:** the pieces are written and tested first and not called, then one task switches them on (R331, R332). The catalogue reader of area 07 (`V32/Catalogue/`) gains detector and service entries; a file that is absent reads as an empty map until the switch. `ConceptCandidatesMap`, in the format library, turns the two replies into the catalogue format. `ServiceClient`, in the Api, makes one request for any `services.json` entry; `SnomedSearch` is the code for that one entry (R74). The run host gains one call for each request, beside `CallAgentAsync` (`V31/Run/IRunHost.cs:121`), and the orchestration one activity. The runner's path for a call node is written by kind, so `detect` slots in. The record keeps storage 13, changing in place (R362, R484). Tests call no service: every reply is a file in the repository.

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright. `System.Net.Http` (in the SDK; MIT) for a service. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/04-nodes-and-producers.md` §§ 2.5, 3.1, 3.3 to 3.5, 5, 6, 10, 11 and 12; `01-files-and-members.md` §§ 1.2, 7.7 and 17.3; `05-loops-functions-gates.md` § 2.1; `08-record-and-patient-data.md` §§ 5.2, 5.3, 7.3, 7.5, 8, 11 and 12.2; `producers.md`, rounds 4, 5, 6, 10 and 11 and the decisions of 2026-12-06; `design-rulings.md`, R4, R11, R39, R52, R74 to R76, R104, R114, R124 to R126, R130, R137 to R140, R154, R176 to R178, R196, R206, R221, R223, R224, R226, R227, R229 to R232, R235, R256, R321, R409, R483, R490, R336, R503, R504, R506, R511 to R515, R517 to R520, R976, R980 to R982, R1012, R1023; `lookup-replies/reply-members.md` and `other-agent-replies-2026-12-28.md`; `package-questions.md`, P24, P27 and P32.

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes; `tests/V31FrozenTests.cs` holds it. No file under `external/…/v31/` changes.
- **Shared code keeps 31's behaviour, with a test.** The job's header stores its limits as a plain dictionary whose keys come from each version's own `RunLimits.ToJson` (`Jobs/ConsultGenerationState.cs:379, 472, 2686`; `V31/Run/RunLimits.cs:78, 100`). The rename is therefore in V32's `RunLimits` alone, and no shared arm is added. `A31Header_StillSaysJobAgentCalls_ByteForByte` pins 31.
- **32 stays a preview**, admitted only through `WorkflowPackages__PreviewSpecVersions`.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.
- **Tests call no live service.** No test, script or build step sends a request to the SNOMED server or any other outside host. The one test that opens a socket talks to a listener it starts itself on the loopback address (D9). The session has no key and is given none.
- **Only read requests are ever made to a terminology host.** The engine sends the two `POST` routes the entry lists, which read (R124), and nothing else.
- **No secret, key or address of a deployment is in the repository.** The catalogue holds no address (`producers.md`, round 3). A service's key is the secret setting `Services__<entry name>__Key` (R230).
- **Fictional inputs only, and no SNOMED CT content in the repository** (R504, R154, R264). A fixture reply holds invented ids and terms in the real shape.
- **Nothing from a job goes in an address** (R104). An address is built from the configured address, the entry's path and the pinned edition, and from nothing else.
- **A search term, an argument's text, a key and a reply's body are in no log line, no telemetry, no exception message and no failure reason** (R130; part 08 § 8). A log line holds the entry's name, a status, an error code, a count and a duration. A `reason` names a member and a rule, never a value. An argument's text passes through Durable's history as an agent's prompt does at 31, and no further; the key is in no activity's input.
- **The engine follows no redirect** (R513).
- Commits are signed by the build user's key; nothing is merged, tagged, released or deployed by the session.

## What is built

### The `retrieve` node, and what `detect` will share

Both kinds have the shared members of part 01 § 6 and no body (R4). The right-hand column says which rows this plan builds for both kinds.

| Member | `retrieve` | Built here for both kinds | Ruling |
|---|---|---|---|
| `kind`, `producer` | `retrieve`, fixed `retrieved` | no: `detect` and `detected` are the second plan's | `producers.md`, round 4 |
| `using` | a name in `services.json`; required; holds no version | the check is by kind | `producers.md`, rounds 10 and 11 |
| `format` | a catalogue format, and the one the entry names; a package's own format is refused | yes | part 04 § 3.1 |
| `with` | object keyed by argument; each value a reference string or the literal `null`; exactly the entry's `inputs` | yes | R4, R74; `names.md`, G20 |
| an argument that can be `null` | refused at publish, unless the node's own `if` guards it | yes | R114 |
| `onEmpty` | `{ action, sentence }`, `action` `accept` or `fail`; always written. `accept` takes `sentence: false`; `fail` takes `true` or a string | yes | `names.md`, G19; R518 |
| `onFailure` | `action` `retry` or `fail`, `sentence` only `true`; always written | yes | `names.md`, G22, G23; R518 |
| `onInvalid` | refused with a sentence: an invalid reply always fails the node | yes | `producers.md`, round 4 |
| `expect.reproducible` | the per-leaf form: an object naming each leaf of the entry's format (`candidates`), each `true` by rule; publish refuses a bare boolean and any other value. The row's `leaves` is slice 3's | the reader of the per-leaf form, for the two new kinds only | R2; P27; R517 |
| `dependsOn.model` | `true` only where an argument's read carries it | the derivation is by kind | R11 |
| inside a function | refused at publish, with a sentence | yes | R256 |
| a prompt, parts, markers, `mediaTypes` | none | yes | `producers.md`, round 3 |

`onFailure` with `fail` and `onEmpty` with `fail` are accepted on these two kinds only. On an agent node the reader still accepts only what a 31 package could say (R321; plan-02, *Global Constraints*), and `AnAgentNode_StillRefusesOnFailureFail` holds that (R518).

### A service entry (R74, R104, R154, R223, R230; part 01 § 17.3)

`services.json` is `{ version, current, services }`, keyed by name then by version (R71).

| Member | Type | Null | The `snomed_search` entry, version 1 |
|---|---|---|---|
| `title` | string, never `""` | no | written by the builder, listed in the pull request (as R322) |
| `description` | array of lines | yes | `null` |
| `requests` | array, at least one, of `{ method, path, contentType, body }` | no | two, both `POST` (below) |
| `inputs` | object keyed by argument, each `{ title, description, format }` | no | one argument, `term`, format `string` |
| `format` | a format, written as a node writes it | no | `concept_candidates` |
| `edition` | string | yes | `2025-11-30`, the edition held (R227) |
| `logsQueries` | boolean, only `false` | no | `false` |
| `retry` | `{ error { attempts }, capacity { waitMinutes } }` | no | both `null`; a number is refused (R490, R514) |
| `keyHeader` | string | yes | `X-Snowstorm-Key` |

A service entry has no time limit of its own: the limit is the engine's (D8).

### The requests of `snomed_search` (R39, R104, R221, R223, R229)

| # | Method and path | Fixed `body` in the entry | Added by `SnomedSearch` | Reads from the reply |
|---|---|---|---|---|
| 1 | `POST /MAIN/{edition}/concepts/search` | `{ "activeFilter": true, "limit": 5, "language": ["en"] }` | `termFilter`: the node's `term` argument (part 04 § 5.3) | the ids of the concepts found, in order: `items[].conceptId` |
| 2 | `POST /browser/MAIN/{edition}/concepts/bulk-load` | `{}` | the ids of request 1, under the member `conceptIds` (confirmed 2026-12-28, `lookup-replies/reply-members.md`) | every description of those concepts. The reply is a **list** of concepts, with no object around it |

`contentType` is `application/json` on both. The argument's name in the entry is `term`; the member the service takes is `termFilter`. The mapping is `SnomedSearch`'s code, for this one entry (R74). The catalogue's own check still refuses a key of a request's fixed `body` that is a key of `inputs` (R231).

### `concept_candidates`, from the two replies (R235, R519)

`{ candidates: [{ id, term, full_name, type, synonyms, is_active }] }`, in the order of the first reply's ids.

| In the value | From | Null | Rule |
|---|---|---|---|
| `id` | reply 2, the concept's `conceptId` | no | a plain string, copied |
| `term` | reply 2, `pt.term` | no | copied |
| `full_name` | reply 2, `fsn.term` | no | copied |
| `type` | `full_name` | no | the text inside the last pair of round brackets of `full_name`, as stated engine code: `Chest pain (finding)` gives `finding` (R519). A full name with no closing bracket at its end is an invalid reply |
| `synonyms` | reply 2, the concept's `descriptions[]` | no; may be `[]` | the `term` of each description whose `active` is `true`, whose `type` is `SYNONYM` and whose `lang` is `en`, in the reply's order, without the one equal to `term` (R981). A `TEXT_DEFINITION` and a French description are never synonyms |
| `is_active` | reply 2, the concept's `active` | no | copied |

- **The member names of the two replies are confirmed** (R504; 2026-12-28). The list is the file `docs/customizable-workflow/m40/lookup-replies/reply-members.md`, written in planning from the other agent's reply, with names and types only. Task 1 copies it, and `ReplyMembersTests.TheMemberList_IsConfirmed` passes on it; the test still fails on a file that holds `MEMBERS-NOT-CONFIRMED`.
- **The words of a description are given** (the other agent, 2026-12-28; `lookup-replies/reply-members.md`, "The words of a description"): `type` is `FSN`, `SYNONYM` or `TEXT_DEFINITION`; `lang` is `en` or `fr`. **The edition holds two languages,** so the map keeps English synonyms only (R981). `ReplyMembersTests.TheSynonymWord_IsGiven` passes when that section holds `SYNONYM`; it no longer blocks.
- **The preferred term must be English** (R982): `pt.term` is the `term` of an active `SYNONYM` description of the concept whose `lang` is `en`. A reply where it is not is an invalid reply; the `invalid.reason` names `pt.term` and the rule, never the term. Test: `APreferredTermThatIsNoEnglishSynonym_IsAnInvalidReply`, on `search-french-preferred-term.json` and `bulk-load-french-preferred-term.json`.
- **The order of reply 2 is not the order asked for** (measured by the other agent: fifty ids came back in another order). The map never relied on it: the candidates are written in the order of reply 1's ids, each found in reply 2 by its `conceptId`.
- **A reply 2 that is an empty list** (the server's answer to a malformed id, with status 200) omits every id sent, so by the next rule it is an invalid reply for `snomed_search`.
- **An id of reply 1 that reply 2 omits is an invalid reply.** The `invalid.reason` names the member and the rule, never the id.
- **One concept the map refuses makes the whole reply invalid** (R1023). Where any one concept of reply 2 breaks R519's rule (no closing bracket) or R982's (the preferred term), `Map` answers `Invalid` for the reply; it never gives a value with that concept left out. A `retrieve` node has no `onInvalid`, so the node fails. This holds for every entry that uses the map, `plan-19`'s lookup by ids among them. Test: `OneRefusedConceptAmongThree_MakesTheWholeReplyInvalid` (Task 3).
- **A search that finds nothing gives `{ "candidates": [] }`** and makes no second request. It is empty for `onEmpty` (D7).
- `id` and `is_active` are copied and never worked out (part 04 § 6). `type` is the one member worked out, by R519's stated rule.

### From publish to the record

| Step | What happens | Ruling |
|---|---|---|
| publish | resolves `using` in `services.json`; writes `requires.services` `{ name: version }` and `retrieve` in `requires.kinds`. `requires.detectors` is written too, as `{}` | `producers.md`, decided 2026-12-06; R277 |
| a job's start | refused, naming what is missing and never a setting's value, where the host has: no `Services__<name>__Address`; an address that fails D10's check; no `Services__<name>__Key` while `keyHeader` is not `null`; no `Services__<name>__Edition`, or one that is not the pinned entry's `edition` | R224, R226, R230, R512 |
| a request | one host call for each entry of `requests`, in order. The runner counts one call and checks the job's limit before each. The node takes one of the 16 places before its first request and keeps it until its last ends | R139, R511 |
| the reply | status 200 and the entry's `contentType`, within 30 seconds and 1 MiB, else a failure of the table below | R520; part 04 § 5.2 |
| the value | mapped by `ConceptCandidatesMap`, then checked against the node's `format`; a failure is `invalid`, action `fail`, one attempt | part 04 § 5.4 |
| counted | two calls for `snomed_search`, one where the search is empty; one instance | R138 to R140 |
| the row | `kind`, `producer`, `service { name, version, edition }`, `detector: null`, `arguments [{ param, hash }]`, the value's hash, `retries`, `failure`, `invalid`. One row for the node, whatever its requests | R176, R177, R178 |
| kept | every hash, name, version and the edition, for life; the argument's text and the value, seven days | part 08 § 7.5 |

**The edition.** The entry pins it, the path carries it, and the row records it from the entry. A host whose `Services__<name>__Edition` is not the pinned one refuses the job at its start. A server that no longer serves the dated path answers 404, which is `not-found`, final. The engine never asks the server which edition it holds.

### Failures (part 04 §§ 5.4, 11.1)

`ModelFailure`'s one closed set gains `redirected` (`V31/Run/ModelFailure.cs:46-50`: `All` and `IsFinal`). There is no second failure type.

**The kinds are written here as the code has them at this plan's build.** 31's ten words are hyphenated (`ModelFailureKinds`: `server-error`, `not-found`, `too-long`, `cut-off`), and V32's copy and every row hold them so until `plan-30` respells the set in snake_case (R195). This plan adds the one word `redirected` and respells none. A builder who does not find `server_error` in the code must not add it: the word there is `server-error`.

| Kind | Cause on a `retrieve` | Tried again under `retry` |
|---|---|---|
| `capacity` | a 429 | yes, for the wait in force |
| `server-error` | a 5xx; a 200 of the wrong content type; a reply over the size cap; a reply that cannot be read as the service's | yes, up to the attempts in force |
| `timeout` | no reply in 30 seconds; a 408 | yes |
| `connection` | no connection | yes |
| `access` | 401 or 403 | no |
| `not-found` | 404 | no |
| `rejected` | any other 4xx | no |
| `redirected` | any 3xx, whatever host it names; the row keeps the status and never the address | no (R513) |

`filtered`, `cut-off` and `too-long` do not apply to a `retrieve`. A retry repeats the request that failed; the requests before it are not repeated. Each request is one call whatever its retries.

**The failure sentences** are drafts for slice 6's review, ruled 2027-01-02 (R1084, R1085), and the builder builds these words. Each is modelled on 31's sentence for an agent step, which 32 keeps for an agent step. `<Detector or service title>` is the placeholder's name in the ruling; on a `retrieve` it is filled with the service entry's `title`.

| Kind | The sentence | Modelled on | Ruling |
|---|---|---|---|
| `capacity` | "<Detector or service title> stayed busy for <n> minutes. Run the workflow again later." | S09-010 | R1084 |
| `timeout`, `server-error`, `connection` | "<Detector or service title> <timed out \| returned an error \| couldn't be reached> <n> times in a row. Run the workflow again later." The three choices are the three kinds, in that order: `timeout` says "timed out", `server-error` "returned an error", `connection` "couldn't be reached" | S09-011 | R1084 |
| `access` | "<Detector or service title> refused this engine's access. Tell the operator." | S09-020 | R1084 |
| `not-found` | "<Detector or service title> couldn't find something this workflow needs. Tell the operator." | S09-021 | R1084 |
| `rejected` | "<Detector or service title> rejected this step's request. Tell the operator." | S09-024 | R1084 |
| `redirected` | "<Detector or service title> answered this step's request with a redirect, which this engine does not follow. Tell the operator." | none: the kind is new | R1085 |

R1084's sixth sentence, for a text that is too long, is a detector's only (`plan-16-detect.md`): `too-long` does not apply to a `retrieve`.

**A node whose `onFailure` is `fail` fails on its first failure,** with nothing waited for and nothing tried again, so the two sentences above that speak of minutes and of times in a row take a short form there, drafts ruled 2027-01-02 (R1105): for `capacity`, "<Detector or service title> is busy. Run the workflow again later."; for `timeout`, `server-error` and `connection`, "<Detector or service title> <timed out | returned an error | couldn't be reached>. Run the workflow again later." The other kinds' sentences are the same on a first failure.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | `services.json` is built here and `detectors.json` in the second plan, both in `external/consultologist-agents/agents/v32/`, with their schemas in `external/consultologist-package-format/v32/schemas/`. The catalogue reader takes both files from this plan on. **A file that is absent reads as an empty map**, so the live loader of area 07 keeps starting on the pinned folder before each switch. | R483; plan-13 |
| D2 | `AgentCatalogue` of plan-13 gains `DetectorEntry`, `ServiceEntry` and their lookups, with every member of part 01 §§ 17.2 and 17.3: `Description`, `Retry`, `LogsQueries` and `MaxCharacters` among them. Its own checks refuse: `logsQueries` not `false`; a key of a request's `body` that is a key of `inputs` (R231); a `requests` entry whose method is not `POST`; an entry whose `format` is not a catalogue format; a retry number (R490, R514); a detector whose `inputs` is not the one argument `text`, whose `limits` is empty, or whose `model` is not in `models.json`; and a catalogue file whose `version` member is not the one `version` every catalogue file present carries: four files once `detectors.json` is there (as 31 checks at `AgentBindings.cs:48-51`). | R73, R74, R104, R231, R490, R514 |
| D3 | The job's calls limit is `jobCalls` at 32. V32's `RunLimits` renames its member and its header key. The Api's setting keeps its name, `ConsultGeneration__JobAgentCalls`, since 31 reads it too. The Web's list of limit keys gains `jobCalls` (`Shared/History31/Header31.razor:120`). | R52, R206, R409 |
| D4 | **Counting.** At the run, a call is counted when a request is about to be sent, in the orchestrator, where 31 counts an agent call (`V31/Run/PlanRunner.cs:523-531`). Publish's calls estimate and minutes estimate count one for each request of a `retrieve` and one for a `detect`. The at-once estimate counts a node of either kind as one, as it counts an agent (`V31/PublishNotes.cs:203, 237`). The three sentences S04-072, S04-080 and S09-015 say "calls", not "agent calls" (`V31/ResolveSentences.cs:211, 223`). **S09-015's draft is ruled 2027-01-02 (R1078):** "The job reached <limit> calls, the most this engine runs for one job." S04-072 and S04-080 are not a clinician's and no ruling words them: the builder rewords each as this decision says. S04-073, at line 215, left 32 in `plan-02` (its D12; R336): it is not reworded and its id is not used. A node of either kind is one instance. | R138, R139, R140, R511, R1078 |
| D5 | **One host call for each request.** The run host gains `RetrieveAsync(RetrieveCall) : RetrieveOutcome`. `RetrieveCall(RowKey, ServiceName, ServiceVersion, RequestIndex, Arguments, Carried)`: `Carried` is what the earlier replies gave (for `snomed_search`, the ids). `RetrieveOutcome` is `Reply(Carried, Value?)`, or `Failed(ModelFailure)`: `ModelFailure(string Kind, int? Status)` already holds the status; `Value` is set by the last request, or by an earlier one that ends the node (an empty search). One attempt of one request is one activity, as one attempt of an agent call is (`Api/V31/DurableRunHost.cs:22-26`). The activity is `run-retrieve-node-v32`, a deployed contract, added to `FunctionRegistrationTests`. The ids go in request 2 under `conceptIds` (confirmed 2026-12-28, `lookup-replies/reply-members.md`). The number of requests is the entry's code's to decide and is not fixed: area 10's lookup by ids sends one request for each cap's worth of ids (R574), so `RequestIndex` has no upper limit written in the host. | R139; the scaffold's D3; R504; R574 |
| D6 | `ServiceClient` is one class for every `services.json` entry: it builds the address, adds the key header, sends one request with redirects off, and checks the status, the content type, the time and the size. How an argument enters a body, and how one reply feeds the next request, is code for each entry, in `SnomedSearch` (R74). An entry the engine has no code for is refused at startup. | R74; part 04 § 5.2 |
| D7 | **An empty answer, for the two new kinds.** P32's rule is built here: an object is empty when every member is `null`, blank text or an empty list. So `{ "candidates": [] }` is empty. `onEmpty` `accept` keeps the value; `fail` fails the node with the author's sentence, or with the engine's draft sentence where `sentence` is `true` (D12), ruled 2027-01-02 (R1075): "A value this step needed came out empty. Check the inputs and run the workflow again." `onFailure` `fail` fails on the first failure; `retry` is 31's behaviour. At 31 an object is never empty (`V31/Run/PlanRunner.Agents.cs:247-253`), and an agent node is left so. | P32; R518; R1075 |
| D8 | Each request has 30 seconds (R520), an engine constant with no setting. The reply's size is capped at 1 MiB (1,048,576 bytes), read as a stream and stopped at the cap; a larger reply is `server-error`. **The number of the cap is the plan's.** | R520; plan |
| D9 | **No redirect.** The handler `ServiceClient` is registered with has `AllowAutoRedirect` off. The test runs the registered handler against a listener the test starts on the loopback address, which answers 302 to a second listener: the second must receive no request, no key header and no body. A stub transport cannot prove this, since it returns the 302 itself. | R513 |
| D10 | **The address.** `Services__<name>__Address` must parse as an absolute `https` address with no user part, whose host is `consultologist.ai` or ends in `.consultologist.ai`. Anything else refuses the job at its start, with a sentence that never shows the value. The request's address is the setting, a `/` where the setting does not end in one, and the entry's path without its leading `/`, with `{edition}` replaced: so a setting of `…/snowstorm/snomed-ct` keeps its path. | R512; `scratch-concepts/measure.py:8` |
| D11 | A row's `arguments[].hash` is 32's text hash of the argument's value as stored. The row's value hash is the hash of the value's canonical JSON. No leaf of the format is kept for life: it is a list of objects (R34). Every row of every kind gains `detector` and `service`, `null` where not used. The row's `limits` and `empty` are area 15's (R514). | R176 to R178; part 08 § 7.3 |
| D12 | New sentences are drafts until slice 6's review, each listed in the pull request: a node on a package's own format; an `onInvalid` on either kind; either kind inside a function; a `null` argument with no guard; a bare boolean in `expect.reproducible`; the start's five refusals (address missing, address not allowed, key, edition, no code for the entry); an empty value with `sentence: true`; one set of failure sentences naming the service by its entry's `title`. **Four of these have a draft ruled 2027-01-02, which the builder builds in place of words of its own.** (1) The edition refusal, where `Services__<name>__Edition` is set and is not the pinned entry's `edition` (R1071; the full sentence is in `clinician-sentences.md`, "Ruled at the first sitting"): "This workflow (<package>@<version>) was published for another edition of <service title> than this engine uses. Run it again; if it is refused again, tell the operator." `<service title>` is the pinned service entry's `title`; `<package>` and `<version>` are the plan's own. It shows no setting's value. Where the setting is absent the refusal is still the edition's, one of the five, and no ruling words it: those words stay the builder's, as the other four refusals' do. (2) An empty value with `sentence: true` (R1075): D7's sentence. (3) The failure sentences (R1084, R1085): the table under *Failures*. (4) S09-015 (R1078): D4. | part 04 §§ 3.1, 5.4, 10.5; K44; R1071, R1075, R1078, R1084, R1085 |
| D13 | **Stubs.** An in-package test stubs a `retrieve` node under its row key in `outputs`, with the value; with no stub the test fails with S07-008's sentence. The offline harness has no address, key or edition setting and checks none. | R196 |
| D14 | The Web draws a `retrieve` row with the node row it has, among the other leaf rows in run order (R515), and shows the service with its version and edition where it shows an agent's. `NodeRow31.razor:73` must not label a `retrieve` row as computed from model text unless its `dependsOn.model` says so. Nothing else is built for History (R25). | R25, R515 |
| D15 | The hand-written replies live in the planning folder `docs/customizable-workflow/m40/lookup-replies/`: one search reply and one bulk-load reply for each of three invented terms, an empty search, and a bulk-load that omits an id. Every id is invented: it is `999` followed by digits, with a last digit that fails SNOMED's check digit (Verhoeff); every term is invented text. **Written by the planning agent on 2026-12-28**, after the words of `type` came back (R980): `search-1`, `-2`, `-3` and `bulk-load-1`, `-2`, `-3` for three invented searches of one, two and three concepts; `search-empty`; `bulk-load-omits-an-id` (for `search-3`); and `search-` and `bulk-load-french-preferred-term` (R982). Between them they hold descriptions in both languages, a description that is not active, a `TEXT_DEFINITION`, acceptable synonyms, a concept that is not active, and bulk-load replies in an order other than the search's. A member whose words the other agent did not give, and that the engine never reads, holds the stand-in `STAND_IN`; every date is `20260101`. `FixtureRepliesTests.EveryId_IsInvented` holds the id rule. Plan-16 uses the same rule for its recordings. Task 1 copies them, byte for byte. | R504, R523 |
| D16 | The example package of this pull request is `tests/Fixtures/Packages32/lookup-only/`, with one `retrieve` node and no agent node. The second plan adds its own package, `findings-only/`, and one that holds both, `lookup-and-findings/`. | plan |

## Owner actions (not tasks)

1. **Before approval: R125's gate** (R506). **Passed 2026-12-28:** with the key both `POST` routes answered 200 on the dated path, and without it both answered 401 (`other-agent-replies-2026-12-28.md`). The member names and types are in `lookup-replies/reply-members.md`. The words of a description came back and the replies of D15 are written (2026-12-28; R980 to R982). Nothing is still owed before approval.
2. Approve the plan once it is on `main`: `sudo factoryctl add area m40 08`, then `sudo factoryctl add plan m40 08 <this file's path>`. The id `08` is this plan's alone: `plan-16-detect.md` is added as area `08b` (R1012), since `add plan` on `08` would replace this plan's pin.
3. After the merge, on dev: set `Services__snomed_search__Address`, `Services__snomed_search__Key` (a secret) and `Services__snomed_search__Edition` to `2025-11-30`; deploy; delete dev's 32 records; publish `lookup-only` and read one run.
4. **The live check,** on dev, by the owner or the other agent, never in CI: `scripts/check-services-v32.cs` sends one fictional term through both requests and compares the reply's member names with `reply-members.md`. A difference means the hand-written replies no longer have the real shape.
5. When the server moves from the held edition (R227, about 2027-01-24): a new version of `snomed_search` is released, the setting is moved, and the bulk publish door is run (R224). Not part of this plan.

## Review Focus

1. **A term or a key in a log, an exception or Durable's history** → `ServiceClientTests.NoLogLine_HoldsAMarkerWord_OnAnyPath` (Task 4); `RetrieveActivityTests.AFailure_CarriesNoMarkerWord_InItsExceptionOrItsOutput` and `TheKey_IsInNoActivityInput` (Task 6).
2. **Something from a job in an address** → `ServiceClientTests.TheAddress_IsBuiltFromTheSettingTheEntryAndTheEditionOnly`: two runs with different arguments send to byte-equal addresses (Task 4).
3. **A redirect followed** → `ServiceClientTests.ARedirect_IsNotFollowed_OnTheRegisteredHandler` (D9; Task 4).
4. **A call not counted, or counted twice** → `ARetrieve_CountsOneCallForEachRequestSent`, `AnEmptySearch_CountsOne`, `TheLimitReachedBetweenTheTwoRequests_FailsTheJob_AndSendsNoSecond` (Task 6).
5. **A 31 job's header changed** → `SharedHeaderTests.A31Header_StillSaysJobAgentCalls_ByteForByte` (Task 6).

---

### Task 1: Contracts and the hand-written replies, pushed and not pinned

**Files (submodules, on their `m40-build`):**
- `external/consultologist-agents/agents/v32/`: `services.json`, `formats/concept_candidates.json`, `formats/index.json`, `scripts/check-v32.py`
- `external/consultologist-package-format/v32/`: `schemas/services.schema.json`, `detectors.schema.json` (the shape only; the file itself is the second plan's), `node-retrieve.schema.json`, `resolve.schema.json` (`requires.kinds`, `requires.detectors`, `requires.services`, the entry of a call node), `test.schema.json` (a stub for a call node), `constants.json` (the kind `retrieve` in `kinds`, the producer `retrieved` in `producers`, and nothing else: the file has no list of failure kinds and no name of a run limit, at 31 or at 32, and this plan adds neither), `sentences.json` (D4's three reworded; D12), `scripts/check-v32.py`
- `external/consultologist-provenance/`: `provenance-record.md` (the row's `service` and `detector`; `jobCalls`; the failure kind `redirected`, beside the ten as the record spells them), `hash-definitions.md` (an argument's hash)
- Create: `tests/Fixtures/Catalogue32/lookup/` — the replies of D15 and `reply-members.md`, with `.gitattributes` (`* -text`); `tests/V32Scaffold/FixtureRepliesTests.cs`, `ReplyMembersTests.cs`

- [ ] **Step 1:** Write the files. Run each repository's check script. Push; do not move a pin.
- [ ] **Step 2:** Copy the replies and the member list in from the planning folder. Tests: `NoReply_HoldsAHostAKeyOrACarriageReturn`; `EveryId_IsInvented` (D15); `TheMemberList_IsConfirmed` — fails while the file holds `MEMBERS-NOT-CONFIRMED`, which is a **block** (the file is confirmed since 2026-12-28); `TheSynonymWord_IsGiven` — passes when the file's section "The words of a description" holds `SYNONYM` (R980); `EveryMemberTheMapReads_IsInTheList`. Full suite. Commit and push.

### Task 2: The catalogue's reader for both entry kinds, not called

**Files:**
- Modify: `src/Consultologist.PackageFormat/V32/Catalogue/` (`AgentCatalogue.cs`; new `DetectorEntry.cs`, `ServiceEntry.cs`)
- Create: `tests/V32Types/DetectorAndServiceEntriesTests.cs`

**Interfaces:**
- Produces: `ServiceEntry(Name, Version, Title, Description, Requests, Inputs, Format, Edition, LogsQueries, Retry, KeyHeader)`; `ServiceRequest(Method, Path, ContentType, Body)`; `DetectorEntry(Name, Version, Title, Description, Service, ApiVersion, Model, Inputs, Format, Limits, TimeoutSeconds, Retry, MaxCharacters)`; `AgentCatalogue.CurrentService(name)`, `ServiceAt(name, version)`, `CurrentDetector(name)`, `DetectorAt(name, version)`; `Parse` takes the two files, each optional.

- [ ] **Step 1:** Tests: one for each check of D2, the refusal naming the file and the member; `TheFirstServiceEntry_Parses_WithTheValuesOfThePlan`; `AnAbsentFile_IsAnEmptyMap`; `TheLiveLoader_StillStarts_OnAFolderWithTwoFiles` (the pinned folder of area 07). Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit.

### Task 3: The map, the empty rule and the per-leaf reader, not called

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/Retrieve/ConceptCandidatesMap.cs`; `V32/Run/EmptyValue.cs`; `V32/CallNodeExpect.cs`; `tests/V32Run/ConceptCandidatesMapTests.cs`, `EmptyValueTests.cs`, `tests/V32Types/CallNodeExpectTests.cs`

**Interfaces:**
- Produces: `ConceptCandidatesMap.Ids(JsonNode searchReply) : IReadOnlyList<string>`; `Map(IReadOnlyList<string> ids, JsonNode loadReply) : MapResult` (a value, or `Invalid(member, rule)`); `ConceptCandidatesMap.TypeOf(string fullName) : string?` (R519); `EmptyValue.IsEmpty(JsonNode? value) : bool` (P32); `CallNodeExpect.Read(JsonNode? reproducible, FormatReference format) : ExpectResult` (the per-leaf form, R517).

- [ ] **Step 1:** Tests, on the replies of Task 1: `Candidates_KeepTheSearchsOrder`; `EachMember_ComesFromItsSource`, one row for each row of the member table; `TypeOf_IsTheLastBracketedTag` (`Chest pain (finding)`; a name with brackets inside it; a name with none, which is invalid); `Synonyms_LeaveOutThePreferredTerm_AndInactiveOnes`; `AnIdTheSecondReplyOmits_IsInvalid_NamingTheMemberNotTheId`; `APreferredTermThatIsNoEnglishSynonym_IsAnInvalidReply` (R982); `OneRefusedConceptAmongThree_MakesTheWholeReplyInvalid` (R1023: on `search-3` and `bulk-load-3`, with the closing bracket taken off one concept's `fsn.term` in the test, and then with one concept's `pt.term` changed; each gives `Invalid` and no value); `AnEmptySearch_GivesAnEmptyList`; `TheMappedValue_FitsConceptCandidates`; `IsEmpty` on `{ "candidates": [] }`, on a value with one candidate, on `null`, on a boolean; `ABareBoolean_IsRefused`, `ALeafNotNamed_IsRefused`, `ARetrievesLeaf_MustBeTrue`. Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit.

### Task 4: The client and the start's checks, not called by a job

**Files:**
- Create: `src/Consultologist.Api/V32/Calls/ServiceClient.cs`, `SnomedSearch.cs`, `ServedServices.cs`, `ServiceAddress.cs`; `tests/V32Engine/ServiceClientTests.cs`, `SnomedSearchTests.cs`, `ServedServicesTests.cs`, `ServiceAddressTests.cs`
- Modify: `src/Consultologist.PackageFormat/V32/Run/ModelFailure.cs` (`redirected` in `All` and `IsFinal`); `src/Consultologist.Api/ApiServices.cs` (the named client's registration, redirects off; used by nothing yet)

**Interfaces:**
- Produces: `ServiceClient.SendAsync(ServiceEntry entry, int requestIndex, JsonObject body, CancellationToken ct) : CallResult` (`Reply(JsonNode)`, or `Failed(ModelFailure)`, whose `Status` is the failure's own); `SnomedSearch.BodyOf(ServiceEntry entry, int requestIndex, JsonObject arguments, JsonNode? carried) : JsonObject` and `SnomedSearch.After(int requestIndex, JsonNode reply, JsonNode? carried) : StepResult` (carry on with what is carried, or end with a value); `ServiceAddress.Check(string? setting) : AddressCheck` and `ServiceAddress.Of(string setting, string path, string? edition) : Uri` (D10); `ServedServices.Check(RunPlan plan) : IReadOnlyList<StartRefusal>`.
- Consumes: `StartRefusal`, the record `plan-13` defines with its own start check (its Task 3, in `Api/V32/V32StartChecks.cs`). This plan does not define it again. If the V32 code holds no `StartRefusal` at this plan's build, that is a **block**.

- [ ] **Step 1:** Tests. Against a stub transport: *Review Focus* 1 and 2; `TheKey_TravelsInTheEntrysHeader_AndNowhereElse`; `TheSearchBody_IsTheFixedMembersPlusTermFilter`; `TheLoadBody_CarriesTheIds_UnderTheListedMember`; `TheEdition_ReplacesItsPlaceInThePath`; one test for each row of the failures table; `AReplyOverTheCap_IsAServerError_AndIsNotReadPastIt`; `NoReplyIn30Seconds_IsATimeout`; `A200_OfAnotherContentType_IsAServerError`. Against the registered handler and two loopback listeners: *Review Focus* 3. `ServiceAddress`: `ASettingWithAPath_KeepsIt`; one row for each refused form (not `https`, a user part, another host, a host that only contains the name, not absolute). `ServedServices`: one test for each of the five refusals, and `ARefusal_NeverShowsASettingsValue`; the edition's test has two rows, a setting that differs, which asserts D12's ruled sentence with the package, its version and the service's `title` (R1071), and a setting that is absent. Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit.

### Task 5: Publish's rules for a call node, and the estimates, not wired

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/CallNodes.cs`, `V32/CallEstimates.cs`; `tests/V32Types/CallNodesTests.cs`, `CallEstimatesTests.cs`

**Interfaces:**
- Produces: `CallNodes.Check(SourceLeaf node, CallKind kind, AgentCatalogue catalogue, FormatSet formats, ResolvedScope scope) : IEnumerable<SourceRefusal>` (`ResolvedScope` and `SourceRefusal` are the V32 copies of 31's types of those names), where `CallKind` is `Retrieve` now and gains `Detect` in the second plan; `CallEstimates.CallsOf(PlanEntry entry, AgentCatalogue catalogue) : int` (the count of the entry's `requests`; 1 for a detector).

- [ ] **Step 1:** Tests, one for each row of the node table that refuses: no `using`; a `using` not in the kind's file; a format that is not the entry's; a package's own format; a `with` that lacks or adds an argument; an argument that can be `null` with no guard, and with one; an `onInvalid`; `onEmpty` with `retry`; `onEmpty` `accept` with a sentence; `onFailure` with a string; the three of Task 3's `expect` reader as publish refusals; the kind inside a function. `ARetrieve_OfTwoRequests_IsTwoCalls`. Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit.

### Task 6: The switch

**Files:**
- Modify, reader and publish: `V32/SourceParser.Nodes.cs` (`LeafKinds`, 31 line 11; the producer, 31 line 118), `SourceParser.Flow.cs` (31 line 121), `SourceShapes.cs`, `SourceTypes.Nodes.cs`, `SourceDerived.Flags.cs` and `SourceDerived.Graph.cs` (31 lines 228, 318: `StartsModel`, R11), `ResolveCompiler.Entries.cs`, `ResolveCompiler.Requires.cs` (`KindOrder`, 31 line 18; `detectors`, `services`), `RequiresCheck.cs`, `PublishNotes.cs` (31 lines 203, 237; D4), `ResolveSentences.cs` (31 lines 211, 223; not line 215's S04-073, D4), `Diagram/DiagramModel.Production.cs`, `Templates/SourceTemplates.cs` (31 line 188), `SourceTemplates.FolderRoutes.cs` (31 line 48), `SourceTemplates.RunSpots.cs` (31 line 113), `Publish/PackageTests.cs`
- Modify, the run: `V32/Run/PlanEntry.cs`, `RunPlan.cs` (31 lines 275-278, 549), `IRunHost.cs`, `PlanRunner.cs` (31 lines 350, 512, 523-531, 666, 891-898: dispatch by kind, the count and its sentence, the row), `PlanRunner.Calls.cs` (the path of a call node, written by `CallKind`; the file is not new: 31 has a `PlanRunner.Calls.cs`, so the copy has it too and this plan changes it), `RunLimits.cs` (D3), `RecordRows.cs` (D11); `Harness/OfflineHost.cs`, `OfflineStubs.cs` (D13)
- Modify, the Api: `V32/EngineCapabilitiesFactory.cs` (`Kinds`), `V32JobStarter.cs` and `V32StartChecks.cs` (`ServedServices.Check`), `DurableRunHost.cs`, `EngineLimitSettings.cs`, the catalogue's registration; create `V32/RunRetrieveNodeV32Activity.cs`; `Jobs/ConsultGenerationState.cs` (the activity name only, beside 31 lines 3165-3207); `ApiServices.cs`
- Modify, tests: `tests/V32Run/FakeRunHost.cs`, `ComposingRunHost.cs`, `tests/V32Engine/AgentTurnActivityTests.cs` (each implements the host's new call); `tests/FunctionRegistrationTests.cs`; `tests/V32ContractsTests.cs`; the three pins; every V32 golden that holds a header, a row or a `requires`
- Create: `tests/V32Run/CallNodesRunTests.cs`, `tests/V32Engine/RetrieveActivityTests.cs`, `tests/V32Scaffold/SharedHeaderTests.cs`; `tests/Fixtures/Packages32/lookup-only/` (D16)

- [ ] **Step 1:** Write the failing tests. *Review Focus* 1, 4 and 5; `ARetrieve_KeepsItsPlaceOfThe16_AcrossBothRequests` (R511); `EachIsOneInstance`; `TheJobsLimit_IsJobCalls_AndItsSentenceSaysCalls` (S09-015 in D4's ruled words, R1078); `PublishsEstimates_CountEachRequest_AndTheAtOnceEstimateCountsTheNode`; `TheRow_OfARetrieve_HoldsServiceEditionArgumentsAndTheValuesHash_AndDetectorNull`; `EveryRow_OfEveryKind_HasDetectorAndService`; `AnArgumentsText_IsNotOnTheRow`; `AnInvalidValue_FailsTheNode_WithOneAttempt`; `OnEmptyAccept_KeepsTheEmptyValue`; `OnEmptyFail_FailsWithItsSentence`, with the author's string and with `true` (D7's ruled sentence, R1075); `OnFailureFail_FailsOnTheFirstFailure`; `OnFailureRetry_RepeatsTheRequestThatFailed_AndNotTheOneBefore`; `ARedirect_IsFinal_AndTheRowKeepsTheStatusOnly`; `AnAgentNode_StillRefusesOnFailureFail` (R518); `ARetrieveInsideALoop_RunsOnceForEachItem`; `ATestWithNoStub_FailsWithS07008`; `Requires_ListsTheKindAndTheService_AndDetectorsEmpty`; `AJob_IsRefusedAtItsStart_ForEachOfTheFive`; `A31Package_RaisedTo32_HasNoNewKind_AndRunsAsBefore` over the 22 fixtures; the function name in `FunctionRegistrationTests`. One test for each row of the sentence table under *Failures*, asserting the ruled words with the service's `title` in the placeholder's place (R1084, R1085). Run: fail.
- [ ] **Step 2:** Move the pins. Wire the reader and publish; build. Wire the run, the host, the activity and the start's checks; build.
- [ ] **Step 3:** Regenerate goldens with `GOLDEN_UPDATE_V32=1` and read the diff: `jobCalls` in every header; `detector` and `service` `null` on every row; `requires.detectors` and `requires.services` as `{}`; the reworded sentences; the three package hashes. Any other change is a **block**. The 22 snapshots are regenerated only if a hash they pin moved, and the pull request says which.
- [ ] **Step 4:** Full suite. Commit and push.

### Task 7: The Web, the documents, the live check and the pull request

**Files:**
- Modify: `src/Consultologist.Web/Shared/History31/Header31.razor` (D3), `NodeRow31.razor` (lines 59, 73; D14), `Services/Provenance/V31/ModelFailure31.cs` (`redirected` is known for a 32 job, in a list of the Web's own: its `Kinds` is `ModelFailureKinds.All` of the frozen V31 namespace, which cannot gain a word), `Pages/Help.razor` (the failure kinds' entries, near lines 225 to 260: one more, for `redirected`; no line of the page names the limit, so nothing else changes there); `tests/Consultologist.Web.E2E.Tests/Fixtures32.cs`, `History32E2ETests.cs`; `tests/Consultologist.Web.Tests/`
- Not changed: `RunFacts31.razor`. Its line 180 is a switch on a row's kind that picks a hash member, and the file says nothing of calls; a `retrieve` row falls to the switch's last arm, as a `computed` row does.
- Create: `scripts/check-services-v32.cs` (*Owner actions* 4)
- Modify: `docs/customizable-workflow/engine-v32.md`, `package-format-v32/index.md`, `docs/CONFIGURATION.md` (the three settings, the key marked a secret)

- [ ] **Step 1:** Add to `Fixtures32` a job with a `retrieve` row, a `redirected` failure and a `jobCalls` header; any other failure kind in the fixture is spelled as the engine writes it at this build (`not-found`, not `not_found`). Browser tests `ARetrieveRow_ShowsItsServiceVersionAndEdition`, `ARedirectedFailure_HasItsWords`, `TheHeader_ShowsJobCalls`, with render tests of each; `ARetrieveRow_IsNotCalledModelText_UnlessItDependsOnAModel`; `A31Record_IsDrawnAsBefore`. Run: fail, then make the changes.
- [ ] **Step 2:** Write the documents: the kind, the file, each setting with whether it is a secret, what is sent to which host, the held edition (R227), and that no fixture uses the kind until area 10.
- [ ] **Step 3:** Full build and suite; `.github/scripts/run-e2e.sh`; each check script. Open the pull request with the runbook's body. Under *Decisions made during build*: every title and sentence written, the size cap, and each golden kind with its count.

---

## Not in this plan

- **The second pull request (`plan-16-detect.md`):** `detectors.json`, the detector's model entry, `span`, `health_findings`, its mapper and client, `DetectAsync`, and the failure kind 31 spells `too-long` on a detector.
- **Area 09:** `quoted`, `x-evidence`, the evidence list and its check, `expect.reads` and step 41 (R480, R481).
- **Slice 3:** per-leaf `expect.reproducible` on the other kinds, step 40, and the row's `leaves` (R169, R517).
- **Area 10:** the four concept nodes rewritten with these kinds, `concept_list`'s two renames (R317), the refusal of agents with tools (R249).
- **Area 11:** the list operations a rule needs over candidates, and the formatter (step 46; R481).
- **Area 15:** the row's `limits` and `empty` (R514); the record's other names, and the failure kinds respelled in snake_case (`plan-30`, R195).
- **Slice 6:** the two 31 agents with the tool deleted and the MCP app stopped (R250).
- **A later milestone:** either kind inside a function (R256).

## Verification (end to end)

1. The build, the suite and the browser suite are green on the pushed head; `V31FrozenTests` passes with its hash unchanged.
2. `scripts/check-workflow-package-v32.cs` on `lookup-only` exits 0; its offline run, with a stub, writes one `retrieve` row.
3. `ServiceClientTests`, `RetrieveActivityTests`, `ServiceAddressTests` and `CallNodesRunTests` pass; the redirect test ran against real sockets on the loopback address.
4. The owner's, on dev, after *Owner actions* 3 and 4: `lookup-only` is run on a fictional term; its record shows two calls, the edition `2025-11-30`, and no term outside the seven-day text.

## Not verified while planning (the builder reports, and stops where noted)

- ~~The real shape of the two SNOMED replies.~~ **Given 2026-12-28** by the other agent, names and types only (`lookup-replies/reply-members.md`). The words of `type` and `lang` were given in a second read (R980).
- ~~Which word marks a description as a synonym.~~ **`SYNONYM`** (the other agent, 2026-12-28). The language of the description that matches `pt.term` is asked again; R982 holds whatever the answer. ~~Whether the bulk-load reply keeps the order asked for.~~ **It does not** (measured by the other agent, 2026-12-28); the map does not rely on that order.
- **The reply's size against the 1 MiB cap (D8), measured by the other agent:** about 23,000 bytes for each concept in this form of the route, 1,140,058 bytes for fifty ids. `snomed_search` asks for 5 concepts, so its second reply is about 115,000 bytes, well inside the cap. The lookup by ids is `plan-19`'s, capped at 25 ids a request (R976).
- What the Web's node tree and diagram do with a kind they do not know (`Services/Provenance/V31/NodeTree31.cs`, `RunDiagram31.cs`); no throw was seen in the lines read. A throw is a **block**.
- Whether `SnapshotTest.cs` and the harness's expected-differences code switch on a node's kind; a switch found there is added to Task 6 and listed.
- Whether the 1 MiB ceiling on a row bears on a candidates value (part 08 § 15.3).
- How the V32 code looks after areas 00 to 07; the lines cited are 31's.
- Where `ServedServices.Check(RunPlan plan)` reads the pinned service entry's `title` for the edition's ruled sentence (R1071): it is the entry the check already reads the pinned `edition` from. The package and its version are `RunPlan.Package` and `RunPlan.Version` at 31.
- `producers.md` rounds 1, 2 and 7 to 9, `patient-data.md` and `model-trials.md` were searched for this plan, not read in full.

## Revisions (2026-12-26, after the independent review)

| What | Change |
|---|---|
| The open points N1, N2, N6, N9 to N13 | ruled: R503, R504, R511, R512, R506, R514, R513, R515 |
| The split | two plans; this one carries everything shared, so the goldens move once (R503) |
| How a `retrieve` is called and counted | one host call for each request, counted and checked before each; the place of the 16 kept across both (finding 2; R139, R511) |
| The redirect test | on the registered handler, against loopback listeners (finding 3; R513) |
| `concept_candidates` | a full member map; `type` by R519; member names waiting for the other agent's list, with a placeholder that stops the builder (finding 4) |
| `expect.reproducible` | the per-leaf form on the new kinds now (finding 1; R517) |
| `fail` on a failure or an empty answer | built for the two kinds only (finding 7; R518) |
| An empty object | P32's rule built for the two kinds (finding 8) |
| The header | no shared arm; the rename is V32's `RunLimits` (finding 9) |
| Sentences and the at-once estimate | three sentences reworded (S04-073 left 32 in plan-02, R336); the estimate counts the new kinds (finding 10) |
| Closed sets of node kinds | about twenty places added to Task 6, four Web files to Task 7 (finding 11) |
| A service's time and size | 30 seconds (R520); 1 MiB, the plan's (finding 12) |
| The address | the join keeps the setting's path; R512's check in exact words (finding 13) |
| Leak tests | on the activity too; the key in no activity input (finding 17) |
| Startup | an absent catalogue file is an empty map (finding 18) |
| One failure type | `ModelFailure` gains `redirected`; no `CallFailure` (finding 11) |
| Cross-plan, after the second read of plans 20 to 47 (2026-12-27) | `PlanRunner.Calls.cs` is not new: 31 has it, and this plan changes the copy. `CallNodeExpect.Read` later gains a `FormatSet` argument, in `plan-22-leaves.md` (its D2 and Task 2), since `FormatLeaves.Of` needs one |

## Revisions (2026-12-28, after the other agent's replies)

| Source | Change |
|---|---|
| The reply to `message-terminology-reply-shape.md` | The member names are confirmed and written in: `items[].conceptId`, the body member `conceptIds`, a reply 2 that is a list, `pt.term`, `fsn.term`, `active`, `descriptions[]` with `term`, `type`, `active`. R125's gate is passed (Owner action 1). The reply's order is not kept; an empty list is an invalid reply for `snomed_search`. The measured sizes are stated against D8's cap |
| R980 | The words `type` takes are still waiting: one block on those words, `TheSynonymWord_IsGiven`; the hand-written replies of D15 are written by the planning agent when they are back |
| R976 | The lookup by ids sends at most 25 ids in one request; it is `plan-19`'s |

## Revisions (2026-12-28, after the words of a description)

| Source | Change |
|---|---|
| The other agent's second read; R980 | The words of `type` and `lang` are given; `TheSynonymWord_IsGiven` no longer blocks |
| R981 | A synonym is an active English `SYNONYM` description, other than the preferred term's |
| R982 | A preferred term that is no active English synonym is an invalid reply, with a test |
| D15 | The hand-written replies are written, in the planning folder, with what each holds |

## Revisions (2027-01-02, the fifth read)

| Source | Change |
|---|---|
| Finding 1 of the report on plans 13 to 16; R336 | Three sentences are reworded, not four: S04-073 left 32 in plan-02 (D4, Task 1, Task 6) |
| Findings 2 and 3 | The ids' member is `conceptIds` (D5); nothing is still owed before approval (Owner action 1) |
| Finding 4 | The failure kinds are written as the code has them at this build, hyphenated; `plan-30` respells them (R195); this plan adds `redirected` alone |
| Finding 5 | `title` and `description` are two rows of the entry table, each with its type |
| Finding 6 | Task 7: `Help.razor` gains a failure entry and names no limit; `ModelFailure31` takes `redirected` in a list of the Web's own; `RunFacts31.razor` is not changed |
| Finding 7 | `ResolvedScope` and `SourceRefusal` in Task 5; `StartRefusal` is plan-13's; `Failed(ModelFailure)` carries the status once |
| Finding 8 | `constants.json` gains the kind and the producer only; `redirected` goes in `provenance-record.md` |
| Finding 9 | D2: every catalogue file present carries the one `version` |
| R1023; finding 19-3 of the report on plans 17 to 19 | One concept the map refuses makes the whole reply invalid, said plainly and tested in Task 3 |
| R1012 | This plan keeps area `08`; the second is `08b` |
| Finding 27.3 of the report on plans 27 to 30 | `lookup-only` holds no agent node (D16) |
| The first sentences sitting, 2027-01-02 (R1101) | The ruled wordings are the plan's drafts: R1071, the edition refusal where the setting differs, ending "Run it again; if it is refused again, tell the operator." (D12; Task 4), the absent setting's words left the builder's; R1075, the engine's sentence for an empty value (D7, D12; Task 6); R1078, S09-015 (D4; Task 6); R1084, five failure sentences naming the service by its `title`, and R1085, the sentence for `redirected` (a table under *Failures*; D12; the tests in Task 6, where the runner writes a failed node's sentence). Two *Not verified* lines. R1105: the two short forms for a node that fails on its first failure, in place of the *Not verified* line on it |
