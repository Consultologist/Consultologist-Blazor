# Milestone 40 planning: an audit of the notes (2026-12-21)

The owner asked for the whole set of notes to be gone over, to see whether more rounds are
needed. **Nothing here is ruled.** It lists questions, not answers.

**How it was done.** Three independent reviewers each read all sixteen files of this folder in
full, with different questions: contradictions and stale text; every step ruled for the
31-to-32 migration; decisions still missing that the notes do not flag. The planning agent
gave them none of its conclusions, collected the items the notes mark as open itself, and
checked about twenty of the main findings against the files; those held. **Not done:** the
remaining findings are the reviewers', each given with quotes, and were not each re-checked.
No GitHub issue was read, so a point may be answered in an issue's body (#1547 especially).
The live packages were not read.

**The answer in short: yes, more rounds are needed.** About forty-five decisions are open.
They sort into four rounds and one batch of quick rulings, below. Beside them are notes to
bring up to date, and facts for the agent to find.

**The owner's choice (2026-12-21): the questions about the package itself come first,** and
the migration (round A) is set aside for now. Rounds B, C and D and the quick rulings are
taken in that order, starting with B. **All four were held the same day**
(`package-questions.md`, P1 to P45): every question below in rounds B, C and D and in the quick
rulings is answered there. **Round A was held the same day too** (`migration-round.md`, A1 to A19),
so every decision listed here has an answer; the notes to bring up to date and the facts to
find remain. Read for it: #1547's body and comments say nothing of a
`while`, so B5 is a real gap; the fixtures hold 2 `while` loops.

## Round A: the migration and the production switch

No round was ever held on the migration as a whole; each round added steps to it. The second
reviewer listed about 55 ruled steps.

1. **What the migration is.** The notes name three actors and never assign them: a tool that
   "moves nothing by guesswork" (`producers.md:984`), a building agent that "proposes"
   (`:982`), and "the agent doing the migration" that chooses (`gates.md:89`,
   `formats.md:43`). The scaffold gives only a script and "no new HTTP door"
   (`plan-01-scaffold.md:49`), and leaves out 31's `MigratePackage`, `RestorePin` and
   `OutstandingHandEdits`.
2. **Which packages, and the switch itself.** Account-owned packages, pins, a package that
   cannot migrate, the operator doors at 32, and rollback. The end state is "every package and
   pin migrated" (`triage.md:115`); slice 6 is listed as nothing left to grill.
3. **How a migrated package is proved to work.** Byte comparison is gone; the V32 copy leaves
   the comparison harness out. Twelve changes to what a model receives or a document holds
   have no stated check (numbered markers, the marker sentence, generated classifiers,
   `judgement`'s `evidence` and `null`, the question after the body, derived gates, the
   concept nodes, transcript reading, the converter, line endings, item names, releasable
   blocks).
4. **The order of the steps.** Unwrapping an `if`, replacing a hand-wired classifier and
   removing a migrated gate each change what the others work on (`gates.md:56`, `:86`,
   `:99`). Copying a folder item's name must come before `itemLabel` is removed.
5. **Two rulings on a classifier's `question` clash.** Round 8: the owner approves each one
   and nothing moves by guesswork (`producers.md:982-984`). Gates ruling 14: the migration
   moves the classifier's question to the macro (`gates.md:96-99`); a 31 classifier has no
   `question` to move. The counts differ too: "two classifiers exist today" against 8 macros
   gated by a hand-wired `judgement` in the fixtures.
6. **New required members with no value ruled for an existing package:** an input's `default`
   and a macro choice's default; `extract` on inputs that are not text; `onEmpty` on
   `computed` and `call` nodes; per-leaf `reproducible` on an agent node with an object
   format; `expect.reads`; a check's `expect` and `dependsOn`; a deliverable's `expect`; an
   own `if` on flow nodes; a macro's `question`; the manifest's locale.
7. **Rules of 32 that a migrated package can break, with no step ruled:** `!== false` on a
   `judgement`'s answer; date formatting on an account with no locale; a node with no
   derivable gate (`alwaysRun` is never written by a migration); a gate over the size bound; a
   `\n` literal in a rule; file kinds accepted today.
8. **In-package tests.** Nothing is ruled for migrating them, though nodes are removed, moved
   and added, stubs name them, and a file with no pinned text is refused.
9. **The four `concept_list` nodes.** The replacement is designed; who rewrites them in real
   packages, and what match rate is good enough, is not (`producers.md:1066-1069`).
10. **Slices against the migration.** 32 is publishable on dev from slice 1 and each slice
    changes what a valid 32 package is; nothing says what happens to a 32 package published
    under an earlier slice, or in which slice each migration step is built. With it: whether
    renames are still built last (`triage.md:49`).
