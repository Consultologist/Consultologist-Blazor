# 09. The migration and the production switch

This part says how a specVersion 31 package becomes a 32 package, and how 32 is turned on. It
covers the rewriter and every step it takes, the hand edits, the fixtures, the proof, the
scaffold, the order of plans and slices, the operator's one new door, the production switch and
the retiring of 31. It leans on part 01 for every member's name and shape
(`01-files-and-members.md`; its § 19 lists every renamed member), on parts 02 to 08 for the
behaviour each step moves a package to, and on part 10 of the 31 design for the model the
migration follows (`package-format-v31/10-migration-and-tools.md`). Nothing here is built.

## 1. What the migration is

### 1.1 One rewriter, with notices and hand edits

- **The migration follows 31's model.** One rewriter does every mechanical step. It writes one
  notice for each thing it cannot decide, and an agent then makes each of those hand edits
  (`migration-round.md`, A1; 31 part 10 § 1.4).
- **Publish reads only the package, never the migration's notices.** Where the rewriter leaves
  something the format refuses, such as an empty question (step 47b), publish refuses the
  package until the edit is made. Where the rewriter's output is valid, as in step 29b, the
  package publishes, and the open hand edit is tracked by the migration's report alone
  (`design-rulings.md`, R120).
- **The rewriter is in the package format library:** `WorkflowPackageMigration31To32`, with
  `Migrate(files)` returning the new files, the refusals and a report
  (`plan-01-scaffold.md`, Task 10). It is the scaffold's function, grown: "the raise from 31 to
  32 becomes a rewriter that grows with each slice" (`plan-01-scaffold.md`, the stale list;
  `migration-round.md`, A1 and A15).
- **It is run by its script,** the `--to 32` form of `scripts/migrate-workflow-package.cs`.
  There is no HTTP door for migrating a package (`plan-01-scaffold.md`, D11;
  `migration-round.md`, A9).
- **It reads specVersion 31 only.** A manifest that does not read as 31 is refused. A package
  below 31 is told to run `--to 31` first, and a 32 package is refused as already there
  (`plan-01-scaffold.md`, Task 10).
- **Every ruled "the agent doing the migration decides" is a hand edit** (`migration-round.md`,
  A1). The sections below mark each one.
- **Two such steps are not hand edits:** naming a new format file (step 35) and removing the
  marker wording (step 49). The rewriter does both by rule and writes a notice for each
  (`design-rulings.md`, R28).
- **The agent making a hand edit chooses freely and records its choice in the notice.** It does
  not ask the owner about each. The exception is where a ruling already says the owner decides:
  the 63 clinician sentences of the sentence review (`migration-round.md`, A10; `names.md`,
  ruling 19).
- **The agent drafts the 63 clinician sentences, and the owner rules them in one sitting.** The
  drafts are in `clinician-sentences.md`, in the folder above, each with its 31 wording beside
  it. They are drafts; none is ruled. The owner rules them when the owner chooses. A sentence
  that a later slice changes is redrafted then (`design-rulings.md`, R85 and R87).
