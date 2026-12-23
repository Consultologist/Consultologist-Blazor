# Milestone 40 planning: the names round

The round for #1595 (member names), #1523 (catalogue field names) and #1483 (the sentences), in
slice 6 (#1610). Each issue was read in full with its comments. Nothing here is built.

**State: the round is finished (2026-12-18),** with the round on grouping members into structs
that followed it (ruling 28, below). Both are posted on #1595, #1523 and #1483 on the owner's
word, with notes on #1478, #1546, #1474, #1466, #1593 and #1609.

**A further round, "Grouping outside nodes", was held the same day** (H1 to H35, below) and is
posted on #1595 and #1602 on the owner's word. **It amends the rulings above in three places:**
every `label` is now `title`; a loop's `itemLabel` is gone; and a catalogue entry's
`serviceAttempts` and `capacityWaitMinutes` are now
`"retry": { "error": { "attempts" }, "capacity": { "waitMinutes" } }`. Where the text above
uses the old names, the later ruling holds. **It also changes one read used in other notes**
(H32): a labelled choice's title is `input.<id>.value.title` and `node.<id>.value.title`, where
`producers.md` (round 8's example) still writes `input.note_type.title`.

**The macros round of 2026-12-21 amends it again** (`macros-round.md`, M2, M9, M10): an agent
node's `prompt` is `{ format, parts, markers: { ordered, sentence } }`, where the node shapes
below show `prompt: { format, parts, ordered }`; and a macro's instruction and a part are
placed as `{{ macro.x.instruction }}` and `{{ part.x.text }}`.

## Read and counted (2026-12-18)

- **The 25 migrated fixture packages,** authored files only. The live packages were not read.

| Member | Written | Set (not `null`) |
|---|---|---|
| `max` on `for` and `while` | 43 | 4 |
| `until` | 43 | 2 |
| `ret` | 64 | 58 |
| `failIfEmpty` | 119 | 17 |
| `when` on a `case` branch | 16 | 16 |
| `whenEmpty` on a deliverable | 64 | 64 (62 `release`, 1 `hold`, 1 `fail`) |

- **The 33 schemas of 31** (the contract repository, `v31/schemas/`): 278 member names and 174
  values. Every name the format defines as a key is camelCase (82 have a capital). The keys
  that are not are names of things: functions (`all_pass`), renderers, libraries. Values are
  snake_case, but for the operators and **five hyphenated values:** `ambient-note`,
  `check-loops`, `macro-markers`, `run-spots` and `operator-migration`. What each is was not
  looked up.
- **Catalogue fields:** `isSnomedConcept` and `isActive` in `concept_list` are the only two
  fields that break the id pattern (part 02 § 5.3), across 15 catalogue and built-in format
  files. Two built-in renderers and two fixtures read them.
- **Nearby names at 31:** `onInvalid` on an agent node (`retry` or `fail`), `whenEmpty` on a
  deliverable (`release`, `hold` or `fail`), `failIfEmpty` on an agent node (a sentence, or
  `null` for "an empty value does not fail").
- **Sentences:** 412 in `refusal-sentences.md`: 346 for authors, 63 for clinicians, 3 for
  operators (corrected 2026-12-23; this line said 382 and 316, which left out the 30 rows
  with an `A` id; counted again that day: 382 `S` rows and 30 `A` rows). 31's code is frozen, so a change of wording lands in 32 only.

Not checked: how many sentences name a renamed member; what a `while` does when it reaches its
`max`.

## Ruled by the owner (2026-12-18)

1. **Naming rules for members:** whole words, one meaning for one name on every kind, and a
   name that holds a sentence or an object does not read as a yes-or-no. The owner wants one
   consistent rule for case; that rule is asked again.
2. **Publish refuses an old name** with a sentence that gives the new one. No aliases.
3. **The 31-to-32 migration renames without asking** and reports one line for each name with
   its count.
4. **`until` keeps its name** on `for` and `while`, defined once.
5. **The `if` kind's decision member is `condition`.** `while` on a `while` and `case` on a
   `case` keep their names.
6. **`ret` becomes `returns`** (inside a body struct, G5). In `resolve.json` the compiled `ret` and `nodes` become
   `returnsKey` and `children`.
7. **`when` on a `case` branch becomes `values`.**
8. **`using` stays,** and the producer value `quoted` stays, with `grounded` reserved.
9. **`readsRequire`** is the member saying what a read may carry (#1478). Replaced the same
   day by `expect.reads` (G7).
10. **`promptFormat`** is the member for a prompt's format (#1546). It became `prompt.format`
    (G4).
11. **`question`** is the macro's question member (#1534), the name a `judgement` node uses.
12. **`alwaysRun`** holds `null` or `{ "reason": "…" }` (#1547).
13. **`skipReason`** with `own_if` and `not_needed`, and **`notNeededBy`** for the readers.
14. **`generatedFrom`** holds `null` or `{ "macro": "<name>" }`.
15. **`keptBecause`** with `closed_type` and `author_claim`.
16. **`matches`, `differs`, `cannot_compare`** stay.
17. **The log after the seal is the record's `events`,** with the kinds `release`, `delivery`,
    `copy` and `copy_partial`; `edit` joins them with #1616.
18. **The migration rewrites reads of the two catalogue fields,** with one notice for each
    package.
19. **The sentence review (#1483):** the agent checks all 412 (382 said here before the correction above) against the seven rules and
    proposes changes in a table. The owner rules on each of the 63 clinician sentences and, for
    author sentences, on the ones proposed for change. It runs once, in slice 6 after the
    renames, and covers the sentences slices 1 to 5 add. The rows never said (S05-052, S05-032,
    S09-013) are retired and their ids never reused.

20. **`max` keeps its one name on `for` and `while`,** defined once as the most times the body
    runs. It is always written: `null` is allowed on a `for` and refused on a `while`. The
    agent's `limit` and `maxPasses` are withdrawn (the owner asked why two names), and nothing
    is migrated.
21. **`failIfEmpty` becomes `onEmpty`,** with the actions `accept`, `retry` (new, the owner) and
    `fail`. A deliverable's `whenEmpty` is renamed `onEmpty` too, keeping `release`, `hold` and
    `fail`. The shape (a struct holding the sentence, or two members) is asked again.
22. **The patient-data mark is `"x-patientData": false`,** the only mark; `x-phi` was the
    issue's working name.
23. **The two catalogue fields become `is_snomed_concept` and `is_active`** (#1523), and the
    checker's exemption is removed.

24. **The case rule:** a key the format defines is camelCase; a value, and every name an author
    chooses (ids, field names), is snake_case. The five hyphenated values are renamed. Why,
    with cost ignored: a format file mixes our keys with JSON Schema's camelCase keywords;
    snake_case is the one form safe both as a file name (camelCase collides on Windows and
    macOS) and inside a rule or template (a hyphen reads as subtraction).
25. **`onInvalid` and `onEmpty` each hold a struct, `{ "action": …, "sentence": … }`,** on nodes
    and on deliverables. A node's actions are `accept`, `retry` and `fail`; (**amended:**
    `accept` is for `onEmpty` only, and `onInvalid` takes `retry` or `fail`,
    `package-questions.md`, P31) a deliverable's are
    `release`, `hold` and `fail`. `sentence` and not `reason`: `alwaysRun.reason` is the
    author's justification, a different thing.
26. **`retry` on an empty value** is allowed only on nodes a model answers. It asks once more
    and fails with the sentence if the second reply is empty too.
27. **`onEmpty` on a `computed` or `call` node is always the struct,** with `accept` or `fail`,
    never `null`; `retry` is refused there. Every member stays required, with `null` only
    where a member can go unused (31's rule).
28. **Wider grouping of members into structs is its own round, after this one.** The agent
    first lists every member of every kind. Candidates: the four flags with `readsRequire`;
    the prompt members; the loop controls.

29. **`sentence` holds `false`, `true` or a string, and never `null`** (the owner's proposal,
    with `null` dropped so no two values mean the same). `false`: nothing is said, required
    with `accept` and `release` and refused with the others. `true`: the engine's own fixed
    sentence. A string: the author's words. Nothing in the struct is `null`. The engine's
    sentence for an empty value does not exist yet; its wording goes to the review (#1483).

**What the migration writes, following 31's behaviour:**

| 31 | 32 |
|---|---|
| `"failIfEmpty": null` | `"onEmpty": { "action": "accept", "sentence": false }` |
| `"failIfEmpty": "<text>"` | `"onEmpty": { "action": "fail", "sentence": "<text>" }` |
| `"onInvalid": "retry"` or `"fail"` | `"onInvalid": { "action": "retry" or "fail", "sentence": true }` |
| `"whenEmpty": "release"` | `"onEmpty": { "action": "release", "sentence": false }` |
| `"whenEmpty": "hold"` or `"fail"` | `"onEmpty": { "action": "hold" or "fail", "sentence": true }` |

## The grouping round (2026-12-18)

Held straight after the names, on ruling 28. Every member of every authored kind was listed
from the 33 schemas of 31, with what earlier rounds ruled for 32. Not re-read: the classifier
and concept kinds 32 adds.

**Ruled by the owner:**

- **G1. Members are grouped by topic** (the owner, over the agent's recommendation to group
  only where one member limits another or someone other than the author writes them).
- **G2. The three flags the formatter writes sit in one struct,** apart from the author's
  members. Its name and its members' names are asked again.
- **G3. `parallel` and `maxParallel` become one number,** 1 to 15, where 1 is one item at a
  time. The owner: whether a loop runs in parallel could in future be decided at the run, so
  the package states only the most. This changes the form of #1474's ruling and keeps its
  intent. Where the number sits is asked again.
- **G4. The prompt members sit in one struct:** `prompt: { format, parts, ordered }`. The
  names round's `promptFormat` becomes `prompt.format`.
- **G5. A body is always a struct, `{ nodes, returns }`:** `body` on `for` and `while`, as
  `then`, `else` and each branch already are.

- **G6. The flags struct is `dependsOn: { model, run, profile }`,** replacing `modelDerived`,
  `runDependent` and `profileCarrying`.
- **G7. The author's expectations sit together:** `expect: { reproducible, reads: { … } }`,
  with the same keys inside `reads` as in `dependsOn`. This replaces `readsRequire` (ruling 9).
- **G8. `while` and `checkFirst` stay flat.** `while` is the kind's main member.
- **G9. `if` stays flat on every node, with `alwaysRun` beside it.** `if` is also on snippets,
  macros and deliverables, where `alwaysRun` does not exist.
- **G10. `label` and `description` stay flat.** Read in part 01: `label` is the display name
  everywhere and `description` is for people only; the engine names a thing by its id.
- **G11. `onInvalid` and `onEmpty` stay two structs side by side,** with no outer group.

- **G12. The two rules that end a loop sit together:** `stop: { until, max }`. `until` stops on
  a value, `max` on a count, and whichever is reached first ends the loop.
- **G13. The parallel number is `parallel`, an integer from 1 to 15,** flat beside `stop` (the
  owner; the agent had `maxParallel`). It is about speed and ends nothing. `until` is allowed
  only with `parallel: 1`. The name is 31's with a new type, so publish refuses a boolean there
  with a sentence. The migration writes 1 for `false`, and for `true` the old `maxParallel`,
  or 15 where it was `null` (#1474).

**The shapes at 32, with made-up values** (the classifier and concept kinds are not shown):

```json
{ "kind": "agent", "label": "…", "description": "…", "format": "medication_list",
  "producer": "generated", "using": "note_reader",
  "if": null, "alwaysRun": null,
  "expect":    { "reproducible": false, "reads": {} },
  "dependsOn": { "model": true, "run": false, "profile": false },
  "prompt":    { "format": "plaintext", "parts": ["…"], "ordered": false },
  "onInvalid": { "action": "retry", "sentence": true },
  "onEmpty":   { "action": "accept", "sentence": false } }

{ "kind": "for", "label": "…", "description": "…", "format": "…", "producer": "…",
  "if": null, "alwaysRun": null,
  "expect":    { "reproducible": false, "reads": {} },
  "dependsOn": { "model": true, "run": false, "profile": false },
  "in": "input.terms", "itemLabel": null, "parallel": 4,
  "stop": { "until": null, "max": null },
  "body": { "nodes": ["draft"], "returns": "node.loop.draft" } }

{ "kind": "while", "…": "…", "while": { "…": "…" }, "checkFirst": false,
  "stop": { "until": null, "max": 3 },
  "body": { "nodes": ["revise"], "returns": "node.loop.revise" } }

{ "kind": "if", "…": "…", "condition": { "…": "…" },
  "then": { "nodes": ["a"], "returns": "node.choice.a" }, "else": null }

{ "kind": "case", "…": "…", "case": "node.route.value",
  "branches": [ { "values": ["table"], "nodes": ["t"], "returns": "node.pick.t" } ],
  "else": null }
```

**Checked on the owner's request (2026-12-18), in `producers.md`, #1547 and its comments:**

- **`reproducible` is on every kind, and the author writes it only on `agent` and `detect`
  nodes.** Everywhere else (`computed`, `rendered`, `call`, flow nodes) the formatter derives
  and writes it. So `expect.reproducible` is not always the author's.
- **The guard on reads may be written by "a deliverable, a check or a node".** Flow nodes are
  not named either way. A deliverable has no `reproducible`, so its `expect` would hold
  `reads` alone.
- **"Always run" is "a node member".** Flow nodes are not named either way.

**Ruled after the check:**

- **G14. `alwaysRun` stays beside `if`, outside `expect`.** The members of `expect` are claims
  something checks (a rerun checks `reproducible`, publish checks `reads`); `alwaysRun` is an
  instruction to the engine. The other place for it, inside a struct with `if`, was not chosen
  (G9).
- **G15. `expect.reproducible` is on every kind,** written by the author on `agent` and
  `detect` nodes and by the formatter everywhere else. `expect` is what a node is held to, not
  only what the author wrote.
- **G16. Every node kind may write `expect.reads`,** flow kinds included, as may checks and
  deliverables. A deliverable's `expect` holds `reads` alone.
- **G17. Every node kind may carry `alwaysRun`,** flow kinds included, under the same rule: only
  where publish cannot work out a gate.

**The kinds 32 adds, re-read for the grouping on the owner's question (2026-12-18,
`producers.md` rounds 3, 4, 8, 9 and 10):**

- **A classifier is not a kind.** It is an `agent` node with a `question` member, required on a
  classifier and refused elsewhere; the engine places the question after the prompt's body.
- **The four concept nodes are not kinds either.** Each is replaced by `detect`, `retrieve`
  and `computed` nodes.
- **`detect`:** `kind`, `producer`, `format`, `using`, and a member naming the text it reads
  (`text` in round 3, marked illustrative). **`retrieve`:** the same with a `with` object for
  its arguments, as a `call` has.
- **Neither has `onInvalid`,** by ruling: an invalid reply always fails them, since the same
  request gives the same reply. Nothing ruled an empty-value member for them.
- **The record already uses `action`** in a row's `invalid: { reason, action, attempts }`.
- **Found on the way: the record's values are hyphenated in places.** Failure kinds
  (`server-error`, `not-found`, `too-long`, `cut-off`) and origins (`previous-run`,
  `form-response`), read in parts 08 and 09 and the provenance repository's text. The record
  has no JSON schema there, so the count of 33 schemas behind ruling 24 did not cover it, and
  "five hyphenated values" holds for the package files only.

**Ruled after the re-read:**

- **G18. `question` stays flat on the node,** outside `prompt`. A macro has a `question` too
  and no `prompt` struct. (`prompt.question` fits the topic and was not chosen.)
- **G19. `detect` and `retrieve` nodes carry `onEmpty`,** with `accept` or `fail`. New on these
  kinds. `retry` is refused there, so `retry` is allowed on `agent` nodes only, which narrows
  ruling 26. A connection problem is a failure, not an empty or invalid reply, and the engine
  already retries the failure kinds that can pass on a second try (round 4: the two kinds
  reuse 31's kinds "with their retry rules"). 31's retry counts and waits were not re-read.
- **G20. A `detect` node passes its arguments in `with`,** as `call` and `retrieve` do, checked
  against what the detector's catalogue entry declares. One name, one meaning: the arguments
  for the thing the node names.
- **G21. The case rule covers the record of a 32 job.** Its hyphenated values are written in
  snake_case (`server_error`, `previous_run`); older records stay as they are. This changes
  the record's stored form, so slice 5 has a new storage version.

**Ruled after the first posts (2026-12-18), and posted on #1595 in a second comment:** the owner asked that the retry of a
failed call be explicit. 31's rules were re-read (part 09 § 3.4): `capacity` (429) is retried
for up to 10 minutes of waiting in all; `server-error`, `timeout` and `connection` for 5
attempts in all, with back-off from 5 seconds doubling to 60, with jitter; `access`,
`not-found`, `filtered`, `too-long`, `cut-off` and `rejected` fail at once. The numbers are
engine settings, recorded in each job's `limits`.

- **G22. `agent`, `detect` and `retrieve` nodes carry `onFailure`,** a third struct beside the
  other two: `{ "action": "retry" | "fail", "sentence": true }`, always written. `retry`
  follows the engine's rules for the kinds that can pass on a second try; the kinds that
  cannot still fail at once. `fail` fails the node on the first failed call. The migration
  writes `retry`. Chosen over stating it in the catalogue entry (every entry would say the
  same) or in the design and record only (nothing in the package).
- **G23. `sentence` allows only `true` in `onFailure`.** The engine has a sentence for each
  failure kind, and one author's sentence would replace them all.
- **G24. The counts and waits stay engine settings,** recorded in each job's `limits` (asked
  twice; the node and the catalogue entry were weighed and not chosen). The operator can then
  change them the day a service slows, with no package or catalogue change. The 32 design
  states the rule table and the default numbers, and the publish report says that `retry`
  means the engine's limits, recorded in each job. A catalogue entry overriding them for one
  service is not built; none has needed it.
  - **Checked afterwards, on the owner's request** (`producers.md` rounds 10 and 11; 31 part 07
    § 2.4 and § 3): the agent's reason "a changed entry means new hashes for every package"
    was wrong. An entry is versioned, `using` names only its name, and `lock.json` pins the
    version at publish, so a published package version keeps the entry version it was
    published with and its hashes do not move. The true cost is the other side of the same
    rule: a number changed in an entry reaches a package only when that package is published
    again, so an operator could not change a wait the day a service slows.

- **G25. A catalogue entry may pin its own numbers** (the owner's proposal, after the check
  above; G25 to G28 are posted on #1595 and #1602). Each entry that `using` can name (agent, detector, service) always writes
  `serviceAttempts` and `capacityWaitMinutes`, each an integer or `null`. `null`: the entry
  sets none of its own and the engine's setting applies, which the operator can change at
  once. A number is pinned with the entry's version and reaches a package when it is
  published again. This replaces G24's "an override is not built".
- **G26. A node's row states the two numbers that were in force for it,** whichever source
  they came from. The job header's `limits` keeps the engine's.
- **G27. Every entry starts with `null` for both,** which is 31's behaviour.
- **G28. "The engine's setting applies" is `null`, not `0`** (the owner asked). `0` keeps its
  plain meaning: `capacityWaitMinutes: 0` is "do not wait", a real choice. `serviceAttempts`
  starts at 1, one attempt with no second try.

## Grouping outside nodes (2026-12-18, finished, posted on #1595 and #1602)

The owner asked for the same grouping everywhere else. Every member of the other authored
documents was listed from the 31 schemas, with what earlier rounds ruled for 32. Not re-read:
the full member list of a 32 catalogue entry.

**Counted in the 25 fixtures for the `title` question** (the `label` count was wrong: it read
only `.json` files; with the headers of `.md` files it is 448, `audit.md`, facts of
2026-12-21)**:** 131 `label` members; 25 manifests, 7
with `title: null`; 16 JSON Schema `title` annotations in package formats; 19 fields that
authors named `title`, in 14 packages (1 named `heading`); 43 reads of `.title`, which is both
the read of such a field and the read of a labelled enum's chosen title (part 02). No catalogue
or built-in format has a `title`.

**Ruled by the owner:**

- **H1. The round covers the authored package files and the catalogue entries.** `resolve.json`
  mirrors the same groups. The record is left to slice 5's plan.
- **H2. A check takes the same structs as every node:** `expect` and `dependsOn`.
- **H3. A function's `nodes` and `ret` become `body: { nodes, returns }`.**
- **H4. A deliverables folder's `delivery` and `bundle` become one struct:**
  `"delivery": { "kinds": [...], "bundle": null }`.
- **H5. A renderer's `input` is renamed `accepts`.**
- **H6. A catalogue entry's two numbers sit in one struct,** `retry`; its wording is open.
- **H7. Macros, snippets and index files stay as they are.** **Changed later in the round and
  after it:** index files and folder items gain `title` (H18, H21), a macro's `label` becomes
  `title` (H8), and a macro gains a `classifier` struct (`package-questions.md`, P2).

- **H8. Every `label` becomes `title`.** `title` is JSON Schema's own word and the manifest's,
  so it is the one word that can be the same everywhere. The name of a loop's `itemLabel` is
  open.
- **H9. `title` is refused as a field name in a package's own format** (the owner: a section's
  title is a `heading`). The migration renames each such field to `heading`, rewrites its
  reads and gives a notice; where `heading` is taken, the agent doing the migration picks
  another name. `.title` then has one meaning, the name people see. This is the format's first
  reserved field name.
- **H10. A deliverable's `if` and `check` stay flat.**
- **H11. An input's members sit in two structs** (the owner, over the agent's recommendation
  of one): `"entry": { "required", "default" }` and
  `"source": { "channel", "extract": { "format", "ocr" } }`, beside `title`, `description` and
  `format`.
- **H12. A node's `expect` and a test's `expect` both keep the name.**

**Read after H8 and H9:**

- **`itemLabel` holds a field name, not a name** (part 04 § 2.7): the field of each element
  whose value names the item, or `null` for position names. In the fixtures 23 loops write
  `"itemLabel": "title"`, 17 `null` and 1 `"heading"`. So in 23 loops the author's `title`
  field is the item's display name, and under H9 each becomes `heading`.
- **A loop over `.items` writes `"itemLabel": "label"`,** the engine's own member of each
  element. Under H8 that member is `title`; it is the engine's, so H9 does not refuse it.
- **The member was `labelField` before 31** and was first `label` on a loop; it became
  `itemLabel` on 2026-11-16 (#1392) because `label` then had two meanings on one object.
- **An input's `channel` at 32:** 31's values are `transcript`, `image`, `ambient-note`,
  `form` and `null`. The input-kinds round moves `transcript` and `image` away, which leaves
  `ambient_note`, `form` and `null`. All 77 inputs in the fixtures write `null`.

- **H13. H9 holds with no exception** for the 23 loops whose items are named by an author's
  `title` field: the field becomes `heading`. The owner tied this to the open question below.

**Corrected by the agent (2026-12-18), after H9 was ruled.** The agent told the owner that
`.title` has two meanings that H9 would separate. Part 02 § 5.3 already rules that they never
collide: a field is read after `.value` on an object (`item.value.title`), and `.title` as a
label applies only to an enumerated string, which has no fields. 31 decided "no reserved field
names" on that ground (#1385). So H9 removes no ambiguity for the engine; what it gives is one
meaning of the word for a reader. The owner is asked whether H9 stands.

**Counted for the owner's proposal to require JSON Schema's `title`:** the 25 fixtures have 25
format files and 39 fields in them, none with a `title`; the 16 titles counted earlier are all
on fields of inputs' inline formats in manifests; no labelled enum exists in the fixtures.
Today a field with no `title` is shown by its bare id (part 02). JSON Schema's `title` must be
a string, so it cannot be `null`, and it describes a schema, so every element of a list shares
one.

- **H14. A catalogue entry's retry numbers are keyed by what failed** (the owner, over the
  agent's recommendation to keep 31's two names):
  `"retry": { "error": { "attempts": 5 }, "capacity": { "waitMinutes": 10 } }`. `error` stands
  for `server-error`, `timeout` and `connection`. Each number is an integer or `null`, as ruled
  before.
- **H15. `title` is required in every file. It is a string and may be the empty string `""`**
  (the owner). 31 refuses an empty `label` (pattern `\S`), so this changes.
- **H16. A loop has no member for naming its items** (the owner); `itemLabel` goes. An item
  whose own file has a non-empty `title` is named by it; otherwise it is named by the loop's
  `title` and its position. A list may therefore mix the two ("Pathology", "Section 2",
  "Plan"). These names are for the rail, progress, History and the record. A heading in a
  document is assembled by a node.

**Read after H15 and H16:**

- **A snippet folder's item has no display name of its own today.** Its file starts with a
  JSON header of fields typed by the folder's format (`{"title":"Plan"}`), and `itemLabel`
  points at one of them. Part 02 § 5.3 says a field never sits at the same level as a member.
- **Files with a `label` today:** nodes of every kind, checks, deliverables, macros, single
  snippets, renderers, a function's index, the profile, and each input in the manifest.
  **Without one:** format files, test files, and the index files of folders.
- **Of the 23 loops named by a field,** 17 run over a snippet folder, 4 over an input list and
  2 over a node's output. The last two kinds have elements that are data, with no file.
- **31 keeps an item's name in the record for life only when it comes from package text**
  (part 04 § 2.7); a name from an input or a model is dropped after seven days.

- **H17. H9 and H13 are withdrawn** (the owner, on the agent's reversed recommendation).
  `title` stays allowed as an author's field name, as at 31, and the migration renames no
  field. The grounds: H16 ended the loop's pointing at a data field for its display name;
  the engine tells `item.title` (the item's name), `item.value.title` (a field of an object)
  and `item.value.kind.title` (a labelled enum's chosen title) apart by what comes before
  `.title`; refusing one word would be a partial rule, since `value`, `description` and
  `content` stay legal field names; and 19 fields in 14 fixture packages would be rewritten
  for no change in behaviour. An author may still name a field `heading`.

- **H18. H15 covers every authored file that describes a thing:** the manifest, each input,
  nodes, checks, deliverables, macros, snippets and each folder item, renderers, functions,
  the profile, format files, test files and folder index files. This changes H7 for index
  files.
- **H19. Every field inside a format needs the `title` keyword,** a string that may be `""`.
  The owner: this is the name a screen shows for the field.
- **H20. A loop with an empty `title` names its unnamed items by its id and position.**
- **H21. A folder item's header is `{ "title": …, "value": { … } }`:** the file's name beside
  its fields, and the fields under `value`, as they are read (`item.value.<field>`).
- **H22. The migration copies the field that a loop's `itemLabel` named into each folder
  item's new `title`, leaves the field in place, and writes `""` wherever else no title
  existed.** It makes up no title.
- **H23. `item.title` is a read inside a loop,** and each element of `.items` carries `title`
  in place of `label`.

- **H24. An empty `title` shows the thing's id; the manifest's shows the package's ref.** A
  `title` of only spaces is refused.
- **H25. In a loop over data, an element's field named `title` names the item when there is
  one** (the owner, over the agent's recommendation of position names only). The owner: the
  silent rule is warranted over an extra member, since an empty value falls back to the
  position anyway.

**Counted after H25** (41 loops in the 25 fixtures): 17 over a snippet folder, all named by
`title`; 6 over data named by `title` (4 an input list, 2 a node's output); 1 over a node's
output named by `heading` (`composer-sources`, `point_loop`); 17 over data with
`"itemLabel": null` (15 an input list, 2 a node's output). Of the 15, 13 run over plain text
and 2 over rows that have a `title` field (`example-macros`, `example-macros-warnings`); the 2
over a node's output were not resolved. So under H25 one loop loses its drawn names and at
least two gain names their author had left off.

- **H26. The `title` field names the item only when it is text and not empty after
  trimming;** otherwise the item gets its position name.
- **H27. The migration leaves a loop that gains names as it is,** and reports each loop whose
  items are now named from data.

- **H28. The migration renames the naming field of a loop over data to `title`** (the owner,
  over the agent's recommendation to leave it and report): in the fixtures, `heading` in
  `composer-sources`' `outline` format, with every read of it rewritten and a notice. The
  agent's stated risk, not measured: a field's name is sent to the model, so its replies may
  differ. The ruling was given under H25 and is restated if H25 changes.

- **H29. The items of a loop over an input list are named by position** (the owner, changing
  H25 for inputs): the engine copies no field into an item's name, since a snippet folder
  item has no copying step either. Whether the same holds for a node's output is asked; if it
  does, H25 to H28 are withdrawn and the question on keeping a drawn name falls away.

- **H30. The items of a loop over a node's output are numbered too. H25 to H28 are
  withdrawn** (the owner: option C was chosen on a misunderstanding). The rule is one
  sentence: an item is named by its own `title` when it is a file that has one, and by the
  loop's `title` and its position otherwise. No field is copied into a name, no field is
  renamed, and `item.title` never holds patient data, so it is kept for life. The questions
  on how long a drawn name is kept and on a struct per element fall away. Lost: in 7 fixture
  loops the rail and History show numbers where they showed drawn names for the first week.
- **H31. The migration's report lists each loop over data whose `itemLabel` named a field,**
  saying its items are now numbered.

- **H32. A labelled enum's chosen title is read after `.value`:** `input.<id>.value.title` and
  `node.<id>.value.title`, as `item.value.kind.title` already is. 31's `input.<id>.title` and
  `node.<id>.title` go; the migration rewrites any such read. One rule holds: `.title` before
  `.value` is the thing's own name, and after `.value` it belongs to the data. No fixture has
  the old read; the live packages were not read.
- **H33. `input.<id>.title` and `node.<id>.title` are refused at publish for now.** A thing's
  own name is shown by screens and not read by a path, except `item.title` (H23).

- **H34. `snippet.<folder>.<item>.title` is refused at publish for now,** as an input's and a
  node's are. Allowing these reads in a later version breaks no package, since a read that is
  refused today is in none.
- **H35. A `models.json` entry carries no `retry`.** The numbers are written only on the
  entries that `using` names (an agent, a detector, a service). This settles the question left
  open on #1602.

**The round's frontier is empty (2026-12-18).** It is posted on #1595 and #1602 on the owner's
word.

**In force after the round:** H1 to H6, H8, H10 to H12, H14 to H24, H29 to H35; H7 only in
part (see its note). Withdrawn: H9 and
H13 (by H17), H25 to H28 (by H30).

**Superseded (as it stood before H29):** whether an element of a data list becomes a struct `{ title, value }` like a folder
item (the owner: "I thought the inputs would become structs. Then node outputs need thought
as well"), which would replace H25; how long a name drawn from data is kept. Superseded: whether `itemLabel` stays at all (the owner asked whether a required `title` on each
element, with pairing for lists that lack one, replaces it) and its name if it stays; the
wording inside `retry` (the owner asked what is common elsewhere).

## Left to slice 6's plan

- What each of the five hyphenated values in the package files is (three are `features`
  values in `resolve.json`: `macro-markers`, `run-spots`, `check-loops`; read in part 07), and the full list of the
  record's hyphenated values, each with its new spelling.
- How many sentences name a renamed member.
- What a `while` does when it reaches its `max`, written into the one definition.
- The refusal sentence for each old name.