11. **Statements that a migrated package behaves as at 31, which later rulings break**
    (`formats.md:53`, `input-kinds.md:74`, `:167`, `:278`, `producers.md:1309`,
    `quick-rulings.md:132`).

## Round B: classifiers, and the classifier a macro generates

1. **Is `judgement` still a classifier?** Round 8 defines a classifier as a flat object
   (`producers.md:875`); round 7 gave `judgement` an `evidence` list (`:122`). A `quoted`
   judgement is not `generated` (`:1169`). So whether it carries the required `question`
   is undefined.
2. **Where a generated classifier's settings come from.** `using` is required with no default
   (`producers.md:1156`); a bare `judgement` is refused without `x-evidence` (`:153`); a
   macro file has no place for these or for `onInvalid`, `onEmpty`, `onFailure` and
   `expect.reproducible`. Also unsaid: what a failed or invalid classifier does to the placing
   node, and exactly what text it reads.
3. **Is the combining switch in Milestone 40?** `triage.md:59` says it is not built; gates
   ruling 17, later, sends several macro questions in one combined call (`gates.md:120`).
   Without it a node placing N macros with questions makes N more calls for each item.
4. **The gate of a classifier generated for a nested macro** (in another macro's instruction
   or in a part): is the inner question asked when the outer answer was no?
5. **The gate for a node read only inside a `while`,** or by its condition. Rulings 9 and 12
   speak of a loop's list; a `while` has none. Possibly answered in #1547's body.
6. **A "not judged" outcome** was to be raised in the gates round "if that round needs it"
   (`quick-rulings.md:24`); the round neither raised nor dismissed it.
7. **May a question place a number or date marked `x-patientData: false`?** "Any kept leaf"
   was ruled when kept meant a closed type; it now includes an author's unchecked claim.

## Round C: inputs, what the earlier rounds left

1. **`extract` on a `transcript` input and on a spreadsheet input.** It is "one shape
   everywhere", `{ format, ocr }`, with `format` plain text or block Markdown; neither fits.
2. **`extract` written "with the input's own format"** by the migration (`input-kinds.md:73`)
   cannot hold for an inline-Markdown input or a list input (`:58`, `:61`).
3. **What `ocr: false` means for a PDF bound for Markdown,** since every such PDF now goes to
   a service that reads by OCR (`input-kinds.md:112`).
4. **An input with `channel: ambient_note`:** a text input, which refuses a transcript, or a
   `transcript` input. The migration moves only `channel: transcript`.
5. **Jobs not started from Create.** Macro choices become required booleans and the default
   is a prefill the engine never applies (`input-kinds.md:335`, `:341`), so an emailed or
   form-started job omits them. The same doors have no ruled way to give a file, a transcript
   or a locale.
6. **File kinds accepted today and not in the kinds table:** HTML, TIFF, plain-text files and
   five audio formats (`reconciliation.md:153`, "needs a ruling when the slices are planned").
7. **Whether a file input may carry a `default`** (recorded as not ruled in the session log).
8. **Line endings and a detector's offsets.** Text is stored with `\r\n` and sent to a model
   with `\n`; a `span`'s offsets count "the value as stored" (`producers.md:199`). Whether a
   `detect` call is a model boundary is unsaid, and the offsets shift by one a line if it is.
9. **How a package test supplies** a file with no extraction, a spreadsheet or a transcript.

## Round D: models, editions and reruns

1. **Who pins the edition a `retrieve` node reads:** the author, the catalogue entry or the
   server's current one (`producers.md:550`, `:641`, `:1305`).
2. **The deployment's model against the model a package pinned in `lock.json`**
   (`producers.md:1195`, `:1253`, `:1262`): refuse the job, or run and record the difference.
3. **What makes a job a rerun, and of which earlier job** (`producers.md:830`, `:1346`): an
   explicit action or automatic matching, and within one account or across them.
4. **Who writes `reproducible` on `retrieve`, extraction and `detect`.** Round 4 gave it to
   the author on `retrieve` (`producers.md:533`); round 11 says `true` by rule (`:1305`), and
   earlier text lets a measurement turn a service read `false` (`:52`, `:241`). Likely round
   11 wins; the earlier text carries no pointer.
5. **A node whose agent has a tool is refused `reproducible: true`** (`producers.md:1020`),
   while round 11 says publish requires nothing for it (`:1279`).
6. **Does the production switch wait for the open-weight models to be chosen?** Every
   measurement used the closed-weight stand-in, and several rulings say "measured again".