- **The author can change any of it afterwards.** The rulings say so for a chosen format name
  (`formats.md`, #1426) and for an unwrapped `if` (`gates.md`, ruling 4).

What the author sees: the migrated package as a folder, and a report with the notices and the
hand edits. A job's record holds nothing of the migration. At 31 the report was attached to the
version's publish record (31 part 10 § 1.5). **Ruled:** the 32 report is kept the same
way (`design-rulings.md`, R145; § 1.2).

### 1.2 The report

- **Renames are made without asking, and the report has one line for each name with its
  count** (`names.md`, ruling 3).
- **The report records its renames as the 30-to-31 report does,** in the schema's required
  `renames` member, so a node's history across renames can be rebuilt later
  (`quick-rulings.md`, #1594).
- **The scaffold's report fits `v32/schemas/migration-report.schema.json`:** `oldVersion`,
  `newVersion`, no hand edits and one notice (`plan-01-scaffold.md`, Task 10). The schema is a
  copy of 31's (`plan-01-scaffold.md`, Task 4).
- **A notice that needs an edit keeps 31's form,** "Hand edit needed in \<file\>, \<member\>:
  \<reason\>." (31 part 10 § 1.4; no ruling changes it).
- **The report is kept as at 31:** attached to the migrated version's publish record, holding
  notices, hand edits and renames. Each fixture keeps `hand-edits/` and `options.json` beside
  it, and a public package keeps its own in its repository (`design-rulings.md`, R145).
- **The wording of each notice is left to the plans** (`migration-round.md`, "Left to the
  plans").
- **The script's exit codes are 31's:** 0 when the package migrated cleanly, 1 when hand edits
  remain, 2 when it refused and wrote nothing (31 part 10 § 1.4; no ruling changes it).

### 1.3 What the rewriter never does

- **It makes up no title.** Where none existed it writes `""` (`names.md`, H22).
- **It renames no field of a format.** `title` stays allowed as an author's field name
  (`names.md`, H17). `max` keeps its name and its value (`names.md`, ruling 20).
- **It never writes `alwaysRun`** with a reason (`gates.md`, ruling 10). It writes `null`
  (`migration-round.md`, A11). The agent making a hand edit may write it, with its reason,
  recorded in the notice: "never written by a migration" meant the rewriter
  (`design-rulings.md`, R16). It may write it for a node that nothing reads, as for a node
  with no derivable gate (steps 58 and 58a; `design-rulings.md`, R53), and for a node whose
  gate is over the size bound (step 59; `open-decisions-proposals.md`, E59).
- **It writes no `"x-patientData": false` mark.** Nothing is claimed that an author did not
  claim (`patient-data.md`, ruling 12).
- **It removes none of the five header members** that 31 writes on every node (`reproducible`,
  `producer` and the three flags). They move into `expect` and `dependsOn` and stay written
  (`producers.md`, round 11; `names.md`, G6 and G7).
- **It writes nothing for the catalogue's binding change.** A 31 package never wrote an agent's
  name, and `resolve.json` is rewritten at every publish (`producers.md`, the decision of
  2026-12-04 on binding rows). What it does write is `using` (§ 4.5).
- **It writes no placement number.** The source keeps `macro.<id>.content`; the engine numbers
  each placement when it renders (`placements.md`, "Numbers").
- **It does not rewrite `profile.json`.** That file is the registry's and is not part of a
  package (part 01 § 15), so its required top `title` is written with the 32 registry, not by
  a rewriter step (`open-decisions-proposals.md`, E20).

### 1.4 First ruled, then replaced

Four rulings of the migration round were made and then replaced the same day, after the owner
said that no-one depends on these packages (`migration-round.md`, the owner's remark after A6).
They are not in force:

| Replaced | It said | Replaced by |
|---|---|---|
| A3 | a comparison of each prompt and deliverable with 31, a rule for each expected difference, an agent judging the rest, and a dry run | A7, then A20 (§ 7) |
| A4 | the operator migrates and publishes every account package after an agent's review | A8 (§ 2) |
| A5 | rollback is a script that moves pins back | A9 (§ 10.2) |
| A6 | slice 6 builds operator doors for migrating, listing hand edits, restoring pins and bulk publish | A9: only the bulk publish door (§ 10.1) |

## 2. Which packages

- **Only the public packages and the fixtures are migrated** (`migration-round.md`, A8).
- **Any other account's package stays at 31 until 31 is retired, and its owner is told**
  (`migration-round.md`, A8).
- **A package that someone cares about can be migrated on request,** with the same rewriter
  (`migration-round.md`, A8).
- **Not checked:** how many packages are in production and who owns them. The owner's statement
  is the only source (`migration-round.md`, "Not checked").

What an owner of an account package sees: nothing changes. The package keeps running at 31 and
its pin stays (§ 12). Each such owner is told, with a date, before the retiring of 31 starts
(`design-rulings.md`, R30).

- **The owner tells each account's owner, by email, with a date the owner chooses**
  (`design-rulings.md`, R61).
- **The list comes from the store.** An operator reads from it the accounts and their packages
  (`design-rulings.md`, R61).
- **The engine builds no notice, and nothing is shown in the app in Milestone 40.** If the list
  is long, an in-app notice can be raised then (`design-rulings.md`, R61).

## 3. The fixtures

The fixtures are the 25 packages under `tests/Fixtures/ByteEquivalence/` (`audit.md`, "What the
25 fixture packages are").

| Group | How many | What they are |
|---|---|---|
| Public packages | 13 | copied from their tags in `consultologist-workflows` (`general`, `test/general` and eleven examples, at `v2026.11.3`) |
| Composer packages | 3 | hand-written packages that exercise the deliverable composer |
| Edge-case packages | 9 | one edge case each |

- **So every count "in the fixtures" already covers the public packages** as of those tags
  (`audit.md`). Not checked: whether the tags are still the latest.
- **`migrated/` is the 30-to-31 migration's raw output, before hand edits.** A package's valid
  31 form is `migrated/<package>` with `hand-edits/<package>` laid over it (`audit.md`).
- **The rewriter starts from each package with its hand edits laid over it,** not from
  `migrated/` (`migration-round.md`, the ruling after A21).
- **Twelve packages have hand edits. Nine of them are edited and publish at 31** (`audit.md`).
- **Three public packages do not publish at 31 at all:** `example-macros`,
  `example-macros-warnings` and `example-nested-note`. Their hand edits were never made, and a
  test holds that they stay refused (`audit.md`).
- **Those three are rewritten for 32 by hand, as content work,** without first being made to
  publish at 31. Their open hand edits are what 32 changes: a macro's instruction and a
  classifier's question (`migration-round.md`, A21).
- **The agent chooses the `max` that `example-nested-note` needs, and reports it.** It starts
  from 8 on the `sections` loop and 6 on `paragraphs`, takes the largest values that publish,
  and writes them in the notice. This changes A21, which said the `max` is not guessed. Read
  in the fixture: up to 120,814 steps could run against the limit of 10,000
  (`design-rulings.md`, R80; 31 part 10 § 1.4, A10-081). **Changed on 2026-12-23: the values
  are 16 and 16,** not the largest that publish. Measured with 31's publisher: they publish,
  at about 850 steps by a fitted formula. At 32 each is written as the loop's `stop.max` (part 05
  § 2.3). They are checked once more when the package is rewritten at 32
  (`design-rulings.md`, R136).
- **The fixtures are raised to "32 so far" at every slice** (`migration-round.md`, A15).

Counts of what the steps reach, from `audit.md`'s corrected table (with hand edits applied): 448
`label` members; 39 macro files, 12 with an instruction holding no marker (all in
`example-macros` and `example-macros-warnings`) and 22 repeating the wording on how to write a
marker; 120 agent nodes, none with `ordered: true`; 9 `judgement` nodes, 6 of them in the two
unedited packages; 40 reads of `item.value.title`; no input with inline Markdown.

## 4. Every step the rewriter takes

How to read the tables:

- **Kind.** "Mechanical": the rewriter does it and no-one is asked. "Hand edit": the rewriter
  writes the package and a notice, and an agent makes the edit. Publish refuses until then
  only where what the rewriter wrote is itself refused; it never reads the notices
  (§ 1.1; `design-rulings.md`, R120).
  "By hand": an agent rewrites it as content work; the rewriter has no step.
- **Reports.** What the ruling says the rewriter reports. "Not ruled" means no ruling names a
  report for the step; the wording of every notice is left to the plans.
- **Built in.** Each slice adds its own steps as it changes the format (`migration-round.md`,
  A15), so the cell names the slice that `triage.md` gives the feature. The renames and
  regroupings are a plan of their own (`migration-round.md`, A16). Where the notes do not let
  the plan be told, the cell says so. § 9 has the slices.
- Part 01 has each 32 shape; the tables point to its sections and do not repeat them.

### 4.1 The package as a whole

| # | Step | Kind | Reports | Built in | Ruling |
|---|---|---|---|---|---|
| 1 | `manifest.json`'s `specVersion` becomes `32` | Mechanical | one notice | the scaffold | `plan-01-scaffold.md`, Task 10 |
| 2 | `resolve.json`, `lock.json` and `publish.json` are dropped; publish writes them again | Mechanical | none | the scaffold | `plan-01-scaffold.md`, Task 10 |
| 3 | A manifest that is not 31 is refused, and nothing is written | Refusal | the refusal's sentence | the scaffold | `plan-01-scaffold.md`, Task 10 |
| 4 | The manifest's `title: null` becomes `""` | Mechanical | not ruled | the renames plan | `names.md`, H15 and H22 |
| 5 | The manifest's locale is written as `en-CA`, since the 30-to-31 migration wrote English month names. The member is `locale`: `"locale": "en-CA"` | Mechanical | not ruled | slice 1 (#1452) | `migration-round.md`, A11; `open-decisions-proposals.md`, E2 |
| 5a | An id that becomes reserved at 32 is renamed, and every reference to it is rewritten, as 31's migration did. The new reserved ids are `title`, `instruction` and `text`, each in singular and plural. A field of a format named `title` or `text` stays as it is | Mechanical | a notice for each rename | not ruled (§ 14.1) | `open-decisions-proposals.md`, E21; 31 part 01 § 6 |

**The rewriter itself writes `\r\n` in every file it returns,** so a migrated folder on disk is
in the stored form and hashes the same before and after upload. 31's migration wrote its own
stored form, `\n`, the same way (`design-rulings.md`, R142; `quick-rulings.md`, #1465).

- **Why step 5a:** at 32 a path reads `.title`, `.instruction` and `.text`, so an id of one of
  those names could not be told from the member. The six ids join 31's reserved list
  (`open-decisions-proposals.md`, E21; `macros-round.md`, M2, M8 and M9; `names.md`, H17 and H23):

  ```json
  { "reservedIds": [ "...", "title", "titles", "instruction", "instructions", "text", "texts" ] }
  ```

  The list is cut short. Not checked: how many ids in the fixtures or the live packages are one
  of the six; no fixture file of those names was found by file name, and ids inside manifests
  were not searched. 31's list does not hold every member a path reads (`stopped` and
  `history` are not on it).

### 4.2 Renames and regroupings

All are mechanical, made without asking, and reported as one line for each name with its count
(`names.md`, ruling 3). All are built in the renames plan (`migration-round.md`, A16), with the
caveats in § 9.2. The 32 shapes are in part 01 § 19.

| # | 31 | 32 | Ruling |
|---|---|---|---|
| 6 | `label`, on every file kind that has one, a function's parameter included | `title` | `names.md`, H8 |
| 7 | `ret` | `returns`; the rooted key it holds is unchanged | `names.md`, ruling 6 |
| 8 | `nodes` and `ret` flat on a `for`, a `while` and a function | `body: { nodes, returns }` | `names.md`, G5 and H3 |
| 9 | `until`, `max` on a `for` and a `while` | `stop: { until, max }`, values unchanged | `names.md`, G12 and ruling 20 |
| 10 | `parallel` (a boolean) and `maxParallel` | `parallel`, an integer: `1` for `false`; for `true` the old `maxParallel`, or `15` where it was `null` | `names.md`, G13; `quick-rulings.md`, #1474 |
| 11 | the `if` kind's decision member, `if` | `condition`; the node's own gate `if` is then written `null` (step 38) | `names.md`, ruling 5; `gates.md`, ruling 2 |
| 12 | `when` on a `case` branch | `values` | `names.md`, ruling 7 |
| 13 | `reproducible` | `expect.reproducible` (its per-leaf form is step 40) | `names.md`, G7 |
| 14 | `modelDerived`, `runDependent`, `profileCarrying` | `dependsOn: { model, run, profile }` | `names.md`, G6 |
| 15 | `parts`, `ordered` on an agent node | `prompt.parts`, `prompt.ordered`. Step 45 later moves `prompt.ordered` into `prompt.markers` | `names.md`, G4; `macros-round.md`, M10 and M18 |
| 16 | `"onInvalid": "retry"` or `"fail"` | `"onInvalid": { "action": "retry" or "fail", "sentence": true }` | `names.md`, ruling 25 and "What the migration writes" |
| 17 | `"failIfEmpty": null` | `"onEmpty": { "action": "accept", "sentence": false }` | `names.md`, "What the migration writes" |
| 18 | `"failIfEmpty": "<text>"` | `"onEmpty": { "action": "fail", "sentence": "<text>" }` | the same |
| 19 | a deliverable's `"whenEmpty": "release"` | `"onEmpty": { "action": "release", "sentence": false }` | the same |
| 20 | a deliverable's `"whenEmpty": "hold"` or `"fail"` | `"onEmpty": { "action": "hold" or "fail", "sentence": true }` | the same |
| 21 | an input's `required`, `channel` | `entry.required`, `source.channel` | `names.md`, H11 |
| 22 | the channel value `ambient-note` | `ambient_note` | `names.md`, ruling 24; `package-questions.md`, P11 |
| 23 | a deliverables folder's `delivery` (a list) and `bundle` | `delivery: { kinds, bundle }` | `names.md`, H4 |
| 24 | a renderer's `input` | `accepts` | `names.md`, H5 |
| 25 | a read of `isSnomedConcept` or `isActive` in `concept_list` | `is_snomed_concept`, `is_active`, with one notice for each package | `names.md`, rulings 18 and 23 |
| 26 | a read of a labelled choice's title, `input.<id>.title` or `node.<id>.title` | `input.<id>.value.title`, `node.<id>.value.title`. No fixture has the old read | `names.md`, H32 |
| 27 | a read of `label` on an element of a loop's `.items` | `title` | `names.md`, H23, read with ruling 3; `design-rulings.md`, R143 |

Step 27 follows from H23 and ruling 3, and is ruled a step of its own, reported in the
renames line (`design-rulings.md`, R143).

- **Step 15 writes `prompt.ordered`, and step 45 owns the move into `markers`.** The names
  round put the three prompt members in one struct, `prompt: { format, parts, ordered }`
  (`names.md`, G4). The macros round then moved `ordered` into `markers` "from beside `format`
  and `parts`", and ruled that `markers` is built in slice 5's placements plan
  (`macros-round.md`, M10 and M18). So the renames plan writes G4's shape, and `ordered` moves
  a second time in slice 5. A16's "written once with the final names" does not hold for this
  one member.
- **Three structs are filled by more than one plan.** After the renames plan `prompt` holds
  `parts` and `ordered`; slice 2 adds `format` (step 44); slice 5 replaces `ordered` with
  `markers` (step 45). After the renames plan `entry` holds `required` alone (step 21);
  slice 1 adds `"default": null` (step 31). **Ruled:** no placeholder is written. Each
  plan's reader requires exactly the members built so far (`design-rulings.md`, R168).

### 4.3 `title` everywhere

| # | Step | Kind | Reports | Built in | Ruling |
|---|---|---|---|---|---|
| 28 | `"title": ""` is written wherever a title is now required and none existed: every `index.json`, every format file and each field in it (a field is a property of an object, at any depth; an array's `items` schema and a `$defs` entry need none: `open-decisions-proposals.md`, E7), every test file, and a folder item with no named field (step 29) | Mechanical | not ruled | the renames plan | `names.md`, H15, H18, H19 and H22 |
| 29 | A snippet folder item's header becomes `{ "title": …, "value": { … } }`: its fields move under `value` (part 01 § 13.3). The field that a loop's `itemLabel` named is copied into the item's `title`, and the field stays in place under `value` | Mechanical | not ruled | the renames plan | `names.md`, H21 and H22 |
| 29a | For each loop whose `.content` is read, one `rendered` node is added after the loop. The loop, its body and its `returns` are left alone. The node's body goes over the loop's `.items` and writes, for each item, `## ` and the heading, a blank line, then the item's text (the element's `content`). The heading is the element's `item.value.<field>`, where `<field>` is the field the loop's `itemLabel` named. Where `itemLabel` named none, or the item is a folder's, the heading is the element's `title`. Every reader of the loop's `.content` is pointed at the new node's `.content`. Not tried on a package The node's id is the loop's id with `_text` (a hand edit if taken), and it carries the loop's own `if`. **Ruled 2026-12-28 (R967):** where the loop carries an `if` (at 31 only step 54's unwrap writes one), the node's `if` is the loop's `if` joined by `and` with the test that the loop completed, so the node is guarded as any reader of a node that may not run; the template check is not changed to exempt it (`../plan-24-flow-node-if.md`, D8) | Mechanical | one notice for each node added, naming it and the number of reads moved to it | the renames plan, before step 30 removes `itemLabel` | `design-rulings.md`, R1, R99 and R163 |
| 29b | Where two loops over one snippet folder have `itemLabel`s that name different fields, step 29 copies neither field. The rewriter writes `"title": ""` on each item of that folder. Each loop's heading node (step 29a) reads the element's `item.value.<the field that loop named>`, not its `title`, so each heading is the one step 29a writes for that field. The agent then chooses each item's `title` and records the choice | Hand edit | a notice that names the folder, the two loops and the two fields | not ruled (§ 14.1) | `open-decisions-proposals.md`, E84; `names.md`, H22; `design-rulings.md`, R1 |
| 30 | `itemLabel` is removed from every loop, after steps 29, 29a and 29b have read it | Mechanical | each loop over data whose `itemLabel` named a field is listed, saying its items are now numbered | the renames plan | `names.md`, H16 and H31 |

- **Steps 29, 29a and 29b must run before step 30:** each reads `itemLabel` (`audit.md`,
  round A, point 4; `design-rulings.md`, R1).
- **Step 29b: until the edit, the rail names that folder's items by the loop's title and
  position** (`open-decisions-proposals.md`, E84). Not checked: 0 of 25 fixtures have the case. 17 loops run
  over 12 snippet folders, 4 folders have more than one loop, and every one of the 17 names
  `title`. `""` is a valid `title`, so the package publishes before the edit is made. Publish
  reads only the package and never the notices, so this hand edit is tracked by the
  migration's report alone (`design-rulings.md`, R120). A like case is not covered: one loop
  names a field and another over the same folder has `itemLabel: null`; after the copy the
  second loop's heading would change from the position name to the title. No fixture has it.
- **Why step 29a:** at 32 a loop's `.content` writes no heading; at 31 it wrote
  `## <item name>` over each item (31 part 04 § 2.5). The added node writes the same heading, so
  no document changes (`design-rulings.md`, R1), with one exception, given below.
- **The heading node sits after the loop, not inside it.** The loop is left alone, so its
  `.value` and `.items` do not change, and a reader of those gets no heading. Only the readers
  of `.content` are pointed at the new node. This replaces R1's "a node inside the loop ...
  that is the loop's `returns`" for the migration: as the loop's `returns`, the node would
  have put each heading into `.value` and into every `.items` element too
  (`design-rulings.md`, R99). Counted in `migrated/` without the hand edits: of 41 fixture
  loops whose `.content` is read, 3 are also read by `.value` or `.items`
  (`design-rulings.md`, "Three high findings of the review"). **Not tried on a package.**
- **The exception to "no document changes".** At 31 the heading was the
  item's name: the field trimmed, cut to 120 characters and ended "…" when longer, or the
  position name where the field was empty after trimming (31 part 04 § 2.7;
  `src/Consultologist.PackageFormat/V31/Run/PlanRunner.Loops.cs`). The added node writes the
  field as it is. So a heading changes where the field is empty, is padded with spaces or is
  longer than 120 characters. Not checked: whether any fixture has such a value. Counted with
  hand edits applied: 6 loops over
  data named by a data field, 16 unnamed loops over data and 17 folder loops have their
  `.content` read by a deliverable (`design-rulings.md`, "Found while preparing the round"). Counted again on 2026-12-25 for the renames plan, over all loops and not only those a deliverable reads: 41 loops in the 25 fixtures, 7 over data naming a field (6 `title`, 1 `heading`), 17 unnamed over data and 17 over a folder; in the 22 that publish, 6, 14 and 15. Reconciled by script the same day: 41 is every `for` loop; R163's 40 missed the `test` fixture, whose root is one level down; and of the 41, 38 are read in a deliverable's own file (6, 15, 17), so the 39 above could not be reproduced (`design-rulings.md`, "What was read for the renames plan").
- **A loop over data loses its drawn names.** Its items are named by the loop's `title` and
  their position. The rail, progress, History and the record show "Section 2" where they showed
  a name drawn from the data for the first week (`names.md`, H16 and H30). The heading in a
  document does not change, since step 29a's node writes it (`design-rulings.md`, R1), but for
  the empty, padded or long field of "Why step 29a".
- **A loop over another loop's `.items` keeps its names.** Each item is named by that element's
  `title`, which is the production item's name, so a check loop that wrote
  `"itemLabel": "label"` at 31 is not numbered (`design-rulings.md`, R22; step 27).
- **A loop over a snippet folder keeps its names,** now from each file's own `title`
  (`names.md`, H16).
- **An empty `title` shows the thing's id** (part 01 § 3.1), so a migrated index, format or
  field is shown by its id until its author writes a title.

### 4.4 Inputs and formats

| # | Step | Kind | Reports | Built in | Ruling |
|---|---|---|---|---|---|
| 31 | Every input gets `"entry": { "required": <31's value>, "default": null }` | Mechanical | not ruled | slice 1 (#1456) | `migration-round.md`, A11 |
| 32 | A per-run macro choice (31's optional boolean) becomes a required boolean with a default: `false` where its macro's `if` was `=== true`, `true` where it was `!== false`. The macro's condition becomes a plain read: the comparison is replaced by the bare read, `{ "var": "input.<id>.value" }`, and inside an `and` only that term changes | Mechanical | not ruled | slice 1 (#1456) | `input-kinds.md`, § The input declaration; `migration-round.md`, A11; `open-decisions-proposals.md`, E82 |
| 32a | A snippet's `if` that reads a macro-choice input in the same form is rewritten the same way | Mechanical | not ruled | not ruled; step 32 is slice 1's | `open-decisions-proposals.md`, E82 |
| 32b | Any other optional boolean stays optional, with `"default": null` (step 31) | Mechanical (nothing changes) | a notice where a macro reads it in another form | not ruled; step 32 is slice 1's | `open-decisions-proposals.md`, E82 |
| 33a | A text-format input, other than one with `channel: transcript`, which step 34 changes, gets `"extract": { "format": <its own format>, "ocr": true }` in `source`; on a list input `format` names the element's format | Mechanical | not ruled | slice 1 (#1442) | `input-kinds.md`, § Extraction; `package-questions.md`, P15 and P16 |
| 33b | An input that is not text, and that step 34 does not change, gets `"extract": null` | Mechanical | not ruled | slice 1 | `migration-round.md`, A11 |
| 33c | A text input with `channel: image` gets `"extract": { "format": <its own format>, "ocr": true }`, and its `channel` becomes `null`. The channel value `image` does not exist at 32 (part 01 § 5.2) | Mechanical | not ruled | slice 1 | `input-kinds.md`, § Extraction; `design-rulings.md`, R5 |
| 33d | The input whose id is `consult_draft` gets `"channel": "email_body"`, when it is a text input and its channel is `null`. Where it is not a text input, or holds another channel, no channel is written. The channel tested is the 31 package's, before step 33c or step 34 writes `null` | Mechanical | where no channel is written, a notice that the package no longer takes an email's body | not ruled; steps 33a to 33c are slice 1's | `open-decisions-proposals.md`, E83; `migration-round.md`, A11; `package-questions.md`, P13 |
| 34 | An input with `channel: transcript` becomes a `transcript` input, with `"extract": { "format": "transcript", "ocr": false }` and `"channel": null`. A `computed` node is added that flattens it, and the package's reads are pointed at that node | Mechanical | a notice naming the node, `<input id>_text`; a hand edit if that id is taken | slice 1 (#1432) | `input-kinds.md`, § Transcripts; `design-rulings.md`, R5 and R150 |
| 35 | Each distinct inline format in a package becomes one format file, and each `format` member names it. The rewriter names each file by rule, from the id of the input or node that holds the format; a name already taken gets a suffix | Mechanical | each name, as a notice | slice 2 (#1426) | `formats.md`, #1426; `design-rulings.md`, R28 |
| 35a | A 31 `if` or `case` node whose `format` is an inline union gets a format file, `formats/<id>.json`, with `anyOf` at its root and one branch for each format a body returns. The node's `format` names it. The rewriter names the file from the node's id | Mechanical | a notice | not ruled; step 35 is slice 2's | `open-decisions-proposals.md`, E57; `formats.md`, #1426; `design-rulings.md`, R28 |
| 35b | In a package that has a check loop, the inline list of `check_result` becomes one format file, made once for the package and named by rule. Every check loop of the package names it. The fixed name is `check_results` | Mechanical | as step 35 | not ruled; step 35 is slice 2's | `open-decisions-proposals.md`, E64; `formats.md`, #1426; `design-rulings.md`, R28 and R81 |
| 36 | `markdown_block` and `markdown_inline` become `{ "$ref": "markdown", "x-layout": "block" }` and `{ …, "x-layout": "inline" }` wherever a format is written; `x-markdown` in a format file becomes `x-layout` | Mechanical | not ruled | slice 2 (#1545); slice 1 uses the mechanism, and which slice builds it is settled when the converter plan is written (`triage.md`) | `input-kinds.md`, § Text formats |
| 37 | Each bare `judgement` becomes `{ "$ref": "judgement", "x-evidence": "none" }`. The node stays `generated`, so no node gains a grounding claim it has not shown | Mechanical | not ruled | slice 2 | `producers.md`, round 2 |
| 37a | Every format file's `$schema` is rewritten to `urn:consultologist:spec:32:dialect`. The built-in format ids move to `spec:32` in the same step | Mechanical | no notice | the first plan that changes the dialect, not the scaffold | `open-decisions-proposals.md`, E5; `plan-01-scaffold.md`, D6 |

- **Step 32 keeps what 31 did at two doors and changes one.** Create shows the default filled
  in. At the email door a required input left out takes its default
  (`package-questions.md`, P10). A direct caller must now send every required input, so a
  caller that left a macro choice out at 31 is refused at 32 (`package-questions.md`, P10).
- **How step 32 tells a macro choice.** An input is a macro choice when it is an optional
  `boolean`, a macro's or macro folder's `if` reads it, and every read of it in the package is
  `=== true`, or every read is `!== false` (`open-decisions-proposals.md`, E82). § 6.3 has an example.
  Not checked: 14 optional boolean inputs in 8 fixtures. 6 are macro choices by this test (4
  read as `!== false`, 2 as `=== true`); 2 of the 6 are in packages rewritten by hand, and the
  other 4 are each also read by a snippet's `if` in the same form (step 32a). 2 are read by a
  macro as `!== true`, both in packages rewritten by hand, 5 only by a node's `if`, and 1 by
  nothing that was found. Whether 32's checker accepts a bare boolean read as a condition was
  read in one line of part 03 only ("must type as a boolean"). R65 says a macro choice's `if`
  is a bare read of a required boolean that is never `null`; the bare read is refused only on
  a `judgement`'s `answer`, and the two cases differ on purpose (`design-rulings.md`, R65).
- **Why step 33d:** at 31 an email's body fills the input named `consult_draft`. At 32 it
  fills only an input whose channel is `email_body` (`package-questions.md`, P12 and P13). The
  step keeps what 31 did for the sender; the input now says in the package what 31's engine
  did by its name (`open-decisions-proposals.md`, E83). After steps 33a and 33d, the input's
  `source` alone being shown:

  ```json
  { "consult_draft": { "source": { "channel": "email_body",
      "extract": { "format": { "$ref": "markdown", "x-layout": "block" }, "ocr": true } } } }
  ```

  Not checked: all 25 fixtures have an input named `consult_draft`, each with `channel: null`.
  In 24 it is `markdown_block`. In `test/general` it is a list of `markdown_block`, which
  P13's "text input" does not clearly cover, so that one gets the notice. What 31 does with a
  body for a list input was not read in the code.
- **Step 33a does not keep exactly what 31 took.** A text input refuses a transcript file at
  32, and the file kinds beyond the kinds table follow P18 (`input-kinds.md`, § Extraction, the
  amendment; `package-questions.md`, P18).
- **Step 33a makes every migrated text input model-derived.** It writes `"ocr": true`, and an
  input that accepts OCR is model-derived (`design-rulings.md`, R50). So a `computed` node
  that reads such an input directly is recorded `dependsOn.model: true` (step 46). An author
  who wants `false` writes `"ocr": false` on that input; where the extraction gives
  Markdown, the input stays model-derived whatever `ocr` says (R110). Agent nodes are model-derived
  already; choices, numbers and dates are not text inputs (`design-rulings.md`, R62).
  Counted 2026-12-23: no `computed` node in the 22 fixtures that publish reads a text input
  directly.
- **Step 34's text may differ from 31's.** The library that reads the files decodes entities
  early, and the flattened text is pinned by new goldens (`input-kinds.md`, § Transcripts).
  `transcript_text` writes `\r\n` between turns, as every stored text
  (`design-rulings.md`, R14). The operation's name stays `transcript_text`. It is a custom
  operation with a version (`1.0.0`), pinned in `lock.json` and listed in
  `requires.operations` when used, so a package that step 34 changes lists it
  (`open-decisions-proposals.md`, E10).
- **Step 35's sentence is "one format file for each distinct inline shape in a package"**
  (`formats.md`, #1426). How one shape used by several inputs is handled is left to the plan
  (`formats.md`, "Left to the plan").
- **Step 35 is not a hand edit.** Publish does not wait for an agent, and the author may change
  a name afterwards (`design-rulings.md`, R28, which narrows A1 for this step and step 49;
  `formats.md`, #1426).
- **Step 35a: the union moves from the node's `format` member into a format file.** Where
  every body returns one format, the node names that format and no file is needed
  (`open-decisions-proposals.md`, E57). The file, for a made-up node:

  ```json
  { "$schema": "urn:consultologist:spec:32:dialect", "title": "",
    "anyOf": [ { "$ref": "plaintext" }, { "$ref": "classification" } ] }
  ```

  The title is `""`: the rewriter makes up no title (§ 1.3; step 28; `names.md`, H22). E57's
  own example shows "Note or class", which is what an author would write. The dialect id is
  step 37a's. Not checked: how many fixture `if` or `case` nodes have bodies
  of different formats; `formats.md` found that all 169 nodes name their format, which
  suggests none. Whether a branch of the `anyOf` may be a narrowed reference; E57 assumes yes.
- **Step 35b: no built-in list of `check_result` is added.** The file is in each package that
  has a check loop (`open-decisions-proposals.md`, E64):

  ```json
  { "$schema": "urn:consultologist:spec:32:dialect", "title": "",
    "type": "array", "items": { "$ref": "check_result" } }
  ```

  The title is `""`, as on every format file the rewriter makes (§ 1.3; step 28; `names.md`,
  H22). E64's own example shows "Check results", and part 07 § 1.6 writes that title in a
  package an author wrote. The file's name is fixed by ruling (R81); no ruling gives it a
  fixed title. Step 35 names a file from the id of the input or node that holds the format;
  this file is
  shared by several loops, so it has the fixed name. Not checked: how many fixture packages
  have a check loop.
- **Step 37a: the dialect's id at 32 is `urn:consultologist:spec:32:dialect`.** The scaffold
  keeps 31's dialect and built-in format ids until a plan changes the dialect, and 32 changes
  it (`plan-01-scaffold.md`, D6; `open-decisions-proposals.md`, E5). Not checked: which plan is the
  first to change the dialect; E5 takes it to be the renames plan, where `title` becomes
  required. The scaffold plan's open question on two lineages registering one dialect id
  would fall away; not tested.
- **Step 35 reaches more than inputs.** See § 14.3: `formats.md` found inline formats only on
  inputs, and the fixtures hold them on flow nodes too.
- **The inline layout's description changes,** and no migrated package uses the inline format,
  so none sends different words for it (`formats.md`, #1522).

### 4.5 Nodes, checks and deliverables

| # | Step | Kind | Reports | Built in | Ruling |
|---|---|---|---|---|---|
| 38 | Every flow node gets `"if": null`; every node gets `"alwaysRun": null`. A check and a check loop get no `alwaysRun` (`design-rulings.md`, R47 and R63) | Mechanical | not ruled | slice 4 (#1592, #1547) | `migration-round.md`, A11 |
| 39 | Every agent node gets `using`, from the 31 bindings, with no approval step: each format has exactly one agent there. The name written is the 31 agent's name in snake_case (`judgement`, `classification`, `concept_extraction`, `custom_json`), and `text_writer` for 31's `test-json`; R82's check is answered by R134 | Mechanical | not ruled | slice 2 (#1586) | `producers.md`, round 10; `design-rulings.md`, R29, R56 and R82 |
| 40 | `expect.reproducible` takes its per-leaf form on an object format: an object that names every leaf, a nested leaf by its path, a list as one leaf. On an agent node, a classifier included: the node's 31 value on every leaf. On a `computed` or `rendered` node, a check included: every leaf `true` | Mechanical | one line with the count of nodes changed | slice 3, with the per-leaf record (R169) | `migration-round.md`, A11; `producers.md`, round 7; `design-rulings.md`, R2 |
| 41 | `"reads": {}` is written in `expect` on every node, check and deliverable. A deliverable's `expect` holds `reads` alone | Mechanical | not ruled | slice 2 (#1478) | `migration-round.md`, A11; `names.md`, G16 |
| 42 | Every `computed` and `call` node gets `"onEmpty": { "action": "accept", "sentence": false }`. A check gets none: it is a `computed` leaf that carries no `onEmpty` (part 07 § 1.2) | Mechanical | not ruled; `../plan-20-list-operations.md` reports nothing, as its own choice (D14) | slice 2, area 11 (`design-rulings.md`, R583; first written as slice 3, #1593) | `migration-round.md`, A11; `design-rulings.md`, R47 |
| 43 | Every agent node gets `"onFailure": { "action": "retry", "sentence": true }` | Mechanical | not ruled | the renames plan (the names round, #1595) | `names.md`, G22 |
| 44 | Every agent node gets `"format": "plaintext"` in `prompt` | Mechanical | not ruled | slice 2 (#1546) | `formats.md`, #1546 |
| 45 | Every agent node gets `"markers": { "ordered": <the node's value today>, "sentence": true }` in `prompt`. The value is read from `prompt.ordered`, where step 15 put it, and that member is removed | Mechanical | not ruled | slice 5, the placements plan | `macros-round.md`, M10, M17 and M18 |
| 46 | The formatter's derived members are written: `dependsOn`, and `expect.reproducible` on every kind but `agent` (and `detect`). **Since R481 and R602 step 46 is the whole formatter:** the stored form's layout and the rule rewrites as well as the derived members (`../plan-21-formatter.md`, D10) | Mechanical | not ruled; `../plan-21-formatter.md` reports nothing, as its own choice (D10) | slice 2 (the formatter, P42) | `migration-round.md`, A18; `producers.md`, round 11; `package-questions.md`, P42 |
| 47 | A classifier node that stays a node gets its `question`, split out of its body by the agent | Hand edit | the choice, in the notice | slice 3 (#1416) | `producers.md`, round 8, as amended; `migration-round.md`, A2 and A10; `design-rulings.md`, R29 |
| 47a | **Withdrawn** (`design-rulings.md`, R98) | | | | |
| 47b | Before the hand edit of step 47 or step 52, the rewriter writes `"question": []` and leaves the body as it was, with the question still on its last line. It does not take the body's last line by rule | Mechanical | a notice that names the file and the member | not ruled; step 47 is slice 3's and step 52 is slice 4's | `open-decisions-proposals.md`, E80; `migration-round.md`, A2; `producers.md`, round 8 |

- **Step 39's map to the catalogue's names** (`design-rulings.md`, R56 and R82):

  | 31 agent | The name step 39 writes in `using` |
  |---|---|
  | `test-json` | `text_writer` |
  | `judgement` | `judgement` |
  | `classification` | `classification` |
  | `concept-extraction` | `concept_extraction` |
  | `custom-json` | `custom_json` |

  The 31 spellings are as part 04 § 12 gives them; the 31 bindings were read on
  2026-12-23 and hold these five names (`design-rulings.md`, "The four checks").
- **The agent `test_json` is renamed `text_writer`, in the renames plan.** R82's check is
  made: the catalogue name need not equal the deployed name, since each entry holds its
  deployed name in a member of its own, so step 39 writes `text_writer`
  (`design-rulings.md`, R82 and R134).
- **Publish checks each `using` that step 39 writes against the 32 entry's own members.** The
  entry must list the node's producer in `producers`, and the node's format in `formats`, or
  carry `"anyPackageFormat": true` for a package's own format, as `custom_json` does
  (`design-rulings.md`, R72; part 04 §§ 3.1 and 3.3). Step 39 itself reads no 32 entry: it
  maps the name. Not ruled: which producers and formats each of the five entries declares
  (part 04 § 3.3), so whether every mapped node passes that check is not shown. **Ruled
  2026-12-25:** `design-rulings.md`, R236; part 04 § 3.3. Whether every mapped node passes is
  still not shown.
- **Step 46 writes `dependsOn.model: true` on a `computed` node that reads a migrated text
  input directly.** Step 33a wrote `"ocr": true` on every text input, so each is model-derived
  (`design-rulings.md`, R50 and R62; § 4.4). The author's way out is `"ocr": false` on the
  input, except where the extraction gives Markdown (R110). An agent node is model-derived already, and a choice, a number or a date is not a
  text input, so nothing changes for them (`design-rulings.md`, R62). Counted 2026-12-23: none in the
  22 fixtures that publish.
- **Step 47a is withdrawn.** It added `pdf` to a folder listing `email` without it. 31's
  `email` kind already sends a link-only message and never reads the document password; only
  `pdf` attaches (read in `src/Consultologist.Api/V31/DeliveryChannels.cs`). So a folder's
  `delivery.kinds` is carried over as it is (`design-rulings.md`, R98; part 07 § 3.2).
- **Step 44 does not keep the prompt's bytes.** They change at 32 through numbered markers,
  the marker sentence and line endings (`formats.md`, #1546, the amendment).
- **Step 47 covers every classifier, as part 01 § 7.2 defines one,** that step 51 does not move: a
  `judgement` node something else also reads, and a node on a package's own format with a
  closed leaf (`package-questions.md`, P1). Not counted: classifier nodes other than
  `judgement` nodes.
- **Step 47b leaves an empty member where 31 left an empty last line in the body.** Publish
  refuses the empty question, so the package is refused until the edit is made
  (`open-decisions-proposals.md`, E80). Not checked: by E80's count the rewriter meets 10 such questions in
  the fixtures: 3 `judgement` nodes that step 51 moves (`test/general`, `edge-missing-marker`,
  `edge-unruled-whitespace`; counted before R118, and not counted again against its two
  conditions), and 7 agent nodes on a package's own flat format with a closed
  leaf, which are classifiers under P1 (step 47). An eighth such node and 6 more `judgement`
  nodes are in the three packages rewritten by hand. The 8 were found by reading the format
  files, not with the checker. Whether the schema accepts `[]` on read is for the plan.
- **A node whose agent has a tool is refused `true` on any leaf** (`package-questions.md`,
  P28). Step 40 copies 31's value, and 31 writes `false` on every agent node (31 part 10
  § 1.2), so the step cannot break that rule.

### 4.6 Prompts, placements and macros

| # | Step | Kind | Reports | Built in | Ruling |
|---|---|---|---|---|---|
| 48 | Each bare `{{ macro.<id> }}` becomes `{{ macro.<id>.instruction }}`, and each bare `{{ part.<id> }}` becomes `{{ part.<id>.text }}`, block form kept | Mechanical | not ruled | slice 5, the placements plan | `macros-round.md`, "Following from M2 and M9" |
| 49 | The 30-to-31 migration's wording on how to write a marker is removed from each macro's `instruction` where it is found; the rest is kept. Wording an author changed is left | Mechanical | each file, as a notice; and each file left because its wording was changed. **Ruled 2026-12-26 and 2026-12-27** (`design-rulings.md`, R664, R897): the notice for every instruction the step changes carries the warning "If this instruction tells the model to write nothing in some case, the reply will be refused in that case, or the macro's text is placed although the condition is false: a macro that is offered must have its marker in the reply. Decide whether the macro is offered with its `if` or its question." (`../plan-29-marker-sentences.md`) | slice 5, the placements plan | `macros-round.md`, M16; `design-rulings.md`, R28 |
| 50 | Every macro gets `"classifier": null`, unless step 51 moves a classifier in | Mechanical | not ruled | slice 4 (#1534) | `migration-round.md`, A11 |

- **Why step 49:** the sentence on how to write a marker is the node's at 32 and is added once
  for each prompt, so a copy in each instruction would say it twice
  (`macros-round.md`, M4 and M7).
- **An instruction keeps its own marker,** `{{~ macro.<id>.content }}`, unchanged. The model
  now sees it numbered (`placements.md`, "Numbers").

### 4.7 Classifiers moved into macros

| # | Step | Kind | Reports | Built in | Ruling |
|---|---|---|---|---|---|
| 51 | A hand-wired classifier whose only reader is one macro's `if`, where that `if` reads no other classifier (step 53a), is moved into that macro's `classifier` struct (part 01 § 12.1), with its body unchanged. The classifier node is removed. The read of its answer is removed from the macro's `if`; whatever else the `if` tests stays. The move is made only where the `if` reads the answer as `=== true`, alone or as a term of an `and`, and only when the node's own `if` is `null` and the node sits beside the one node that places the macro (see below). Otherwise it stays a node, with a notice | Mechanical | a notice to the author | slice 4 (#1534) | `gates.md`, ruling 14; `migration-round.md`, A2; `design-rulings.md`, R118 **Ruled 2026-12-28 (R950):** the step re-keys every earlier notice of the run whose file is the node it removes to the macro's file and the struct's path (`../plan-26-generated-classifier.md`) |
| 51a | The `classifier` struct that step 51 makes gets `onEmpty` and `prompt`, with the values that keep 31: `onEmpty` from the node's `failIfEmpty`, as steps 17 and 18 write it (`null` becomes `accept`); `prompt.format: "plaintext"`, `prompt.parts` with the node's own parts, carried over as they are, and `prompt.markers` with the node's `ordered` and `"sentence": true`. Its `expect` gets `"reads": {}`. **Corrected 2026-12-27** (`design-rulings.md`, R651): step 51a carries `parts` and `ordered`; `prompt.format` is written by step 44 and `prompt.markers` by step 45, on a struct as on a node (`../plan-27-placement-forms.md`, `../plan-29-marker-sentences.md`) | Mechanical | not ruled | not ruled; step 51 is slice 4's | `design-rulings.md`, R68 and R103; `open-decisions-proposals.md`, E40 |
| 52 | The moved classifier's `question` is written by the agent | Hand edit | the choice, in the notice | slice 4 | `migration-round.md`, A2 and A10 |
| 53 | A classifier that something else also reads is left as a node | Mechanical (nothing changes) | a notice | slice 4 | `gates.md`, ruling 14 |
| 53a | Where a macro's `if` reads more than one hand-wired classifier, the rewriter moves none of them. Each classifier stays a node and gets its `question` by step 47. The macro keeps `"classifier": null`, and its `if` keeps every read | Mechanical (nothing changes) | one notice that names the macro and the classifiers | not ruled; steps 51 to 53 are slice 4's | `open-decisions-proposals.md`, E46; `gates.md`, rulings 14 and 16; `migration-round.md`, A12 |

- **Step 51 moves a classifier only where the move keeps when the macro is offered.** A
  generated classifier offers its macro on a yes, and an answer of `null` leaves it unoffered
  (part 01 § 12.1). So the read that is removed must be `=== true` (after step 57 has
  rewritten `!== false`), and it must be the whole `if` or one term of an `and` at its top.
  Removing a read of `=== false`, which step 57a itself writes, would offer the macro on a
  yes where 31 offered it on a no. Removing a read inside an `or` would turn "either" into
  "both". Neither has an exact equivalent, so the rewriter moves nothing there: the
  classifier stays a node with a notice and gets its `question` by step 47, as in steps 53
  and 53a (`migration-round.md`, A12). Counted in the review of 2026-12-22
  (`design-review/3-delivery-record-migration.md`, F3): all 11 reads of a `judgement`'s
  answer in the fixtures are `=== true` (counted again 2027-01-02 in the fifth read: 9, all
  in a macro's `if`). Not counted: reads inside an `or`.
- **Step 51 moves a classifier only when the node's own `if` is `null` and it sits beside the
  one node that places the macro** (`design-rulings.md`, R118). The struct has no `if`, and
  the macro's own `if` gates its classifier (part 01 § 12.1), so a node's `if` would have
  nowhere to go. A generated classifier is asked once in each node that places the macro, and
  once for each item inside a loop, so a classifier that sat elsewhere, or a macro that two
  nodes place, would turn one call into several. In every such case the classifier stays a
  node, with a notice, and gets its `question` by step 47, as in steps 53 and 53a. The
  node's `if` is never joined into the macro's `if`. **A macro whose marker sits in a
  snippet is such a case too:** no node places it directly, and the rewriter follows no
  snippet (`design-rulings.md`, R135). **Counted on 2026-12-23:** the migrated fixtures
  hold nine macros gated by a hand-wired classifier, not eight. Six move (`follow_up` in two
  `edge-` packages; `red_flags` and `safety_net` in `example-macros` and in
  `example-macros-warnings`). Three stay: `letrozole_prescription_text` in `test/general`,
  whose classifier has an `if`, and `house_style` in the two example packages, placed in a
  snippet.
- **Why step 51a:** a macro's `classifier` struct has what a hand-written classifier node has:
  the eight members of P2, and `onEmpty` and the whole `prompt` (`format`, `parts`, `markers`).
  The migration writes the values that keep 31 (`design-rulings.md`, R68). `markers` never
  acts on a classifier, so the member has no effect there. `"reads": {}` is E40's; R68 names
  `onEmpty` and `prompt` (`open-decisions-proposals.md`, E40). The migration carries
  the node's parts over into `prompt.parts`: a macro's `classifier` may have parts and place
  them in its body, as any agent node, so the moved body's part placements still hold
  (`design-rulings.md`, R103, which withdraws R77). Not checked: all 9 `judgement`
  nodes in the fixtures have `"failIfEmpty": null` and `"ordered": false`, so no fixture has a
  sentence to carry over. § 6.4 has an example.
- **The text the classifier reads does not change,** since its body moves unchanged. The gates
  round's notice, that a generated classifier "reads what the placing node reads", no longer
  holds (`gates.md`, ruling 14, the amendment; `package-questions.md`, P7).
- **A 31 classifier has no `question` member to move.** The 30-to-31 migration asked for the
  question "on the prompt's last line" (31 part 10 § 1.4, A10-077), so the agent splits it out
  of the body (`producers.md`, round 8, as amended).
- **Until step 52 is made, publish refuses the package** (`migration-round.md`, A1). It
  refuses because of what the package holds, not because a notice is open: an empty question
  is refused in any case (part 01 § 7.2), and an empty list is what the rewriter writes there
  first (step 47b; `open-decisions-proposals.md`, E80; `design-rulings.md`, R120).
- **Splitting the question out of the body changes no prompt.** The engine sends the body,
  then one blank line, then the question's lines, which is the text the three edited 31
  classifiers send today (`open-decisions-proposals.md`, E41; part 04 § 7.4). Not checked: 3 of the 9 fixture
  `judgement` nodes have a question, each after one blank line; the other 6 end with an empty
  question line, in the two packages that are rewritten by hand. Not decided: whether trailing
  blank lines of a body are trimmed before the join.
- **After step 53a the agent may split the macro into one for each placing node,** each with
  its own `classifier` and a shared snippet, and records that choice. A hand-written
  classifier node read by a macro's `if` stays allowed (`open-decisions-proposals.md`, E46;
  `migration-round.md`, A10). Not checked: 0 of 25 fixtures have the case. 9 macros read a
  `judgement` node's answer and each reads exactly one (counted again on 2026-12-23; the
  earlier count was 8). At 31 the case was itself a hand edit
  (A10-078), so a published 31 package has it only where the editor chose a condition.
- **The answers may still change.** At 32 `answer` may be `null`, which leaves the macro
  unoffered, and the question is placed after the body (`producers.md`, round 8;
  `package-questions.md`, "Following from these"). Not tried on a model.

### 4.8 Flow nodes and gates

| # | Step | Kind | Reports | Built in | Ruling |
|---|---|---|---|---|---|
| 54 | An `if` flow node with exactly one child and no `else` is unwrapped. The child moves up one level and keeps its id. Its `if` becomes the wrapper's decision, joined by `and` with any `if` it had. Every read of the wrapper, or of the child's old path, is rewritten to the child's new path. The wrapper's title and description are dropped | Mechanical | a notice naming each unwrap | slice 4 (#1592) | `gates.md`, ruling 4 and "The unwrap, in detail"; `migration-round.md`, A18 |
| 55 | Where the unwrapped child's id clashes with a sibling, the agent chooses a new id. **Ruled 2026-12-27** (`design-rulings.md`, R637): the unwrap is not made; the wrapper stays, with a hand-edit notice, and no new id is chosen (`../plan-24-flow-node-if.md`) | Hand edit | the notice that the wrapper stays | slice 4 | `gates.md`, "The unwrap, in detail"; `migration-round.md`, A1 |
| 56 | A node's `if` is removed only when it equals, in canonical form, the gate publish derives for that node at 32. Every other `if` stays as the author's own | Mechanical | one notice for every `if` on a node, removed or left | slice 4 (#1547) | `gates.md`, ruling 7; `design-rulings.md`, R144 |

- **An `if` flow node with an `else`, or with several children, stays** (`gates.md`, "The
  unwrap, in detail").
- **Step 55: publish reads only the package, never the notice** (`design-rulings.md`, R120).
  So whether a package with this hand edit open publishes depends only on what the rewriter
  wrote. **Not ruled:** what the rewriter writes before the agent chooses the new id; two
  nodes with one id cannot both be written. **Ruled 2026-12-26** (`design-rulings.md`,
  R637): nothing is chosen. An unwrap whose child's id clashes is not made, and the wrapper
  stays with a hand-edit notice.
- **Why step 56:** the 30-to-31 migration wrote its gates as ordinary `if`s, and the source
  carries no mark saying which they are (`gates.md`, "Read and counted"). At 32 publish
  derives each gate, so an equal written one says nothing.

### 4.9 Rules of 32 that a 31 package can break

**Where a 31 package breaks a rule of 32, the rewriter rewrites it when an exact equivalent
exists, and otherwise leaves a hand edit with a notice** (`migration-round.md`, A12).

| # | Rule broken | What the rewriter does | Kind | Built in | Ruling |
|---|---|---|---|---|---|
| 57 | `!== false` on a `judgement`'s answer, which 32 refuses | writes `=== true`; exact, since at 31 the answer is never `null` | Mechanical | slice 3 (#1416) | `migration-round.md`, A12; `producers.md`, round 8 |
| 57a | a bare `!` on a `judgement`'s answer, or `!== true` on it, which 32 refuses | writes `=== false`; exact, since at 31 the answer is never `null` | Mechanical | not ruled; step 57 is slice 3's | `design-rulings.md`, R65; `migration-round.md`, A12; **widened 2026-12-27** (R847): `!(answer === true)` is rewritten to `=== false` with a notice, and `missing` naming an answer is left, with a notice, since it has no exact equivalent; **R874:** `!(answer === false)` is rewritten to `=== true` with a notice, and `!` over `=== null` is left as a refusal **Stated 2026-12-28** (`../plan-23-classifiers-and-null.md`, after the fourth read): a rewrite that keeps the meaning (`!(answer === false)` to `=== true`) takes a plain "rewritten, same meaning" notice, a draft for the sitting; R616's sentence is for a rewrite to `=== false` |
| 57b | a bare read of a `judgement`'s answer, alone as a condition or as an operand of `and`, `or` or `!`, which 32 refuses | writes `=== true`; exact, since at 31 the answer is never `null` | Mechanical | not ruled; step 57 is slice 3's | `design-rulings.md`, R65; `open-decisions-proposals.md`, E1 |
| 57c | in a renderer's body, a bare test of a `judgement`'s answer: `{{ if value.answer }}` or `!= false`; `!value.answer` or `!= true` | writes `== true` for the first pair and `== false` for the second, with a notice for each; exact, since at 31 the answer is never `null` | Mechanical | slice 3, `../plan-23-classifiers-and-null.md` | `design-rulings.md`, R621, R770 **Stated 2026-12-28:** the bare test rewritten to `== true` takes the plain "rewritten, same meaning" notice, as 57a's |
| 57d | an object-format agent node with a 31 `failIfEmpty` sentence, which could never fire at 31 and is live at 32 (R623) | leaves it, with a notice on each such node | Mechanical (nothing changes) | slice 3, `../plan-23-classifiers-and-null.md` | `design-rulings.md`, R847; the number is given here. **Corrected 2026-12-27:** a `concept_list` agent node is left out, since step 39 replaces it (`../plan-23-classifiers-and-null.md`) |
| 57e | `=== false` on a `judgement`'s answer that the author wrote, and `== false` in a renderer's body. At 31 "could not tell" was `false`; at 32 it is `null`, so the test no longer holds for it | leaves it, with R616's notice on each | Mechanical (nothing changes) | slice 3, `../plan-23-classifiers-and-null.md` | `design-rulings.md`, R898; 57e is that plan's working number |
| 57f | any other read of a `judgement`'s answer that 32 refuses and no step rewrote (the answer read as a value, an `===` against something that is not a literal, `in`, the answer passed to a `boolean` parameter) | leaves it, with one notice on each, naming the file and the rule | Mechanical (nothing changes) | slice 3, `../plan-23-classifiers-and-null.md` | `design-rulings.md`, R898; 57f is that plan's working number **Ruled 2026-12-28 (R951):** it covers a renderer's body too |
| 63 | a folder deliverable that lists both `email` and `pdf`, which 32 refuses | takes `email` out, with a notice | Mechanical | slice 5, `../plan-36-publish-rules-and-empty.md` | `design-rulings.md`, R731, R770 |
| 58 | a node for which publish can derive no gate | leaves it, with a notice. The agent may then write `alwaysRun` with its reason, recorded in the notice | Hand edit | slice 4 | `migration-round.md`, A12; `design-rulings.md`, R16 |
| 58a | a node that nothing reads, which 32 refuses unless it carries `alwaysRun` with its reason | leaves it, with a notice. The agent may then write `alwaysRun` with its reason, recorded in the notice. Inside a `while` body `alwaysRun` is not accepted (R117); 31 already refuses such a node, so no migrated package has one | Hand edit | not ruled; step 58 is slice 4's | `design-rulings.md`, R53 and R16; `migration-round.md`, A12 |
| 59 | a derived gate over the bound of 1,000 expression nodes | leaves it, with a notice. The agent then makes the conditions smaller, or writes `alwaysRun` with its reason on the node, recorded in the notice | Hand edit | slice 4 | `migration-round.md`, A12; `gates.md`, ruling 8; `open-decisions-proposals.md`, E59; `design-rulings.md`, R16 |

- **Steps 57, 57a and 57b leave four forms on a `judgement`'s answer:** `=== true`,
  `=== false`, `=== null` and `!== null`, the only ones a rule may write at 32
  (`design-rulings.md`, R65). An example of step 57a, before and after:

  ```json
  { "before": { "!": [ { "var": "node.mentions_review.value.answer" } ] },
    "after": { "===": [ { "var": "node.mentions_review.value.answer" }, false ] } }
  ```

  A bare read that is the operand of a `!` is a bare `!`, and step 57a writes it. The steps
  act on the `judgement` format's `answer` only: a nullable boolean of any other format keeps
  the plain `null` rules, and a macro choice's bare read (step 32) is left as it is
  (`design-rulings.md`, R65; `open-decisions-proposals.md`, E1). Not counted: how many fixture
  rules use `!== true`, a bare `!` or a bare read of an answer.
- **Step 58 covers a per-item condition that reads anything other than `item.value` and values
  outside the loop:** a node inside the loop, `item.id`, `item.content`, `item.title` or any
  other member of `item`. Publish derives a `some` gate only when the per-item condition reads
  `item.value` and values outside the loop. Any other is refused, and `alwaysRun` is the way
  out (`design-rulings.md`, R15; `open-decisions-proposals.md`, E60).
  **Ruled 2026-12-24:** in a loop over a snippet folder a per-item condition may read `item.id`,
  and publish writes each item's id into the expanded gate as a constant. The refusal of
  `item.id` holds only for a loop over data; `item.content` stays refused in both
  (`design-rulings.md`, R202).
  **Ruled 2026-12-24:** a folder loop's condition may also read `item.title` and the fields of
  `item.value`, each written into the expanded gate as a constant (`design-rulings.md`, R208).
- **A reader inside nested loops is not a case of step 58.** Where the inner list is a field of
  the outer item, publish derives a `some` inside a `some`. Where the inner list is made by a
  node inside the outer loop, publish derives the coarser gate: the node outside is needed
  whenever the outer loop has at least one item. It refuses nothing and asks for no
  `alwaysRun`. This narrows gates ruling 9 for nested loops only, after P5
  (`design-rulings.md`, R69). E58's block proposed a refusal there; the ruling is the coarser
  gate. Neither fixture that nests loops has the case today.
- **The cases where the agent may write `alwaysRun` are a closed list,** and it is refused
  outside it: the reader inside a loop of step 58, the gate over the size bound of step 59,
  and the node that nothing reads of step 58a, a check loop excepted
  (`open-decisions-proposals.md`, E60 and E59; `design-rulings.md`, R53 and R63). A node read only by a
  `while` is not a case: its gate is the `while`'s need. A reader inside nested loops is not a
  case either: publish derives a gate for it and asks for no `alwaysRun`
  (`design-rulings.md`, R69). Nor is a node inside a function: gates are derived there as at
  the top level, from the readers inside it, and a `call` reads everything its `with` names
  (`design-rulings.md`, R70; `open-decisions-proposals.md`, E55). Not tried on any package: no
  fixture defines a function or has a `call`.
- **Step 59: a gate over the bound is a gate publish cannot derive,** since it may not keep it
  and never shortens it. Publish refuses the package, and the sentence names the two ways out
  (`open-decisions-proposals.md`, E59). Not checked: whether any fixture's derived gate comes near the bound.
  A12 lists the no-gate case and the over-bound case as two things, which can also be read as
  "the over-bound case is not a no-gate case".

- **Step 58a keeps what 31 did.** A node with `alwaysRun` runs on every job, as every node
  nothing reads did at 31. R53 widens gates ruling 10, which allowed `alwaysRun` only where no
  gate can be derived (`design-rulings.md`, R53). Counted 2026-12-23: none of the 184 nodes in
  the 22 fixtures that publish, so step 58a acts on no fixture.

Other rules a migrated package can break, with no step of their own. A12's general rule
covers them, and no ruling says which side of it each falls on (§ 14.1):

- **A `\n` literal in a rule** (`audit.md`, round A, point 7; `quick-rulings.md`, #1465).
  **Ruled 2026-12-24:** the rewriter writes `\r\n` for each `\n` in a rule's or a template's
  literal, as a mechanical step in the line-endings plan; a `matches` pattern it cannot rewrite
  exactly is a hand edit with a notice. The report also lists every rule that takes `size` of a
  text (`design-rulings.md`, R198 and R199).
  **Ruled 2026-12-24:** the rewrite of literals is step 59a, and the report's list of rules that
  take `size` of a text is step 59b (`design-rulings.md`, R209).
- **Date formatting on an account with no locale** (`audit.md`, the same point). Step 5 answers
  it for a migrated package, whose manifest fixes `en-CA`.
- **The file kinds accepted today** (`audit.md`, the same point). They are ruled since as P18,
  with no rewriter step.

### 4.10 Tests

| # | Step | Kind | Reports | Built in | Ruling |
|---|---|---|---|---|---|
| 60 | The one stored test of each package, `tests/migration_snapshot.json`, is made again at 32. It is made from a package that publishes, after its hand edits, and not inside `Migrate(files)` (see below) | Regenerated, after the hand edits | not ruled | first in the line-endings plan, then each plan that changes results on purpose (R153) | `migration-round.md`, A13 and A20 |
| 60a | Every test's `run` gets `"locale": "en-CA"` | Mechanical | not ruled | the locale's own plan in slice 1, after the converter (`design-rulings.md`, R200 and R210) | `design-rulings.md`, R55 and the note on R55 under R64 |

- **Step 60 is not a step the rewriter's function can do.** The snapshot is the result of a
  stubbed run: `outputs` generated from each node's format, and `expect` holding the hash of
  each prompt and deliverable (31 part 10 § 4). That needs a package that publishes and runs.
  `Migrate(files)` returns files and runs nothing, and a package with an open hand edit does
  not publish (step 47b leaves `"question": []`). At 31 it was a separate function, "what the
  operator runs once a package's hand edits are made": it published the package in memory,
  ran it offline and wrote the file, and a package that did not publish got no snapshot
  (`src/Consultologist.PackageFormat/WorkflowPackageMigration30To31.cs`, `Snapshot`). 32
  keeps that order: the hand edits first, then the snapshot.
- **The code that makes the stubs and writes the file is in the copy.** At 31 it is
  `Harness/OfflineStubs.cs`, `OfflineRun.cs` and `SnapshotTest.cs`. The scaffold leaves out
  five other files of `Harness/` and not these (`plan-01-scaffold.md`, D1). **Ruled:** a script
  of its own calls it at 32, since 31's caller is part of the 30-to-31 migration, which is
  not copied (`design-rulings.md`, R153).
- **Ruled:** a test an author wrote gets a hand-edit notice (`design-rulings.md`, R153). The
  rest of this bullet is why: such a test sits in a package migrated on request (§ 2). Only steps 28
  and 60a touch it. Nothing moves the keys of its `outputs` when step 51 removes a node or
  step 54 moves one, and nothing numbers the markers in its stubs. A13 says the rewriter
  migrates test files; A20 reads A13 as the snapshot only. No fixture has such a test.
- **Why step 60a:** at 32 `locale` is required in every test's `run`, which ends 31's
  `"run": {}` (`design-rulings.md`, R55 and the note on it; part 01 § 14.3).
- **Step 60a acts on no test an author wrote today.** No package in the fixtures has one
  (`audit.md`, fact 7). Each package's one stored test is the snapshot of step 60.
- **The stored test is a snapshot:** stubbed replies, and each prompt and deliverable pinned by
  hash. No package has a test an author wrote (`audit.md`, fact 7).
- **A13 ruled that the rewriter migrates in-package test files, with a hand edit wherever it
  cannot. A20 then ruled that A13 means regenerating that snapshot** (`migration-round.md`).
- **A stubbed reply holds the numbered marker,** since it stands for what a model wrote
  (`migration-round.md`, A13).
- **No tests are written for the packages** (`migration-round.md`, A20).

### 4.11 Work done by hand, outside the rewriter

| # | Work | Who | When | Ruling |
|---|---|---|---|---|
| 61 | The four concept nodes (`extract_patient_concepts`, `identify_problem`, `create_typical_trajectory`, `create_patient_trajectory`, in `general`, `test/general`, `example-two-documents` and `example-v12-constructs`) are rewritten as `detect`, `retrieve` and `computed` nodes | an agent, as content work | slice 2, after `retrieve` and `detect` | `migration-round.md`, A14; `producers.md`, round 9; `triage.md` |
| 62 | `example-macros`, `example-macros-warnings` and `example-nested-note` are rewritten for 32 | an agent, as content work; `example-nested-note`'s `max` values are 16 and 16 (R136), reported in the notice | slice 6, among the migration's last steps | `migration-round.md`, A21; `design-rulings.md`, R60 and R80 |

- **Step 61 is reviewed by reading one run on dev, with no match rate set**
  (`migration-round.md`, A14).
- **In step 62 the agent chooses the `max` of `example-nested-note`'s loops.** It starts from
  8 on the `sections` loop and 6 on `paragraphs`, takes the largest values that publish, and
  writes them in the notice. The owner is not asked first; A21's "not guessed" is changed
  (`design-rulings.md`, R80; § 3). **Since 2026-12-23 the values are 16 and 16**
  (`design-rulings.md`, R136).
- **Once the four nodes are replaced, `test_json` (31's `test-json`, renamed `text_writer`)
  loses its tool** as a new
  agent version, and the catalogue refuses any agent definition with tools
  (`producers.md`, round 9).
- **The `concept_extraction` agent is dropped from the catalogue in the slice that does
  step 61** (`design-rulings.md`, R56).

### 4.12 What changes for a migrated package with no step

These follow from the engine at 32, not from the rewriter. They are why no comparison with 31 is
asked for (§ 7).
**Ruled 2026-12-24:** each row is checked as R201 says: once for all packages, or as a line of
each package's reading list (`design-rulings.md`, R201; § 7).

| What changes | Ruling |
|---|---|
| Every prompt that places a macro shows the model a numbered marker, and ends with the marker sentence when a marker is offered | `placements.md`, "Consequence"; `macros-round.md`, M11 and M13 |
| Every stored hash changes with the line-ending switch | `quick-rulings.md`, #1465 |
| A blocked deliverable becomes releasable by the clinician | `review-delivery.md`, ruling 3 |
| An email's body fills only an input whose channel is `email_body`; an unnamed attachment is refused. Step 33d writes that channel on `consult_draft` where it can | `package-questions.md`, P12 to P14; `open-decisions-proposals.md`, E83 |
| A job is refused at its start when the deployment serves another model version than the package pinned, or another edition of a service | `package-questions.md`, P25; `design-rulings.md`, R224 |
| A document bound for Markdown goes through the converter | `input-kinds.md`, § The converter |
| An object-format deliverable can be empty, when every member is `null`, blank text or an empty list, and its `onEmpty` then acts. At 31 it was never empty, and `whenEmpty` had no effect on it | `package-questions.md`, P32; `design-rulings.md`, R24 |
| A macro whose condition lived only in its instruction's words ("If …; otherwise nothing") has its marker written, and so its text placed, also where that condition is false, unless its `if` or its question decides the offer. Measured on the stand-in: 5 of 5 (`../model-trials.md`) | `design-rulings.md`, R664, R897 |

## 5. The order inside the rewriter

- **First, the steps that change which nodes exist:** unwrapping an `if` flow node (step 54)
  and moving a hand-wired classifier into its macro (step 51) (`migration-round.md`, A18).
  **Ruled 2026-12-27:** steps 54 and 55 run after 5a and before 29a, on 31's names, so a
  wrapper around a loop keeps its headings (`design-rulings.md`, R848;
  `../plan-24-flow-node-if.md`). Step 51 is not in this first group: it runs after `../plan-23-classifiers-and-null.md`'s last step (57c when R864 was ruled; 57f since R920 of 2026-12-27), with
  51a, and step 47b runs after them (R864; `../plan-26-generated-classifier.md`). Both still
  run before the formatter's members (step 46) and the gate comparison (step 56).
  **Since 2026-12-27:** the answer steps run 57, 57a, 57b, 57c, 57d, 57e, 57f
  (`../plan-23-classifiers-and-null.md`; R898). No plan states one full order of every
  step: `../plan-39-last-steps-and-proof.md` holds the order as pairs ("x before y"), each
  with the plan and decision it comes from, and its test checks the pairs.
  **The one order, stated 2026-12-28** (the fourth read found the plans' own statements
  held a cycle; `design-rulings.md`, R960; assembled from the plans' statements by the
  cross-plan pass):

  ```text
  3, 1, 2; 5a; 54, 55; 29, 28 (folder item), 29b, 29a, 27, 30;
  4, 6 to 24, 26, 28, 43; 37a;
  31, 32, 32a, 32b, 33d; 34; 33a, 33b, 33c; 5, 60a; 25;
  35, 35a, 35b; 36; 39; 37, 41; 42; 38 (both halves); 40;
  57, 57a to 57f; 51, 51a, 47b, 50, 53, 53a; 44, 48, 45, 49; 63;
  the derived members; 59a; 59b; 46; 56, 58, 58a, 59; the write.
  ```

  **Ruled (R960):** the tail, from the derived members to the write, stays last as later
  plans add steps, and plans 04, 08, 09, 10 and 17 place their steps before the derived
  members. **Fixed by a plan's own statement:** the head; 31 to 33d then 33a to 33c; 34
  between 33d and 33a; 5 and 60a after 33c; the 35s before 36; 33a before 36 before 39; 25
  before 39; 37 and 41 after 39; 42 after 34; 40 after 39; 57 onward after 40; 51 onward
  after 57f (R920); 44, 48, 45, 49 after 53a; 63 before the derived members; the tail.
  **By number only, not ruled:** 5 and 60a against 25 and the 35s; 25 against 35 and 36; 37
  and 41 against 42; 42 and 38 against 40; 44 and 48 against 45 and 49; 63 against 49. **Corrected 2027-01-02
  (the fifth read):** the block printed "47" before 57 and this list "47 against 57"; step 47
  is a hand edit with no class, as step 52 is, so it has no place in the step list, and the
  order of 44 and 48 against 45 and 49 is stated by no plan and stands as the block gives it.
  Two steps carry the number 47b after `plan-26` (its own and `plan-23`'s), and two carry 38
  (`plan-24`'s half and `plan-25`'s), each pair side by side in one place. **Step 52 has no
  stated place:** `../plan-26-generated-classifier.md` lists 51, 51a, 47b, 50, 53, 53a.
  `../plan-39-last-steps-and-proof.md` now takes its pairs from every plan from 01 to 39.
  Not checked: whether 59a must see what a later step writes; no step was found that
  writes a literal with a line break.
  **Ruled 2026-12-28 (R962):** a place in this order that no plan fixes is filled by step
  number, so the six places above stand as the block gives them. Step 52 is a hand edit
  and no step of the rewriter (its row in § 4.7); by its number it stands between 50 and
  53, and plan 26 carries it as the questions written in its `_macro_questions` folder.
  Plan 39's data file then holds this full order. The builder reports any by-number place
  that turns out to matter.
- **Three more steps change which nodes exist or what they are called, and belong in that
  first group by A18's own reason:** step 29a adds a heading node after a loop, step 34 adds
  a `computed` node that flattens a transcript, and step 5a renames an id. Each must run
  before the formatter's members are written (step 46) and before an `if` is compared with
  its derived gate (step 56). A18 names only its two examples.
- **Ruled since** (`design-rulings.md`, R163): the rewriter writes them itself, worked out as publish derives them (`../plan-02-renames.md`, D8). Was not ruled: who writes `dependsOn` and `expect.reproducible` on a node that is added
  before the formatter exists. Step 34 is slice 1's and the formatter is slice 2's (step 46);
  step 29a has the same question if it is built in the renames plan (§ 14.1, items 9 and
  24).
- **Then the formatter's derived members** (step 46) (`migration-round.md`, A18).
- **Last, the comparison of each `if` with its derived gate** (step 56)
  (`migration-round.md`, A18).
- **The exact order of the other steps is left to each slice's plan** (`migration-round.md`,
  A18).
- **One more order is forced by the steps themselves:** the copy of a folder item's name
  (steps 29 and 29b) and the writing of a loop's heading node (step 29a) come before
  `itemLabel` is removed (step 30) (`audit.md`, round A, point 4; `names.md`, H22; `design-rulings.md`, R1).

**Each slice adds its own steps to the rewriter as it changes the format, and packages on dev
are published again after each slice** (`migration-round.md`, A15). So the rewriter after a
slice takes a 31 package to "32 so far", and a 32 package published under an earlier slice is
replaced by publishing again.

## 6. Worked examples

All text is made up.

### 6.1 A mechanical rewrite: an agent node

At 31, `nodes/draft_plan.md` has this header:

```json
{
  "kind": "agent", "producer": "generated", "label": "Drafting the plan", "description": null,
  "format": "markdown_block", "reproducible": false, "modelDerived": true,
  "runDependent": false, "profileCarrying": false, "if": null, "onInvalid": "retry",
  "failIfEmpty": "The plan came back empty.", "parts": null, "ordered": false
}
```

Its body places `{{~ macro.follow_up_advice }}`. After every slice's steps the header is:

```json
{
  "kind": "agent",
  "producer": "generated",
  "using": "text_writer",
  "title": "Drafting the plan",
  "description": null,
  "format": { "$ref": "markdown", "x-layout": "block" },
  "if": null,
  "alwaysRun": null,
  "expect": { "reproducible": false, "reads": {} },
  "dependsOn": { "model": true, "run": false, "profile": false },
  "prompt": {
    "format": "plaintext",
    "parts": null,
    "markers": { "ordered": false, "sentence": true }
  },
  "onInvalid": { "action": "retry", "sentence": true },
  "onEmpty": { "action": "fail", "sentence": "The plan came back empty." },
  "onFailure": { "action": "retry", "sentence": true }
}
```

and the body places `{{~ macro.follow_up_advice.instruction }}`. The steps were 6, 13 to 16,
18, 36, 38, 39, 41, 43 to 45 and 48. `text_writer` is the name step 39 writes for
`test-json`, the agent 31 binds to `markdown_block`
(`external/consultologist-agents/agents/v31/bindings.json`; step 39's map). The rename from
`test_json` no longer waits: R82's check is answered (`design-rulings.md`, R56, R82 and R134). No hand edit was
needed, so the script exits 0.

### 6.2 A loop and its folder items

At 31, `nodes/sections/index.json`:

```json
{
  "kind": "for", "label": "Section", "description": null,
  "format": { "type": "array", "items": { "$ref": "markdown_block" } },
  "reproducible": false, "producer": "computed", "modelDerived": true, "runDependent": false,
  "profileCarrying": false, "in": "snippet.standards", "parallel": true, "maxParallel": null,
  "until": null, "max": null, "itemLabel": "title",
  "nodes": ["draft"], "ret": "node.sections.draft"
}
```

and `snippets/standards/history.md` has the header `{"title":"History"}`.

At 32 the item's header is:

```json
{ "title": "History", "value": { "title": "History" } }
```

The field was copied into the item's own `title` and left in place, so the read
`{{ item.value.title }}` still works (steps 29 and 30; `names.md`, H17). The loop becomes:

```json
{
  "kind": "for",
  "producer": "computed",
  "title": "Section",
  "description": null,
  "format": "sections",
  "if": null,
  "alwaysRun": null,
  "expect": { "reproducible": false, "reads": {} },
  "dependsOn": { "model": true, "run": false, "profile": false },
  "in": "snippet.standards",
  "parallel": 15,
  "stop": { "until": null, "max": null },
  "body": { "nodes": ["draft"], "returns": "node.sections.draft" }
}
```

`formats/sections.json` is new (step 35). The rewriter named it from the loop's id, and the
report says so in a notice (`design-rulings.md`, R28). The file and each field in it carry
`"title": ""` (step 28). The rail still shows "History" for the item, now from the file's own
`title`.

Had a deliverable read `{{ node.sections.content }}`, the rewriter would also add one
`rendered` node after the loop (step 29a), since the loop's `.content` writes no heading at 32
(`design-rulings.md`, R1 and R99). The loop above stays as it is: its `body` still holds
`draft` alone and its `returns` is still `node.sections.draft`. The new node is
`nodes/sections_text.md`, with the header:

```json
{
  "kind": "rendered",
  "producer": "computed",
  "title": "",
  "description": null,
  "format": { "$ref": "markdown", "x-layout": "block" },
  "if": null,
  "alwaysRun": null,
  "expect": { "reproducible": true, "reads": {} },
  "dependsOn": { "model": true, "run": false, "profile": false }
}
```

and the body, the items being a folder's:

```text
{{~ for s in node.sections.items ~}}
{{~ if s.state == "completed" ~}}
## {{ s.title }}

{{ s.content }}

{{~ else ~}}
{{~ end ~}}
{{~ end ~}}
```

The deliverable's read becomes `{{ node.sections_text.content }}`.

- **`s` is one element of the loop's `.items`** (part 05 § 2.5). `s.title` is the item's name,
  here the file's own `title`, "History". `s.content` is the text of the item's `returns`,
  which is `draft`.
- **The node reads no body node.** It is outside the loop. A body node is read by its bare id,
  and only from inside the body (part 05 § 2.4); from outside, the element carries it.
- **The `if` tests a state, which a body `if` may do, and ends with an `else`,** as the rule
  for an `if` on a `state` asks (part 06 § 2.4). An item that did not complete has no
  `content`, and the node writes nothing for it.
- **The loop's `.value` and `.items` are as before,** so a reader of either gets no heading
  (`design-rulings.md`, R99).
- **The delivered note keeps its `## History` heading.** **Not tried on a package:** whether
  the node's text has the same bytes as 31's `.content`, the blank lines between items among
  them, and what 31 wrote for an item that did not complete (`design-rulings.md`, R99).
- **The id `sections_text` is the loop's id with `_text`** (`design-rulings.md`, R163; corrected here on 2026-12-25 from an id made up before that ruling), and the title is `""` because the rewriter
  makes up no title. The node's id is not ruled (§ 14.1).

Had the loop run over an input's list with `"itemLabel": "title"`, nothing would be copied. The
report would list the loop, saying its items are now numbered, and the rail would show
"Section 1", "Section 2" (step 30). The heading line of the new node would read
`## {{ s.item.value.title }}`: `s.item` is the source element, and `title` is the field
`itemLabel` named. So the document's headings would stay as they were, but for a title that is
empty, padded with spaces or longer than 120 characters (step 29a; § 4.3). No example in 31
reads an element's `item` (part 03 § 3.1), so this read is not tried either.

### 6.3 A per-run macro choice

At 31:

```json
"include_follow_up": {
  "label": "Add the follow-up advice", "description": null,
  "format": "boolean", "required": false, "channel": null
}
```

and the macro's `if` is `{ "===": [ { "var": "input.include_follow_up.value" }, true ] }`.
At 32 (steps 6, 21, 31, 32, 33b):

```json
"include_follow_up": {
  "title": "Add the follow-up advice",
  "description": null,
  "format": "boolean",
  "entry": { "required": true, "default": false },
  "source": { "channel": null, "extract": null }
}
```

Create shows the box already set to "no". A clinician who changes nothing gets what 31 gave an
unanswered choice. Had the `if` been `!== false`, the default would be `true`.

The macro's `if` becomes the bare read (step 32; `open-decisions-proposals.md`, E82):

```json
{ "if": { "var": "input.include_follow_up.value" } }
```

`include_follow_up` is a macro choice because it is an optional `boolean`, a macro's `if` reads
it, and every read of it in the package is `=== true`. Had a snippet's `if` read it in the same
form, that `if` would become the bare read too (step 32a). Had another rule read it as
`!== true`, the input would stay optional with `"default": null`, and the report would hold a
notice (step 32b).

### 6.4 A hand edit: a classifier moved into its macro

At 31, the 30-to-31 migration wrote a `judgement` node, `nodes/follow_up_advice_applies.md`,
whose body is:

```text
{{ input.consult_draft.content }}

Does the plan ask the patient to come back for a review?
```

and the macro `follow_up_advice` has
`"if": { "===": [ { "var": "node.follow_up_advice_applies.value.answer" }, true ] }`.
Nothing else reads the node. The node's own `if` is `null`, and it sits beside
`node.draft_plan`, the one node that places the macro. So step 51 may move it
(`design-rulings.md`, R118). Had the node carried an `if`, or had two nodes placed the macro,
it would have stayed a node, with a notice.

The rewriter removes the node, moves its body unchanged into the macro's `classifier` struct,
removes the read from the macro's `if` (which becomes `null`, nothing else being tested),
writes `onEmpty` and `prompt` in the struct with the values that keep 31 (step 51a),
writes `"question": []` in the struct and writes a notice that names the file and the member
(steps 51, 47b and 52; `open-decisions-proposals.md`, E80). The script exits 1 and publish refuses
the package, since its question is empty; publish does not read the notice
(`design-rulings.md`, R120). The agent then moves the question's line out of the body and records the choice.
The macro's header is then:

```json
{
  "title": "Follow-up advice",
  "description": null,
  "if": null,
  "format": "plaintext",
  "instruction": [
    "Place the following marker, alone on its own line, at the end of the plan:",
    "{{~ macro.follow_up_advice.content }}"
  ],
  "classifier": {
    "producer": "generated",
    "format": { "$ref": "judgement", "x-evidence": "none" },
    "using": "judgement",
    "prompt": { "format": "plaintext", "parts": null,
                "markers": { "ordered": false, "sentence": true } },
    "body": ["{{ input.consult_draft.content }}"],
    "question": ["Does the plan ask the patient to come back for a review?"],
    "onInvalid": { "action": "retry", "sentence": true },
    "onEmpty": { "action": "accept", "sentence": false },
    "onFailure": { "action": "retry", "sentence": true },
    "expect": { "reproducible": { "answer": false, "reason": false, "evidence": false },
                "reads": {} }
  }
}
```

The 31 node had `"failIfEmpty": null` and `"ordered": false`, so step 51a wrote `accept` and
`"ordered": false` (`design-rulings.md`, R68; `open-decisions-proposals.md`, E40).

The instruction also lost the 30-to-31 migration's sentence on how to write the marker
(step 49). `judgement` stands for the 32 catalogue entry that 31's binding for the format
leads to; the 31 bindings were read on 2026-12-23 and name the agent `judgement` for that format
(`design-rulings.md`, R56 and "The four checks").
`expect.reproducible` names every leaf of the format, as on any object format, a classifier
included (`design-rulings.md`, R2; step 40). Publish now generates one `judgement` node in the
node that places the macro, `node.draft_plan` (part 01 § 12.1). It is asked the same text the
hand-wired node was asked, and once, as before (`design-rulings.md`, R118).

### 6.5 An unwrapped `if`

At 31, `nodes/advice_gate/index.json` is an `if` flow node:

```json
{
  "kind": "if", "label": "Advice, when asked for", "description": null, "format": "plaintext",
  "reproducible": false, "producer": "computed", "modelDerived": true, "runDependent": false,
  "profileCarrying": false,
  "if": { "===": [ { "var": "input.visit_kind.value" }, "follow_up" ] },
  "then": { "nodes": ["advice"], "ret": "node.advice_gate.advice" },
  "else": null
}
```

with one child, `nodes/advice_gate/advice.md`, whose own `if` is `null`. The rewriter moves the
child to `nodes/advice.md`, writes the wrapper's decision as the child's `if`, drops the
wrapper with its title, and rewrites `{{ node.advice_gate.content }}` in the deliverable to
`{{ node.advice.content }}` (step 54). A notice names the unwrap. If `nodes/advice.md` already
existed, the agent would choose another id and record it (step 55).

### 6.6 A gate removed, and a gate left

The 30-to-31 migration gave `nodes/summary.md` the `if` of the one deliverable that reads it.
At 32 publish derives the same gate from that deliverable's `if`. The two are equal in
canonical form, so the rewriter removes the node's `if` and says so in a notice (step 56).
Another node's `if` also tests an input that no reader tests. It is not equal to the derived
gate, so it stays as the author's own, and the notice says it was left.

## 7. The proof

- **A migrated package is proved by two things: it publishes at 32, and an agent reads one run
  of it on dev,** with fictional inputs (`migration-round.md`, A7 and A20).
- **There is no comparison with 31 and no comparison harness.** The proof does not show that a
  32 package writes the same document as its 31 version (`migration-round.md`, A7).
  **Ruled 2026-12-24:** A7 stands. A change that is the same for every package (a releasable
  block, the refusal on another model version, the `email_body` channel, the hashes after the
  line-ending switch) is proved once, in the engine's own suite and once on dev on one named
  fixture. A change that depends on what the package holds is a line on a fixed reading list,
  and for each package's run the agent writes `seen`, `not_in_this_package` or `wrong` for each
  line: numbered markers and the marker sentence; generated classifiers; `judgement`'s
  `evidence` and `null`; derived gates; the concept nodes; transcript reading; the converter;
  item names and the added heading node; an object-format deliverable that can now be empty
  (`design-rulings.md`, R201).
  **Ruled 2026-12-24:** the once-on-dev run that blocks and releases a deliverable uses the
  fictional package of R146, which gets one deliverable gated by a check that an input
  decides; `composer-gates` cannot be made to block by an input alone. The reading list sits
  in the report's entry as `changes`, an object from each line's id to one of the three
  words. The ids are `numbered_markers`, `generated_classifiers`, `judgement_evidence`,
  `derived_gates`, `concept_nodes`, `transcript_reading`, `converter`, `item_names` and
  `empty_object_deliverable` (`design-rulings.md`, R211, R214 and R217).
  **Ruled 2026-12-27:** the ids are eleven. `text_written_twice` is the tenth (R850) and
  `macro_text_where_condition_false` the eleventh (R897;
  `../plan-39-last-steps-and-proof.md`). The filled entry is kept in a reviews file beside
  the script's record, and is absent from the report inside a published version (R777).
- **The snapshot is regenerated at 32 and then guards later slices:** it shows that a later
  slice does not change a result unnoticed. It proves nothing about 31 (`migration-round.md`,
  A20; `audit.md`, "What these facts change").
- **The four concept nodes are proved the same way:** one run on dev is read, with no match
  rate set (`migration-round.md`, A14).
- **The renames alone have a stronger proof,** an identity check under a name map (§ 9.2).

**What the agent records after reading the run.** For each package, one entry in the
migration's report (`open-decisions-proposals.md`, E92; **since R777 the filled entry is in
the reviews file beside the script's record,** and not in the report a published version
holds):

- the package and its version;
- the job id of the run on dev, and the date;
- one of 31's three words: `close enough`, `needs a hand edit` or `ask the owner`
  (31 part 10 § 1.5);
- one line for each thing that looked wrong.

- **The owner reads the `ask the owner` entries only.** The agent of the next slice reads the
  rest, since the packages are published again after each slice
  (`open-decisions-proposals.md`, E92; `migration-round.md`, A10 and A15).
- **The entry holds no patient text.** The inputs are fictional.
- **The entry judges the run by itself.** 31's record judged each difference from 30; 32
  compares nothing.
- **Not checked:** 31's review belonged to A3 and A4, which are replaced, so its three words
  are borrowed and not in force. What makes an entry `ask the owner` has no rule at 32; 31's
  four cases needed a comparison with the old version. The report is kept as at 31
  (`design-rulings.md`, R145; § 14.1, items 1 and 2).
  **Ruled 2026-12-24:** a line of the reading list marked `wrong` that a hand edit cannot put
  right makes the entry `ask the owner` (`design-rulings.md`, R201).

## 8. The scaffold

The scaffold is the first plan (`plan-01-scaffold.md`). It adds no feature.

- **What it builds:** 31's code copied to V32 and 31's code frozen; 32's own Durable names; 32
  admitted only where `WorkflowPackages__PreviewSpecVersions` lists it; the package doors and
  job doors choosing by version; the raise from 31 to 32 as a library function and a script;
  `agents/v32/` and the `v32/` contract folder as preview (`plan-01-scaffold.md`, D1 to D12).
- **What the copy leaves out:** the 30-to-31 migration, its comparison harness, 31's operator
  doors (`MigratePackage`, `RestorePin`, `OutstandingHandEdits`) and the weekly summary
  (`plan-01-scaffold.md`, D1).
- **What it proves:** a 31 package raised to 32 behaves exactly as it did at 31. Both are
  published and run offline on the same request, and prompts, renders, deliverables, outputs,
  decisions and rows are equal. The record documents differ in exactly `packageSpecVersion`,
  `resolveHash` and `lockHash` (`plan-01-scaffold.md`, Task 11).
- **A difference outside that list stops the build** and goes to the owner
  (`plan-01-scaffold.md`, Task 11).

**The plan is stale and is revised once before it is used.** Where
(`plan-01-scaffold.md`, the list at its top):

| Stale place | What holds now | Ruling |
|---|---|---|
| "The converter is the next plan" | the next plan is the renames and regroupings, then the line-ending switch, then the converter | `migration-round.md`, A16 and A17 |
| D5: a 32 job is storage 12, hash definitions 7, 7 and 4 | holds for the scaffold only; the line-ending switch changes the hash definitions | `quick-rulings.md`, #1465 |
| D11: "No new HTTP door" | stands, except a bulk publish door built in slice 6 | `migration-round.md`, A9 |
| AI attribution and signing; the owner creating `m40-build`; three content pull requests; D10's "tests only" for the Web; Task 1 | changed by the rulings of 2026-12-16 on how the build is run | `SESSION-LOG.md`, session 15 |
| Task 10: a function that only raises `specVersion` | the first form of a rewriter that grows with each slice | `migration-round.md`, A1 and A15 |
| Tasks 7 and 11 raise the packages under `migrated/` and publish all 25 | twelve packages need `hand-edits/` laid over them, and three do not publish at 31 at all | `audit.md`, facts of 2026-12-21 |

The record's storage version is also no longer fixed by D5 beyond the scaffold: the 32 record
has one storage version, changed in place while 32 is on dev (`package-questions.md`, P37).
That version is 13. The scaffold keeps 12 until the first change (`design-rulings.md`, R27).

## 9. The order of plans and the six slices

### 9.1 The order

**The scaffold, then the renames and regroupings, then the line-ending switch, then the
converter and the rest** (`migration-round.md`, A17).

| Order | Plan | Why here | Ruling |
|---|---|---|---|
| 1 | The scaffold | 32 must exist before any slice adds behaviour | `plan-01-scaffold.md` |
| 2 | The renames and regroupings | every later slice is then written once with the final names | `migration-round.md`, A16 |
| 3 | The line-ending switch | it changes every stored hash and so ends the identity proof; the converter produces text, so it is written once with `\r\n` | `migration-round.md`, A17; `quick-rulings.md`, #1465, point 6 |
| 4 | The converter, then the rest of the slices | slice 1 is planned first | `triage.md` |

This replaces `triage.md`'s "renames go last so they happen once" (`migration-round.md`, A16).

### 9.2 The renames plan and its identity check

- **A pure rename is proved as the scaffold is:** 31's and 32's results are identical once the
  names are mapped (`migration-round.md`, A16).
- **The name map that the check uses is left to the plan,** as is the plan itself
  (`migration-round.md`, "Left to the plans"). Not checked: the size of the plan.
- **The check must come before the line-ending switch,** which ends it
  (`migration-round.md`, A17).
- **The renames plan renames the agent `test_json` to `text_writer`.** R82's check is made
  and the rename stands (`design-rulings.md`, R82 and R134; step 39).
- **Not ruled:** which steps of §§ 4.2 and 4.3 are pure renames. Some of what the names rounds
  ruled changes behaviour: item naming (step 30), an added heading node (step 29a), a required `title` (step 28), a new
  `onFailure` (step 43), and a `parallel` that turns "uncapped" into 15 (step 10). The planning
  agent's own note says "the identity check covers only the pure renames. The plan must split
  the two" (`SESSION-LOG.md`, the agent's concerns after the migration round); that note is not
  a ruling.
  **Ruled 2026-12-24:** the renames plan has two stages, both before the line-ending switch.
  Stage 1 holds the pure renames, steps 6 to 26, 28 and 43, proved by identical results under
  the name map; step 10 is in it, and the map carries `true` with no maximum as 15. Stage 2
  holds steps 27, 29, 29a, 29b and 30, proved by results identical except a closed list:
  `itemName` on the rows of loops whose names were drawn from data, every value that read such a
  name, and the rows of the heading nodes step 29a adds (`design-rulings.md`, R197).

**Ruled 2026-12-25** (`design-rulings.md`, R307 to R315), while the plan was drafted:

- **Step 4** (the manifest's `title: null` to `""`) is in stage 1 (R307). **Step 37a** (the
  dialect's id moves to `spec:32`) is in this plan, last in stage 1 (R308). **Step 5a** (the six
  new reserved ids) is in this plan, stage 1 (R309).
- **The agents' renames:** this plan renames the three catalogue entries and adds `deployedName`
  alone; the catalogue's other new members, and the end of `bindings.json`, stay with slice 2
  (R310).
- **Stage 2's closed list gains three entries** (R311, which widens R197): `itemLabel` `null` on a
  loop's row; `itemNameHash` and `positionName` beside `itemName`; and the paths of reads moved
  from a loop's `.content` to its heading node.
- **R195's spellings:** `ambient_note`, the `requires.features` values and each old name's
  refusal are built here; the values on a record's row in slice 5 (R312). This answers Y3.
- **Hashes under the name map** (R313): a hash that covers renamed text is compared by presence
  only, from a closed list in the plan; every other hash must be equal.
- **The record keeps 31's member names through this plan** (R314): storage stays 12, and the 32
  row writer maps the new header names back onto 31's row members until slice 5 renames the
  record.
- **One area and one pull request for both stages** (R315); stage 2 starts only when stage 1's
  proof is green on the pushed head.

**Ruled 2026-12-25, after an independent check of the draft** (`design-rulings.md`, R316 to R322):

- **Stage 2's closed list gains a fourth entry** (R316): the `outputHash` of every `for` row,
  since a loop's `.content` no longer holds the headings.
- **Step 25 leaves the renames plan** (R317, which changes R197). The two `concept_list` fields
  are renamed in slice 2, in the plan that replaces the four concept nodes. It is not a pure
  rename: it moves `typeHash`, `sentFormatHash`, the concept rows' `outputHash` and two
  renderers' hashes, and needs a new version of `terms_subset`.
- **Step 28's part for a folder item moves to stage 2,** with step 29, which makes the header
  that holds the item's `title`; the rest of step 28 stays in stage 1 (R318, which changes R197).
- **`documentVersion` is 2 in `resolve.json` and `lock.json` from this plan** (R319). `bindings`
  leaves `resolve.json` in slice 2 with `bindings.json`. No further bump while 32 is a preview.
- **The migration report at 32 gains `names`,** a list of `{ from, to, count }`, one entry for
  each renamed name; `options.renames` keeps its meaning, a map of ids (R320). § 1.2's
  statement that 31's report holds such a list is wrong: 31's schema has only `options.renames`.
- **This plan's reader accepts only the values a 31 package could say** and refuses the rest
  until the slice that builds each (R321).
- **The titles of the built-in formats, the catalogue formats and their fields** are written
  by the builder from each id, listed in the pull request, and join slice 6's sentence review
  (R322).

**Ruled 2026-12-25, the plan's own decisions** (`design-rulings.md`, R323 to R333): the name
map is written by hand (R323); two scaffold tests are deleted (R324); the order of the
rewriter's steps (R325); a heading node's derived members are worked out as publish derives
them (R326); one draft sentence pattern for a refused old name (R327); how copied tests are
converted (R328); a `title` of `""` shows the id in the Web and in the Api's description
(R329); a sentence keeps all but the renamed word (R330); each stage's switch is one task,
with contracts pushed before it and pinned in it (R331, R332); the Web's change sits between
the stages (R333).

**Ruled 2026-12-25: three points found by reading 31's code the same day** (R334 to R336), with
three more: `bindings` keeps `via` until slice 2 (R337), the reader keeps reading by string
where 31 does (R338), and each notice is a draft sentence reviewed in slice 6 (R339).

- **Publish notes.** Step 10 writes `15` where a loop had no cap. 31 gives such a loop note
  S04-073 in `resolve.json`'s `warnings`; at 32 the note goes, and S04-072 appears on a data
  loop nested in another. 40 of the 41 fixture loops have no cap. Stage 1's closed list
  gains this difference (R334).
- **Body hashes at stage 2.** Step 29a rewrites reads of a loop's `.content` in deliverables
  and node bodies, so `bodyHash` in `resolve.json` and `templateHash` on a row change. Stage
  2's list gains them as an eighth entry, by presence only (R335).
- **Ten sentences state a rule 32 does not have** (S04-004, S04-019 to S04-023, S04-028 to
  S04-030, S04-073). They are removed, and their ids are never reused (R336).

**The line-ending plan (area 02), ruled 2026-12-25** (`design-rulings.md`, R340 to R347). The
comparison with 31 is kept through this one area, with `\n` read as `\r\n` and every hash by
presence, and deleted in the next (R340, which narrows R197). Golden folders and the
conformance folder are marked `* -text` for git (R341). Packages kept in git stay `\n` until
the formatter's plan (R342). A typed input's trailing white space is trimmed as today (R343).
Text the engine writes outside a document, and `dag.mmd`, use `\r\n` (R344, R345). The
rewriter turns only a plain `\n` of a pattern into `\r\n` (R346). The final write has no
step number and no report line (R347). An independent check of the draft followed, and its points are ruled (R348 to R355): the
comparison checks each hash against the converted text where it can (R348, which changes
R340) and four recorded offsets (R349); profile fields are converted on arrival (R350); a
lone `\n` or `\r` is refused in any string of any package file (R351); "lone" in a pattern
is judged on the parsed pattern (R352); caps are counted on the stored form (R353); a
structured reply is converted, raw text and values (R354); a model is sent `\n` (R355).
Three more followed the revision (R356 to R358): the rewriter splits a line of an array that
holds a break; a file over a byte bound only as `\r\n` is a hand edit; and the two guards of
31's contract no longer assert an empty `preview` block. The revised plan is
`../plan-03-line-endings.md`: six tasks, not approved.

**The file-inputs plan (area 03), ruled 2026-12-25** (`design-rulings.md`, R359 to R367). Area
03 holds the narrowing of a named format, `source.extract`, file values with their store and
limits, `mediaTypes` and steps 33a to 33c (R359); the converter is area 04. Steps 31, 32, 32a,
32b and 33d are area 05's (R360). Transcripts and the spreadsheet door get a plan of their own
after area 05 (R361). The record gains only the origin value `file` here, and storage 13
starts in area 05 (R362, which changes R314). No file is sent to a model yet (R363). An
`image` input is refused until EXIF removal is measured and ruled (R364). `extract` on a list
of files is refused (R365). A file's `.value` may be read outside a prompt (R366). One pull
request (R367). After an independent check: a rerun of a job with a file is refused until
area 05 (R368); Create shows a file input as not fillable and blocks Start until Milestone 41
(R369); the shared extractor gains OCR off for one input (R370); EXIF data is removed with
Magick.NET, limited to JPEG and PNG (R371; `../exif-measurement.md`); `image` is built in the
plan R361 added (R372). `resolve.json` holds a narrowed reference as written, with
`propertyOrder` from the base format (R373).

**The converter plan (area 04), ruled 2026-12-25** (`design-rulings.md`, R374 to R385): only
`Converter` and `PageCount` are recorded until area 05 (R374); the routes are
`consultologist-docx` and `consultologist-layout` (R375); the official client library (R376);
a grid-table pipeline for checking only (R377); results deleted at the service for every
version (R378); a heading's level from the service's Markdown (R379, R385); recordings made
in planning (R380); no confidence gate on a text layer (R381); a part-scanned PDF refused on
`ocr: false` (R382); a text file taken and an HTML file refused on a Markdown extraction
(R383); two pull requests (R384). After an independent check (R386 to R398): raised text as
`^9^` (R386); a table's header row (R387) and a wider grid-table rule (R388); fields (R389);
symbol fonts (R390); lists (R391); headings by outline level (R392); SmartArt, charts and
objects as figures, sub-documents refused (R393); headers still dropped (R394); a minimal
escape (R395); a file error is a refusal (R396); three text-layer cases (R397); the pinned
API version and the live check (R398). An unmapped symbol is counted in `dropped.symbols` (R399); the origin's
OCR member is filled (R400, which widens R374); the shared OCR client logs no exception
object (R401). The recordings are made (`../converter-recordings/`), and the service's
heading level is kept (R402). The two revised plans are `../plan-05-converter-word.md`
and `../plan-06-converter-service.md`, not approved. The revised plan is `../plan-04-file-inputs.md`:
seven tasks, not approved.

**The plan for area 05, ruled 2026-12-25** (`design-rulings.md`, R403 to R413): two pull
requests, the record then the package and doors (R403); Create shows a default (R404); the
`form_response` origin is built here (R405); new origin values in snake_case (R406);
`equalsDefault` and an input's `leaves` wait for area 15 (R407); `imagePixels` waits for the
images plan (R408); `jobCalls` is area 08's (R409); a rerun whose files are gone is refused
(R410); what an email's sender is told when two files name one input (R411); nothing for a
file on Create (R412); a list named `consult_draft` gets no channel (R413). After an
independent check (R414 to R418): page confidences in the shared OCR result (R414); a rerun
copies its files and records `file` (R415, which changes R212 for a file); a questionnaire
file's origin is `form_response` (R416); the email door ignores a signature file, a calendar
invite and a contact card (R417, which narrows R54) and refuses more than twenty attachments
(R418). A form's ids are `sourceFormId` and `sourceResponseId` (R419); the
twenty-attachment refusal is for 32 only (R420); both kinds of signature file are ignored
(R421); the shared storage list gains 13 (R422); the email reader passes on its resolved
package for every version (R423). The two revised plans are `../plan-07-extraction-rows.md` and
`../plan-08-entry-and-doors.md`, not approved.

**The locale plan (area 06), ruled 2026-12-25** (`design-rulings.md`, R424 to R436): locale
data is two files in the contract (R424), serving all ten pattern letters that differ (R425);
case never follows the locale (R426); an account setting and a Profile card (R427);
`needs.locale` (R428); nothing for numbers (R429); formatting in the locale counts as reading
`run.locale` (R430) and depends on the run only where the manifest leaves it open (R435); no
new member in `lock.json` (R431); the dialect's version changes in area 14 (R432); a rerun's
locale is worked out again (R433); a test's locale must match its manifest's (R434); steps 5
and 60a write one report line each (R436). No fixture's output changes when raised (measured).
After an independent check (R437 to R441): twelve pattern letters follow the locale, amending
R425 (R437); the run mark is lineage only, not a run spot (R438); `needs.locale` is true only
where the manifest leaves the locale open and the package uses it (R439); step 5 gives a
notice for a pattern whose output changes (R440); `%Z` and `%s` are refused (R441). `en-CA`'s time pattern holds an ordinary space (R442), and
the derived fact is `formatsInLocale` (R443). The revised plan is `../plan-09-locale.md`: six
tasks, not approved.

**The plan for transcripts, spreadsheets and images, ruled 2026-12-25** (`design-rulings.md`,
R444 to R461): after area 06 (R444), as three pull requests (R445); libse 5.4.0 (R446), turns
joined with a space (R447), cue times in the shared speech-to-text result (R449); a cell's
forms (R452), what a workbook (R453) and a CSV file (R454) are refused for, a size limit only
for now (R455); an image's two hashes (R456), no picture sent to a model (R458), more than one
frame refused (R461); Create's file drop for a transcript and a rows input (R460). The CSV
library (R451) and the pixel limit (R457) wait for measurement. After both were measured
and the draft was checked (R462 to R475): CsvHelper with strict options (R462); 50 million
pixels, one image at a time (R463); libse without SkiaSharp's native files (R464); step 34 on
a plain-text input only (R465); a workbook's leading zeros (R468), `TRUE` and `FALSE` in any
case (R469), a date-styled cell under a number column refused (R470), the caps of typed rows
(R471, which changes R455), a filtered sheet refused (R472), a nested row format refused
(R473); the single-platform Magick.NET package (R474); Create's drop for a transcript and a
rows input (R475). A cleaned JPEG is written at quality 90 (R476); a rerun carries
over `uploadedSha256` (R477); comments, pictures and charts on a sheet are left unread (R478).
The three revised plans are `../plan-10-transcripts.md`,
`../plan-11-spreadsheets.md` and `../plan-12-images.md`, in that merge order, not approved.

**The plan for area 07, the catalogues and `using`, ruled 2026-12-25** (`design-rulings.md`,
R479 to R497): step 36, the one `markdown` format, in the first pull request, and steps 35 to
35b, a format always named, in the second (R479, R492, R493); entries list `generated` alone until area 09 (R480); steps 41 and 46 are areas 09's
and 11's (R481); `prompt.format` is area 14's (R482); the detector and service catalogues are
area 08's (R483); the row drops `binding` and gains `model` (R484), with the model name the
reply gives (R485); the run asks the catalogue entry where it read `via` (R486); the
definition hash (R487); the model setting (R488); entry versions kept (R489); retry numbers
refused (R490); `concept_extraction` declares `concept_list` (R491). After an
independent check: a definition file for each version of an agent (R494); a publish note where
the host's model differs (R495); the stand-in entry's values (R496); step 35 makes one file
for each distinct shape, named after its first holder, and moves no type hash (R497). After a
second check of the new tasks (R498 to R502): a worked-out type fits a named format by its
shape, opened one level (R498); a list of a named format is named after what it holds, such
as `markdown_block_list` (R499, which amends R497); a taken name gets `_2` (R500); a
function's inline format goes to the package's formats folder (R501); the definition file's
name and hash form (R502). The two plans are `../plan-13-catalogues-and-using.md` and
`../plan-14-formats-always-named.md`, not approved.

**The plan for area 08, `retrieve` and `detect`, ruled 2026-12-26** (`design-rulings.md`, R503
to R515): two pull requests (R503); hand-written SNOMED replies with invented content (R504)
and the detector's recordings made in planning (R505); R125's gate is the owner's (R506); the
official Language library if it can do what is needed (R507), in Canada East (R508);
`maxCharacters` of 125,000 (R509); sentence numbering in engine code (R510); a call takes one
of the 16 places (R511); no host list (R512) and no redirect followed (R513); retry numbers
still refused (R514); the new rows sit with the leaf rows (R515). No fixture changes here.
After an independent check (R516 to R524): the sentence rule, version 1 (R516); the per-leaf
form of `expect.reproducible` on the two kinds (R517); `fail` on a failure or an empty answer
for them (R518, which widens R321); a concept's type from its full name (R519); 30 seconds for
a service request (R520); the language `en` (R521); a wrong model version is a final failure
(R522); invented names and marked ids in the recordings (R523); the size limit in code points
(R524). That failure is recorded as an invalid reply (R525). The two plans are
`../plan-15-retrieve.md` and `../plan-16-detect.md`, not approved.

**The plan for area 09, `quoted` and the evidence list, ruled 2026-12-26** (`design-rulings.md`,
R526 to R539): step 37 here (R526); `evidence` alone on `judgement`, the `null` answer in area
12 (R527); one pull request (R528); the matching rule's white space (R529), trimming (R530)
and NFC (R531); the nearest passage by own code (R532); no limit on quotes (R533); `leaf` on an
evidence entry (R534) and `null` where a row has none (R535); `sources` in `resolve.json`
(R536); `item` spelled as `reads` spells it (R537); entry versions kept (R538); the agent's
instructions unchanged (R539). After an independent check (R540 to R546): the `judgement`
agent gets a second version of its definition (R540, which amends R538 and R539); a start-up
check of the composed form (R541); the nearest passage goes to the job's text and never to a
model (R542, which corrects R532); a rendered read is not a source (R543); `expect.reads`
covers every read (R544); a quote lies in one leaf (R545); `extracted` is refused (R546). A quoting node's prompt also ends with its schema (R547, which
amends R486); one sentence in the agent's instructions keeps `evidence` at `null` (R548,
measured); the answer stays a boolean in version 2 (R549). The revised plan is
`../plan-17-quoted-and-evidence.md`: seven tasks, not approved.

**The plan for area 10, the concept nodes replaced, ruled 2026-12-26** (`design-rulings.md`,
R550 to R563). The fixtures hold 22 concept nodes under eight names, not four (counted). The
six `extract_…_terms` nodes are replaced as the others (R550); area 11 is built before area
10 (R551, which changes R258's order); two pull requests (R552); a second lookup by a list of
ids (R553); the choosing agent names a term (R554); `support` (R555); the loop's bound of 32
(R556); `detect` over a rendered text (R557); no rule for US-edition codes (R558);
`terms_subset` 2.0.0 (R559); `text_writer` 48 leaves the 32 catalogue (R560); one folder of
hand-written nodes for each package (R561); the Web's concept schema unchanged (R562); the
reading on dev is the owner's (R563). After an independent check (R564 to R570): the lookup by
ids answers in the `concept_candidates` format, and an id left out means "not held" (R564);
`text_writer`'s new version keeps only its two rules about prose (R565); concept nodes fail
on a live run at 32 on dev between the two pull requests, and the first says so (R566); an
unmatched concept's `type` is `""` (R567); a detected finding becomes a concept only when
about the patient, not negated and not hypothetical, with past findings kept (R568); a
detected concept's `term` is the server's preferred term (R569); real SNOMED ids from before
this milestone stay until Infoway answers (R570). The renderers are placed 25 times, not 12.
The revised plans are `../plan-18-concept-fields.md` (four tasks) and
`../plan-19-concept-nodes-replaced.md` (six tasks), not approved. Ruled after the revision
(R571 to R575): `negative` and `negative_possible` findings dropped; no concept without a
SNOMED code; a code not held kept with no id; several requests above the cap; `parallel` 4.
After a second independent read (R576 to R580): every final concept node takes `onEmpty:
accept` (R576); P28's rule is dropped for 32 (R577, which ends R249 for 32); publish counts
one call for the lookup by ids (R578); R561 stays, with a test over the hand-edit folders
(R579); the three blocks on the other agent come before approval (R580). Then R581 to R583:
an empty id list counts one call; the guard on a definition with `tools` stays; area 11's
plan builds `onEmpty` on a `computed` node, which moves that piece of step 42 into slice 2.

**The plan for area 11, the rule language, ruled 2026-12-26** (`design-rulings.md`, R584 to
R595). The area holds the list operations, `onEmpty` on a `computed` and a `call` node (step
42; R583, R587), and the formatter (step 46). Two pull requests (R584); `first` and `last`
not nullable for typing (R585); plan 19's propose assembly as two lists merged (R586); step
40 whole in area 12 (R588); versions (R589); the 2-second return (R590); one time limit for
`matches` in a rule (R591); escapes (R592); a package that does not type (R593); no
`dag.mmd` (R594); the default `onEmpty` sentence (R595). After an independent check (R596 to
R599): a file with `\n` is not unformatted (R596); a `reduce` over a list that can hold
`null` is refused (R597); a lone break rewritten in every string (R598); a deliverable's
`if` never reads text through a list operation's item (R599).
The revised plans are `../plan-20-list-operations.md` (seven tasks) and
`../plan-21-formatter.md` (five tasks), not approved. Plan 19's propose assembly and its
hand-written files' form were changed with them. Then R600 to R603: three run-time cases;
a native path is unformatted; the derived-members step stays and step 46 runs after it; a
file that cannot be read is refused by its own sentence.

**The plan for area 12, leaves and classifiers, ruled 2026-12-26** (`design-rulings.md`,
R604 to R618). The area holds step 40 (#1415) and steps 47, 47b, 57, 57a and 57b (#1416).
Two pull requests (R604); a node row's `leaves` built here (R605), a kept leaf holding its
value (R606), `leaves: null` for a format that is not an object and for a check (R607); an
agent node may expect `true` (R608); every classifier has a `question` after its body
(R609), joined as R610 says; the words for `null` (R611) and their trial (R612); the row's
`question` (R613); two details of a question's text (R614); the four forms in a template's
own condition (R615); a notice for each rewrite of step 57a (R616); `judgement` versions 1
and 2 kept (R617); a macro's `question` is area 13's (R618). After an independent check (R619
to R623): version 3's instructions word for word (R619); three reads of an answer (R620);
the rewriter on a template's test (R621); the formatter's claims under R606 (R622); one rule
for an empty object on every agent node (R623).
The revised plans are `../plan-22-leaves.md` (five tasks) and
`../plan-23-classifiers-and-null.md` (seven tasks), not approved. The template rewrite of
R621 is written there as step 57c, a number the revision gave it. Then R624 to R626: a
placed `null` answer writes nothing; plan 19's choosing and proposing nodes take `onEmpty:
accept`; a template may use all four forms only in a renderer's body.

**The plan for area 13, gates and the generated classifier, ruled 2026-12-26**
(`design-rulings.md`, R627 to R638). The area holds steps 38, 54 and 55 (#1592), steps 56,
58, 58a and 59 (#1547), and steps 50 to 53a with 47b again (#1534). Three pull requests
(R627); step 38 in two halves (R628); a `call` node's `if` (R629); a gate that would wait
on its own node (R630); the coarse gate for a loop over another loop's items (R631); the
generated classifier's `title` (R632); the offer joined into the placement rule (R633); the
struct's `prompt` before area 14 (R634); the statement on unused calls (R635); how the cost
of waiting is measured (R636); a clashing unwrap (R637); a `classifier` on a macro nothing
places (R638). After an independent check (R639 to R646): when a generated classifier is
needed (R639, which amends R281); the own `if` decided first (R640); reads through a loop's
items, history or previous pass (R641); a wait on a flow node's state kept (R642); step
56's normal form (R643); a gate over the depth bound (R644); a sibling read in a derived
half (R645); flipped stub answers accepted (R646).
The revised plans are `../plan-24-flow-node-if.md` (four tasks),
`../plan-25-derived-gates.md` (five tasks) and `../plan-26-generated-classifier.md` (five
tasks), not approved. Then R647 to R649: the order of fixing gates when a circle could
form; the derived half not stored in `resolve.json`; a package's own test and an unnamed
`needed` decision.

**The plan for area 14, placements and markers, ruled 2026-12-26** (`design-rulings.md`,
R650 to R661). The area holds steps 44 and 48 (#1546), repeated and nested placements with
the numbered marker (#1457, #1476), and steps 45 and 49. Three pull requests (R650); R634
corrected (R651); plan 26's nesting test moved (R652); what step 49 leaves (R653); a marker
without its number (R654); the reply check's sentences (R655); where the marker sentence
stands (R656); the note `own_marker_sentence` (R657); a trial (R658); a macro body's text
kept for each placement (R659); the placement rows built here (R660); no notice from steps
44 and 48 (R661). After an independent check (R662 to R664): two one-line Web changes
(R662); a wording line removed whole where a second marker stands (R663); the "otherwise
nothing" warning in step 49's notice, and six files reworded by hand in step 62 (R664).
The revised plans are `../plan-27-placement-forms.md` (four tasks),
`../plan-28-numbered-placements.md` (five tasks) and `../plan-29-marker-sentences.md` (five
tasks), not approved. Area 15 renames `macro-folder` to R195's `macro_folder` with the
record's other names (plan 02, plan 07). Then R665 to R668: one sentence for a marker with no
number; the struct's publish note names the macro once; a marker for a macro the node never
places; plan 26's placed-twice test built in plan 28.

**The plan for area 15, the record, kept values and reruns, ruled 2026-12-26**
(`design-rulings.md`, R669 to R682). No rewriter step falls here. Three pull requests
(R669); R195's delivery values respelled here (R670); an alias table in the Web's row
reader (R671); the header's `status` (R672); a single closed value kept in `whole` (R673);
`equalsDefault` `null` with no default (R674); the note `patient_data_claim` (R675); the
telemetry line told the job is a 32 job (R676); `rerunOfJobId` at the Api (R677); a row's
`rerun` and the verdict in the job response (R678); what "the same engine version" means
(R679); `cannot_compare` for a row with no partner (R680); `matches` when nothing is counted
(R681); a per-leaf outcome of `null` (R682). After an independent check (R683 to R694): 31's three log
lines with hashes stay on the condition that no real patient data is processed while a job
below 32 can start (R683); a row not run the same way on both sides matches (R684); a rendered
row's `inputHash` (R685); the number counted, and a missing counted row (R686); a source of
storage 12 refused (R687); a list of marked values kept (R688); `check_result` on a node
that is not a check (R689); R679's effect stated (R690); extraction rows first (R691); four
views may change (R692); the verdict stamped at the seal (R693); the origin `default` stays
(R694).
The revised plans are `../plan-30-record-names.md`, `../plan-31-kept-values.md` and
`../plan-32-rerun-comparison.md` (five tasks each), not approved. Then R695 to R700: R685
inside node hash definition 8; a run-dependent `computed` or check row; a failed rerun; the
`check_result` file unmarked; where `whole` is carried; a rerun sealed when it finishes.

**The plan for area 16, the log, release and the recorded copy, ruled 2026-12-26**
(`design-rulings.md`, R701 to R716). No rewriter step falls here. Three pull requests
(R701); the log's route `RecordEvents` (R702, which amends R286); seven common members
(R703); a partition of its own (R704); the zip as a new route (R705); the address read when
the job started (R706); a reason's stored form, length and reader (R707 to R709); a bound of
1,000 entries (R710); a copy recorded twice accepted (R711); how long the page retries
(R712); the previous-run picker in area 19 (R713); "not found" for another account (R714);
area 17 takes R106 with R237, R46 and R24 (R715); the example package `release` (R716). After
an independent check (R717 to R723): who may release (R717); a release during a drain
(R718); a send whose text is gone (R719); a failed send retried (R720); a copy in a failed
job (R721); an emailed job's release (R722); the "7 days" sentences (R723).
The revised plans are `../plan-33-events-log-and-copy.md` (six tasks), `../plan-34-release.md`
(six tasks) and `../plan-35-release-and-log-screens.md` (three tasks), not approved. Then R724 to
R728: the retry's count; which hand selections are recorded; the line for an account that
cannot yet release; the example package's second input; one orchestration for each try.

**The plan for area 17, delivery, ruled 2026-12-27** (`design-rulings.md`, R729 to R743).
One new rewriter step: `email` taken out of a folder that lists both `email` and `pdf`
(R731). Three pull requests (R729); a check may not take its whole result from another node
(R730); a deliverable's `empty` on its row (R732); hashes of each attempt (R733), a bundle
(R734) and the body (R735); Sent Items off for every message (R736); the footer on older
jobs' PDFs (R737); what a message names (R738); a failed 32 job's message (R739); grid
tables (R740); two shared changes reaching today's jobs (R741); History's lines (R742);
R727's way withdrawn (R743). After an independent check (R744 to R752): the fixture's check
fails with `first` (R744); the pipeline never drops or repeats a line (R745); a literal
`failWith` for a check built with `object` (R746) and its other members `null` (R747); a
check may read another check (R748); a failed job's message after the seal, as a log entry
(R749); `plain()` and a table's blocks (R750); the Web's three call sites (R751).
The revised plans are `../plan-36-publish-rules-and-empty.md` (four tasks),
`../plan-37-delivery-row-and-messages.md` (six tasks) and `../plan-38-grid-tables.md` (five
tasks), not approved. Then R753 to R758: Markdig stays at 0.41.3 with a guard that compares;
the whole document without grid tables when it trips; a table drawn stacked; `failWith:
null` for a check that reads another; the Profile card's preview at 31; no log entry for a
failed job with no address.

**Area 18** (ruled 2026-12-27, `design-rulings.md`, R759 to R771): three pull requests,
which makes forty-three plans (R759): step 62 and the proof over all 25 fixtures; the bulk
publish door; the list of every drafted sentence, for the owner's sitting (R760). The door
does not publish a public package (R761), formats before it publishes (R764), takes one
package for each call (R767), and records a run in the script's file (R765). Three choices
of 31's notes stand (R762); the agent writes each generated classifier's question (R763; nine questions since R895, with a classifier on `counselling`'s offered macro, where plan 39 first said seven);
the report's `review` member (R766); how a pin is set back is area 20's (R768); the door is
tried on dev only (R769); steps 57c and 63 are in § 4 (R770); the runs on dev are read by
an agent the owner starts (R771). After an independent check (R772 to R779): the pin move
for a public package and its guard (R772); a version not the latest refused (R773);
"public" by registry (R774); a republished version reused (R775); `self_read` (R776);
the filled `review` entry beside the script's record (R777); the swap inside a drain
(R778); `changes` may be `null` (R779). The revised plans are
`../plan-39-last-steps-and-proof.md` (four tasks), `../plan-40-republish-door.md` (five
tasks) and `../plan-41-sentence-list.md` (one task), not approved. Then R780 to R786: the third
package waits for the other agent's reply; the source test of R772 after formatting; the
migration report carried; the script refuses a write run outside a drain; the `to` call on
substitutes until area 20; `republishedFrom` optional; the test that every step is built.

**Area 19** (ruled 2026-12-27, `design-rulings.md`, R787 to R797): two pull requests, which
makes forty-four plans (R787): the picker, the browser's record check and the three notes
that say 31; a corpus of the 25 fixtures at 32 and the proof over them. A hand-released
deliverable in the picker (R788, R789); 32's own replay in the browser (R790); the notes
(R791); the corpus in the repository (R792); no screen says "31" for a 32 job (R793);
`no-store` on the job, rows, record and log answers (R794); what a builder may fix (R795);
a rerun's line and the Rerun button left to Milestone 41 (R796, R797). After an independent
check (R798 to R802): `no-store` on the stream and the zip too; the picker's log read can
schedule an owed send; the notes follow what the engine admits; a record of another
version is not checked; two SNOMED ids allowed in the corpus. The revised plans are
`../plan-42-picker-check-and-notes.md` (five tasks) and
`../plan-43-web-corpus-and-proof.md` (three tasks), not approved. Then R803 to R809: five
other routes stay without the header; the log read only for a run with a blocked
deliverable; the picker's line after a failed read; an unknown version prints one line;
the corpus's `job.json`, its six files and the preview test's own text.

**Area 20** (ruled 2026-12-27, `design-rulings.md`, R810 to R825): four pull requests, which
makes forty-seven plans (R813): the pins and the public packages' 32 source; the ruled
wordings and the Profile preview; 32 in the compiled-in lists, the contracts and the
release document; the refusal below 32. A route pair for public pins (R810); a stored
`latest` pin recorded and set back as exact (R811, correcting R161) under a guard (R812);
the content pull request as a draft (R814); a public package tried on dev as an account's
own (R815); the last step as a setting, after no 31 job is scheduled (R818, R819); the one
account's own package after the other agent's reply (R820); the Web before the engine
(R825). Two steps cannot be undone: the first public tag at 32, and deleting the two
agents with the MCP app stopped. After an independent check (R826 to R834): the pin move
by account from the record (R826); two drains with one fictional 32 job in production
between them, and `general` tagged last (R827); the registry as the proof of a package's
32 version (R828); the contracts merged after go (R829); Create shows the refusal on load
(R830); one list for the whole runbook (R831); fix forward after the first tag (R832); the
refusal's plan built without Part C (R833; **changed 2026-12-28 by R945:** `../plan-46-lists-contracts-and-release.md` is built last, after `../plan-47-refusal-below-32.md`, and a later rebase of its branch is a runbook step of its own before the dev run, made by a build session the owner starts); the operator's pin moved by the route (R834).
Found by the check and corrected with no ruling: a first release with 32 off; production's
settings for 32 as a precondition; the refusal reaching Resume and Reschedule; four more
steps that cannot be undone (the contracts' release, the first Resume, the messages, the
first record at storage 13). The revised plans are `../plan-44-public-pins-and-packages.md`
(four tasks), `../plan-45-wordings-and-profile-preview.md` (two),
`../plan-46-lists-contracts-and-release.md` (three; it holds the owner's runbook, 31 steps
when first written, 34 after the second read, 35 after the third and 36 since the fourth)
and `../plan-47-refusal-below-32.md` (four), not approved. Then R835 to R842: the
contracts merged with 32 still a preview before the first release, as 31 did; a third
direction that writes `latest` again; a job parked below 32 ended as failed at Resume; the
refusal's sentence in `clinician-sentences.md` with its earlier draft; the fictional 32
package tried on dev; version numbers proposed by the builder and named by the owner.

**The second independent read of plans 20 to 47** (2026-12-27, `design-rulings.md`, R843 to
R870): ten readers, one for each area from 11 to 20. Five plans were not buildable or not
safe as written: `../plan-26-generated-classifier.md` (one task's types),
`../plan-32-rerun-comparison.md` (the rerun's reason and the verdict's stamp),
`../plan-38-grid-tables.md` (the guard), `../plan-42-picker-check-and-notes.md` (where the
header is set) and the runbook of `../plan-46-lists-contracts-and-release.md`. All ten areas
are revised. The runbook was then 34 steps (35 since the third read, with every step from 17 on one higher; § 11.2 has the numbers as they now stand); those that could not be undone were 9 (the contracts
list 32 as supported), 15 (the first record at storage 13), 19 (the first public tag at 32),
23 (Resume), 25 (the messages to account owners) and 33 (the two agents deleted, the MCP app
stopped), and the last point of return for clinicians is before step 21, when `general` is
tagged. The 32 copies of the edge tests live in `tests/Fixtures/V32EdgeTests/`, made by
`../plan-17-quoted-and-evidence.md`. Then R887 and R888 rule the detector's time limit, 300 seconds, and its 8 MiB cap, once its recordings were made. Before them, R886 adds a closing sentence to the engine's marker sentence after two trials (`../model-trials.md`). Before it, R871 to R885 rule fifteen points the revisions left: a larger trial before the owner chooses on the instruction's old line (R871), the guard's two additions (R872), the four refused rule forms (R874), a stale stored plan refused on dev (R877), the sweep's second look for a release reason (R880), and the scenario of the eleven fixtures with no default (R882; replaced by R909, below).

**The third independent read of plans 20 to 47** (2026-12-27, `design-rulings.md`, R889 to
R916): ten readers again, one for each area, each reading the plans before the second
read's findings; 169 findings. Plans 38 and 40 were not safe as written; plan 34, the
second task of plan 43 and the first two tasks of plan 46 were not buildable, and the
runbook was not yet safe in two places. All ten areas are revised again. The rulings: the
grid-table guard takes a lone `+` out only on a line with a rule segment (R889), and
`For(32)` gives 31's pipeline (R890); a delivery row is written as soon as its result is
final (R891), and the link-only send after a release to the chart has its own reason
(R892); the door checks the version it is about to publish (R893) and its list says which
versions are for this engine, in place of the script's skip by record (R894); a ninth
question in step 62, for `counselling`'s offered macro (R895); R619's words tried with the
question after the note, with the same answers (R896; `../model-trials.md`); the second
case of R664's warning (R897); notices for an author's `=== false` and for any other
refused read of an answer (R898); the one narrowing, a `filter` on `item.value !== null`
(R899); `onEmpty` on a `call` asked only when the returned node completed (R900); the
formatter splits an array's line that holds a lone break (R901); a number with an `enum`
not kept (R902); a need that fails to evaluate counts as holding (R903); a rerun's seal
that never fails for the comparison (R904), a rendered row's hash left out only for a
marker spot (R905), an extraction row never counted (R906); R692 read to cover a fifth
view (R907); three points of the release (R908); **one scenario rule for all 25 fixtures,
`default` where it composes a deliverable and otherwise the first by name that does,
replacing R882 and the scenario half of R868** (R909), run from 32 copies of the scenario files that
`../plan-39-last-steps-and-proof.md` has the builder write; the Web corpus holds every
row's text and an empty log (R910); "Verify: not checked" (R911); a plain 403 from the
stream (R912); `oldestAt32Loads` with the start check (R913); the content merge as a step
(R914); the runbook's package (R915); who makes two commits, and the order of the tags
(R916). The runbook was then 35 steps (36 since the fourth read; § 11.2). **Then R917 to R930 rule fourteen points the
revisions left:** release instances are purged only where every kind has its entry
(R917); the 25 scenario files for 32 are written by hand (R918), chosen on 31's captures
(**corrected 2026-12-28, R937:** the captures are 30's, held in 31's fixture set) and confirmed at 32 (R919); `../plan-26-generated-classifier.md`'s steps stand after 57f
(R920); every 32 job checks its models again after its drain wait (R921); a `reduce` over
a `map` that adds zero is accepted for now and counted (R922; **replaced 2026-12-28 by R949**); a bare `item.<member>` in a
list operation is rewritten as native (R923); a named start takes any finished source
(R924); a check loop's leaf over another check's `.items` is refused (R925); delivery
words are respelled only where a row is written (R926); `markerSentence` on a row that
never composed is `not_sent` (R927); an author's sentence in a classifier (R928); R868's
"opened again" is Create opened again (R929); and six choices of the revisers stand
(R930).

**The fourth independent read** (2026-12-28, `design-rulings.md`, R931 to R960): eleven
readers, one for each of areas 11 to 20 and one across all 47 plans, after the owner
ordered every "not checked" item checked. Across the plans every name, file and number
tested agrees and each of the 86 numbered steps of § 4 has one builder; the rewriter's
stated order held a cycle, now removed (§ 5; R960). Thirty points are ruled: two more
rules for the grid-table guard (R931); a release in which a send was accepted never ends
failed (R932), the door reads the kinds first (R933), "scheduled again" means a failed
orchestration (R934), and four small points of the release (R935); a possible delivery
counts as accepted (R936); a 32 scenario file pins only what the 30 file pins, and the
captures are 30's (R937); `edge-flag` is the one fixture whose scenario composes nothing
(R938); **the Web corpus drives 32's delivery runner on a fake host, and builds the
record's header and the job file from one fictional job state, so its records hold
delivery rows and its floor is 24 composed records** (R939, refining R807); the tests "on
every scenario" of plans 24 to 26 run over the snapshot runs, the edge tests and each
plan's example, and plan 39 runs the two gate properties again (R940); the model check
stands after the header's first call, a failure is a fifth failed ending with the
clinician's message, and Resume's gate keeps only the below-32 half (R941); a 32 job
accepted during a swap's drain ends failed (R942); three points of plan 47 (R943); the
build runbook's section for area 20c (R944); plan 46 built last (R945); the contracts
released at the runbook's step 3 (R946); the false case of `oldestAt32Loads`, and the
route's 32 version as the oldest that passes the check (R947); the eleven example
packages tagged before the second drain (R948); arithmetic keeps nullability (R949,
replacing R922); step 51 re-keys earlier notices (R950); four points of the formatter
(R951); a list rule's time reported with the job's replays (R952); a folder's item in an
author's sentence (R953); reads of an earlier pass (R954); a generated classifier's
`parent` and `id` (R955); an `if` between checks (R956); a comparison-only read that
fails (R957); a source with no rows (R958); today's words on screen until Milestone 41
(R959); the rewriter's tail (R960). The runbook is 36 steps (§ 11.2). Corrected after the
rulings: the packages with no 31 request are two, not three (R937). Then R961 to R972 rule
what those revisions left: the provenance contract released as `v2027.01.1` at step 3 and
under the next number at step 10 (R961, reversing R946 on the number); order places no
plan fixes filled by step number (R962); R877 for plans 24 and 26 (R963); four points of
the release, with `tries_spent` as a reason word (R964); R949's wider reach and a question
to the other agent (R965); six choices of the formatter's plans (R966); the guard written
on a heading node (R967); three stated costs (R968); five readings (R969); a history line
of its own for a 5 to 30 job that Resume ends (R970); the owner opens the content
repository's draft pull request (R971); and no fifth read of whole plans (R972). Then the
other agent's replies of 2026-12-28 (`../other-agent-replies-2026-12-28.md`) and R976 to
R980: at most 25 ids in one lookup (R976, closing R564); the third package in use is an
account's own, republished at a model swap like any other and reaching 32 only by its
owner's import and publish (R977, closing R780 and R820); the last step deletes only the
two agents the engine uses, of thirteen that carry the tool (R978); dev refuses below 32
before production's last step (R979); the words of a description's `type` are asked again
(R980). No stored rule in production uses arithmetic; no job is in flight; no account
holds a stored pin on public `test/general`, which is in use through the default.

### 9.3 The six slices as they now stand

32 is one version, built in ordered slices. It is publishable on the dev app from the first
slice and refused in production until the last (`producers.md`, round 10; `triage.md`).

| # | Slice | Parent | What the migration gains there |
|---|---|---|---|
| 1 | Files and the converter | #1605 | `entry.default` and macro choices, `source.extract`, the email body's channel, transcript inputs, the locale (steps 5, 31, 32, 32a, 32b, 33a to 33d, 34). The line-ending switch is its own plan before the converter |
| 2 | Producers, and the nodes that name what answers them | #1606 | named formats, the union and `check_result` list files, the Markdown formats, `x-evidence`, `using`, `prompt.format`, `expect.reads`, the formatter (steps 35, 35a, 35b, 36, 37, 39, 41, 44, 46); the four concept nodes by hand (step 61) |
| 3 | The rule language and classifiers | #1607 | a classifier's `question` and the empty member written before it, the refused forms on a `judgement`'s answer, `onEmpty` on `computed` and `call` nodes (steps 42, 47, 47b, 57, 57a, 57b) |
| 4 | Gates | #1608 | flow nodes' `if`, `alwaysRun`, the unwrap, classifiers moved into macros with their settings, gates removed, the three gate hand edits (steps 38, 50, 51, 51a, 52, 53, 53a, 54 to 56, 58, 58a, 59; step 47b again, for a moved classifier) |
| 5 | Record, review and delivery | #1609 | the placements plan, first in the slice, with the macros round: `prompt.markers`, the named placement forms, the marker wording (steps 45, 48, 49) |
| 6 | Names, migration and the production switch | #1610 | the migration's last steps, the bulk publish door, the sentence review, the production switch |

- **A lettered step is listed in the slice its row in § 4 names.** Where the row says "not
  ruled; step N is slice M's", the step is listed beside step N, and which plan builds it is
  still not ruled (§ 14.1, items 25 to 27). That holds for steps 32a, 32b, 33d, 35a, 35b, 47b,
  51a, 53a, 57a, 57b and 58a. Steps 33a, 33b and 33c are slice 1's by their own rows.
- **Lettered and other steps that no row places in a slice:** step 5a (not ruled); step 29a and step 29b
  (stage 2 of the renames plan, R163 and R197; 29a reads `itemLabel`, which that plan removes);
  step 60a (the locale's plan in slice 1, R210); step 37a (the first plan that changes the dialect, not the scaffold); step 40 (slice 3,
  R169); step 60 (first in the line-endings plan, R153).
- **Built before the slices:** steps 1 to 3 in the scaffold, and steps 4, 6 to 30 (29a and 29b
  excepted) and 43 in the renames plan (§§ 4.1 to 4.3 and 4.5).
- **Slice 6 no longer holds the renames.** It "keeps the migration's last steps and the
  production switch" (`triage.md`, the change of 2026-12-21).
- **The sentence review runs once, in slice 6,** and covers the sentences slices 1 to 5 add
  (`names.md`, ruling 19). The ruling says "after the renames"; it was written when the
  renames were in slice 6, and they are the second plan now (`migration-round.md`, A16). That
  is the review of the author sentences. The 63 clinician sentences are drafted already, in
  `clinician-sentences.md`, and the owner rules them in one sitting (§ 1.1;
  `design-rulings.md`, R85 and R87).
- **The formatter is built in slice 2** (`package-questions.md`, P42).
- **The switch that combines classifiers is not built** (`package-questions.md`, P3).
- **"The migration's last steps" in slice 6 are the three packages rewritten by hand**
  (step 62; `migration-round.md`, A21) **and whatever rewriter steps the earlier slices left**
  (`design-rulings.md`, R60).
- **Slice 6's plan lists anything outside the engine that reads the format.** Each is released
  before the engine, in step 1 of the switch (§ 11.2; `design-rulings.md`, R60).

## 10. The operator's door, and going back

### 10.1 The bulk publish door

- **Ruled 2026-12-28 (R977):** production's third package in use is an account's own (its
  full name starts with `acct-`, and it is held in an account's registry; the note of
  2026-12-24 had left the prefix off). The door republishes it at a model swap as it does
  any account's package. It reaches 32 only when its owner asks, by importing and
  publishing it; the door migrates nothing. R780 and R820 are closed.

- **32 has one operator door of its own: a bulk publish** (`migration-round.md`, A9). It is
  built in slice 6 (`plan-01-scaffold.md`, the stale list).
- **Why it is needed:** a job is refused at its start when the deployment serves another model
  version than the package pinned, with a sentence saying the package must be published again.
  So at a model swap every package in use is republished before it runs
  (`package-questions.md`, P25). **Ruled 2026-12-24:** the same holds for a service's
  edition, and the door is run at each move to a new SNOMED edition, at least twice a year,
  to keep within the licence's 180 days (`design-rulings.md`, R224; part 04 § 3.5).
- **The swap is expected.** 32 goes to production on today's closed-weight stand-in, and the
  open-weight models are chosen later (`package-questions.md`, P29). Milestone 43 owns the
  choice. The test a model must pass is not ruled (`design-rulings.md`, R88).
- **The other doors of 31 are not rebuilt for 32:** migrating a package, listing outstanding
  hand edits, restoring pins (`migration-round.md`, A9).
- **Its route is under `Operator/`** (`design-rulings.md`, R59). The Functions host reserves a
  route that begins with `admin` and never maps it (the repository's `AGENTS.md`, "An HTTP
  function whose route begins with `Admin` answers 404").

What the door does (`design-rulings.md`, R59):

- **It runs only when the owner starts it, by hand, each time.** Nothing schedules it.
- **It takes every 32 package in use:** the public ones and accounts' own.
- **It publishes each again with the same content against the current catalogue, as a new
  version,** and moves each pin from the old version to the new one.
- **A package that fails to publish keeps its old pin.** The run's answer lists it with its
  sentence, and the run does not stop at the first failure. By P25 such a package is refused
  at its next job.
- **It records one entry for each package:** the old version and the new, or the refusal.
- **It sends nothing to account owners.** The owner tells them (§ 2; `design-rulings.md`, R61).

31's own republish path for a library break point republished the affected versions, moved
their pins and told the owners (31 part 10 § 1.7). **Read on 2026-12-23:** 31 built no such path.
Its code holds the check that comes before one, `scripts/rerender-workflow-packages-v31.cs`,
which re-renders the published corpus offline and lists differences, and an empty list of
break points (`V31/EngineBreakPoints.cs`, "None yet"). Nothing in 31 republishes a version
or moves a pin for a break point. So the door of R59 is new code
(`design-rulings.md`, R59 and "31's republish path"). The scaffold makes the 32 form of the
re-render script (`design-rulings.md`, R171). R59 rules what the run's answer and each entry hold. **Ruled since:** the route is
`POST Operator/RepublishPackages`, with `write` absent or `false` answering a preview; the
shape of the answer and of each entry is slice 6's plan (`design-rulings.md`, R170).

**Ruled 2026-12-27** (`design-rulings.md`, R761, R764, R765, R767, R769), and it changes
the list above:

- **The door does not publish a public package.** It answers "not republished: public" for
  one. The engine publishes no public package today: the content repository's CI does, on a
  tag. So the operator tags the content repository, and the door then moves each pin that
  is exactly the old version to the new one (R761, which amends R59).
- **The door takes one package for each call, and a second route lists them.** The script
  walks the list (R767).
- **It formats a package before publishing it again, and says so.** "The same content"
  means the same meaning; the source hash may move (R764).
- **A run is recorded in the script's record file in the operator's folder,** and the new
  version's publish record carries `republishedFrom` (R765).
- **Before the switch the door is tried on dev only** (R769).
- **A pin is moved to a public package's new version only by a call that names `to`,**
  refused unless `to` is a 32 version of the same package, newer, and equal in source apart
  from the manifest's `version` (R772). "Public" means held in a public registry (R774).
- **The door refuses a version that is not its package's latest** (R773), and reuses a
  version already republished from `from` (R775).
- **The door's own publish writes no pin.** The publisher's two paths of 31 write the
  publishing account's pin with no test of its old value (read,
  `V31PackagePublisher.cs:398-422`), so a `latest` pin would become exact.
- **An exact deployment default is not moved by the door:** it is an app setting, and the
  answer says to move it by hand.
- **A model swap and the door's run happen inside a drain** (R778).
- **Ruled 2026-12-27** (R861 to R863): the door reuses a republished version only when it is
  the package's latest and was published for the models and editions the host serves now;
  the door's list carries `republishedFrom`, and the script skips a version it made itself
  (**withdrawn 2026-12-27** by R894, below);
  Resume, and a schedule's timer in a 32 job's own run (**since R921 of 2026-12-27, every 32 job after its drain wait and before its first node,** by one more activity for each 32 job; **placed 2026-12-28 by R941:** after the header's first call, a failure ending through the orchestration's own failed ending as a fifth ending with the clinician's message, and Resume's gate keeping only the below-32 half; a 32 job accepted during a swap's drain so ends failed, R942), check the model version again, so a
  job parked or asleep across a swap does not run an old version against a new model
  (`../plan-40-republish-door.md`, `../plan-47-refusal-below-32.md`).

- **Ruled 2026-12-27** (R893, R894; `../plan-40-republish-door.md`): the door runs the
  start check on the version it is about to publish, and publishes nothing and moves no pin
  when it fails. The door's list says for each version whether it is for this engine
  (`forThisEngine`); the script sends every listed version that is not, and the skip by
  the script's own record is withdrawn. A public version that is its package's latest and
  is for this engine is answered "nothing to do", and counts as done.

An example, as R761 leaves it. A model swap leaves three 32 packages in use: two public and
one account's own. The owner tags the two public ones in the content repository, whose CI
publishes them; the door publishes neither. The owner then starts the script. For each
public package the door moves each pin that is exactly the old version to the new one. The
account's own package fails to publish. Its pin stays, the answer lists it with its
sentence, and by P25 its next job is refused.

### 10.2 No rollback script

- **There is no rollback script of 31's kind and no restore door** (`migration-round.md`, A9).
- **The switch records the pins it moves.** Before the first, it writes a record of every
  account pinned to an exact version of a public package: account id, package, old version,
  new version. Going back for those is setting each pin from the record, by a script slice
  6's plan writes. For an account on `latest` or with no pin, going back is setting
  `WorkflowPackages__Default` to the exact 31 version (`design-rulings.md`, R161).
- **Corrected 2026-12-27** (`design-rulings.md`, R810 to R812): an account's stored pin is
  used before the default (read, `WorkflowPackagePinResolver.cs:36-66`), so a stored
  `latest` pin does not follow `WorkflowPackages__Default`. The switch records each stored
  `latest` pin too, and going back writes it as the exact 31 version. A pin is set back
  only when it is exactly what the switch wrote. The pins are listed and moved through an
  operator route pair of the switch's own, `Operator/PublicPins`.
- **Ruled since** (R826 to R834): a move takes a list of `{ account, expected, to }` from
  the record, each written only if the stored pin is still the one expected; the list gives
  every account's stored and resolved pin; a 32 version is a package's own by the registry
  alone (the newest below 32 to the oldest at 32); after the first public tag going back is
  by pins only and the build is fixed forward.
- **Going back is setting a pin,** since 31 keeps running (`migration-round.md`, A9). 31's
  code is frozen and stays as built (`plan-01-scaffold.md`, the freeze).
- **A 32 record made while 32 is on dev need not stay valid.** The record's one storage version
  changes in place on dev and is fixed at the production switch (`package-questions.md`, P37).

## 11. Turning 32 on in production

### 11.1 Before the switch: preview on dev

- **32 is a preview version on the dev app from the scaffold on.** A host admits it only when
  `WorkflowPackages__PreviewSpecVersions` lists 32 (`plan-01-scaffold.md`, D9 and the owner's
  action 4).
- **In production it is refused until the last slice** (`producers.md`, round 10;
  `triage.md`). A host that does not admit 32 answers S09-001 to a publish, an import or a pin
  of a 32 package and writes nothing (`plan-01-scaffold.md`, Task 8).
- **A defective `agents/v32/` must not stop a production host:** the V32 catalogue is resolved
  at startup only when 32 is admitted (`plan-01-scaffold.md`, D9).
- **No 32 version is published to a public registry while 32 is a preview,** since dev and
  production share the public registries (`plan-01-scaffold.md`, "Global Constraints").
- **The contract repositories carry 32 as preview** on their own branches, with `supported`
  ending at 31 (`plan-01-scaffold.md`, D12 and Task 4).
- **Packages on dev are published again after each slice** (`migration-round.md`, A15).
- **A job on a 32 package that was published on dev before a later plan changed its stored
  form is refused at its start,** never run with a missing member read as a default; the
  owner publishes it again (`design-rulings.md`, R877; `../plan-28-numbered-placements.md`,
  `../plan-29-marker-sentences.md`, `../plan-30-record-names.md`). **Ruled 2026-12-28
  (R963):** the same holds for `../plan-24-flow-node-if.md` and
  `../plan-26-generated-classifier.md`, each of which adds a member to the stored plan.
- **The slices are tried on dev through the Api and scripts.** The Web work of Milestone 40 is
  the smallest that lets a release be tried (`package-questions.md`, "Not questions after
  all"; `review-delivery.md`, ruling 9; `design-rulings.md`, R25).

### 11.2 The switch

**32 is turned on in production in 31's order** (`migration-round.md`, A19):

| Step | What happens | From |
|---|---|---|
| 1 | The content repositories release, before the engine, with anything else outside the engine that reads the format. Each content release is a separate pull request, and the owner approves each one before it merges | `migration-round.md`, A19; 31 part 10 § 1.6, index step 1; `design-rulings.md`, R60 and "Four points on timing" |
| 2 | A drain, so no job spans two builds | `migration-round.md`, A19; 31 part 10 § 1.6 |
| 3 | The engine is deployed with 32 on | `migration-round.md`, A19 |
| 4 | The public packages are migrated and published. The pins to each move in the same step | `migration-round.md`, A19; `design-rulings.md`, R60 |

- **The owner's approval of each content release is part of step 1.** It is a step of the
  switch, not an open question and not something owed (`design-rulings.md`, "Four points on
  timing").
- **32 goes to production on the closed-weight stand-in,** without waiting for the open-weight
  models (`package-questions.md`, P29). Milestone 43 owns the choice of those models. **Not
  ruled:** the test a model must pass. The agent's draft (open-weight, runnable where patient
  data may go, acceptable notes on the fictional fixtures against the stand-in's) has no
  measure for "acceptable" (`design-rulings.md`, R88).
- **The record's storage version, 13, is fixed at the switch** (`package-questions.md`, P37;
  `design-rulings.md`, R27).
- **Go or no-go is the owner's word,** after an agent has read one run on dev of each migrated
  public package (§ 7; `migration-round.md`, A8). There are no measured conditions
  (`design-rulings.md`, R60).
- **Pins to a public package move with it.** When a public package is published at 32, the
  operator pin, the production pin and every account pinned to it move to the 32 version in
  the same step (`design-rulings.md`, R60). Before the first pin moves, the switch writes a record
  of every pin it will move (§ 10.2; `design-rulings.md`, R161). Not checked: whether any account is pinned to a
  public package today.
- **An account's own package is not touched** (§ 2; `design-rulings.md`, R30 and R60).
- **What outside the engine reads the format is listed by slice 6's plan,** and each is
  released before the engine, in step 1 (`design-rulings.md`, R60).
- **No owner is told by the engine.** The owner tells each account's owner by email
  (§ 2; `design-rulings.md`, R61).
- **31's detail for these steps is kept where no ruling changes it:** each content release is
  a separate pull request the owner approves; the preview setting is removed in the deployment
  that turns the version on, since the engine does not start while the setting lists a version
  the build already admits; the public packages migrate in one pull request in
  `consultologist-workflows`, tagged one for each push, with a live smoke run each (31 part 10
  § 1.6). **Changed 2026-12-27:** at 32 the tags are made inside the second drain, where no
  job runs, so there is no smoke run for each. The proof before `general` is tagged is the
  pin list's `oldestAt32Loads`, which loads the version as a job start would and includes
  32's start check of its models, services and detectors (`design-rulings.md`, R827, R828,
  R913; `../plan-44-public-pins-and-packages.md`).
- **The four-step table above is 31's order and predates the runbook.** The switch as it
  now stands is the owner's runbook in `../plan-46-lists-contracts-and-release.md`, 35
  steps since the third read (`design-rulings.md`, R827, R835, R914 to R916). It has two
  drains with a fictional 32 job between them; the content pull request is merged in a
  step of its own before the second drain, the owner confirming that the merge publishes
  nothing (step 17, R914); the eleven example packages are tagged first, `test/general`
  and `general` last (R916, whose "twelve" counts eleven examples in the vendored index).
  Steps that cannot be undone: 9 (the contracts list 32 as supported), 15 (the first record
  at storage 13), 20 (the first public tag at 32), 24 (Resume), 26 (the messages to account
  owners) and 34 (the two agents deleted, the MCP app stopped). The last point of return
  for clinicians is before step 22, when `general` is tagged; after step 20 a fault is
  fixed forward (R832). The runbook's fictional package is one of the five concept
  fixtures, and its production job proves the detector too; only the converter stays
  unproved (R915, changing R884). The owner makes the two commits that move the engine's
  pins (steps 3 and 10), and the second drain's length is not measured (R916).
- **Since the fourth read (2026-12-28) the runbook is 36 steps,** and the numbers in the
  bullet above are the third read's (`design-rulings.md`, R944 to R948;
  `../plan-46-lists-contracts-and-release.md`). What changed: plan 46 is built last
  (R945), and a new step 6 brings its branch to `m40-build`'s head by a build session
  the owner starts, before the dev run; the step that follows go then moves pins only.
  **The eleven example packages are tagged at step 19, before the second drain** (R948,
  changing R827 and R916), after a read of the pin list that stops if any account's pin
  names an example; only `test/general` (step 22) and `general` (step 23) are tagged
  inside the drain, which begins at step 20. **Steps that cannot be undone: 3 (in one
  respect: a published contract version is never withdrawn), 10, 16 (in one respect), 19,
  25, 27 and 35.** The last point of return for clinicians is before step 23; a fault is
  fixed forward from step 19 (R832); the refusal below 32 is never unset from step 34.
  **Step 3 is a release of each contract under numbers the owner chooses,** with the
  provenance contract's `v2027.01.1` kept for the release that lists 32 as supported
  (R946). **Not settled:** `../plan-01-scaffold.md`'s D15 and R262 put `v2027.01.1` on
  that contract's `m40-build` now, and a test holds it, so releasing at step 3 under
  another number needs one change there that no plan's task holds; plan 46 lists it for
  the owner before step 3. **Ruled 2026-12-28 (R961), which settles it and reverses R946
  on the number:** step 3 releases the provenance contract as `v2027.01.1`, the value
  plan 01 already put on its `m40-build`, and step 10's "supported" release takes the
  next number the owner chooses (plan 46 holds the stand-in `v2027.01.2` until go). 32's
  record is one content released twice, which is how R203's "one contract version for
  32" now reads. **Where `oldestAt32Loads` is false** for `test/general` or
  `general`, the runbook says what is done, and the route's 32 version is the oldest
  version at 32 that passes the check (R947, changing R828 on that point). The build
  runbook has a section for this plan's area: its pull request is a draft the driver
  never merges, and its contract commits stay on a branch of their own (R944). **Ruled
  2026-12-28:** a 5 to 30 job that Resume ends gets a history line of its own, a draft
  (R970); the owner opens the content repository's draft pull request, for which the
  build runbook has no row (R971); going back accepts any 32 version of the same package
  (R969).
- **As the other agent read production on 2026-12-28**
  (`../other-agent-replies-2026-12-28.md`): four accounts and three stored pins,
  `general@latest` twice and one exact pin on an account's own package; one account with
  no pin; the default is the exact version `test/general@v2026.12.1`; no job in flight,
  scheduled or parked. So no account holds a stored pin on public `test/general`, which
  is in use through the default alone: the runbook's step 22 moves no pin for it and step
  24 moves the default. The runbook stays 36 steps. **Ruled the same day (R977 to R979):**
  the one account's own package reaches 32 by its owner's import and publish, and steps 30
  and 33 hold the last step until it has; step 35 deletes only the two agents the engine
  uses, the owner deciding the other eleven that carry the tool before the MCP app is
  stopped; steps 31 and 32 are done on dev before production's step 35. These are a day's
  facts, read again at step 2.

What a clinician sees at the switch: nothing, until the package their account runs is published
at 32. An account pinned to a public package moves to the 32 version in that step
(`design-rulings.md`, R60). From then their jobs run at 32, with the changes of § 4.12.

## 12. Retiring 31

- **Retiring the old spec versions is #1450, in Milestone 41.** It starts once 32 is in
  production with the public packages migrated and every other owner has been told, with a
  date (`design-rulings.md`, R30). It is done before any UI work. Part of it is engine work
  (`triage.md`, "Moved to Milestone 41").
- **The MCP app stays as it is through Milestone 40,** since 31's agents call it; whether it
  is retired is decided with #1450 (`design-rulings.md`, R141). **Changed 2026-12-25 by R250:**
  the app is stopped in Milestone 40, in the last step below.
- **Until then 31 keeps running,** from its frozen code, and a package left at 31 keeps its
  version and its pin (`migration-round.md`, A8 and A9).
- **Real patient data is not processed until that last step is done and no job below 32
  can start** (`design-rulings.md`, R683; worded "below 32" since 2026-12-27, as R250 is:
  versions 5 to 30 log such hashes too, from shared code). 31's own log lines write hashes of replies and small
  values to telemetry, and they stay in frozen code on this condition. It is confirmed by
  the owner before the step is called done.
- **Slice 6 ends with a last step, after the switch and on the owner's word**
  (`design-rulings.md`, R250). The engine refuses to start a job on any spec version below
  32, with a sentence that points to the migration: the second of #1450's three stages,
  brought forward. Before it, the one account's own 31 package in use is migrated on request
  (A8). After it, the two deployed agents that carry the tool are deleted from the model
  service, the MCP app is stopped, and `Terminology__InfoUrl` is unset; the SNOMED server
  stays. **Ruled 2026-12-28, after the other agent's read** (`design-rulings.md`, R977 to
  R979): the one account's own package is `acct-<root>/test/general/general`, and it
  reaches 32 by its owner's import and publish; until it has, the step is not taken.
  Thirteen agents' latest versions carry the tool, not two: the step deletes only the two
  the engine uses (`test-json` and `concept-extraction`; **changed 2027-01-02, R1039:** of
  `test-json` only the versions that carry the tool are deleted, never version 49, which is
  32's `text_writer`, and never the agent; if one version cannot be deleted, nothing of
  `test-json` is, and the stopped MCP app and the setting are relied on), and the other agent lists the
  other eleven for the owner to decide before the MCP app is stopped, since stopping it
  breaks every one. The dev app calls through the same two agents, so dev refuses jobs
  below 32, and has waited out its own, before production's step. On the deployed build
  `Terminology__InfoUrl` has one reader, which stamps the edition and the server's build
  on every record; what reads it at 32 is still `../plan-47-refusal-below-32.md`'s to
  read. So by the end of Milestone 40 no agent has a tool. **The step ends the way back to
  31,** which rested on 31 still running (A9; `design-rulings.md`, R161), so it is taken only
  when the owner says 32 has run long enough; no number of days is fixed. The rest of #1450
  stays in Milestone 41: refusing publish at old versions, removing the old load paths, and
  the screens for old versions. History keeps opening every record.
- **An account package that was not migrated stops when 31 is retired, and its owner is told**
  (`migration-round.md`, A8). The owner tells them by email, with a date the owner chooses,
  from a list an operator reads from the store (§ 2; `design-rulings.md`, R61).
- **#1604 follows #1450:** the screens for spec versions before 32 are removed, and History
  keeps opening records of every version (`triage.md`).
- **#1404 goes with #1450:** retiring the C# shadow types and renderers, which serve the
  versions up to 30 (`formats.md`, "Moved").

## 13. Changes from 31

"31" here is the 30-to-31 migration and the turning on of 31 (31 part 10).

| Topic | 31 | 32 | Ruling |
|---|---|---|---|
| The rewriter | `WorkflowPackageMigration30To31`, built once | `WorkflowPackageMigration31To32`, grown by each slice | `migration-round.md`, A1 and A15 |
| Older packages | raised through the chain in the same run | told to run `--to 31` first | `plan-01-scaffold.md`, Task 10 |
| Callers | the script, the operator's bulk run, the comparison harness | the script only | `migration-round.md`, A9; `plan-01-scaffold.md`, D11 |
| Who makes a hand edit | the operator | an agent, choosing freely and recording the choice in the notice | `migration-round.md`, A10 |
| Which packages | every account package, by the operator | the public packages and the fixtures; others stay at 31 | `migration-round.md`, A8 |
| The proof | a comparison of every prompt and deliverable with the old version, judged by an agent; an agent's review of each package; a dry run | the package publishes at 32 and an agent reads one run on dev | `migration-round.md`, A7 and A20 |
| The snapshot test | written by the migration from the migrated run | regenerated at 32; guards later slices | `migration-round.md`, A20 |
| Operator doors | `MigratePackage`, `RestorePin`, `OutstandingHandEdits` | a bulk publish door only | `migration-round.md`, A9 |
| Publishing in bulk | the republish path for a library break point republished the affected versions, moved their pins and told the owners (31 part 10 § 1.7; its code not read) | a door under `Operator/` that the owner starts by hand; it takes every 32 package in use, publishes each as a new version, moves its pin, lists each failure and tells no owner | `design-rulings.md`, R59 |
| Rollback | a restore script over an operator door, rehearsed on dev | setting a pin from the record the switch writes, by a script of slice 6's plan; no restore door | `migration-round.md`, A9; `design-rulings.md`, R161 |
| The weekly operator summary | built | left out of the V32 copy | `plan-01-scaffold.md`, D1 |
| When renames are built | with the rest | straight after the scaffold, before the line-ending switch | `migration-round.md`, A16 and A17 |
| Items of a loop over data | named from a field through `itemLabel` | numbered; the report lists each such loop. A loop over another loop's `.items` is named by each element's `title` | `names.md`, H30 and H31; `design-rulings.md`, R22 |
| The heading over each item of a loop's `.content` | written by the loop's standard rendering, `## <item name>` | written by a `rendered` node the rewriter adds after the loop, from the loop's `.items` and the field `itemLabel` named; every reader of the loop's `.content` reads that node | `design-rulings.md`, R1 and R99 |
| Naming a new format file; removing the marker wording | no such steps | done by the rewriter by rule, each with a notice; not hand edits | `design-rulings.md`, R28 |
| An input the migration makes a `transcript` input | a text input with `channel: transcript` | `"extract": { "format": "transcript", "ocr": false }`, `channel: null` | `design-rulings.md`, R5 |
| A hand edit for a node with no derivable gate | no such case | the agent may write `alwaysRun` with its reason; the rewriter never does | `design-rulings.md`, R16 |
| A node that nothing reads | runs on every job | refused at publish unless it carries `alwaysRun` with its reason; the agent may write it in a hand edit, and the node then runs on every job | `design-rulings.md`, R53 |
| A `computed` node that reads a text input directly | the flag as 31 worked it out; not checked for an input with `channel: image` | `dependsOn.model: true`, since the rewriter writes `"ocr": true` on every text input; the author's way out is `"ocr": false`, except for a Markdown input | `design-rulings.md`, R50, R62 and R110 |
| A test's `run` | may be `{}` | holds `locale`, required; the rewriter writes `"locale": "en-CA"` | `design-rulings.md`, R55 and the note on it |
| The agent an agent node names | chosen by the bindings; hyphenated agent names | `using` holds the 31 agent's name in snake_case, and `text_writer` for `test-json` | `design-rulings.md`, R56, R82 and R134 |
| A test on a `judgement`'s answer | any form | the rewriter leaves four: it writes `=== true` for `!== false` and for a bare read, and `=== false` for a bare `!` and for `!== true` | `migration-round.md`, A12; `design-rulings.md`, R65 |
| The settings of a classifier moved into a macro | on the classifier node: `failIfEmpty`, `ordered` | in the macro's `classifier` struct: `onEmpty` and `prompt`, written with the values that keep 31 | `design-rulings.md`, R68 |
| A classifier's question | a hand edit on the prompt's last line (A10-077); the migration left an empty last line in the body | a hand edit in the `question` member, on the node or in the macro's `classifier`; the rewriter first writes `"question": []` and leaves the body as it was | `migration-round.md`, A2; `open-decisions-proposals.md`, E80 |
| A macro whose `if` reads more than one hand-wired classifier | a hand edit: split the macro, or choose its condition (A10-078) | none is moved; each stays a node, the macro keeps `"classifier": null`, and one notice names them | `open-decisions-proposals.md`, E46 |
| A hand-wired classifier with an `if` of its own, or one that does not sit beside the one node that places its macro | no classifier is moved into a macro | it is not moved; it stays a node, with a notice | `design-rulings.md`, R118 |
| An open hand edit and publish | not checked: whether 31's publish reads the report | publish reads only the package, never the notices; a hand edit whose rewriter output is valid is tracked by the report alone | `design-rulings.md`, R120 |
| A per-run macro choice | an optional boolean; the macro's `if` compares it with `=== true` or `!== false` | a required boolean with a default; the `if` is the bare read, with no comparison | `input-kinds.md`, § The input declaration; `open-decisions-proposals.md`, E82 |
| The input an email's body fills | the input named `consult_draft`, by the engine's rule | the input whose channel is `email_body`; the rewriter writes that channel on `consult_draft` when it is a text input with no channel | `package-questions.md`, P12 and P13; `open-decisions-proposals.md`, E83 |
| A format file's `$schema` and the built-in format ids | `urn:consultologist:spec:31:…` | `urn:consultologist:spec:32:dialect`, and the built-in ids under `spec:32`; the rewriter rewrites each, with no notice | `open-decisions-proposals.md`, E5 |
| Reserved ids | 31's list; the migration renamed each reserved id, reported it and rewrote every reference | six more: `title`, `instruction`, `text` and their plurals; the rewriter renames, with a notice for each | `open-decisions-proposals.md`, E21 |
| The union format of an `if` or `case` | written inline in the node's `format` member, as `anyOf` | a format file with `anyOf` at its root, made by the rewriter and named from the node's id | `open-decisions-proposals.md`, E57 |
| A check loop's list of `check_result` | written inline in the loop's `format` | one format file in each package that has a check loop, `check_results` | `open-decisions-proposals.md`, E64; `design-rulings.md`, R81 |
| Two loops over one snippet folder that name different fields | each loop names its items from its own field | a hand edit: every item of the folder gets `"title": ""`, and until the edit the rail names them by the loop's title and position | `open-decisions-proposals.md`, E84 |
| A gate over the size bound | no gates are derived | a hand edit: smaller conditions, or `alwaysRun` with its reason | `open-decisions-proposals.md`, E59 |
| The agent's record of a migrated package | *close enough*, *needs a hand edit* or *ask the owner*, judging each difference from the old version | one entry for each package in the report, with the same three words, judging the run by itself; the owner reads the `ask the owner` entries only | `open-decisions-proposals.md`, E92 |
| Gates the migration writes | written as ordinary `if`s | removed where equal to the derived gate | `gates.md`, ruling 7 |
| Order of the switch | contracts, the build and a dry run, satellites, the bump, public packages, account packages, pins | contracts and anything else outside the engine that reads the format, a drain, the engine, public packages with their pins | `migration-round.md`, A19; `design-rulings.md`, R60 |
| Go or no-go | a gate with measured conditions | the owner's word, after an agent has read one run on dev of each migrated public package; no measured conditions | `design-rulings.md`, R60 |
| Pins at the switch | moved as a step of their own, after the account packages | pins to a public package move in the step that publishes it at 32; an account's own package is not touched | `design-rulings.md`, R60 |
| Telling an account's owner | the republish path told the owners | the owner tells each by email, with a date the owner chooses; the engine builds no notice and the app shows nothing in Milestone 40 | `design-rulings.md`, R61 |
| Retiring the version before | #1450, placed in Milestone 40 | #1450, in Milestone 41; it starts once 32 is in production with the public packages migrated and every other owner told, with a date | `triage.md`; `design-rulings.md`, R30 |

## 14. Not ruled, and left to the plans

### 14.1 Gaps

1. **Where the migration's report is kept at 32,** and what it holds beyond notices, hand
   edits and renames. 31's report also held `options`, counts and compared texts; 32 compares
   nothing (§ 1.2).
   **Ruled:** as at 31, attached to the migrated version's publish record
   (`design-rulings.md`, R145).
2. **Where a package's hand edits and the agent's choices are stored** for the fixtures and the
   public packages. 31 kept `hand-edits/` and `options.json` beside each package; A10 says only
   "records it in the notice". **Ruled:** publish reads only the package, never the notices;
   a hand edit whose rewriter output is valid is tracked by the migration's report alone
   (`design-rulings.md`, R120; § 1.1).
   **Ruled:** as at 31, `hand-edits/` and `options.json` beside each package
   (`design-rulings.md`, R145).
3. **Answered:** the rewriter writes `"question": []` and leaves the body as it was
   (`open-decisions-proposals.md`, E80; step 47b).
4. **Ruled:** the `classifier` struct has `onEmpty` and the whole `prompt`, and the migration
   writes the values that keep 31, so a moved classifier's `failIfEmpty` becomes its `onEmpty`
   (`design-rulings.md`, R68; step 51a).
5. **Answered:** where a macro's `if` reads more than one hand-wired classifier, the rewriter
   moves none, and writes one notice (`open-decisions-proposals.md`, E46; step 53a).
6. **Which notice step 56 writes for which `if`:** "a notice for each one it removes or
   leaves" (`gates.md`, ruling 7) does not say whether every `if` in the package is meant or
   only the gates the 30-to-31 migration wrote, which the source does not mark.
   **Ruled:** one notice for every `if` on a node, saying removed or left
   (`design-rulings.md`, R144).
7. **Answered:** the comparison is replaced by the bare read, and a macro choice is an optional
   `boolean` that a macro's `if` reads and that every read tests in one form
   (`open-decisions-proposals.md`, E82; steps 32, 32a and 32b).
8. **Answered:** the rewriter writes `"channel": "email_body"` on `consult_draft` when it is a
   text input with no channel, and a notice otherwise (`open-decisions-proposals.md`, E83; step 33d).
9. **The id and shape of the `computed` node step 34 adds** (`input-kinds.md`), and who
   writes its derived members in slice 1, before the formatter of slice 2 (§ 5).
   **Answered:** the name `transcript_text` stays (`open-decisions-proposals.md`, E10; § 4.4).
   **Ruled:** the node's id is the input's id with `_text`, its value is `transcript_text`
   of the input's value, with a notice naming it and a hand edit if the id is taken
   (`design-rulings.md`, R150).
10. **Ruled:** the 32 catalogue starts with 31's five agents under snake_case names, so step 39
    writes each 31 agent's name in snake_case, and `text_writer` for `test-json`
    (`design-rulings.md`, R56, R82 and R134; § 4.5).
11. **Ruled:** the rewriter writes `=== false` for a bare `!` and for `!== true` on a
    `judgement`'s answer, and `=== true` for a bare read (`design-rulings.md`, R65; steps 57a
    and 57b). Still with no side chosen: a `\n` literal in a rule. It, with how a part's
    lines are joined, "need a rule in the switch's plan" (`quick-rulings.md`, #1465).
    **Ruled 2026-12-24:** `design-rulings.md`, R198, R199 and R209; § 4.9.
12. **Whether the rewriter writes `\r\n`,** or leaves it to intake (§ 4.1).
    **Ruled:** the rewriter writes it (`design-rulings.md`, R142).
13. **Answered:** the rewriter rewrites every format file's `$schema` to
    `urn:consultologist:spec:32:dialect`, with no notice (`open-decisions-proposals.md`, E5; step 37a).
14. **Answered:** two loops over one snippet folder whose `itemLabel`s name different fields
    are a hand edit; the rewriter copies neither field (`open-decisions-proposals.md`, E84; step 29b).
15. **Answered:** `title`, `instruction` and `text` are reserved at 32, in singular and plural,
    and the rewriter renames such an id with a notice (`open-decisions-proposals.md`, E21; step 5a).
16. **The snapshot:** in which plan it is first regenerated, whether each later slice
    regenerates it when it changes results on purpose, and whether the three hand-rewritten
    packages, which have none, get one (§ 4.10). Also which function or script makes it at
    32, since it is made after the hand edits and not by `Migrate(files)`, and what migrates
    a test an author wrote (§ 4.10).
    **Ruled:** first regenerated in the line-endings plan; regenerated by each later plan
    that changes results on purpose; the three hand-rewritten packages get one in slice 6;
    made by a script of its own; an author's test gets a hand-edit notice
    (`design-rulings.md`, R153).
17. **Ruled:** step 62 is among the migration's last steps, in slice 6
    (`design-rulings.md`, R60; §§ 4.11 and 9.3). **Ruled:** the `max` values of
    `example-nested-note` are 16 and 16, as `stop.max`, checked again at 32
    (`design-rulings.md`, R80 and R136; §§ 3 and 4.11).
18. **Answered:** one entry for each package in the migration's report; the owner reads the
    `ask the owner` entries and the next slice's agent the rest
    (`open-decisions-proposals.md`, E92; § 7).
19. **Ruled:** the bulk publish door is under `Operator/`, is started by the owner by hand,
    takes every 32 package in use, moves each pin, lists each failure, records one entry for
    each package and tells no owner (`design-rulings.md`, R59; § 10.1).
20. **Ruled:** go or no-go is the owner's word; pins to a public package move with it; an
    account's own package is not touched; what outside the engine reads the format is listed
    by slice 6's plan and released in step 1; the last steps are step 62 and the rewriter
    steps left over (`design-rulings.md`, R60; §§ 9.3 and 11.2).
21. **Ruled:** the owner tells each account's owner by email, with a date the owner chooses,
    from a list an operator reads from the store (`design-rulings.md`, R61; §§ 2 and 12).
22. **Step 27 as a step of its own:** no ruling names the rewrite of a read of an `.items`
    element's `label`.
    **Ruled:** it is a step of its own, reported in the renames line
    (`design-rulings.md`, R143).
23. **Which steps are pure renames** for the identity check (§ 9.2).
    **Ruled 2026-12-24:** `design-rulings.md`, R197; § 9.2.
24. **The heading node of step 29a.** **Ruled:** it is a `rendered` node after the loop that
    reads the loop's `.items`; the loop and its `returns` are unchanged, so the loop's
    `format` is too (`design-rulings.md`, R99; § 4.3). **Ruled:** its id is the loop's id
    with `_text`, it carries the loop's `if`, the step writes one notice for each node, and
    it is built in the renames plan, where the rewriter writes its derived members
    (`design-rulings.md`, R163).
25. **Steps 58a and 60a:** which plan builds each, and what each reports
    (`design-rulings.md`, R53 and R55; §§ 4.9 and 4.10). Step 47a is withdrawn
    (`design-rulings.md`, R98).
    **Ruled 2026-12-24:** step 60a is built in the locale's own plan in slice 1
    (`design-rulings.md`, R210).
26. **The steps added from the accepted proposals** (5a, 29b, 32a, 32b, 33d, 35a, 35b, 47b and
    53a): which plan builds each, beyond the slice of the step it sits beside. Step 37a's plan
    is "the first that changes the dialect", and which that is was not checked. **Ruled:** the
    name `check_results` of step 35b (`design-rulings.md`, R81)
    (`open-decisions-proposals.md`, E5, E21, E46, E57, E64, E80, E82, E83 and E84).
27. **Steps 51a, 57a and 57b:** which plan builds each, beyond the slice of the step it sits
    beside, and what each reports (`design-rulings.md`, R65 and R68; §§ 4.7 and 4.9). Also
    whether every `using` that step 39 writes passes publish, since which producers and
    formats each of the five agent entries declares is not ruled
    (`design-rulings.md`, R72; § 4.5). **Ruled 2026-12-25:** `design-rulings.md`, R236; part 04
    § 3.3. Whether every mapped node passes is still not shown.
28. **Ruled:** step 51 moves a classifier only when the node's `if` is `null` and it sits
    beside the one node that places the macro; otherwise it stays a node, with a notice
    (`design-rulings.md`, R118; § 4.7). Counted 2026-12-23: of 9 fixture macros, six
    move and three stay (R135).
29. **Step 55:** what the rewriter writes before the agent chooses the new id (§ 4.8).
    **Ruled 2026-12-27** (`design-rulings.md`, R637): no new id is chosen; the wrapper
    stays, with a hand-edit notice.
30. **Ruled:** no placeholder for a struct that a later plan fills; each plan's reader
    requires exactly the members built so far (`design-rulings.md`, R168; § 4.2).
31. **Ruled:** step 40 is built in slice 3 and reports one line with its count
    (`design-rulings.md`, R169; § 4.5).
32. **Ruled:** the bulk publish door is `POST Operator/RepublishPackages`, with a preview
    when `write` is absent; the shapes are slice 6's plan (`design-rulings.md`, R170; § 10.1).

### 14.2 Places where two notes disagree

1. **Whether a migrated package's inline formats are only on inputs.**
   `formats.md`, lines 14 to 16: "Inline formats are used only on inputs. In the 25 migrated
   fixtures 33 formats are written inline, all on inputs … All 169 nodes name their format."
   Part 01 § 8.1 shows a `for` node with a named list format, and at 31 a flow node's `format`
   is written from its `ret` (31 part 10 § 1.2). See § 14.3, item 1, for what the fixtures
   hold.

No disagreement was found between the notes and part 01 on this topic.

### 14.3 Rulings that rest on something not measured or not checked

1. **Step 35 and the count behind it.** While this part was written, the headers under
   `tests/Fixtures/ByteEquivalence/migrated/` were read with a throwaway script: 41 of the 223
   node and check headers hold an inline `format`, each a `for` node's list such as
   `{ "type": "array", "items": { "$ref": "markdown_block" } }`. So "always named" reaches
   every such loop, and the cost stated in `formats.md` was counted on inputs only. Not done:
   the count with hand edits applied; a count of distinct shapes.
   **Counted 2026-12-24 with hand edits applied:** 40 of 215 node and check headers hold an
   inline `format`, each a `for` node's list, in two shapes: a list of `markdown_block` (38) and
   a list of `plaintext` (2) (`../register-sort.md`, "The 16 checks").
2. **"No-one is depending on these specific packages"** is the ground for A7 to A10. The
   packages in production and who owns them were not checked (`migration-round.md`, "Not
   checked").
3. **The proof shows nothing about the model's replies.** A numbered marker, the marker
   sentence, a question placed after the body, a `null` answer and a generated classifier have
   not been tried on a model (`macros-round.md`, "Not checked or measured";
   `package-questions.md`, round B). The measurements made used the closed-weight stand-in
   and are repeated when a model is chosen (`package-questions.md`, P29).
4. **The four concept nodes have no match rate set** (`migration-round.md`, A14). The one
   measurement, of 2026-12-13, used the stand-in, and the match rate on the model clients will
   use was not checked (`producers.md`, round 9).
5. **The fixtures' tags** were not checked against the latest public packages (`audit.md`).
   **Compared 2026-12-24:** ten public packages have a later tag, v2026.12.1, their 31 form; the
   three compared equal the fixtures with hand edits, apart from the manifest's version and
   `dag.mmd` (`../register-sort.md`, "The 16 checks").
6. **The live packages were never read.** Every count is of the fixtures (`audit.md`, "How it
   was done").
7. **The whole set of steps has not been walked through on one package**
   (`SESSION-LOG.md`, the agent's concerns; not a ruling).
8. **H32's read rewrite (step 26)** rests on "No fixture has the old read; the live packages
   were not read" (`names.md`, H32).
9. **P46** was not checked against the fixtures: whether any passes a snippet folder into a
   function (`package-questions.md`, P46). `formats.md` found that no fixture defines a
   function. The rulings on functions (`design-rulings.md`, R70) were tried on no package for
   the same reason.
   **Searched 2026-12-24:** no fixture defines a function or has a `call`
   (`../register-sort.md`, "The 16 checks").
10. **Step 29a (R1)** rests on a count of the fixtures. Not checked: whether documents outside
    the fixtures rely on a loop's automatic heading (`design-rulings.md`, "Not checked"). The
    node after the loop (`design-rulings.md`, R99) was not tried on a package.
11. **R24** was not checked against the packages: whether any has an object-format deliverable
    that would now be held or failed (`design-rulings.md`, "Not checked").
    **Searched 2026-12-24:** all 63 fixture deliverables (64 by a recount of 2026-12-28 over the migrated fixtures' deliverable files) are on a text format, so the rule
    reaches no fixture; the production packages were not read (`../register-sort.md`, "The 16
    checks").
12. **Withdrawn** with step 47a (`design-rulings.md`, R98; § 4.5).
13. **Step 58a (R53):** counted on 2026-12-23: no fixture node is read by nothing.
14. **The bulk publish door (R59):** read on 2026-12-23: 31 built the re-render check and
    no republish path, so the door is new code (§ 10.1).
15. **The switch (R60):** not checked: whether any account is pinned to a public package today.
16. **Step 33a and the model flag (R62):** counted on 2026-12-23: no `computed` node in the
    fixtures reads a text input directly (§ 4.4).
17. **Step 60a (the note on R55):** rests on `audit.md`'s finding that no package has a test an
    author wrote. The live packages were not read.
18. **The steps added from the accepted proposals** rest on counts of the fixtures only, each
    stated with its step: 0 of 25 fixtures have the cases of steps 29b and 53a; the ids of
    step 5a were not searched inside manifests; the unions of step 35a and the check loops of
    step 35b were not counted (§§ 4.1, 4.3, 4.4 and 4.7).
19. **Steps 57a and 57b (R65):** not counted: how many fixture rules use `!== true`, a bare
    `!` or a bare read of a `judgement`'s answer.
20. **Step 51a (R68):** every `judgement` node in the fixtures has `"failIfEmpty": null` and
    `"ordered": false`, so no fixture carries a sentence over. The generated classifier was
    not tried on a model.
21. **Step 39 (R82):** checked on 2026-12-23. The catalogue name cannot be the deployed
    name, each entry holds its deployed name, and the rename stands (R134; § 9.2).
22. **Step 62 (R80, R136):** the `max` values of `example-nested-note` are 16 and 16, chosen
    on 2026-12-23 and measured to publish with 31's publisher (about 850 steps of 10,000). Not measured:
    32's count of steps on the rewritten package.

### 14.4 Left to a plan by the notes

| Item | Left to | Source |
|---|---|---|
| The plan for the renames; the name map of the identity check | the renames plan | `migration-round.md`, "Left to the plans" |
| The wording of each notice | each slice's plan | `migration-round.md`, "Left to the plans" |
| Which in-package tests the fixtures hold. **Ruled 2026-12-24:** each fixture that publishes holds its one regenerated snapshot and nothing else (`design-rulings.md`, R200) | the plans | `migration-round.md`, "Left to the plans" |
| The exact order of the steps beyond A18 | each slice's plan | `migration-round.md`, A18 |
| The migration's naming notices, and one shape used by several inputs | slice 2's plan | `formats.md`, "Left to the plan" |
| The migration that writes `using`, and the formatter's writing of the derived members | slice 2's plan | `producers.md`, round 11, "Left to the plan" |
| The hash definitions after the line-ending switch; the join of a part's lines; a `\n` literal in a rule. **Ruled 2026-12-24:** the numbers 8, 5 and 8, the joins and the literal (`design-rulings.md`, R198, R199 and R203) | the line-ending plan | `quick-rulings.md`, #1465 |
| The generated classifier's id and row key. **Ruled 2026-12-24** (`design-rulings.md`, R187) | slice 4's plan | `gates.md`, ruling 15 |
| The in-package tests and conformance cases that change with gates | slice 4's plan | `gates.md`, "Left to slice 4's plan" |
| The engine's two marker sentences, and a measurement of the numbered marker | slice 5's placements plan | `macros-round.md`, "Left to that plan" |
| The new spelling of the four hyphenated values outside authored files, and of the record's. **Ruled 2026-12-24** (`design-rulings.md`, R195) | slice 6's plan, as written before A16 | `names.md`, "Left to slice 6's plan" |
| The refusal sentence for each old name | slice 6's plan, as written before A16 | `names.md`, "Left to slice 6's plan" |
| How many sentences name a renamed member (found since: about 34 of 412, by word match) | slice 6's plan | `names.md`; `audit.md`, fact 5 |
| What a `while` does when it reaches its `max`. **Ruled 2026-12-24:** as at 31 (`design-rulings.md`, R194) | slice 6's plan | `names.md`, "Left to slice 6's plan" |
| What outside the engine reads the format | slice 6's plan | `design-rulings.md`, R60 |
| The choice of the open-weight models | Milestone 43. The test a model must pass is not ruled | `package-questions.md`, P29; `design-rulings.md`, R88 |

The three items that `names.md` leaves "to slice 6's plan" were written when the renames were
in slice 6. No ruling says whether they move to the renames plan with A16.