7. **Does `reproducible` keep its name?** It was kept because a rename "would touch every
   node"; it has since moved to `expect.reproducible` and become an expectation.

## A batch of quick rulings

1. Is `accept` a legal action on `onInvalid`? Ruling 25 gives one action list for both structs
   (`names.md:107`); accepting an invalid reply would bring back 31's removed `flag`.
2. What counts as empty for a `detect` or `retrieve` node and for an object reply, and whether
   a `judgement` with `answer: null` is empty.
3. Does the case rule reach catalogue entry names? The notes write `"using": "custom-json"`
   and `"using": "note_reader"`. Renaming means new agents and attestations.
4. Do `title` on every format and field (H18, H19) apply to catalogue and built-in formats?
5. May the read guard name `profile`? Round 11 allows two flags (`producers.md:1322`); G7
   gives `reads` the same three keys as `dependsOn`.
6. The record's origin for a form-filled input: `form` (`quick-rulings.md:179`) or
   `form_response` (`names.md:246`).
7. One storage version for the record or several, and which slice owns each record change
   (G21 against `quick-rulings.md:182` and `patient-data.md:90`).
8. Do the `events` log, the recorded copy and release apply to jobs at 31 and below?
9. Are the `emr` and `zip` delivery channels built in Milestone 40? A release "sends to its
   declared destinations", which for `emr` means "recorded as not sent".
10. What a release does when the deliverable's folder has a bundle, and whether a released
    deliverable is offered as a previous-run input.
11. What a log entry holds: "ids, times and hashes" (ruling 7) or also an email (ruling 13).
12. Which slice builds the formatter, and what an author runs in Milestone 40. Publish refuses
    an unformatted file and names the formatter; the Editor that runs it is Milestone 41.
13. Which Web screens Milestone 40 builds for 32, slice by slice.
14. #1485's pairing operation: its name, and one operation or two ("the owner is asked before
    that plan is written").
15. `transcript_text`'s name, and the reviewed sentence for a `detect` or `retrieve` format.
16. Confirm ruling 18 of the review round ("Download record"), which rests on the agent's
    reading of an answer numbered for another question.
17. May a `quoted` node name a file it read by `.value` as a quote's source?
18. Is `x-patientData` a distinguishing keyword or a restricting one?

## Notes to bring up to date (no ruling needed)

**Done on 2026-12-21:** each item below, and each earlier ruling that a later one changed, now
carries a dated pointer where it stands; `README.md` has the current status and a list of the
notes; `triage.md` has the milestones as GitHub holds them. The earlier text was left in place
beside each pointer. Not changed: the record's `binding` object, which needs a ruling in slice
5's plan and is marked as such.


- `README.md` still gives the status of 2026-12-01 and lists moved issues as in scope.
- `plan-01-scaffold.md` is stale against the `factoryctl` rulings, the line-ending plan and D5.
- `input-kinds.md`: inline schemas still allowed (`:299`); the standard-components spike
  still first (`:348`); #1533 still "waits" (`:344`); two text-format statements overtaken.
- `patient-data.md:44` keeps 31's loop-label rule, which H30 removed.
- `producers.md:1343`: round 11's reasons for `cannot_compare`, overtaken the same day;
  `:1150` cites round 6 where it means round 4; `:718` gives `agents/v32/` a `bindings.json`.
- The record's `binding` object and `via` after `bindings.json` was removed.
- `names.md:331` and `:488` list H7 as in force though H18 and H21 change it;
  `macros-round.md:181` lists as unsettled what M15 settles.
- #1614 is in Milestone 43 on GitHub; `gates.md` and `triage.md` say 42.
- `layout-model.md`: three superseded statements.
- `triage.md` tracks `retrieve` through no open issue (#1441 is closed).

## Facts for the agent to find

**Found on 2026-12-21,** with throwaway scripts in `/home/factory/Projects/M40/scratch-facts/`
(outside the repository) and by reading `tests/Fixtures/ByteEquivalence/README.md`, part 10 of
the 31 design, the contract repository's `sentences.json` and GitHub.

### What the 25 fixture packages are (this corrects how earlier counts were made)

- **Thirteen are the public packages,** vendored from their tags in `consultologist-workflows`
  (`general`, `test/general` and eleven examples, at `v2026.11.3`). Three are hand-written
  composer packages and nine are edge-case packages. So every count "in the fixtures" already
  covers the public packages as of those tags. Not checked: whether the tags are still the
  latest; packages owned by accounts.
- **`migrated/` is the 30-to-31 migration's raw output, before hand edits.** A package's valid
  31 form is `migrated/<package>` with `hand-edits/<package>` laid over it. Twelve packages
  have hand edits (61 notices). Nine are edited and publish at 31.
- **Three public packages do not publish at 31 at all:** `example-macros`,
  `example-macros-warnings` and `example-nested-note`. Their hand edits were not made (the
  first two need a choice the notices do not settle; the third needs a `max` the owner ruled
  is not guessed), and a test holds that they stay refused.
- **Every count in these notes before today was made on `migrated/` alone.** Recounted with
  the hand edits applied:

  | What | As noted earlier | With hand edits applied |
  |---|---|---|
  | Macro files | 42 | 39 |
  | With an instruction holding no marker | 15 | 12, all in `example-macros` and `example-macros-warnings` |
  | Repeating the wording on how to write a marker | 25 | 22 |
  | Agent nodes | 112 | 120, none with `ordered: true` |
  | Nodes placing more than one macro | 5 | 5 |
  | `judgement` nodes | 8 macros gated by one | 9 nodes: 6 in the two unedited packages, 1 each in `test/general`, `edge-missing-marker` and `edge-unruled-whitespace` |
  | `label` members | 131 | **448.** The earlier count read only `.json` files and missed every header in a `.md` file (316) |
  | Reads of `item.value.title` | 43 | 40 |
  | Inputs with inline Markdown | not counted | 0 (48 with block Markdown) |

### The six facts the audit listed, and the one added

1. **Why 15 macro files had no marker.** At 30 the engine placed those macros before or after
   the node's reply. The 30-to-31 migration wrote each with an empty `instruction` and a hand
   edit: "say in its instruction where the model writes its marker" (part 10 § 3.2). Three
   were answered by hand edits; the twelve left are in the two packages that were never
   edited.
2. **Classifiers in the public packages:** 7 `judgement` nodes, 6 of them in the two packages
   that do not publish. Round 8's "two classifiers exist today" and the gates round's "8" were
   both counts of other things.
3. **#1547 says nothing of a `while`** (read on 2026-12-21; ruled since as P5).
4. **A loop can run over a function's parameter:** `"in": "param.sections.value"` (part 04
   § 2.2). It can also run over a list field of the outer item (`item.value.paragraphs`). Both
   are data, so their items are numbered under H30. Not ruled: a parameter that is passed a
   snippet folder.
5. **34 of the 382 sentences name a renamed or regrouped member** (`label` 9, `ret` 7,
   `maxParallel` 6, `itemLabel` 4, the three flags 4 each, `reproducible` 2, `whenEmpty` 1,
   `ambient-note` 1), found by word match, so approximate. **Corrected 2026-12-23:** the
   list has 412 rows, 382 with an `S` id and 30 with an `A` id (`clinician-sentences.md`).
   A recount that day, by whole word in the sentence column only, gave `label` 8 and 1,
   `ret` 6 and 0, `maxParallel` 6 and 0, `itemLabel` 3 and 0, `reproducible` 2 and 0,
   `whenEmpty` 1 and 1, `ambient-note` 1 and 0 (`S` rows, then `A` rows); the three flags
   were not recounted. So "about 34" stands as approximate, over 412 rows, and the exact
   list is slice 6's plan.
6. **The six issues with notes from the names round all have them** (#1478, #1546, #1474,
   #1466, #1593, #1609, each posted 2026-12-18).
7. **What the in-package tests cover.** No package has a test an author wrote. Thirteen hold
   one stored test, `tests/migration_snapshot.json`, written by the migration: stubbed replies,
   and each prompt and deliverable pinned **by hash**. The nine edited packages get theirs
   generated when the tests run; the three unedited ones have none.

### What these facts change

- **The lighter proof (A7) is thinner than it was stated.** "Its own in-package tests pass"
  means one snapshot of hashes for each package, and every prompt's hash changes at 32 by
  rulings already made. So the snapshot must be regenerated at 32, and it then proves only
  that later slices do not change the result unnoticed. What is left of the proof is: the
  package publishes at 32, and an agent reads one run on dev.
- **The rewriter's input is the edited package,** not `migrated/`. `plan-01-scaffold.md` raises
  the packages under `migrated/` and publishes all 25; twelve need their hand edits laid over
  first, and three cannot publish.
- **The three unpublishable public packages** need their 31 hand edits made, or a ruling that
  they are rewritten for 32 directly, before any proof can run on them.
- **`label` to `title` touches 448 members,** not 131.

**Ruled on these the same day:** A20 and A21 in `migration-round.md` (the proof is "publishes,
and an agent reads one run"; the three packages are rewritten for 32 by hand), and P46 in
`package-questions.md` (a snippet folder passed into a function keeps its files' titles).
None of the facts changed a rule of the 32 format.
