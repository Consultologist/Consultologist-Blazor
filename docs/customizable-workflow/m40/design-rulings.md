# Milestone 40 planning: rulings on the design's open entries

The rulings that answer the entries of `design-32/10-open-and-unmeasured.md`. The first round
takes the 37 that could not wait: 28 places where two texts in force disagree (D1 to D28) and
9 on patient data (D29 to D37). Each ruling names its entry. Nothing here is built.

**State: all 37 are ruled (2026-12-21), R1 to R37; three more followed, R38 to R40; and on
2026-12-22 the owner ruled R41 to R61, the 20 open decisions that were the owner's.** The
design's parts state them. R39, R40 and the parts changed for them are committed (`43dd9992`); nothing
of this file is posted.

## Found while preparing the round

**A correction to what the owner was told at H30** (`names.md`): the agent said that naming a
loop's items by position changes only the rail and History, since "a template prints
`item.value.title`". That is wrong where a document uses the loop's standard `.content`, which
at 31 writes `## <item name>` over each item (31 part 04 § 2.5). Counted with hand edits
applied: 6 loops over data are named by a data field and have that `.content` read by a
deliverable, two of them in public packages (`example-conditional-sections`,
`example-nested-note`). 16 unnamed data loops and 17 folder loops also have it read.

## Ruled by the owner (2026-12-21), each as the agent recommended

- **R1 (D16). A loop's `.content` writes no heading at 32.** Each heading is written by a node
  inside the loop, for example a `rendered` node that is the loop's `returns`:
  `## {{ item.value.title }}`, a blank line, then the item's text. The migration writes that
  node by rule, from the field the loop's `itemLabel` named (or `item.title` where it named
  none or a folder's item), so no document changes. This keeps H30.
- **R2 (D1). `expect.reproducible` on an object format always names every leaf,** a classifier
  included. A leaf inside a nested object is named by its path (`plan.dose`); a list is one
  leaf (round 7: "a list leaf has one hash over its values in order"). P2's example with a
  bare `false` was the agent's shorthand and is wrong; it reads
  `{ "answer": false, "reason": false, "evidence": false }`.
- **R3 (D2). On an input whose value is the file itself, `extract.format` names the text format
  its `.content` is given in:** `plaintext` or block Markdown on a `document`, `plaintext` only
  on an `image`. P15 ("the input's own format") holds where the input's value is the extracted
  thing: text, a list of text, a transcript, rows.
- **R4 (D8). A `detect` node's text is an argument in `with`,** under the name the detector's
  entry declares; each value is a reference string or the literal `null`, as on a `call`. A
  `detect` or a `retrieve` node has no body.
- **R5 (D3). The migration writes** `{ "format": "transcript", "ocr": false }` on an input it
  makes a `transcript` input, and the input's own format with `ocr: true` on a text input that
  had `channel: image`. `channel` is `null` on both.
- **R6 (D4). An input may not be inline Markdown,** as at 31. P16's clause on it has nothing to
  act on.
- **R7 (D5). `ambient_note` may sit on a list of a text format,** as at 31.
- **R8 (D6). The new catalogue formats' fields follow the case rule:** `media_type`,
  `start_ms`, `end_ms`.
- **R9 (D7). Audio fills a `transcript` input** (P18 confirmed). There is still no audio input
  type.
- **R10 (D9). The health detector's entry is `health_text` and its format `health_findings`.**
- **R11 (D10). A `detect` node's output is model-derived; a `retrieve` node's is not** ("no
  model made it"), though the flag still flows in from what its arguments read.
- **R12 (D11). A classifier's format is still flat:** leaves only, plus the one `evidence`
  member.
- **R13 (D12). `reduce` and `item.accumulator` are in 32 only if round 10's type-check test
  passes.** The test was never run; the agent runs it before slice 3's plan.
- **R14 (D13). `transcript_text` writes `\r\n` between turns,** as every stored text.
- **R15 (D14). Publish derives a `some` gate only when the per-item condition reads
  `item.value` and values outside the loop.** One that reads `item.id` or `item.content` is
  refused, and `alwaysRun` is the way out.
- **R16 (D15). The agent making a hand edit in the migration may write `alwaysRun` with its
  reason,** recorded in the notice. "Never written by a migration" meant the rewriter.
- **R17 (D17). A classifier generated for a macro placed in a part, or in a folder with an
  `if`, is asked only when every `if` above it holds,** as P4 rules for a macro inside a
  macro.
- **R18 (D18). The guard for a nullable value in a macro's question sits in the macro's own
  `if`,** which gates its classifier. Publish refuses the question otherwise.
- **R19 (D19). A placement inside a template `if` or `for` stays refused,** as at 31.

- **R20 (D29). A retry after a quote fails its check is fixed engine text** that names which
  quote failed and in which source, and never carries the quote or the nearby passage. Where
  the quote differed is still recorded on the row, under the seven-day rule. 31's rule that a
  retry never quotes the reply stands; round 2's "the retry message carries that" is amended.
- **R21 (D30). An argument that can hold patient text is sent in the request's body, never in
  the address; a service entry may only use a route that takes it there.** The agent checks,
  before slice 2's plan, that the SNOMED service has such a search route, and comes back to
  the owner if it has none.
- **R22 (D22). A loop over another loop's `.items` names each item by that element's `title`,**
  which is the production item's name. It is the engine's own value, never patient data.
- **R23 (D20). A copy is an event kind of its own,** `copy` and `copy_partial`, and is not
  listed among a deliverable's deliveries.
- **R24 (D21). An object-format deliverable can be empty, by P32,** and its `onEmpty` then
  acts. This changes 31.
- **R25 (D23). The History work in Milestone 40 is the smallest:** the Release button, Copy,
  the log and the hashes. What other rounds said History would show waits for Milestone 41
  and is in the downloaded record meanwhile.
- **R26 (D24). The log sits beside the sealed record,** and its name is `events`. "Download
  record" gives both.
- **R27 (D25). 32's record storage version is 13.** The scaffold keeps 12 until the first
  change.
- **R28 (D26). Naming a new format file and removing the marker wording are not hand edits.**
  The rewriter does both by rule, names a format file from the input's or node's id, and
  writes a notice for each. This narrows A1 for these two steps.
- **R29 (D27). The `using` and `question` steps are built in the slice that changes each, and
  #1474 with the renames.** `triage.md`'s slice 6 row is corrected.
- **R30 (D28). Retiring 31 (#1450) starts once 32 is in production with the public packages
  migrated and every other owner has been told, with a date.**
- **R31 (D31). The patient-data mark is written on the leaf in the package's own format file,**
  `{ "type": "number", "x-patientData": false }`. A package cannot mark a leaf of a catalogue
  format. The mark is in `formatHash` and not in `typeHash`.
- **R32 (D32). The built-in `check_result` marks `passed` and `total`,** so both stay for life.
- **R33 (D33). A classifier's rendered question is kept for life.**
- **R34 (D34). A list is kept for life only when its elements are a closed type;** a list of
  objects or text is dropped after seven days, with its hash kept.
- **R35 (D35). A release does not change how long the text is kept:** seven days from the job.
- **R36 (D36). A log entry for an account with no email holds the account's id and `null`.**
- **R37 (D37). Only the job's owning account may copy a note.**

**All 37 are ruled (2026-12-21).**

- **R38. The patient-data mark may be written in both places the patient data round allowed**
  (`patient-data.md`, ruling 9): on a leaf in a format file, and in the narrowing where a
  named format is used, as on an input that is one number. R31 answered only the case that
  ruling left open, a leaf inside an object format; the agent's wording of R31 named one
  place, and the design's revisers read it both ways. The owner answered by quoting the
  question with its recommendation, which the agent read as "yes". Part 08 § 7.2 is corrected
  to state both.

**Not checked:** whether documents outside the fixtures rely on a loop's automatic heading;
whether anything reads the three renamed field names today; the SNOMED search route (R21);
whether any package has an object-format deliverable that R24 would now hold or fail.

## The two checks the agent owed (done 2026-12-21)

### R21: a SNOMED search route that takes the term in the request's body

**Found: there is one, and it works.** Read from the server's own list of routes
(`GET /snowstorm/snomed-ct/v3/api-docs`, Snowstorm 10.9.1, 142 paths), then tried once with the
fictional term "asthma".

- **`POST /{branch}/concepts/search`** takes a JSON body, `ConceptSearchRequest`, whose members
  include `termFilter`, `activeFilter`, `termActive`, `language`, `limit` and `offset`. Sent to
  `MAIN/2025-11-30` with `{"termFilter":"asthma","activeFilter":true,"termActive":true,
  "limit":3}`, it answered 200 with JSON: 251 concepts in all, the first three being 195967001
  (Asthma), 160377001 and 370218001, each with its id, its fully specified name and its
  preferred term.
- **The one-request route of round 9 cannot be used:** `GET /browser/{branch}/descriptions`
  takes `term` only as a query parameter, and so does `POST /multisearch/descriptions`.
- **So the `lookup` step is two requests,** the route round 9 called "the other route": the
  concept search with the term in the body, then
  `GET /browser/{branch}/concepts?conceptIds=…` for every description of the concepts found.
  Concept ids are not patient text. Round 9's "can be one request on the descriptions route"
  falls away under R21.
- **Not tried:** the second request with five ids (round 9 tried it with one); the language
  filter on the body route; the latency of two requests against one.
- **Requests sent:** one GET for the route list, one POST search. Three other GETs for route
  lists that do not exist answered 404.

**Seen in the route list, and not tried: the server lists routes that write,** among them
`POST /browser/{branch}/concepts` (create a concept), `POST /{branch}/concepts/copy` and several
under `/admin/`, and the list declares no security scheme. Round 4's probe recorded the host as
"answering without a sign-in". Whether those routes are open to anyone was not tested, and the
agent sends only read-only requests to this host. Put to the owner as a thing to check.

### R13: the type-check test for `reduce`

**Found: `reduce` does not pass.** The test is round 10's: an operation goes into 32 only if
it "type-checks under the existing rules with no special case". Done by reading 31's checker
(`src/Consultologist.PackageFormat/V31/ExpressionChecker.cs` and
`ExpressionChecker.Operations.cs`) and part 03 § 7; nothing was run, since 31 refuses the
operation before it is typed.

- **The existing rules type an operand from what is below it.** `map`, `filter` and `some`
  would bind `item.value` from the list operand alone, which is one direction.
- **`reduce` needs `item.accumulator`'s type before its rule is typed, and round 6 defines that
  type as the one type of the starting value and the rule's own result.** The rule's result
  depends on the accumulator, so the definition is circular. No existing operation is typed
  that way.
- **Typing the accumulator from the starting value alone fails the commonest uses.** A whole
  number literal is typed `integer` (`IsWhole`), and every arithmetic operation returns
  `number` (`Named("number")`), also when its operands are integers. `integer` fits `number`
  and "never the reverse" (`FormatTypes.Fits`). So a sum and a count, both starting at `0`,
  have an `integer` accumulator and a `number` result, and are refused. `0.0` is typed
  `integer` too.
- **The checker's "one type" rule would accept them** (`OneType`: "whole and other numbers
  give `number`"), but only once both types are known, which needs the rule typed first: a
  second pass, or a widening of the starting literal. Either is a special case for `reduce`.
- **Three more starts cannot be typed at all:** an empty list `[]` ("not known when empty"),
  `null` (only nullable, no format), and a start that is not nullable under a rule that can
  give `null`, as arithmetic does on a `null` element.

## Ruled after the two checks (2026-12-21)

- **R39. A search by term on the SNOMED service is two requests,** and the design states it:
  `POST /{branch}/concepts/search` with the term in the body, then
  `GET /browser/{branch}/concepts?conceptIds=…` for the descriptions. Round 9's one-request
  route is not used. Part 04 §§ 5.3, 6 and 13.3, part 01 and part 10 (N17, W7) are changed to
  match. Still not tried: the second request with five ids, the language filter, the time
  two requests take.
- **R40. `reduce` is in 32, limited to a number.** The owner asked whether `reduce` could be
  limited in what it takes instead of being left out. Ruled as the agent recommended:
  `item.accumulator` is always a `number`; the starting value is a number and never `null`;
  the rule's result is a number and never `null`; every other `reduce` is refused at publish
  with a sentence that says so. This passes round 10's test, as read in 31's checker: the
  start and the result are checked with "an `integer` fits a `number`", and the rule is typed
  once with a known type. The result is a `number`, never an `integer`. A wider `reduce`
  (text, a list, an object) is not in 32; no issue is opened for it. Part 03 (§§ 2, 4.4, 14,
  15) and part 10 (N22) are changed to match. Not run: anything; no fixture uses `reduce`.

## The owner's decisions among the 95 open entries (group A)

The 95 decisions of part 10 § 1 were sorted on 2026-12-21 (`open-decisions-proposals.md`):
20 are the owner's to rule, and are asked in rounds here. The design's parts are changed to state R41 to R61 in one pass after the third round.

### First round: what a clinician or a recipient sees (2026-12-22), each as recommended

- **R41 (E70). A release's delivery that fails is treated as any delivery:** three tries in
  the 15-minute window, the operator alert, and History's line to copy the note. There is no
  second Release button. Copy is enabled by the release in any case.
- **R42 (E71). A release is final.** A released deliverable shows no Release button, and a
  release cannot be withdrawn. A second send is done by Copy.
- **R43 (E72). A blocked deliverable in a job that failed cannot be released.** A failed job
  gives nothing out, as at 31. Its text can be read in History for seven days, with copy
  prevented.
- **R44 (E74). The message after a release is an ordinary delivery message,** as for any
  released document. It says nothing of the earlier "no document could be sent" message or
  of the release, by the review round's ruling 12 (no mark).
- **R45 (E67). The `email` kind alone always sends the link-only message. PDFs are attached
  only when the folder lists `pdf`.** This changes 31, where the code attached protected PDFs
  whenever the account had a document password. The migration adds `pdf` to a folder that
  lists `email` without it, to keep 31's behaviour (A11). Counted after the ruling: every delivery list in
  the 25 fixtures is `["pdf"]` (read in `migrated/`, hand edits not laid over), so the step
  changes none of them.
- **R46 (E65). A deliverable's `onEmpty.sentence` is recorded on the deliverable's row and
  shown beside its state, for `hold` and for `fail`,** in addition to the state and, for
  `fail`, the job's failure naming the deliverable. It is the author's fixed text and is kept
  for life. History shows it from Milestone 41 (R25); in Milestone 40 it is in the downloaded
  record.
- **R47 (E63). A check is always a root, as a deliverable is.** It runs unless its own `if`
  says no. It carries no `alwaysRun` and no `onEmpty`. What a check reads is needed whenever
  the check's `if` holds, so an agent node read only by a check runs, as at 31.
- **R48 (E51). An unnamed item of a loop whose `title` is `""` is named by the loop's id, a
  space and the position** (`sections 2`), the form 31 uses with a label.

### Second round: authors, cost and patient data (2026-12-22), each as recommended

- **R49 (E47). `profile.*` is refused in a classifier's `body`, a macro's `question` and a
  marker `sentence`.** All three are sent to a model, and 31's rule that the clinician's
  details are never sent to a model holds for them.
- **R50 (E28). An input is model-derived when it accepts OCR (`ocr: true`) or is a
  transcript,** which audio can fill. A text layer or a DOCX is copied, not recognised. The
  flag is worked out at publish, so it follows what the input accepts, not what one job sent.
  An author's `expect.reads: { "model": false }` then refuses a package that reads such an
  input. Not checked: what 31 records for an input with `channel: image`.
- **R51 (E34). A node makes at most two calls for a reply's content.** `onInvalid` and
  `onEmpty` share one second try: an invalid reply followed by an empty one fails the node.
  The catalogue's `retry` for errors and capacity is separate. Not read: what 31's code does
  in this mix.
- **R52 (E36). `detect` and `retrieve` calls count against the job's one limit of 500 calls,**
  with every agent call. The limit's new name is the plan's. Not measured: how many calls the
  four concept nodes make once rewritten (two requests for each term, R39).
- **R53 (E61). A node that nothing reads is refused at publish, unless it carries `alwaysRun`
  with its reason;** it then runs on every job, as at 31. This widens gates ruling 10, which
  allowed `alwaysRun` only where no gate can be derived. The agent may write it in a hand
  edit of the migration (R16). Not counted: how many fixture nodes nothing reads.
- **R54 (E17). The email door:** a file fills the input whose id equals the file's name before
  its extension, with case ignored and nothing else changed. One file that matches no input
  refuses the whole message, and the sender is told which file. Every input kind is matched
  the same way. Not counted: how often senders attach unnamed files today.
- **R55 (E3). The locale's reach:** a rule and a template may read `run.locale`, a closed
  choice of the supported locales. In a rule `cat` still writes a number in the invariant
  form; only a template's formatting built-ins follow the locale. A test's `run` gains
  `locale`, required. Left to the plan: the list of built-ins that follow the locale.
- **R56 (E30). 32's agents catalogue starts with 31's five agents under snake_case names**
  (`test_json`, `judgement`, `classification`, `concept_extraction`, `custom_json`). An agent
  is added only when a slice needs one. `concept_extraction` is dropped in the slice that
  replaces the four concept nodes. Whether `test_json` is renamed was offered and not ruled.
- **R57 (E29, in part). An agent's instructions, schema mode and reasoning effort stay in its
  definition file.** The catalogue entry holds what publish reads, and the hash of the
  definition it was released with. The proposal for E29 in `open-decisions-proposals.md`
  wrote the opposite and is to be corrected before it is accepted.

### Third round: scope, the switch and the people outside the build (2026-12-22), each as recommended

- **R58 (E66). The account's section that maps kinds to endpoints is not built in Milestone
  40.** It is built with the `emr` and `zip` channels (P39).
- **R59 (E93). The bulk publish door:**
  1. Its route is under `Operator/`.
  2. It runs only when the owner starts it, by hand, each time. Nothing schedules it.
  3. It takes every 32 package in use: the public ones and accounts' own.
  4. It publishes each again with the same content against the current catalogue, as a new
     version, and moves each pin from the old version to the new one.
  5. A package that fails to publish keeps its old pin, and the run's answer lists it with
     its sentence. The run does not stop at the first failure. By P25 such a package is
     refused at its next job.
  6. It records one entry for each package: the old version and the new, or the refusal.
  7. It sends nothing to account owners; the owner tells them (R61).
  Not read: 31's code for its republish path.
- **R60 (E94). The switch, beyond A19's four steps:**
  1. Go or no-go is the owner's word, after an agent has read one run on dev of each
     migrated public package (A8). There are no measured conditions.
  2. Pins to a public package move with it: when a public package is published at 32, the
     operator pin, the production pin and every account pinned to it move to the 32 version
     in the same step.
  3. An account's own package is not touched (R30).
  4. Anything outside the engine that reads the format is listed by slice 6's plan and
     released before the engine, in step 1.
  5. "The migration's last steps" in slice 6 are the three packages rewritten by hand (A21)
     and whatever rewriter steps the earlier slices left.
  Not checked: whether any account is pinned to a public package today.
- **R61 (E95). The owner tells each account's owner, by email, with a date the owner
  chooses,** from a list of accounts and their packages that an operator reads from the
  store. The engine builds no notice, and nothing is shown in the app in Milestone 40. If
  the list is long, an in-app notice can be raised then.

**All 20 of group A are ruled (R41 to R61).** The choice inside E29 is R57; the rest of E29
is among the 57 proposals.

### Three gaps the revisers found (2026-12-22), each as recommended

- **R62. R50 stands together with the migration's step 33a.** The migration writes
  `ocr: true` on every text input, so every migrated text input is model-derived, and a
  `computed` node that reads one directly is recorded `dependsOn.model: true`. An author who
  wants it `false` writes `ocr: false` on that input. Agent nodes are model-derived already;
  choices, numbers and dates are not text inputs. Not counted: how many `computed` nodes in
  the fixtures read a text input directly.
- **R63. A check loop is a root too, and carries no `alwaysRun`,** as a check (R47). The
  examples that write it on a check loop are corrected. This is an exception to G17, which
  gives every flow node the member.
- **R64. `profile.*` is refused in the `question` of a classifier node written by hand,** as
  in a macro's `question` (R49).

**Settled from the notes, with no ruling:** an agent's decoding settings and seed stay in its
definition file, by round 11's words; R57 did not repeat them. **Follows from R55:** `locale`
is required in every test's `run`, which ends 31's `"run": {}`; the migration writes `en-CA`
there.

## The 56 proposed answers (2026-12-22)

The agent read all 56 proposals of `open-decisions-proposals.md` and brought the owner those
it doubted. **The owner accepted the other 45 as a batch:** E2, E4, E5, E7, E9 to E15, E19 to
E25, E31, E32, E35, E37 to E39, E41 to E46, E48, E50, E57, E59, E60, E64, E68, E69, E73, E75,
E80, E82 to E84 and E92. Each is cited by its entry number and that file; they take no
R-number. Two were accepted with an addition: E15 (publish refuses two properties that would
match one header) and E64 (the file's fixed name `check_results`, the name still to be
confirmed).

**Not accepted yet, and put to the owner:** E1 (the bare read), E8 (a wording), E33, E40,
E58, E52 to E56 (functions, tried on no package), and E29 in a round of its own.

### The proposals the agent doubted (2026-12-22), each as recommended

- **R65 (E1). On a `judgement`'s `answer` a rule may write four forms only:** `=== true`,
  `=== false`, `=== null`, `!== null`. Refused: `!== false` and a bare `!` (round 8), and
  also `!== true` and a bare read. The rewriter writes `=== false` for a bare `!` and for
  `!== true`, and `=== true` for a bare read. A macro choice's `if` is a bare read of a
  required boolean that is never `null`; the two cases differ on purpose.
- **R66 (E8). A type string shows `"x-evidence": "none"` as `{no evidence}`:**
  `judgement {no evidence}`. Every other keyword value is shown as written
  (`finding {quoted}`). `x-patientData` is not shown in a type string. The stored value stays
  `none`; renaming it was offered and not taken.
- **R67 (E33). A value that is `null` as a whole is empty,** on every kind that carries
  `onEmpty`, and not invalid. `null` is not validated against the format (#1593).
- **R68 (E40). A macro's `classifier` struct has what a hand-written classifier node has:**
  the eight members of P2, and `onEmpty` and the whole `prompt` (`format`, `parts`,
  `markers`). `markers` never acts on a classifier, as on a hand-written one. The migration
  writes the values that keep 31.
- **R69 (E58). A gate for a reader inside nested loops:** where the inner list is a field of
  the outer item, publish derives a `some` inside a `some`. Where the inner list is made by a
  node inside the outer loop, publish derives the coarser gate: the node outside is needed
  whenever the outer loop has at least one item. It refuses nothing and asks for no
  `alwaysRun`. This narrows gates ruling 9 for nested loops only, after P5. Neither fixture
  that nests loops has the case today.
- **R70 (E52 to E56). The five proposals on functions are accepted** as written in
  `open-decisions-proposals.md`, and the design marks each "not tried on any package": no
  fixture defines a function or has a `call`.

**Still open among the 56:** E29 only, in a round of its own.

### E29, the catalogue entries (2026-12-22), each as recommended

The full member tables and one example of each kind are in `open-decisions-proposals.md`,
E29, which these rulings accept with one rename.

- **R71. The file, the same for all four kinds:** `version`, `current` and the kind's map
  (`agents`, `detectors`, `services`, `models`), keyed by name and then by version. `current`
  maps each name to its one current version and sits beside the entries, so an old version's
  entry and its hash never change. Every entry has `title` and `description`.
- **R72. An agent entry has seven members of its own:** `producers`, `formats`,
  `anyPackageFormat`, `model`, `definitionHash`, `strictRejects`, `retry`. The proposal's
  `packageFormats` is renamed `anyPackageFormat`: `true` means the agent also writes any
  format a package defines, as `custom_json` does.
- **R73. A detector entry:** `service`, `apiVersion`, `model`, `inputs`, `format`, `limits`,
  `timeoutSeconds`, `retry`. It names a model entry and carries no `modelVersion`: round 11
  replaces round 3 here, and a new model version is a new version of the model entry. A
  package is still published again before it runs on the new model (P25). The one argument
  is named `text` on every detector.
- **R74. A service entry:** `requests`, `inputs`, `format`, `edition`, `logsQueries`, `retry`.
  `requests` is a list in order, each `{ method, path, contentType }`; how one reply feeds the
  next request is engine code for each entry. An argument's `sentIn` is `body` or `address`,
  and the catalogue's own check refuses `address` for a text argument (R21). `logsQueries`
  may only be `false`.
- **R75. A model entry:** `identity { name, version }`, `weights { open, hash, source,
  quantisation }`, `software { name, version }`. For a closed-weight model `open` is `false`
  and the hash, source, quantisation and software are `null`, meaning not known.
- **R76. A catalogue entry writes a format exactly as a node does** (#1426): a name, or a
  named format narrowed where it is used. Round 3's bare `{ "$ref": … }` is replaced.

**All 56 proposals are now settled:** 45 accepted as a batch, 10 ruled as R65 to R70, and E29
as R71 to R76. E61 was ruled as R53. Of part 10's 95 decisions, 19 are left, each a plan's
matter.

### Six points left over (2026-12-22), each as recommended

- **R77. In a macro's `classifier`, `prompt.parts` must be `null`, and a part placed in its
  body is refused.** A part's text is a file in its node's folder, and a macro is one file
  with no folder to hold it. A classifier node written by hand may have parts, as any agent
  node. This keeps E43 and narrows R68 by one member's value.
- **R78. R65's four forms hold inside a list operation too,** as E1 proposed.
- **R79. No issue is opened for a wider `reduce`.** R40 and part 03 record the limit and why.
  One is opened when a package needs text or a list from it.
- **R80. The agent chooses the `max` that `example-nested-note` needs, and reports it.** It
  starts from 8 on the `sections` loop and 6 on `paragraphs`, takes the largest values that
  publish, and writes them in the notice. This changes A21, which said the `max` is not
  guessed. Read in the fixture: up to 120,814 steps could run against the limit of 10,000.
- **R81. The format file for a list of `check_result` is named `check_results`** (E64).
- **R82. The agent `test_json` is renamed `text_writer`, in the renames plan,** after one
  check: whether the catalogue name must equal the name the agent is published under in the
  model service. If it must, the rename reaches a deployed name and waits for the owner.

**The owner then accepted the recommendation on the other three of the nine as well
(2026-12-22):**

- **R83. The SNOMED server's write routes are checked by whoever runs the server, without the
  agent.** The server is then either put in Snowstorm's read-only mode, or behind a proxy
  that passes only `GET` and the one `POST` search. The read-only setting is from the agent's
  memory and is not checked in Snowstorm's documentation. The agent tests nothing on that
  host. This is the owner's to arrange; nothing in Milestone 40's plans does it.
- **R84. #1485's pairing operation is settled in a small round of its own, just before slice
  3's plan.** The agent's starting position for that round is two operations: one pairs two
  lists from the same source by position, one joins two snippet folders on a named member.
  The agent reads the owner's "yes" as accepting the timing and that starting position, not
  as ruling the operation's names or typing, which the round still settles with examples.
- **R85. The 63 clinician sentences: nothing now.** In slice 6 the agent drafts a wording for
  each, and the owner rules them in one sitting.

### Four points on timing (2026-12-22), each as recommended

- **R86. The pairing round is held now,** not before slice 3's plan. The agent prepares one
  example for each allowed case first. This changes R84's timing only.
- **R87. The agent drafts the 63 clinician sentences now,** into one file in this folder, each
  with its 31 wording beside it. The owner rules them in one sitting when the owner chooses.
  A sentence that a later slice changes is redrafted then. This changes R85's timing only.
- **R88. Milestone 43 owns the choice of the open-weight models.** The test a model must pass
  is not ruled: the agent's draft (open-weight, runnable where patient data may go, acceptable
  notes on the fictional fixtures against the stand-in's) has no measure for "acceptable".
- **R89. The check of whether the document service varies under one version starts now.** A
  throwaway script outside the repository sends the same few fictional documents, stores each
  result's hash, and is run again on later days. Only fictional documents are sent, and the
  agent creates nothing in Azure. It runs on the days a session is open.

**The owner's approval of each content release is not an open question.** It is a step of
the switch, and is listed there (part 09), not among what is owed.

**R89, day one (2026-12-22).** The check ran twice, twenty seconds apart, on two fictional
files the agent made with no library (a PDF with a text layer and a PNG of drawn letters),
each with `prebuilt-read` and with `prebuilt-layout` and Markdown output, at api-version
`2024-11-30`. All four results were the same in both runs. That is one day and says nothing
yet about variation over days. Scripts (`make_docs.py`, `run.py`, `compare.py`) and
`results.jsonl` are in `/home/factory/Projects/M40/scratch-extract/`. **Not checked:** that
the Document Intelligence resource used (the one in Canada Central) is the one the engine
uses; a scanned page from a real scanner; a DOCX.

### The pairing round (#1485; 2026-12-22), each as recommended

What #1485 ruled stands (`quick-rulings.md`): pairing only where publish can prove every item
has its match; no run-time check; a `null` list gives `null`. No fixture pairs lists, so the
examples are made up.

```json
{ "pair": [ [ "draft",  { "var": "node.draft_sections.items" } ],
            [ "review", { "var": "node.review_sections.items" } ] ] }
```

```json
{ "join": [ [ "standard",    { "var": "snippet.standards" } ],
            [ "explanation", { "var": "snippet.explanations" } ],
            "code" ] }
```

(The `join` example above is corrected by R97, below: the folders are plain strings.)

- **R90. Two operations:** `pair` (by position, two lists from one source with every item
  kept) and `join` (two snippet folders, by a named field).
- **R91. The author names the two members of each element,** as a literal string before each
  list. The result is a list of objects with those two members, and the names must match the
  properties of the format the node names; publish checks it. A reader writes
  `item.value.draft` and `item.value.review`.
- **R92. Exactly two lists,** in both operations.
- **R93. A `join`'s field is named once,** as the third operand, and must exist under that name
  in both folders' formats as a closed type, not free text. Publish reads both folders and
  refuses a key that is missing from one folder or repeated in one.
- **R94. Publish refuses** a `pair` whose lists it cannot prove come from one source with
  every item kept, and a `join` with an unmatched or repeated key. Each sentence names the
  node and the two lists, and for a `join` the key and the folder it is missing from. The
  wording goes to the sentence review.
- **R95. Both operations are versioned and listed in `requires.operations` when used,** as
  `first`, `last` and `transcript_text` are.

**Not checked:** whether the rule library accepts a list of name-and-list pairs as an operand
of one of our own operations. If it does not, the stored form stays and the formatter
rewrites it, as it does `item.value`. Nothing was run. W1 is closed by this round.

### The refusal for an unmatched attachment (2026-12-22), as recommended

- **R96. The answer to an email with an attachment that matches no input never writes the
  file's name,** in the reply or in the record: a file's name is the sender's text and can
  hold a patient's name. The sentence always says the count of unmatched attachments and each
  one's kind ("a PDF", "an image"), and lists the input names the package accepts. It also
  says the attachment's position ("the second one") if slice 1's plan finds that the mail
  service gives attachments in the sender's order; if not, the position is left out for good.
  This narrows R54's "is told which file". The owner asked whether position and count could
  both be had; the engine cannot tell at run time when the order is wrong, so the count is
  always said and the position is added only once checked. Not checked: the order.

**Read by the agent as answered:** the owner wrote "Q1: Yes" after two questions were open;
the agent took it as this one, which was numbered Q1. The owner then answered the other.

- **R97. A `join` names its two folders as plain reference strings,** as a loop's `in` writes
  one, and not as a `var` read. A rule still never reads `snippet.*`; publish resolves the
  two names. The example under R90 was the agent's and was wrong; it reads:

```json
{ "join": [ [ "standard",    "snippet.standards" ],
            [ "explanation", "snippet.explanations" ],
            "code" ] }
```

**Left to slice 3's plan:** the types the two named members may have; whether a `pair` or a
`join` may stand directly in a condition; the two operations' version numbers.

**R89, corrected the same day (2026-12-22).** The independent review found (finding 1-F6)
that the check called Document Intelligence, while the Markdown route of the design uses
Content Understanding on the AI Services resource in Canada Central. The script now has a
second part, `run_cu.py`: the same two fictional files, `prebuilt-layout`, API `2025-11-01`,
sent as bytes. It hashes the service's whole structured result, which is what the engine
builds the Markdown from. Two runs nine seconds apart gave the same structured result for
both files. Day one therefore covers three things: `prebuilt-read` (the plain-text route),
the layout model's Markdown (not the design's route, kept for comparison), and Content
Understanding's structured result (the design's route). **Not checked:** the processing
location the call used; a real scan; a DOCX, which the engine converts itself and sends
nowhere.

**Three high findings of the review, checked by the agent (2026-12-22), each holds:**
R1's heading node is the loop's `returns`, so `.value` and `.items` carry the heading too
(of 41 fixture loops whose `.content` is read, 3 are also read by `.value` or `.items`,
counted in `migrated/` without the hand edits: `edge-items-not-run`,
`example-conditional-sections`, `example-prior-letters`); R20 puts a failed quote's passage
"on the row", and 31 part 08 says a row is "written once ... and never rewritten"; the
check-loop example reads `item.state`, which part 05's closed list refuses a gate for.

## Rulings on the independent review's findings (2026-12-22)

`design-review.md` sorts the findings; 28 needed a ruling. Each ruling names its finding.

### First round: the high findings, each as recommended

- **R98 (3-F1). The migration step that added `pdf` to a folder listing `email` is
  withdrawn** (step 47a). R45's ground was wrong: read in `V31/DeliveryChannels.cs`, 31's
  `email` kind already sends a link-only message and never reads the document password; only
  `pdf` attaches. R45's rule stands as a statement of what 31 already does, and the design's
  sentences that say it "changes 31" are removed. Left to slice 5's plan: whether a folder
  listing both `email` and `pdf` sends one message or two; at 31 it is one for each kind.
- **R99 (3-F2). The migration's heading node sits after the loop, not inside it.** The loop is
  left alone. One `rendered` node is added after it; it writes each heading and each item's
  text from the loop's `.items`, and every reader of the loop's `.content` is pointed at the
  new node. So `.value` and `.items` do not change. R1's rule stands: a loop's `.content`
  writes no heading at 32. This replaces R1's "a node inside the loop ... that is the loop's
  `returns`" for the migration. Not tried on a package.
- **R100 (5-F2). A failed quote's nearest passage, and where it differed, go in the job's
  text,** which the seven-day sweep deletes; the row holds only a hash. R20's "on the row" was
  the agent's loose wording.
- **R101 (5-F3). The intake mailbox's retention policy is shortened to seven days.** The
  owner arranges it, as with R83; no engine work. It covers refused messages too. Read in
  `docs/CONFIGURATION.md`: the policy is 30 days today, on every folder. Not checked: the
  mailbox itself, and whether anyone relies on the 30 days to trace a message. This is about
  the product as it runs today, not only 32.
- **R102 (2-F1). A node that a check in a check loop reads is needed whenever the check loop
  is,** with no finer gate, as for a `while` (P5) and nested loops (R69). The check's own
  `if` may read `item.state`.
- **R103 (2-F4, 4-F5). R77 is withdrawn.** Its reason was false: a part is a member of the
  node's header, not a file. A macro's `classifier` may have parts and place them in its
  body, as any agent node (P7, R68). The part of the accepted E43 that refused a part there
  is withdrawn too.

### Second round: patient data (2026-12-22), each as recommended

- **R104 (5-F4, 1-F5). Every argument of a `detect` or `retrieve` node goes in the request's
  body, and a service entry may only use routes that take them there.** Nothing from a job is
  written in an address. R74's `sentIn` member goes away. The SNOMED lookup's second request
  uses `POST /browser/{branch}/concepts/bulk-load`, with the ids in the body, in place of the
  `GET` with `conceptIds` in the address (R39 is changed in this). The route was read in the
  server's route list and not called. A service that can only be asked through its address
  cannot be used.
- **R105 (5-F6). Every outside service that is sent patient text must be known to keep it no
  longer than it needs to answer.** The design states what each one keeps, from the service's
  own documentation: the detector, the converter, the OCR service, speech-to-text. One that
  keeps more comes back to the owner. The agent owes the facts before the plans of slices 1
  and 2. No member is added to a detector's entry until then. Not checked: what each Azure
  service keeps by default.
- **R106 (5-F7). A check's `message` is kept for life,** as at 31, as an exception to the leaf
  rule: it is always the author's own fixed sentence, and publish refuses one built from
  data. Not checked: whether 31 already refuses that; if not, the refusal is new at 32.
- **R107 (5-F11, 3-F12). The release reason's text is stored with the job's text, removed by
  the same sweep seven days after the job, and readable by the job's owning account.** The
  clock is the job's, in line with R35. The hash, who and when stay for life. The drafted
  sentence says "until 7 days after the job finished".
- **R108 (5-F12). For a 32 job the engine sends a prompt's length to telemetry and not its
  hash.** A prompt that places only a date or a choice could be rebuilt from the public
  package. The record keeps each prompt's hash under its own rules. Not checked: whether
  anything in operations uses the hash in telemetry today.
- **R109 (5-F13). The "equals the default" flag is written only for an input whose value is
  itself kept for life.**
- **R110 (1-F7). An input is model-derived when it accepts OCR, is a transcript, or its
  extraction gives Markdown.** For Markdown a PDF's headings, tables and reading order come
  from the document service even when its characters come from the text layer. This widens
  R50. No fixture changes: every migrated text input is model-derived already (R62).

**Left to slice 5's plan, the owner not objecting:** what a `delivery` entry holds (5-F14);
who hashes a copy and what the Web sends for it (5-F10); where a copy made while the job is
still `delivering` is recorded (3-F6).

### Third round: inputs, rules and the migration (2026-12-22), each as recommended

- **R111 (1-F2). The email door keeps two of today's rules.** Numbered files fill a list input
  in order (`prior_notes-1.pdf`, `prior_notes-2.docx`), and a file named after an input wins
  over the email's body for that input. Two files that name the same single input refuse the
  message. This amends R54's "nothing else changed". Read by the reviewer in the intake code;
  the agent did not open it.
- **R112 (1-F3). `extract.format` names the input's own format, except that a list input names
  its element's format, and a transcript names itself.** A rows input `lab_rows` writes
  `"format": "lab_row"`.
- **R113 (1-F4). A spreadsheet cell:** for a labelled choice the cell holds the choice's
  `title`, not its stored value. A cell that does not fit refuses the whole file; the
  sentence names the row and the column and never quotes the cell. The forms of numbers and
  dates are slice 1's plan.
- **R114 (1-F11). Publish refuses an argument of a `detect` or `retrieve` node that can be
  `null`, unless the node's own `if` guards it,** as for a classifier's question (R18).
- **R115 (2-F2). A gate over a loop on a snippet folder is expanded at publish** into one
  condition for each item, joined by `or`, and counted against the size bound. A rule still
  never reads a snippet. The exact form is slice 4's plan.
- **R116 (2-F5). `pair` and `join` leave 32.** Pairing stays refused, as at 31. A `pair` of two
  loops' `.items` has no format a package can write and no place that can hold it. R90 to R97
  are kept as the starting design. This reverses the placing of #1485 in slice 3
  (`quick-rulings.md`). #1485 was moved to Milestone 44 on GitHub, with a note, on the
  owner's word (2026-12-22).
- **R117 (2-F6). Inside a `while` body, 31's refusal of a node that is neither returned nor
  read stays, and `alwaysRun` is not accepted there.** R53 applies outside a `while` body.
- **R118 (2-F7, 3-F3). The migration moves a hand-wired classifier into a macro only when the
  node's `if` is `null` and it sits beside the one node that places the macro.** Otherwise
  it stays a node, with a notice. Not counted: how many of the 8 fixture macros qualify.
- **R119 (4-F4). A list is one leaf in the record's list of leaves too** (R2, R34). Nothing
  inside a list is named there. A generated `judgement` classifier has three leaves:
  `answer`, `reason`, `evidence`.
- **R120 (3-F14). Publish reads only the package, never the migration's notices.** A hand edit
  whose rewriter output is valid is tracked by the migration's report alone. Part 09's
  sentence that publish refuses until every hand edit is made is reworded.

**All 28 findings that needed a ruling are ruled** (R98 to R120, with three left to slice 5's
plan). Of the review's 70 distinct findings: 36 corrected, 28 ruled, 5 checks (one done,
1-F6), 1 a plan's matter.

**Follow-ons found while the parts were revised (2026-12-22), not ruled:**

- **R83's proxy must pass two `POST` routes, not one,** since R104 moves the lookup's second
  request to `POST /browser/{branch}/concepts/bulk-load`. Whoever arranges the proxy should
  pass both. In read-only mode of the server, whether `POST` searches still answer is not
  checked.
- **R62's way out does not work for a Markdown input.** R62 says an author keeps an input from
  being model-derived by writing `ocr: false`. Under R110 a Markdown extraction is
  model-derived whatever `ocr` says. For such an input the way out is plain text, or no
  extraction.
- **Left "not ruled" by the revisers:** which format `extract.format` names on a list of
  `document` or `image` (R112 against R3); whether `with` may still hold a literal `null`
  (R114); the class of the `evidence` leaf in the record's list of leaves (R119); and two
  sentences for the sentence review.

## The mailbox and the SNOMED server (2026-12-22), each as recommended

Both are the owner's to arrange and neither is engine work. Facts were looked up first; they
changed what R101 and R83 had assumed.

- **R121. The intake mailbox's tag is set to one day, not seven** (R101 is changed in this).
  Exchange applies tags to a mailbox about once in seven days, so a one-day tag means one to
  eight days in the folders, and a seven-day tag would mean seven to fourteen. Read in
  Microsoft's documentation ("How retention age is calculated in Exchange Online"). Read in
  `EmailIntakeProcessor.cs`: the engine never re-reads `Processed` or `Rejected`, and a
  queued message waits two hours at most by default. Not checked: the mailbox itself.
- **R122. Single item recovery is turned off on that mailbox and its deleted-item period is
  set to zero.** Otherwise a "permanently deleted" message stays recoverable by an
  administrator for 14 more days by default (Microsoft's documentation, "Recoverable Items
  folder in Exchange Online"). Not checked: whether it is on for this mailbox, and whether a
  hold is on it, which would keep everything whatever the tag says. The owner's first
  command shows both.
- **R123. `docs/CONFIGURATION.md` is corrected in a separate change on `main`, on the owner's
  word,** after the commands have run and no hold was shown. It says 30 days today.
- **R121 and R122 are done (2026-12-23, about 00:50 UTC), by the owner's report; the agent
  measured none of it.** On `consults@consultologist.ai`: the policy was `Consults Intake
  Retention`, with no litigation hold, no in-place hold and no retention hold. Its one tag,
  used by no other policy, was renamed from `Consults Intake 30-Day Delete` to `Consults
  Intake 1-Day Delete` and set to 1 day, `PermanentlyDelete`. `SingleItemRecoveryEnabled`
  went from True to False and `RetainDeletedItemsFor` from 14 days to 0. **Exchange Online
  accepted 0,** which the agent had not been able to confirm. Exchange warned that the
  recovery change can take up to 240 minutes. The assistant was started, and a read-back
  confirmed every value. At 01:20 UTC the Inbox held 5 items, all more than 10 days old by
  the message trace, and Recoverable Items › Purges held 3; `Processed`, `Queued` and
  `Rejected` were empty. Sent Items was not reported then; at 18:46 UTC the same day every
  folder of the mailbox, Sent Items among them, held no visible item, and
  `Get-OrganizationConfig` showed no organisation-wide hold. **To confirm on 2026-12-24:** Inbox
  and Purges at 0. **Confirmed the same day, 15:23 to 16:03 UTC, by the owner's report:**
  Recoverable Items at 0 in every subfolder and no mail in the Inbox. R123, the correction
  of `docs/CONFIGURATION.md`, is pull request #1618 into `main`. **It was merged on
  2026-12-23 at 17:36 UTC** (read from GitHub on 2026-12-24; this line said "not merged"
  until then, which was stale), so R123 is done.
- **R128. Nothing replaces Sent Items for tracing a sent message** (2026-12-23). The owner
  says nobody used it for that. Read in the code: each delivery is recorded on the job and
  operator alerts are logged. Not checked: whether a reply to an email sender (queued,
  refused) is recorded anywhere but the log.
- **R129. `support@consultologist.ai` stays without a retention rule for now,** and the
  question is recorded as open (2026-12-23). It is a working mailbox that people read back
  through, and no patient text is known to have arrived there; the agent has read nothing in
  it. If it is settled later, the agent's starting position is a longer tag, such as 90
  days, and telling clinicians not to send patient details to it. **Asked again on
  2026-12-24: the owner leaves it open as it is.**
- **R124. The SNOMED server goes behind a rule, not into read-only mode** (R83 is narrowed in
  this). The rule passes every `GET`, `POST /{branch}/concepts/search` and
  `POST /browser/{branch}/concepts/bulk-load`, and refuses everything else. Read in
  Snowstorm's source at tag 10.9.1 (`SecurityAndUriConfig.java`, `ConceptController.java`):
  read-only mode refuses every `POST` but FHIR, two utility routes and, with
  `snowstorm.rest-api.readonly.allowReadOnlyPostEndpoints`, `bulk-load`; it refuses the term
  search. Measured: the server is 10.9.1 and answers without credentials. Inferred: it is
  not in read-only mode, since its route list shows 84 write-method routes, which that mode
  hides. Not tested: whether a write route acts for a stranger.
- **R125. It is done now, apart from Milestone 40.** The slice that builds `retrieve` starts
  with a gate: both `POST` routes answer through the rule.
- **R126. The owner checks it.** After the rule is in place the owner runs one write-method
  request the agent writes, which must be refused; the agent then repeats the two read-only
  requests with fictional values. Before the rule is added, the routes the MCP app uses on
  the same server are read, or it may stop working; its source is not on this machine.

**The FHIR way, checked on the owner's word (2026-12-22), not taken.** *(Corrected on 2026-12-23, below: a body with the value set inline answers 200.)* In read-only mode
Snowstorm lets every `POST` under `/fhir` through and guards FHIR writes itself (read in
`FHIRValueSetProvider.java` and `FHIRCodeSystemProvider.java` at 10.9.1; the concept-map and
bundle providers not read). On the running server `GET /fhir/ValueSet/$expand` answers, and
`POST /fhir/CodeSystem/$lookup` answers, but `POST /fhir/ValueSet/$expand` answers 404
"HAPI-0436: Resource null is not known" for every body tried (five), and a form post is
refused. So the term cannot be sent in the body by that route on 10.9.1. Snowstorm's newest
source handles the posted body differently; whether a later version answers is not checked.
One `GET` expand asking for designations did not answer in 40 seconds. This removes the
follow-on "R83's proxy must pass two `POST` routes" below: R124 says so.

- **Facts for R124 and R126, found 2026-12-23.**
  - **The MCP app sends the server only `GET`.** Read in its source, `SnowstormFunctions.cs`
    and `TerminologyInfo.cs` at commit `0137d0f4` (2026-09-13): `/MAIN/concepts` with `term`
    or `ecl`, `/MAIN/concepts/{id}`, `/browser/MAIN/concepts/{id}`, `/MAIN/descriptions` and
    `/codesystems`. The rule does not stop it. Not checked: that the deployed app is that
    commit.
  - **The server is fronted by nginx 1.24.0 on Ubuntu,** by its response headers. It is not
    the machine the agent works on, so its configuration is not read and the rule the agent
    wrote is from memory of nginx and not tried.
  - **The page at the server's root** (154 KB of HTML, dated 2025-12-22) is not read. If it
    is a SNOMED browser it may send a `POST` the rule refuses.
  - **The check that needs no write:** `POST /util/ecl-string-to-model` is a read-only route
    that is not on the rule's list. It answers 200 today (measured). After the rule it must
    answer 403. A `DELETE` on `/version`, which has no such route, must answer 403 too.
    Neither can change anything, so the agent may send both.
  - **Found beside this, about the product as it runs today:** the MCP app writes the search
    term in the address of its `GET` and in its own log line (`search_concepts: term=…`).
    The terms come from an agent reading a job's text. Not checked: where that log is kept
    and for how long, and what the server's nginx logs keep. Not ruled.
- **R124 to R126 done, 2026-12-23 about 20:04 UTC.** The rule is on the server, added by the
  owner's other agent, and the agent's check passed at 20:06 UTC.
  - **What is on the server (by the other agent's report, not read by this agent):** a list
    in `/etc/nginx/conf.d/snowstorm-allowed-methods.conf`, and the refusing line at the start
    of two locations, `/snowstorm/snomed-ct/` and `/snowstorm/`. The `bulk-load` pattern was
    widened to take the `snomed-ct/` path. A copy of the old site file is kept on the server;
    restoring it, deleting the new file and reloading undoes the rule.
  - **Measured by this agent after the rule, all with fictional values:**
    `POST /util/ecl-string-to-model`, `DELETE /version`, `PUT /version` and
    `POST /fhir/CodeSystem/$lookup` answer **403** from nginx. `POST /MAIN/concepts/search`,
    the same under `snomed-ct/`, `POST /browser/MAIN/concepts/bulk-load`, the same under
    `snomed-ct/`, `GET /version` and a `GET` term search answer **200**.
  - **So Snowstorm's FHIR `POST` routes are now refused too.** The `$lookup` that answered 200
    on 2026-12-22 answers 403. Nothing the design uses sends one; a later use of FHIR by
    `POST` would need the list widened.
  - **By the report, not measured by this agent:** Snowstorm's port listens on localhost only
    and the firewall refuses it from outside, so the rule cannot be gone around. In 14 days
    of logs the only `POST`s were the agent's nine FHIR tries of 2026-12-22. The browser page
    at the root still answers 200; its own `POST`, if it sends one, is not in the logs.
  - **The side finding, part answered by the report:** nginx keeps the full address of every
    request, search terms included, in its access log, rotated daily and kept 14 days,
    readable by root and the `adm` group. Where the MCP app keeps its own log is not
    checked. Not ruled.
  - **Not done:** a consult run through the engine after the rule. The MCP app sends only
    `GET` and a `GET` search answers 200, so none is expected to fail.
- **Allowing the FHIR read operations by `POST`, on the owner's word of 2026-12-23.** One
  line for the server's list, given to the owner to pass on; not yet reported as added.
  - **Read first, in Snowstorm's source at 10.9.1, every FHIR provider:** the operations
    `$lookup`, `$validate-code`, `$subsumes`, `$expand` and `$translate` are marked
    idempotent and write nothing. **One operation writes:**
    `$upload-external-code-system` on `CodeSystem`. So the line names the five operations
    and does not pass every address with a `$`. Plain `POST` on `ValueSet` and
    `StructureDefinition` creates a resource and stays refused.
  - **The line passes the type form only** (`/fhir/CodeSystem/$lookup`), not the form with an
    id (`/fhir/CodeSystem/{id}/$lookup`).
  - **Measured after the rule:** by `GET`, `/fhir/metadata`, `CodeSystem/$lookup` and
    `ValueSet/$expand` answer 200.
  - **Still true:** `POST /fhir/ValueSet/$expand` answered 404 on 2026-12-22 before any
    rule, so the line restores `$lookup` and the like, not a term search by FHIR `POST`.
- **The FHIR line is on the server since 2026-12-23, 20:28 UTC,** added by the owner's other
  agent and checked by this agent at 20:30 UTC.
  - **The line as added is wider than the one the agent wrote** (by the report): it also
    passes the form with an id in the address and the `snomed-ct/` prefix. The five
    operations are the same.
  - **Measured by this agent:** `POST /fhir/CodeSystem/$lookup` answers 200, through both
    prefixes. `POST /fhir/ValueSet/$expand` answers 404, from Snowstorm and not from nginx,
    as it did before any rule. The first rule's checks are unchanged: the util `POST` and
    `DELETE /version` 403; the term search, `bulk-load` and a `GET` search 200.
  - **By the report, not sent by this agent because they are writes if they get through:**
    a FHIR create, update and delete, and `POST ConceptMap/$closure`, answer 403.
    `$validate-code` and `$subsumes` by `POST` answer 200.
  - **Part 04 § 5.3 of the design is corrected:** it said the FHIR `POST` routes are refused.
- **Correction of the FHIR check of 2026-12-22, found 2026-12-23: `POST /fhir/ValueSet/$expand`
  does work on 10.9.1, with the value set given in the body.** The finding above ("404 for
  every body tried") is true of the five bodies and wrong as a conclusion.
  - **The cause of the 404 is a fault in Snowstorm 10.9.1's code, not a setting.** Read in
    its source: a posted `url` is read with `toString()`, which for a URI gives
    `UriType[http://…]` and not the address, so no value set is found and the server
    answers "Resource null is not known". The master branch reads the value properly. Not
    run: a later version.
  - **Measured:** `url` as `valueUri` answers 404; `url` as `valueString` answers 400 (the
    type is refused); **a `valueSet` parameter holding a value set that includes
    `http://snomed.info/sct`, with `filter` "asthma", answers 200** with 244 matches, in 1.9
    seconds. An expand saves nothing (read in the source).
  - **Confirmed by the owner's other agent the same day (its report, not measured by this
    agent):** each body form answers the same when sent straight to Snowstorm on the server
    as through nginx, so the rule is not the cause. `url` in the address with the other
    parameters in the body answers 404 too. A value set in the body with an expression
    filter (`constraint`) expands.
  - **What this changes:** nothing ruled. R124's rule is in place and works. It does mean a
    term search by FHIR `POST` is possible on this version, which the note above said it was
    not; Snowstorm's read-only mode with FHIR would have been a workable other way. Not
    measured: whether the FHIR search gives the same matches and order as
    `POST /{branch}/concepts/search`.
- **The three follow-ups on the SNOMED server, done by the owner's other agent on 2026-12-23**
  (its report; this agent measured none of it). Nothing about the logs was changed.
  - **The note on the server is corrected** for `POST $expand`.
  - **A consult ran through the rule:** a dev smoke at 20:07 to 20:12 UTC made 60 lookups
    through nginx, all 200, none 403.
  - **The deployed MCP app is the commit this agent read,** `0137d0f4`, release v2026.09.1.
  - **The MCP app's log goes only to one Application Insights component, kept 90 days.** The
    line `search_concepts: term=…` is not in it: only the host's "Executing" and "Executed"
    lines are, 4,123 of each since 2026-09-25. The likely cause is the default filter, not a
    choice. Two warning lines of 2026-10-18 match `search_concepts` or `term=`; they were
    counted, not read. Readers: the owner, and the engine's managed identity, which holds
    Contributor and Reader on the whole subscription.
  - **Read by this agent in the app's source after the report:** the warning comes from
    `SnowstormFunctions.cs:304`, which writes the full address and Snowstorm's answer when
    Snowstorm answers a failure; line 297 writes the address as an error when Snowstorm is
    unreachable. The address holds the search term. So a term reaches the log whenever a
    lookup fails. The same lines exist for `ecl_query` and the others.
  - **Not checked, and it may matter more:** `Program.cs` turns on Application Insights for
    the worker, which by this agent's memory records each outgoing HTTP call with its full
    address in the `dependencies` table. If so, every search term is kept there for 90 days.
    The report looked at the log lines, not at that table.
  - **Checked by the other agent the same day, and it is so (its report, count only, no term
    read):** the `dependencies` table holds 4,122 records with `term=` in `data`, from
    2026-09-25 to 2026-12-23, against 4,123 term searches. So every term search since
    September is kept for 90 days. The other calls (441, 187 and 65) carry no query string.
  - **Read in Microsoft's documentation:** `data` is "HTTP URL with all query parameters";
    a Delete Data API and a Purge API remove records from a table and cannot be undone; a
    transformation at ingestion can store addresses without query strings.
  - **Read in the app's source:** `search_concepts` and `ecl_query` both build a `GET` with
    the term or the expression in the address (`SnowstormFunctions.cs:38`, `:193`).
  - **Not checked:** how many of the 4,122 came from real referrals and how many from dev
    runs; whether the component is workspace-based, which the deletion and the
    transformation need.
  - **Ruled the same day:** R130 to R132, below.
- **R130. Search terms sent to the SNOMED server are clinical text and stay out of logs**
  (ruled 2026-12-23), as #245 ruled for the engine's own telemetry. They are words an agent
  picked from a job's text.
- **R131. It is fixed in the MCP app, now and apart from Milestone 40, by the owner's other
  agent.** The app sends the term search and the expression query by
  `POST /MAIN/concepts/search`, with the term or expression in the body, and its own log line
  drops the term. Stripping query strings at ingestion is not the fix: it would leave the
  nginx log as it is. Not measured: that the `POST` search gives the app the same matches as
  its `GET`; the other agent checks that before deploying.
- **R132. The records already kept are deleted once the fix is deployed:** the 4,122
  `dependencies` records and the two warning lines of 2026-10-18, by the other agent, with a
  count before and after. The deletion cannot be undone. The server's nginx log is left to
  age out, 14 days after the fix. (Changed by R228 on 2026-12-25: the lines were removed
  then.)
- **R131's comparison stopped the fix, and the cause is found (2026-12-23).** The other agent
  compared the app's `GET` with a `POST` carrying `activeFilter: true` and found different
  concepts (asthma 455 against 253), so it stopped as told. Nothing is committed, deployed
  or deleted.
  - **Cause, read in Snowstorm's source at 10.9.1:** the `POST` route calls the same method
    as the `GET`, with the same parameters. The `GET`'s parameter is named `activeFilter`.
    The app sends `active=true`, a name Snowstorm does not have, so it is ignored.
  - **So the app as it runs today returns inactive concepts** to the model for a search
    with no semantic tag, and the model cannot tell: the app passes on only id and two names
    (`SnowstormFunctions.cs`, `FetchConcepts`). For "asthma" the first concept returned is
    inactive. A search with a tag goes through an expression, which matches active concepts
    only.
  - **Measured by this agent, on "asthma", "heart attack" and "fracture femur", limit 10:**
    the app's `GET` and a `POST` with no `activeFilter` give the same bytes (455, 16 and
    289 concepts). A `GET` with `activeFilter=true` and a `POST` with `activeFilter: true`
    give the same bytes too (253, 11 and 205). With a term and the disorder expression, the
    app's `GET` and a `POST` with no `activeFilter` give the same bytes, 13 concepts, in 1.5
    and 1.4 seconds.
  - **Not reproduced:** the other agent's time-out of over 60 seconds, which was with
    `activeFilter: true` beside the expression. Not measured by this agent.
  - **What follows:** R131 can be done as ruled, with no change in what the model receives,
    by leaving `activeFilter` out of the body. Whether the app should also start filtering
    out inactive concepts is a separate change to what consults receive, put to the owner.
  - **The 32 design is not touched by this:** its lookup sends `activeFilter: true` (R39's
    measured request).
- **R131's fix is released, 2026-12-23 21:10 UTC:** `v2026.12.1`, commit `ff2fefaa`.
  - **Measured by this agent:** the app's `/api/Public/Terminology` reports that commit and
    release.
  - **Read in the released source:** `search_concepts` and `ecl_query` send
    `POST …/concepts/search` with `termFilter`, `eclFilter` and `limit`, and no
    `activeFilter`; the log lines carry lengths; the two failure lines carry the fixed
    address and a byte count, no term and no reply body.
  - **Still a `GET` with `ecl=` in the address:** `get_terminology_info`, for its counts.
    The expressions are fixed concept numbers written in the code, not text from a job. So a
    check for "no new `ecl=`" will find these, and they are harmless.
  - **Verified by the other agent on dev (its report):** a smoke consult made 61 `POST`s to
    `/MAIN/concepts/search`, all 200; 0 of 75 new `dependencies` records and 0 of 76 new
    nginx lines carry `term=` or `ecl=`.
- **R132's deletion is submitted, 2026-12-23, and not yet complete** (the other agent's
  report). Two purges are pending; Azure runs them in the background, hours to days.
  - **`AppDependencies`:** 4,123 records, named `GET /snowstorm/snomed-ct/MAIN/concepts`,
    before 21:12:17 UTC. The filter is the request's name because the purge refuses a
    "contains" filter; checked first to match the same set and nothing else.
  - **`AppTraces`:** 22 warnings of 2026-10-18, not 2. The earlier "2" was the severity.
  - **The data sits in a Log Analytics workspace,** not in the component, so the purge ran
    on the workspace, limited to this component. No other component there held such records.
  - **The nginx log's old lines age out by 2027-01-06.**
  - **Owed:** the counts after the purges complete, expected 0 and 0.
- **R133. The MCP app filters out inactive concepts, as its own change and release after
  R131's** (ruled 2026-12-23), by the owner's other agent, apart from Milestone 40. It sends
  `activeFilter: true`. One fictional consult is read on dev before and after. The two
  changes are kept apart so each effect can be told. Not checked: whether anything later in
  a 31 job catches an inactive code; and the other agent's time-out with `activeFilter:
  true` beside an expression is not reproduced or explained, so it is measured again before
  this change ships.
- **R127. Whether the SNOMED server requires a key to read it is out of Milestone 40 and in
  Milestone 44,** as #1617, opened on the owner's word. The engine's side would be one secret
  setting sent as a header, and the MCP app would need the key too. Not checked: whether the
  SNOMED CT licence requires access control, which should be read before it is ruled.
  **Moved to Milestone 43 on the owner's word the same day,** as a decision only: its answer
  does not depend on XML, and Milestone 44 may not start. The building is left for whichever
  format version comes next. It has no label, by the owner's choice.

## The facts left uncounted beside seven rulings, found 2026-12-23

On the owner's word. Each ruling above said "not counted", "not read" or "not checked". How
they were found: 31's code was read; the 25 migrated fixtures
(`tests/Fixtures/ByteEquivalence/migrated/`, with `hand-edits/` laid over them) were
published offline with `scripts/check-workflow-package-v31.cs` into a scratch folder outside
the repository, and each `resolve.json` was read by a throwaway script. **22 of the 25
publish; three do not** (`example-macros` and `example-macros-warnings`: one macro's `if` is
a sentence, a hand edit no file answers; `example-nested-note`: 120,814 steps against
10,000). The counts from `resolve.json` cover the 22, 184 nodes.

- **R51, what 31 does when one reply is invalid and the next is empty.** Read in
  `PlanRunner.Agents.cs` (`RepliedAsync`, `OnInvalidAsync`): an invalid reply is asked again
  once under `onInvalid: "retry"`; an empty valid reply is never asked again and fails the
  node at once with its `failIfEmpty` sentence. So invalid then empty fails with the empty
  sentence, and a node makes at most two calls for content. **R51 keeps 31's limit.** What
  is new at 32 is a second try after an empty reply.
- **R53, fixture nodes that nothing reads: none.** In the 22 packages every one of the 184
  nodes is read by a node, a loop's `ret`, a macro's or snippet's `if`, a deliverable or a
  check. So R53's refusal stops no fixture, and the migration writes no `alwaysRun` for
  them. The graph's edges alone show four as unread; three are read only by a macro's `if`
  and one only by two snippets' `if`, which the graph does not draw. Not counted: the three
  packages that do not publish.
- **R62, `computed` nodes that read a text input directly: none.** No node of kind
  `computed`, `rendered`, `if`, `case` or `while` reads one. The fixtures hold one node of
  kind `computed` in all. 13 `for` loops run over an input that is a list of text items;
  31 already records each of those loops as model-derived. So R62 changes no fixture's
  record. Not counted: the three packages that do not publish.
- **R82, whether the catalogue name must equal the deployed name: at 31 it is the deployed
  name, and at 32 it cannot be.** Read in 31's code: the binding's `agentName` and
  `agentVersion` go unchanged into the model service's agent reference
  (`RunAgentNodeV31Activity.cs:81`, `AgentSectionGenerator.cs:74`). Read in Microsoft's
  documentation of the service: an agent's name holds letters, digits and hyphens only. So
  a name with an underscore cannot be a deployed name. **This reaches R56 as well as R82:**
  `test_json`, `concept_extraction` and `custom_json` cannot be deployed names either, and
  R72's seven members hold none for the deployed name. Put to the owner.
- **R118, how many hand-wired classifiers move into their macro: six of nine, and two are
  not decided by the ruling's words.** The migrated fixtures hold nine macros gated by a
  hand-wired `judgement` node, not eight (`gates.md` says 8; which one it left out is not
  found).
  - **Six qualify** (`if` is `null`, beside the one node that places the macro):
    `follow_up` in `edge-missing-marker` and in `edge-unruled-whitespace`; `red_flags` and
    `safety_net` in `example-macros` and in `example-macros-warnings`.
  - **One does not:** `letrozole_prescription_text` in `test/general`; its classifier has an
    `if` of its own. It stays a node, with a notice.
  - **Two are not decided:** `house_style` in `example-macros` and in
    `example-macros-warnings`. The macro is placed in a snippet (`snippets/style.md`), which
    one node reads. Put to the owner.
  - The four in the two packages that do not publish were read in their source files, not in
    a `resolve.json`.
- **R60, whether any account is pinned to a public package today: not found.** It needs a
  read of the production store, which this agent does not make. **Answered 2026-12-24 by the
  other agent's read:** yes, three of four accounts ("Two reads of production", below).
- **R80, the `max` for `example-nested-note`: still owed,** when its hand rewrite is done.
  Confirmed meanwhile: 31's publish refuses it at 120,814 steps.
- **R134. An agent's catalogue name keeps underscores, and its entry gains a member holding
  the name it is deployed under** (ruled 2026-12-23). The member is written out for every
  agent and an entry without it is refused; nothing is derived from the catalogue name. It
  is an eighth member beside R72's seven; its own name is the plan's. R56's names and R82's
  rename stand. So R82's check is answered: the rename to `text_writer` does not have to
  equal a deployed name. Not checked: whether a new deployed name needs a new attested
  definition for each agent.
- **R135. A hand-wired classifier does not move into its macro when the macro's marker sits
  in a snippet** (ruled 2026-12-23). It stays a node, with a notice, as R118's "otherwise";
  the rewriter follows no snippet to find who places a macro. This settles the two fixture
  macros R118's words left open (`house_style` in `example-macros` and in
  `example-macros-warnings`). So of the nine: six move and three stay.
- **R80's values, measured with 31's publisher on 2026-12-23,** on a scratch copy of the
  fixture with `max` written on its two `for` loops (`sections`, then `paragraphs`): 8 and 6
  publish; 30 and 30 publish; 60 and 60 are refused at 11,054 steps; 70 and 70 at 14,994.
  The three refusals (with 120,814 for no `max`, where a list's bound is 200) fit
  `3 × sections × paragraphs + 4 × sections + 14`, so 8 and 6 come to 190 steps of 10,000,
  and the largest equal pair that fits is 57 and 57. The formula is fitted, not read in the
  code. **"The largest values that publish" has many answers,** since two numbers are
  chosen; put to the owner. Not measured: 32's own count of steps, which the rewritten
  package may change.
- **R136. `example-nested-note` gets `max` 8 on its `sections` loop and 6 on `paragraphs`**
  (ruled 2026-12-23). This changes R80's "takes the largest values that publish" to these
  values: an example's limits are small and readable. They are written in the notice, and
  checked once more when the package is rewritten at 32, whose count of steps is not
  measured. If they do not publish at 32, it returns to the owner.
- **R136 changed the same day: the values are 16 and 16,** on the owner's word, not 8 and 6.
  Measured with 31's publisher: 16 and 16 publish. By the fitted formula they come to about
  850 steps of 10,000. Everything else in R136 stands. The `max` is package content, a
  member of each loop node in the package's own files; the limit of 10,000 is an engine
  limit (`RunLimits.JobInstances` at 31).
- **What the 32 design says of these limits, re-read on the owner's word (2026-12-23).**
  - **At 32 the number is `stop.max`, not `max`:** a `for` has `stop { until, max }`, and
    `stop.max` is always written, an integer of at least 1 or `null` (part 05 § 2.3;
    `names.md`, G12 and ruling 20). So R136's values are `"stop": { "until": null, "max": 16 }`
    on each of the two loops.
  - **Items past `stop.max` are not run and are recorded,** as at 31: state `not_run`, reason
    "not run: beyond max …", and the loop's `.stopped` is `"bound"` (part 05 § 2.3).
  - **200 items for one loop is an engine setting** (part 05 § 2.1). **The job's 500 calls
    count `detect` and `retrieve` calls too** (part 04 § 11.4; R52).
  - **The header's `limits` keeps 31's ten,** with the file limits added (part 08 § 3.1). The
    limit of 10,000 instances is one of the ten.
  - **A gap:** the design nowhere states the limit of 10,000 instances by name, nor that
    publish works out the worst case and refuses above it. Both come only through "keeps
    31's ten" and through part 09's mention of the 120,814 steps. Nothing says how a
    `detect` or `retrieve` node, a macro's generated classifier or an extraction counts
    toward the instances. Not ruled; it is why R136 is checked again at 32.
  - **The agent's earlier pointer was wrong:** it named part 05 § 11.4 for the limits. That
    section is "Left to a slice's plan". The limits are in part 05 §§ 2.1 and 2.3, part 04
    § 11.4 and part 08 § 3.1.
- **How 31 counts a job's size, read for the gap above (2026-12-23).**
  - **At publish** (`PublishNotes.cs`): instances are 1 for every node; a `for` is its bound
    times (1 for the item and its body); a `while` its passes and its passes times its body;
    an `if` or `case` its largest branch; a function call its body; each deliverable 1.
    Calls are nodes of kind `agent` only, multiplied through the loops around them. Minutes
    are the calls, one minute for each round of the ceiling. This gives exactly the formula
    fitted for `example-nested-note`.
  - **At the run** (`PlanRunner.cs`): an instance is opened for a node, check or deliverable
    instance, a loop item, a pass and a call's body, and the job fails past the limit. An
    agent call is counted once when it is sent; a repair or a retry is part of its call.
    A render takes no call.
  - **Read in the design:** publish generates one `judgement` node for each macro with a
    question, in each node that places it, and it is called once (part 05 § 7.10). Each
    extraction has its own row (part 08 § 4).
  - **Four questions are put to the owner** on how 32 counts.

### How 32 counts a job's size (ruled 2026-12-23), each as recommended

- **R137. 31's three estimates carry over to 32 as they are.** Publish refuses a package whose
  worst case passes the instance limit, and writes a note when its worst case passes the
  calls limit or the minutes limit. The limits stay engine settings, recorded in the job's
  header.
- **R138. Publish counts every call the run counts.** The calls estimate and the minutes
  estimate count `agent`, `detect` and `retrieve` nodes and each generated classifier,
  multiplied through the loops around them. A generated classifier's call counts against
  the job's limit at the run too.
- **R139. Each request of a `retrieve` is one call against the job's limit,** at the run and
  at publish. A second request is a new request, not a retry. So the SNOMED lookup of R39 is
  two calls for one term. Not measured: how many terms the four concept nodes propose.
- **R140. Whatever has a row of its own is one instance** against the instance limit. So an
  extraction is one, and a generated classifier is one, as a `detect` or `retrieve` node
  already is.

These close the gap found on re-reading the limits. R136's values are still checked when
`example-nested-note` is rewritten at 32.

### Six decisions ruled on 2026-12-23, each as recommended

The owner asked what could be answered now. Found first: the macro round is not open (held
2026-12-21, M1 to M20), and two of the nineteen decisions left to plans were already ruled
(E88 by R56 and R82, E91 by R60).

- **R141. The MCP app stays as it is through Milestone 40,** and whether it is retired is
  decided with #1450 in Milestone 41. Read: 31 runs from frozen code until #1450 and its
  agents call the app (part 09 § 12); at 32 `retrieve` nodes call the server and an agent
  with tools is refused (round 9). Not checked: whether the owner uses the connector to the
  app in their own account.
- **R142. The rewriter writes `\r\n` itself** (E89), so a migrated folder on disk is in the
  stored form and hashes the same before and after upload. Read: 31's migration wrote its
  own stored form, `\n`, in every file (`V31/Migration/Migrated.cs:338`); `\r\n` is the one
  form at 32 (`quick-rulings.md`, #1465).
- **R143. The rewrite of a read of `label` on an element of a loop's `.items` is a step of
  its own** (E85; step 27), mechanical, reported in the renames line with its count
  (`names.md`, H23 and ruling 3).
- **R144. Step 56 writes one notice for every `if` on a node, saying removed or left**
  (E81). The rewriter cannot tell an author's `if` from one the 30-to-31 migration wrote.
  Measured on the scratch copy of the fixtures: 56 of 163 nodes in 24 packages carry an
  `if` (40 `rendered`, 10 `agent`, 6 flow nodes), at most 8 in one package.
- **R145. The migration's report and the hand edits are kept as at 31** (E78, E79). The
  report is attached to the migrated version's publish record and holds notices, hand edits
  and renames. Each fixture keeps `hand-edits/` and `options.json` beside it, and a public
  package keeps its own in its repository. Read in the design's text (part 09 § 14.1), not
  in 31's code.
- **R146. The design and the rulings are not posted yet.** They are posted after one
  complete fictional package is written at 32, which may change some rulings.

**Still for a later round, not read yet:** E6, E16, E27, E49, E62, E76, E77, E87, E90, and
#1617 (the SNOMED CT licence). **Waiting on building:** E18 (the converter library's
output) and E26 (the cost of a list operation is not measured).

### Eight more decisions ruled on 2026-12-23, each as recommended

- **R147. The new operations print as `name(a, b)`** (E27): `first`, `last`, `reduce`,
  `merge`, `missing_some` and `transcript_text`, by 31's rule for every other operation
  (31 part 03 § 8, read).
- **R148. The template dialect gets a new major version of its own at 32** (E49), recorded
  in `lock.json`, set in the first plan that changes the dialect. The scaffold keeps 31's
  until then. It follows E5, which did the same for the format dialect's id.
- **R149. The note on calls in flight multiplies the `parallel` numbers down each nesting
  path** (E62), as 31 did with caps, and 31's sentence for a loop with no cap leaves 32,
  since every loop states its number (`PublishNotes.cs`, read; part 05).
- **R150. The `computed` node that step 34 adds has the input's id with `_text`** (E87),
  and its value is `transcript_text` of the input's value. The step writes a notice naming
  the node, and a hand edit if that id is taken. Measured: no fixture has a transcript
  input, so nothing exercises the step.
- **R151. The keyword registry file is `keywords.json`** (E6), and an entry's members are
  `format`, `keyword`, `kind`, `values` and `descriptions`. `kind` is `distinguishing` or
  `restricting`. `descriptions` holds one text for each value of a keyword of ours and is
  absent on a standard keyword.
- **R152. `WorkflowPackages/Current` changes by addition only at 32** (E16), as at 31.
  `Label` is filled from `title`, `Format` carries the narrowed format, and new members for
  the default, `entry` and `extract` are named as the manifest names them. Slice 1's plan
  lists them. Read: it is the only contract of the Copilot agent and the Zoom app
  (31 part 02 § 12).
- **R153. The snapshot's rules** (E90). It is first regenerated in the line-endings plan,
  which changes every hash. Each later plan that changes results on purpose regenerates it,
  and its pull request shows the difference. The three hand-rewritten packages get one when
  they first publish, in slice 6. A script of its own makes it from the copied code, and a
  test an author wrote gets a hand-edit notice.
- **R154. Reading the SNOMED server needs a key, and it is done now** (#1617, moved up from
  Milestone 43). The rule in front of the server refuses a request without the key, and the
  MCP app sends it. The other agent does the work, as with R131. At 32 the engine sends the
  key from a secret setting, and the service's catalogue entry says a key is needed, never
  the key. Read, through a subagent, in the National Library of Medicine's copy of the
  SNOMED CT Affiliate License Agreement (undated): clause 2.7 asks for "reasonable measures
  to ensure that the International Release ... cannot be accessed or downloaded from the
  Licensee's systems except by authorised users", and clause 2.2.4 allows a system open to
  the public only if its users "are not able to extract any substantial portion of SNOMED
  CT". Measured earlier: the server answers any `GET` without credentials. Not read: the
  Canadian national licence terms and the fee appendix. The agent's reading, not legal
  advice. Not done yet; #1617 itself is not edited or commented.

**Still open of the plan matters:** E77 (the rerun comparison, a round of its own), E76 (a
list for slice 5's plan), E18 and E26 (waiting on building).

### The rerun comparison's open points (E77), ruled 2026-12-23, each as recommended

- **R155. The `reason` enum has seven values:** `package_version`, `input_hash`,
  `engine_version`, `reads`, `profile`, `edition` and `service_version`. The first five name
  the reasons round 11 gave in words. `edition` is a `retrieve` whose edition changed, and
  `service_version` an extraction under a new service version (part 08 § 10.3); those two
  names are the agent's.
- **R156. Outcomes are stored on each row of the new job,** written when the node finishes,
  so the seal covers them. The earlier job's hashes are kept for life and are read then.
- **R157. The job's verdict:** `differs` if any counted node differs; otherwise
  `cannot_compare` if any counted node could not be compared; otherwise `matches`. `null`
  when the job is not a rerun.
- **R158. A node or leaf whose `expect.reproducible` is `false` gets an outcome,** recorded
  and shown, and it never counts in the verdict.
- **R159. The member naming the earlier job is `rerunOfJobId`,** in the start request and
  the record's header. The clinician's door is Create's; its screen is Milestone 41's work.
  Measured: the name is in the engine's code (8 uses), beside `SourceJobId` (33). Not
  checked: which name the records of versions up to 30 store.

The seed and History's line stay K11 and K33. **Left of the plan matters:** E76 (a list for
slice 5's plan), E18 and E26 (waiting on building).

### The four checks owed from the review, made 2026-12-23

Facts only; three questions go to the owner from them.

- **N21a (5-F6, R105): what each Azure service keeps of what it is sent.** Read in
  Microsoft's "Data, privacy, and security" page for each service, not measured.

  | Service | Used for | Keeps |
  |---|---|---|
  | Speech, fast transcription | speech-to-text | Nothing after the response ("no data trace"). Read in code: the engine uses `Azure.AI.Speech.Transcription`, the fast route (`AzureSpeechToText.cs`) |
  | Document Intelligence | OCR, `prebuilt-read` | The input and the result for 24 hours after the analysis completes, in the resource's region. `Delete Analyze Result` removes both sooner |
  | Content Understanding | the converter to Markdown | The result for up to 24 hours; `Delete Result` removes it sooner. The page states two things about the input: kept up to 24 hours, and kept only while processing |
  | Language, Text Analytics for health | the detector | The result for 24 hours (the call is asynchronous). The Language service also logs input text for 48 hours for troubleshooting unless the request sets `loggingOptOut` |

  Not checked: whether `loggingOptOut` already defaults to true for the health feature;
  whether the engine calls `Delete Analyze Result` today; whether the Content Understanding
  analyzer the converter uses calls an Azure OpenAI model, which has its own retention
  page, not read.
- **N45a (1-F8): the deployed names of all five agents.** Read in
  `agents/v31/bindings.json`: `test-json` (version 48), `judgement`, `classification`,
  `concept-extraction` and `custom-json` (version 1 each). The engine has no map: the
  binding's name goes unchanged to the model service (`RunAgentNodeV31Activity.cs:81`),
  which allows letters, digits and hyphens only. So none of the five snake_case catalogue
  names can be a deployed name, and R134's member answers the finding for all five. No
  question.
- **N45b (3-F13): whether old pins are saved at the switch.** Read in 31's code: its bulk
  publish saved every pin before the first publish (`pins-before-publish.json`,
  `BulkPublishScript.cs`), and `Operator/RestorePin` set one back, for account packages
  only. Neither is copied to 32 (A9; the scaffold's D1). Read in
  `WorkflowPackagePinResolver.cs`: an account's pin is the account setting
  `consult.workflowPackage`; with none, the app setting `WorkflowPackages__Default`; with
  none, `general@latest`. A pin may name `latest`. So three kinds of account follow a
  public package: one pinned to an exact version, which the switch must move; one pinned to
  `latest`; and one with no pin. The last two move with the package's latest pointer and
  have no pin to save. The finding stands: nothing in the 32 design records the pins the
  switch moves. Not checked: how many accounts are of each kind (the count asked for R60).
- **N45c (5-F18): a file whose job is refused at its start.** Read in
  `V31JobStarter.cs`: every start check runs first, and the inputs are written only after
  none refuses (lines 190 to 225), "before anything is held". 31 has no file values, so no
  bytes exist to keep. At 32 a file's bytes must arrive before the checks can read its
  media type and size, and the design says only that bytes are dropped seven days after
  completion (part 08 § 7.5). The finding stands: a refused job's file has no stated end.

### Three rulings from those checks (2026-12-23), each as recommended

- **R160. A service that keeps patient text for up to 24 hours is acceptable under R105,
  on three conditions the engine meets itself.** It sets `loggingOptOut` on every detector
  request, written out and never left to a default. It calls the delete operation on
  Document Intelligence and on Content Understanding as soon as it has read each result. A
  failed delete is logged with no patient text, and the service's own 24-hour expiry is the
  fallback. Speech keeps nothing. The four points listed under N21a above were checked on
  2026-12-24 (the section after these three rulings).
- **R161. The switch records the pins it moves.** Before it moves the first pin it writes a
  record of every account pinned to an exact version of a public package: account id,
  package, old version, new version. Going back for those is setting each pin from the
  record, by a script slice 6's plan writes; there is still no restore door (A9). For an
  account on `latest` or with no pin, going back is setting `WorkflowPackages__Default` to
  the exact 31 version.
- **R162. A file whose job is refused at its start is deleted in the request that refuses
  the job.** A daily sweep deletes any file bytes more than 24 hours old that belong to no
  started job, for the case where that delete fails.


### R160's four unchecked points, checked 2026-12-24

Facts, not rulings. Read in the engine's code and in Microsoft's pages, with one fictional
analysis on the Content Understanding resource the trials use (`prebuilt-layout`, API
2025-11-01), whose result was then deleted.

| Point | Found | How |
|---|---|---|
| Is `loggingOptOut` already the default for the health feature? | Not settled, and it does not matter under R160. The Language service's privacy page says "The LoggingOptOut parameter is true by default for the PII and health feature endpoints"; the REST reference read for N15 says otherwise. The default cannot be seen from outside. A request that writes `"loggingOptOut": true` on the health task was accepted (the call made for N16) | read; one earlier fictional call |
| Does the engine delete a result today? | No. `AzureDocumentIntelligenceOcr.cs` calls `AnalyzeDocumentAsync` and nothing else. The pinned SDK, `Azure.AI.DocumentIntelligence` 1.0.0, has `DeleteAnalyzeResultAsync`, so the call needs no new package. The engine has no client for the Language service or for Content Understanding at all; both are new at 32 | read in the code and in the SDK's member list |
| Does the converter's analyzer call an Azure OpenAI model? | No, as it is configured. `GET analyzers/prebuilt-layout` answers `"models": {}` with figure description and figure analysis off, the analysis reported only `documentPagesStandard: 1` as its usage, and it ran on a resource with no model deployment mapped. Microsoft's Java client page says the same: `prebuilt-read` and `prebuilt-layout` "do not use LLMs or embedding models". Turning on figure description would change this | measured (two reads and one fictional analysis); read |
| What does Content Understanding do with the input file? | The page now says one thing: "Input documents, intermediate representations, and final results are written to secure Microsoft-managed storage and retained for up to 24 hours", and `Delete Result` deletes "data associated with a request" sooner. The sentence that the input is kept only while processing is from an older copy of the page, which the search index still returns. `Delete Result` answered 204, and a read of the same result then answered 404 | read; measured once |

**Also read on that page:** Content Understanding stores data at rest in the resource's
region, and for `prebuilt-read` and `prebuilt-layout` the place of processing is chosen for
each request by `processingLocation` (a geography, a data zone, or global). What it is when
the request leaves it out was not read. A line for slice 1's plan: the engine writes it out.

**What this leaves of R160:** its three conditions stand and all three are new code. Not
measured: that a delete removes the input file as well as the result (only the result can
be read back); `Delete Analyze Result` on Document Intelligence, which was not called; the
default of `processingLocation`.

### The rest of E86, the heading node of step 29a (ruled 2026-12-23), as recommended

- **R163. The heading node's id, `if`, report and plan.** Its id is the loop's id with
  `_text`, with a hand edit if that id is taken. It carries the loop's own `if`, copied; a
  loop inside another loop gets its node beside it, inside the same body. The step writes
  one notice for each node added, naming it and the number of reads moved to it. It is
  built in the renames plan, since it must run before `itemLabel` is removed, and the
  rewriter writes the node's derived members itself. Measured on the scratch copy of the
  fixtures, by a text match: 40 loops in 24 packages, every one with its `.content` read,
  none with an `if`, two inside another loop. This closes E86, which R99 ruled in part.
  (Counted again 2026-12-25: 41 loops in 25 packages; the text match missed the `test`
  fixture. The rest holds for all 41.)

### A third kind of keyword (ruled 2026-12-23), as recommended

- **R164. `kind` in `keywords.json` gains a third value, `mark`.** A mark changes nothing
  about which values fit, in either direction, and publish checks only that its value is
  one the entry allows. `x-patientData` is the one entry of this kind, on `number` and on
  `date`, with `values` of `false` only and no `descriptions`. R151 is amended in this.
  Read: P44 says the keyword "is only a mark, not a new type", fitting both ways, which is
  neither `distinguishing` nor `restricting`. Found by the read-through of part 01.

### Six points the read-through found unlisted (ruled 2026-12-23), each as recommended

- **R165. `runFacts` writes the locale as a string member,** `"locale": "en-CA"`, present
  only when the package reads `run.locale`, by 31's rule for every other fact (31 part 08
  § 8.1, read).
- **R166. The log is read and downloaded by the job's owning account only,** under the
  record's rule: another account's request answers 404. The log is part of the downloaded
  record.
- **R167. A list of objects has class `open` when any member of its element is open,** and
  `exact` only when every member is exact. So a list of quotes is `open`. Not read for it:
  `producers.md`, round 7, where the classes were first defined.
- **R168. No placeholder is written for a struct that a later plan fills.** Each plan's
  reader requires exactly the members built so far, and the later plan's rewriter step adds
  its member when the fixtures are raised. So after the renames plan `entry` holds
  `required` alone and `prompt` holds `parts` and `ordered`.
- **R169. Step 40 is built in slice 3,** with the per-leaf record that reads it, and reports
  one line with the count of nodes changed.
- **R170. The bulk publish door is `POST Operator/RepublishPackages`,** with `write` as on
  31's `RestorePin`: absent or `false` answers a preview and changes nothing. The shape of
  its answer and of each entry is left to slice 6's plan.

### 31's republish path, read 2026-12-23

A fact, not a ruling. R59 said 31's code for its republish path was not read. Read now:
31's design names the path in one bullet (31 part 10 § 1.7, "Library break points"): the
affected versions are republished, their pins moved and their owners told. 31's code holds
only what comes before it: `scripts/rerender-workflow-packages-v31.cs`, which re-renders
the published corpus offline under a build's library and lists each difference, and
`V31/EngineBreakPoints.cs`, whose list is empty ("None yet"). A search of `src` and
`scripts` for code that republishes found none. So no break point has been added, the path
was never needed, and the door of R59 and R170 is new code at 32; the re-render script is
the part that exists. **Checked the same day:** the scaffold plan does not copy it. Of 31's four scripts
(`bulk-publish-v31.cs`, `check-workflow-package-v31.cs`, `rerender-workflow-packages-v31.cs`,
`restore-pins-v31.cs`), `plan-01-scaffold.md` makes a 32 form of one,
`check-workflow-package-v32.cs` (Task 10). The bulk publish and the pin restore are left
out by A9. The re-render script is named nowhere in the plan, so no plan yet makes the
check that must run before a library upgrade can add a break point at 32.

- **R171. The scaffold plan makes the 32 form of the re-render script** (ruled 2026-12-23,
  as recommended): `rerender-workflow-packages-v32.cs`, copied from 31's by the plan's
  renaming rule, beside the check script in Task 10. It is added when the plan is revised
  before use. So the check exists from the first day a 32 package can be published on dev,
  and a library upgrade during the slices can be checked for 32.
- **R172. The scaffold's renaming rule gains two rules** (ruled 2026-12-23, as recommended).
  The whole token `v31` becomes `v32` in every copied file; it leaves `v31Branch` alone,
  and the names of the two scripts that are not copied are changed back by hand. A bare
  `V31` becomes `V32` wherever it is a whole word; the keep list stands. A number written
  as `31` is still changed only by hand. Measured in what the scaffold copies: 141 lines
  hold `v31` as a whole token (117 of them in 26 test files), nearly all a contract folder,
  a script's file name or an activity's name, and 66 lines hold a bare `V31` outside a
  namespace line. The rule as first written reached none, so copied tests would have read
  31's files and passed. Not checked: each line one by one; they were sorted by shape.
  Tasks 5, 7 and 10 of `plan-01-scaffold.md` are rewritten for it.

## The record's names, ruled 2026-12-24 (R173 to R181)

The first of three rounds on the register's plan items (`register-sort.md`): K5 and K21 to
K28, which the names round had left to slice 5's plan (`names.md`, H1). All nine were ruled
as recommended. The names are the agent's judgement unless a basis is given.

**Read first, in 31:**

| Fact | Where |
|---|---|
| A row is flat: `label`, and the flags `modelDerived`, `runDependent`, `profileCarrying` | 31 part 08 § 4; `V31/Run/RecordRows.cs` |
| A `for` row writes `parallel` (boolean), `maxParallel`, `itemLabel`, `count`, `stopped`, `reason` | 31 part 08 § 4.4 |
| A node in an untaken branch gets no row: only the chosen branch's nodes are opened | `V31/Run/PlanRunner.Flow.cs` |
| Three rows are `Skipped` with no `if` of their own false: an `if` whose chosen branch is empty, a `case` arm that does nothing, a `while` whose check is false before pass 1 | the same file |
| The site `self` is used both for a node's own `if` and for an `if` flow node's choice | 31 part 08 § 5.2 |
| An agent row has `agent: { name, version, binding: { format, producer, via } }` | 31 part 08 § 4.1 |
| The header's `limits` names `capacityWaitMinutes` and `serviceAttempts` | 31 part 08 § 3 |
| Check rows and decisions have `reads: [{ path, hash }]`; call rows have `arguments: [{ param, hash }]`; a node row has neither | 31 part 08 §§ 5 to 7 |
| The cap of 120 characters is in `WorkflowItemNames`; `bounds.json` has no bound on a title's length; `itemNameHash` is written only for a name drawn from data | `V31/Run/PlanRunner.Loops.cs`; `v31/bounds.json` |
| The code's origin kinds are `document`, `previous-run`, `rerun`, `form-response`, `transcript`, `image`, `ambient-note`, `typed`; `transcript` and `ambient-note` are the submitter's claim, `image` is observed | `Models/ConsultGenerationRequest.cs` |
| The OCR gate is per account, on by default at 80%, applied at job start; extraction limits are constants (10 MB, 100 pages, 256 KiB of characters, 100 MB expanded, 512 archive entries) and one setting for OCR pages | `Auth/OcrConfidenceSettings.cs`; `Documents/DocumentExtraction.cs` |
| A deliverable site has `loop`, the nearest template loop only | 31 part 08 § 10 |

**Not checked:** that a flow node skipped by its own `if` opens no body rows (only the line
that settles it was read); whether 31's `resolve.json` holds format hashes for flow nodes;
what 31 writes as `origin` for the code's
`rerun` kind, which 31's design does not list.

- **R173. Names on every row (K21).** `label` becomes `title` on node, check and deliverable
  rows. The flags become `dependsOn` wherever the record has them, with only the keys that
  place had: `{ model, run, profile }` on a row, `{ model, run }` on a decision, `{ run }` on
  a renderer sub-row. Deliverable and delivery rows keep 31's other member names; the
  spelling of their values stays with K43.
- **R174. Loop rows, item names and the chain of `for`s (K22).** (Changed on one point by
  R213: a flow node's row carries the two hashes.) A `for` row writes
  `parallel` as the one integer; `maxParallel` and `itemLabel` are gone; `count`, `stopped`
  and `reason` stay. A flow node's row writes `format` as its header wrote it, and its
  `formatHash` and `typeHash` stay `null` as at 31. `itemName` always holds the name;
  `itemNameHash` is removed; `positionName` stays; the cap of 120 characters stays, since
  nothing else bounds a title. A site's `loop` becomes `loops`: a list of the same strings,
  outermost first, `[]` for none.
- **R175. `skipReason` and `notNeededBy` (K23).** `notNeededBy` is a list of the readers'
  rooted keys, in key order, never empty with `not_needed`, and `null` otherwise. On a row
  that was not skipped both members are `null`. `skipReason` gains a third value,
  `nothing_to_run`, for the three 31 cases in the table above; a node in an untaken branch
  has no row, as at 31, and needs no value. The derived half of a gate is a decision with
  the site `needed`, written only when the node has a derived half and its own `if` held.
  An `if` flow node's choice has the site `condition`; `self` means only a node's own `if`.
- **R176. `binding` leaves the row (K24).** `agent`, `detector` and `service` are each
  `{ name, version }`, and `null` on rows of other kinds. The row's `format` and `producer`
  say what `binding` said. This settles the two passages of `producers.md` that disagreed
  (lines 429 to 431, and 724 to 726).
- **R177. The model, the service, evidence and retries (K25).** Agent and detect rows carry
  `model: { name, version, identity, reported }`: `identity` is an enum whose only value now
  is `declared`, and `reported` is what the service's reply named, or `null`. The edition
  sits inside `service`: `{ name, version, edition }`. Evidence takes round 2's names as
  written (`evidence`, `normalisation`, `quotes`, `source`, `quoteHash`, `found`, `offset`,
  `length`, `matches`), except that `nearest` becomes `nearestHash`, since R100 moved the
  passage off the row. The two retry numbers in force sit in a row-level
  `limits: { capacityWaitMinutes, serviceAttempts }`, the header's own names. An `onEmpty`
  outcome is `empty: { action, attempts }`, shaped as `invalid` is, and `null` when the
  value was not empty. An `onFailure` of `fail` gets no new member: `retries: []` beside a
  filled `failure` shows it.
- **R178. A `detect` or `retrieve` node's arguments (K26)** are recorded as
  `arguments: [{ param, hash }]`, the shape a call row has. Round 4 said a query is
  "recorded as the node's reads"; its rule is kept (the hash for life, the text for seven
  days, nothing in telemetry) and the word changes, because what is sent is the argument.
- **R179. Per-leaf entries (K27).** The member is `leaves`, nested as the format nests. An
  entry is `{ value }` for a kept leaf or `{ hash }` otherwise, never both. An input's
  header entry, and each element of a list input, carries the same `leaves` member.
- **R180. Origins and defaults (K28).** A file read as `.value` with no extraction has the
  origin `file`. An email's body has the origin `email_body`. A transcript file has the
  origin `document`, and a 32 job never writes `transcript`; the input's format and the
  extraction row's parser say it is a transcript. The flag is `equalsDefault`: `true` or
  `false` where R109 allows it, `null` elsewhere. "The door applied it" is an origin,
  `default`.
- **R181. The extraction row (K5).** Its key is `extraction.<input id>`, with `:<n>` for an
  element of a list input. The rows sit in their own section, `extractions`, first in run
  order. Its members: `key`, `producer`, `method` (`engine` or `service`), `converter`,
  `parser`, `service`, `bestEffort`, `pages` (each `{ read, meanConfidence, minConfidence }`),
  `dropped: { headers, footers, pageNumbers, pageBreaks }`, `figures`, `formulas`,
  `textLayerDiffers`, `gateMinPercent`, `reproducible`. `kind` and `extractor` leave a 32
  input entry; `converter`, `parser`, `ocr`, `pageCount` and the text's hash move to the
  extraction row; the file's hash stays on the input. `gateMinPercent` is the account's
  minimum in force, `null` when the gate is off or the engine's own code read the file; a
  file under the minimum still refuses the job at its start, as at 31. Every limit that can
  refuse a file is in the header's `limits`, the extraction constants included; their member
  names are left to the slice's plan with the numbers.

  ```json
  { "key": "extraction.consult_draft", "producer": "extracted", "method": "service",
    "converter": { "name": "…", "version": "…" }, "parser": null,
    "service": { "name": "…", "version": "2024-11-30" }, "bestEffort": true,
    "pages": [ { "read": "ocr", "meanConfidence": 0.97, "minConfidence": 0.81 } ],
    "dropped": { "headers": 2, "footers": 0, "pageNumbers": 2, "pageBreaks": 1 },
    "figures": 0, "formulas": 1, "textLayerDiffers": 3,
    "gateMinPercent": 80, "reproducible": true }
  ```

**Corrected 2026-12-24:** the note first listed as not checked "whether the 32 record holds a
file's media type". It does. A 32 file's value is the closed object
`{ media_type, size, sha256 }` (part 02 § 2.3; `open-decisions-proposals.md`, E12), and
`media_type` is an enum, so it is a kept leaf and sits in the input's `leaves` (R179). That
says an input was an image, as `kind` did.

**What these rulings do not settle:** the values of `pages[].read`; the member names of the
new limits; where the text's hash is named on the extraction row; the origin of a rerun's
inputs; the record's hyphenated values (K43).

## The single decisions, ruled 2026-12-24 (R182 to R196)

The second of three rounds on the register's plan items: K1, K3, K6, K8, K11, K14, K30 to
K32, K33a, K34, K37, K42, K43 and K55. All fifteen were ruled as recommended.

**Read first.** Three subagents read 31's code and design; the last row is the agent's own
reading of the design.

| Fact | Where |
|---|---|
| An agent's catalogue entry holds only `strictRejects`. Nothing declares what input an agent accepts, and no file's bytes reach a model: one text message is sent | `agents/v31/agents.json`; `Agents/AgentSectionGenerator.cs` |
| No seed, temperature or other decoding setting is set, in a definition or in the call. The reply's model name is never read | the agent definitions; `Agents/AgentSectionGenerator.cs`; `Agents/AgentAttempt.cs` |
| 31 has no formatter. Publish changes only line endings and writes nothing back; only the 30-to-31 migration writes derived members | `V31/SourceIntake.cs`; `V31/Migration/Migrate.Derived.cs` |
| File limits today: 10 MB a file, 20 MB a request, 256 files an input, 100 pages, 256 KiB of text. No image dimension limit, and no count of files for a job | `Documents/DocumentExtraction.cs`; `Jobs/ConsultGenerationTransport.cs` |
| A test's stub key is the row key. A test gives a document input only as its text. 13 of the 25 fixtures hold one test each, all the migration's snapshot | 31 part 07 § 8; `v31/schemas/test.schema.json` |
| An id is `[a-z][a-z0-9_]*`, 64 characters at most. No id or prefix is reserved for the engine | `V31/SourceIds.cs`; `v31/bounds.json` |
| A `while` at its bound completes: `stopped` is `bound`, the row has the reason sentence (S04-005), and the job goes on with the last pass | `V31/Run/PlanRunner.Flow.cs`; 31 part 04 § 3.2 |
| No plain-text form of a deliverable exists; `PlainConversion.ToPlain` serves only the `plain` operation. Copy copies the composed text, which is the Markdown. No delivered bytes are hashed | `V31/PlainConversion.cs`; `Pages/Consults.razor`; `V31/Run/Delivery.cs` |
| The PDF has no header, footer or page numbers. The job id is in the attachment's name (8 characters) and in the email's link | `Email/ConsultDocumentPdf.cs`; `V31/DeliveryChannels.cs` |
| When one deliverable is released and another blocked, the message does not mention the blocked one. When nothing is released, one link-only message says so. When a job fails, a 31 sender is told nothing; 5 to 30 send "Your consult run did not complete" | `V31/DeliveryChannels.cs`; `V31/ConsultGenerationOrchestratorV31.cs`; `Email/SendEmailIntakeReplyActivity.cs` |
| A folder with `email` and `pdf` sends two messages with one subject to one address. Migrated packages list `pdf` only | `V31/Run/Delivery.cs`; 31's area 10 plan, R8 |
| A row's `status` is `Completed`, `Skipped`, `Failed`, `NotRun`, `Cancelled`; a read's `.state` is already `completed`, `not_run` and so on | `V31/Run/RecordRows.cs`; `V31/Run/RunScope.cs` |
| A placement's ids carry the macro's id: `macro.<id>.2.content`, `<row key>/macro:<id>:<n>` | part 06 § 8.3 |

**Not checked:** whether the model service accepts a seed on an agent definition; the
publish report's present shape for a note; what reads the operator alert kinds; which
origin kinds reach a 31 record. Found and not acted on: the Help page says Copy puts the
text on the clipboard "as plain text", and for a Markdown deliverable the characters are
the Markdown.

- **R182. Slice 1 builds the narrowing mechanism (K1),** and slice 2 adds its own keywords
  to it.
- **R183. Media types and the limits (K3).** An agent entry gains `mediaTypes`, a list,
  always written, `[]` for text only; the five starting agents write `[]`. The file limits
  start at today's numbers: 10 MB a file, 20 MB a job, 256 files an input, 100 pages. The
  image dimension limit has no number today and waits for the document service's own limit.
  The Create page's widgets stay with Milestone 41.
- **R184. A file input in a test (K6)** is always the object `{ value, content }`: `value`
  is the made-up `{ media_type, size, sha256 }`, and `content` is the pinned text. `content`
  is required exactly when the input has `source.extract`, and refused otherwise.
- **R185. The formatter (K8).** The script is `format-workflow-package.cs <package-dir>
  [--write]`; without `--write` it lists what would change. The stored form covers white
  space, member order and the derived members, with the four rewrites; other spellings of a
  rule are left as written. Slice 2 ships it without the rule rewrites, and slice 3 adds
  them with the operations they rewrite.
- **R186. The seed and the publish note (K11).** No definition sets a seed in Milestone 40;
  its value and who sets it go to Milestone 43, with the choice of open-weight models. The
  note is one entry for each node, `{ node, note: "not_repeatable", reasons }`, with
  `reasons` drawn from `no_seed`, `no_decoding_settings` and `closed_weight`.
- **R187. A generated classifier's id (K14).** Its rooted key is the placing node's key, a
  dot, and the macro's id: `node.draft_plan.follow_up_advice`. An agent node has no
  children, so nothing collides. Its row key and stub key follow as for any node
  (`node.sections.draft.follow_up_advice:2`), and the macro row's `classifier` holds that
  row key.
- **R188. The hashed stages and Copy (K30).** The plain-text form is not hashed in Milestone
  40, since nothing sends or copies one; this takes one stage out of ruling 4 of
  `review-delivery.md`, for the reason that round gave for the unencrypted PDF. Copy copies
  the composed text, as at 31, so what is copied hashes to `composedHash`. The hashes sit on
  the delivery row as `bodyHash` and `attachments: [{ name, hash }]`, and under the same
  names in a release's `delivery` entry in `events`.
- **R189. The job id in the PDF (K31)** is a footer on every page, bottom left, in small
  type: `Consultologist job <the full job id>`. Nothing else is added to the page.
- **R190. What an email sender is told (K32).** A message that goes out while a deliverable
  is blocked or held names it and points to History. After a release the deliverable is
  sent as any released one is, with the ordinary message. When a 32 job fails, the sender
  gets the message 5 to 30 already send. The wording of all three is slice 6's.
- **R191. Publish refuses a folder that lists both `email` and `pdf` (K33a).** The `pdf`
  message already carries the link that `email` sends.
- **R192. Each macro's placements count from 1 (K34).**
- **R193. An author's `sentence` (K37)** places a snippet as any template body does,
  `{{ snippet.<id>.content }}`. The string holds no line break, and publish refuses one;
  more lines come from a placed snippet.
- **R194. A `while` at `stop.max` (K42) does what it does at 31:** it completes, `.stopped`
  reads `bound`, the row carries the reason sentence, and the job goes on with the last
  pass.
- **R195. The spellings (K43).**

  | 31 | 32 |
  |---|---|
  | `not-found`, `too-long`, `cut-off` | `not_found`, `too_long`, `cut_off` |
  | `macro-folder.<id>` | `macro_folder.<id>` |
  | `not sent`, `sent link-only` | `not_sent`, `sent_link_only` |
  | `failed: timeout`, one string | `outcome: "failed"` and `error: "timeout"` |
  | `Completed`, `Skipped`, `Failed`, `NotRun`, `Cancelled` | `completed`, `skipped`, `failed`, `not_run`, `cancelled` |
  | `macro-markers`, `run-spots`, `check-loops` | `macro_markers`, `run_spots`, `check_loops` |
  | `operator-migration` | `operator_migration` |

  Sentences stay sentences (`reason`, `effect`, `stateReason`). The operator alert kinds
  stay as they are, since they are in neither the record nor a package.
- **R196. Stubs for `detect` and `retrieve` (K55).** A test stubs them as it stubs an agent
  node, under the row key in `outputs`, with the value the node would return. One with no
  stub fails the test with S07-008's sentence, and a test never calls a service.

## Line endings and the migration's checks, ruled 2026-12-24 (R197 to R200)

The third of three rounds on the register's plan items: K48, K49, K50 and K53. All four
were ruled as recommended. With them, all 28 plan items that could be put to the owner are
ruled.

**Read first** (by the agent, in 31's code and design and in the 25 fixtures with their hand
edits):

| Fact | Where |
|---|---|
| 31 joins the lines of a part's `text`, a macro's `instruction` and a template body with `\n` | `V31/Templates/SourceTemplates.Parts.cs`, `SourceTemplates.Macros.cs`, `PackageTemplates.cs` |
| 31 joins a manifest's `description` with `\n` in `resolve.json`, and a loop's `.content` joins its items with `\n\n`. The notes named neither | `V31/ResolveCompiler.cs`, line 97; `V31/Run/PlanRunner.Loops.cs`, line 616 |
| No fixture rule holds a `\n` in a literal | counted |
| Two fixture bodies write a `\n` in a template literal, `array.join "\n\n---\n\n"`, both in `test/general`. The notes named only a rule's literal | counted |
| `starts_with`, `ends_with` and `in` are ordinal. `matches` turns `.` into `[^\n\r]`; a pattern has no anchors and is checked at publish | 31 part 03 §§ 5.2 and 5.3 |
| Steps 6 to 25 only rename or regroup. Step 10 writes 15 for an uncapped loop, step 28 adds `"title": ""`, step 43 writes the `onFailure` that 31's engine already followed | part 09 §§ 4.2, 4.3 and 4.5 |
| Steps 27, 29, 29a, 29b and 30 change what a run produces: item names, and one added node for each loop whose `.content` is read | part 09 § 4.3; `names.md`, H30 |
| 13 of the 25 fixtures hold one test, the migration's snapshot; 12 hold none; no fixture has a test an author wrote | counted for round two; `migration-round.md`, A20 |

**Not checked:** why 12 fixtures have no snapshot when 22 publish; whether 31 refuses a line
break inside one line of an array member; how many fixture rules take `size` of a text;
what 31's per-job ceiling makes of an uncapped loop; step 26, placed in stage 1 by its
wording and not tried.

- **R197. The renames plan has two stages (K48),** in this order, and both end before the
  line-ending switch. Stage 1 holds the pure renames: steps 6 to 26, 28 and 43. It is proved
  by 31's and 32's results being identical under the name map. Step 10 is in it, since it
  changes speed and no result; the map carries `true` with no maximum as 15. Stage 2 holds
  the steps that change what a run produces: 27, 29, 29a, 29b and 30. It is proved by the
  results being identical except a closed list: `itemName` on the rows of loops whose names
  were drawn from data, every value that read such a name, and the rows of the heading
  nodes that step 29a adds. Any other difference fails the check.
- **R198. A `\n` in a literal (K49).** A literal in a rule holds `\r\n` and no lone `\n` or
  `\r`. The formatter rewrites a lone one, and publish refuses an unformatted file, as P42
  has it for every other stored form. A literal then has no special meaning in any
  operation: `cat`, `in`, `starts_with`, `ends_with` and `has_word` stay ordinal. In a
  `matches` pattern a line break is written as `\r\n`, and publish refuses a lone `\n` or
  `\r` there, escaped or not; the formatter does not rewrite a pattern. The same rule holds
  for a string literal in a template. The migration rewrites each `\n` in a rule's or a
  template's literal to `\r\n`, as a mechanical step in the line-endings plan; a pattern it
  cannot rewrite exactly is a hand edit with a notice.
- **R199. `size`, and the joins (K49 and K50).** `size` of a text counts each line break as
  two at 32. This is accepted, and the migration's report lists every rule that takes `size`
  of a text, with no edit. Every array of lines is joined with `\r\n`: a part's `text`, a
  macro's `instruction`, `question` and `classifier.body`, a template body, and a
  `description`. A loop's `.content` joins its items with `\r\n\r\n`. One line of such an
  array holds no line break, and publish refuses one.
- **R200. The fixtures' tests (K53).** Each fixture that publishes at 32 holds exactly one
  test, its regenerated snapshot, and a fixture that does not publish holds none. No other
  in-package test is written, as A20 ruled. What a snapshot cannot reach (a `while`,
  `detect`, `retrieve`, a generated classifier) is tested in the engine's own suite. Step
  60a, which writes `"locale": "en-CA"` in a test's `run`, is built in the plan that makes
  `run.locale` required.

**What these rulings do not settle:** the number of the new migration step and its
sentence; the name map itself; which plan makes `run.locale` required.

## The migration's reading list, and `item.id` in a folder loop, ruled 2026-12-24 (R201 and R202)

The two questions left of the register that were the owner's: N41, and the case the 16
checks raised under N31. Both were ruled as recommended.

**Read first:**

| Fact | Where |
|---|---|
| A migrated package is proved by two things: it publishes at 32, and an agent reads one run of it on dev. There is no comparison with 31 | `migration-round.md`, A7 and A20 |
| Twelve changes to what a model receives or a document holds have no stated check | `audit.md`, round A, item 3 |
| Seven changes come from the engine at 32 and have no rewriter step | part 09 § 4.12 |
| The agent's entry for a package has no list of what to look for, and "what makes an entry `ask the owner` has no rule at 32" | part 09 § 7; `open-decisions-proposals.md`, E92 |
| In `example-problem-list` the top-level agent node `follow_up` is read in one place: the decision of the `if` flow node `applies`, inside a loop over the snippet folder `sections`. The decision also reads `item.id`. `applies` has no gate of its own, so the count's label "gated for each item" was wrong | the fixture with its hand edits |
| The migration unwraps `applies`; its one child `section_draft` gets the decision as its own `if`. `section_draft` reads no node outside the loop | `gates.md`, ruling 4; the fixture |
| "A read by a condition is a use" | `gates.md`, ruling 5 |
| Publish refuses a per-item condition that reads `item.id` (R15), and expands a gate over a snippet folder loop into one condition for each item (R115) | this file |

**Not checked:** how many packages have a gate check that could block; whether one run on
dev reaches every line of the list, since a run takes one branch.

- **R201. How each change with no migration step is checked (N41).** A7 stands, and no
  comparison with 31 is added. A change that is the same for every package is proved once,
  in the engine's own suite and once on dev on one named fixture, and not again for each
  package: a blocked deliverable can be released; a job is refused when the model version
  differs; an email's body fills only an `email_body` input; every hash changes with the
  line endings. For a release, that one run blocks a deliverable on purpose, releases it
  and reads what is delivered. A change that depends on what the package holds is a line on
  a fixed reading list: numbered markers and the marker sentence; generated classifiers;
  `judgement`'s `evidence` and `null`; derived gates; the concept nodes; transcript
  reading; the converter; item names and the added heading node; an object-format
  deliverable that can now be empty. For each package's run the agent writes, for each
  line, `seen`, `not_in_this_package` or `wrong`. A line marked `wrong` that a hand edit
  cannot put right makes the entry `ask the owner`.
- **R202. The `follow_up` case, and `item.id` in a folder loop.** No new rule is needed for
  `follow_up`: ruling 5 of `gates.md` covers it, before and after the unwrap. It is needed
  whenever the loop has an item, the folder has two, and it runs on every job, as at 31.
  Publish does not look inside a condition for a finer gate. In a loop over a snippet
  folder a per-item condition may read `item.id`: publish writes each item's id into the
  expanded gate as a constant. R15's refusal of `item.id` then holds only for a loop over
  data. `item.content` stays refused in both, since a body can place values.

**What these rulings do not settle:** which fixture the once-on-dev run uses; the name of
the member that holds the list in the report's entry; whether `item.title` and a folder
item's `item.value` fields, which are also known at publish, may be read the same way.

## The provenance contract for 32, ruled 2026-12-24 (R203)

E76, one of the three decisions left of the 95. Ruled as recommended.

**Read first:**

| Fact | Where |
|---|---|
| At 31 a new contract version was released first, with the format spec and the agents catalogue, and stamped as `provenanceRef` on every job | 31 part 08 § 13 |
| The contract is four files: `provenance-versions.json`, `provenance-record.md`, `hash-definitions.md`, `registry-layout.md` | `external/consultologist-provenance` |
| The versions file lists storage versions up to 12 and hash definitions up to 7, 4 and 7, and has a `preview` block that is empty today | `provenance-versions.json` |
| 31's storage 12 section is written in full: every member, its type and its null rule | `provenance-record.md`, § 6 |
| 32's record has one storage version, 13, changing in place on dev and fixed at the production switch | `package-questions.md`, P37; R27 |
| The three hash definitions change with the line endings, and the converter changes `effectiveInputHash` again; their numbers were left to the plans | `quick-rulings.md`, #1465; `input-kinds.md` |
| The scaffold adds one paragraph to the contract and no number | `plan-01-scaffold.md`, D12 |

**Not checked:** what `provenanceRef` holds for a preview job on dev; whether anything
outside the tests reads the hash version lists.

- **R203. The provenance contract for 32 (E76).** There is one contract version for 32. It
  holds:

  | File | What 32 adds |
  |---|---|
  | `provenance-versions.json` | storage 13; one new number in each of the three hash lists |
  | `provenance-record.md` | a storage 13 section: the record as part 08 of the design has it, with the `extractions` section, the regrouped rows, `leaves`, the skip members, the log of events and the rerun outcomes |
  | `hash-definitions.md` | the three new definitions in their `\r\n` form; a leaf's hash; a quote's hash and `nearestHash`; an argument's hash; `bodyHash` and an attachment's hash; a file's two hashes; the hash of a log entry. `itemNameHash` is retired |
  | `registry-layout.md` | `models.json`, `detectors.json`, `services.json` and `keywords.json`; no `bindings.json` |

  Each of the three hash lists gains exactly one number for 32: `effectiveInputHash` 8,
  `workflowOutputHash` 5 and the node hash 8. Like storage 13, each changes in place while
  32 is on dev and is fixed at the production switch. The line endings and the converter
  both land in `effectiveInputHash` 8. While 32 is a preview, 13 and the three numbers sit
  in the file's `preview` block, and they move to the main lists at the production switch.
  The storage 13 section is written in full, as 31's was, with the statement that storage 2
  to 12 read as before. Each slice's plan writes the part of the contract it changes, on
  the contract repository's `m40-build` branch. The contract is released once, before the
  production switch, and the engine stamps that release on every 32 job from then.

**What this ruling does not settle:** the log's own storage version; what `provenanceRef`
holds for a preview job on dev. The scaffold plan's D5 names the hash definitions 7, 7 and
4 for the scaffold; that stands until the line-endings plan, as storage 12 does.

## The points the rulings of 2026-12-24 left open, ruled the same day (R204 to R211)

A fourth round: the small points left open by R173 to R203. All eight were ruled as
recommended. R204 is more than a small point.

**Read first:**

| Fact | Where |
|---|---|
| Content Understanding's `processingLocation` "defaults to global": data "may be processed in any Azure data center globally" | Microsoft's client reference for the service (`AnalyzeOptionalParams`, `ProcessingLocation`) |
| On the Canada Central resource `geography` is accepted and the analysis succeeds; `dataZone` is refused for that region; an unknown value is refused | measured: three fictional calls with `prebuilt-layout`, API 2025-11-01; the one result deleted |
| At 31 a rerun's inputs are recorded with `origin: "document"` and `kind: "rerun"`; the earlier job's id is held in the code's origin. **Wrong for a 31 job, corrected the same day:** that is the 5 to 30 path. A rerun of a 31 job records its inputs as `typed` (and as `previous-run` where the source held an earlier run's text), and writes `rerun` only as the kind of a lineage link | `Jobs/ConsultGenerationState.cs` (`OriginOf`, `DocumentMembers`); `Jobs/ConsultGenerationJobStarter.cs`, line 643; corrected from `Jobs/ConsultGenerationTransport.cs`, lines 663 to 697 and 823 to 831, and `V31/V31JobStarter.cs`, line 232 |
| The header's ten limits are named in one style: `jobMinutes`, `loopItems`, `jobAgentCalls`, `renderSteps` | 31 part 08 § 3 |
| A file's characters come from the PDF's own text layer or from the service; a DOCX has no pages | part 02 § 3.1 |
| In a folder loop an item's `title` and its header's fields are package text, known at publish; its `content` is a body that can place values | part 05 § 3; `names.md`, H30 |
| The steps for rules a 31 package can break are numbered 57 to 59 | part 09 § 4.9 |
| The locale was ruled in the inputs round, which is slice 1; the plans run scaffold, renames, line endings, converter, the rest | `input-kinds.md`, § The locale; `migration-round.md`, A17 |
| Two fixtures have a deliverable with a gate check: `composer-gates` and `example-v12-constructs` | counted in the fixtures with their hand edits |

**Not checked:** whether Document Intelligence's `prebuilt-read` has a setting like
`processingLocation`; what the two fixtures' gate checks test. **About the trials so far:**
every converter trial left `processingLocation` out, so those files may have been processed
outside Canada. They were fictional files only.

- **R204. Where the converter's service processes a file.** The engine writes
  `processingLocation=geography` on every converter request, and a request is never sent
  without it. This is a fourth condition under R160, beside `loggingOptOut` and the two
  deletes. `prebuilt-read` is checked for the same setting before slice 1 builds (checked the
  same day; the note at the end of this section).
- **R205. The extraction row's last names.** A page's `read` is `text_layer` or `ocr`, and a
  DOCX writes `"pages": []`. The text's hash is `textHash`, in the `sha256:…` form the rows
  use.
- **R206. The limits' names in the header:** `fileBytes` (10 MB today), `jobFileBytes`
  (20 MB), `inputFiles` (256), `filePages` (100), `fileCharacters` (256 KiB), `ocrPages` (a
  setting, 100 by default), `archiveBytes` (100 MB), `archiveEntries` (512) and
  `imagePixels` (no number yet). `jobAgentCalls` becomes `jobCalls`, the name R52 left to
  the plan.
- **R207. The origin of a rerun's inputs.** (Withdrawn by R212 the same day; it was ruled on
  a wrong fact.) Where the engine replays the earlier job's held
  inputs, each has the origin `rerun` with that job's id, as `previous_run` holds one. Where
  the clinician gives the inputs again, each has its ordinary origin, and the header's
  `rerunOfJobId` names the job.
- **R208. A folder loop's per-item condition may read `item.title` and the fields of
  `item.value`,** as well as `item.id` (R202). Publish writes each into the expanded gate as
  a constant. `item.content` stays refused.
- **R209. The migration step for literals is step 59a,** mechanical, in the line-endings
  plan. The report's list of rules that take `size` of a text is step 59b, which edits
  nothing. Their sentences are slice 6's.
- **R210. The locale is a plan of its own in slice 1, after the converter.** It makes
  `run.locale` required in a test, and step 60a is built in it.
- **R211. The once-on-dev run, and the reading list's member.** (The fixture is changed by
  R214.) The run that blocks and
  releases a deliverable uses `composer-gates`. The reading list sits in the report's entry
  as `changes`, an object from each line's id to `seen`, `not_in_this_package` or `wrong`.

**Left out of this round, as a plan's own detail:** the log's storage version; what
`provenanceRef` holds for a preview job on dev; the ids of the reading list's lines.

**`prebuilt-read` checked for the same setting, 2026-12-24** (the check R204 asked for). A
fact, not a ruling. Document Intelligence has no such setting. Its analyze operation takes
`pages`, `locale`, `stringIndexType`, `features`, `queryFields`, `outputContentFormat` and
`output`, and nothing that names a place (read in the reference of the SDK the engine pins,
`Azure.AI.DocumentIntelligence` 1.0.0). Its privacy page says: "The incoming data is
processed in the same region where the Document Intelligence resource was created", and
the data and results are stored "in Azure Storage in the same region". So the OCR route
needs no fourth condition: where it processes a file is the region of the resource. Two
things follow. Content Understanding has an analyzer of its own that is also named
`prebuilt-read`, and Microsoft's page names it with `prebuilt-layout` as taking
`processingLocation`; R204 covers it if a plan ever uses it. And the region of the OCR
resource is the whole of the guarantee. Not checked: which region production's OCR
resource is in (`DocumentExtraction__OcrEndpoint`); the agent does not read production
settings. Read only; no call was made.

## What was left unchecked under R173 to R211, checked 2026-12-24

Facts, not rulings. On the owner's word the points each round listed as "not checked" or
"not done" were gone through. Two subagents read 31's code, a third read every insert of
the day back against its ruling, and the agent made two counts and one call. Where a fact
bears on a ruling it is named; no ruling is changed here.

**The read-back of the inserts.** 127 added passages in parts 01 to 10, `index.md`,
`CONVENTIONS.md` and `triage.md` were read against R173 to R211. None was wrong in
substance: no wrong ruling number, member name, value or number. Twelve had a fault of
wording, place or form, and about forty nearby passages still showed the old state with no
mark (three of them contradicted a ruling outright: two tables that still hashed the
plain-text form, and an example folder listing `email` with `pdf`). All are corrected. The
register's marks and the counts were all right.

**Facts that bear on a ruling of the day:**

| Ruling | Fact | Where |
|---|---|---|
| R207 | The fact given to the owner was wrong for a 31 job: a rerun of a 31 job records its inputs as `typed`, and `rerun` is written only on a lineage link. `origin: "document"` with `kind: "rerun"` is the 5 to 30 path. The ruling was made on the wrong fact | `Jobs/ConsultGenerationTransport.cs`, lines 663 to 697 and 823 to 831; `V31/V31JobStarter.cs`, line 232 |
| R174 | 31's `resolve.json` does hold `formatHash` and `typeHash` on every flow node's entry; only the record row writes `null` for them. R174 kept them `null` when this was not known | `V31/ResolveCompiler.Entries.cs`, line 224; `V31/Run/PlanRunner.cs`, lines 889 to 896; the goldens under `tests/V31Resolve/Golden/` |
| R175 | Confirmed: a skipped flow node writes its own row and none for its body. At 31 only `call` has a header `if`; `for`, `while` and `case` have none, and a `for` cannot be skipped (a `null` source completes with 0 items) | `V31/SourceShapes.cs`, lines 101 to 138; `V31/Run/PlanRunner.Calls.cs`, lines 28 to 62; `PlanRunner.Flow.cs`; `PlanRunner.Loops.cs` |
| R197 | Writing 15 on an uncapped loop changes how a job is scheduled and no value: uncapped, every item is opened at once (up to 200), and only the ceiling of 16 agent calls in flight holds them; at 15, fifteen items are open at a time, and renders and computed nodes run for fifteen items at a time. `FormatBounds.parallel` is applied at publish only | `V31/Run/PlanRunner.Loops.cs`, line 428; `PlanRunner.cs`, lines 523 to 562; `V31/Run/RunLimits.cs`; `V31/EngineLimitSettings.cs` |
| R197 | Step 26 acts on no fixture: none declares a labelled choice or reads a choice's title. At 31 `input.<id>.title` gives the chosen arm's title, but `node.<id>.title` is typed at publish and has no code at the run, so it reads `null` | `V31/Run/RunInputsBuilder.cs`, lines 70 to 75 and 225 to 230; `V31/FormatReads.cs`, lines 87 to 115; `V31/Run/PlanRunner.cs`, lines 628 to 633 |
| R199 | 31 has no check for a line break inside one line of an array member, so that refusal is new at 32. One of the four fixture uses of `size` takes a text: `composer-sources`, `topic_tally`, which sizes a loop's `.content`; the other three size a list | `V31/SourceMembers.cs`, lines 60 to 73 and 130; counted in the fixtures with their hand edits |
| R200 | The 12 fixtures with no snapshot are the 12 the 30-to-31 migration left with hand edits: it writes a snapshot only for a package with none. Nine publish once their hand edits are laid over, and a test computes their snapshot and discards it; three do not publish (`example-macros`, `example-macros-warnings`, `example-nested-note`). So at 32 nine more snapshots are stored, 22 in all | `WorkflowPackageMigration30To31.cs`, lines 396 to 403; `tests/V31Migration/HandEditsTests.cs`; the fixtures' `README.md` |
| R211 | `composer-gates` does not publish as migrated; it needs its hand edits. Its two gate checks are `terms_subset` over the replies of concept nodes, so no input alone makes one fail: on dev a block depends on what a model returns, and at 32 the concept nodes are replaced. The 30 scenarios force a block by stubbed replies | the fixture; `tests/Fixtures/ByteEquivalence/scenarios/composer-gates/` |
| R186 | The publish report has no member for a note. It has `warnings`, each `{ sentence, at }` and nothing else, with no kind or id on the wire. So R186's entry `{ node, note, reasons }` is a new member of the report | `v31/schemas/publish-report.schema.json`; `V31/Publish/PublishReport.cs`, lines 40 to 64 |
| R186 | An agent definition has no place for a seed today and no schema; the deploy step sends the whole `definition` as it is; attestation ignores a member it does not know, so a seed added there would not be attested until the comparison names it | the agents repository; `Agents/AgentAttestationService.cs`, lines 436 to 541 |
| R195 | The operator alert kinds go to a log property, the mail's subject and body, and an activity's input. Nothing parses them but one switch that picks a sentence; tests pin them; no script or saved query in the repository matches them. Two of them are literals the format library writes | `V31/OperatorAlerts.cs`; `V31/Run/PlanRunner.Agents.cs`, lines 318 and 332 |
| R180 | Kinds that reach a 31 record's `kind`: `document`, `transcript`, `ambient-note` and `image`. `typed` and `previous-run` appear as `origin` only. `rerun` and `form-response` never reach a 31 record. An email's body is recorded `typed` | `Jobs/ConsultGenerationState.cs`, lines 2711 to 2790; `Jobs/ConsultGenerationJobStarter.cs`; `Email/EmailIntakeProcessor.cs`, lines 319 to 341 |
| R203 | `provenanceRef` is `provenance@` and the `version` member of the pinned contract's `provenance-versions.json`, read at build. Nothing reads the commit. So a preview job on a branch whose file still says `v2026.12.1` is stamped exactly as a released 31 job is. History turns the value into a link to that release. No production code reads the storage or hash lists or the `preview` block; tests and the contract's own check script do | `Workflow/EngineAttestation.cs`, lines 162 to 188; `Consultologist.Api.csproj`, line 86; `Pages/History.razor`, lines 1685 to 1708; `tests/ProvenanceVersionSetTests.cs`; `tests/V31ContractsTests.cs` |
| R160 | `Delete Analyze Result` on Document Intelligence answered 204 on one fictional `prebuilt-read` result, and the result then read 404. The read of Content Understanding's defaults answers 400 because none are set, which agrees with `prebuilt-layout` calling no model | measured: one fictional analysis, its result deleted |
| R188 | The Help page says "**Copy note** puts the finished text on your clipboard as plain text"; for a Markdown deliverable the characters are the Markdown. No test pins the words "as plain text" | `src/Consultologist.Web/Pages/Help.razor`, lines 47 and 48; `tests/Consultologist.Web.Tests/HelpPageTests.cs`, lines 150 to 154 |

**The two fixtures' gate checks** (asked under R211): four checks, all `terms_subset`. In
`composer-gates`, `note_coverage` gates `note` and `copy_coverage` gates `record_copy`; in
`example-v12-constructs`, `note_coverage` gates `consult` and `letter_coverage` gates
`ack_letter`. Each fails when a codable concept of the draft's terms is missing from the
other list.

**What could not be checked or done by the agent:** that a delete on either service
removes the input file as well as the result, which cannot be read back; the region of
production's OCR resource, and how many production packages have a gate check, which need
the production store or its settings; and the Help page's sentence, which is a file
outside this folder and is code.

## Five points from the day's checks, ruled 2026-12-24 (R212 to R217)

The checks of the last section bore on five rulings. All six questions were ruled as
recommended. The facts are in that section's table.

**Not checked:** whether the contract repository's own check script accepts a `version`
that is not yet released; what History shows for a link to a release that does not exist.

- **R212. R207 is withdrawn: 32 records a rerun's inputs as 31 does.** A rerun's replayed
  inputs are recorded `typed`, or `previous_run` where the source held one, and the
  header's `rerunOfJobId` (R159) names the earlier job. No origin `rerun` exists. R207 was
  ruled on a fact that was wrong for a 31 job.
- **R213. A flow node's row carries `formatHash` and `typeHash`,** copied from its entry in
  `resolve.json`, as every other row's are. This changes R174 on that one point; the row
  still writes `format` as its header wrote it. 31's `resolve.json` already holds both
  values for every flow node, and 31's row drops them.
- **R214. The once-on-dev run uses the fictional package of R146,** not `composer-gates`.
  That package gets one deliverable gated by a check that an input decides, so a fictional
  input blocks it on purpose. `composer-gates` stays a fixture like any other; its lines on
  the reading list are the derived gates and the concept nodes. This changes R211's first
  half. The `changes` member stands.
- **R215. The publish report gains one member, `notes`,** a list that is always written and
  `[]` for none. An entry is R186's: `{ node, note: "not_repeatable", reasons }`. `warnings`
  and `refusals` keep their shape.
- **R216. A preview job is stamped with 32's own contract version.** On the contract
  repository's `m40-build` branch the file's `version` is the version 32 will be released
  as, written from the first change, so a preview job is never stamped with 31's. Until
  the release exists History's link from a dev job leads nowhere; that is accepted, since
  dev records are deleted (P37). The contract's own script is checked before the scaffold
  is revised, and the point comes back if it refuses an unreleased version.
- **R217. The log, and the reading list's ids.** The log has no storage version of its own:
  it is part of storage 13 and is described in the same section of the contract (R203).
  The reading list's ids are nine, one for each line of R201: `numbered_markers`,
  `generated_classifiers`, `judgement_evidence`, `derived_gates`, `concept_nodes`,
  `transcript_reading`, `converter`, `item_names` and `empty_object_deliverable`.
  **Added 2026-12-27 (R850):** a tenth line, text written twice (`text_written_twice` in
  plan 39; the id's name is the agent's).

## The SNOMED server's key: the browser page and the documentation, ruled 2026-12-24 (R218 and R219)

The owner's other agent received R154 and raised two points before building it. Its report
was checked from outside with four read-only requests, and both points were ruled as
recommended. R154 waits behind R133, which waits on R132's purges; nothing is changed on
the server yet.

| Fact | How |
|---|---|
| `https://snomed.consultologist.ai/` serves a page titled "SNOMED International Browser", static files that call `/snowstorm/` from each visitor's own browser. It answers 200 with no credentials | measured 2026-12-24; the other agent's report for how the page calls the server |
| `/snowstorm/snomed-ct/version`, `/swagger-ui/index.html` and `/v3/api-docs` each answer 200 with no credentials; the last is the server's route list, 171 KB | measured 2026-12-24 |
| A secret header cannot be given to a visitor's browser without publishing the key, so the key check would stop the page working | the other agent's report |
| The product does not use the page: the MCP app, and at 32 the engine, call the API | part 04 § 5 |
| Clause 2.2.4 of the SNOMED CT Affiliate Licence allows a system open to the public only if its users "are not able to extract any substantial portion of SNOMED CT" | read 2026-12-23 for R154; the agent's reading, not legal advice |

**Not checked:** whether anyone opens the browser page; the other agent's count of
addresses in the access log would show it.

- **R218. The public browser page is removed when the key check goes on.** Its static files
  are taken off the site; the page is not left failing. Before that the other agent counts
  the addresses that requested `/` over 14 days and reports the count, and if the page is in
  real use the question comes back to the owner before anything is removed.
- **R219. Every path on that host that is passed to Snowstorm needs the key,** with no path
  left open. Swagger UI and `/v3/api-docs` are covered. After the check is on, a request
  without the key to `/`, `/snowstorm/snomed-ct/version`, `/swagger-ui/index.html` and
  `/v3/api-docs` answers 401 or 404 each, and the agent checks those four from outside.

The rest of the other agent's plan stands as it wrote it: the app's release, one consult
on dev, the check turned on, a second consult on dev; the value for nginx in a root-only
file outside the web root; the MCP app reading it from a setting that refers to the key
vault; then the count over 14 days.

### The other agent's report on R218, R219 and R132, and R133 started (2026-12-24)

The other agent recorded R218 and R219 and reported. R154 stays queued after R133, and
nothing on the SNOMED server is changed. None of its counts was checked by the planning
agent, which reads neither the server's log nor Azure's.

- **The browser page is not in real use** (its count of the access log, 10 to 24 December):
  `/` was loaded by 149 addresses that named a browser, and one of them made calls to the
  API through the page, 2 calls on 10 December. That meets R218's test, so the page is
  removed when the key check goes on.
- **Who reads the API:** the MCP app, the owner's machine, an address beginning `57.131`,
  and three outside callers with 9 calls among them. **The `57.131` address is the planning
  agent's machine,** found by asking a public service for this machine's address; its
  requests are read-only by rule, and the 403s of 22 and 23 December and the four checks of
  24 December are its own.
- **R132's data is gone:** 4,123 records to 0 and 22 warnings to 0, with no `term=` left.
  Both purges still read "pending" in Azure.
- **R220. R133 starts now** (the owner, 2026-12-24), with the time-out measurement on the
  SNOMED server first, as R133 asks. R132 counts as done on its two counts. R133 was ruled
  to follow R131's release, which is out; nothing in it names R132, and a status word does
  not hold a change whose data check has passed. The other agent reads the two counts once
  more when Azure shows both purges "completed", and reports only if either is not 0.

### R133's first step, and what it means for 32 (2026-12-24)

- **The other agent's measurement** (20:40 to 20:45 UTC, generic terms it chose): the
  time-out of 23 December did not repeat. Ten cases, each with and without `activeFilter`,
  all answered 200. Cold, the slowest (a term with a "disorders only" expression) took
  14.5 s without the filter and 34.0 s with it; warm, three such cases took 0.35 to 2.2 s
  either way. A search by term alone returned 5 to 8 retired concepts in its top 10 without
  the filter and none with it; a search with an expression returned none either way. Its
  next step is the change as one commit and a pull request on the MCP app's repository;
  merging and the release are each on the owner's word. The pull request is being made
  (the owner, the same day).
- **Reproduced by the planning agent from outside,** with eight read-only requests and the
  same terms: `asthma` 455 matches without the filter and 253 with it, 8 and 0 retired in
  the top 10; `heart attack` 16 and 11, 5 and 0; `fracture femur` 289 and 205, 6 and 0;
  `asthma` with the expression `<< 64572001`, 135 and 135, 0 and 0. Not checked: the cold
  and warm timings.
- **Found on the way: the host's IPv6 address does not answer.** `snomed.consultologist.ai`
  has an IPv4 and an IPv6 address. Over IPv4 a search took about 2 s. Over IPv6 the
  connection timed out, while the same machine reached another host over IPv6 in the same
  minute. The agent's first script waited 91 s on each request, its own limit running out
  on IPv6 before it fell back. A client that prefers IPv6 without a quick fallback waits
  out its own time-out. This may explain the time-out of 23 December; not shown, since the
  agent does not know which address the MCP app or the other agent's test used. A message
  was given to the owner to forward.
- **R221. At 32 the SNOMED service's first request sends `activeFilter: true`,** written in
  its catalogue entry (ruled 2026-12-24, as recommended). The lookup takes the top five
  candidates of a search by term and then matches exactly, and without the filter five to
  eight of the top ten are retired concepts. The rule that a code the server marks inactive
  is kept and marked stays, for the second request, which can still return a concept
  retired between the two.
- **R133 is done, 2026-12-24** (the other agent's report; not checked by the planning agent,
  which reads neither the app nor its telemetry). The change, `activeFilter: true` in the
  search's body, was merged as `ba96b48` (pull request 6 on the MCP app's repository) and
  released as `v2026.12.2`; the app reported that commit and release after its five-minute
  wait. One fictional consult on dev after the change (`f73395c2`, completed in 170 s) was
  compared with one before it (`66aa20b6`, on `v2026.12.1`): concepts looked up by number 12
  and 3, retired among them 4 and 0, searches 61 and 38, and no failed call, warning or
  search term in telemetry on either side. The four retired concepts the agents looked up
  before the change were 172052002, 13111000087109, 309542002 and 271940008. It is one
  consult on each side, so the fall in searches may be chance; that a search can no longer
  return a retired concept is the part that holds. Not changed by it: `get_terminology_info`
  still sends an `active=true` that the server ignores, for its counts. R133's condition is
  met: one fictional consult read before and after, and the time-out measured first. This
  answers part of what R133 left unchecked: a 31 job did pick retired codes from the
  search's results. Next for the other agent is R154, with R218 and R219.
- **R154 is started, 2026-12-24** (the owner, on the planning agent's recommendation). The
  other agent begins with the MCP app's change on a new branch and a pull request: the
  header sent from a setting that refers to the key vault. Merging, the release and turning
  the check on are each on the owner's word. When the check goes on, the browser page comes
  off the site (R218) and every path passed to Snowstorm needs the key (R219). From then
  the planning agent, which is not given the key, can no longer read the server; its four
  requests from outside expect a refusal. The message about the host's IPv6 address was
  given to the owner with the reply.
- **The host's IPv6 address answers, 2026-12-24.** The other agent added the IPv6 listen
  lines to the SNOMED site in nginx (`[::]:443` and `[::]:80`), with a backup and its undo
  noted on the server. **Checked by the planning agent from outside, about 21:45 UTC:** over
  IPv4 and over IPv6, `/`, `/snowstorm/snomed-ct/version`, one search,
  `/swagger-ui/index.html` and `/v3/api-docs` each answered 200 in under a second, and plain
  http over IPv6 answered 301 to https. So the two families now behave alike. Whether the
  dead address caused the time-out of 23 December is still not shown. For R219 this means
  the four requests from outside are made over both families, eight in all.
- **R154's preparation is done and the check is not on** (the other agent's report; only
  the "not on" was checked, by the 200s above). The header is `X-Snowstorm-Key`. The value
  is in a root-only file on the server, outside the web root and not loaded yet, and in a
  key vault (`snomed-mcp-kv-649b`, Canada Central) as the secret `snowstorm-api-key`; the
  other agent reports that the two copies have the same fingerprint and that the value was
  never displayed. The MCP app reads it through a setting that refers to the vault, with
  no version so that it follows a rotation, by its own identity, which may only read
  secrets. The owner's account was given the role that can rotate the key. Pull request 7
  on the MCP app's repository, the app sending the header, is open with its checks passing.
  Next, each on the owner's word: merge, release `v2026.12.3`, a consult on dev, the check
  on with R218 and R219, a second consult on dev, then the planning agent's requests.
- **R154, R218 and R219 are done: the key check is on, 2026-12-24 about 22:11 UTC** (the
  other agent's report). `v2026.12.3` of the MCP app, which sends the header, was deployed
  first; a fictional consult on dev before the check (`a60dd81c`) had no failure; the check
  was turned on; a second (`43761a1b`) completed in 155 s, and all 55 of the app's calls to
  the server in that window answered 200. The header never reaches Snowstorm, and the
  access log records no headers.
  - **Checked by the planning agent from outside, about 22:20 UTC:** without the key, `/`,
    `/snowstorm/snomed-ct/version`, `/swagger-ui/index.html`, `/v3/api-docs` and one search
    each answered 401, over IPv4 and over IPv6, ten requests in all. A request with a
    made-up value in the header answered 401 too. Plain http still answers 301. The
    refusal carries no `WWW-Authenticate` header. So R219 holds as ruled: no path is open.
  - **The planning agent can no longer read the server,** since it is not given the key. A
    later measurement of the 32 lookup against the real server is the other agent's to
    make.
- **R222. The browser page has a switch, off by default** (the owner, asked of the other
  agent directly, 2026-12-24; recorded from that agent's report, and confirmed by the owner
  to the planning agent the same day). This changes R218, which removed the page: its files are out of the web root and
  kept on the server, and a command puts the page back with every request then needing the
  key or a sign-in of the owner's making; another takes it off again. It refuses to turn on
  while no sign-in exists, and none exists now. While the page is on, a sign-in opens the
  API's paths as well as the page, which is the one exception to R219; a signed-in person
  is an authorised user in the sense of the licence's clause 2.7, on the agent's reading.
  Each switch is logged on the server. The other agent tested it with a sign-in it then
  deleted.

## Loose ends closed, 2026-12-24

On the owner's word ("go ahead with 1 to 5; 6 to 10 as recommended"). Facts and small
decisions; one new question came out of them and is not ruled here.

- **How a service entry writes a fixed argument (for R221).** Read in part 01 § 17.3: it
  has no place for one. An entry's `requests` are `{ method, path, contentType }` only, and
  "how one reply feeds the next request is engine code for each entry; no declarative form
  is ruled" (R74). The "top five" of the lookup is not in the entry either. So R221's
  "written in its catalogue entry" has nowhere to be written yet. This goes back to the
  owner as a question.
- **Whether the contract repository refuses an unreleased version (for R216).** It does
  not. Its validation asks only that `version` has the form `vYYYY.MM.N`, and warns when
  the version is already published ("bump the version before merging"); the publish script
  runs on `main` only and refuses a version already published. So an unreleased version on
  a build branch is the state it expects, and R216 stands. Two lines for the scaffold's
  revision: 31's own preview check (`scripts/check-v31.py`) held `version` unchanged from
  `main` and required the `preview` block to be four empty lists, and
  `tests/V31ContractsTests.cs` asserts the same of `preview`; a check for 32 copied from
  them must drop both, since R203 puts 32's numbers in `preview` and R216 changes
  `version`. At 31 the preview numbers were appended to the main lists on the build branch
  and `preview` stayed empty; R203 does it the other way, which keeps the scaffold's test
  that 31's last storage version is 12.
- **The extraction check, third day** (R89; 2026-12-24, about 23:00 UTC, 2.9 days after
  the first). The same two fictional files on both services: Document Intelligence
  `prebuilt-read` and `prebuilt-layout` (API 2024-11-30) and Content Understanding
  `prebuilt-layout` (API 2025-11-01), the last now sent with `processingLocation=geography`
  (R204). Every result has the hash it had on 2026-12-22: six file-and-model pairs, three
  runs each, one distinct result each, and for Content Understanding the same structured
  result too. So `geography` changed nothing in the output. Still owed: later days.
- **`node.<id>.title` at 31** (for step 26 and the renames plan): publish accepts the read
  and types it, and the run has no code for it, so it reads `null`; only `input.<id>.title`
  gives a title. No fixture has either read. Under the freeze 31 is not changed. Step 26's
  rewrite therefore has no 31 behaviour to preserve for a node's title, and the identity
  check cannot show one; the renames plan says so.
- **The key vault role** that lets the owner's account rotate the key is kept (the owner).
- **#1617 is closed** (the owner's word): one comment says what was decided and done, and
  that the engine's side is built in Milestone 40's slice for `retrieve`.
- **The Help page's "as plain text"** goes to the other agent as a small fix on `main`:
  the three words are dropped. It is code, so not the planning agent's.
- **The time-out of 23 December is closed** as likely the host's IPv6 address, which did
  not answer then; not proven. Nothing depends on it.
- **Whether a delete removes the input file on Content Understanding is accepted as it
  stands** (the owner). The service's own 24-hour expiry is the fallback R160 names.
- **The Canadian licence terms, read 2026-12-24** (through a subagent, from public copies;
  a reading of documents, not legal advice). Read in full: Canada Health Infoway's "SNOMED
  CT Canadian National Release License Agreement" (the copy Infoway labels September 2023),
  the SNOMED CT Affiliate License Agreement (April 2023) with its fee appendix, Infoway's
  "SNOMED CT Agreements" page, and SNOMED International's "Guidance on Provision of
  Publicly Available SNOMED CT Browsers and Related Services" (2012, links updated 2014,
  from an archived copy).
  - **Clauses 2.7 and 2.2.4 are repeated almost word for word** in the Canadian agreement,
    extended to the Canadian National Release. Neither agreement defines "authorised users"
    or "substantial portion", and no published list of the security measures 2.7 refers to
    was found. So R154's reading stands, and the Canadian terms do not loosen it.
  - **What the Canadian agreement adds:** use "in Canada only" (2.1); no fee at its
    commencement, with a right to introduce one on 90 days' notice (7.1, 7.2, 6.3); a
    statement at least once a year to Infoway and to SNOMED International of activities in
    non-member territories (7.3), and notice before any use outside Canada (9.1.1, 9.1.4);
    sub-licences to end users of a licensee's product on stated conditions, with a register
    of them and a set notice (2.1.5, 2.5, 8.8, 8.3.1); and an upgrade to each new release
    within 180 days (6.2). Infoway's page says the agreements are accepted again each year.
  - **On a public browser or an open API:** the Canadian agreement has no clause of its
    own. SNOMED International's guidance says a browser that lets terms be copied, or
    software with an accessible API, "both permit SNOMED CT content to be extracted", and
    offers a waiver on conditions: each user accepts a sub-licence limited to exploring the
    terminology, each time or at an account's creation, and the provider takes "reasonable
    steps to ensure that the API is only used by" affiliates. Infoway's page restates it.
    This supports closing the open API and the open page (R154, R218, R219). For R222's
    switch: a sign-in made by the owner for the owner's own people is use by the licensee's
    "officers, employees, agents and contractors" (2.1.1), not by the public; a sign-in
    given to anyone else would fall under the guidance's sub-licence condition.
  - **Three points that bear on the design or the business, for the owner, none ruled:**
    the 180 days of clause 6.2 against P24, by which a published package keeps the edition
    it was published with; whether clinicians who receive SNOMED codes in a deliverable are
    end users of a licensee's product, with the register and notice that follow; and the
    yearly statement of clause 7.3. Not found: any Infoway guidance on exposing a
    terminology server's API. Not opened: the French texts.

- **R223. A request in a service entry gains `body`** (ruled 2026-12-24, as recommended):
  an object of the fixed members of that request's body, always written and `{}` for none.
  The engine adds the node's arguments to it. The SNOMED entry writes `activeFilter: true`
  and the limit of five there. A change to either is then a new version of the entry,
  pinned by `lock.json`, and not a change hidden in engine code. This gives R221 its place.
  Not ruled: what happens when a fixed member and an argument have the same name; the
  catalogue's own check can refuse an entry where they do.

### The licence's 180 days and a package's pinned edition, ruled 2026-12-24 (R224)

Read first, by the agent in the texts saved from the licence reading: clause 6.2 of the
Canadian National Release agreement and of the affiliate licence, each for its own
release: "Within one-hundred and eighty (180) days after [the licensor] has notified the
Licensee of the release of a new version ..., the Licensee must upgrade the version ... in
its own systems and in the Licensee Products to that new version", or to a later version
released in that time. Read in the design: P24 has a published package keep the edition
it was published with; P25 refuses a job whose package pinned another model version than
the deployment serves; R59's door publishes every package in use again and moves its pin;
a rerun on a new edition is reported as a change of edition. Nothing said what happens to
a package pinned to an edition the server has moved past. A reading, not legal advice.

**Not checked:** which edition the server holds, the International or the Canadian, and
how often it is released; the two clocks run from different notices, and the agent can no
longer read the server. Whether an old package version that no account pins is "in the
Licensee Products"; the agent's reading is that a version nobody runs is not in use.

- **R224. Packages move to a new edition by their pins, within the 180 days** (as
  recommended).
  1. P24 stands: a published package version never changes its edition.
  2. The deployment's settings say which edition of each service it serves, as they say
     which model. A job is refused at its start when its package pinned another edition,
     with a sentence saying the package must be published again.
  3. When a new edition is loaded on the server, a new version of the service's entry is
     released, the deployment's setting is moved to it, and the owner runs the bulk publish
     door so that every package in use moves with it. A release may be skipped for a later
     one, so this is needed at least twice a year and not at every release.
  4. The 180 days are the owner's to keep, as a dated line in the operator's runbook. The
     engine does not count days.

**What this does not settle:** the sentence of the refusal and its id (slice 6's sitting);
the name of the setting; what a rerun does when the earlier job's edition is no longer
served, beyond reporting the change.

**The three points R224 left unchecked, checked 2026-12-24.** Facts; a reading of the
licence, not legal advice.

- **Which edition the server holds.** The International Edition, version 2025-11-30,
  imported on 2025-12-21. Read from the MCP app's public endpoint
  (`GET /api/Public/Terminology` on `mcp.snomed.consultologist.ai`, which needs no key),
  which answered `"Edition": "SNOMEDCT 20251130 import."`, `"Version": "2025-11-30"`, at
  the app's release `v2026.12.3`. `SNOMEDCT` is the International Edition's code system;
  the Canadian Edition would be `SNOMEDCT-CA`. The endpoint names one edition. Not shown:
  that no Canadian Edition is loaded beside it; only the other agent can list the server's
  code systems now.
- **How often each is released.** The International Edition monthly, on the first of each
  month since September 2023 (snomed.org's releases page); the Canadian Edition quarterly,
  in February, May, August and November, each reconciled with a recent International
  release (Infoway's standards release schedule). Read through one web search each, not
  from release notes; older pages of both bodies still give the earlier twice-yearly
  dates.
- **What follows for the server today.** The edition it holds is about thirteen months old,
  and some twelve International releases have followed it. Clause 6.2 of the affiliate
  licence gives 180 days from the notice of a new version, with the option of a later one.
  On the agent's reading the server is past that: 180 days from the release of December
  2025 ended about June 2026. This is put to the owner; loading a release is work on the
  server, which is the other agent's, and at 31 it changes what a job's lookups return,
  since a 31 package pins no edition.
- **"Licensee Products"** is defined in the Canadian agreement's Appendix A as "products
  distributed or licensed by the Licensee that include the National Release (or any part
  of it) and/or any Extensions or Derivatives created by the Licensee". A package holds an
  edition's name and no SNOMED content, so on the agent's reading a package is not such a
  product, and clause 6.2's duty falls on "its own systems", the server. So the question of
  an old package version that nobody pins does not arise; what must move is the edition
  the deployment serves, which is what R224 moves.
- **R225. The server is brought up to date now** (ruled 2026-12-24, as recommended), apart
  from Milestone 40 and by the owner's other agent. It loads the current International
  release, in this order: one fictional consult on dev before, the import, one after, with
  the counts of what changed between the two. It reports the new version and the import's
  date, and the planning agent records them. After that the server is moved at least twice
  a year, as R224 says, and the first date goes into the operator's runbook. At 31 a
  package pins no edition, so from the import every job's lookups return the new release's
  concepts; that is the intended effect.

**The three points R224 left open, closed 2026-12-24** (on the owner's word to do, finish
and close them).

- **The refusal's sentence and its id.** Drafted, as a row of `clinician-sentences.md`
  beside the refusal for another model version: *"This workflow (<package>@<version>) was
  published for another edition of <service title> than this engine uses. Publish a new
  version of the workflow to run it on this engine."* It is modelled on S07-003 and names
  the service by its catalogue entry's `title`. Like every new sentence of 32 it has no id
  yet: all 48 new rows are marked "new", and ids are given when a sentence is built. The
  owner rules its wording with the others in slice 6's sitting.
- **The name of the setting.** Read in `docs/CONFIGURATION.md`: the engine's settings are
  named `Section__Name` (`ConsultGeneration__JobMinutes`, `Terminology__InfoUrl`,
  `WorkflowPackages__Default`). **R226 (ruled 2026-12-24, as recommended):** the setting is
  `Services__<entry name>__Edition`, as in `Services__snomed_search__Edition`, holding the
  same string as the entry's `edition` (`2025-11-30`). It has no default: an engine with no
  such setting for a service a package uses refuses the job at its start, as it does for a
  missing address. The same section would carry the service's address and the name of its
  secret, which are not named yet and are not ruled here.
- **Which edition the server holds, and how often it is released.** Checked the same day
  (above): the International Edition of 2025-11-30, released monthly; the Canadian is
  quarterly. So the first 180 days are already past, and R225 brings the server up to date
  now. The next date is set from the import R225 makes: the other agent is asked for it.

**R225: the other agent's survey, and the import put off (2026-12-24).**

- **Its report** (not checked by the planning agent, beyond the version, which the public
  endpoint showed earlier the same day). The server runs Snowstorm 10.9.1 on Elasticsearch
  8.19.9. It holds **one code system**, `SNOMEDCT` (International) on `MAIN`, version
  20251130, imported 2025-12-21; **no Canadian Edition is loaded**, which answers the point
  left open under R224. The consult taken as "before" is `43761a1b` of 22:12 UTC: 54
  searches, 1 concept looked up, none retired, no failure. Nothing is imported.
- **Its plan for the import:** the owner downloads the current International release from
  SNOMED International's download service, which needs the owner's licence sign-in, and
  copies it to the server. A full snapshot of the search database is taken first as the
  undo, which needs one restart of both services, a minute or two in which lookups fail.
  Then an import of type `SNAPSHOT` onto `MAIN` that makes a new version of the code
  system, run on the machine itself, so neither the read-only rule (R124) nor the key check
  is lifted. Reads use the old content until the import commits. It is undone by restoring
  the snapshot, or by Snowstorm's own rollback of the commit. It proposed a move every June
  and December.
- **R227. The import waits one month** (the owner, 2026-12-24). The server is not updated
  now; it is updated in about a month, around 2027-01-24, after the owner has looked at
  how everything works together. This changes R225's "now". Until then the server stays on
  the edition of 2025-11-30, which on the agent's reading is past the licence's 180 days;
  the owner decided this knowing it. The held state is named **"edition held at
  2025-11-30"**. The date of the move after that is set from the import when it is made,
  not from the other agent's June and December.

## Two reads of production by the other agent, 2026-12-24

Facts from its report; the planning agent checked none of them, since it reads neither
production's settings nor its store.

- **Production's OCR endpoint** (`DocumentExtraction__OcrEndpoint`) names
  `consult-docintel-cacentral`, the subscription's one Document Intelligence resource, in
  Canada Central. Only the host name was read. So for the OCR route, whose place of
  processing is the region of its resource (the note after R211), production processes in
  Canada Central. This closes the point left unchecked there.
- **The production store holds 182 package versions:** 83 in the private store and 99 in
  the public registry; 11 are at 31.
- **Accounts and pins:** 4 accounts and 3 distinct pins, all healthy by `Operator/PinHealth`:
  `general@latest` (2 accounts), `test/general@v2026.12.1` (1), and one account's own
  `test/general/general@v2026.12.1` (1).
- **Gate checks:** one package version at 31 has deliverables whose header names a check,
  the public `example-v12-constructs@v2026.12.1`, on both of its deliverables. Before 31,
  nine manifests do: eight earlier versions of that package and one account's copy of it
  at 12. **No account pins a package with a check.** (A 31 deliverable header always
  carries a `check` key, usually `null`; the other agent's first count read the key and
  not its value, and it counted again.)

**What this answers in the notes:**

- **R60, "whether any account is pinned to a public package today":** yes. Two accounts
  follow `general@latest` and one is pinned to `test/general@v2026.12.1`. By R161 the
  switch records the pins it moves; on these numbers that is one account pinned to an
  exact version, if `test/general` is a public package, which the report does not say.
- **N24, the packages in production with their owners and pins:** answered in count. Three
  packages are in use. P25's cost, publishing every package in use again at a model swap
  or a move of edition (R224), is three packages today.
- **R201 and R214:** no package in use has a gate check, so no production job can block a
  deliverable today, and the once-on-dev run on the fictional package is the only place a
  release is exercised before the switch.
- **Still not answered:** N23, N25 and N28, which need the packages' content read and not
  counted (a deliverable that reads a loop's `.content`; a read of a choice's title); and
  whether the three packages in use are the fixtures of the same names. R60's question was
  never received by the other agent; it is sent again with these.

**The content read of the store, the same day** (the other agent; all 418 files of the 11
package versions at 31, read-only; counts and file names only; not checked by the planning
agent).

- **`test/general` is a public package.** So by R161 the switch records one pin: the one
  account on `test/general@v2026.12.1`. Two accounts follow `general@latest`.
- **The public `general` and `test/general` are the repository's fixtures.** With each
  fixture's hand edits laid over it, the only source file that differs is `manifest.json`,
  in its `version` (`v2026.11.3` in the fixture, `v2026.12.1` in the store). The other
  agent recomputed the source hash, proved its code on the store's own files first, and
  with that one value changed both fixtures hash exactly to the store's `sourceHash`. So
  every count made on these two fixtures is a count of what two of the three packages in
  use hold.
- **The third package in use is an account's own copy** (`test/general/general@v2026.12.1`,
  made from that account's `v2026.10.1`). It differs from the public `test/general` in four
  source files: `manifest.json`, `snippets/snomed_tool_guidance.md`,
  `snippets/standards/assessment_plan.md` and `tests/index.json`. It also holds a migration
  report and a snapshot test, and no `LICENSE`. By R30 the switch does not touch it.
- **Reads of a loop's `.content`:** 25 across the 11, nearly all in deliverables. Each of
  the three packages in use has one, in `deliverables/consult.md`. So step 29a, which adds
  a heading node for each loop whose `.content` is read, acts on every package in use.
  The others: `example-classifier-scope` 3, `example-conditional-documents` 2,
  `example-conditional-sections` 3, `example-prior-letters` 1, `example-problem-list` 2,
  `example-structured-intake` 5, `example-two-documents` 2, `example-v12-constructs` 4.
- **Reads of a choice's title: none.** The only `.title` reads are reads of a field
  (`item.value.title` 28 times, and once through a loop variable). So step 26 acts on no
  package in production at 31, as it acts on no fixture.

**What this answers:** N23 for the packages in use (two are the fixtures by hash; the
third is a copy that differs in two snippets); N25 (no package outside the fixtures' names
reads a loop's `.content`, and every package in use does once); N28 (no read of a choice's
title); and N39 for two of the public packages, now equal by hash where three had been
compared by content. Not read: the 171 versions below 31, which 32 does not migrate.

## The 32 lookup measured on the server by the other agent, 2026-12-24

Facts from its report; not checked by the planning agent, which can no longer read the
server. The measurements were made on the machine itself, through nginx with the key, on
the International Edition of 2025-11-30, with generic terms; every request answered 200.
The times leave out the hop over the internet, which the engine's calls will add.

- **The second request with five ids:** `POST /browser/MAIN/concepts/bulk-load` answered
  200 in 3.0 s and returned all five, each with its synonyms (2 to 14 of them) and its
  `active` state.
- **A language filter in the body:** the member is `language`, a list of codes. For one
  term, no filter and `["en"]` each gave 11 results and `["fr"]` gave 1, so it works in the
  body. The header `Accept-Language` is a different thing: `en` and `en-US` change nothing,
  and `fr` returns the same concepts with the text of their preferred term and full name
  changed.
- **The time two requests take,** for ten terms, the search with `activeFilter: true` and a
  limit of 5, then the bulk-load of the ids it returned, in four passes: the first pass,
  the nearest to cold, took 2.1 to 6.6 s for the pair; warm, the pair's median was 0.51 s
  and its longest 4.1 s. Every search returned 5 ids. A truly cold run needs the server
  restarted and was not made.
- **A dated path:** on `MAIN/2025-11-30` both routes answer as on `MAIN`: the same total
  and ids for the search, and a bulk-load reply the same byte for byte.

**What this settles:** the three things part 04 listed as not tried, and that the two
routes of R39 and R104 work on a dated path with a body. **What it raises, not ruled:**
which language the lookup asks for. The design matches a proposed term against preferred
names, full names and synonyms; with `run.locale` at `fr-CA` the entry's fixed `body`
(R223) could carry `language`, and the header changes which text comes back. Nothing in
the design says.

- **`get_terminology_info`'s ignored `active=true`** is being fixed by the other agent, on
  the owner's word (2026-12-24). It was item 14 of the loose ends. **Merged the same day**
  (its report): pull request 8 on the MCP app's repository, merge commit `00556db`. The tool
  no longer sends the parameter, and its documentation says which counts include inactive
  concepts and descriptions. No reported count changes. Not released yet: the live app is
  still `v2026.12.3` (read from its public endpoint by the planning agent), and the fix
  goes out with `v2026.12.4`, on the owner's word. **Released the same day:** the public
  endpoint, read by the planning agent, shows commit `00556db` and release `v2026.12.4`,
  with the edition unchanged at 2025-11-30. The endpoint reads the server to answer, so the
  new release also sends the key. Item 14 is closed. The other agent's reminder that R225's
  import still needs the release file is noted; by R227 the import waits until about
  2027-01-24.

## R132 closed, 2026-12-25 (R228)

- **R228. R132 is finished now, and the nginx log is not left to age out** (the owner,
  2026-12-25, as recommended; this changes R132's last sentence and drops R220's wait).
  The reason for the second half: the old lines held search terms in the address, which
  R130 rules are clinical text, and the one use for them, the count of addresses over 14
  days, was done.
- **The other agent's report** (not checked by the planning agent, which reads neither
  Azure's workspace nor the server's files):
  - **The purges:** both now read "completed", and the two counts were read again at 0 and
    0.
  - **The nginx log:** every line holding `term=` or `ecl=` was removed from the server's
    nginx logs, without a term being read or printed and with no backup kept, so it cannot
    be undone. 516 lines in all: 494 in four access logs (14 in the live one, 82, 396 and
    2 in rotated ones) and 22 in a rotated error log from October. Each file shrank by
    exactly its matching count; no other line changed; the rotated files kept their owner,
    mode and dates; nginx went on logging. Afterwards no nginx log holds such a line, and
    the Snowstorm log, the system log and the journal held none. The step is recorded on
    the server.
- **What the removal took with it:** the lines of the planning agent's own checks and the
  other agent's measurements of 23 and 24 December, which used generic terms. Their results
  are in this file.
- **So nothing of R130 to R132 is left:** the MCP app sends terms in the body (R131), the
  records in Azure are gone, and the server's logs hold no term. Item 15 of the loose ends
  is closed.

## The lookup's language, five names and two small rules, ruled 2026-12-25 (R229 to R231)

Three questions the rulings of 24 December left for later, all ruled as recommended.

**Read first:** the account's locale covers formatting only, and nothing in the design
says what language a lookup is in (part 02 § 2.9). The search's body takes `language`, a
list of codes; without it and with `["en"]` one term gave 11 results, and with `["fr"]` 1;
`Accept-Language: en` changes nothing (the other agent's measurements of 24 December). The
server holds the International Edition only, and the MCP app sends no language. The
search's body calls the term `termFilter` while the entry's argument is `term`; how an
argument reaches the body is engine code for each entry (R39, R74). 31 names endpoint
settings `Section__Name` (`DocumentExtraction__OcrEndpoint`). A rerun runs the earlier
job's own package version (P26), and a package version pins one version of a service's
entry, which holds one edition (P24). **Not checked:** whether a Canadian Edition's French
would be reached by `language: ["fr"]`, since none is loaded; whether R155's reason
`edition` can occur without `package_version` beside it.

- **R229. The lookup is English in Milestone 40, and the entry says so.** The SNOMED
  entry's first request carries `"language": ["en"]` in its `body`, beside `activeFilter`
  and the limit. No `Accept-Language` header is sent. A French lookup is not built in
  Milestone 40: it needs a Canadian Edition on the server and would be an entry of its
  own, as P24 has it for two editions side by side. Until then a job on an `fr-CA` account
  looks terms up in English, and the design states that as a limit.
- **R230. Five names.** A service entry's `keyHeader`: the name of the header that carries
  the key, or `null` when the service needs none; the SNOMED entry writes
  `"X-Snowstorm-Key"`, and the key itself is never in the entry. An agent entry's
  `deployedName`: a string, never `null`. The settings `Services__<entry name>__Address`
  and `Detectors__<entry name>__Address`, each with no default, and
  `Services__<entry name>__Key`, a secret setting, required exactly when the entry's
  `keyHeader` is not `null`. This names what R134, R154 and R226 left to the plan.
- **R231. Two small rules.** The catalogue's own check refuses an entry where a key of a
  request's `body` is also a key of its `inputs`; nothing is decided at run time. A rerun
  has no special rule for a retired edition: it runs the earlier job's package version,
  which pinned the old edition, so R224 refuses it at its start like any other job, with
  the same sentence. To compare, the clinician runs the package's new version, and the
  comparison reports `cannot_compare` for the change of package version.

## A dead reason and the gate's names, ruled 2026-12-25 (R232 and R233)

Two points the agent noticed and brought; both ruled as recommended.

**Read first:** a rerun runs the earlier job's own package version (P26); a package
version pins one version of a service's entry, which holds one edition (P24); since R224 a
job whose package pinned another edition than the deployment serves is refused at its
start. R155's `edition` reason is from round 4, before those. #1547's body, copied in
`gates.md`: `resolve.json` keeps the `if` the author wrote, unchanged; `gate`, "the one
combined rule the engine uses, or `null` when there is none"; and "where each part of the
gate came from", with the names "to be settled in the design". The record's side is named
by R175: `skipReason`, `notNeededBy`, and the sites `self` and `needed`.

- **R232. The reason `edition` is dropped; six remain** (`package_version`, `input_hash`,
  `engine_version`, `reads`, `profile`, `service_version`). This changes R155. Two jobs that
  are compared share a package version, so they share an edition, and a job on a retired
  edition never starts. The row still records the edition it used. The draft sentence for
  it in `clinician-sentences.md` is taken out.
- **R233. The gate's members in `resolve.json`.** `if` stays the author's rule, unchanged.
  `gate` is a struct, always written: `gate.rule` is the one combined rule, or `null` when
  there is none; `gate.readers` lists each reader as `{ reader, needs }`, the reader's
  rooted key and the rule under which that reader needs the node, with `needs` `null` when
  it always does, and is `[]` for a node with no derived half. The record's `notNeededBy`
  names the readers whose `needs` was false.

  ```json
  "if": { "===": [ { "var": "input.include_plan.value" }, true ] },
  "gate": {
    "rule": { "and": [ { "===": [ { "var": "input.include_plan.value" }, true ] },
                       { "===": [ { "var": "input.visit_kind.value" }, "follow_up" ] } ] },
    "readers": [ { "reader": "node.draft_plan",
                   "needs": { "===": [ { "var": "input.visit_kind.value" }, "follow_up" ] } } ]
  }
  ```

**Not settled by R233:** how a reader inside a loop is written in `readers` (the `some`
rule of part 05 § 7.4, or the expanded form for a folder loop), and how the generated
classifier's gate is written; both were already left to slice 4's plan.

## The fictional package's findings, ruled 2026-12-25 (R234 to R246)

One complete fictional package was written at 32 by a reader that had only the design
(`fictional-package-32/`; R146, R214). It found 18 places where the design did not say
what to write (`fictional-package-32/FINDINGS.md`, F1 to F18). Five were stale passages and
were corrected. The other thirteen were put to the owner after their source was read, and
all were ruled as recommended.

**Read first.** Two subagents read 31's code and contract; the planning agent read the
detector's reply and the server's reply shapes itself, and did not re-check the subagents'
file references.

| For | Fact | Where |
|---|---|---|
| F1 | The health detector's entity has `text`, `category`, `offset`, `length`, `confidenceScore`, an optional `assertion` (only the values that are not the default), an optional `name`, and `links`, each `{ dataSource, id }`. A relation has `relationType`, `confidenceScore` and `entities`, each `{ ref, role }`, `ref` a pointer to an entity by position. 36 known categories; 21 known relation types; certainty 5 values, conditionality 3, association 2, temporality 3 | one fictional call, model version 2023-12-01; Microsoft's SDK reference and "Assertion detection" page |
| F2 | 31's `concept_list` has seven members: `term`, `type`, `id` (nullable), `isSnomedConcept`, `isActive`, `source`, `support` (nullable). The model wrote six and the engine stamped `source` by the node's id. The server's search returns each concept with an id, a preferred term, a full name and an active flag; the bulk-load adds every description | `agents/v31/formats/concept_list.json`; `V31/Run/ConceptSources.cs`; the server's route list, saved 2026-12-23 |
| F3 | 31's bindings: `test-json` serves `plaintext`, `markdown_block` and `markdown_inline`; `judgement`, `classification` and `concept-extraction` each serve the format of their name; `custom-json` serves any package format. Only `generated` has bindings | `agents/v31/bindings.json`; `V31/AgentBindings.cs` |
| F4 | A check's `expression` may be any rule typed `check_result`. `object` builds one when all six members are given. The contract's own test packages have such checks, each with `"message": null`. No rule at 31 refuses a `message` built in an `object` | `v31/schemas/check.schema.json`; `V31/ExpressionChecker.Operations.cs`; `v31/conformance/` |
| F5 | 31 fixes neither member order nor white space, and refuses no "unformatted" file. Its migration wrote a header on one line and other JSON files indented by two spaces, in the schema's member order. Order changes the source hash | `V31/Migration/Migrated.cs`; `V31/SourceMembers.cs`; `V31/SourceHash.cs` |
| F6 | A flow node's `reproducible` is derived from the body's returned node and whatever that depends on inside the body. The loop's source does not count | `V31/SourceDerived.Flags.cs`, lines 76 to 133 |
| F7 | An `.items` element holds `item`, `label`, `state`, `reason`, `value`, `content` and `nodes`. `item` is a wrapper, `{ id, value }`; for a folder loop the run adds `content`, which publish's schema leaves out | `V31/Run/PlanRunner.Loops.cs`, lines 468 to 526; `V31/ScopeTree.Items.cs` |
| F8 | A decision's id is `<owner row key>/if:<site>`. A `case`'s value is its branch's 1-based position as text, or `"else"`; there are no branch ids. The test schema checks only that a key is not empty | `V31/Run/IRunRecorder.cs`; `v31/schemas/test.schema.json`; 31 part 08 § 5 |
| F10 | A blocked or held deliverable keeps its composed text and hash. A test must pin it by `text` or `hash`; a state alone is allowed only for `skipped`. A hash that does not match stops publish (S07-007) | `V31/Publish/PackageTestFile.cs`; `V31/Publish/TestExpectations.cs` |
| F11 | `resolve.json`'s `reads` spells a read as the rooted key and one member (`input.consult_draft.content`); `item`, `run` and `profile` reads are written in full. A placed macro is not in `reads`; a placed snippet is, by the code | `V31/SourceDerived.Graph.cs`; the goldens under `tests/V31Resolve/Golden/` |
| F12 | The test harness changes nothing inside a JSON string. A live job normalises typed text to `\n` and trims its end. So at 31 a test and a live job can differ | `V31/Run/RunInputsBuilder.cs`; `V31/Harness/OfflineHost.cs`; `CanonicalText.cs`; `V31/V31JobStarter.cs`, line 133 |
| F13 | Publish and the tools write `dag.mmd`. A source folder need not hold it, and it is not in the source hash. A committed one that differs from a fresh one fails the check script, not publish | `V31/Publish/PackagePublish.cs`; `scripts/check-workflow-package-v31.cs`; 31 part 07 |

- **R234. The `health_findings` format (F1)** holds what round 3 ruled and no more. A
  finding has `span`, `category`, the four assertions, `codes` and `sentence_number`; none
  may be `null`, `codes` may be `[]`, and `span.text` is `plaintext`. A relation has `kind`
  and `members`, each `{ finding, role }`: `finding` is the 1-based position in `findings`,
  and `role` is the service's word in snake_case. The enums are the service's known values
  in snake_case, fixed for the detector's pinned model version; a value outside them is an
  invalid reply. The service's `name` and `confidenceScore` are not carried. The titles are
  written with the file, in slice 2.
- **R235. `concept_candidates`, and `concept_list` at 32 (F2).** The SNOMED lookup returns
  a new catalogue format, `concept_candidates`: a list `candidates`, each
  `{ id, term, full_name, type, synonyms, is_active }`. The SNOMED entry's `format` names
  it, not `concept_list`. `concept_list` keeps 31's seven members with the two renames
  (`is_snomed_concept`, `is_active`). At 32 a package's own rule writes every member,
  `source` and `support` included; the engine stamps nothing.
- **R236. What each starting agent declares (F3).** 31's bindings are carried over as each
  entry's declaration: `text_writer` declares `generated` for `plaintext` and both Markdown
  layouts; `classification` and `concept_extraction` declare `generated` for the format of
  their name; `custom_json` declares `generated` and `quoted` for any package format. The
  one addition: `judgement` declares `generated` and `quoted`, for `judgement` with
  `x-evidence` `none` and `quoted`. E30 in part 10 was marked ruled by R56, which named the
  agents and did not answer this; it is answered here.
- **R237. A check may be built from a plain value (F4),** as at 31: a check's `expression`
  is any rule typed `check_result`, and `object` builds one when all six members are given.
  For R106, a `message` is a literal, `null`, or an `if` whose branches are literals or
  `null`; choosing between fixed sentences is not "built from data", and `cat` or a read
  is.
- **R238. The stored form (F5).** Every JSON file and every header is indented by two
  spaces, with members in the order of part 01's table for that file. Examples that differ
  from their table are corrected. This is new at 32; 31 fixed neither.
- **R239. `expect.reproducible` on a flow node (F6)** is derived as at 31: from the body's
  returned node and whatever that depends on inside the body. The loop's source does not
  count.
- **R240. The `item` of an `.items` element (F7)** is `{ id, value }`, and
  `{ id, value, content }` for a folder loop, in publish's schema as well as at the run.
- **R241. Decision ids in a test (F8).** The id is `<owner row key>/if:<site>`, with the
  sites of R175 and R195. A `case`'s value is its branch's 1-based position as text, or
  `"else"`. New at 32: publish refuses a key that names no decision of the package.
- **R242. A node read only by a condition in a folder loop (F9)** has a derived gate, and
  it is trivial. A folder with items makes the reader always need the node, so only the
  node's own `if` is left: `gate.readers` lists the reader with `needs` `null`, no `needed`
  decision is written, and `alwaysRun` is refused there.
- **R243. Pinning a blocked deliverable in a test (F10)** is as at 31: by `text` or `hash`,
  and a state alone only for `skipped`. Part 01's example, whose hash of zeros could never
  pass, pins `text`.
- **R244. A quote's `source` (F11)** is one of the node's reads that holds text from an
  input, a node, a parameter or `item`, spelled as `resolve.json`'s `reads` spells it. A
  snippet or a macro is package text and is never a source.
- **R245. A test's values are treated as the real thing is (F12).** An input's text and a
  file's `content` are converted to `\r\n` on arrival; a stubbed reply is converted as a
  model's reply is; a `detect` stub's offsets count as the service reports them; an
  expected `text` is converted before it is compared. This closes 31's gap between a test
  and a live job.
- **R246. `dag.mmd` (F13)** is as at 31: publish and the tools write it, a source folder
  need not hold it, and it is not in the source hash. The owner asked the same day about
  keeping it in git; that is put as a question of its own.

**The fictional package was written before these rulings.** Where a ruling differs from
the package's guess, the package is not yet changed: the lookup's format (R235), the
deliverable's zero hashes (R243) and the line endings in its test (R245).

- **R247. `dag.mmd` is committed for every package kept in a git repository** (ruled
  2026-12-25, as recommended, on the owner's own suggestion). Not only for examples, as at
  31. The formatter script writes it with `--write`, so one command leaves a package both
  formatted and drawn. The check script refuses a package whose committed drawing differs
  from a fresh one. Publish still writes its own and ignores an uploaded one, and the file
  stays out of the source hash. A package an account keeps only in the store has no
  repository and so nothing to commit. This changes R246 on one point, and R185 by giving
  the formatter a second output. The reason it is worth more at 32: the drawing shows the
  gates publish derives, so a pull request's diff shows which nodes a change made
  conditional. Read in 31: the check script already refuses a stale committed drawing, and
  the file is not in the source hash.

- **R248. R238's member order does not reach inside a format file** (ruled 2026-12-25, as
  recommended). A format file is JSON Schema. The formatter leaves the order of a schema's
  keywords as the author wrote them and fixes only its indentation. The tables' order
  governs the package's own files: headers, indexes, the manifest and tests. Found when the
  fictional package was brought in line: the keyword table of part 01 § 14.1 lists `title`
  before `const`, and its own `oneOf` row writes `{ "const": …, "title": … }`; that table
  lists the keywords a format may use and was not written to order them. Four examples in
  part 01 were reordered for R238 the same day (`using` after `format` in §§ 7.2, 7.6 and
  7.7; `prompt` after `question` in § 12.1).

## When the 32 catalogue refuses an agent with tools, ruled 2026-12-25 (R249)

The owner asked to be sure that in the end no agent has tools and retrieval is made
directly through a service's API. That is round 9's ruling (`producers.md`): retrieval is
a `retrieve` node, the text agent loses its tool at 32, the four concept nodes are
rewritten, and "once the four nodes are replaced, the agents catalogue refuses any agent
definition with tools". The triage had split it, putting the replacement in slice 2 and the
refusal in slice 6, with no reason given. Read: the scaffold copies 31's five agents into
the 32 catalogue, two with the tool, and they must stay until slice 2 for the scaffold's
proof; the fixtures are raised after every slice (A15), so after slice 2 nothing at 32 uses
a tool; the design had left open whether an entry may still say it has tools before slice
6. 31's catalogue is frozen and keeps its two agents with tools (R141). Not checked: how
each of the two checks below would see a tool; at 31 the definition file is where a tool
is visible.

- **R249. The refusal is built in slice 2** (as recommended), as the last step of the plan
  that replaces the four concept nodes. The order inside that plan: `text_writer`'s version
  without the tool, the four nodes rewritten, `concept_extraction` dropped, then the
  refusal. It moves out of slice 6 in the triage. It is checked in two places: the agents
  repository's own check for the 32 folder, and the engine when it reads the 32 catalogue
  at startup; a definition that a 32 entry names may hold no `tools`. An agent entry gets
  no member that says it has tools, since there is never a state to describe. P28's rule,
  that a node whose agent has a tool may not expect its output to repeat, holds only while
  slice 2 is being built and goes when the refusal is on.
- **What stays after it:** 31 keeps its tools for as long as 31 runs, and so the MCP app
  stays; whether it is retired is decided with #1450 in Milestone 41 (R141). One account's
  own 31 package is not migrated by the switch (R30) and uses the tool until it is.

## No agent with tools by the end of Milestone 40, ruled 2026-12-25 (R250)

The owner made clear that "eventually" meant by the end of Milestone 40. As the design
stood, that was met for 32 (R249) and not for the system: after the switch 31 "keeps
running, from its frozen code" (part 09 § 12; A9), its two agents with the tool stay
deployed and call the MCP app, and R141 kept the app through the milestone.

**Read first:** #1450 (read 2026-12-25) describes retiring in three stages: publishing at
an old version is refused; starting a job at one is refused; the old load path is removed;
and reading old records is never retired. R30 starts the retiring once 32 is in production
with the public packages migrated and every other owner told. Going back after the switch
is setting pins back, "since 31 keeps running" (A9; R161). Production has 4 accounts and 3
pins, all at 31: two are public packages, which the switch moves, and one is an account's
own copy, which it does not (the other agent's read, 2026-12-24). The engine's setting
`Terminology__InfoUrl` points at the MCP app, to stamp the edition on job records below
31, and may be left unset (`docs/CONFIGURATION.md`). **Not checked:** whether the owner
uses the connector to the MCP app in their own account; whether anything besides the
engine and the agents calls the app.

- **R250. A last step is added to slice 6** (as recommended; it changes R141, and A9's
  "going back" once the step is taken).
  1. After the production switch and on the owner's word, the engine refuses to start a job
     on any spec version below 32, with a sentence that points to the migration. This is
     the second of #1450's three stages, brought forward into Milestone 40.
  2. The one account's own 31 package is migrated first, on request with the same rewriter,
     as A8 allows. It is the only package in use that the switch leaves behind.
  3. Then the tools go: the two deployed agents that carry the tool are deleted from the
     model service, and the MCP app is stopped. The SNOMED server stays, since the engine
     calls it directly. `Terminology__InfoUrl` is unset.
  4. This step ends the way back to 31, so it is taken only when the owner says 32 has run
     long enough in production. No number of days is fixed.
  5. The rest of #1450 stays in Milestone 41: refusing publish at old versions, removing
     the old load paths from the engine, and the screens for old versions (#1604, #1404).
     History keeps opening every record.

**Not settled by R250:** the refusal's sentence and its id (slice 6's sitting); how a rerun
of a job below 32 is answered, beyond the same refusal; whether the agents repository
keeps the definitions of the two deleted agents as history; #1450's own text on GitHub,
which still describes all three stages as Milestone 41's.

## How a plan is approved, ruled 2026-12-25 (R251)

The scaffold plan was revised and the build's runbook and index written on 2026-12-25, once
factoryctl 0.3.0 was installed on the planning machine. Read, by a subagent, in the
documentation installed with it: a plan is approved with `sudo factoryctl add plan <build>
<area> <path>`, which "reads the plan from the base branch on GitHub, works out its
SHA-256" and records the path, the hash and the commit in the build's config; the file
must be merged into the base branch first; the path becomes protected; a session is handed
the plan's text and told "never change it"; and no approval by a comment exists. Three
rulings of 2026-12-16 (`SESSION-LOG.md`, session 15) said otherwise.

- **R251. Rulings 2, 10 and 13 of 2026-12-16 give way to factoryctl 0.3.0's own way of
  approving a plan** (as recommended). The plan stays at
  `docs/customizable-workflow/m40/plan-01-scaffold.md`, reaches `main` with the planning
  branch, and is approved with `factoryctl add plan`. The session is handed the plan and
  never copies or changes its file. The other eleven rulings of that day stand.

**Known and not settled by it:** factoryctl 0.3.0 runs one build per server, and the test
build is installed on the server at hand (0.4.0's milestone is "Several builds on one
server"); each of the three submodules has a `.github/` folder of its own, which the tamper
check may refuse (`sudo factoryctl doctor m40` shows it); `.github/workflows/tests.yml` on
`main` names only `main` and `m39-build`; and the planning branch must reach `main` before
the runbook and the plan can be used.

## After the two model trials, ruled 2026-12-25 (R252 to R255)

The trials are in `model-trials.md`: one closed-weight model, the eight fictional notes. Read
before the questions: `quote` is `plaintext` (`producers.md`, round 2), and a referenced text
format's description is sent to the model first (the `judgement` agent's schema, in the agents
repository); the publish report's `notes` is R215's. All four as recommended.

- **R252. The `quote` member of `evidence` has its own description, which tells the model to
  keep markup.** It is: "A passage copied from the source exactly, character for character, with any markup characters it holds, such as asterisks: no changed spelling, no added or dropped words, no ellipsis." The line "Plain text, with no markup." is not sent for it. The
  member stays text, and the match stays exact after normalising. The engine does not ignore
  markup when it matches. Measured: 29 of 29 quotes found with these words, against 26 of 28
  without.
- **R253. Publish notes a quoted node that reads more than one text.** The entry goes in the
  report's `notes` (R215) and says the body must tell the texts apart. The rule stays: a quote
  named to the wrong source is not found and goes to `onInvalid`. The engine writes nothing
  into the author's body. Measured: 6 of 12 sources right with nothing between two texts,
  12 of 12 with a label before each. Not ruled: the note's name and its sentence.
- **R254. The engine's two marker sentences (K35).** How to write a marker: "Each marker above is text in double braces. Write each one exactly as it is shown, braces included, once, at the place its instruction gives. Do not write the text a marker stands for; it is filled in afterwards. Say nothing else in the reply about what a marker stands for." (the last of these sentences was added by R886 on 2026-12-27) The order
  sentence: "Write the markers in the order in which they are shown above." The order sentence follows the first, in the same paragraph, whenever
  `ordered` is `true` and at least one marker is offered, one marker included. Measured as
  harmless, 144 of 144; not measured as better than any other wording.
- **R255. Nothing is added for a prompt order that goes against the places asked.** With
  `ordered: true`, a node whose macros are placed in another order than the places their
  instructions give fails on every run (0 of 16). Publish cannot know where an instruction
  puts its text, so it does not check. The design says so where `ordered` is described.

## After the milestone's size, ruled 2026-12-25 (R256 to R258)

The size is in `milestone-size.md`. Counted before the questions: no fixture and no file of
the fictional package defines a function, has a `call`, or uses `reduce`. Not checked when
ruled: whether any package in production defines a function. All three as recommended.

**Read 2026-12-25 by the other agent, read-only:** none of the 182 stored versions in production (99 public, 83 account-owned; 11 at 31) defines a function or has a `call` node. At 31 every `functions/index.json` has an empty `items` list; below 31 the manifest has no member for functions. The same search found the other node kinds at 31 (`agent` 130, `rendered` 104, `if` 52, `for` 50), so it was reading them. So the migration has no real function to carry across.

- **R256. Four of R70's five groups of rules for functions move out of Milestone 40.** They
  are: a whole snippet folder as an argument (E52), a loop over a parameter that is passed a
  folder (E53), a generated classifier's body inside a function (E54), and `detect` and
  `retrieve` nodes inside a function (E56). A function at 32 holds what it held at 31, with
  the renames. Publish refuses three things inside a function, each with a sentence of its
  own: a `detect` or `retrieve` node; the placement of a macro that has a `classifier`; and a
  `call` argument that is a whole snippet folder. A later milestone lifts the refusals; the
  four groups stay written in the design as the starting point, and are not in force.
  **The fifth group stays in force: gates across a call (E55).** The question said "five
  groups" and listed four. Gates are derived at publish for every node at 32, a function's
  nodes included, so a function carried over from 31 needs E55's rules, and no refusal can
  stand in for them. This changes R70. Not ruled: the three sentences; the milestone; no
  issue is opened.
- **R257. `reduce` stays in Milestone 40,** as R40 limits it.
- **R258. The list of 21 plans in `milestone-size.md` is the working order.** It approves no
  plan and may change at any plan. Under R256, plans 08, 12 and 14 each carry one refusal in
  place of a group of rules; plan 13 keeps E55.

## What R253 and R254 left open, ruled 2026-12-25 (R259 to R261)

Read before the questions: 31's `resolve.json` writes an agent node's header members as the
author wrote them, `parts` and `ordered` among them, and lists every placed unit under
`placements` (31 part 07); an author's own sentence is known in full at publish and printed
by the report (`macros-round.md`, M20); the report's `notes` holds `{ node, note, reasons }`
(R186, R215). Not found: any member of a 32 node row that says which sentence was sent. All
three as recommended.

- **R259. `resolve.json` shows `prompt.markers` as the header writes it, and nothing more.**
  `sentence` is `true` or the author's string. A snippet placed in an author's sentence is
  listed under `placements` like any other. The engine's own two sentences are not copied
  into `resolve.json`.
- **R260. An agent node's row gains `markerSentence`,** written on every such row, with three
  values: `engine` (the engine's sentence was sent), `author` (the author's own was sent) and
  `not_sent` (no marker was offered in this run, so none was sent). The sentence's text is
  not in the row.
- **R261. The note of R253** is `{ "node": "node.asks_for_review", "note": "several_texts", "reasons": ["input.consult_draft.content", "input.prior_letter.content"] }`: `note` is `several_texts`, and `reasons` lists the
  node's reads that hold text. Its sentence: "Node '<id>' quotes from more than one text. Its body must say which text is which, or its quotes may name the wrong one." `reasons` therefore holds fixed words
  under one note and reads under another; one shape serves every note.

With R254 these close K35. The shape of `resolve.json`'s placement list is still left to
slice 5's plan.

### Three checks, 2026-12-25 (no ruling)

Made when the owner asked what of the unmeasured list could be checked now.

- **The extraction check, fourth day** (R89; 2026-12-25, 13:37 UTC, 3.5 days after the
  first). The same two fictional files, Document Intelligence `prebuilt-read` and
  `prebuilt-layout` (2024-11-30) and Content Understanding `prebuilt-layout` (2025-11-01,
  `processingLocation=geography`). Six file-and-model pairs, five runs each since
  2026-12-22, one distinct result each. Still owed: later days, over weeks and not hours.
- **Whether the model wrote a macro's text itself** (left open by `model-trials.md`).
  Searched in the 416 saved replies of the marker trial, by word match; no new call was
  made. The clinic's telephone number: 0 of 128 replies with that marker hold a telephone
  number. Bone health: 59 of the 152 replies with that marker use a word of bone health,
  every one on a note that itself speaks of it (notes 1, 3, 5, 6, 7, 8); none of the 38
  replies on notes 2 and 4 does. Not shown: the follow-up advice, since the letter covers
  follow-up anyway and a word match cannot tell the two apart.
- **`ApiMock` and a second set of fixtures** (the scaffold plan's "not verified").
  Read in `tests/Consultologist.Web.E2E.Tests/ApiMock.cs`: `Api31` holds each served body
  (`Package`, `StartChecks`, `Content`, `AccountMe`, `Jobs`, `Job`, `Rows`, `Record`,
  `Engine`) as a member a test can set, so a 32 test sets them from `Fixtures32`. One place
  is fixed: `RowText(key)` returns `Fixtures31.RowText(key)`. A 32 test that opens a row's
  text needs that member made settable; the file is test code and is not protected.


### The two licence points left from 2026-12-24, set out as a reading (2026-12-25; no ruling)

Read by the agent in the saved texts of the Canadian National Release agreement and the
Affiliate agreement (April 2023). A reading of documents, not legal advice.

- **Are clinicians "End Users", with the register and the notice that follow?** An End
  User is "a third party user of a Licensee Product". The Affiliate agreement's Licensee
  Products are "products distributed or licensed by the Licensee that (1) include or
  interoperate with the International Release ... or (2) read or write records or other
  data that is encoded using SNOMED CT"; the Canadian definition has only "include".
  - **A person who receives a letter** with SNOMED codes in it is, on the agent's reading,
    under clause 2.2.5 (messages to third parties that hold only identifiers and
    descriptions), and is not an End User.
  - **An account holder who uses the app** may be one under the Affiliate agreement's wider
    definition, since the app looks concepts up and writes coded data. Neither text says
    whether a hosted service is "distributed or licensed".
  - **If they are:** each gets a sub-licence on clause 2.5's terms; a register holds each
    one's legal name and registered office, the product, and the release's version (8.8);
    the set notice is shown (8.3.1), with the version and date of both releases (8.3.2).
- **The yearly statement of clause 7.3** covers "the Licensee's activities in Non-Member
  Territories". Use is in Canada only, so it would say there are none. The clause says
  "shall, at least once in each calendar year, submit a statement" and has no exception for
  none. Not found: the form Infoway takes it in, or whether its yearly re-acceptance of
  the agreements serves. Not checked: that Canada is listed as a Member Territory today.
- **Neither is a design point of 32,** except one: if the notice and the release's version
  and date must be shown, a screen shows them, and screens beyond the smallest are
  Milestone 41's.

### Four points ruled on 2026-12-25, each as recommended (R262 to R265)

- **R262. The provenance contract's `version` on `m40-build` is `v2027.01.1`.** The scaffold
  plan's D15 is now the owner's.
- **R263. The extraction check (R89) runs once in each session from here,** on the same two
  fictional files. It stays owed for as long as the converter slice is not built.
- **R264. The two licence points go to Infoway in one message,** which the owner sends. The
  agent drafts it. Nothing in the design changes until Infoway answers.
- **R265. The Milestone 40 build waits for factoryctl 0.4.0,** which lets several builds
  share one server. `fctest` stays installed. Held state: "build waits for 0.4.0".

Found the same day while reading for the config's OWNER values: the first proposal of
`factoryctl-m40.toml` lacked three sections that format 3 requires (`[notify]`, `[doctor]`,
`[paths]`). They are added. The ntfy topic is a shared secret and this repository is
public, so the file holds a placeholder and the topic is set only in the server's copy.

### The config's values, and a Word file's elements, ruled 2026-12-25 (R266 to R270)

Each as recommended. Read first for R266: factoryctl's configuration page, the installed
`fctest` config, and the last 15 runs of the checks on GitHub (about 5 minutes, 14 at most).
Read first for R267 to R270: part 02 § 3.1 (the engine reads a Word file itself, with the
Open XML SDK), the pipeline's extensions (`input-kinds.md`), and `docx-measurement.md`.

- **R266. The build's config values.** Accounts `m40-build` and `m40-driver`, each with its
  own home (2027-01-01: renamed `factory-build-1` and `factory-driver-1`, R999). Deploy key aliases `blazor`, `package-format`, `agents`, `provenance`. Session
  account `Consultologist-Factory`; not checked: that it can push to the four repositories.
  `max_sessions` 8, `wait_minutes` 30, `check_minutes` 60. Notifications by ntfy on the
  public server, `silent_hours` 6, with a topic the owner chooses and writes only in the
  server's copy.
- **R267. What the converter writes for a Word file's plain elements.** Bold and italic:
  `**…**` and `*…*`. Underline, strikethrough, highlight and colour: the text, with no mark.
  A link to `http`, `https` or `mailto`: a Markdown link; any other link: its text only. A
  footnote or an endnote: a Markdown footnote, numbered in the order of the text. A picture:
  a figure block holding its alt text and its caption; no text is read from the picture. A
  text box: its paragraphs, once, at the place it is anchored. A line break inside a
  paragraph: a hard line break.
- **R268. Tracked changes:** insertions are kept and deletions are left out, as the file's
  final view, and the extraction's row counts both.
- **R269. Comments** are left out, and the row counts them.
- **R270. An equation** is written on one line as characters: a fraction as `(a+b)/2`, a
  superscript with `^`, a subscript with `_`, a root as `√(…)`; any other construct as its
  characters in order.

These settle E18. Not ruled, and left to the converter plan's golden files: a floating
picture, nested lists, merged cells and content controls in a file saved by Word; the
names of the row's three new counts (insertions, deletions, comments).

### R256's sentences, list bounds, and a contradiction in the source, ruled 2026-12-25 (R271 to R276)

Each as recommended. Read first: 31's refusals for functions in `v31/sentences.json`
(S04-054, S04-062, S06-015), and part 03 § 12.

- **R271.** A `detect` or `retrieve` node inside a function is refused with: "Function '<f>' holds node '<n>', a <detect | retrieve> node; functions hold neither at specVersion 32: place it at the package's top level and pass its value in."
- **R272.** A macro with a classifier placed inside a function is refused with: "Function '<f>' places macro '<m>', which has a classifier; at specVersion 32 such a macro is placed only at the package's top level."
- **R273.** A whole snippet folder as a `call` argument is refused with: "Node '<n>' passes the whole folder snippet.<folder> to function '<f>'; at specVersion 32 a call takes one snippet: pass snippet.<folder>.<item>."
- **R274. No milestone is named for lifting R256's refusals.** They are lifted when a real
  package needs one. The agent drafts one issue saying so; it is posted on the owner's word,
  in no milestone. Not posted. (2026-12-31: posted as #1628, in Milestone 43 on the owner's
  word, R997.)
- **R275. Milestone 40 adds no bound on list operations** beyond the 1,000 expression nodes
  and the 32 levels. The operations' plan times a rule over a 200-item list, nested twice,
  on the engine's evaluator, and a bound returns to the owner only if that is slow. This
  settles E26, the last of the 95 decisions. Not read: what bounds the length of a list
  from an agent's reply or from a rows input.
- **R276. A source that contradicts itself has no rule of the engine's.** The design says in
  plain words what was measured: the classifier answers from the later, more specific
  statement and names the contradiction in its reason (8 of 8 on the stand-in). An author
  who wants `null` for a contradiction says so in the question.

The three sentences are for an author and join the sentence review of slice 6 (K46) as
ruled text.

### The shapes left to plans, ruled 2026-12-25 (R277 to R289)

Each as recommended. Read first, through a subagent: 31's `resolve.schema.json` and
`lock.schema.json` and a golden of each; 31 part 08 on `units` and the delivery row;
`RecordRowStore.cs`, `RecordBlobStore.cs` and `RecordSealer.cs`; the Web's Copy code
(`DeliverableRow31.razor`, `RunView31.razor`); and what R173 to R203, R233, R259 and R260
already rule. Found: K41 was fully ruled by M14, and K20 mostly by R233.

- **R277.** `requires.models` is shaped like `requires.agents`; `bindings` leaves
  `resolve.json`; `lock.json` keeps 31's shape; `documentVersion` is 2 in both. Not checked:
  whether the four catalogue files share one repository and tag.
- **R278.** `keptBecause` is always written on a leaf, and `null` on one that is not kept.
- **R279.** `requires.features`: 31's five with R195's spellings, and `file_inputs`,
  `extraction`, `macro_classifiers` and `always_run`.
- **R280.** The stand-in is one model entry, `standin_model`, closed weight, named by all
  five agents.
- **R281.** Gates in `resolve.json`: a reader inside a loop is one `readers` entry whose
  `needs` is the `some` rule; a generated classifier's `if` holds the macro's `if`, and its
  one reader is the placing node.
- **R282.** A node's `placements` list: 31's entry, plus `number` from 1 for each site in the
  node, and `within` as the whole chain of `{ site, number }`, outermost first, `[]` for the
  body.
- **R283.** A `units` entry gains `number`; only what was placed is listed.
- **R284.** A log entry: eight common members, one struct for each kind with the others
  `null`; a `delivery` entry is one destination with `account` `null`; `copy` and
  `copy_partial` share `copy: { textHash }`.
- **R285.** An entry's hash covers the entry in the record's canonical form, without its own
  `hash` and with `previousHash`.
- **R286.** Each entry is a row keyed by its number; a writer that finds the number taken
  reads again and retries; `GET ConsultGenerationJobs/{jobId}/Events` serves them.
- **R287.** "Download record" is a zip of `record.json`, the sealed bytes unchanged, and
  `events.json`.
- **R288.** For a whole copy the Web sends the kind and the deliverable and the Api writes
  `composedHash`; for a part the browser hashes the selection and sends only the hash.
- **R289.** A copy before the seal goes ahead; the Api answers "not sealed yet" and the page
  retries until the seal.

The examples are in part 05 § 7.8, part 07 § 7 and part 08 §§ 6, 9.3 and 12. Left to the
plans: the closed schemas for 32, the conformance cases, and the Web's code for the
selection and the retry. Not read: 31 part 07 in full; whether History shows a note as
rendered text or as Markdown source, which bears on R288.

Also read on GitHub the same day: #1485 is already in Milestone 44, so the move R116 names
is made; the design's two places that said otherwise are corrected.

### Parts and snippets recorded as macros are, ruled 2026-12-25 (R290)

The owner's own ruling, after asking what R283's gaps were for. Read first: 31 part 08's
`units` member (`sent` is `false` for a snippet placed into a macro's body, so it cannot
serve as the mark of a placement not made), and part 08 § 6.1 on macro rows.

- **R290. `units` holds one entry for every placement of a part or a snippet,** placed or
  not. Each entry gains `placed`. `resolve.json`'s `placements` list holds parts, snippets
  and macros: `units` matches its part and snippet entries one for one, in the list's
  order and with the same `site` and `number`; its macro entries are matched by the macro
  rows, not by `units`. An
  entry not placed has `placed` `false`, `hash` `null` and `sent` `false`; the reason is in
  the row's `decisions`. This changes R283, which listed only what was placed.

```json
"units": [
  { "site": "part.short_visit", "number": 1, "placed": false, "hash": null, "sent": false },
  { "site": "snippet.advice.rest", "number": 1, "placed": false, "hash": null, "sent": false },
  { "site": "part.short_visit", "number": 2, "placed": true, "hash": "sha256:5be1", "sent": true }
]
```

Counted by text match in the fixtures: the most placements in one file is 8
(`example-macros-warnings`, `nodes/summary.md`), so the longer list is far from the row's
1 MiB. **Corrected the same day, after reading part 09 § 7:** the new entries are not an "allowed
difference". The proof compares a 32 record with a 31 one only in the scaffold and in the
renames plan's two stages (R197), which end before placements are built; after that there
is no comparison with 31 (A7, R201). So R290 changes the regenerated snapshots of the
placements plan's area, listed under *Goldens to review*, and is proved once in the
engine's suite and once on dev. Not ruled: whether a deliverable's or a renderer's placements are
listed the same way; `units` is on agent rows.

### Six reads, 2026-12-25 (no ruling)

Made on the owner's word, through a subagent, read-only.

- **The catalogue files.** `agents.json`, `detectors.json`, `services.json` and `models.json`
  sit in `agents/v32/` of one repository, so under one tag; `keywords.json` is the format
  registry's (part 01 §§ 1.2 and 1.3). Part 08 § 12.4 read as if `lock.json` held each
  entry's version; a note there now says R277 stands.
- **The stand-in's model version.** The service returns `gpt-5.6-sol` and nothing more (416
  saved replies). `identity.version` cannot be filled from the reply.
- **How a note is shown.** Create shows it rendered; History shows the Markdown source; the
  Copy button copies the source on both (`RunView31.razor` 66 to 72, `DeliverableRow31.razor`
  169 to 171 and 257 to 264). So a hand selection on Create never hashes to `composedHash`.
- **A list's length.** Nothing bounds the list a list operation walks, at 31 or 32: a rows
  input has only the file limits (10 MB a file, R183), a reply has `maxItems` only if the
  author writes it, a snippet folder has the package's 512 files. R275's "1,000 nodes
  already limit" is true of a rule's size only.
- **The canonical form** is RFC 8785 (`hash-definitions.md`, line 125). Hashing an entry
  without its own `hash` is well defined; 31 keeps `recordHash` outside the document.
- **The session account.** `Consultologist-Factory` has public read only on the four
  repositories, and Write on the two test ones. Sessions push with deploy keys; the account's
  token needs Issues and Pull requests read and write, Contents and Metadata read, and the
  organisation's approval (factoryctl's server page). R266's "can push" was the wrong test.
- **Found beside them:** how a `detect` node, a `retrieve` node, a generated classifier and
  an extraction count toward instances and calls is already ruled (R137 to R140; part 05
  § 2.1). The "gap" note near R136 was written before them. The R136 re-check waits only on
  the package being rewritten at 32.

### Seven points ruled on 2026-12-25, each as recommended (R291 to R297)

Read first, through a subagent: 31's code for `units` (`RenderTurn.cs`, `RecordRows.cs`),
part 06 on what a `rendered` node and a deliverable may place, R181's extraction row, part
02 § 3.2, and the six reads above.

- **R291. R290 holds on a deliverable's row and a `rendered` node's row too,** and R282's
  `placements` list is written the same way on their entries in `resolve.json`. Only
  snippets appear there.
- **R292. The extraction row's three new counts:** `trackedDeletions` and `comments` inside
  `dropped`; `trackedInsertions` beside `figures` and `formulas`; always written, 0 for a
  file that is not a Word file.
- **R293. A picture and a floating text box** go straight after the paragraph that holds it
  or its anchor, never inside that paragraph.
- **R294. A content control** writes the text it shows; a check box writes `☒` or `☐`; a
  control still showing its placeholder writes nothing. Not checked: how the Open XML SDK
  marks a placeholder.
- **R295. A hand selection on Create is always recorded as a partial copy,** even when it
  covers the whole note; only the Copy button records a whole copy. The design says so.
- **R296. The timing of R275 also uses a rows input at the file limit,** 10 MB.
- **R297. The stand-in's `identity.version`** is the model version the deployment shows in
  Azure, read once by the other agent when the catalogue is written; a change of it is a
  new version of the entry.

Follows with no ruling: nested lists are a real list with their levels, and merged cells a
grid table (part 02 § 3.2). Not read: a table inside a table's cell; whether a snippet
placed twice in one body is decided once or twice at 32 (31 decides once for each site).

### Four more reads, 2026-12-25 (no ruling)

Made on the owner's word, through a subagent. Scratch files:
`/home/factory/Projects/M40/scratch-reads/`, outside the repository.

- **A snippet placed twice in one body.** For a macro and a part the `if` is decided once for
  the node instance (`placements.md`, "Placed more than once"). For a snippet part 06 says
  "at each placement", of two different texts, and says nothing of two placements in one
  body. 31's code decides a site once for each instance (`PlanRunner.Placements.cs`, line
  28). Put to the owner.
- **A table inside a table's cell.** Run on Markdig 0.41.3 with grid tables: a grid table's
  cell takes a list, several paragraphs, a nested grid table and a nested pipe table, and
  writes spans. A pipe table's cell is one line. The design chooses between the two by
  spans only, so a table with no span whose cell holds a list, paragraphs or a table has no
  ruled form. Put to the owner. Not checked: the PDF walker and the Web drawing a table in a
  cell.
- **The placeholder mark.** `w:showingPlcHdr` in the control's `w:sdtPr`; the SDK's class is
  `ShowingPlaceholder`, an on/off element; the shown text is in `w:sdtContent` either way
  (Microsoft Learn, the class's page). A check box is `w14:checkbox` with `checked`,
  `checkedState` and `uncheckedState`; its one shown character may be a symbol of another
  font, so the state is read from `w14:checked`.
- **A selection of a `<pre>` in Chromium** (headless, version 159, a local test page). A text
  node set by script keeps `\r\n` inside the selection, and the selection's text drops the
  last line ending. So on History a whole selection of a note that ends in a line ending
  does not hash to `composedHash`. Not checked: what the clipboard receives; Firefox and
  Safari; the Web itself.

### Four points from the reads, ruled 2026-12-25, each as recommended (R298 to R301)

- **R298. A snippet placed twice in one body** has its `if` decided once for the node
  instance, shared by its placements there, as for a macro and a part. "At each placement"
  keeps meaning each text that places it.
- **R299. A table is a grid table** when it has a span, or when any cell holds a list, more
  than one paragraph or a table. A table inside a cell is written inside that cell by the
  same rule. Not checked: that the PDF and the Web draw a table inside a cell.
- **R300. A check box** (refines R294): the engine reads its state from the file
  (`w14:checked`) and writes `☒` or `☐` itself; it does not copy the character the file
  shows.
- **R301. Every hand selection is recorded as a partial copy,** on Create and on History;
  only the Copy button records a whole copy. This changes R288, whose case "a selection
  that covers the whole text" is dropped. Not checked: what the clipboard itself receives;
  Firefox and Safari.

### How the text layer's words are put together, ruled 2026-12-25 (R302 to R306)

Each as recommended, after the measurement of N13 (`textlayer-measurement.md`).

- **R302.** Inside a paragraph, words are ordered by the service's line, then left to right.
- **R303.** Text-layer words that fall inside one word of the service are joined with no
  space; all others with one space. Measured on one case only.
- **R304.** A stretch the service calls a formula takes its characters from the text layer,
  in reading order; the row counts one formula; the service's LaTeX is not used.
- **R305.** A word broken at a line's end is left as the page has it and is not rejoined.
- **R306.** `textLayerDiffers` stays one number; the design says it is rarely 0 and is not
  a sign of a bad reading.

Not measured: real PDFs from Word, a records system or a print driver; a scan with hidden
text; rotated pages; a font with no Unicode map; a second run of each file.

### Nine points of the renames plan, ruled 2026-12-25, each as recommended (R307 to R315)

Raised by the draft of area 01's plan (`plan-02-renames.md`). Read first: R197, part 09
§§ 4, 5 and 9, `names.md` H1 and H24, R134, R195, R230 and R277.

- **R307.** Step 4 (the manifest's `title: null` becomes `""`) is in stage 1.
- **R308.** Step 37a (the dialect's id moves to `spec:32`) is in the renames plan, last in
  stage 1.
- **R309.** Step 5a (the six new reserved ids, and the rename of an id that clashes) is in
  the renames plan, stage 1. Not checked: whether a fixture uses one of the six as an id.
- **R310.** The renames plan renames the three agents' catalogue entries and adds
  `deployedName` alone. The catalogue's other new members and the end of `bindings.json`
  stay with slice 2.
- **R311.** Stage 2's closed list gains three entries: `itemLabel` `null` on a loop's row;
  `itemNameHash` and `positionName` beside `itemName`; the paths of reads moved from a
  loop's `.content` to its heading node. It widens R197.
- **R312.** `ambient_note`, the `requires.features` values and the refusal of each old name
  are built in the renames plan; the values on a record's row in slice 5. This answers Y3.
- **R313.** Under the name map a hash that covers renamed text is compared by presence
  only, from a closed list in the plan; every other hash must be equal. The list rests on
  what each hash covers, which an independent check was reading when this was ruled.
- **R314.** The record keeps 31's member names through the renames plan: storage stays 12,
  and the 32 row writer maps the new header names back onto 31's row members, until slice
  5 renames the record.
- **R315.** Both stages are one area and one pull request; stage 2 starts only when stage
  1's proof is green on the pushed head.

### Seven points from the independent check of the renames plan, ruled 2026-12-25 (R316 to R322)

Each as recommended. The check was made by a reader who did not write the draft; it read
`names.md` and part 09 in full, the hash definitions, and 31's code where the draft named
files. It reported twenty findings, six of them high. Confirmed by it: renaming `label` to
`title` moves no prompt, render or output hash; a node's hash does not cover its header;
`typeHash` and `sentFormatHash` drop `title` and `formatHash` keeps it; no withdrawn ruling
is used; none of the six reserved ids is used in a fixture.

- **R316. Stage 2's closed list gains the `outputHash` of every `for` row.** A loop row's
  `outputHash` is the hash of its `.content`, headings included (`PlanRunner.Loops.cs`, 616
  to 631), and R1 removes the heading. It widens R311.
- **R317. Step 25 leaves the renames plan** and is done in slice 2, in the plan that
  replaces the four concept nodes. It changes R197.
- **R318. Step 28's part for a folder item moves to stage 2,** with step 29. It changes R197.
- **R319. `documentVersion` is 2 in both documents from the renames plan;** `bindings` leaves
  `resolve.json` in slice 2; no further bump while 32 is a preview.
- **R320. The 32 migration report gains `names: [{ from, to, count }]`;** `options.renames`
  keeps its meaning.
- **R321. The renames plan's reader accepts only the values a 31 package could say.**
- **R322. Titles of the built-in and catalogue formats and their fields** are written by the
  builder from each id, listed in the pull request, and reviewed in slice 6.

R313's list holds once step 25 is out. Corrected in the plan with no ruling: the map is
applied to rows (`maxParallel`); the heading node's derived members are worked out as
publish does; the task order, so each task ends green; one change in the Web so a title of
`""` shows the id (H24); the missing contract files; counts and file places.

### Eleven decisions of the renames plan made rulings, 2026-12-25 (R323 to R333)

The plan (`plan-02-renames.md`) took these on its own. The owner ordered them ruled, each
as the plan states it. Read first, in 31's code and the 25 fixtures (see the next section).

- **R323. The name map is data written by hand** from the plan's table
  (`tests/V32Renames/name-map.json`), and is never produced by the rewriter it checks.
- **R324. Two scaffold tests are deleted** when the renames make them false:
  `IdenticalTo31Tests` and `Migration31To32Tests.OnlyTheManifestChanges`. The stage 1
  proof asserts all the first did, under the map.
- **R325. The rewriter is an ordered list of named steps.** Order: 3, 1, 2; 5a; stage 2's
  29, 28 for a folder item, 29b, 29a, 27, 30, which read 31's names; then 4, 6 to 24, 26,
  28, 43; 37a; then the derived members of added nodes.
- **R326. A heading node's derived members are worked out last, as publish derives them,**
  and written in 32's names. They are not copied from the loop.
- **R327. One draft sentence pattern refuses every old name and old place:**
  "'<old>' is not a member at specVersion 32: write '<new>'." One sentence id; the pairs
  come from one table. The reviewed wording is slice 6's.
- **R328. Tests copied from 31 are converted in the switch task:** by the rewriter where
  they hold a package folder, by hand where a package is written inline. Each one converted
  by hand is listed in the pull request.
- **R329. Where a `title` is `""` the id or the name is shown** (H24), in the Web's reader
  (`InputShape.cs`, three places, the whole list for the Web) and in the 32 package
  description the Api writes (five places in the copy of `V31PackageDescription.cs`: lines
  32, 36, 47, 110 and 133 at 31).
- **R330. A sentence that names a renamed member has that word changed and nothing else;**
  its id stays. This holds where the rule the sentence states still exists at 32. The
  sentences whose rule is gone are a separate point, not ruled here.
- **R331. Each stage's switch is one task.** The reader, the compiler, the runner and the
  converted tests change together; the solution does not build with half of them renamed.
- **R332. Contract files are pushed to their `m40-build` branches before the switch and
  pinned in the switch task,** so every task ends green.
- **R333. The Web's change is a task of its own between the two stages.**

### What was read for the renames plan, 2026-12-25

Two readers, in 31's source and the 25 fixtures with their hand edits laid over. Nothing
was compiled or run. The count script is `/home/factory/Projects/M40/scratch-plans/count_loops.py`.

| Fact | Basis |
|---|---|
| **41 `for` loops in the 25 fixtures:** 17 over a folder, 7 over data naming a field, 17 unnamed. In the 22 that publish: 15, 6, 14 | counted by script |
| **R163's "40 loops in 24 packages" missed one package:** the `test` fixture's root is one level down (`test/general`). The rest of R163's sentence holds for all 41: every `.content` is read, none has an `if`, two are inside another loop | counted |
| The "39 read by a deliverable" of part 09 § 4.3 could not be reproduced: 38 are read in a deliverable's own file | counted |
| 40 of the 41 are `parallel: true` with `maxParallel: null`; one is sequential | counted |
| No folder is looped by two loops naming different fields (step 29b); no loop is over another loop's `.items`; no loop is inside a function | counted |
| **An uncapped loop with an agent beneath gives publish note S04-073** in `resolve.json`'s `warnings`; with a cap, S04-072 where the product of caps passes 16. So step 10's `15` changes the notes: S04-073 goes, and S04-072 "Up to 225" appears on a data loop nested in another | read, `V31/PublishNotes.cs` 59 to 62 and 337 to 350; `ResolveCompiler.cs` 118, 136 |
| 31's runner opens every item of an uncapped loop at once; the job's ceiling of 16 agent calls holds them | read, `Run/PlanRunner.Loops.cs` 404, 428 |
| **A template's body has its own hash:** `bodyHash` on a `resolve.json` entry, `templateHash` on a deliverable's row and a render's detail; a rule has `expressionHash`, and a computed row's `inputHash` covers the rule | read, `ResolveCompiler.Entries.cs` 401; `PlanRunner.Deliverables.cs` 148 |
| Step 29a rewrites reads of a loop's `.content` in deliverables (23 of 25 fixtures) and node bodies (13), so those body hashes change at stage 2 | counted |
| Step 26 touches no fixture: no read of `input.<id>.title` or `node.<id>.title` | counted |
| Most of the plan's sixteen "source model members" are not typed members at 31: they are read by string from a JSON header. Typed: `Ret`, `Until`, `Max`, `Parallel`, `MaxParallel`, `If`, `When`, `ItemLabel`, the manifest's `Title` | read, `V31/SourceModel.cs` |
| `bindings` in `resolve.json` is `{ <format>: { generated: { agentName, agentVersion, via } } }`; `via` is read for the prompt and copied to the row's `binding` | read, `CompiledFormats.cs` 290 to 297; `AgentTurn.cs` 152; `PlanRunner.cs` 910, 927 |
| 21 of 382 sentences name a renamed member as a quoted word. Ten state a rule that 32 does not have: S04-019 to S04-023 (`maxParallel` beside a boolean), S04-028 to S04-030 and S04-004 (`itemLabel`), S04-073 (no cap) | read, `v31/sentences.json` |
| The Web reads no authored name by string; it reads row names, which stay (R314) | read |
| No in-package test snapshot holds a heading, an item name or `.content` as text | read, 13 snapshots |
| Eighteen more files hold an old name than the plan's lists gave | searched; now in the plan |

Not checked: which data loops have an agent beneath them; whether `publish.json` repeats
the warnings; whether a node's hash covers its body; whether a rule reads a loop's
`.content`; the deployed agents' definitions.

### Six points found by reading 31's code for the renames plan, ruled 2026-12-25 (R334 to R339)

Each as recommended. The facts are in the section above.

- **R334. Stage 1's closed list gains the publish notes.** In `resolve.json`'s `warnings`,
  on a loop that had no cap at 31: S04-073 is absent, and S04-072 is present where the
  product of the caps passes 16. It follows from step 10's `15` (R197), and widens R197's
  stage 1.
- **R335. Stage 2's closed list gains an eighth entry, compared by presence only:**
  `bodyHash`, `templateHash`, and a rule's `expressionHash` and `inputHash`, wherever step
  29a moved a read of a loop's `.content`. Rendered output is still compared byte for byte.
  It widens R316. Not checked: whether a rule reads a loop's `.content`.
- **R336. The ten sentences whose rule 32 does not have are removed** from
  `v32/sentences.json` in the renames plan, and their ids are never reused: S04-004,
  S04-019 to S04-023, S04-028 to S04-030 and S04-073. It completes R330.
- **R337. `resolve.json`'s `bindings` keeps 31's shape whole,** `via` included, with the
  agents' new names, until slice 2 removes it.
- **R338. The 32 reader keeps reading a member by string where 31 does.** Only the typed
  members are renamed: `Ret`, `If`, `When`, `Parallel` (now an integer, with `MaxParallel`
  gone), `ItemLabel` (gone at stage 2); `Until` and `Max` keep their names.
- **R339. Each notice the rewriter writes is one plain draft sentence by the builder,**
  listed in the pull request and reviewed in slice 6. This answers K52 for this plan.

### Eight points of the line-ending plan, ruled 2026-12-25, each as recommended (R340 to R347)

Raised by the draft of area 02's plan. Read first: R142, R197 to R203, E19, 31's code where
it writes, joins or hashes lines, and the repository's `.gitattributes` files. Not checked:
Markdig, the PDF writer and the Word writer on `\r\n` text; Durable history and Table
Storage on `\r\n`; Mermaid on a `\r\n` file.

- **R340. Area 02 keeps the renames plan's comparison with 31 for this one area,** with the
  map reading `\n` as `\r\n` in text and comparing every hash by presence. The next area
  deletes it. It narrows R197: the comparison ends after the line-ending switch is proved,
  not before it.
- **R341. Each V32 golden folder and `v32/conformance/` gets a `.gitattributes` of
  `* -text`,** so git stores their bytes untouched. The root file is `* text=auto`, which
  would store `\r\n` as `\n`.
- **R342. The packages' own repository stays as it is, with `\n`,** until the formatter's
  plan. Intake converts on arrival, so both forms give the same hashes (E19).
- **R343. A typed input's trailing white space is trimmed at 32 as the shared door does
  today,** and the hash definition says so.
- **R344. Text the engine writes outside a document uses `\r\n` too:** the email's own
  body, operator alerts and joined refusal sentences.
- **R345. `dag.mmd` is written with `\r\n`.** The plan checks that Mermaid draws it; a
  failure is a block.
- **R346. The rewriter turns a pattern's `\n` into `\r\n` only where it is plain:**
  outside a character class and with no quantifier. Any other is a hand edit with a notice.
  No fixture rule holds one.
- **R347. The rewriter's final write of every file with `\r\n` (R142) has no step number
  and no line in the report.**

### Eight points from the independent check of the line-ending plan, ruled 2026-12-25 (R348 to R355)

Each as recommended. The check was made by a reader who did not write the draft. It
reported fifteen findings, six of them high. Confirmed by it: hash definitions 8, 5 and 8
agree with R203, the scaffold plan and the contract files; 31's trees hold no raw literal,
`AppendLine` or `Environment.NewLine`, and `WriteIndented` is the one platform-dependent
site; `size` and `lines` need no code change. Not checked: Scriban, Markdig, the PDF and
Word writers, Durable history and Table Storage on `\r\n`; whether a structured reply's
hash covers its raw text or its value. Nothing was built or run.

- **R348. The comparison of R340 checks each hash, where it can.** Where both texts are
  held, 32's hash equals the hash of 31's text with its breaks converted. A hash over text
  with no line break is equal. Presence only is left for a hash whose text is not held. It
  changes R340 on this point.
- **R349. The comparison's closed list gains four offsets:** a substitution's `start` and
  `size`, and a run spot's `start` and `length`, each checked against the value worked out
  from the converted text.
- **R350. The 32 starter converts each profile field's line breaks on arrival,** as it
  does a typed input's.
- **R351. Publish refuses a lone `\n` or `\r` in any string of any package file,** and the
  rewriter turns each into `\r\n` as a mechanical step. It widens R198 from rule and
  template literals to every string.
- **R352. "Lone" in a pattern is judged on the parsed pattern.** Outside a character
  class a break is the pair `\r\n` and nothing else, and a quantifier goes on the pair as
  a group: `\r\n` and `(\r\n)+` are accepted; `\r?\n` and `\r\n+` are refused. Inside a
  class `\r` and `\n` appear together or not at all: `[^\r\n]*` is accepted; `[^\n]` and
  `[\n ]` are refused. The rewriter makes the plain rewrite only (R346); any other form,
  or a result over 200 code points, is a hand edit with a notice. It completes R198.
- **R353. Caps are counted on the stored form.** A description's 500 code points count
  each break as two; a migrated description that passes the cap is a hand edit with a
  notice. Byte bounds are counted after conversion.
- **R354. A structured reply's raw text is stored with its own line breaks converted,**
  and each string in the value parsed from it is converted too.
- **R355. Everything sent to a model uses `\n`,** format descriptions in a schema
  included. The stored copy of what was sent is in the `\r\n` form.

Corrected in the plan with no ruling: every site first goes through one constant, still
`\n`, and one later task flips it, so each task ends green (the shape of R331); the
contract tests that assert an empty `preview` block; the git attributes as the first
commit (R341); the copied tests' expected text converted in the switch task (as R328);
tasks for R344 and R345 and eight missing sites; a wider "no bare line break" test.

### Three points left by the revised line-ending plan, ruled 2026-12-25 (R356 to R358)

Each as recommended. Counted first: in the fixtures' JSON files one string holds a line
break (a snapshot's signature, which is regenerated), and no line of an array does.

- **R356. A line of an array that holds a line break is split by the rewriter** into two
  lines of the array, as a mechanical step. The joined text is the same.
- **R357. A file that passes a byte bound only in the `\r\n` form is a hand edit with a
  notice.** It completes R353.
- **R358. The two guards of 31's contract that assert an empty `preview` block are
  changed:** `tests/V31ContractsTests.cs` and the provenance repository's
  `scripts/check-v31.py` assert that the main ladders end at 7, 4 and 7 and say nothing of
  `preview`. Neither is under a frozen `v31/` folder.

### Nine points of the file-inputs plan (area 03), ruled 2026-12-25, each as recommended (R359 to R367)

Raised by the draft of area 03's plan. `milestone-size.md` splits slice 1 into four areas:
03 file inputs, `mediaTypes` and the narrowing of a named format; 04 the converter; 05 the
doors, extraction rows and the limits in the header; 06 the locale. The agent had called
area 03 "files and the converter", which was wrong. Read first: part 02, `input-kinds.md`,
`milestone-size.md`, R183, R258, R314, and 31's code for how a file reaches a run. Not read
for this round: the rulings on Word and PDF, and the email, forms and Create code, which
are areas 04 and 05's. Not checked: whether Durable's start payload carries a 20 MB file.

- **R359. Area 03 holds:** the narrowing of a named format; `source.extract` as a required
  member; file values with their store and limits; `mediaTypes`; rewriter steps 33a, 33b
  and 33c.
- **R360. Steps 31, 32, 32a, 32b and 33d** (`entry.default`, macro choices, `email_body`)
  are in area 05, with the doors that use them.
- **R361. Transcripts and the spreadsheet door** (step 34, `transcript_text`, CSV, XLSX)
  get a plan of their own after area 05. The plans are then twenty-two. No fixture has a
  `transcript` or `image` channel (counted: all 77 inputs have none).
- **R362. Area 03 adds only the origin value `file` with the file's hash,** in the member
  31's origin entry already has. Storage 13 starts in area 05, with the extraction rows. It
  changes R314's "until slice 5" to "until area 05".
- **R363. Area 03 builds publish's refusal of a file reaching an agent whose `mediaTypes`
  does not list it,** and not the sending of a file to a model. Every agent lists none
  (R183).
- **R364. An `image` input is refused at publish in area 03,** until a library that removes
  an image's EXIF data is measured and ruled. Nothing is measured.
- **R365. `extract` on a list of documents or images is refused at publish,** until a
  package needs it. This settles the point part 02 § 2.6 left.
- **R366. Reading a file's `.value` outside a prompt is allowed,** as E12 has it.
- **R367. Area 03 is one pull request.**

### Five points from the independent check of the file-inputs plan, and EXIF removal, ruled 2026-12-25 (R368 to R372)

Each as recommended. The check was made by a reader who did not write the draft: twenty
findings, nine high, nineteen of them corrections the sources decide. Confirmed by it: 25
fixtures hold 77 inputs, every `channel` null; step 33a changes 40 of them, step 33b the
other 37, step 33c none; the draft rests on no withdrawn ruling; file bytes are not in
Durable history at 31, and an upload carries no file name. EXIF removal was measured the
same day (`exif-measurement.md`). Not checked: the email and forms code; History's display
of a file value; blob lifecycle rules; whether an ICC profile can hold text that identifies
a person or a device.

- **R368. A rerun of a job that has a file is refused with a sentence in area 03,** until
  area 05 builds it. A rerun reads an input's value only, with no bytes and no extracted text.
- **R369. Create shows a file input as not fillable there and blocks Start, even when the
  input is optional,** until Milestone 41 builds the widgets. Such a package starts by the
  API and, after area 05, by email.
- **R370. The shared extractor gains a setting for each input that turns OCR off,** added
  without changing what 31 gets. An input with `ocr: false` is then never sent to the
  service.
- **R371. EXIF data is removed with Magick.NET,** limited by policy to JPEG and PNG, in
  this order: the picture is turned upright; every profile and comment is removed; a PNG's
  time stamp is removed; the colour profile is put back. Measured: nothing planted is left,
  two runs give the same bytes, and a JPEG is encoded again with a small loss. The colour
  profile is kept by the agent's judgement, since a phone photograph's colours shift
  without it.
- **R372. `image` stays refused through area 03 (R364) and is built in the plan R361
  added,** which then covers transcripts, spreadsheets and images.

Corrected in the plan with no ruling: the file's blob is keyed by account and job, so
account closure deletes it; file bytes are deleted on both retention paths, on the inputs'
clock; the starter refuses a typed object on a file input; the Web's reader gains a branch
for the two file formats; the narrowing changes the shared walkers; missing files and the
`resolve` schema; no lock pin (R277); a Word file is opened within size bounds at intake;
three direct tests kept when the comparison is deleted; the orphan sweep's rule and schedule.

### What `resolve.json` writes for a narrowed reference, ruled 2026-12-25 (R373)

As recommended. Read first: 31's compiler writes a `propertyOrder` beside any `properties`
it meets (`V31/CompiledFormats.cs`, 240 to 241), which on a narrowing would name
`media_type` alone.

- **R373. `resolve.json` holds a narrowed reference as the author wrote it,** with
  `propertyOrder` taken from the base format, and the base format expanded beside it as 31
  expands any named format.

### Twelve points of the converter plan (area 04), ruled 2026-12-25, each as recommended (R374 to R385)

Raised by the draft of area 04's plan. Read first: part 02 § 3, the three measurement
notes, R160, R267 to R270, R292 to R294, R299, R300, R302 to R306, R362, R370, 31's
extraction code, and Microsoft Learn for the two client libraries. Not checked: the
service's limits and prices; real PDFs and files saved by Word. Parts 04 and 09 were
searched for the draft, not read in full.

| Fact | Basis |
|---|---|
| `Azure.AI.ContentUnderstanding` 1.1.0 takes a `processingLocation` on each analysis and has `DeleteResult` | read, Microsoft Learn |
| `Azure.AI.DocumentIntelligence` 1.0.0 has `DeleteAnalyzeResult`; the service keeps input and result for 24 hours unless deleted | read, Microsoft Learn |
| 31's origin entry has `Converter`, always `null`, and `PageCount` | read, `ExtractionSteps.cs` |
| The service's result gives a paragraph a role and no heading level; the level is in the service's Markdown at the paragraph's span | read, eight saved results |
| On a scan a level-3 heading once came back as level 5 | measured earlier, once |

- **R374. Until area 05, area 04 fills only the origin's `Converter` and `PageCount`.** The
  other counts are worked out and tested, and recorded from area 05 (R362).
- **R375. The converter's two routes are named `consultologist-docx` and
  `consultologist-layout`,** each with a whole-number version in `constants.json`.
- **R376. The engine calls the service through `Azure.AI.ContentUnderstanding` 1.1.0,** not
  plain HTTP.
- **R377. Area 04 builds a 32 Markdown pipeline with grid tables for checking the
  converter's output only.** Drawing grid tables in a PDF, and using the pipeline for 32's
  documents, are area 17's.
- **R378. The delete of a result after reading is added to the shared OCR client for every
  spec version,** not 32 alone. It is a change to shared code.
- **R379. A heading's level is read from the `#` marks in the service's Markdown at the
  paragraph's span,** and never guessed from the text.
- **R380. The planning agent makes the recorded service answers,** from fictional files,
  and keeps them in the planning folder for the plan's first task to copy.
- **R381. The confidence gate does not apply to a PDF with a text layer.**
- **R382. A PDF with some scanned pages on an input with `ocr: false` is refused.**
- **R383. Area 04 builds this part of part 02 § 2.7:** on an input that extracts Markdown,
  a text file is taken as typed text and an HTML file is refused.
- **R384. Area 04 is two pull requests, each with its own plan:** the writer and the Word
  route first, then the service route. The plans are then twenty-three. The second area's
  id is not chosen; not checked: what form of id factoryctl accepts.
- **R385. The converter keeps the heading level the service gives on a scan.** The question
  is asked again once the recordings show how often it is wrong.

### Thirteen points from the independent check of the converter plan, ruled 2026-12-25 (R386 to R398)

Each as recommended. The check was made by a reader who did not write the draft:
thirty-three findings, ten high, twenty of them corrections the sources decide. Confirmed
by it: the measurement scripts used `prebuilt-layout`, API `2025-11-01` and `geography`;
the eight recordings hold no host name, key or patient text; a heading's span starts at
its `#` marks, so R379 works; nothing in area 04 needs area 05; `effectiveInputHash` stays
8. Not checked: the client library's own dependencies; how the Open XML SDK treats a DTD;
whether PdfPig can tell invisible text from visible. The reviewer made no outside call.

| Fact | Basis |
|---|---|
| The format library is referenced by the Web, so the Word and PDF readers must sit in the Api | read, `Consultologist.Web.csproj` 24 |
| A real Word file holds a text box twice, once as a fallback | read |
| 31's escape puts a backslash before all 32 punctuation marks | read, `V31/Templates/MarkdownEscape.cs` 44 |
| 31 leaves out a field's instruction and hidden text, and keeps headers for the letterhead | read, `Documents/DocxDocumentExtractor.cs` 91 to 97, 210, 221 |
| 31 logs the exception object, whose message carries the service's response body | read, `AzureDocumentIntelligenceOcr.cs` 106, 111 |

- **R386. A raised run is written between `^` marks** (`10^9^/L`), which the pipeline draws
  as superscript. A lowered run is written as plain text. It adds to R267.
- **R387. A table's header row.** In a pipe table the first row is always the header. In a
  grid table only a row Word or the service marks as a header is one.
- **R388. A table with a cell that holds a line break or a picture becomes a grid table.**
  It widens R299.
- **R389. Fields.** The shown result is written, never the instruction. A hyperlink field
  follows R267's link rule. Page numbers are dropped and counted. A table of contents keeps
  its entries without page numbers. An old-style form check box writes `☒` or `☐`, as R300.
- **R390. A run in a symbol font is mapped to Unicode by a fixed table.** A character not
  in the table is written as U+FFFD and counted.
- **R391. Lists.** A list is nested by its level, starts at the number Word works out, and
  is written in decimal only. Heading numbers are not written.
- **R392. A heading is found by its outline level,** followed through the style it is based
  on, not by a style's name. The Title style is `#`. Levels 7 to 9 are plain paragraphs.
- **R393. SmartArt, a chart and an embedded object are each a figure block with its alt
  text.** A file built from sub-documents or inserted chunks is refused.
- **R394. Headers and footers stay dropped and counted** (part 02 § 3.2), confirmed
  knowing that 31 kept headers for the letterhead.
- **R395. The writer escapes a character only where it would otherwise start Markdown at
  that place,** proved by a test that writes random text and reads it back under both
  pipelines. A character the test cannot prove safe is escaped. It does not use 31's full
  escape. The reviewer recommended the full escape; the agent recommended against it,
  since a model would receive `7\.1 \%` and quotes would not be found in such a source.
- **R396. A service error in the 400 range about the file itself is a refusal of the
  file.** Sign-in errors, rate limits, server errors and timeouts are "the service is
  unavailable".
- **R397. Three cases of the text layer.** A text-layer word in none of the service's
  boxes: the file is refused with a sentence, and the question is asked again after real
  PDFs. A PDF with text pages and scanned pages on `ocr: true`: the confidence gate applies
  to the scanned pages only. A scan with invisible text over the image is treated as a
  scan, if PdfPig can tell; not checked.
- **R398. The client stops when the service answers with an API version other than the
  pinned one,** and the owner runs the live check on dev before each release that touches
  the converter.

Corrected in the plan with no ruling: the cut between the two pull requests; the readers
in the Api; the text box read once; positions converted between the service's and PdfPig's
units; the result deleted in every ending, a timeout included; logs holding status and
error code only; a scan on `ocr: false` decided before any request (R370); bounds on
nesting and size; `textLayerDiffers` defined; hidden text left out and tracked moves as
R268.

### Three points left by the revised converter plans, ruled 2026-12-25 (R399 to R401)

Each as recommended.

- **R399. A symbol not in the table is counted in `symbols`, inside `dropped`.** It
  completes R390, beside R292's members.
- **R400. Area 04 also fills the origin's OCR member** that 31 already has, on the Markdown
  route: the service and `prebuilt-layout/2025-11-01`. It widens R374.
- **R401. The shared OCR client's log lines hold the status and the error code only,** for
  every spec version, and no longer the exception object, whose message carries the
  service's response body. It is a change to shared code, beside R378.

### Heading levels from the service, ruled again 2026-12-25 (R402)

R385 said to bring this back once the recordings were made. As recommended.

**Measured first** (`converter-recordings/README.md`): in the eight new fictional files, 3
of 12 headings came back with the wrong level, all after page one: a scanned page's level 1
as level 2, and two level-2 headings on later pages as level 1. Every heading on a first
page was right, and every heading's text was right. One day, one run of each file counted.

- **R402. The converter keeps the heading level the service gives,** and the design says
  plainly that a level after page one is not reliable. No level is worked out from font
  sizes, and headings are not flattened. It confirms R385.

Also shown by the recordings, with no ruling needed: the service returns no character
outside the Basic Multilingual Plane; an image file's positions are in pixels; nothing in
an answer says which page was read by OCR; word confidences are low even on a perfect text
layer, which supports R381; PdfPig 0.1.15 gives a letter's rendering mode and a page's
rotation.

### Eleven points of the plan for area 05, ruled 2026-12-25, each as recommended (R403 to R413)

Raised by the draft of area 05's plan: the email and forms doors, the extraction rows and
the start of storage 13. Read first: part 08, parts 02 and 07 on the doors, part 09 § 4,
P13, P26, P36, P37, R96, R152, R181, R183, R205, R206, R292, R306, R312, R360, R362, R368,
R369, R374, R399, R400, and 31's email, forms, rerun and record code. Counted: 25 fixtures
hold 77 inputs; 14 are optional booleans, in 8 packages; 25 inputs are named
`consult_draft`, 24 of them text; none has a `form` channel. Not checked: whether the Web's
31 views open a record with a section they do not know; how Create treats an untouched
required boolean; the forms code beyond its entry points.

**Storage 13 across areas.** Area 05 adds the number 13, the `extractions` section with
every count, the trimmed input entry, the origins `email_body` and `default`, and eight
file limits. Names and kept values are area 15's, the log and release area 16's, delivery
rows area 17's. It is one storage 13 changing in place; dev records are deleted after each
such area (P37).

- **R403. Area 05 is two pull requests, each with its own plan:** the record first, then
  the package and the doors. The plans are then twenty-four.
- **R404. Area 05 makes Create show an input's `entry.default`.** Not verified: that a
  macro choice whose default is `true` would otherwise be sent as `false`.
  (**Corrected the same day:** that claim is false. Create blocks Start on an untouched
  required boolean and never sends `false` for it, `Consults.razor` 4162. The ruling
  stands on another ground: without it a clinician must pick every migrated choice by
  hand. Six fixture inputs become required, four with default `true` and two `false`.)
- **R405. The origin `form_response` is built in area 05,** with the two members the
  origin already has. Nothing of it is left for area 17.
- **R406. New origin values are written in snake_case from the start** (`email_body`,
  `default`, `form_response`). `previous-run` is renamed in area 15 with the other record
  values (R312).
- **R407. `equalsDefault` and an input's `leaves` wait for area 15.**
- **R408. The limit `imagePixels` is not written until the plan for images.**
- **R409. `jobAgentCalls` is renamed `jobCalls` in area 08,** which first counts a call
  that is not to an agent.
- **R410. A rerun whose source files are gone is refused with a sentence** that says the
  files were deleted and the job must be started again. It narrows P26 until Milestone 41.
- **R411. Where two files in an email name one input, the sender is told how many files
  named it and the input's id,** and never a file's name (R96). This settles the point
  part 02 § 6.3 left.
- **R412. Area 05 builds nothing for a file on Create** (R183, R369). Its title is "the
  doors for a file (email, forms) and the extraction rows".
- **R413. A list input named `consult_draft` gets no channel and a notice** from the
  rewriter, as part 02 § 2.5 has it.

### Five points from the independent check of the plan for area 05, ruled 2026-12-25 (R414 to R418)

Each as recommended. The check was made by a reader who did not write the draft: thirteen
findings, three high, nine of them corrections the sources decide. Confirmed by it: the
row's members match R181, R205, R292, R306 and R399; no new row member holds free text, a
file's name, a caption or a service message; the Web's views open a storage 13 record
(every test is "12 or more", and an unknown section is dropped without an error);
retention, closure and the sweep pass at 13; no email refusal or log line holds a file's
name today. Not checked: anything under V32; a job in flight across a deploy; how Graph
hands over signed or encrypted mail. It also found R404's ground false, corrected above.

- **R414. The shared OCR result gains an optional list of confidences for each page,**
  filled for every spec version, so the plain-text OCR route can record them. It is a
  change to shared code.
- **R415. A rerun of a job that has a file copies the files, checks each copy's hash, and
  records the input as `file` again.** A `document` input is read again and gets a new
  extraction row. A copy that fails is deleted and the rerun refused. A rerun of a rerun
  copies from its own files. It changes R212 for a file; for every other input R212 stands.
- **R416. A questionnaire sent as a file, with no form ids, has the origin
  `form_response`** with empty ids and the file's hash. What a 31 job records is not changed.
- **R417. The email door ignores a closed list of attachment kinds, decided from the bytes
  and not the name:** a signature file, a calendar invite and a contact card. A logo not
  marked inline is an image and stays refused until the images plan. It narrows R54. Not
  checked: how Graph hands over signed mail.
- **R418. A message with more than twenty attachments is refused with a sentence.** Today
  the ones past the twentieth are dropped silently.

Corrected in the plan with no ruling: the storage number and the header are written in
shared code, with arms for 32 and a 31 header pinned byte for byte; the first pull request
builds the record's shape for all three new origins and the second only supplies values;
`extractions` is an array ordered by input and element; a door's origins reach the starter
by a server-side member; the email reader passes on the package it resolved; Create's
files and the order of its task; `image` refused a default; step 33d before step 34.

### Five points left by the revised plans for area 05, ruled 2026-12-25 (R419 to R423)

Each as recommended. Before them the owner asked what the other answers to R416 were
(`typed`, `document`, or a fourth value such as `form_file`) and kept R416 as ruled.

- **R419. A form's two ids are written in the record as `sourceFormId` and
  `sourceResponseId`,** the names 31's code already uses.
- **R420. The refusal of more than twenty attachments (R418) holds for a 32 package only.**
  A 31 pin is left as it is, and still drops the ones past the twentieth silently.
- **R421. Both kinds of signature file are ignored by the email door (R417):** the S/MIME
  one and the PGP one.
- **R422. The shared list of storage versions gains 13.** The builder stops if a reader of
  the list breaks. Not read: what reads the list.
- **R423. The email reader passes on the package it resolved, for every version,** so a pin
  cannot move between the reader's look and the start. A test pins that an unmoved pin
  starts as today. It is a change to shared code.

### Thirteen points of the locale plan (area 06), ruled 2026-12-25, each as recommended (R424 to R436)

Raised by the draft of area 06's plan. Read first: every ruling on the locale (R55, R148,
R165, R200, R210, R245, R277), part 02's section on it, part 09 § 4 (steps 5 and 60a), and
31's code where a date is formatted. Not checked: another ICU version's values; the
Function App's culture and ICU; the full list of pattern letters Scriban formats through
a culture. Parts 03, 06 and 08 were read at the sections named, not in full.

| Fact | Basis |
|---|---|
| The dialect has seven built-ins and one of them formats: `date.to_string`. None formats a number | read, `V31/Templates/DialectRules.cs` 43 to 46 |
| The fixtures hold three `date.to_string` calls, all `"%d %b %Y"`, in two packages | counted |
| That pattern gives the same bytes under `en-CA` as under no culture. No fixture's output changes when raised to 32 | measured, .NET 10, ICU 78.2, Scriban 7.2.5 |
| Ten pattern letters differ between cultures, `%x`, `%X`, `%p` and `fr-CA`'s names among them | measured |
| Month names come from the machine's ICU; the process sets no culture | read |
| 13 fixtures hold a stored test, 12 with an empty `run` | counted |

- **R424. The names and patterns of each locale are two data files in the contract,** and
  the engine builds its culture from them. The output does not depend on the machine's ICU.
- **R425. All ten pattern letters measured to differ follow the locale,** served from the
  data file. None is refused.
- **R426. Changing a text's case never follows the locale.**
- **R427. Area 06 adds the account's locale setting and a small card on the Profile page**
  to set it.
- **R428. Publish says a package needs a locale in `needs.locale`,** beside `needs.profile`.
- **R429. Area 06 builds nothing for number formats.** No built-in formats a number.
- **R430. A body that formats a date in the locale counts as reading `run.locale`,** so the
  record's header names the locale used. It settles what R165 covers.
- **R431. `lock.json` gains no member for the locale.** The data files sit under the
  contract tag the lock pins; `culture` keeps its value and its description changes.
- **R432. The dialect's version stays as it is in area 06** and changes in area 14 (R148).
- **R433. A rerun's locale is worked out again when the rerun starts,** as the run's date is.
- **R434. Publish refuses a test that names a locale other than the one its manifest
  fixes.**
- **R435. A body that formats in the locale depends on the run only where the manifest
  leaves the locale open (`null`).** Not read: the code that derives this mark.
- **R436. Rewriter steps 5 and 60a each write one report line with its count.**

### Five points from the independent check of the locale plan, ruled 2026-12-25 (R437 to R441)

Each as recommended. The check was made by a reader who did not write the draft: fourteen
findings, four high, nine of them corrections the sources decide. It ran a script under
three machine settings (`LANG=C.UTF-8`; globalization invariant mode; `fr-FR` with the
Toronto time zone), on .NET 10.0.116 and Scriban 7.2.5
(`/home/factory/Projects/M40/scratch-locale-review/`). Confirmed by it: no fixture's output
changes when raised; rules and the two 31 trees format without a culture; a pattern must be
a string literal, so publish can read every pattern; `run.date` is the start instant in the
account's zone, untouched by the locale. Not checked: the PDF and Word writers and the
email's text beyond a search; how Create sends a date input; another ICU version.

| Fact | Basis |
|---|---|
| The letters whose bytes differ under the two locales are twelve: `%a %A %b %B %h %c %p %P %r %x %X %D` | run |
| `%R` and `%T` read the time separator, and `%U` and `%W` the week rule | run |
| `%Z` and `%s` follow the machine's time zone | run |
| `%c` reads the abbreviated genitive month names, which the draft's data file lacked | run |
| Scriban's own number writing under a real `fr-CA` context gives `3,5` | run |
| All three fixture date calls stand in prompts sent to a model | read |

- **R437. Twelve pattern letters follow the locale:** `%a %A %b %B %h %c %p %P %r %x %X
  %D`. `%R`, `%T`, `%U` and `%W` are the same for every locale: the data file holds no time
  separator and no week rule. It amends R425, which said ten.
- **R438. A body that formats in the locale, where the manifest leaves the locale open, is
  marked as depending on the run without becoming a run spot.** The mark feeds lineage
  only, so a line that reads an input and formats its date is not refused. It says how
  R435 is built.
- **R439. `needs.locale` is true only where the manifest leaves the locale open and the
  package uses it.** A separate derived fact, "uses the locale", decides whether the header
  records one (R430). It refines R428.
- **R440. Rewriter step 5 reports, with a notice, each `date.to_string` call whose pattern
  holds `%x`, `%X`, `%p`, `%P`, `%r` or `%D`,** since its output changes under `en-CA`. No
  fixture has one.
- **R441. Publish refuses `%Z` and `%s` in a date pattern at 32,** since both follow the
  machine's time zone. A 31 package using either gets a hand-edit notice. Not run: whether
  a date-time with an offset is shifted to local time before `%H`; the builder checks it
  and stops if so.

Corrected in the plan with no ruling: the data files gain the genitive month names; the
template context stays invariant and the culture goes only to the date formatter; the
statement that the locale reaches no model is withdrawn (with the locale left open, a
prompt's text and its node's hash follow the account's locale; `effectiveInputHash` does
not hold the locale); how "reads the locale" is carried; the data files embedded in the
format library at the switch; both data files printed in full; the lock schema's
description of `culture` (R431); the Web's key holder for the Profile card.

### Two points left by the revised locale plan, ruled 2026-12-25 (R442 and R443)

Each as recommended. Measured while revising: every `en-CA` name list equals the one used
when no culture is set, for all twelve months in both forms and all seven days.

- **R442. `en-CA`'s long time pattern is written with an ordinary space before the
  mark** (`h:mm:ss tt`), not the narrow no-break space (U+202F) the source data has. The
  data file then differs from the source in that one character, and the plan says so. Not
  checked: whether the PDF's font has U+202F.
- **R443. "Formats in the locale" is `formatsInLocale` in `resolve.json`,** a boolean at
  the top level, always written. It names the fact R439 ruled.

### Eighteen points of the plan for transcripts, spreadsheets and images, ruled 2026-12-25, each as recommended (R444 to R461)

Raised by the draft of the last plan of slice 1. Read first: part 02, `input-kinds.md`,
R14, R113, R150, R183, R206, R275, R296, R361, R363, R364, R366, R369, R371, R372, R408,
R417, and 31's extraction code. The format is named `transcript`; `transcript_text` is the
operation that turns one into text. Not checked: Magick.NET's native library on the
Function App and its peak memory; any CSV library; the service's own limit on a picture's
size. `layout-model.md`, `patient-data.md`, `triage.md` and `formats.md` were searched for
the draft, not read in full.

| Fact | Basis |
|---|---|
| 31 has no CSV or XLSX reader | read, `Documents/DocumentExtraction.cs` 226 to 238 |
| 31 joins a turn over several cues with one space | read, `TranscriptTurns.cs` 314 |
| The shared speech-to-text result holds a speaker and a text for each cue, and no times | read, `ISpeechToText.cs` |
| At 31 a transcript input on Create is a text box with a file drop | read, `Consults.razor` 5289 to 5362 |
| No fixture has a transcript input | read, R150 |

- **R444. The plan comes after area 06 and before area 07.**
- **R445. It is three pull requests, each with its own plan:** transcripts, spreadsheets,
  images. The plans are then twenty-six.
- **R446. Subtitle files are read with libse 5.4.0,** the version measured.
- **R447. A turn spread over several cues is joined with one space,** as 31 does.
- **R448. A transcript's character count is the sum of its turns' texts.**
- **R449. The shared speech-to-text result gains optional start and end times for each
  cue,** for every spec version. It is a change to shared code.
- **R450. The extraction row's text hash for a transcript or a rows file is the hash of the
  value's canonical JSON.**
- **R451. The CSV library is chosen after the agent measures three candidates** on
  fictional files: CsvHelper, Sep and Sylvan.Data.Csv.
- **R452. A cell is a number where it fits JSON's number form, `true` or `false` for those
  words, a date for `YYYY-MM-DD`, and text otherwise.** It settles what R113 left.
- **R453. A workbook is refused where it holds merged cells, an error cell, a formula with
  no stored value, macros, the old `.xls` kind, or a hidden second sheet.** A formula with
  a stored value gives that value.
- **R454. A CSV file's separator is a comma only; a byte-order mark is accepted; rows of
  unequal length are refused.**
- **R455. Only a rows file's size is limited for now.** Row and column limits are asked
  again once R296's timing is done.
- **R456. An image's stored hash stays `fileSha256`, with a new `uploadedSha256` beside
  it.**
- **R457. The pixel limit's number is set after the agent measures Magick.NET's memory** on
  large fictional images.
- **R458. Sending a picture to a model stays unbuilt in this plan** (R183, R363). A package
  can accept an image, store it cleaned and read its text by OCR; it cannot show it to a
  model in Milestone 40.
- **R459. A logo attached to an email gets no special rule.**
- **R460. Create uses the file drop it already has for a transcript input and a rows
  input.** Proper widgets are Milestone 41's. This differs from R369, which blocks Start
  for a document or an image input.
- **R461. An image with more than one frame is refused.**

### Fourteen points on transcripts, spreadsheets and images, after two measurements and an independent check, ruled 2026-12-25 (R462 to R475)

Each as recommended. Measured first: three CSV libraries (`csv-measurement.md`) and
Magick.NET's memory on large images (`exif-measurement.md`, the section added the same
day). The check was made by a reader who did not write the draft: twenty-six findings,
eleven high, twelve of them corrections the sources decide. Not checked: Flex Consumption's
limit on package size; the email intake code; encodings other than UTF-8 for CSV; a hostile
CSV or image made to exhaust memory.

| Fact | Basis |
|---|---|
| Only CsvHelper 34.1.0, with strict options, refuses a quote never closed, a quote inside an unquoted field, text after a closing quote, and rows of unequal length. It removes a `sep=` first line whatever the options. Version 34 is a new major with a new interface | measured |
| Magick.NET needs about 10 MB for each million pixels: 510 MB at 50 million. A picture's size is read in about 70 ms without decoding. A memory limit set too low changes the output's bytes | measured |
| The single-platform package `Magick.NET-Q8-x64` 15.1.2 gives the same bytes as the one measured, and ships three native libraries, 103 MB in all | measured after the round |
| libse 5.4.0 depends on SkiaSharp 3.119.4 and UTF.Unknown 2.8.0 (MPL 1.1) | read |
| At 31 `channel: transcript` is allowed on any text input or list of text; no fixture uses it, three conformance packages do | read and counted |
| Excel stores `0412345678` typed in an ordinary cell as the number 412345678, and its CSV writes `TRUE` and `FALSE` | read |
| Typed rows are capped at 256 elements and 4,096 values | read, `ConsultGenerationTransport.cs` 53 to 57 |
| The worker has 2,048 MB and four parsing slots | read, `docs/CONFIGURATION.md` 520 |

- **R462. CSV files are read with CsvHelper 34.1.0 and its strict options.** The engine's
  own check refuses a `sep=` first line before the library sees the file. A test pins the
  library's behaviour on each case measured. It answers R451.
- **R463. The pixel limit is 50 million pixels,** checked before decoding. Images are
  cleaned one at a time, and Magick's memory limit is 1 GiB, well above what the limit
  needs. It answers R457 and gives `imagePixels` its number (R206, R408).
- **R464. Of libse's dependencies, UTF.Unknown is accepted and SkiaSharp's native files
  are left out of the build,** with a test that subtitle parsing works without them. Not
  checked: that it does; a failure stops the builder.
- **R465. Rewriter step 34 converts only a plain-text `transcript` input.** A list or a
  `markdown_block` input gets a hand-edit notice.
- **R466. Audio's confidence gate is recorded in the extraction row's `gateMinPercent`,**
  the member OCR's gate uses.
- **R467. Blank lines in a typed transcript are dropped.**
- **R468. In a workbook, for a column declared as text:** a numeric cell in ordinary format
  is taken as its stored digits; a numeric cell with any other number format is refused
  with a sentence that says to format the column as Text.
- **R469. `TRUE` and `FALSE` are accepted in any letter case.** It adjusts R452.
- **R470. A date-styled cell under a number column is refused.**
- **R471. Rows from a file have the caps of typed rows, 256 rows and 4,096 values,** until
  R296's timing is done. It changes R455.
- **R472. A sheet with an active filter or hidden rows is refused.** It adds to R453.
- **R473. Publish refuses a row format with a nested object or list** for an input that
  takes a spreadsheet.
- **R474. The build uses `Magick.NET-Q8-x64`.** A 16-bit picture is stored at 8 bits, and
  the design says so. It refines R371.
- **R475. On Create, a 32 transcript input shows 31's text box with its file drop,**
  sending the file itself and skipping the shared preview; a rows input gets the same
  drop. It is a Web change for 32 only, with a test that a 31 package is drawn as before.
  It says how R460 is built.

Corrected in the plans with no ruling: the merge order is fixed (transcripts, spreadsheets,
images), each with its own contracts task; a column's declared type decides a cell's form,
so a text column keeps a CSV's leading zeros; the image policy is set once inside the
intake, with no temporary files; more than one frame is found from the file's bytes;
fixture images are committed with each stored hash pinned; the audio route is designed;
the new readers run under the parse gate and its 20-second clock; an empty subtitle file
is refused, as at 31.

### Three points left by the revised plans for transcripts, spreadsheets and images, ruled 2026-12-25 (R476 to R478)

Each as recommended. Closed by reading, with no ruling: an audio file on a plain text
input is refused at 32, since part 02 § 2.7 says audio fills a `transcript` input and names
no other kind.

- **R476. A cleaned JPEG is written at quality 90,** fixed. It is what was measured, and
  what the pinned stored hashes rest on.
- **R477. A rerun carries over the earlier job's `uploadedSha256`,** since it copies the
  cleaned file and never sees the upload.
- **R478. Comments, pictures and charts on a sheet are left unread,** and the sheet is
  still accepted.

### Fourteen points of the plan for area 07, the catalogues and `using`, ruled 2026-12-25, each as recommended (R479 to R492)

Raised by the draft of area 07's plan, which opens slice 2. Read first: part 04, part 08
§ 12, part 09 § 4 (steps 35 to 46), P25, P33, R29, R56, R71, R72, R82, R134, R176, R177,
R183, R226, R230, R236, R249, R277 to R282, R297, R310, R319, R337, R362, and 31's
catalogue files and code. Not checked: whether any hash besides the three package hashes
covers an agent's name or version; what the Web reads from a row's binding; whether the
deployed versions are still 48 and 1. `producers.md` rounds 1 to 9, `formats.md`,
`names.md` and `package-questions.md` were read through the design's citations, not in full.

| Fact | Basis |
|---|---|
| The 25 fixtures hold 120 agent nodes, all `generated`. Step 39 writes `text_writer` on 75, `concept_extraction` on 22, `custom_json` on 14, `judgement` on 9, `classification` on none | counted by script |
| At 31 `via` is `format` or `custom`; `custom` makes the prompt end with the format's schema | read, `V31/Templates/AgentTurn.cs` 77 to 78 |
| An entry's version is the agent's version in the model service: 48 for the text writer, 1 for the others | read, `agents/v31/bindings.json` |
| The `concept_extraction` entry declares the format `concept_list` | read |

- **R479. Step 36 is built in area 07's first pull request. Steps 35, 35a and 35b are its
  second pull request.** (**Corrected the same day, R493:** as first written this ruling
  described the steps the wrong way round. Step 36 is the one `markdown` format with a
  layout mark; steps 35, 35a and 35b are "a format is always named". The numbers stand.)
- **R480. The catalogue's entries list `generated` alone in area 07.** Area 09 adds
  `quoted` when it builds the check.
- **R481. Step 41 is area 09's and step 46 is area 11's.**
- **R482. `prompt.format` is area 14's.**
- **R483. The catalogue files for detectors and services are area 08's.**
- **R484. Area 07 drops the row's `binding` and adds `model`,** the final shape of R176
  and R177. Storage 13 changes in place, as under R362.
- **R485. The row holds the model name the service's reply gives,** recorded and never
  compared. Not read: the reply's shape.
- **R486. The run learns that a prompt must end with the format's schema by asking the
  pinned catalogue entry.** No member is added to the node. It replaces `via`.
- **R487. An agent's definition hash is the SHA-256 of its definition file's bytes.**
- **R488. The model setting is `Models__<entry name>__Version`, with no default.** A host
  without it refuses to start a 32 job.
- **R489. The five entries keep the versions they have, 48 and 1.** It settles how P33's
  "written fresh" is read.
- **R490. A retry number in a catalogue entry is refused** until the area that honours one.
- **R491. The `concept_extraction` entry declares `concept_list`.** R236's wording, "the
  format of its name", is corrected.
- **R492. Area 07 is two pull requests, each with its own plan:** the catalogues, `using`
  and step 36; then steps 35, 35a and 35b. The plans are then twenty-seven. (Its
  description is corrected by R493.)

### Five points from the independent check of the plan for area 07, ruled 2026-12-25 (R493 to R497)

Each as recommended. The check was made by a reader who did not write the draft: fourteen
findings, four high, ten of them corrections the sources decide. It found that the agent
had described steps 35 and 36 the wrong way round in R479 and R492; both are corrected in
place. Confirmed by it: step 39's counts; removing `via` leaves every fixture's prompt the
same bytes, under the rule stated below; no row hash covers an agent's name or version;
startup calls no model service; the only Web view that reads a row's `binding` does so
conditionally. Not checked: what the service's reply names as its model; whether the
deployed versions are still 48 and 1. No build or test was run.

| Fact | Basis |
|---|---|
| Step 36 rewrites 346 format references in the 25 fixtures; `markdown_inline` has no use | counted by the reviewer |
| Step 35 turns 74 inline formats into names: 33 inputs and 41 loops. Steps 35a and 35b touch nothing in the fixtures | counted |
| Neither step changes what a model is sent | read |
| 31 checks every held version of an agent against one definition file, named after the deployed agent and shared with 31 | read, `V31AgentsCatalogue.cs` 69 to 70, 104 to 112 |
| The reply's model string is returned and then dropped | read, `Agents/AgentSectionGenerator.cs` 132 to 151, 300 to 314 |

- **R493. The split of area 07 follows the step numbers.** The first pull request holds
  the catalogues, `using` and step 36, the one `markdown` format with a layout mark. The
  second holds steps 35, 35a and 35b, a format always named. It corrects the descriptions
  in R479 and R492.
- **R494. Each version of an agent has its own definition file,** under the 32 catalogue's
  folder. The definition hash (R487) then holds for every version, and a new version
  cannot break 31's own check.
- **R495. Where a package's model version is not the one the host runs, publish adds a
  note and still publishes.**
- **R496. The stand-in model's entry has version 1 and a title written by the builder.**
  Its identity name and version are given by the owner once the other agent has read the
  deployment (R297); until then the plan carries a marked placeholder that stops the
  builder.
- **R497. Step 35 makes one format file for each distinct shape in a package,** named after
  the first input or loop that holds it, with a notice listing every holder. A format's
  type hash keeps covering its shape only, so naming a shape moves no type hash.

Corrected in the plans with no ruling: tasks for step 36 written from the reviewer's
inventory; the new catalogue loader used on test copies until the switch; the code the
row's `model` needs; R486's rule written down (the prompt ends with the schema exactly
when the pinned entry does not list the node's format), with a test that every fixture's
prompt bytes are unchanged; missing files and the right repository for the schemas; a
malformed model setting refused at a job's start without showing its value; a check for
R490.

### Five points from the second check of area 07's plans, ruled 2026-12-25 (R498 to R502)

Each as recommended. The revision gave two plans; the tasks for step 36 and the whole of
the plan for steps 35 to 35b were new, so a second independent reader checked them: twelve
findings, three high, eleven of them corrections the sources decide. Its own script
confirmed the counts: 346 Markdown references; 74 inline formats (33 inputs, 41 loops) in
46 distinct shapes; no union and no check loop. Confirmed by reading: naming a shape moves
no type hash, since the type form drops the title (`V31/FormatTypes.cs`, 503 to 508), so
R497 holds; a bare `markdown` is refused, with no default layout (part 02 § 1.5); two
formats of one shape and two names are compared by name (`formats.md`, #1426; part 02
§ 1.1), which settles one of the revision's four open points. No build or test was run.

| Fact | Basis |
|---|---|
| 31 compares a loop's declared format with the one worked out from its body and never opens a name, so step 35 as drafted would make every loop fail publish | read, `V31/SourceTypes.Nodes.cs` 187 to 192 |
| A list input given a name would not be seen as a list at a job's start | read, `V31JobStarter.cs` 303 to 307 |
| Under "named after its first holder", five loops' format would be named `prior_notes` in one fixture, after an input | counted |
| 55 of the 74 inline formats are lists of block Markdown or plain text | counted |
| A function finds its own formats, then only the package formats it lists | read, `V31/FormatSet.cs` 87 to 140 |

- **R498. A worked-out, unnamed type fits a named format when it fits that file's shape,
  opened one level.** Two names fit only when they are the same name.
- **R499. A list of a named format is named after what it holds,** such as
  `markdown_block_list` or `plaintext_list`. Only other shapes are named after their first
  holder, where "first" is inputs in manifest order, then nodes in reading order, outer
  before inner. It amends R497.
- **R500. A name already taken gets `_2`, then `_3`.**
- **R501. A function's inline format becomes a file in the package's formats folder,** and
  its name is added to the function's list of the formats it uses.
- **R502. A definition file is `definitions/<entry name>@<version>.yaml`, and its hash is
  written `sha256:` followed by the hex digits.** It completes R494 and R487.

Corrected in the plans with no ruling: a flow node's named format is opened one level and
compared with the worked-out one; the starter reads the expanded format of a named list
input; two tests that asserted members that do not exist; how the layout's description
reaches a model (in the format's full form); three readers that would lose the layout, a
History view among them; what step 35 leaves to steps 35a and 35b; the project file's link
for the definition files.

### Two checks made on the owner's word, 2026-12-26

No ruling. The owner gave the word for both.

- **The extraction check, fifth day** (R89, R263; 2026-12-26, 00:24 UTC, 3.9 days after
  the first). The same two fictional files, five runs of each this session: Document
  Intelligence `prebuilt-read` and `prebuilt-layout` (API 2024-11-30), and Content
  Understanding `prebuilt-layout` (API 2025-11-01, `processingLocation=geography`). All six
  file-and-model pairs gave the hash of every earlier run: one distinct result for each
  pair since the first day.
- **R136's values counted again under 32's rules, on paper.** R136 asks that `max` 16 and
  16 on `example-nested-note` be checked again "when the package is rewritten at 32". No
  32 publisher exists yet, so this is a count by hand with the rules now ruled, and not a
  publish.

  | Step | Count |
  |---|---|
  | 31's formula (a node is 1; a `for` is 1 plus its bound times 1 plus its body; a `while` is 1 plus its passes times 1 plus its body; a deliverable is 1), with both bounds at 200 | 120,814, the figure in the fixture's notice. So the formula is read right |
  | The same with both bounds at 16 | 846, the "about 850" of R136 |
  | Added at 32: the heading node of the inner loop, once for each of 16 sections (step 29a) | 16 |
  | Added at 32: the heading node of the outer loop | 1 |
  | Added at 32: one extraction row, when the one input comes as a file (R140) | 1 |
  | **32's worst case** | **864 instances, of a limit of 10,000** |

  Nothing else in the package adds an instance at 32: it has no macro, so no generated
  classifier; no `detect` or `retrieve` node; no check. Calls in the worst case: 1 for the
  plan, 16 outlines, 256 paragraphs and 6 in the `while`, 279 of a limit of 500. Each loop's
  16 items are under the 200 a loop may hold. Under step 10 both loops get `parallel: 15`,
  and 15 times 15 passes the ceiling of 16 calls at once, so the package gets publish note
  S04-072, as R334 expects. **Still owed:** the publish itself, once area 01's rewriter and
  32's publisher exist. If that refuses, it returns to the owner, as R136 says.

### Thirteen points of the plan for area 08, `retrieve` and `detect`, ruled 2026-12-26, each as recommended (R503 to R515)

Raised by the draft of area 08's plan. Read first: part 04, part 05 § 2.1, part 08's rows,
R39, R52, R104, R125, R137 to R140, R154, R176 to R178, R196, R226, R227, R230, R409,
R483, R488, R490, the detection and concept measurements, and 31's code. No fixture
changes in this area: the 16 concept nodes in four fixtures wait for area 10. Not checked:
the Language client library and whether its health route takes offsets in code points; the
real shape of a SNOMED reply beyond what the notes quote; what the Web does with a node
kind it does not know. `producers.md` rounds 1, 2 and 7 to 9, `patient-data.md` and
`model-trials.md` were searched for the draft, not read in full.

- **R503. Area 08 is two pull requests, each with its own plan:** the shared pieces with
  `retrieve`; then `detect`. The plans are then twenty-eight.
- **R504. The recorded SNOMED replies are written by hand, with invented ids and terms in
  the real shape.** The other agent, who has the key, sends only the member names of a
  real reply, and runs R125's gate. No licensed content enters the repository.
- **R505. The planning agent makes the detector's recordings from fictional notes** (as
  R380), with every vocabulary code in the answers replaced by an invented one. The
  detector's time limit is ruled once its time is measured.
- **R506. R125's gate is an action of the owner's before the plan is approved.**
- **R507. The engine calls the detector through `Azure.AI.TextAnalytics`,** if a first step
  shows it can set the API version and the model version and turn the service's own
  logging off; otherwise plain HTTP, as measured. Not read: the library.
- **R508. The detector uses the Language resource in Canada East,** where the trials ran,
  on a paid tier, until a page confirms the health feature for Canada Central. The tier
  and the region are the owner's to confirm.
- **R509. A detector entry gains `maxCharacters`, set to 125,000.** It settles the point
  part 01 § 17.2 left.
- **R510. The rule that numbers sentences is written out in engine code,** and not taken
  from a library that follows the machine's ICU.
- **R511. A `retrieve` or `detect` call takes one of the 16 places a job may have in
  flight at once,** as an agent call does.
- **R512. There is no list of allowed hosts.** A service's address must be `https` under
  `.consultologist.ai`; a detector's must be `https`.
- **R513. Every redirect is refused,** even to an allowed host.
- **R514. Retry numbers stay refused (R490), and the row's `limits` and `empty` wait for
  area 15.**
- **R515. A `retrieve` or `detect` row sits with the other leaf rows in History.** It
  settles the point part 08 § 11 left.

### Nine points from the independent check of the plan for area 08, ruled 2026-12-26 (R516 to R524)

Each as recommended. The check was made by a reader who did not write the draft: nineteen
findings, six high, ten of them corrections the sources decide. It ran nothing and called
no service. Confirmed by it: both catalogue entry tables match part 01 §§ 17.2 and 17.3;
the two requests, the body's fixed members and the key header match R39, R104, R221 and
R229; the row members match R176 to R178; a text over the limit is refused and not split.
Not checked: the Language client library; Microsoft's pages and the real reply shapes.

| Fact | Basis |
|---|---|
| A finding's sentence number counts from 1, by "one fixed, versioned rule that treats a single line break as a space"; the rule is written nowhere | read, part 04 line 694 |
| The earlier trial ended a sentence at `.`, `!` or `?` followed by white space, or at any line break | read, `scratch-detect/jsonlogic_trial.py` 47 to 48 |
| A finding's `name` in a saved reply is vocabulary text, with a SNOMED id beside it | read, `scratch-detect/shape_reply.json` |
| The SNOMED reply shape in the notes has no member for a concept's type | read, R235's fact table |
| A cold request to the terminology server took 6.6 s | measured earlier |

- **R516. The sentence rule, version 1.** A sentence ends after `.`, `!` or `?` when white
  space or the end of the text follows; a closing quote or bracket right after the mark
  belongs to that sentence. A blank line ends a sentence; a single line break does not. A
  finding belongs to the sentence that holds its first character. Numbering starts at 1.
  A known limit, stated in the design: an abbreviation such as `Dr.` ends a sentence. So
  `Dose 7.5 mg daily` is one sentence, and `She said "stop." Then left.` is two. It
  completes R510.
- **R517. The two new node kinds take the per-leaf form of `expect.reproducible` now.**
  The row's `leaves` stays slice 3's.
- **R518. `onFailure: fail` and `onEmpty: fail` are built in area 08 for `retrieve` and
  `detect` only,** with a draft sentence. Agents are unchanged. It widens R321 for these
  two kinds.
- **R519. A concept's type is the last bracketed tag of its full name,** as stated engine
  code: `Chest pain (finding)` gives `finding`. The other agent's member list (R504)
  confirms the reply's shape before approval.
- **R520. Each request to a service has a fixed limit of 30 seconds, and the reply's size
  is capped.**
- **R521. The detector's language is `en`,** stated in the design as a limit.
- **R522. A detector that reports another model version than the pinned one is a final
  failure of the node,** as R398 for the converter.
- **R523. In the detector's recordings a finding's name is replaced with an invented one
  too, and every invented id carries a marker and fails SNOMED's check digit,** with a test
  that proves it. It widens R505.
- **R524. `maxCharacters` is counted in code points of the text as sent.** Not read: the
  service's own unit for its limit.

Corrected in the plans with no ruling: one host call for each request of a `retrieve`,
counted and checked before each, the node keeping its place of the 16 across both; the
redirect test on the real handler; the offset unit set and asserted on every request, with
cases for a character outside the basic plane, a combining sequence and a span across
`\r\n`; the object rule for an empty answer (P32) built for these two kinds; the rename to
`jobCalls` in 32's own limits type; three sentences that said "agent calls"; about twenty
places where the list of node kinds is closed; leak tests on each activity; the cut
between the two pull requests.

### One point left by the revised plans for area 08, ruled 2026-12-26 (R525)

As recommended.

- **R525. A detector that reports another model version than the pinned one is recorded
  as an invalid reply.** The node fails at once, with one attempt. No new failure kind is
  added. It names the kind R522 left open.

### Fourteen points of the plan for area 09, `quoted` and the evidence list, ruled 2026-12-26, each as recommended (R526 to R539)

Raised by the draft of area 09's plan. Read first: part 04, the trials note, R20, R100,
R177, R236, R244, R252, R253, R261, R480, R481, R489, E32, and 31's code for how a reply is
checked. Not checked: whether the model service's strict mode accepts a member whose only
type is `null`; how the values a node read reach the place where a reply is checked. Not
measured: a model's answers with the two-member `judgement` against the three-member one.
`producers.md` rounds 5 to 8, `patient-data.md`, `formats.md` and `names.md` were read
through the design's citations, not in full; the trial scripts were not opened.

| Fact | Basis |
|---|---|
| The fixtures hold 9 `judgement` nodes in five packages; no fixture format has a quote or an evidence member | counted by script |
| Step 41 writes `"reads": {}` on 221 nodes, 4 checks and 64 deliverables; step 37 rewrites 9 references | counted |
| No fixture's prompt text changes; the schema sent changes for the nine `judgement` nodes, by a third member held to `null` | read |
| With today's instructions 175 of 181 quotes were found, and every miss dropped bold marks; with R252's wording 29 of 29 were found; asking for a quote left the answer the same 64 of 64 | measured earlier, on the stand-in |

- **R526. Step 37 is built in area 09.**
- **R527. Area 09 adds `evidence` alone to `judgement`.** The answer that may be `null` is
  area 12's, so the nine nodes' schema changes once in each area.
- **R528. Area 09 is one pull request.**
- **R529. "White space" in the matching rule is Unicode's white-space property.**
- **R530. A quote is trimmed before matching, and a blank quote is not found.**
- **R531. Both sides are brought to the composed form NFC with the runtime's own tables,**
  pinned by the probe test of the locale plan. Not checked: the runtime's invariant mode.
- **R532. The nearest passage to a quote that was not found is worked out by own code with
  fixed bounds.** It only explains, and never decides whether a quote is accepted.
  (**Corrected the same day, R542:** as first written this said "in the retry", the
  agent's wording error. R20 and R100 rule that the retry never carries source text. The
  passage goes to the job's seven-day text only.)
- **R533. There is no limit on the number of quotes.**
- **R534. An evidence entry in the record gains `leaf`,** naming the text leaf that held
  the quote. It adds to R177.
- **R535. `evidence` is `null` on a row that has none,** as `detector` is under R176.
- **R536. A quoted node's entry in `resolve.json` lists the sources a quote may come
  from.**
- **R537. `item` as a source inside a loop is spelled as `reads` spells it** (R244).
- **R538. The two catalogue entries that gain `quoted` keep their versions** (R489); the
  catalogue file's own version moves. (**Amended the same day, R540:** `judgement` gets a
  second version; `custom_json` keeps its version.)
- **R539. The `judgement` agent's instructions stay as they are.** (**Amended the same day,
  R540:** its definition changes, since its built-in schema allows two members only.)

### Seven points from the independent check of the plan for area 09, ruled 2026-12-26 (R540 to R546)

Each as recommended. The check was made by a reader who did not write the draft: sixteen
findings, five high, among them that the draft could not work as written. It ran one
script on .NET's text handling and called no model or service. It found two faults in
what the agent had put to the owner: R532's "in the retry", and the claim under R538 and
R539 that the deployed agent need not change. Both are corrected in place. Confirmed by
it: the counts (221 nodes, 4 checks, 64 deliverables; 9 `judgement` nodes); `"reads": {}`
is ruled to constrain nothing (E32); a model's quote that drops Markdown marks is "not
found", as ruled, with nothing stripped (R252; `producers.md`, round 2); .NET's white-space
test equals Unicode's list on every character checked. Not checked: whether the Function
App's host has the text library switched on.

| Fact | Basis |
|---|---|
| The deployed `judgement` agent has a strict schema built in: exactly `answer` and `reason` | read, `external/consultologist-agents/agents/judgement.yaml` |
| The engine sends no schema with a call to a bound agent; a schema reaches a model only as text at the end of the prompt | read, `Agents/AgentSectionGenerator.cs` 50 to 54; `V31/Templates/AgentTurn.cs` 77 to 78 |
| The earlier trials called the model directly with a schema | read, `scratch-trials/common.py` 18 |
| With the machine's text library off, bringing text to the composed form returns it unchanged and reports success | run, .NET 10 |
| A node's `reads` holds reads made only in a condition and reads passed through a renderer | read, `V31/SourceDerived.cs` 5 to 9 |

- **R540. The `judgement` agent gets a second version of its definition, with `evidence`
  as a list or `null`.** The engine's own check holds each node to its narrowing, and a
  quoting node's prompt ends with its narrowed schema. The new version is deployed in the
  model service by the other agent. It amends R538 and R539.
- **R541. The engine keeps the runtime's own tables for the composed form, checks at
  start-up that a two-character `é` composes into one, and refuses a quoting node on a
  host where it does not.** A text that cannot be normalised makes its quote "not found".
  It refines R531.
- **R542. The nearest passage is written to the job's seven-day text only,** for a person
  reading the failure, and is never sent to the model. It corrects R532.
- **R543. A read passed through a renderer is not a source a quote may come from.** Sources
  are the reads placed in the prompt's body as stored.
- **R544. `expect.reads` covers every read of the node,** one made only in its condition
  included (part 04 § 8.2).
- **R545. A quote must lie wholly inside one text leaf.**
- **R546. The producer word `extracted` is refused,** as at 31. Only `grounded` is reserved
  (E38).

Corrected in the plan with no ruling: the `judgement` entry lists both narrowed forms; the
quote check runs after the reply's format is checked, and a quote fault is told apart from
a marker fault; step 37 also writes `"evidence": null` into stored test values; area 07's
recorded file of what is sent is regenerated, with exactly nine differences; the keyword
registry's shape changes; the nearest passage's algorithm, constants and file are stated;
the descriptions a model reads are the wording the trials measured.

### Three points left by the revised plan for area 09, ruled 2026-12-26, and a measurement (R547 to R549)

Each as recommended.

- **R547. A prompt also ends with its schema when the node's producer is `quoted`.** R486's
  rule gains this second case. Without it a quoting node's list of sources would never
  reach the model, since the `judgement` entry must list the quoting form (R236). It
  amends R486.
- **R548. One sentence in the `judgement` agent's instructions keeps an ordinary
  judgement's `evidence` at `null`:** "Write `evidence` as null unless the prompt ends with
  a schema that asks for quotes." Measured after the ruling, below.
- **R549. The answer stays `true` or `false` in version 2 of the definition.** Area 12
  makes a third version: it must change the instructions too, and the definition's hash
  covers the whole file.

**Measured for R548** (2026-12-26; the stand-in `gpt-5.6-sol`, called directly with the
definition's version 2 schema as a strict schema; eight fictional notes, four questions,
three runs; 288 calls, none failed; `/home/factory/Projects/M40/scratch-trials/evidence_null.py`).

| Arm | Calls | `evidence` |
|---|---|---|
| An ordinary judgement, with the sentence | 96 | `null` in 96 |
| An ordinary judgement, without the sentence | 96 | never `null`: a list of quotes in 56, an empty list in 40 |
| A quoting judgement, whose prompt ends with its narrowed schema | 96 | a list in all 96: quotes in 58, empty in 38; 92 quotes, 88 found in the source, 92 naming the right source |

The answer was the same with and without quoting in 94 of 96. So the sentence is needed,
and it works on this model. Not shown: the deployed agent itself, which only a live check
can show; any other model; a real note.

### Fourteen points of the plan for area 10, the concept nodes replaced, ruled 2026-12-26, each as recommended (R550 to R563)

Raised by the draft of area 10's plan. Read first: part 04, `producers.md` round 9, A14,
R56, R71, R235, R249, R250, R317, R494, R504, R517 to R519, the concept measurements, and
the fixtures. Not checked: whether another built-in or catalogue format fails the id
pattern once the exemption of #1523 goes; whether the two snapshots' concept ids are real
SNOMED ids. `producers.md` rounds 1 to 8 and 11, `names.md`, `migration-round.md` and the
concept scripts were read at the passages cited, not in full.

| Fact | Basis |
|---|---|
| The fixtures hold 22 agent nodes that produce a `concept_list`, under eight names, in five packages. 16 are the four nodes round 9 designed a replacement for. 6 more, the `extract_…_terms` nodes, feed four `terms_subset` checks and are named in no ruling | counted by script |
| The two concept renderers are placed 12 times (wrong: 25, counted again under R564 to R570); no package file reads `isSnomedConcept` or `isActive` | counted |
| The replacement's rules need `filter`, `first` and `map`; 31's rule language has none | read, `V31/JsonLogicOperations.cs`; round 9 |
| A note carried about 14 distinct codes, and a problem about 11 terms; 112 of 112 US-edition codes were active in the held edition | measured earlier |
| One fixture's four groups would make about 27 calls with 11 terms, and 67 at a loop bound of 32 | estimated from the measurements |

- **R550. The six `extract_…_terms` nodes are replaced the same way as the four designed
  ones.**
- **R551. Area 11 is built before area 10.** It changes the order of R258.
- **R552. Area 10 is two pull requests, each with its own plan:** step 25 with its switch;
  then the replacement. The plans are then twenty-nine.
- **R553. Area 10 adds a second lookup that takes a list of ids in one request,** to
  confirm a detector's codes.
- **R554. The choosing agent names a candidate's term, compared exactly.** An unmatched
  answer gives a concept with no id. A model never writes an id.
- **R555. A concept's `support` is the detected span's text, or the choosing agent's
  reason, or `null`.**
- **R556. The lookup loop's bound is 32.**
- **R557. A `detect` node may read the text a `rendered` node produced.**
- **R558. There is no special rule for codes of the US edition against the held edition.**
- **R559. The check `terms_subset` becomes version 2.0.0.**
- **R560. `text_writer` version 48, which has the tool, leaves the 32 catalogue.** Dev
  packages are published again. It narrows R71 for a version R249 refuses.
- **R561. The hand-written nodes are kept in one folder for each package, laid over after
  the rewriter,** and the same folder is what slice 6 lays over the public packages.
- **R562. The Web's own concept schema stays as it is in area 10.** Read at one line only;
  the independent check reads what uses it.
- **R563. The reading on dev is an action of the owner's.** Tests with no live service show
  the new nodes are wired right; they do not show that a migrated package finds the same
  concepts as before.

### Seven points from the independent check of area 10's draft, ruled 2026-12-26, each as recommended (R564 to R570)

An independent reviewer who did not write the draft read it against the sources and
reported fifteen findings, six of them high. No service was called.

| Fact | Basis |
|---|---|
| The count holds: 22 concept nodes, eight names, five packages; none is inside a loop | counted again by the reviewer |
| The two concept renderers are placed 25 times, not 12: 20 inside bodies being rewritten, 5 in readers that stay. The table under R550 to R563 says 12 and is wrong | counted |
| No task in the draft built the lookup by a list of ids that R553 ruled | read |
| A node's `with` holds a reference, never a rule, and the rule language has no "flatten" and no "distinct". So the detect route needs two more small nodes | read, part 04 § 5.1 and part 03 |
| `text_writer`'s instructions say it is "connected to an MCP server" and give rules for the SNOMED tool. That text answers all 75 prose nodes | read, `test-json.yaml` 17 to 25 |
| Between the two pull requests a concept node fails on a live run at 32: the deployed agent replies with the old field names and the engine checks against the new ones. Tests with no live service stay green | read |
| In the detection trial, eight notes gave 544 findings, 228 with a code. Negated and family findings are among them unless filtered out | measured earlier |
| The `concept_list` format requires `type` to be a string | read |
| Real SNOMED ids and terms are in the public repository from before this milestone: in scenario and capture files, a renderer's examples, and one source file | found by search and check digit, no service call |
| The Web's own concept schema serves only the editor for versions 5 to 30, and no Web view reads a concept's member by name. R562 is safe | read |
| No fixture comes near 500 calls or 10,000 instances; the largest is 75 calls at the loop's bound | counted |

Not checked: whether a rule may read a member of a loop's items in the form the assembly
needs; which fixture the browser tests run; anything under the 32 folders, which do not
exist yet.

- **R564. The lookup by ids answers in the `concept_candidates` format.** An id the server
  leaves out of its reply means "not held" and is not a fault. The cap on ids in one
  request is set after the other agent measures a reply for 50 ids
  (`message-terminology-reply-shape.md`, point 5). Basis: read; the size is not measured.
- **R565. `text_writer`'s new version keeps only its two rules about writing prose.** Every
  sentence about the MCP server and the SNOMED tool is removed. One prose node is read on
  dev before the plan is called done, by the owner (R563).
- **R566. Between area 10's two pull requests, a concept node fails on a live run at 32 on
  dev.** This is accepted and said plainly in the first pull request. No throwaway agent
  version is deployed for the gap. 31 is untouched.
- **R567. An unmatched concept's `type` is `""`,** as an empty `title` is. `type` does not
  become nullable.
- **R568. A detected finding becomes a concept only when it is about the patient, not
  negated, and not conditional or hypothetical. Past findings are kept.** "No chest pain"
  and "mother had breast cancer" give no concept; "appendectomy in 2019" gives one. Basis:
  the detection trial's rule, measured; keeping the past is the agent's judgement, ruled.
- **R569. A detected concept's `term` is the preferred term the server returns when the
  code is confirmed.** The words found in the note are its `support` (R555).
- **R570. The real SNOMED ids already in the repository stay until Infoway answers
  (R264).** The plan's check for invented ids covers only the files 32 adds. Removing the
  old ones would be a change outside this folder and needs the owner's word.

**Corrected in the plan with no ruling, because the sources decide:** a contracts-and-engine
task for the lookup by ids, before the hand-written nodes; two more nodes for each detect
route, `<id>_text` and `<id>_codes`, with one code for each finding and repeats kept; each
earlier plan's test that goes red named in the task that turns it, and step 39 no longer
writing `using: concept_extraction`; the second switch regenerating every fixture that uses
`text_writer`, with the hashes listed; an unmatched choice kept as a concept with no id, its
`support` the choosing agent's reason (R554, R555); a hand-edited package's snapshot kept as
a file in the hand-edit folder; step 25's longer file lists (31 conformance files, about 36
test files); the renderer placements as 25, with a test that a check over replaced nodes
can both pass and fail.

### Five points the revision of area 10's second plan left, ruled 2026-12-26, each as recommended (R571 to R575)

| Fact | Basis |
|---|---|
| The detector gives five certainty values: `positive`, `positive_possible`, `neutral_possible`, `negative_possible`, `negative` | read, plan 16's format; the detector's own spelling is not checked |
| 316 of 544 findings in the trial had no SNOMED code; they include doses and dates | measured earlier |
| An id is only ever copied from the terminology service, never from a model | read, part 04 § 6 |
| Plan 15's host call carries a `RequestIndex`; `snomed_search` makes two requests | read |
| Nothing is measured about how many lookups may run at once | not measured |

- **R571. A finding is dropped when its certainty is `negative` or `negative_possible`.**
  "Pneumonia unlikely" gives no concept. A `future` finding is kept. It fixes R568's "not
  negated".
- **R572. A finding with no SNOMED code gives no concept.**
- **R573. A code the service does not hold gives a concept with `id` `null` and `term` the
  note's words.** It is R554's unmatched concept; R569 covers a confirmed code.
- **R574. When there are more distinct ids than the cap, the lookup sends several
  requests, each a counted call.** The node does not fail for the number of ids. Plan 15's
  host call states that the number of requests is not fixed.
- **R575. The lookup loop's `parallel` is 4,** a first value, measured on dev with the
  first reading (R563).

The revision's own choices, not ruled: `terms_subset` 2.0.0 is in the first plan, because
the check must read the new names at the first switch; `<id>_text` is only on the four
detect nodes that read more than one text; the second plan's branch is named
`m40-area-10b`, which is invented, since what factoryctl accepts is not checked.

### Five points from the second independent read of area 10's second plan, ruled 2026-12-26, each as recommended (R576 to R580)

A second reviewer, who wrote neither plan, read `plan-19-concept-nodes-replaced.md` after
its revision, with `plan-18-concept-fields.md` beside it: twenty findings, three high.
Sixteen are decided by the sources. No service was called.

| Fact | Basis |
|---|---|
| The main counts hold: 22 concept nodes, eight names, five packages; 25 renderer placements; 75 prose nodes; the call counts | counted again by script |
| Only 16 of the 22 nodes have a `failIfEmpty` sentence. The six `extract_…_terms` nodes have `null` | counted |
| At 31 an object is never "empty", so a concept node that returned no concepts never failed the job | read, `V31/Run/PlanRunner.Agents.cs:246-252` |
| After the replacement the final node is `computed`, where an empty list counts as empty | read, the plan and P32 |
| Plan 13's test of sent bytes records every prompt and output hash of all 120 agent nodes; both plans of area 10 change some | read, plan 13 D13 |
| A value of a named format does not fit an unnamed object of the same shape | read, `V31/FormatTypes.cs:75-83, 736-760`; plan 14 D8, D9 |
| No plan builds the rule that refuses an agent with a tool (P28, R249) | searched every plan |
| Publish counts one call for the lookup by ids; R574 lets a run make more | read, plan 15 |
| Hand-written node files are laid over after the rewriter (R561), so no later rewriter step reaches them: about 70 files in five folders | read |

- **R576. All 22 final concept nodes take `onEmpty: accept`.** A note with no coded
  finding gives an empty list and the job goes on, as at 31. The 16 old `failIfEmpty`
  sentences go into the migration notices and are not carried as a failure. It settles
  the six nodes that had no sentence.
- **R577. The rule that refuses an agent with a tool (P28, R249) is dropped from 32's
  plans.** R560 takes the only version with a tool out of the 32 catalogue, so nothing is
  left to refuse. It ends R249 for 32.
- **R578. Publish counts one call for the lookup by ids.** That a run may make more
  (R574) is stated in the plan as a known limit. It narrows R138 for this entry.
- **R579. R561 stays: the hand-written files are laid over after the rewriter, and each
  later plan edits them itself.** A test checks that every hand-edit folder is valid at
  the current 32, so it turns red when a later area adds a member.
- **R580. The three blocks that wait on the other agent are needed before plan 19 is
  approved:** `text_writer`'s new version number, the terminology reply's member names,
  and the cap on ids.

**Corrected in the plans with no ruling:** the sent-bytes test held for the 17 fixtures
with no hand edits and its entries replaced for the five, named in both plans; the propose
route's assembly rebuilt member by member with `object`, the `if` wrapping the whole
object; `plaintext` fits a `string` member and a loop must name a format, both stated; the
lookup by ids fitted to plan 15's host (route 0 for every batch, the counting tests in the
runner's tests, a map mode where an omitted id is valid, path, signatures, the argument's
hash); what area 11 must supply, listed in full; the snippet notice and the index files;
stale text from before R571 to R575; tests for R571 and R572; the invented-id check
widened to every file the plan adds and written on whole id values; smaller interface gaps.

**Carried to area 11's plan as points to settle:** whether `first` gives a nullable type;
how the checker types a member read through a loop item that may be `null`; whether a
`computed` node may name a catalogue format.

### Three points the second revision of area 10's plans left, ruled 2026-12-26, each as recommended (R581 to R583)

| Fact | Basis |
|---|---|
| Plan 15's runner counts a call before it asks the host, so an empty id list that sends nothing is still counted once | read, plan 15 D4 |
| Plan 19 guards the catalogue against a definition that lists `tools`, at the catalogue check and at start-up. This is not P28's refusal of a node, which R577 dropped | read, plan 19 D11 |
| Part 09's step 42 puts `onEmpty` on a `computed` node in slice 3. Area 10 is in slice 2 | read |

- **R581. An empty id list sends no request and still counts one call.** Plan 15's runner
  stays as written.
- **R582. The guard on a definition with `tools` stays:** no definition in the 32
  catalogue lists a tool. Its ground is R56 and R560, not R249.
- **R583. Area 11's plan builds `onEmpty` on a `computed` node.** It moves that piece of
  step 42 from slice 3 into slice 2, so area 10 can write `accept` on its 22 final nodes
  (R576). Until area 11's plan is written, a `computed` node with no `onEmpty` member is
  a block for plan 19.

### Twelve points of the plan for area 11, the rule language, ruled 2026-12-26, each as recommended (R584 to R595)

Raised by the draft of area 11's plan (`/home/factory/Projects/M40/scratch-plans/plan-20-rule-language.md`).
Read first, in full: part 03, `milestone-size.md`, plan 19's needs, 31's
`JsonLogicOperations.cs`, `ExpressionChecker.cs`, `ExpressionChecker.Operations.cs` and
`JsonLogicEvaluator.cs`. By search: parts 01, 04, 05, 09 and 10, the rulings, the round
notes and plans 02, 10, 13 to 18. Not checked: the engine's own path, which converts data
to text and back on each evaluation; how many test files build a package in code; whether
a number keeps its digits on a round trip through the JSON library.

The area holds the list operations (`filter`, `map`, `some`, `all`, `none`, `reduce`,
`merge`, `missing_some`, `first`, `last`, and `blank` on a list; #1471, #1533), `onEmpty`
on a `computed` node (#1593, step 42, R583), and the formatter with its script, the
refusal of an unformatted file and the four rule rewrites (#1466, step 46).

| Fact | Basis |
|---|---|
| The fixtures hold 133 rules: 123 `if`, 6 `expression`, 2 `while`, 2 `until`. They use 14 operations, none a list operation | counted by script |
| No fixture rule changes meaning: all 8 `blank` operands are text | counted |
| There are 6 `computed` leaves and no `call` node. Step 42 changes two files | counted |
| 31's checker types each read path once for the whole rule | read, `V31/ExpressionChecker.cs:65-74` |
| At 31 an operation's result is never nullable for typing | read, `ExpressionChecker.Operations.cs:419-432` |
| A member read through a nullable member is nullable. A loop element's `value` is nullable; its `item.value` and `state` are not | read, `FormatReads.cs:97-122`, `ScopeTree.Items.cs:125-158` |
| A `computed` node may name a catalogue format: one registry serves every node kind, and four fixture leaves do so today | read, `PublishedTypeRegistry.cs:17-26`; counted |
| Our own `filter`, `map` and `some` can replace the library's, and `item.parent` reaches the outer element | measured on a throwaway probe (Corvus 5.8.12, fictional data) |
| 200 items nested twice take 33 ms; 1,000 nested twice take 376 ms; a `map` of a `filter` over 101,307 rows takes 141 ms | measured on the probe, not on the engine |
| The stored form moves `sourceHash` for every package, and a new evaluator version moves every `resolve.json` | read, `SourceHash.cs:22-37`, `ResolveCompiler.Requires.cs:71` |

- **R584. Area 11 is two pull requests, each with its own plan:** the operations with
  `onEmpty`; then the formatter. The plans are then thirty.
- **R585. The result of `first` and `last` is not nullable for typing,** as every
  operation's is at 31. `first` of an empty list gives `null` at run time, and a leaf that
  allows no `null` then fails the node. It settles the point carried from plan 19.
- **R586. Plan 19's propose assembly is rewritten as two lists merged:** the matched
  concepts first, then the terms the loop did not reach. The language gains no narrowing.
- **R587. `onEmpty` is built on a `call` node too.** It widens R583, as step 42 and part
  01 name both.
- **R588. Step 40 stays whole in area 12.** The formatter writes `expect.reproducible` in
  each kind's present form.
- **R589. Versions:** `evaluator` 1.1.0, `blank` 1.1.0, `first` and `last` 1.0.0;
  `printer` unchanged.
- **R590. A timed rule that takes over 2 seconds on the build machine sends the bound
  back to the owner.**
- **R591. `matches` has one time limit for all pattern work in one evaluation of a rule,**
  not one for each element of a list.
- **R592. The formatter escapes only what JSON requires.** `é` stays as written.
- **R593. For a package that does not type, the formatter still writes the stored form and
  the rule rewrites.** It writes derived members only when the package types, and
  otherwise exits with code 2 and the refusals listed.
- **R594. The check script accepts a package with no `dag.mmd`,** and the test fixtures
  carry none (R247).
- **R595. The default sentence for `onEmpty: fail` on a `computed` node is the draft "A
  value this step needed came out empty."** It is reviewed with the other sentences in
  slice 6.

Settled by the code read, with no ruling asked: a `computed` node may name a catalogue
format (pinned by a test); a member read through a loop item that may be `null` is
nullable.

### Four points from the independent check of area 11's draft, ruled 2026-12-26, each as recommended (R596 to R599)

An independent reviewer who did not write the draft read it against the sources: Part A,
the operations, is close; Part B, the formatter, was not ready. Fifteen findings are
decided by the sources. No service was called.

| Fact | Basis |
|---|---|
| The counts hold: 133 rules, 14 operations, no list operation, 6 `computed` leaves, all 8 `blank` operands text | counted again by the reviewer's own script |
| Every file and line the draft cites in 31's code says what the draft says | read |
| Plan 19's rules type by hand against the draft's checker, R586's two lists merged included; the deepest nests to about 26 levels, under 32 | worked by hand against `ExpressionChecker` and `ScopeTree` |
| Numbers keep their digits through parse, reorder and write (`1.0`, `1e3`, `-0`, a 23-digit integer) | measured, .NET 10 |
| No built-in JSON encoder meets R592: the most relaxed still escapes U+00A0, U+2028, U+007F and every astral character | measured |
| R342 left "is a file with `\n` unformatted" to this plan, and the draft did not answer it | read |
| 32's intake converts `\n` to `\r\n`; the repository's `.gitattributes` is `* text=auto`; 31's check script reads `\r\n` as `\n` on purpose | read, plan 03 and the script |
| `+` over a list of `number | null` types as `number`, so R40's refusal of a `reduce` that can give `null` caught little | read, `ExpressionChecker.Operations.cs:115, 131` |
| A deliverable's `if` may not read text at 31 | read, `ExpressionChecker.cs:244`; the gap through a list operation's item is not verified on a checker |

Not checked: nothing was run on the JSON Logic library by the reviewer, so `all`, `none`,
`reduce`, `missing_some` and the draft's timings are unverified; how many test files build
a package in code.

- **R596. A file with `\n` between lines is not unformatted.** "Unformatted" is judged
  after intake has converted line endings. The formatter writes `\r\n`. The packages kept
  in git stay as they are. It answers the question R342 left.
- **R597. Publish refuses a `reduce` whose list's element type allows `null`.** The author
  filters the list first. It makes R40 hold at publish.
- **R598. The formatter rewrites a lone `\n` or `\r` to `\r\n` in every string,** a title
  included. It extends R198 to what R351 refuses.
- **R599. A deliverable's `if` is refused when it reads text through a list operation's
  item,** as it is for a direct read. A test in the plan shows whether the gap was real.

**Corrected in the plans with no ruling:** the formatter's switch exports, pushes and
re-pins the conformance files; plan 19's hand-written files are written in the stored form
and its folder test asserts formatted; the four files that write an operation's version
are listed and the `blank` lines join what moves; a task builds R591's one budget, and part
03 § 12 says so; `missing_some`'s paths count as reads and it is accepted as a condition;
the valid schema instances gain `onEmpty`; step 42 runs after plan 10's step 34, and step
46's place is stated; a custom encoder on the library's writer, tested on four characters
first; "a body is not touched" except a lone break in a string literal; the stored form
stated in full; a wrong derived member and a refused spelling keep their own sentences
(part 03 § 11.2); the tests a formatting helper would repair are listed; the timing test
reports on CI and decides on the build machine (R590).

**Carried to slice 6's plan:** the bulk publish door against a later formatter. After
production a change to the stored form would refuse every stored package; either the door
formats or the stored form is frozen at release.

### Four points the revision of area 11's plans left, ruled 2026-12-26, each as recommended (R600 to R603)

| Fact | Basis |
|---|---|
| Part 03 § 5.2 has no row for an operand that is not a list at run time, or a `reduce` whose start or rule gives `null` | read |
| Publish's sentence for a native path speaks of an unknown root | read |
| Plan 02 has a last rewriter step that writes derived members; plan 03 adds a final `\r\n` write | read, plan 02 D7 and D8, plan 03 D4 |
| A file with a repeated key throws when first read by the JSON library | measured by the reviewer |
| Whether publish refuses a lone surrogate today | not verified |

- **R600. Run-time cases part 03 did not list:** an operand that is not a list gives what a
  `null` list gives; a `reduce` whose start or rule gives `null` gives `null`; a
  `missing_some` minimum above its path count is refused at publish. Part 03 § 4.4 says so.
- **R601. A native JSON Logic path is "unformatted",** and the
  sentence names the script. (First written as "a file path written in the machine's own
  form"; the wording is corrected by R845.)
- **R602. The rewriter's derived-members step stays.** The formatting step, 46, runs after
  it and before the final line-ending write, and a test holds that it then changes no
  derived member on the rewriter's output.
- **R603. A file that cannot be read is returned by the formatter as it came,** and is
  refused by its own sentence, not as "unformatted": one that does not parse, has a
  repeated key, or holds a lone surrogate.

Names the revision invented, none checked against factoryctl or the contract repository:
the branch `m40-area-11b`, the variable `M40_LIST_TIMING_ENFORCE`, the conformance family
`stored-form`, the test helpers `Formatted.Of` and `Raw.Of`. Neither plan has had a second
independent read since its revision.

### Fifteen points of the plan for area 12, leaves and classifiers, ruled 2026-12-26, each as recommended (R604 to R618)

Raised by the draft of area 12's plan
(`/home/factory/Projects/M40/scratch-plans/plan-22-leaves-and-classifiers.md`). Read first,
in full: `milestone-size.md`; part 04 §§ 7, 8 and 11.4 to 13; part 01 § 7.2; part 03 § 7;
part 09 §§ 4.5, 4.7, 4.9 and 9.3; part 08 §§ 5.5, 5.6, 7.1 to 7.4, 11 and 12.2;
`producers.md` rounds 7 and 8; plan 17; the deployed `judgement.yaml` and
`classification.yaml`; 31's `AgentTurn.cs`, `SourceTemplates.cs` and `ExpressionChecker.cs`
at the passages cited. By search: the rulings, plans 01 to 03, 07, 15, 16, 18 to 21, part
10. Not checked: whether the service's strict mode accepts an `answer` that may be `null`;
which production packages hold a classifier; parts 05 to 07; plan 19's hand-written
folders, which are not built.

The area holds `expect.reproducible` for each leaf on every node kind with `leaves` in
`resolve.json` and on a node's row (#1415, step 40), and a classifier's `question`,
`judgement`'s `answer` as `true`, `false` or `null`, and the four forms on that answer
(#1416; steps 47, 47b, 57, 57a, 57b). Step 42 is plan 20's; a macro's `question` and
classifier are area 13's; an input's `leaves` and the rerun comparison are area 15's.

| Fact | Basis |
|---|---|
| The fixtures hold 120 agent nodes, 44 `rendered`, 2 `computed`, 4 checks, 55 flow nodes. Every agent node has `reproducible: false` | counted by script |
| 45 agent nodes have an object format, with 59 leaves. Step 40 changes 49 headers: those 45 and the 4 checks | counted |
| 17 agent nodes are classifiers: 9 on `judgement`, 8 on a package's own format; 10 are in packages that publish | counted |
| Only 3 of the 9 `judgement` nodes hold a question, each on the last line after a blank line | counted |
| In all 8 package-format classifiers the instruction stands before the text, and the text is last | counted |
| Rules read a `judgement`'s `answer` 9 times, all as `=== true`. No template condition reads one | counted |
| 31 refuses any `reproducible` but `false` on an agent node | read, `V31/SourceTypes.Nodes.cs:94-105` |
| The deployed `judgement` agent is told to answer `false` when the text does not settle the question | read, `agents/judgement.yaml` |
| A node's row holds a hash of its output and no value | read, `V31/Run/RecordRows.cs:61-80` |
| No earlier plan lets an agent node expect `true`, or writes the `not_repeatable` note | searched plans 01 to 21 |

- **R604. Area 12 is two pull requests, each with its own plan:** the leaves; then
  classifiers and the `null` answer. The plans are then thirty-one.
- **R605. `leaves` on a node's row is built in area 12.** An input's `leaves` stays in
  area 15 (R407), and plan 07's line that puts both there is corrected.
- **R606. A kept leaf's entry on a row holds its value; a leaf that is not kept gets a
  hash only when the author claimed it.** A migrated `judgement`'s row holds
  `{ "answer": { "value": true } }` and nothing for `reason`. It settles two readings of
  R179.
- **R607. A format that is not an object, and a check, have `leaves: null`.** Keeping a
  single closed value waits for area 15.
- **R608. An author may write `expect.reproducible: true` on an agent node from area 12,**
  with the `not_repeatable` note (R186).
- **R609. Every classifier has a `question`, placed after the body, the seven on a
  package's own format included** (round 8 stands). The agent doing the work writes each
  question, with a notice for each, and one is read on dev by the owner.
- **R610. The join:** the body with its trailing line endings dropped, one blank line, the
  question, one line ending; a custom route's schema after the question.
- **R611. The words for `null`, as a draft to be tried.** On `answer`: "true for yes,
  false for no, null when the text does not settle the question." In the instructions:
  "If the text does not settle the question, answer null and say so in the reason. Answer
  false only when the text shows the answer is no."
- **R612. The trial of `null` is run on the stand-in model,** on the owner's word given
  here: fictional notes only, 8 notes, 6 questions each, 2 arms, 3 runs, 288 calls.
- **R613. The row's member for the rendered question is `question`:** a string on a
  classifier's row and `null` on every other.
- **R614. `{{~ … }}` is refused in a question, and a snippet placed in one needs only
  `"if": null`.**
- **R615. A template's own `{{ if }}` on a `judgement`'s answer takes the same four forms
  as a rule.** It widens R65.
- **R616. Each rewrite of step 57a gives a notice.** A bare "not" on an answer becomes
  `=== false`, which no longer holds for "could not tell".
- **R617. Versions 1 and 2 of `judgement` stay in the 32 catalogue beside version 3**
  (R71).
- **R618. A macro's `question` and classifier are area 13's,** with area 12's functions
  written for it to call.

Needed from the other agent before the second plan is approved (R580's pattern): the
number a third `judgement` version would get, and whether strict mode accepts an `answer`
of type boolean or `null` in a built-in schema (`message-judgement-version-3.md`, not sent).

**Measured for R611** (2026-12-26, R612; the stand-in `gpt-5.6-sol`; 288 fictional calls,
none failed; `model-trials.md`). Under R611's words every question the note does not
settle gave `null` (48 of 48) and no settled question did (0 of 96); no settled answer
moved between the arms. Under version 2's words the same unsettled questions all answered
`false`. Strict mode accepted the nullable type on the stand-in called directly. Not
shown: the deployed agent; any other model; a real note; an answer that is only implied.

### Five points from the independent check of area 12's draft, ruled 2026-12-26, each as recommended (R619 to R623)

An independent reviewer who did not write the draft read it against the sources: Part A,
the leaves, is close; Part B was not ready as written. Eighteen findings are decided by the
sources. The reviewer called no service.

| Fact | Basis |
|---|---|
| The counts hold: 120 agent nodes, 45 on an object format with 59 leaves, 17 classifiers, 9 reads of an answer, all `=== true` | counted again by the reviewer's own scripts |
| R615 was ruled and no task in the draft built it | read |
| One task could not end green: it added hand-edit files with a `question` before the reader knew that member | read, plan 19 D4 and plan 21 |
| No earlier plan treats an object as empty on an agent node: at 31 an object is never empty, and plans 15 and 20 leave agent nodes so | read, plan 15 D7, plan 20 D13 |
| Three `judgement` nodes resolve to version 3, not nine: six are in two packages that stay refused | counted |
| R610's join sends the same bytes as today for the three migrated nodes only when the last placed value does not end in a line ending. If it does, two line endings stand before the question where today there are three. The planning agent's question for R610 said "the same bytes" without this condition | computed by the reviewer on the three bodies |
| No fixture value ends in a line ending; one classifier places an agent's reply last, and no trim of an agent's reply was found in 31's run path | checked; read |
| A member that can only be `null`, as `evidence` is on every migrated `judgement`, had no row in the draft's table of leaves | read, plan 17 D2 |
| The trial of R612 used a whole instructions paragraph | read, `scratch-trials/null_answer.py` |
| The formatter claims every leaf on `computed`, `rendered` and `retrieve` nodes | read, part 08 § 7.3 |

- **R619. The instructions of `judgement` version 3 are the paragraph the trial used, word
  for word:** "Answer in the `answer` field: true for yes, false for no, null when the text
  does not settle the question. Choose the single best-supported answer from the text
  given. If the text does not settle the question, answer null and say so in the reason.
  Answer false only when the text shows the answer is no." It fixes R611's draft. Measured
  (`model-trials.md`).
- **R620. Three reads of an answer that the four forms did not settle.** "Not" written
  over an accepted form, as `!(answer === true)`, is refused. `missing` naming the answer's
  path is refused; the author writes `=== null`. The else side of an `if` on an accepted
  form, a template's `{{ else }}`, and `none` over such a test are allowed: a condition is
  false on `null` (part 03 § 5.1).
- **R621. The rewriter treats a migrated template's test of an answer as step 57a treats a
  rule's:** a bare test becomes a named form, with a notice for each.
- **R622. R606's "the author claimed it" includes the claims the formatter writes** on
  `computed`, `rendered` and `retrieve` nodes, as part 08 § 7.3 says. So plan 19's `match`
  nodes keep for life a plain hash of a concept's id, term and support. The row already
  keeps closed values in the clear.
- **R623. An object counts as empty by one rule on every agent node on an object format,**
  not on `judgement` alone. It changes what plan 15's D7 left as at 31.

**Corrected in the plans with no ruling:** the hand-edit files written in a folder the
fixtures do not read, and moved at the switch; a task that builds R615's template check;
the counts (three nodes at version 3, ten entries, `question: null` on every row); five
earlier tests named where they turn red; the inline test packages that hold a classifier
converted at the switch; R610's condition stated, with a test on a reply that ends in a
line ending; R614's refusal in the plan's list; a snippet folder's item read in a question
checked as a placed snippet is; a row for a member that is only `null` (open, not kept); a
check's `leaves` as `null` in `resolve.json` too; step names, folder layout and the order
of steps 57a and 57b.

**To be looked up in the revision and brought with the plans:** what a placed answer
prints when it is `null`.

### Three points the revision of area 12's plans left, ruled 2026-12-26, each as recommended (R624 to R626)

| Fact | Basis |
|---|---|
| At 31 a placed boolean writes `true` or `false`, and a placed `null` writes nothing | read, `v31/scriban-dialect.md` § 3 lines 109 and 114 to 117; `V31/Templates/TemplateValues.cs:85-91` |
| Placing a date, a boolean or a number is allowed at 31; only an object or a list is refused | read |
| 32 keeps the rule: "A `null` output renders as nothing" | read, part 06 line 71 |
| No fixture places a `judgement`'s answer in a body | counted |
| Under R623, plan 19's choosing and proposing nodes can be empty; plan 19 stated `onEmpty` only for its final nodes and its lookup | read |
| The dialect lets a body outside a renderer test recorded facts only, not a data value | read, `scriban-dialect.md` § 4 |

- **R624. A placed answer that is `null` writes nothing,** as every value that may be
  `null` does. A bare placement of an answer is not refused.
- **R625. Plan 19's choosing and proposing agent nodes take `onEmpty: accept`,** as R576
  ruled for its final nodes.
- **R626. The forms a template may use on an answer:** all four in a renderer's body on
  its own `value`; `!= null` only in any other body, where a bare test, `== true` and
  `== false` stay refused as tests of a data value. It fixes how R615 reads against the
  dialect. The rewriter of R621 touches renderers' bodies only.
  **Corrected 2026-12-27:** the fact given for this ruling was wrong. The template
  checker's presence guard accepts only an object, so `!= null` on an answer could not
  pass outside a renderer. R846 keeps the ruling and widens the guard.

Names the revision invented, none checked against factoryctl or part 09's numbering: step
57c for the template rewrite; the branch `m40-area-12b`; the test folders, classes and
parameters plan 23 lists. Found and not changed: plan 17's test name says nine `judgement`
nodes resolve to version 2, and it is three; plan 23 renames the test when it turns it.
Neither plan has had a second independent read since its revision.

### Twelve points of the plan for area 13, gates and the generated classifier, ruled 2026-12-26, each as recommended (R627 to R638)

Raised by the draft of area 13's plan
(`/home/factory/Projects/M40/scratch-plans/plan-24-gates-and-generated-classifier.md`).
**The planning agent had called area 13 "the macros"; that was wrong.** By
`milestone-size.md` and part 09 § 9.3 it is slice 4 (#1608): gates worked out at publish,
and the generated classifier. Of macros it holds only a macro's `classifier` struct; the
marker work on macros (steps 45, 48, 49) is area 14's.

Read first, in full: `milestone-size.md`'s table; part 05 §§ 1, 5, 7 to 11; part 06 § 13;
part 01 §§ 6.3 and 12.1; part 09 §§ 4.6 to 4.8 and 9.3; part 08 §§ 5.4 and 5.5;
`gates.md`; plan 23; 31's `PlanRunner.cs:340-402` and `PlanRunner.Placements.cs`. By
search: the rulings, plans 02, 13, 15, 19, 21, 22, part 10. Not checked: whether any
fixture's calls change once gates are on (no gate deriver was written); whether a `some`
rule may read values outside its list on plan 20's checker; what 31 does with a macro
nothing places; the round notes and the issues' bodies at source; production packages.

The area holds: every flow node's own `if` and the unwrap of a one-child `if` wrapper
(#1592; steps 38's `if` half, 54, 55); the gate publish derives, `alwaysRun`, and why a
node was skipped (#1547; steps 38's `alwaysRun` half, 56, 58, 58a, 59); a macro's
`classifier` struct and the classifier publish generates (#1534; steps 50 to 53a, and 47b
again).

| Fact | Basis |
|---|---|
| The fixtures hold 221 nodes, 55 of them flow nodes: 41 `for`, 2 `while`, 6 `if`, 6 `case` | counted by script, hand edits laid over |
| All 6 `if` flow nodes have one child and no `else`, so all six are unwrapped, in four packages. No id clashes | counted |
| 52 leaves carry their own `if`; with the six an unwrap writes, step 56 judges 58 | counted |
| There are 39 macros. 9 are gated by a hand-wired `judgement` node, each by one, each as `=== true`. Six move to a generated classifier and three stay, as R135 says | counted |
| Four of those six are in the two packages that stay refused; two macros in two publishing packages get a generated classifier here | counted |
| At 31 a leaf's `if` is decided in one place, and a flow node has no `if` of its own | read, `V31/Run/PlanRunner.cs:384-402`, `PlanRunner.Flow.cs:333-352` |
| At 31 a macro's `if` is decided where the placing node composes its prompt | read, `V31/Run/PlanRunner.Placements.cs:20-49` |
| A macro's row already has a `classifier` member at 31 | read, `V31/Templates/AgentTurn.cs:386-410` |
| A stub reply's text holds its row key, so an unwrap changes stub replies and whatever places them | read, a fixture snapshot |

- **R627. Area 13 is three pull requests, each with its own plan,** in this order: the
  flow nodes' `if` and the unwrap; the derived gate; the generated classifier. The plans
  are then thirty-three.
- **R628. Step 38 is built in two halves:** `"if": null` on flow nodes with the first
  plan, `"alwaysRun": null` with the second (R168).
- **R629. A `call` node takes an `if`,** as every kind does (part 01 § 6.3).
- **R630. Where a gate would wait on its own node, publish leaves that term out of the
  gate and refuses nothing.** The node then runs a little more often, never less.
- **R631. A loop over another loop's items gets the coarse gate,** as R102 rules for a
  check loop.
- **R632. The generated classifier's `title` is the macro's.**
- **R633. The macro's placement rule becomes its own `if` joined with the generated answer
  `=== true`.** The record shows one decision for the macro, naming the generated node.
- **R634. Before area 14 the `classifier` struct's `prompt` holds what an agent node's
  `prompt` holds then** (`format`, `parts`, `ordered`); `markers` come with area 14.
  (Corrected by R651, 2026-12-26: `parts` and `ordered` only. No plan before area 14 writes
  `prompt.format`; the question's list was the planning agent's error.)
- **R635. The statement that gates cannot prevent every unused call, as a draft reviewed
  in slice 6:** "A gate is worked out at publish from the package alone. It cannot know
  what happens during a job: a step that fails, a loop that stops early, or a check that
  holds a finished deliverable. In those cases a node may have run although nothing used
  its result."
- **R636. The cost of waiting is measured so:** the pull request counts the gates that
  wait on another node's output and the longest chain, and the owner reads job times on
  dev once.
- **R637. An unwrap whose child's id clashes is not made:** the wrapper stays, with a
  hand-edit notice (R120).
- **R638. A `classifier` on a macro that nothing places is checked for shape and generates
  nothing.**

The draft's own choices, not ruled, and given to the independent check: a macro in a
folder keeps the folder in its generated key (`node.summary.notes.red_flags`); a derived
rule is exempt from the four forms and the formatter's rewrites; a gate's reads are graph
edges of a new kind, `needs`; the branch names `m40-area-13`, `-13b`, `-13c` are invented.

### Eight points from the independent check of area 13's draft, ruled 2026-12-26, each as recommended (R639 to R646)

An independent reviewer who did not write the draft read it against the sources, wrote
its own gate deriver from the draft's rule table, and ran it over all 25 fixtures (31
shape, 31's hand edits laid over, step 54's unwrap applied; reads found by text search).
Its verdict: not ready to cut into three plans. Twenty-nine findings are decided by the
sources. No service was called.

| Fact | Basis |
|---|---|
| The counts hold: 221 nodes, 55 flow nodes, 6 wrappers, 58 `if`s, 39 macros, six moving to a generated classifier | counted again |
| No fixture node runs less often than today in a way that loses a value; one node is skipped only when its sole reader has no item. No set of calls changes on any stored scenario | derived |
| The largest derived gate is about 32 expression nodes and 11 levels | derived |
| Of the 58 `if`s, 47 can never be removed by step 56 (41 guards of a `…_stripped` node, 6 written by an unwrap). Of the other 11 it removes 9 or 0, by choices the draft left open | derived |
| The case R630 covers is the commonest shape on the fixtures: 12 nodes need it. The question for R630 said "not counted" | derived |
| The graph's edges alone miss readers: a read in a macro's or snippet's `if` is kept outside them; four fixture nodes would be refused as "nothing reads" | read, `V31/SourceDerived.Graph.cs:55-62`; the note under R53 |
| A stub's answer is seeded by its row key, so moving a classifier to a generated node flips its stub answer in both publishing packages | read, `WorkflowStubOutputs.cs:9-26`; computed |
| The generated classifier's prompt is byte-equal to the hand-wired node's after plan 23 | computed |
| Plan 21 puts the comparison of each `if` with its gate after the formatting step | read, plan 21 D10; part 09 § 5 |
| 14 gates read another node's output; 13 already waited on it; one wait is new (`cover_note` in `edge-gated-leaf`) | derived |
| Nothing kept in the record for a skipped node holds patient text | read, `PlanRunner.cs:483-494` |

Not checked: the 32-shape fixtures, which do not exist; the real scope tree; production
packages; parts 04 and 07 and the round notes beyond searches.

- **R639. A generated classifier is needed when its placing node runs and a placement of
  the macro can be reached:** the placing node's gate joined with the `or` of the `if`s
  above the placements, or the placing node's gate alone when a placement sits in the
  body. It amends R281's wording, which by its letter ran a classifier while its placing
  node was skipped (part 05 § 7.10).
- **R640. A reader's own `if` is still decided first** (the gates round, ruling 11). So a
  node nothing needed can show the reason "own `if`", its `if` having read `null` from a
  skipped node. The record's document says so.
- **R641. A read through a loop's items, its history or its previous pass counts as a use
  of the body node it reaches,** under the reader's gate lifted to the loop. Nothing is
  refused. It is the coarse rule, as R102 and R631.
- **R642. A gate keeps a read of a flow node's state and waits for it,** counted under
  R636, for Milestone 40. The state read is not rewritten to the flow's decision.
- **R643. Step 56 compares in a normal form:** nested `and` and `or` flattened, equal
  operands merged, R630 applied, removals made in reader-first order with each feeding the
  next. On the fixtures it then removes 9 `if`s.
- **R644. A gate deeper than the bound is refused at publish,** with `alwaysRun` as the
  author's way out, as a gate that is too large is.
- **R645. A sibling read inside a reader's derived half gives the outside node the coarse
  gate,** not a refusal.
- **R646. The stub answers that flip when a classifier moves are accepted,** and the
  changed prompts in the two packages are listed in the pull request.

**Corrected in the plans with no ruling:** the deriver takes the scope tree and every
placement rule's reads, with two rows added to the rule table; R630 written in full (what a
term is, how far it reaches, when it runs, a circle check over reads and gate reads
together); a reader with `alwaysRun` needs what it reads whenever its own `if` holds; a need
lifted into `some` keeps an outer loop's item, split by frame; steps 56 to 59 run after the
formatting step; `some` is not listed in `requires.operations`; the false sentence "a gate
never waits for a flow node" removed; the macro row's `classifier` names the generated
entry directly; counts made where each step runs; rows and tests for a function's `returns`
and inner readers; every test and file that turns named in its switch task; where the
derived half is stored, and the sentences for `not_needed` and `nothing_to_run`; gate reads
are not reads; smaller interface points.

The draft's four unruled choices were judged by the reviewer to need no ruling: the folder
kept in a generated key (as 31's macro row id); a derived rule exempt from the four forms
and the formatter; `needs` edges, with the two rules above; the branch names, unchecked.

### Three points the revision of area 13's plans left, ruled 2026-12-26, each as recommended (R647 to R649)

| Fact | Basis |
|---|---|
| R630 says a term that would make a gate wait on its own node goes; it gives no order when several gates form a circle | read |
| R233 gives a `gate` in `resolve.json` two members, `rule` and `readers` | read |
| The runner needs the derived half alone, to record the decision "needed" | read, `V31/Run/PlanRunner.cs:480-495` |
| How 31's test harness compares a test's listed decisions with a run's | not read |

- **R647. When a circle could form, gates are fixed readers first, ties broken by key,**
  each new gate tested against those already fixed; the gate fixed last loses its term.
  The same source then gives the same gates, and a node only ever runs more. It completes
  R630.
- **R648. The derived half is not stored in `resolve.json`.** The runner builds it from
  `readers` with publish's own function. R233's two members stand.
- **R649. A package's own test still passes when a `needed` decision it did not name
  appears.** The builder reads how the copied harness compares decisions first, and stops
  if it compares the whole list.

Draft sentences the revision wrote for a row that did not run, reviewed in slice 6:
"Nothing that reads this step needed it on this job." and "The choice made here left no
step to run." Names it invented, none checked against factoryctl: the branches
`m40-area-13`, `-13b`, `-13c`; three parameters; fifteen class names; two data files; the
notice "not compared". None of the three plans has had a second independent read since
its revision.

### Twelve points of the plan for area 14, placements and markers, ruled 2026-12-26, each as recommended (R650 to R661)

Raised by the draft of area 14's plan
(`/home/factory/Projects/M40/scratch-plans/plan-27-placements-and-markers.md`). Read first,
in full: `milestone-size.md`'s table and notes; part 06 §§ 1 to 12 and 14 to 21; part 01
§§ 7.2 and 18; part 08 §§ 1.2, 6 and 11; part 09 §§ 3, 4.6, 4.10, 5 and 9.3;
`placements.md`; `macros-round.md`; `model-trials.md` Trial 1; plan 26; 31's
`MacroReply.cs`, `ReplySentences.cs`, `WorkflowMacroMechanics.cs` and the cited parts of
`AgentTurn.cs`, `PlanRunner.Placements.cs`, `SourceTemplates.Parts.cs` and
`SourceTemplates.Macros.cs`. By search: the rulings, plans 02, 13, 17, 19, 21, 23 to 25.
Not checked: what each step meets on 32's shape; whether a stub's output depends on its
prompt; whether the Api or the Web parses a macro row's id; production packages.

Area 14 is the placements plan, first in slice 5 (#1609). It holds: named placement forms,
`prompt.format` and the dialect's new version (macros round; #1546; steps 44, 48); a part
or a macro placed more than once, nesting, the numbered marker and one record row for each
placement (#1457, #1476); `prompt.markers`, the engine's two sentences and an author's own,
and the old wording taken out of each instruction (macros round; steps 45, 49). The
record's other members and the rerun comparison are area 15's; review, release, copy and
delivery are areas 16 and 17's.

| Fact | Basis |
|---|---|
| 120 agent nodes, none ordered; 10 have parts, 14 parts in all | counted by script, 31's shape with 31's hand edits |
| Step 48 rewrites 43 tags: 14 part placements and 29 macro placements | counted |
| 15 nodes place a macro; 5 are in packages that publish | counted |
| No fixture places a macro or a part twice, or nests one in another; 31 refuses each | counted; read, `SourceTemplates.Parts.cs:66-84`, `SourceTemplates.Macros.cs:83-104, 193-203` |
| 22 macro instructions carry the old wording, each as one whole line, and in every one the macro's only marker is inside that line; in 5 the line is the whole instruction | counted; read, `WorkflowMacroMechanics.cs:18-19` |
| A retry lists each fault's sentence and ends "Write the reply again, with each marker exactly as given above." | read, `AgentTurn.cs:129-135` |
| No deployed agent's instructions mention a marker | read, the agents' definition files |
| The numbered marker and both engine sentences are measured: 400 of 400 valid outside one scenario | measured earlier, `model-trials.md` Trial 1 |
| No plan before area 14 writes `prompt.format` | read, R482; plan 13 |
| Plan 26 tests a macro inside another macro's instruction, which 32 refuses until area 14's second plan | read, `DialectSentences.cs:325` |

- **R650. Area 14 is three pull requests, each with its own plan,** in this order: the
  placement forms; repeated and nested placements with the numbered marker; the marker
  sentences. The plans are then thirty-five.
- **R651. R634 is corrected to "`parts` and `ordered`".** Plan 26's line and test name are
  corrected to match.
- **R652. Plan 26's test of a macro inside a macro's instruction moves to area 14's second
  plan,** and plan 26 says so.
- **R653. Step 49 leaves the marker alone where the old wording line stood.** Where the
  instruction is then only the marker, the notice says it names no place. No phrase of the
  engine's is written into an author's instruction.
- **R654. A marker written without its number is a fault of its own, told in the retry:**
  "The reply has the marker for macro '<id>' without its number."
- **R655. The reply check's other sentences are the drafts in the plan's table,** reviewed
  in slice 6. A number the node never gave is told without the number (R20).
- **R656. The marker sentence stands after the body and before the schema and any retry
  text,** joined as R610 joins a question.
- **R657. The publish note for an author's own marker sentence is `own_marker_sentence`,**
  with the sentence in full as its reason.
- **R658. A trial is run on the stand-in model,** on the owner's word given here: 8
  fictional notes, the 3 instruction shapes step 49 leaves, 3 runs, 72 calls.
- **R659. A macro body's seven-day text is kept once for each placement,** keyed by the
  macro's id and the placement's number.
- **R660. The placement rows are built in area 14, at storage 13.**
- **R661. Steps 44 and 48 write no notice.**

The draft's own choices, not ruled, and given to the independent check: the dialect becomes
version 2.0.0 in the first plan and the others change it in place; a unit's `if` is decided
at the first of its placements that can be reached; step 49 takes out only a line that
matches the published wording exactly; the Web is not changed.

**Measured for R653** (2026-12-26, R658; the stand-in `gpt-5.6-sol`; 72 fictional calls,
none failed; `model-trials.md`). An instruction that is the marker alone gave a valid reply
in 24 of 24. An instruction that says "If …; otherwise nothing" gave a valid reply in 9 of
9 where its condition held and in 2 of 15 where it did not: the model wrote nothing, as
the author's words say, and the marker was missing. **Corrected the same day:** this note first said three migrated
instructions have that wording. They do not. With 31's hand edits laid over,
`letrozole_prescription_text` and the two `follow_up` files have no "otherwise nothing",
and each is offered only when its classifier answers yes. The clause survives in six files
of the two packages that stay refused (`house_style`, `notes.red_flags`, `notes.safety_net`),
which step 62 handles. Not shown: a retry; the deployed agent.

### Three points from the independent check of area 14's draft, ruled 2026-12-26, each as recommended (R662 to R664)

An independent reviewer who did not write the draft read it against the sources: not ready
to cut into three plans. Sixteen findings are decided by the sources. The reviewer called
no service. It also found the false statement in the trial's note, corrected above.

| Fact | Basis |
|---|---|
| The counts hold: 43 bare tags, 22 instructions with the old wording, 5 where it is the whole instruction, 7 in packages that publish | counted again by the reviewer |
| The first plan sends nothing new on the fixtures: every one of the 43 tags is a plain placement in a node or snippet body | computed |
| R653 applied by hand to all 22 gives what the draft says, with three exceptions: four folder macros match only by their qualified id; one has blank lines around the wording; `self_read` holds a second marker | worked by hand |
| "In order" was undefined for a macro inside a macro: three orders in the code and the draft disagree | read, `SourceTemplates.Macros.cs:76-77`, `BodyComposer.Units.cs:140, 166` |
| One edge-test file pins three replies with un-numbered markers | read, `edge-unruled-whitespace.json` |
| The Web finds a macro's box in the run diagram by its row id; with numbered ids nothing matches and the box shows "not run" with no error | read, `RunDiagram31.cs:296` |
| History prints "substituted, not sent" whenever `sent` is false, and R290 gives every unplaced part that value | read, `SubRows31.razor:86-89` |
| History prints a macro's site, not its id, so a macro placed twice shows two identical lines | read, `SubRows31.razor:44` |
| Nothing kept for life can hold patient text | read |

- **R662. Two one-line changes are made in the Web:** History says "not placed" for an
  unplaced part or snippet, and shows a macro placement's number. It is an exception to
  the Web waiting for Milestone 41 (R25), made because History would otherwise say
  something false.
- **R663. Where the old wording line holds a marker and the instruction holds the same
  marker elsewhere, step 49 removes the whole line.** It adds to R653; `self_read` is the
  one fixture case.
- **R664. An instruction that says "otherwise nothing".** The six files are reworded by
  hand in step 62. The notice step 49 gives for every instruction it changes carries this
  warning: "If this instruction tells the model to write nothing in some case, the reply
  will be refused in that case: a macro that is offered must have its marker in the reply.
  Decide whether the macro is offered with its `if` or its question." Measured: 2 valid of
  15 (`model-trials.md`).

**Corrected in the plans with no ruling:** the edge test named and its three pinned markers
numbered by hand; "in order" defined as the position of each offered marker in the text
sent; the numbered reply check given its own result type until the switch; one table of
the two marker shapes and one order of faults, with `0` not a number; the full numbering
order with snippets in a macro's body, macro folders and the marker sentence; the gates
section corrected against plan 25; each hand-written 32 package and conformance family
named in each switch; one diagram box for each placement, with a render test; plan 26
corrected first for R651 and R652; the dialect's version constant moved to the first plan's
switch; the marker counts (28 occurrences, 25 inline, 3 block); part 08 § 12's example,
whose order cannot come from the numbering rule.

**Carried:** to slice 6's review of sentences, that a retry speaks of "placement <n> of
macro '<id>'", a word the model never sees, and that no trial has measured a retry. To be
looked up in the revision: which plan renames `macro-folder` to R195's `macro_folder`.

### Four points the revision of area 14's plans left, ruled 2026-12-26, each as recommended (R665 to R668)

| Fact | Basis |
|---|---|
| R654 makes "no number" a fault of its own; it did not say whether the macro's placements are also reported as missing | read |
| R657 names the publish note; it did not say which `node` it carries for a macro's `classifier` struct | read |
| At 31 a marker for a macro this node never places is told as "not offered" | read, `MacroReply.cs` |
| Plan 26 tested a macro placed twice in one node; 32 refuses that until plan 28 | read |
| `macro-folder` is renamed to R195's `macro_folder` in area 15, with the record's other names | read, plan 02 line 269, plan 07 line 111 |

- **R665. A marker with no number gives only its own sentence.** The macro's placements
  are not also reported as missing. It completes R654.
- **R666. The publish note for an author's sentence in a macro's `classifier` struct is
  given once, naming the macro,** not once for each generated classifier. It completes
  R657.
- **R667. A marker for a macro this node never places is told as "a number it was not
  given", or "without its number" when it has none.** It changes 31's "not offered" for
  that case.
- **R668. Plan 26's test of a macro placed twice in one node is built in plan 28 only,**
  as R652 moved the nesting test.

Names the revision invented, none checked against factoryctl: the branches `m40-area-14`,
`-14b`, `-14c`; three parameters; a few record and class names; the Web's words "not
placed". None of the three plans has had a second independent read since its revision.

### Fourteen points of the plan for area 15, the record, kept values and reruns, ruled 2026-12-26, each as recommended (R669 to R682)

Raised by the draft of area 15's plan
(`/home/factory/Projects/M40/scratch-plans/plan-30-record-kept-values-and-reruns.md`). Read
first, in full: `milestone-size.md`'s table and notes; part 08, all of it; part 09 § 9.3;
part 02 § 1.7; R155 to R159, R173 to R181, R195, R212, R213; plan 07's tables and
decisions; plan 22's decisions; 31's `RecordRows.cs`, `RecordDocument.cs`, `VersionsRan.cs`;
the rerun door in `ConsultGenerationTransport.cs`. By search: every plan for "area 15" and
"slice 5"; parts 01, 04, 07 and 10; plans 02, 03, 08, 13, 15 to 17, 21, 23, 25 to 29; the
Web's History. Not checked: anything on 32's shape; which Api files at 32 read a row by
member name; whether a large real job's rows fit one activity; the round notes at source;
`TextRetentionSweep.cs` and V31's `RecordRoutes.cs` (the plan changes neither); production
records and settings.

By `milestone-size.md` area 15 is "the record at storage 13, and what is kept of patient
text". Storage 13 began in area 05. The area holds: the record's names and values held
back until slice 5 (R173, R174, R177's `limits` and `empty`, R195, `format` on every row,
`loops`, `previous_run`; #1550); `"x-patientData": false` and the author's claim, an
input's `leaves` and `equalsDefault`, a single closed value, and the reply's and prompt's
hash taken out of telemetry (the patient-data round); the rerun comparison (#1596). No
rewriter step falls here. Thirteen items carried by plans 02 to 28 were checked and hold;
`x-patientData` was carried to "slice 5" with no area named, and is put here.

| Fact | Basis |
|---|---|
| 31's six record goldens hold 77 node rows, 16 check rows, 8 deliverable rows, 6 delivery rows, 23 decisions | counted by script |
| In them the names change 101 `label`s, 349 flag members, 93 `itemNameHash`es, 36 `binding`s, 99 capitalised statuses | counted |
| The fixtures hold 77 inputs: 14 booleans and 10 enums, 2 numbers and 2 dates, 3 objects, 20 lists, 26 texts | counted, 31's shape |
| An input's entry in the record holds origins and hashes, and no value | read, `Jobs/ConsultGenerationState.cs:2717-2790` |
| The rerun door replays held inputs under the exact package version and refuses once they are dropped | read, `Jobs/ConsultGenerationTransport.cs:562-655, 718-727` |
| A rerun of a 31 job is compared by nothing | read, `ConsultGenerationTransport.cs:703-710` |
| The Web's History reads rows by member name: `label` in 8 places, a status word in 9 | read, `Web/Shared/History31/`, `Record31.cs` |
| One telemetry line serves prompt and reply, with a length and a SHA-256 | read, `Agents/PromptDiagnostics.cs:32-37` |
| No hash definition changes in this area | read, R203 |
| "The same engine version" was defined in no note | searched |
| The record's header is written once at the start | read, part 08 § 1.1 |
| The word `leaf` is already a member of an evidence entry, where it names a path | read, R534 |

- **R669. Area 15 is three pull requests, each with its own plan,** in this order: the
  record's names; what is kept; the rerun comparison. The plans are then thirty-seven.
- **R670. The delivery values of R195 are respelled in area 15,** not area 17, so the
  record changes spelling once.
- **R671. The Web's row reader gains one alias table, so it reads a record under both sets
  of names.** No view changes. It is a third small exception to R25.
- **R672. The record header's `status` is lower case for a 32 job;** the Api's job
  response keeps the shared words.
- **R673. A single closed value is kept in a member named `whole`,** as
  `"whole": { "value": true }`. The draft's `leaf` is not used: that word already names a
  path in an evidence entry (R534), and one word has one meaning.
- **R674. `equalsDefault` is `null` for an input with no default.**
- **R675. The publish note for an author's claim is `patient_data_claim`,** with the
  leaf's path as its reason.
- **R676. The 32 activity tells the telemetry line that the job is a 32 job;** a caller
  that says nothing keeps the hash, so no 31 path changes.
- **R677. The Api accepts `rerunOfJobId` on the start request in Milestone 40,** with no
  screen.
- **R678. Each row carries `rerun: { outcome, reason, counted, leaves }`.** The verdict is
  worked out by one rule and carried in the Api's job response; it is not stored in the
  sealed record.
- **R679. "The same engine version" means equal versions of what ran, equal
  hash-definition numbers and equal storage version,** not the engine's commit.
- **R680. A row with no partner, or not completed on either side, is `cannot_compare`.**
  No reason is added.
- **R681. A rerun where nothing is counted has the verdict `matches`.**
- **R682. A leaf that is neither kept nor claimed has a per-leaf outcome of `null`;** the
  row's whole hash is still compared.

### Twelve points from the independent check of area 15's draft, ruled 2026-12-26 (R683 to R694)

An independent reviewer who did not write the draft read it against the sources: not ready
to cut into three plans. Twenty-six findings are decided by the sources. No service was
called and the production store was not read. Eleven points were ruled as recommended. The
first was ruled after the owner asked how it clashed with earlier rulings, had the logging
filter checked, and asked which choice is best "if 31 is going to be retired before real
patient data".

| Fact | Basis |
|---|---|
| The counts hold: 101 `label`s, 349 flag members, 93 `itemNameHash`es, 36 `binding`s, 77 inputs with 24 a single closed value. Of the 99 statuses, 93 are on rows and 6 are header statuses | counted again by the reviewer's own script |
| Three engine log lines write hashes for every job: the prompt's, the reply's and the value's hash on each agent attempt, the value's and input's hash on every row, a hash on every render. They are in 31's frozen folder, and the scaffold copies them to 32 | read, `Api/V31/RunAgentNodeV31Activity.cs:93-112`, `StoredRunRecorder.cs:46-54`, `RenderNodeV31Activity.cs:47-55` |
| Part 08 § 8 and `patient-data.md` said the engine's activities log no output hash. Both were false | read |
| Every log record reaches Application Insights twice: through its own channel and as a console trace. For worker code, filters are set in `Program.cs`, which is shared and not frozen | read, `docs/CONFIGURATION.md:836-840`, `Program.cs:14-17`, Microsoft's isolated worker guide |
| A filter acts on a category and a level and cannot see a line's text. Two of the three classes log under their class name; the row recorder logs under the plain name `StoredRunRecorder`, which 32's copy would share | read; not run |
| A `rendered` row's `inputHash` is a hash of its own output text, so the comparison rule could never say `differs` for it | read, `V31/Templates/RenderTurn.cs:50` |
| Under R680 a row skipped the same way on both sides was `cannot_compare`, so a faithful rerun with a counted node behind a gate could never be `matches` | read; 6 skipped rows in one golden |
| 33 of the 36 agent rows in 31's goldens hold `inputHash: null` | counted |
| The versions a job records hold the catalogue's release references and the .NET and library versions, and no engine build | read, `V31/Run/VersionsRan.cs:35-50` |
| The sealed record's header is built at the seal and holds the final status. The ground the planning agent gave for R678 was wrong | read, `Api/V31/RecordSealer.cs:141` |
| History reads `loop`, two flags, a delivery attempt's outcome, status words and failure kinds directly in four views and four services | read, eight files |
| A record rebuilt after its sealed copy is deleted must hash to the stored hash, so an earlier 32 record on dev fails to open after each switch | read, `RecordSealer.cs:91-103` |
| The rerun door answers 404 for another account's job; the seven-day sweep is sound and does not change; no claim can put free text on a row | read |

Not checked: anything on 32's shape; Durable Functions' own payload limits; account closure
and the Api-side diagram; how long telemetry is kept and who reads it; whether real patient
data is processed at 31 today (the owner's fact, not the agent's to read); the logging
filter was read and not run.

- **R683. 31's three log lines stay as they are, in frozen code, on one condition: real
  patient data is not processed until R250's step is done and no 31 job can start.** The
  freeze holds. The condition is written in part 08 §§ 8 and 13 and in part 09 § 10, and
  the owner confirms it before that step is called done. For a 32 job the plan removes the
  hashes from 32's copies. Not chosen: one permitted edit to the frozen files; a logging
  filter in shared code, which would also drop the delivery line and the lengths. Patient
  data's ruling 14 was made without knowing of the three lines.
- **R684. A row in the same not-run state on both sides is `matches`** when status, skip
  reason and "not needed by" are equal, and `cannot_compare` when they differ. It amends
  R680.
- **R685. A `rendered` row's `inputHash` at 32 becomes a hash of what it read:** the
  template's body and its substitutions. If that needs a new hash-definition number, the
  revision says so and it is brought to the owner.
- **R686. The job response carries the number of rows counted, and a counted row the
  source had and the rerun lacks makes the verdict `cannot_compare`.** It adds to R681.
- **R687. A rerun that names a job of storage 12 or below is refused with a sentence.**
- **R688. A list of marked numbers or dates is kept, as the author's claim.** It reads R34
  with part 08 § 7.2: a list follows its element.
- **R689. A node typed `check_result` that is not a check keeps neither `passed` nor
  `total`.**
- **R690. R679 stands, with its real effect stated:** any release of the agents or formats
  catalogue, or a runtime patch, makes every later rerun `cannot_compare` for engine
  version; a new engine build with the same references counts as the same.
- **R691. Extraction rows are compared before the job-level test on the inputs' hash, and
  an agent row can get the reason `profile`.**
- **R692. The four History views may change the lines they need.** It amends R671's "no
  view changes".
- **R693. The verdict is stamped at the seal,** so it is in the sealed record's header and
  in the job response. It amends R678, whose stated ground was wrong.
- **R694. The origin `default` on a text input stays as R180 ruled.** It says for life that
  the value was the package's default. R109 withholds `equalsDefault` for a text for a
  stricter reason; the two are not quite consistent, and the owner was told.

**Corrected in the plans with no ruling:** hashes removed from 32's three log lines, with a
test over a capturing logger, and 32's row recorder given a category name of its own; R672
and R673 applied throughout; `equalsDefault` `null` unless every leaf is kept, nothing
written on a list's elements, kept values taken only from a validated value; on an object
format only leaves count; a `null` precondition hash is `cannot_compare`; one line for each
kind on what `runNeutralHash` covers; each row's comparison made by a point read of the
source row; the owner tested before anything about the source is looked at, with the answer
for another account's job byte-equal to "not found"; "an earlier 32 record still opens"
dropped, and the owner action after each switch to delete the dev 32 records and publish
the dev packages again; two more readers of `macro_folder`; lines about tests and a name map
that no longer exist removed; every shared code change listed; the Web's reader as a task
of its own before the switch, with a values map; the items carried by plans 22, 25, 26 and
28 each answered.

### Six points the revision of area 15's plans left, ruled 2026-12-26, each as recommended (R695 to R700)

| Fact | Basis |
|---|---|
| R203 says 32 has exactly one node hash definition number, 8, which changes in place while 32 is on dev | read |
| For a `computed` or check row, `runNeutralHash` covers the input without the run's facts, not an output | read, the provenance contract § 7.10; `PlanRunner.cs:757-758` |
| Versions up to 30 judged only a completed rerun | read, `ConsultGenerationState.cs:1374-1378` |
| R32 says the built-in `check_result` format marks `passed` and `total`; R689 says a node of that type keeps neither; a check's row keeps both by its own member list | read |
| A finished job is sealed lazily, on first read of its record | read, `RecordSealer.cs:120-128` |

- **R695. R685's new `inputHash` of a `rendered` row is part of node hash definition 8,**
  with no new number. Every `rendered` row's `inputHash` and every record hash in the 32
  goldens move.
- **R696. A run-dependent `computed` or check row is compared only when its run facts were
  equal;** otherwise it is `cannot_compare`. It corrects part 08 § 10.3 for those two kinds.
- **R697. A rerun that failed or was cancelled has the verdict `cannot_compare`.**
- **R698. The built-in `check_result` format's file is left unmarked.** It meets R32 and
  R689 together and moves no format hash.
- **R699. `whole` is carried by node rows and input entries only.**
- **R700. A rerun is sealed when it finishes,** not on first read.
  **Corrected 2026-12-27:** its ground was wrong. A job that ran is already sealed at its
  end, best-effort; only a cancel, a failed start or a failed seal is lazy. The ruling
  stands; what is missing is the verdict when a seal fails.

Names the revision invented, none checked against factoryctl: the branches `m40-area-15`,
`-15b`, `-15c`; the header's `rerun: { verdict, counted, missing }`; the log category
`StoredRunRecorderV32`; several class and member names. Not checked: whether the template
composer exposes every value a body read with a hash for each (R685 needs it); whether the
validator checks a date's form on the input path; whether the row store has a point read.
None of the three plans has had a second independent read since its revision.

### Sixteen points of the plan for area 16, the log, release and the recorded copy, ruled 2026-12-26, each as recommended (R701 to R716)

Raised by the draft of area 16's plan
(`/home/factory/Projects/M40/scratch-plans/plan-33-events-release-and-copy.md`). Read first,
in full: `milestone-size.md`'s table and notes; `review-delivery.md`; part 07 §§ 5 to 13;
part 08 §§ 7, 9 and 11; part 09 § 9.3; R23 to R46 on this topic, R107, R166, R188 to R191,
R201, R217, R237, R284 to R289, R295, R301; `clinician-sentences.md`'s two sections; 31's
`RecordRoutes.cs`, `RecordSealer.cs`, `DeliverV31Activity.cs`, `DurableDeliveryHost.cs`. By
search: every plan for "area 16" and "slice 5"; part 07 §§ 1 to 4; parts 01 and 10; plans
30 to 32; `AccountClosure.cs`, `TextRetentionSweep.cs`, `ConsultGenerationState.cs`; the
Web's History and Create. Not checked: anything on 32's shape; whether an activity can read
the job's own orchestration input; whether `|` is accepted in a partition key; what the
clipboard gives in Firefox and Safari; `DeliveryChannels.cs` in full; production records,
settings and the mailbox.

By `milestone-size.md` area 16 is "review, release, the recorded copy and the log". No
rewriter step falls here. It holds: the log `events`, the recorded copy, "Download record"
as a zip and the log on account closure (#1446); the release of a blocked deliverable
(#1524); the Web's smallest screens for both. Six items carried by plans 03, 07, 08, 25, 27
and 30 to 32 were checked and hold. Three rulings were carried by no plan from 01 to 32:
R106 and R237 (publish refuses a check's `message` built from data), R46 (a deliverable's
`onEmpty` sentence on its row) and R24 (an object-format deliverable that can be empty).

| Fact | Basis |
|---|---|
| The 25 fixtures hold 4 checks, all `terms_subset`, in two packages, and 64 deliverables, 4 with a check; two of the six record goldens hold a blocked deliverable | counted by script, 31's shape |
| `GET ConsultGenerationJobs/{jobId}/events` exists today: it is the progress stream. R286 gave the log the same path | read, `Jobs/ConsultGenerationTransport.cs:998-1000` |
| The sealer rebuilds a deleted record from every row in the job's partition and fails on an unknown section | read, `Api/V31/RecordSealer.cs:84-103`; `RecordDocument.cs:19, 66` |
| The delivery address is held only in the job's orchestration input | read, `ConsultGenerationOrchestratorV31.cs:25-49` |
| The sweep deletes the job's `text/` blobs and purges only the instance whose id is the job id | read, `Jobs/TextRetentionSweep.cs:99-131` |
| The record's routes answer one 404 for a missing job, another account's job and an older storage | read, `Api/V31/RecordRoutes.cs:222-253` |
| Account closure deletes each job's partition of rows, its blobs, its instance and its entity | read, `Auth/AccountClosure.cs:114-200` |
| R284 says "eight common members" and names seven | read |
| Two drafted sentences ("Only the account that ran this job can release/copy…") would tell another account that a job exists | read, `clinician-sentences.md` lines 261, 266 |

As the draft has security and patient data: only the job's own account may act, on every
route, with one byte-equal 404 for a missing job, another account's or a 31 job; what is
kept for life is an entry's number, kind, time, deliverable key, two hashes, the block's
kind, the check's key, the reason's hash, a copy's text hash and the account's id and
email, none of which can hold free text; the reason's text sits in a text blob of the job
and goes with the job's own sweep (R107), never in a row, a log line, an activity's input
or a history.

- **R701. Area 16 is three pull requests, each with its own plan,** in this order: the
  log, the copy and the zip; the release; the Web's screens. The plans are then
  thirty-nine.
- **R702. The log's route is `ConsultGenerationJobs/{jobId}/RecordEvents`.** It amends
  R286, whose path is the progress stream's.
- **R703. An entry has seven common members.** It corrects R284's "eight".
- **R704. The log has a partition of its own in the record's table,** at the cost of one
  added line in the shared account-closure code.
- **R705. The zip is a new route;** the record's JSON route stays as it is.
- **R706. A release sends to the address read when the job started.**
- **R707. A reason's line endings are made `\r\n`, its ends trimmed, and its hash taken of
  what is stored.**
- **R708. A reason is at most 2,000 code points.**
- **R709. The Api gives a reason's text to the job's own account while it exists;** no
  screen shows it in Milestone 40.
- **R710. A job's log holds at most 1,000 entries.** At the bound a copy is still made and
  is not recorded, and the page says so. A release is never refused for the bound.
- **R711. A copy may be recorded twice** when an answer was lost and the page tries again.
- **R712. The page keeps trying to record a copy every 5 seconds, then every 30, until it
  is closed.**
- **R713. The previous-run picker's change waits for area 19.** Until then a released
  deliverable is named as an input through the Api only.
- **R714. Another account's request answers "not found" (R166),** and the two drafted
  sentences that begin "Only the account that ran this job can…" are withdrawn.
- **R715. Area 17 takes the three rulings no plan builds** (R106 with R237; R46; R24), the
  first built first: until it is, a check's `message` made by joining text with a
  patient's value would be kept for life. No fixture does so.
- **R716. The fixture for the release run is a new example package, `release`,** whose
  check is built from a yes/no input (R201).

### Seven points from the independent check of area 16's draft, ruled 2026-12-26, each as recommended (R717 to R723)

An independent reviewer who did not write the draft read it against the sources: not ready
to cut. Two high findings broke the draft's own guarantees. Twenty-eight findings are
decided by the sources. Nothing was run; every finding is from reading.

| Fact | Basis |
|---|---|
| When no job entity exists for an id, the job route builds its answer from the orchestration of that id, with no owner check. A release orchestration has no entity, so its id (`<job id>|release|<n>`) would tell any signed-in account that the job exists and was released | read, `Jobs/ConsultGenerationTransport.cs:1729-1781`; the comment at `:348-352`; not run |
| The sweep deletes a job's text once and never lists the job again, so a reason written just after the delete would outlive it | read, `V31/RecordRetention.cs:36-55`, `Jobs/TextRetentionSweep.cs:110, 176-179` |
| A retried release with the same reason shares the winner's blob key and would delete it | read, the draft's step 1 |
| The blob store accepts two kinds of part and deletes only by whole prefix | read, `V31/RecordBlobStore.cs:119-147` |
| Closure purges only the orchestration whose id is the job id | read, `Auth/AccountClosure.cs:181` |
| The delivery runner, reused unchanged, would send "No document could be sent" for a blocked deliverable | read, `V31/Run/Delivery.cs:155-183` |
| Only `Sent` and `NotSetUp` are final outcomes of a send | read, `V31/Run/DeliveryRunner.cs:190-222` |
| The four new routes are sound on disclosure; the log's own partition keeps the record's rebuild intact; the bound of 1,000 has no race; the zip holds no text; closure deletes the reason blobs | read |
| The deciding check for every new route admits an unverified account; starting and rerunning need a stricter one | read, `Auth/AccountAuthorizer.cs:95-98`, `ConsultGenerationTransport.cs:194, 594` |
| The sweep's clock is the account's own setting | read, `TextRetentionSweep.cs:208, 348-362` |

Not checked: nothing was built or run; whether `|` is accepted in an orchestration id and a
partition key; anything on 32's shape; the storage account's lifecycle rule; whether the
path with no owner check discloses anything in today's code, where every orchestration id
is a job id.

- **R717. A release needs the same standing as starting a job** (`CanStartConsults`), so
  an unverified account cannot release. Reading the log and recording a copy need only the
  standing to use the app.
- **R718. During a drain the release door refuses with a sentence** asking the clinician
  to try again shortly.
- **R719. A send whose text is gone is a final outcome of its own,** recorded once, with
  no further try. 32's copy of the delivery runner gains that outcome.
- **R720. A release whose send failed or never started is scheduled again when the log is
  next read, up to three times,** and then recorded as failed with an alert to the
  operator.
- **R721. A released deliverable in a failed job can be copied, and its copy recorded.**
  R43's "a failed job gives nothing out" is read as being about delivery.
- **R722. A release on a job that came in by email goes to the message's sender** (R706).
- **R723. Sentences that say "7 days" go to slice 6's review;** every rule in the plan
  uses the account's own setting.

**Corrected in the plans with no ruling:** every job route refuses an id that is not a job
id before any read, and the fallback answers nothing unless the orchestration is a job's,
with a test over the existing job routes as well as the new ones; after writing a reason
the door reads the job again and, if the text is gone, deletes the reason and writes no
entry; a losing request deletes its reason only when it differs from the recorded one; the
blob store gains a delete of one blob; closure ends and purges release orchestrations by id
prefix before it deletes the log; one made-up released outcome is passed to the delivery
runner with the "no document" message off, and the host sends ids only; the writing
activity refuses a second delivery entry; each entry's stored hash is compared with the
computed one, and the contract says a chain cannot detect a deleted tail or a rewrite of
the whole log; one body for every refusal; the page stops retrying on answers that cannot
succeed; a job still delivering answers "not sealed"; three log lines by a send's result;
the release orchestrator counted by a drain; one function for each route carries the
preflight; the fixture's check can fail to run; 404 for no such deliverable on both doors.

### Five points the revision of area 16's plans left, ruled 2026-12-26, each as recommended (R724 to R728)

| Fact | Basis |
|---|---|
| R712 says "every 5 seconds, then every 30" and gives no count | read |
| R288 and R301 do not cover a hand selection that runs across two notes or beyond a note | read |
| The 403 for an account that cannot yet release comes before the job is read | read, plan 34's order of checks |
| R716 names a yes/no input for a failing check only | read |
| Whether a check may carry an `if`, and whether a skipped check blocks its deliverable | not verified; plan 34 stops the builder if not |
| A job id is `Guid.NewGuid().ToString("N")`. The job route's fallback with no owner check answers only while an orchestration exists for an id and no entity does; the entity is signalled before the orchestration is scheduled, so a short window can exist, in which the answer holds a runtime status and no text | read after the check, `Jobs/ConsultGenerationJobStarter.cs:320`, `Jobs/ConsultGenerationTransport.cs:1729-1781`, `V31/V31JobStarter.cs:247, 280` |

The last fact corrects how the planning agent first reported the review's first finding:
it said "any signed-in account" could learn of a release. A caller needs the job's id,
which cannot be guessed. The correction in plan 33 stands and also closes today's window.
Not verified: whether an entity's own instance id reaches the same path.

- **R724. A copy's retry is tried 12 times at 5 seconds, then every 30 seconds.** It
  completes R712.
- **R725. Only a hand selection that lies wholly inside one released note is recorded.**
  Any other is still copied by the browser and not recorded, and the page says so.
- **R726. An account that cannot yet release is told the draft line "Your account can't
  release documents yet.",** reviewed in slice 6.
- **R727. The example package `release` makes "the check did not run" by a second yes/no
  input read by the check's own `if`.** The builder stops if a check cannot carry an `if`
  or a skipped check does not block. It adds to R716.
- **R728. A release's send is one orchestration for each try,** with the id
  `<job id>|release|<entry number>|<try>`.

Names the revision invented, none checked against factoryctl: the branches `m40-area-16`,
`-16b`, `-16c`; the routes and function names; four refusal codes; seven draft sentences
for slice 6. None of the three plans has had a second independent read since its revision.

### Fifteen points of the plan for area 17, delivery, ruled 2026-12-27, each as recommended (R729 to R743)

Raised by the draft of area 17's plan
(`/home/factory/Projects/M40/scratch-plans/plan-36-delivery.md`). Read first, in full:
`milestone-size.md`'s table and notes; `review-delivery.md`; part 07 §§ 1.1, 1.3, 2.5, 2.7,
3, 5, 6.3, 9 to 13; R24, R41, R43 to R46, R106, R166, R177, R188 to R191, R237, R299, R377,
R405; `DeliveryChannels.cs`, `DeliverV31Activity.cs`, `DurableDeliveryHost.cs`,
`Delivery.cs`; `GraphMailClient.SendMailAsync`; `ConsultDocumentPdf.Render`;
`EmailIntakeReply.Compose`; `DeliveryRow31.razor`; Microsoft Learn on `sendMail` (Graph was
not called). By search: every plan for "area 17"; plans 05, 20, 23, 30, 31, 33 to 35;
`DeliveryRunner.cs`, the PDF walker's table code, `PlainConversion.cs`; parts 02 and 03.
Not checked: anything on 32's shape; whether a footer moves body text in the PDF library,
or how it lays out a table across pages; the mailbox's own copy setting; parts 01, 08 and
10 beyond searches.

By `milestone-size.md` area 17 is "delivery: email, PDF, the `form` origin"; nothing of
the `form` origin is left for it (R405). It holds: publish's refusal of a check's `message`
built from data, of a folder listing both `email` and `pdf`, an object-format deliverable
that can be empty and a deliverable's `onEmpty` on its row (R106 with R237, R191, R24,
R46); `bodyHash` and `attachments`, what a message says of a blocked deliverable and a
failed job, Sent Items off, the PDF footer and the hashes in History (R188, R190, R189;
#1443); grid tables in the PDF and the Web's preview (R377). Eight items carried by plans
05 to 07 and 30 to 35 hold, but plans 05 and 06 say grid tables go "in the PDF, the Word
file and the Web", and no Word file is made anywhere in the product.

| Fact | Basis |
|---|---|
| The fixtures hold 64 deliverables, all on `markdown_block`; all 25 delivery lists are `["pdf"]`; none is bundled | counted by script |
| 4 checks, all `terms_subset` with a literal sentence; none builds a `message` from data | counted |
| One conformance package, `checked-note`, lists both `email` and `pdf` in a folder | searched |
| 31 has no rule against a `message` built in an `object` | read |
| A check skipped by its own `if` releases its deliverable; only a check that failed to run blocks. So R727's way does not make the fixture block | read, `V31/Run/PlanRunner.Deliverables.cs:98-105`; part 07 § 2.7 |
| Division by zero in a rule gives `null`; it does not fail the rule | read after this round was ruled, `V31/JsonLogicFunctions.cs:104`; part 03 line 558 |
| The Sent Items flag is one flag in the one function all eight senders call, 31's frozen channel among them | read, `Email/GraphMailClient.cs:488` |
| Graph saves to Sent Items by default; a mailbox set to always keep a copy of mail sent on another's behalf keeps it whatever the flag says | read, Microsoft Learn |
| A message body is fixed text, titles and the History link, and holds no document text | read |
| A PDF is made afresh at each attempt, encrypted with a new key | read, `ConsultDocumentPdf.cs:171-178` |
| The PDF maker takes the job id from its caller; 31's frozen channel and the 5 to 30 reply both pass it | read |
| The PDF maker picks its standard path by testing for 31's pipeline exactly | read, `ConsultDocumentPdf.cs:154` |
| No fixture has a line that begins like a grid table | searched |

- **R729. Area 17 is three pull requests, each with its own plan,** in this order: the
  publish rules and a deliverable's `onEmpty`; the delivery row, messages, Sent Items and
  the footer; grid tables. The plans are then forty-one (first written as forty-two: the agent added three for area 17 where two were due; counted again 2026-12-27 from the plan files).
- **R730. Publish refuses a check that takes its whole result from another node's value.**
  Otherwise a `message` another node built from data would be kept for life. It narrows
  R237.
- **R731. A rewriter step takes `email` out of a migrated folder that lists both `email`
  and `pdf`,** with a notice.
- **R732. A deliverable's row has `empty: { action, sentence }`,** `null` when the
  deliverable was not empty.
- **R733. Every attempt records its hashes, and the row carries the accepted attempt's.**
- **R734. A bundle is hashed as the one zip** (R188).
- **R735. `bodyHash` is of the body with `\r\n` line endings;** the plan says a receiver
  may not be able to reproduce it.
- **R736. Sent Items is off for every message,** operator alerts and the address-check
  message among them.
- **R737. A PDF of a job at versions 5 to 30 carries the job id in its footer too.**
- **R738. Every delivery message of a job names a blocked or held deliverable; a release's
  message names nothing else** (R190, R44).
- **R739. A failed 32 job's message goes to any job with an address and emailing on,** and
  is recorded as a delivery row with no deliverable.
- **R740. Text that looks like a grid table becomes a table at 32.**
- **R741. Sent Items off and the footer reach production's 31 and older jobs at the deploy
  that carries the second plan,** before 32 is on.
- **R742. History's lines for the hashes are the plan's drafts,** reviewed in slice 6.
- **R743. R727's way is withdrawn: a check skipped by its own `if` releases, by the code.**
  As ruled, the example package `release` was to make "the check did not run" by a second
  input the check's rule divides by. **Read the same hour, after the ruling: a division by
  zero gives `null` and does not fail a rule, so this way does not work either.** The
  planning agent asked before reading; the point goes back to the owner.

### Nine points from the independent check of area 17's draft, ruled 2026-12-27, each as recommended (R744 to R752)

An independent reviewer who did not write the draft read it against the sources and ran
two measurements of its own, offline: Markdig 0.41.3 with 31's extensions with and without
grid tables, on about 60 texts; and PDFsharp-MigraDoc 6.2.4 with the repository's fonts and
margins. Its verdict: not ready to cut. Sixteen findings are decided by the sources. No
service was called.

| Fact | Basis |
|---|---|
| With grid tables on, a line of only `+` and `-` that begins `+-`, followed by a line that does not begin with `|`, makes the next line appear twice, in the HTML and in `plain()`. "Dose:" / `+----------+` / "Metformin 500 mg twice daily" gives the dose line twice | measured, Markdig 0.41.3 |
| A row with more cells than the opening rule loses the extra cell's text | measured |
| The search behind R740 looked for `+--` and `+==`; the trigger is `+-`. No fixture, test or contract file has a line beginning `+-`, `+=` or `+:` | searched again |
| A check's row does not keep the value's `message`. It keeps `failWith`, read as a literal from the rule, "never the value's own `message`", since a value may carry model-written text. So the risk stated under R715 does not exist in the row writer | read, `V31/Run/RecordRows.cs:168-205` |
| A check built with `object` has `failWith: null` on its row | read |
| A check's row keeps `passed` and `total` by name, for life | read, `RecordRows.cs:179-180` |
| Three Web call sites pass the constant 31 to the Markdown preview | read, `RunView31.razor:68`, `MarkdownInput.razor:28`, `LetterDetailsCard.razor:119` |
| The PDF library does not split a table row across pages; a tall row runs off the page, and a test that looks only for the words still passes | measured |
| A footer line moves no body text and adds no page, on a 7-page document of paragraphs | measured |
| A record is sealed when a job is finalized and never reopened | read |
| `plain()` runs two paragraphs in one cell together with nothing between, and joins a paragraph after a table to the table's last line | measured |
| Every send goes to the address read at the start; no caller's value reaches an address, a subject, a body or a file name; nothing reads Sent Items | read |
| A check blocks as "could not run" only when it ends failed: its `if` or rule fails at run time, or its value does not fit the check result format | read, `PlanRunner.Deliverables.cs:102-105`, `PlanRunner.cs:393, 423, 429` |

Not checked: anything on 32's shape; whether a newer Markdig fixes either fault; the
mailbox; production packages.

- **R744. The example package `release` makes "the check did not run" by taking the
  check's `pass` with `first` from a list a second yes/no input can leave empty.** `pass`
  is then `null`, the value does not fit the check result format, the check fails on its
  own and the deliverable is blocked. It replaces R727 and R743's remedy. Not run; plan 34
  still stops the builder if the fixture does not block.
- **R745. 32's document pipeline never drops or repeats a line, held by a test.** The
  planning agent measures the newest Markdig first. If the fault remains, a guard before
  parsing stops a `+-` line from opening a table unless a `|` line follows, and stops a
  table whose row has more cells than its rule. It amends R740.
- **R746. A check's row keeps `failWith` as a literal read from the rule, never from the
  value, for a check built with `object` too.** Publish requires that check's `message`
  member to be a literal string or `null`. This is what R106 with R237 guards.
- **R747. In a check built with `object`, `passed`, `total`, `uncovered` and `untested`
  must be `null`.**
- **R748. A check may read another check's result.** It narrows R730 to nodes that are not
  checks.
- **R749. A failed 32 job is finalized first and its message sent after;** the send is
  recorded as a `delivery` entry in the log, not as a row. It amends R739.
- **R750. `plain()` puts a line break between two blocks in one cell and after a table.**
- **R751. The Web's three call sites pass the job's own spec version,** so the screen and
  the PDF use one pipeline. It is a fourth small exception to R25.
- **R752. A point about today's email intake code stays out of this plan.** The reviewer
  found it by reading; the owner was told and decides whether to open an issue. Its
  detail is not written here, since this repository is public and the code is in use.

**Corrected in the plans with no ruling:** the table test compares each word's place with
the page, and the walker's behaviour is stated for a row taller than a page, a span taller
than a page and a word wider than its column; the escape function needs no change; every
lock moves by `plain_conversion`'s new version; the tests the first plan turns red are
named; the publish rule on a check is a test of the rule's form; 32's channel hashes before
it sends and catches the timeout itself; a blocked deliverable that no mail kind delivers
is not announced; types placed in the right project; `docs/CONFIGURATION.md` on Sent Items;
8 deliverable rows in the goldens, 7 gaining `null` and 1 the struct; "the Word file"
removed from plans 05 and 06, since no Word file is made.

**For the owner to confirm, not ruled:** Sent Items on the production mailbox after the
deploy. Microsoft's pages describe a mailbox setting that keeps a copy whatever the flag
says, for mail sent on another's behalf, and do not say whether it applies to how the
engine sends.

**Measured for R745** (2026-12-27; a throwaway project,
`/home/factory/Projects/M40/scratch-area17/markdig-latest/`; 31's thirteen extensions with
grid tables added; fictional text; the only network use was a package restore). The newest
stable Markdig is 1.8.0.

| Case | 0.41.3 | 1.8.0 |
|---|---|---|
| A `+-` rule line followed by ordinary text (the dose case, a numbered list, in a block quote, in a list item) | the next line appears twice | not repeated |
| A row with more cells than the opening rule | the extra cell's text is lost | lost |
| A well-formed table, a column span, a row span | sound | sound |
| 500 generated texts, grid tables off | 0 faulty | 0 faulty |
| 500 generated texts, grid tables on | 66 faulty (lost in 28, repeated in 42) | 24 faulty (lost in 24) |
| The same, with a guard that compares | 0 faulty | 0 faulty |

So a guard is needed on either version: 1.8.0 cures the repeated line and still loses
text. With grid tables off the two versions differ on 1 of 700 generated texts, so a move
to 1.8.0 would change 31's bytes. A pre-pass that escapes a bad rule line was tried and
fails inside a block quote, and writes a visible backslash inside a code fence. Not read:
Markdig's release notes; any version between the two. The texts are generated: no real
model reply or converted file was measured.

### Six points the revision of area 17's plans left, ruled 2026-12-27, each as recommended (R753 to R758)

The facts are those of "Measured for R745" above, and:

| Fact | Basis |
|---|---|
| A pre-pass that escapes a bad rule line fails inside a block quote, and writes a visible backslash inside a code block | measured |
| A comparison of the words rendered with and without grid tables costs about 33 ms on a 49,000-character document | measured |
| The Profile card's letter preview shows no job and no package | read, `LetterDetailsCard.razor:119` |
| A rule that reads another check, or chooses between checks, holds no literal sentence of its own | read |

- **R753. Markdig stays at 0.41.3, and the guard of R745 is a comparison:** a 32 document
  uses grid tables only when the words it renders with them equal the words it renders
  without them. It replaces the guard R745 described.
- **R754. When the guard trips, the whole document goes without grid tables,** with one
  log line and nothing said on screen. It is looked at again with the first real
  converted files.
- **R755. A table that does not fit the page is drawn stacked:** each row a short block,
  each cell a paragraph led by its column's heading.
- **R756. The row of a check that reads another check, or chooses between checks, has
  `failWith: null`.**
- **R757. The Profile card's letter preview stays at 31 until area 20.** R751's three
  sites are two in this area.
- **R758. A failed job with no address, or with emailing off, leaves no log entry.**

Names the revision invented, none checked against factoryctl: the branches `m40-area-17`,
`-17b`, `-17c`; the activity `write-job-failed-delivery-v32`; four refusal sentences and two
log lines as drafts; several class and parameter names. Not checked: whether the Word
converter's own tables pass the guard; whether the PDF library lets the walker measure a
table before drawing it; whether R744's rule types under plan 20's checker. None of the
three plans has had a second independent read since its revision.

## Area 18, the migration's last steps, the bulk publish door and the sentence list, ruled 2026-12-27 (R759 onward)

### Thirteen points of the first draft, each as recommended (R759 to R771)

The draft is in a scratch folder, `plan-39-last-steps-proof-and-republish-door.md` (432
lines, nine tasks in three parts), and not in the repository. No service was called for it.

| Fact | Basis |
|---|---|
| 25 fixture packages; 22 publish at 31; three do not | counted by script; read |
| The two example packages with macros hold 14 and 15 macros. In each, 7 instructions hold no marker and 3 say "otherwise nothing" | counted |
| `example-macros` has 16 open notices from 31. Three of 31's notes call a choice "the owner's" | read, its hand-edit notes |
| `example-nested-note`'s one open edit is a loop bound: 120,814 steps against a limit of 10,000 | read; R136 |
| One gate serves every operator route: 401 with no account, 403 unless the account is listed as an operator | read, `Jobs/AdminDrain.cs:179-190` |
| The publisher moves a pin only while it is exactly the old version, and still as it was read | read, `Api/V31/V31PackagePublisher.cs:351-378` |
| The engine does not publish a public package. The content repository's own CI publishes one, on a tag | read, `scripts/check-workflow-package-v31.cs:7-14`, `scripts/stamp-workflow-package.cs:13-20` |
| 31's restore door writes only an account's own package at an older version. It cannot set a pin to a public package or to a 31 version | read, `Api/V31/RestorePin.cs:93-150` |
| Production had 11 versions at 31, 4 accounts and 3 distinct pins on 2026-12-24 | the other agent's read; not checked by this agent |
| `clinician-sentences.md` holds 63 drafts and a section of new ones; two rows are withdrawn | read; not counted again |

Not checked: anything on 32's shape; what the rewriter leaves in the two macro packages
after plans 26 and 29; whether the engine's identity may write the public registry, which
is a production setting; how long one republish takes against the host's request limit;
the draft sentences one by one.

- **R759. Area 18 is three pull requests, each with its own plan,** in this order: step 62
  and the proof over the fixtures; the bulk publish door; the list of drafted sentences.
  The plans are then forty-three (first written as forty-four, by the same miscount).
- **R760. The sentence list is gathered in area 18, as its third pull request.** The owner
  rules the wordings at a sitting of the owner's choosing (R85, R87), and the ruled
  wordings are applied in area 20. Sentences that area 19 adds are added to the list by
  area 19's plan.
- **R761. The door does not publish a public package.** It answers "not republished:
  public" for one. The operator republishes a public package by a tag in the content
  repository, as today, and the door then moves each pin that is exactly the old version
  to the new one. An account on `latest` follows by itself. It amends R59, which had the
  door publish the public packages too.
- **R762. Three choices that 31's hand-edit notes left to the owner stand as the agent
  made them,** in the two example packages no account uses: `silent_reminder` is dropped;
  `wrap_up` names its own place, after `sign_off`'s; `house_style`'s classifier asks its
  question of the draft alone. The owner is told in the pull request and not asked for
  each.
- **R763. The agent writes each generated classifier's `question` in the three packages of
  step 62,** lists them in the pull request, and the owner reads them with the run on dev.
  No ruling is taken for each.
- **R764. The door formats a package before it publishes it again, and its answer says
  so.** "The same content" in R59 then means the same meaning: the source hash may move
  when a later formatter writes the stored form differently.
- **R765. A run of the door is recorded in the script's record file in the operator's
  folder,** as at 31, and the new version's publish record carries `republishedFrom`. No
  table of runs is added to the engine.
- **R766. The migration report's member for a reading on dev is
  `review: { outcome, jobId, readAtUtc, changes, wrong }`.** R211 named `changes` only.
- **R767. The door takes one package for each call, and a second route lists the packages
  it would take,** as 31's migrate door does. The script walks the list. It changes R59's
  "it takes every 32 package in use" to the script's work, so one slow package cannot fail
  a whole run.
- **R768. How a pin is set back is asked in area 20's plan.** R161 wants a script, the
  migration round forbids a restore door, and 31's restore door cannot set a pin to a
  public package or to a 31 version.
- **R769. The door is tried on dev only before the switch.**
- **R770. Two step numbers are written into part 09's step table by the agent:** 57c, the
  template rewrite of R621, and 63, the step of R731 that takes `email` out of a folder.
- **R771. The runs on dev are read by an agent the owner starts after the dev deploy,**
  with a fictional account. It is not a task of the build: a builder deploys nothing and
  has no sign-in on dev.

### After an independent check of area 18's draft, eight points, each as recommended (R772 to R779)

The check (2026-12-27, a reviewer that did not write the draft; read only, no service):
not ready to cut, twenty findings. The agent read the code behind four of them.

| Fact | Basis |
|---|---|
| The publisher the door would reuse writes the publishing account's pin by itself, with no test of its old value. A pin on `latest` would become an exact pin | read, `V31PackagePublisher.cs:398-422` |
| Every publish moves the "latest" pointer | read, the same file, line 402 |
| The only rule in code for "an account's own package" is a name that starts with `acct-` | read, `WorkflowPackageNaming.cs:105` |
| Production's third package in use is an account's own copy named `test/general/general` | the other agent's read of 2026-12-24; not checked by this agent |
| The deployment's default package is an app setting, which the door cannot move | read, `WorkflowPackagePinResolver.cs:62-69` |
| `example-macros-warnings` has 18 open hand edits, not 16; one more of them, `self_read`, is a choice | counted from its `notices.json`; the reviewer read 31's test |
| `example-nested-note` needs a third file changed: its classifier gets a `question` | read by the reviewer, plan 23 |
| A version published by the content repository carries no mark of the version it replaces | read by the reviewer, the check script's options |

**The agent's errors in the first round:** Q3 was asked before the publisher's pin write
was read, and the facts table gave 16 notices for both macro packages; it is 16 and 18.

**Corrected with no ruling,** since a source decides each: the door gets its own publish
path that writes no pin, and then moves a pin only when it is exactly the old version; an
exact deployment default is reported as "move the setting by hand"; the "before" file is
never overwritten, the script refuses a record made for another engine and refuses a
folder inside a git work tree; the door's logic is registered on every host; the contract
files are named as they are, and `publishedBy` gains a value; no preflight on the route;
the step order as plans 23 and 36 have it; the formatter's changes listed file by file;
the plan says no tool of this area undoes a write run; the door passes the verified
owner's id to the publisher; Part C's list is reconciled against each plan's own list and
covers Web markup, shared mail code and hand-written notices; small counts and two weak
tests. One finding on today's operator gate is the point already known from area 16 and
is not written here.

- **R772. A pin is moved to a public package's new version only by a call that names
  `to`,** and the door refuses unless `to` is a 32 version of the same package, newer than
  `from`, and equal to it in source apart from the manifest's `version`. So a tag that
  also changed content moves no account. It completes R761.
- **R773. The door refuses to republish a version that is not its package's latest,** and
  reports it.
- **R774. "Public" to the door means held in a public registry.** Anything in an account's
  registry is the account's own, whatever its name. How production's third package is
  stored is not checked; a message for the other agent asks
  (`message-third-package-storage.md`).
- **R775. When a version already exists whose `republishedFrom` is `from`, the door moves
  the pin to it and publishes nothing new.** Two calls at the same moment can still make
  two versions; the plan says so and adds no lock.
- **R776. The agent chooses for `self_read` too,** and tells the owner in the pull
  request. It widens R762 to a fourth choice.
- **R777. A filled `review` entry is kept in a file beside the script's record.** `review`
  is absent from the report inside a published version, and optional in the schema. It
  narrows R766.
- **R778. A model swap and the door's run happen inside a drain.**
- **R779. `changes` in `review` is one of R211's three words, or `null` when the run could
  not be read.**

Not checked by the reviewer or the agent: anything on 32's code, since none exists;
production or dev; the settings store's conditional write; factoryctl's branch names.

**Read after R774** (2026-12-27, `WorkflowPackageBlobContainerFactory.cs:118-121`): when a
public container is configured, a name that does not start with `acct-` is read from the
public container alone, and the engine's writer writes only the private containers. So
"held in a public registry" and "a name outside `acct-`" give the same answer, and by R774
the third package in use, `test/general/general`, is public too. R774 does not settle who
republishes it. The agent asked for R774 before reading this file; the point goes back to
the owner with the plans' leftover points.

### Seven points the revision of area 18's plans left, ruled 2026-12-27, each as recommended (R780 to R786)

The facts are those of "Read after R774" above, and: the revision resolved two things with
no ruling (R775 is checked before R773, since after a first call `from` is no longer the
latest; the step order is read from plans 21, 23, 25, 26 and 36 as one order).

- **R780. Plan 40 stays as it is on what is public: the door asks the registry.** Who
  republishes the third package in use is ruled after the other agent's reply to
  `message-third-package-storage.md`.
- **R781. "Equal in source" in R772 is tested after each version is formatted in memory,**
  not on stored bytes. So a tag made after a formatter change still moves its exact pins.
- **R782. The door carries a migrated package's migration report to the republished
  version unchanged.**
- **R783. The script refuses a write run when the engine is not draining.** It completes
  R778.
- **R784. The `to` call is tested on substitutes only before the switch, and first run for
  real in area 20.**
- **R785. `republishedFrom` on the stamp is optional, and absent unless set.** The shape of
  31's `migratedFrom` was not read.
- **R786. Plan 39 keeps its test that every numbered rewriter step of part 09 is built.**

`self_read`'s choice is the builder's, told in the pull request (R776). Names the revision
invented, none checked against factoryctl: the branches `m40-area-18`, `-18b`, `-18c`; the
functions `OperatorRepublishPackages` and `OperatorRepublishPackagesList`;
`PublishWithoutPinAsync`; `republishedFrom` and `operator-republish`; the script
`republish-packages-v32.cs` and its options; `migration-reviews.json` and `--review-out`;
`sentence-review.md`; ten sentences as drafts. Not checked: anything on 32's code; the
stamp schema's shape; the settings store's write under two writers; how long a republish
takes; what the rewriter leaves in the three packages at 32. None of the three plans has
had a second independent read since its revision.

## Area 19, Create and History at 32, ruled 2026-12-27 (R787 onward)

### Eleven points of the first draft, each as recommended (R787 to R797)

The draft is in a scratch folder, `plan-42-create-and-history-at-32.md` (252 lines, five
tasks in two parts), and not in the repository. No service or model was called for it. The
area is small: R25 keeps History's work the smallest, the Web's gates are `>= 31` (plan
01, D10), and plans 01 to 38 each made their own Web change. Of sixteen items carried
here (first written as fifteen), three are this area's (the picker of R713, the sentences of R760, the proof), eleven
are built by earlier plans and two are area 20's (R757; applying the ruled wordings).

| Fact | Basis |
|---|---|
| The previous-run picker lists only rows whose `state` is exactly `released` | read, `PreviousRunPicker.razor:201-210` |
| The Api offers a blocked row of a 32 run when the log holds a release and the chain holds | read by the drafter, plan 34 |
| The log's route answers 500 for a broken chain | read by the drafter, plan 35 |
| The browser's Verify button uses 31's replay and 31's hashing, for any job | read, `RecordCheck31.cs:4-5, 88, 101` |
| ~~No plan from 01 to 41 names that file~~ **False:** plan 07 changes a sentence in it (`plan-07-extraction-rows.md`, lines 70 and 220). No plan changes which library it uses | corrected after the independent check |
| Help shows its model-errors section only when the engine admits 31, under a note that names 31 | read, `Help.razor:89, 180` |
| Two Profile cards say "Only specVersion 31 workflows use …" | read, `TimeZoneCard.razor:16`, `LetterDetailsCard.razor:15` |
| The service worker stores nothing it fetched, and the Web writes no run text to local storage | read by the drafter |

Not checked: anything on 32's code (every line number is 31's); whether the row route
serves a hand-released row's text for the picker's read; the corpus's size and the time of
the tests over 25 records; the Web bundle's growth with both replay libraries;
factoryctl's branch names.

- **R787. Area 19 is two pull requests, each with its own plan,** in this order: the
  picker, the record check and the three notes; the corpus and the proof. The plans are
  then forty-four (first written as forty-five, by the same miscount).
- **R788. The picker lists a deliverable released by hand in the same words as one
  released by its checks.**
- **R789. For a run whose log cannot be read, the picker lists that run's check-released
  deliverables only, and says the log could not be read.**
- **R790. The browser's record check uses 32's own replay and hashing for a 32 job,**
  chosen by the job's version.
- **R791. The three notes that say 31 are changed in area 19** (Help's model-errors note
  and its gate, the time-zone card, the letter-details card), as draft sentences added to
  plan 41's list. The letter preview itself stays area 20's (R757).
- **R792. A corpus of the 25 fixtures at 32 is kept in the repository for the Web's
  tests,** written by an engine test behind an export variable, as goldens are.
- **R793. The plan keeps a test that no screen says "31" for a 32 job,** with exclusions
  for ids, hashes and dates.
- **R794. 32's job, rows, record and log answers set `Cache-Control: no-store`.** Where
  the header is set in shared code it reaches 31's jobs too, and the plan names that as a
  shared change, as R741 does.
- **R795. When the proof fails, a builder may fix in the Web only a crash, a false
  statement on screen, or a wrongly blocked Start,** each listed in the pull request.
  Anything else is a block.
- **R796. History says nothing more on a 32 job that is a rerun.** The verdict line waits
  for Milestone 41 (R25, R159).
- **R797. The Rerun button on a 32 job whose file the sweep dropped stays as it is:** the
  Api's refusal is shown after the press. A button that knows beforehand is Milestone
  41's.

### After an independent check of area 19's draft, five points, each as recommended (R798 to R802)

The check (2026-12-27, a reviewer that did not write the draft; read only, no service,
nothing built or run): not ready to cut, fifteen findings. The agent read the code behind
four of them.

| Fact | Basis |
|---|---|
| The row route offers a deliverable's text whenever it hashes right, with no test of whether it was released | read, `V31/RecordRoutes.cs:167-200` |
| The account is checked on that route, and Create sends the Api a reference, not the text, so the gate at Start is the real one | read by the reviewer, `RecordRoutes.cs:239-246`, `Consults.razor:4111` |
| By plan 34, reading a run's log also schedules any release whose send is still owed | read, `plan-34-release.md`, lines 135 and 273 |
| Profile draws both cards only when the engine admits 31 | read, `Profile.razor:890, 1282, 1656` |
| The three notes' exact words are pinned by three existing Web tests | read by the reviewer |
| The rows and record answers are built in 31's frozen folder; plan 01's shared shell wraps them | read by the reviewer; plan 01, Task 3 |
| The events stream sets `no-cache` | read by the reviewer, `ConsultGenerationTransport.cs:2693-2708` |
| Two real SNOMED ids with their terms are in the public fixtures already, in 21 files | counted |
| The Web's tests link the engine's goldens; no engine test writes into the Web tests' folder | read by the reviewer |
| A corpus with texts would be about 2.5 to 5.5 MB in 150 to 175 files | the reviewer's estimate from 31's sizes; not measured |

**The agent's errors in the first round:** the fact that no plan names the browser's
record check (plan 07 does; corrected in place above), and the count of carried items.

**Corrected with no ruling,** since a source decides each: R794 becomes a task of the
first pull request, with tests, the header set in the shared shell and on refusals too;
the three existing tests that pin the notes are listed as turned, and each new sentence is
appended to plan 41's list in the task that adds it; the corpus holds each deliverable's
composed text, and the check's proof shows a hash line and a replay line true for each;
the corpus follows the goldens (the engine's golden folder, `GOLDEN_UPDATE_V32`, linked by
the Web's tests, failing when a file is missing); the picker's log read has its own error
handling, a failed read is tried again at the next expand, and the false line after a
failed fetch is replaced; a test that an unlisted blocked row's text is never fetched and
that no release reason reaches the page; Profile's gate changed with Help's; R793's test
reads text only and covers Profile; tests that could not fail replaced; tests for the
preview call sites (R751) and the run diagram; each plan with its own browser run,
documents and verification.

- **R798. `no-store` is also set on the events stream and on the record's zip.** On the
  stream it replaces `no-cache`, a shared change reaching every version. It widens R794.
  **Corrected 2026-12-27 (R866):** the stream already answers `no-cache,no-store`, written
  by .NET's stream result; nothing replaces it.
- **R799. Expanding a run in the picker reads its log, and so can schedule a send that a
  recorded release still owes** (R720). That is accepted, and the plan says so.
- **R800. The words of the three notes follow what the engine admits:** today's sentence
  for 31 only, "31 and 32" for both, "32" for 32 only. It completes R791.
- **R801. The browser's check verifies a record of exactly 31 or exactly 32, and for any
  other version prints that this page cannot check it,** never a green line. The version
  is read from the record's own bytes. It completes R790.
- **R802. The two real SNOMED ids already in the fixtures are accepted in the corpus,**
  with an allow-list of exactly those two; the test fails on a third. The licence's terms
  for the two were not read.
  **Corrected 2026-12-27 (R867):** nine real ids are public in the fixtures, not two. The
  corpus draws the two the scenarios hold.

Not checked by the reviewer or the agent: anything on 32's code; any browser's cache
behaviour; whether .NET's stream answer overrides the header; the Web bundle's size;
factoryctl's branch names.

### Seven points the revision of area 19's plans left, ruled 2026-12-27, each as recommended (R803 to R809)

| Fact | Basis |
|---|---|
| The success answers of Start, Cancel, Reschedule, Rerun and Links hold job ids, a status word, a time, and the list of runs that used this one; none holds run text, and four of the five are POSTs | read, `ConsultGenerationTransport.cs:297, 390, 546, 649, 778` |
| The three tests that pin today's notes run with an engine that admits 31 only, so under R800 they stay unchanged | read by the revision |
| After a failed fetch the picker shows "This run lists no deliverables." | read, `PreviousRunPicker.razor:219-222` |

The revision resolved three things with no ruling: those three tests are not turned;
`no-store` is set at the outermost exit of eight functions, and neither the shared helper
nor the sign-in refusals are touched; the picker's line stays for a run with nothing
released, where it is true.

- **R803. Start, Cancel, Reschedule, Rerun and Links stay without `no-store`.**
- **R804. The picker reads a run's log only when the run has a blocked deliverable.**
- **R805. "This run could not be read." shows after a failed read for a run of any
  version.** It is the one named exception to "a 31 run is drawn exactly as today".
- **R806. For a record of an unknown version the check prints its one line and nothing
  else,** the hash line included. It completes R801.
- **R807. The corpus's `job.json` is written by the test,** and a second test holds it to
  the record.
- **R808. The corpus keeps six files for each fixture,** and its size is read in the pull
  request.
- **R809. The grid-table preview test uses its own hand-written fictional text.**

Plan 42 holds nine draft sentences, each joining plan 41's list in the task that adds it.
Names the revision invented, none checked against factoryctl: the branches `m40-area-19`
and `-19b`; `NoStore`; `RecordLibrary` and `LibraryFor`; `AdmittedVersionsNote`;
`tests/V32WebCorpus/` and its six file names; every test name. Not checked: anything on
32's code; whether .NET's stream answer overrides the header (plan 42 blocks on it);
whether the answer builders can be called without a host (plan 43 blocks on it); the
corpus's size, the test time and the bundle's growth; any browser's cache behaviour.
Neither plan has had a second independent read since its revision.

## Area 20, turning 32 on, ruled 2026-12-27 (R810 onward)

### Sixteen points of the first draft, each as recommended (R810 to R825)

The draft is in a scratch folder, `plan-44-turning-32-on.md` (333 lines, nine tasks in
four parts, with a 24-step runbook for the owner), and not in the repository. No service
or model was called, and nothing on dev or in production was read. Most of the area is
the owner's work: the draft is build tasks, and a runbook with a precondition, a check and
a way back for each step.

| Fact | Basis |
|---|---|
| An account's stored pin is used first; the default only when the account has no usable pin | read, `WorkflowPackagePinResolver.cs:36-66` |
| So an account whose stored pin is `general@latest` does not follow the default, which R161 assumed | follows from the row above |
| A preview setting that lists a version the build already admits stops the host | read, `SpecVersionAdmission.cs:79-84` |
| Dev and production share the public registries | read by the drafter, `docs/CONFIGURATION.md:33-35` |
| No route today reports an account's stored pin on a public package | searched by the drafter |
| Plan 40's door refuses a `from` that is not at 32 | read by the drafter, plan 40 |
| The drain's flag survives a deploy | read by the drafter, `engine-v31.md` |
| The Profile card previews through a constant, 31 | read, `LetterDetailsCard.razor:118` |
| `Terminology__InfoUrl` is read by one check today, the terminology attestation | read, `TerminologyAttestation.cs:20-41` |

Two steps of the runbook cannot be undone: tagging the public packages at 32 (accounts on
`latest` run 32 from the first tag), and deleting the two agents and stopping the MCP app.

Not checked: anything on 32's code; any production or dev fact;
`consultologist-workflows` and its CI; the release workflow, which is in a protected
folder; the 31 orchestrator's schedule path; factoryctl's branch names.

- **R810. The switch has its own operator route pair, `Operator/PublicPins`:** one lists
  stored pins on public packages, one moves exact pins between a 31 public version and its
  32 version, either way. It is an exception to A9's one door.
- **R811. The switch records each stored `latest` pin, and going back writes it as the
  exact 31 version,** with the record keeping that it was `latest`. It corrects R161: a
  stored `latest` pin does not follow `WorkflowPackages__Default`. The default still serves
  an account with no pin.
- **R812. A pin is set back only when it is exactly what the switch wrote.**
- **R813. Area 20 is four pull requests, each with its own plan,** in this order: the pins
  and the public packages' source; the wordings and the Profile preview; 32 in the lists,
  the contracts and the release document; the refusal below 32. The plans are then
  forty-seven.
- **R814. A builder opens the content pull request in `consultologist-workflows` as a
  draft,** never merged or tagged by the build.
- **R815. On dev a public package is tried as a fictional account's own package,** since
  dev and production share the public registries.
- **R816. With no sitting held, the wordings' task blocks and the other parts go on.**
- **R817. The Profile card's preview uses 32 when both versions are admitted.**
- **R818. The last step's refusal is a setting that takes only the value 32.**
- **R819. The last step waits until no 31 job is scheduled.**
- **R820. How the one account's own 31 package reaches 32 is ruled after the other
  agent's reply** (R780). The plan's working choice is that its owner imports and
  publishes it.
- **R821. The builder reads what needs `Terminology__InfoUrl` at 32, and blocks if
  anything does.**
- **R822. The two deleted agents' definitions stay in the agents repository as history.**
- **R823. The owner says at go or no-go whether the switch comes before or after the
  edition move** (R227).
- **R824. A rerun of a job below 32 after the last step gets the same refusal.**
- **R825. The Web is deployed before the engine.**

### After an independent check of area 20's draft, nine points, each as recommended (R826 to R834)

The check (2026-12-27, a reviewer that did not write the draft; read only, nothing on dev
or in production): not ready to cut, sixteen findings. The agent read the code behind five.

| Fact | Basis |
|---|---|
| Resume schedules a parked job by its orchestrator's name and never passes the starter | read, `EngineDrain.cs:241-254` |
| Reschedule cancels and ends the old job first, then calls the starter | read, `ConsultGenerationTransport.cs:499-519` |
| A stored pin that is a name alone does not parse, so it follows the default | read, `WorkflowPackageManifest.cs:1436-1450` |
| The script that shows active jobs names the 5 to 30 and 31 orchestrators only | read, `scripts/show-active-jobs.sh:94-95` |
| The vendored public packages are at 30, not 31 | counted, 13 manifests |
| During a drain every door parks the job, so as drafted no 32 job could run in production before the tags | read by the reviewer, `EngineDrain.cs:215-233` |
| A version published by the content repository carries no migration report | read by the reviewer, by search of the two scripts |
| Three public example packages have no 31 version; their newest is at 30 | read by the reviewer, plan 39 |
| Earlier plans set 32's model, service, detector and converter settings on dev only; a missing one refuses each 32 job that needs it and does not stop the host | read by the reviewer, plans 06, 13, 15, 16, 19 |
| Foundry is shared by dev and production, so deleting the two agents also ends 31 on dev | read by the reviewer, `docs/CONFIGURATION.md:33-34` |

**Corrected with no ruling,** since a source decides each: a first release with 32 off is
added to the runbook, with Parts A, B and D in it, and the pin record taken after it;
production's settings and roles for 32 as a precondition step, with plan 37's mailbox
check; the last step's order turned (the setting first, then wait until no 31 job is
scheduled, in flight or parked, then every account's resolved pin checked); the refusal in
the shared starter before either older path, Resume refusing a parked job below 32, and
Reschedule checking before it cancels; once real patient data is processed the setting is
never unset; four more steps marked as not undoable (the contracts' release, the first
Resume, the messages to account owners, the first record at storage 13); the record file
names its engine and time, the script writes its intent before each call, and account ids
never go to the screen; the public packages' 32 source made from the content checkout at
each tag; every preview list of the provenance contract moved, node hash definition 8
among them; the jobs script learns the 32 orchestrator's name; the refusal's sentence on
plan 41's list before the sitting, with an id (R250); what stays in production stores when
31 retires, and that the last step ends 31 on dev too; stale text and tests that could
not fail.

- **R826. A pin move takes a list of `{ account, the pin expected, the pin to write }`
  from the record,** each written only if the stored pin is still the one expected. It
  replaces the draft's move of every pin at a version, which could hold neither R811 nor
  R812.
- **R827. The switch uses two drains, with one fictional 32 job run in production between
  them.** First drain: the engine deployed with 32 on, then resume. Between: one fictional
  32 job on the operator's own-account package. Second drain: an example package tagged
  first, `test/general` next, `general` last; the pins moved; resume. The last point of
  return is just before the `general` tag.
- **R828. The route proves a 32 version is a package's own by the registry alone:** the
  same name, `from` the newest version below 32, `to` the oldest at 32, both exist and
  `to` loads. A pin on an older version is listed and left for the owner. The three
  example packages with no 31 version go from 30 to 32 on `latest`.
- **R829. The contract repositories are merged after go,** not before the dev run. Dev
  runs on branch pins.
- **R830. After the last step, Create shows the refusal when the page loads:** the shared
  route that names the current package carries it.
- **R831. The list route gives every account's stored pin, its resolved pin and that
  package's version.** It serves the pin record, the list of owners to tell, and the check
  before the last step. It widens R810.
- **R832. After the first public tag, going back is by pins only and the build is fixed
  forward.** A rerun of a 32 job, a scheduled 32 job and every 32 record stay as they are;
  the plan says so and adds no cancel step.
- **R833. The refusal's plan is built on `m40-build` without Part C, and Part C is rebased
  last.** R813's numbering stays.
- **R834. The route moves the operator's own pin like any other exact pin.** Only the
  default is set by hand.

The pin route's task blocks on the reply to `message-switch-facts.md`, which also decides
whether the route treats the third package as public. Not checked: anything on 32's code;
any dev or production fact; `consultologist-workflows` and its CI; the release and deploy
workflows; whether an owner can import a 32 folder through the app (R820's working
choice).

### Eight points the revision of area 20's plans left, ruled 2026-12-27, each as recommended (R835 to R842)

| Fact | Basis |
|---|---|
| At 31 the contracts were released first and `m39-build` released with 31 off; the package-format release that listed 31 as supported came later, under a new version number, with the build's pin moved to the released commit | read, `engine-v31.md:1314-1323` |
| Resume schedules a parked job by its orchestrator's name and never passes the starter | read, `EngineDrain.cs:241-254` |
| `clinician-sentences.md` already held a draft for the refusal below 32, added 2026-12-25 | read, after the owner's answer |

The revision resolved two things with no ruling: R812's guard is split (the route checks
the expected pin and R828's pair; the script sends a back entry only for a row of its own
record), and a forward move is refused on a host with 32 off.

- **R835. The contracts' `m40-build` is merged to their `main` before the first release,
  with 32 still a preview, and the "32 supported" change is released after go.** It is
  31's way, and R829 holds since a preview entry can still change.
- **R836. The pin route has a third direction, `restore_latest`,** beside forward and
  back: it writes `latest` again on a pin the record says was `latest`.
- **R837. A job below 32 still parked when the refusal is set is ended as failed at
  Resume, with the refusal's sentence, and counted.**
- **R838. The refusal set on a host that does not admit 32 stops the host.**
- **R839. The refusal's sentence is in front of the owner at the sitting.** The agent's
  question was short of a fact: `clinician-sentences.md` already held a draft for it. Plan
  47's wording is added to that row as a second candidate, and no row is added.
- **R840. The owner tries publishing the fictional 32 package on dev at the dev run,** and
  the builder reports whether the engine's doors allow an operator to import and publish a
  32 package. R827 and R820 both rest on it.
- **R841. The builder proposes each public package's 32 version number in the draft
  content pull request, and the owner names it.**
- **R842. A sitting held after plan 45's pull request has merged makes the wordings a
  pull request of their own.**

The runbook is in `plan-46-lists-contracts-and-release.md`, 31 steps. (After the second
read of 2026-12-27 it is 34 steps; those that cannot be undone are 9, 15, 19, 23, 25 and 33,
and the last point of return is before step 21. After the fourth read it is 36 steps (see the note after R960). After the third read it was 35 steps: 9, 15,
20, 24, 26 and 34, and before step 22. The numbers in this paragraph are the first
runbook's.) Steps that cannot be
undone: the contracts' release (7); the first record at storage 13 (14); the first public
tag at 32 (17); Resume and the messages to account owners (21, 22); the two agents deleted
and the MCP app stopped (30). The last point of return for clinicians is just before
`general` is tagged (19). From the confirmation of R683's condition (29) the setting is
never unset. Names the revision invented, none checked against factoryctl: the branches
`m40-area-20` to `-20d`; `Operator/PublicPins` and its two functions; the words `forward`,
`back`, `restore_latest`; `switch-pins-v32.cs` and its files; `migrate-public-packages-v32.cs`;
`Jobs__MinimumSpecVersion`; `dev-run-checklist.md`; seven sentences as drafts. Not checked:
anything on 32's code; any dev or production fact; `consultologist-workflows`, its CI and
its tag form; the release and deploy workflows; whether an existing Create status fits the
refusal. None of the four plans has had a second independent read since its revision.

## The second independent read of plans 20 to 47, ruled 2026-12-27 (R843 to R870)

Ten readers, one for each area from 11 to 20, each of whom wrote no plan and saw no
earlier review. Read only; no service; nothing on dev or in production. A condensed copy
of each report is outside the repository, in `/home/factory/Projects/M40/scratch-second-read/`.

| Area | Plans | Verdict |
|---|---|---|
| 11 | 20, 21 | sound with corrections |
| 12 | 22, 23 | sound with corrections |
| 13 | 24, 25 | sound with corrections |
| 13 | 26 | not buildable at one task's interfaces |
| 14 | 27, 28, 29 | sound with corrections |
| 15 | 30, 31 | sound with corrections |
| 15 | 32 | not buildable: the rerun's reason and the verdict's stamp |
| 16 | 33, 34, 35 | sound with corrections |
| 17 | 36, 37 | sound with corrections |
| 17 | 38 | not buildable: the guard |
| 18 | 39, 40, 41 | sound with corrections |
| 19 | 42 | not buildable: where the header is set |
| 19 | 43 | sound with corrections |
| 20 | 44, 47 | sound with corrections |
| 20 | 45 | sound; nothing to correct |
| 20 | 46 | tasks buildable; the runbook not safe as written |

**The agent's errors the readers found,** each corrected where it was written:

| Ruling | What the agent told the owner | What the code or the files say |
|---|---|---|
| R626 | `!= null` on an answer outside a renderer is reachable | the template checker's presence guard accepts only an object (read, `SourceTemplates.cs:652-662`) |
| R700 | a record is sealed lazily, on first read | a job that ran is sealed at its end, best-effort; only a cancel, a failed start or a failed seal is lazy (read, `ConsultGenerationOrchestratorV31.cs:233-234, 304`) |
| R798 | the stream answers `no-cache` | .NET's stream result writes `no-cache,no-store` itself (read, the string in the installed `Microsoft.AspNetCore.Http.Results.dll` 10.0.16) |
| R802 | two real SNOMED ids are in the public fixtures | nine are: seven more in `tests/Fixtures/ByteEquivalence/renderers/concept-renderers.json` (counted) |
| R835 | recorded | not carried into the runbook's steps |

| Fact | Basis |
|---|---|
| A computed value that is `null` as a whole skips validation | read, `PlanRunner.cs:427` |
| A `case` that matches nothing, with no `else`, fails the job today | read, `PlanRunner.Flow.cs:385-398` |
| `host.json` sets nothing about restarting a finished instance | read |
| The word-comparison guard passes text whose symbols were repeated | measured by the reader and run again by the agent ("(+) →" printed twice) |
| A numbered list inside a grid table's cell trips the guard | measured by the reader |
| Resume never passes the starter | read, `EngineDrain.cs:241-254` |
| An account with no usable pin follows the default, which falls back to `general@latest` | read, `WorkflowPackagePinResolver.cs` |
| The R658 trial recorded "text written twice": one letter of eight also wrote the follow-up in its own words | read by the reader, `model-trials.md` |
| Engines at 30 and below log input and output hashes from shared code | read by the reader, `Jobs/RunComputedNodeActivity.cs:80`, `RunPromptNodeActivity.cs:328, 358, 409`; not read by the agent |

**Corrected with no ruling,** about ninety findings, since a source decides each. The ones
that matter most: plan 25's clause that would skip a `case` matching nothing is deleted
(R175: it stays a failure); plan 32 computes the rerun's reason in the run, after the
header, and puts the verdict in the header before the record is assembled, stamped with
the record's hash in one operation; plan 34 never serves a reason after the text was
dropped, never falls back to today's address, and its writer refuses when the job is gone;
plan 33's job route compares the account on its fallback, and `Deliverable` may be `null`
on a delivery entry; plan 42 sets the header before the body is written, with a proof on a
real host; plan 46's runbook applies R835, sets the operator's pin back before the pin
record, covers accounts on the default when going back, makes its two list checks
answerable and runs the jobs script with a seven-day window; plan 47's Reschedule checks
the version the new start would resolve, the refusal gets its status, and Resume gets a way
to end a parked job as failed; the 32 copies of the edge tests get a named folder; R683's
condition says "below 32" and names the shared lines, as R250 does; types that no plan or
code produces are defined; about twenty tests that could not fail are replaced; stale text
and counts are fixed (the fixtures' leaves are 68 at 32, not 59).

**Area 11**

- **R843. R67 holds for `first` of an empty list:** a value that is `null` as a whole goes
  to `onEmpty`. R585's failure applies only to a `null` inside a value. It narrows R585.
- **R844. A path that starts `item.value`, `item.parent` or `item.accumulator` always
  counts as the stored form,** and "undecided" never changes the formatter script's exit
  code or refuses a publish.
- **R845. R601 reads "a native JSON Logic path",** not "a file path written in the
  machine's own form". The wording is corrected.

**Area 12**

- **R846. R626 stands, and 32's presence guard is widened to accept a `judgement`
  answer,** so `!= null` on an answer passes outside a renderer.
- **R847. Three notices are written:** the `not_repeatable` note on a `detect` node that
  claims `repeatable: true` on a closed-weight model; step 57a's rewrite extended, with a
  notice, to `!(answer === true)` and to `missing` naming an answer; a rewriter notice on
  each object-format agent node with a 31 `failIfEmpty` sentence, which could never fire
  at 31 and is live at 32.

**Area 13**

- **R848. Step 54 runs before step 29a, on 31's names,** with a test of a wrapper around
  a loop. Part 09 § 5 says so.
- **R849. The gate deriver reads a public read model,** not the internal graph.

**Area 14**

- **R850. The reading list for the dev run gains a line for text written twice, and the
  agent runs the same eight fictional notes with the old wording as a baseline,** on the
  stand-in model, about 32 calls.
- **R851. An instruction that step 49 leaves unchanged gets no notice, and
  `markerSentence: not_sent` is the reason R290 asks for.**

**Area 15**

- **R852. A rerun compares an agent node's output only when the sent text is the same.**
  Another day's prompt gives "cannot compare", as R696 has it for computed rows.
- **R853. An element of a list input keeps nothing.** Part 08 § 7.4 is corrected. It
  changes R179: a multi-file input no longer records each file's media type.
- **R854. Record and package hashes stay in log lines.** R683's rule is of hashes of
  values.

**Area 16**

- **R855. A release first reads the log and skips every kind that already has a delivery
  entry, and the entry's write is retried and does not fail the run.**
- **R856. Reading a log schedules no send while the engine is draining.**

**Area 17**

- **R857. The grid-table guard compares every character that is not a space, outside rule
  lines and cell pipes,** and is measured again with symbols and with lists in cells. It
  replaces R753's comparison of words. If it still trips on the converter's own tables the
  point returns to the owner.
- **R858. The stacked form of R755 applies to every table at 32, pipe tables too, and to
  no older version.**
- **R859. No failed-job message is sent once any document of that job was accepted for
  sending.**
- **R860. When documents are released only to the EMR and one held or blocked has a mail
  kind, the link-only message is sent.**

**Area 18**

- **R861. The door reuses a republished version only when it is the package's latest and
  was published against the models and editions the host serves now.** It narrows R775.
- **R862. The door's list carries `republishedFrom`, and the script skips a version it
  made itself.**
- **R863. Resume checks the model version again** for a job parked or asleep across a
  model swap.
- **R864. Four small points:** the door carries the migration report as a byte copy of
  the stored file (R782); the republish script prints no account id; step 51 runs in plan
  26's place, after 57c, and part 09 § 5 is corrected; the dev-run checklist is filled
  from the reviews file.

**Area 19**

- **R865. Existing tests whose records carry no version have their fixtures changed to
  say 31, and are listed as turned.**
- **R866. The stream's `no-cache,no-store` is accepted as it is.** It corrects R798.
- **R867. The corpus's allow-list stays at the two ids the scenarios hold, and the test
  also scans composed text for a concept's printed id.** Nine real ids are public in the
  repository's fixtures, not two; they stay until Infoway answers (R264). The licence's
  terms were not read.
- **R868. Each fixture has one named scenario for its corpus record, and a successful log
  read in the picker is not repeated until the picker is opened again.**

**Area 20**

- **R869. When the list has changed, the pin script goes on row by row and reports each
  pin it left.** R826's check on each pin protects each account.
- **R870. The back move does not require the 32 version to load.**

Not checked by any reader: 32's code, since none exists; any host or browser behaviour;
any dev or production fact; the content repository; the release workflows.

### After the revisions of the second read, fifteen points, each as recommended (R871 to R885)

All ten areas' plans were revised in place on 2026-12-27; each finding was checked against
the code before it was applied, all were applied and none was found wrong. A last pass
corrected the design's text and made the plans agree with each other. The runbook in
`plan-46-lists-contracts-and-release.md` is 34 steps (35 since the third read, 36 since the fourth; see the notes under R916 and after R960).

**Measured for R850** (2026-12-27; 32 calls to the stand-in `gpt-5.6-sol`, none failed,
fictional notes only, called as the R658 trial called it; the entry is in
`model-trials.md`). Text written twice:

| Shape | New wording, as step 49 leaves it (R658 trial) | Old wording, as 31 sent it | Old wording inside a 32 prompt |
|---|---|---|---|
| 1 | 1 of 8 | 0 of 7 | 0 of 7 |
| 3 | 1 of 4 | 0 of 3 | 0 of 3 |

One run of each, read by one agent: a direction, not a rate.

**Measured for R857** (2026-12-27; a throwaway project,
`/home/factory/Projects/M40/scratch-second-read/area17/guard/`; Markdig 0.41.3 from the
local cache; generated fictional text; no service). The ruled wording needed two additions
to work: a cell's leading list marker and its trailing hard-break backslash are also left
out, and the stripping is done on the source before the render without grid tables.

| Measure | Result |
|---|---|
| The reader's three faults and two repeat cases | trips on all |
| 8,000 generated texts with symbols | an independent measure calls 2,256 faulty; the guard trips on 2,253; the other 3, read by hand, are false alarms of the measure |
| 3,000 well-formed tables | passes 2,932; trips on 68 |
| Of those, 2,358 with no table inside a cell | Markdig rendered 34 unfaithfully; the guard trips on exactly those 34 |
| A numbered list in a cell | never the cause of a trip |
| One decision on 50,101 characters | 4.5 ms on the server; the browser was not measured |

- **R871. A larger trial runs before the owner chooses between keeping the instruction's
  old line and removing it:** the eight notes five times in each of three arms, about 120
  calls to the stand-in model on fictional notes. Until then the plans stay as ruled, with
  the reading-list line.
- **R872. The guard also leaves out a cell's leading list marker and its trailing
  hard-break backslash.** The cost: a dropped cell that held only a list marker is not
  seen. It completes R857.
- **R873. Three points of plan 38 stand:** the guard's test on the writer's own tables
  blocks when more than 2 in 100 trip; R754's log line is one for each drawing; a cell
  whose `+` falls on a spanned column's edge is not planned for and is asked again with
  the first real converted files.
- **R874. Migrated rules that 32 newly refuses:** `!(answer === true)` is rewritten to
  `=== false` and `!(answer === false)` to `=== true`, each with a notice; `missing`
  naming an answer is left, with a notice; `!` over `=== null` is left as a refusal. It
  narrows R847 for `missing`.
- **R875. The `not_repeatable` note on a `detect` node is written only on a closed-weight
  model.**
- **R876. Two cases the gate rewriter leaves by hand:** in a package with a file whose
  body cannot be read until its hand edits are made, step 56 removes no `if` and the
  builder repeats the comparison by hand; a wrapper whose one child is itself an `if` node
  that stays is left, with a hand-edit notice.
- **R877. A job on a 32 package published on dev before a later plan changed its stored
  form is refused at its start,** and "publish again" is the owner's action on dev.
- **R878. Three points of plan 32 stand:** a rerun's extraction rows are written by the
  run, in a step after the header (R691 as ruled); a failed seal of a rerun is not
  retried, and the verdict shows `null` until the record is next read; the log line that
  holds a row's hash on a write conflict stays (R854).
- **R879. A release whose send went and whose log entry could never be written ends with
  an operator alert and no delivery entry,** after five tries with a doubling wait from 5
  seconds. The document is never sent a second time.
- **R880. The daily sweep looks again and deletes any release reason whose job's text is
  already dropped.** It completes R107 for the timing the second read found.
- **R881. Three races and limits are accepted and written down:** a release that read the
  job just before an account closure deleted it can still send once or write one stray
  entry; a pin still on the old version after two model swaps is moved by hand; two
  recorded owners of one package name make the door refuse the package.
- **R882. For the eleven fixtures with no default scenario, the corpus takes the first
  scenario by name that composes a deliverable,** and the eleven are listed in the pull
  request. It changes R868.
- **R883. The `no-store` proof on a real host moves to the owner's agent on dev when a
  builder's machine cannot start the host.** The block on the scheduled job's re-check
  stands, and returns to the owner if it fires.
- **R884. The builder proposes the fictional 32 package for the runbook's dev and
  production runs,** one that uses the model, the search service and the lookup, and the
  owner names it. The detector and the converter stay unproved by that job, and the
  runbook says so.
- **R885. The lost-answer window in the pin script stays open and is said,** with a
  `--skip` option for the operator.

### The engine's marker sentence, after a further trial (R886)

Ruled 2026-12-27, as recommended. Facts: the R871 trial gave text written twice in 4 of 40
letters by the rule (3 of 40 by reading) with the sentence as drafted, and the marker left
out with 31's line whenever the instruction's own condition is false, which 32 refuses
(R664); measured. A further trial of two stronger wordings, 80 calls on fictional notes,
gave 0 of 40 and 0 of 40 by the rule and by reading, with the marker written every time;
measured (`model-trials.md`). The two wordings did not differ; the choice between them is
the agent's judgement.

- **R886. The engine's first marker sentence gains a closing sentence:** "Say nothing else
  in the reply about what a marker stands for." It changes R254's wording and nothing else
  of R254. It stays a draft until the sentences sitting (R85). Step 49 still removes 31's
  line (R653, R871's question is closed), and the reading-list line `text_written_twice`
  stays, since forty replies do not show it never happens.

Not tried: the new sentence with `ordered: true` or with more than one marker; shape 3; any
other model; a real note.

- **The extraction check, sixth day** (R89, R263; 2026-12-27, 21:33 UTC, 5.8 days after
  the first), on the owner's word. The same two fictional files, five runs of each:
  Document Intelligence `prebuilt-read` and `prebuilt-layout` (API 2024-11-30), and Content
  Understanding `prebuilt-layout` (API 2025-11-01, `processingLocation=geography`). All 30
  calls succeeded. All six file-and-model pairs gave the hash of every earlier run: one
  distinct result for each pair since the first day, 15 results for each pair in all.
  Not shown: any other file, any other API version, a longer span than six days.

- **The detector's recordings are made** (R505, R523; 2026-12-27, on the owner's word), in
  `detector-recordings/`: seven fictional texts and the service's answer for each, with
  every finding's name and every link id invented, and a test of the check digit run on
  each id. Measured: offsets in UTF-16 code units give each finding's text in every
  answer, and a character outside the Basic Multilingual Plane counts as two, which clears
  plan 16's block; white space only is a succeeded job with the document in `errors`; the
  model version is named on every answer. **The job's time, measured:** 2.8 to 4.0 seconds
  for the recordings; 4 to 7 at 5,000 characters, 19 at 25,000, 24 to 39 at 60,000, and
  83 to 130 at 125,000, three runs each. **A reply's size:** 46,000 bytes for a note of
  1,550 characters, 666,000 at 25,000 characters, 1.6 million at 60,000 and 3.3 million at
  125,000. Plan 16 stated no cap on the detector's reply. 25 calls in all, fictional text only.

Ruled the same day, each as recommended. Facts: the times and sizes above, measured, three
runs at each size on one day; `maxCharacters` 125,000 (R509), read; plan 15's 1 MiB cap is
that plan's own number (its D8), read. The factor of two and the 8 MiB are the agent's
judgement.

- **R887. The detector's `timeoutSeconds` is 300.** It closes the point R505 left. The
  design's two examples of the entry say 300, where they said 120.
- **R888. The detector's final answer is capped at 8 MiB,** and a larger one is
  `server_error`. `maxCharacters` stays 125,000 (R509). Each single request, a poll
  included, keeps R520's 30 seconds. Plan 15's 1 MiB for a lookup is unchanged.

Not checked: whether the row's 1 MiB ceiling bears on the findings value of a long note
(plan 16 lists it); another day, region or tier; several jobs at once; a real note.

### The third independent read of plans 20 to 47, twenty-eight points, each as recommended (R889 to R916)

Ruled 2026-12-27. Ten readers, one for each of areas 11 to 20, read the plans as revised
after the second read; each read the plans before the second read's findings. 169
findings. Verdicts: plans 38 and 40 not safe as written; plan 34, plan 43's second task
and plan 46's first two tasks not buildable as written; plan 46's runbook not yet safe in
two places; the others sound with corrections. Reports are outside the repository
(`/home/factory/Projects/M40/scratch-third-read/`).

Facts the agent checked itself before the round: the grid-table guard says "safe" for a
row `| K   + Mg  |` under a two-column rule while the `+` is lost, and trips with the
narrower rule; with that rule 0 of 20,000 generated tables pass with a lost `+` (re-run;
the 8,280 that pass under R857's rule is the reader's count); `Utf8JsonWriter` with the
encoder plan 21 names cuts a string built in code at a lone surrogate with no error
(re-run); 31's delivery runner calls `FlushAsync` after every row and writes rows only
after every send is final (`V31/Run/DeliveryRunner.cs:150-177`, read); the text sweep
seals first and keeps the text when the seal fails (`Jobs/TextRetentionSweep.cs:99-104`,
read); the trial behind R619 put the question before the note (`null_answer.py`, read);
`example-v12-constructs`' `default` scenario ends `Failed` (its capture, read); a nested
History row is in the markup only while its parent is open (`NodeRow31.razor:44`, read);
`SpecVersionSetTests.cs:45-51` holds the engine's list equal to the pinned contract's
(read). Every other finding rests on its reader's citations; each reviser opens the
source before changing a plan.

**The agent's errors this read found.** The generator behind R857's measurement never drew
a lone `+`, so it could not show the loss R889 closes. Under R886 the owner was told that
"the marker is always written" is what 32 requires, and was not told that a migrated
macro whose condition lived only in its instruction then has its text placed when that
condition is false (R897).

- **R889. The grid-table guard takes a lone `+` at a remembered column out only on a
  line that also holds a rule segment.** It changes the definition of R857 and R872.
  Measured: no generated table passes with a lost `+`, and every number measured for R857
  holds. Not measured: a line with both a rule segment and a lone content `+`.
- **R890. `ConsultMarkdown.For(32)` gives 31's pipeline.** The grid-table pipeline is
  reached only through the guarded door, the guard itself and tests.
- **R891. 32's delivery runner records a destination's row as soon as its result is
  final,** so a fault later in delivery leaves the rows and hashes of what went out. The
  delivery host sets the flag that a send was accepted.
- **R892. The link-only send made when a document was released only to the chart has a
  reason of its own,** and its wording goes to the sentences sitting (R860).
- **R893. The bulk publish door runs the start check on the version it is about to
  publish,** and publishes nothing and moves no pin when it fails. It completes R861.
- **R894. The door's list says for each version whether it is for this engine.** The
  script sends every listed version that is not, and the skip by the script's record
  (R862's remedy) is withdrawn. A public version that is its package's latest and is for
  this engine is answered "nothing to do" and counts as done.
- **R895. `counselling`'s offered macro gets a classifier with the question 31's note
  gives.** The questions the agent writes in step 62 are nine, where plan 39 said seven.
- **R896. The trial of R619's wording is run again with the question after the note,**
  288 calls to the stand-in on fictional notes, before plan 23 is approved.
- **R897. R664's warning gains a second case:** "or the macro's text is placed although
  the condition is false". R201's reading list gains a line for it. Measured: 5 of 5
  (`model-trials.md`, the R871 trial).
- **R898. The rewriter writes R616's notice for each `=== false` on an answer that it
  meets** (and `== false` in a renderer), without rewriting it, and one catch-all notice
  for each other read of an answer that 32 refuses.
- **R899. A `filter` whose rule is exactly `item.value !== null` gives a list whose
  element type has `null` removed.** It is the one narrowing in the language, and changes
  R586's last sentence on that point only. R597 stands.
- **R900. `onEmpty` on a `call` is asked only when the returned node completed.**
- **R901. The formatter splits a line of an array that holds a lone line break,** as
  step 59a does (R356). It narrows R598 for that place.
- **R902. A number with an `enum` is not kept,** until the owner rules otherwise. A
  labelled choice written as a `oneOf` of constants is kept, as an enum is.
- **R903. A reader's need that fails to evaluate counts as holding.** The node runs, and
  the failure is reported once, on the reader's own row.
- **R904. A rerun's seal never fails for the comparison.** Where the source's rows or the
  compiled plan cannot be read, it seals with `cannot_compare` and logs the job id.
- **R905. In a rendered row's comparison the hash is left out only for a marker spot.** A
  text spot hashes the read node's run-neutral text; every other read is hashed. It
  refines R685 and R852.
- **R906. An extraction row gets an outcome in a rerun and is never counted.**
- **R907. R692 covers `RecordView31`'s line** as well as the four views it names.
- **R908. Three points of the release.** An account that was allowed to release and is
  not verified now may heal that release by reading the log, and the contract says so.
  Release instances are purged in the sweep's second look (R880). A broken chain has its
  own code at the copy door, and the page stops on it.
- **R909. One scenario rule for all 25 fixtures:** `default` where it composes a
  deliverable, otherwise the first scenario by name that does. It replaces R882 and the scenario half
  of R868; R868's other half, that a successful log read is not repeated, stands. (The
  agent first recorded "replaces R868 and R882", which was too wide.)
  A choice that composes nothing at 32 is a block, and the owner picks.
- **R910. The Web corpus's `texts.json` holds every row's text the run holds,** and each
  corpus test gives the page an empty log. The corpus shows no delivery entry, and the
  plan says so. It widens R808.
- **R911. A record the page cannot check is headed "Verify: not checked",** a draft for
  the sitting. Where the log read fails and no row is released, the picker draws only the
  log's line.
- **R912. Plan 42 replaces `ForbidResult` with a plain 403 in the shared stream
  function.** Measured by the reader off the host: the result throws without
  authentication services.
- **R913. `oldestAt32Loads` includes 32's start check** of the version's models, services
  and detectors.
- **R914. The runbook gains a step before the second drain that merges the content pull
  request,** the owner confirming that the merge publishes nothing, and a sentence on
  abandoning before `general` is tagged.
- **R915. The runbook's fictional package is one of the five concept fixtures,** and its
  production job is said to prove the detector too. Only the converter stays unproved. It
  changes R884.
- **R916. The owner makes the two commits that move the engine's pins** (the runbook's
  steps 3 and 10). The twelve example packages are tagged first, `test/general` and
  `general` last. The second drain's expected length is written as not measured.
  *Corrected after the ruling:* the vendored index holds eleven example packages beside
  `general` and `test/general`; the agent's question said twelve, and the plans say
  eleven.

**After the rulings.** Ten revisers applied the findings, each opening a finding's source
first; plans 20 to 47 are revised in place, and two further passes corrected the design's
parts and the points between plans. **The runbook is 35 steps** (R914's merge is the new
step 17, and every later step is one higher): those that cannot be undone are 9, 15, 20,
24, 26 and 34; the last point of return is before step 22, `general` tagged; the refusal
is never unset after step 33. **R896's trial ran:** 288 calls, the question after the
note; `null` on 48 of 48 unsettled questions, `false` on none, no settled answer of 96
moved, and no question differed from the order tried first (`model-trials.md`). **R897's
wording**, as plan 29 joins it into R664's warning: "If this instruction tells the model
to write nothing in some case, the reply will be refused in that case, or the macro's
text is placed although the condition is false: a macro that is offered must have its
marker in the reply. Decide whether the macro is offered with its `if` or its question."
**Found while revising:** no plan could run a fixture's scenario at 32, since all 88
scenario files are in 30's form and the code that reads one is left out of the 32 copy;
plan 39 now has the builder write 25 scenario files for 32 by hand
(`tests/Fixtures/V32Scenarios/`), every change listed. Nine loops in the fixtures are
skipped whole at 32 where their one reader is not wanted, so those jobs' rows change;
plan 25 had said none did, and now lists them. Points the revisers could not settle are
with the owner in a further round.

One point about log lines in code in use was told to the owner and is not written here;
plan 40 uses the read that plan 44 defines. Not checked: 32's code; any host, dev or
production behaviour; `.github/`; most findings beyond their reader's citations; whether
one reader for each area missed anything.

### What the third read's revisions left, fourteen points, each as recommended (R917 to R930)

Ruled 2026-12-27. Facts: after R908's purge a release with no log entry for a kind is
tried again, finds the text gone and records `failed`, `text_deleted` (read, plan 34 as
revised); the Rerun door takes a completed source only (`ConsultGenerationTransport.cs:718-720`,
as plan 32 cites it); an arithmetic result is never nullable for typing
(`V31/ExpressionChecker.Operations.cs:115`, read); R864 places plan 26's steps "after
57c" (read). From a reviser's reading and not re-read by the agent: all 88 scenario files
are in 30's form and the code that reads one is left out of the 32 copy; R863 names
parked and scheduled jobs only. The remedies of R917 and R921 are the agent's judgement.

- **R917. The sweep purges a job's release instances only where every kind of that
  release has its log entry.** A release whose document went out and whose entry could
  never be written (R879) keeps its instance until closure, so the log never says
  "failed" for it. It narrows R908.
- **R918. The builder writes the 25 scenario files for 32 by hand,** from 31's own
  requests, in `tests/Fixtures/V32Scenarios/`, with every change listed.
- **R919. R909's scenario is chosen on 31's captures and confirmed at 32;** a choice that
  composes nothing at 32 is a block.
- **R920. Plan 26's migration steps stand after plan 23's last step,** now 57f. It
  changes R864's "after 57c".
- **R921. Every 32 job re-checks its models, services and detectors after the drain wait
  and before its first node,** and not only a parked or a scheduled one. It widens R863.
- **R922. `reduce` over a `map` whose rule is arithmetic still passes publish and gives
  `null` at run time over a list that holds `null`.** It is accepted for now and stated.
  The builder of area 11 counts how many fixture rules would be refused if arithmetic
  kept nullability, and the point is asked again with the count.
- **R923. The formatter rewrites a bare `item.<member>` inside a list operation as a
  native path.** It widens R844 by one start.
- **R924. A start that names an earlier job takes any finished source,** where the Rerun
  door takes a completed one. A row the source lacks is `cannot_compare`.
- **R925. A check loop's body leaf that reads `item.value` over another check's `.items`
  is refused.** R748 stands for a read of a check's result.
- **R926. 32's delivery words are respelled only where a row is written.** The entity's
  progress keys keep the shared words.
- **R927. `markerSentence` is `not_sent` on an agent row whose node was skipped or failed
  before composing.**
- **R928. An author's sentence in a `classifier` struct may use any placement form a
  template body may** (R193), and a snippet it places is listed in each generated
  classifier's `placements`.
- **R929. In R868, "until the picker is opened again" means until Create is opened
  again.**
- **R930. Six choices of the revisers stand:** a reader with no derivable need is written
  `"needs": null` (plan 25); a need that fails only in the node's frame writes no log
  line (plan 25); a rerun sealed without its comparison has `missing: null` (plan 32);
  where a release's kinds cannot be read at a heal, nothing is scheduled and the job id
  is logged (plan 34); the door, called directly, still republishes a version that is
  already for this engine, and only the script skips it (plan 40); a 32 copy of the
  `judgement` contract test compares the catalogue's current version only (plan 23).

Told to the owner with no question: R912 reaches 31's jobs too; the pin resolver (plan
40) and one 32 template file (plan 17) are two more shared or copied files changed; nine
new draft sentences go to the sitting; a floor on declared table widths may need a ruling
once the builder has counted stacked tables. Not checked: 32's code; any host, dev or
production behaviour. No fourth read has been made of the plans as they now stand.

### The fourth independent read, thirty points, each as recommended (R931 to R960)

Ruled 2026-12-28. The owner ordered every "not checked" item checked. Eleven readers read
the plans as revised after R889 to R930: one for each of areas 11 to 20, and one across
all 47 plans. Verdicts: plan 20 (two silent wrong answers), plan 34 (a release that fails
after a send was accepted), plan 38 (the guard, a third time) and plan 46's runbook (two
places) not safe as written; plan 39's scenario work, plan 43's first task and plan 47's
second task not buildable as written; the rest sound with corrections. Across the plans
every name, file and number tested agrees and all 86 migration steps have one builder;
the rewriter's stated order holds a cycle. Reports are outside the repository
(`/home/factory/Projects/M40/scratch-fourth-read/`).

**Checked by the agent.** Read: the 88 scenario files are in 30's form and only
`V31/Harness/ByteEquivalence.cs`, left out of the copy by plan 01, reads one; R863 names
a job "parked or asleep"; `edge-flag`'s one scenario fails at 31
(`tests/V31Migration/EdgeCasePackagesTests.cs:453`); the captures are 30's output (the
fixtures' README); three packages do not publish at 31 (`HandEditsTests.cs:41-46`); the
test harness throws for an activity it was not told of
(`tests/Engine/FakeOrchestrationContext.cs:210`); the build runbook says "ready for
review (not a draft)" and "push it directly"; the publisher's check returns no
`resolve.json` (`V31PackagePublisher.cs:241`); the rule checker has seven roots
(`V31/ExpressionChecker.cs:33`); the run plan collects rule paths with a walker of its
own (`V31/Run/RunPlan.cs:213-216`); the compiler rewrites `missing` paths and not
`missing_some` (`V31/ResolveCompiler.Entries.cs:540`). From Microsoft's documentation: a
bar is allowed in a table key and in an orchestration instance id (the forbidden
characters are `/`, `\`, `#`, `?` and control characters; an id is at most 100
characters); synchronous writes to a response body are refused by default on every
ASP.NET Core server. Re-run: a `+` alone in a row's first cell is drawn as an empty
bullet while the guard says "safe". A reader's own deriver confirmed plan 25's 39, 14, 9
and 49 and the nine loops; "12 nodes need R630" and "about 32 nodes and 11 levels" are
not reproduced, and no gate changes. Every other finding rests on its reader's citations.

**Cannot be checked from the planning session:** 32's code, which does not exist; dev and
production, which the agent does not read; a real Functions host, which this machine
lacks.

**The agent's errors this read found.** R919's "31's captures" are 30's. R918 was ruled
without counting what a 31 request holds (208 replies over the 25 scenarios, 53 of them
pinned by the scenario files) or noticing that three fixtures have no 31 request. R921
was ruled without the test harness or the job's ending being read. R917 closed one path
to a log that says "failed" for a document that went out and left another.

- **R931. The grid-table guard gains two rules:** "not safe" when the rendering with grid
  tables holds an empty list item, heading or quote; and when a line outside every table
  region begins a rule and is not a full rule. A dropped cell that held only an image, or
  only a pipe in a code span, joins R872's accepted cost. Measured on one reader's
  generators: no real case then passes. After the switch each change of the guard is a
  new `plain_conversion` version and every package published again, and the plan says so.
- **R932. A release instance in which any send was accepted never ends failed.** It alerts
  the operator with the job, the entry's number and each kind with no entry, and ends
  completed, as R879. The same holds for a try ended by hand. R720's next try serves only
  a try that sent nothing.
- **R933. The release door reads the deliverable's kinds before it writes, and refuses
  with a code of its own when it cannot.** A heal that cannot read them alerts the
  operator once. It refines R930's fourth point.
- **R934. In R720, "scheduled again" means an orchestration that failed,** not a send
  that failed its attempts.
- **R935. Four points:** a `sent` entry with a reason draws the reason; the `release`
  example package delivers `email` and `pdf`; the log's read carries `no-store` from plan
  33's shells; the copy stops retrying on a record that cannot be sealed.
- **R936. A job counts a send as accepted when an attempt composed a message or never
  answered.** No "did not complete" message follows a document that may have gone. It
  widens R859 and R891.
- **R937. A hand-written 32 scenario file pins only what the 30 scenario file pins,**
  with each classifier answer and each engine-placed marker those replies need; every
  other reply is generated. The packages with no 31 request are written from the 30
  files. *Corrected after the ruling:* they are two, `example-macros` and
  `example-macros-warnings`; `example-nested-note` is compared as migrated and has a 31
  report, and the agent's question said three. "31's captures" in R909 and R919 reads "30's captures". It refines R918.
- **R938. `edge-flag` is the one fixture whose scenario composes nothing.** The floor of
  the Web's record check is 24.
- **R939. The Web corpus drives 32's delivery runner on a fake host, and builds the
  record's header and the job file from one fictional job state** through the engine's
  own code. It refines R807. The larger choice, the corpus made by 32's copy of the job
  harness, was offered and not taken; the agent had not read that harness.
- **R940. In plans 24 to 26 the tests "on every scenario" run over each publishing
  fixture's snapshot run, the nine edge tests and the plan's example package.** Plan 39
  runs plan 25's two safety properties again over the 32 scenarios.
- **R941. `check-start-v32` stands after the header's first call. A job that fails it
  ends through the orchestration's own failed ending, as a fifth ending with the
  clinician's message. Resume's gate keeps only the below-32 half.** It changes R863's
  wording and completes R921.
- **R942. A 32 job accepted during a model swap's drain ends failed with that message.**
  The plan says so plainly and the script prints the count.
- **R943. Three points of plan 47:** it lists the test harness and the copied tests it
  turns; its replay block is replaced by "dev is drained before the deploy"; with the
  setting on, the exact reference is handed on. It ends what R883 kept of that block.
- **R944. The agent adds the row for plan 46 to `BUILD-RUNBOOK.md`:** the pull request is
  a draft the driver never merges; the contract commits stay on a branch of their own;
  plan 47 does not wait for it.
- **R945. Plan 46 is built last, after plan 47.** A later rebase is its own step before
  the dev run, made by a builder session the owner starts. It changes R833.
- **R946. The runbook's step 3 is a release of each contract, under numbers the owner
  chooses,** and the provenance contract's `v2027.01.1` is kept for step 9. Basis: a
  reader's reading of R262 and plan 01, not re-read by the agent.
- **R947. The runbook says what to do when `oldestAt32Loads` is false for `test/general`
  or `general`. The route's 32 version is the oldest at 32 that passes the check.** It
  changes R828 on that point.
- **R948. The eleven example packages are tagged before the second drain;** only
  `test/general` and `general` are tagged inside it. It changes R827 and R916. Basis: no
  account pins an example, from the other agent's earlier read, not checked again.
- **R949. Arithmetic over a nullable operand types as nullable at 32.** No fixture rule
  uses arithmetic, so nothing in the fixtures is refused. It replaces R922. Not read:
  production packages.
- **R950. Step 51 re-keys every earlier notice for a node it removes to the macro's
  file.**
- **R951. Four points of the formatter:** `item.id`, `item.content` and `item.title`
  inside a list operation are left out of R923's rewrite and keep their refusal;
  `producer` is a derived member the formatter repairs; the catch-all notice of R898
  covers a renderer's body; the script writes each file beside itself and moves it over.
- **R952. The builder reports a list rule's time multiplied by the job's replays** before
  the owner rules on deciding such a rule in the host.
- **R953. A folder's item qualifies for an author's sentence when its body holds no tag.**
  The `if` and `plaintext` conditions are for a single snippet. It completes R928.
- **R954. Reads of an earlier pass:** a node is never its own reader; a reader reached
  only through such a read gives its own `if` as the need; those reads stay out of the
  order and the circle check and count in R630's "depends".
- **R955. A generated classifier's entry:** `parent` is the placing node's enclosing flow
  node, `id` is the macro's id with its folder, and the example package gains a folder
  macro with a classifier.
- **R956. In an `if` between checks, a branch that is not a read of a check is refused.**
- **R957. A read made only for the rerun comparison that fails, fails the job as any row
  write does.**
- **R958. A source with no rows is an answer:** `missing` is 0, and only a thrown error is
  unreadable. It corrects one choice left under R930's third point.
- **R959. History shows today's words for respelled values until Milestone 41.**
- **R960. The rewriter's tail stays last:** plans 04, 08, 09, 10 and 17 place their steps
  before the derived-members step.

**After the rulings.** Eleven revisers applied the findings, each opening a finding's
source first; plans 02 to 04, 07 to 10 and 17 to 47 are revised in place, and two further
passes corrected the design's parts and the points between plans. **The runbook is 36
steps:** the rebase by a build session is the new step 6 (R945); the eleven example
packages are tagged at step 19, before the second drain at step 20 (R948); `test/general`
is step 22 and `general` step 23. Those that cannot be undone are 3 (in one respect: a
released contract version is never withdrawn, R946), 10, 16 (in one respect), 19, 25, 27
and 35. The last point of return is before step 23; the switch is fixed forward from step
19; the refusal's way back ends at step 34. **The rewriter's steps have one stated order**
(part 09 § 5), assembled from the plans' own statements; six relative places in it are
filled by number only and are not ruled, and step 52 has no stated place. **Plan 34 holds
the release's states as a table** of eighteen rows: sixteen answer "no" to "sent twice?"
and to "failed for a sent document?", and two answer "yes" for one and the same stop, a
send activity that Durable runs a second time before its result was stored, which is
every job's own at-least-once property and is said in the contract. **Not settled by
R946:** plan 01's D15 and R262 put `v2027.01.1` on the provenance contract's `m40-build`
now, and a test holds it; releasing step 3 under another number needs a change to that
branch and that test which no plan's task holds. It is with the owner. Points the
revisers could not settle are with the owner in a further round.

Two points about code in use today were told to the owner and are not written here. Not
ruled: whether a package's name counts as an account id for the log-line rule. Not
checked: anything the three limits above name; whether the two new guard rules have holes
of their own; R946's and R948's stated bases.

### What the fourth read's revisions left, twelve points, each as recommended (R961 to R972)

Ruled 2026-12-28. Facts: R262 puts `v2027.01.1` on the provenance contract's build branch
now, and R203 says there is one contract version for 32 (both read); a release at step 3
and a "supported" release at step 10 are two different files (from the runbook as
revised); the release's mark is set before the first send (read, plan 34 as revised).
From the revisers' reports and not re-derived by the agent: six relative places in the
rewriter's order rest on no plan's statement and step 52 has no stated place; no fixture
rule uses arithmetic. Not checked: whether a production package uses arithmetic.

- **R961. The runbook's step 3 releases the provenance contract as `v2027.01.1`,** as plan
  01 has it, and step 10's "supported" release takes the next number the owner chooses.
  Plan 46 changes the one test at step 10. It reverses R946 on the number, which the
  agent had recommended without reading R262. R203's "one contract version for 32" reads
  "one content, released twice".
- **R962. A place in the rewriter's order that no plan fixes is filled by step number.**
  Step 52 stands between 50 and 53. The builder reports any such place that turns out to
  matter.
- **R963. R877 covers plans 24 and 26:** a job on a package published before either
  switch is refused at its start.
- **R964. Four points of the release.** "A send was accepted" (R932) is built as "a send
  was started". "Alerts once" from a route uses one more deployed orchestrator name. A
  send that failed because the text was already deleted raises no operator alert. The
  `failed` entry written when the tries are spent carries the fixed reason word
  `tries_spent`, never `null`.
- **R965. R949's wider reach is accepted and stated:** it may refuse an ordering or a
  number target fed by arithmetic over a nullable value. The other agent is asked how
  many production rules use arithmetic (`message-switch-facts.md`).
- **R966. Six choices of plan 21 stand:** the new sentences are said by the shape check
  and the parser, and the door adds only "unformatted"; the three-operand rewrite covers
  `<` and `<=` only; `profile`, `snippet`, `part`, `macro` and `renderer` at a path's
  start are never rewritten; with `--write` every file read is written; two shared
  sentences are split for the derived case; a standard operation's own version is
  `null`, meaning the standard defines it.
- **R967. The migration step writes the guard on a heading node whose loop an unwrap gave
  a condition** (plan 24). Basis: the agent's judgement; the code was not read for it.
- **R968. Three stated costs stand:** a node whose only reader loops over an empty folder
  publishes and never runs, named in the report's list; a line holding only `#` costs a
  document its grid tables; a send whose activity died before composing anything, then a
  fault, sends no "did not complete" message.
- **R969. Five readings stand:** a reader that reaches a node through an earlier pass and
  through this pass follows the ordinary rule (plan 25); a notice about a term that step
  51 then removes is left as it is (plan 26); the rule of a held notice is a JSON
  pointer, or "the body" (plan 23); the corpus's fictional job state is filled by the
  engine's own operations, never by hand (plan 43); going back accepts any 32 version of
  the same package (plan 44).
- **R970. A 5 to 30 job that Resume ends gets a history line of its own,** a draft for the
  sitting.
- **R971. The owner opens the content repository's draft pull request;** the build
  runbook has no row for it.
- **R972. No fifth read of whole plans is made.** What remains is left to each builder's
  blocks and each area's own review at build time. Four reads have each found less in
  the old text and more in the newest revision.

Still not ruled: whether a package's name counts as an account id for the log-line rule;
whether an issue is drafted for a point about code in use. The advisory for R752 is not
posted. Not read by anyone since these revisions: every passage changed on 2026-12-28.

### Three points left open after the fourth read, each as recommended (R973 to R975)

Ruled 2026-12-28. Measured for R974, on fictional text with the two pipelines built as
`ConsultMarkdown.cs` builds them, less the app's own link-scheme extension: the fault is
in Markdig 0.41.3 and is not in 1.8.0 (nine cases, both versions; the scratch project is
outside the repository). The app itself was not run.

- **R973. For the rule "no log line of a call holds an account id" (plans 40 and 44), an
  account id is the whole id.** A package's name is not one. Basis: the name is what
  pins, routes, records and the door's own answer carry; the agent's judgement.
- **R974. The point about the Markdown pipelines in use is an ordinary public issue,**
  drafted by the agent in conversation and posted on the owner's word as #1619
  (2026-12-28). Its detail is written in the issue and not here.
- **R975. The owner opens the advisory for R752 by hand, as a private advisory.** Opened
  by the owner on 2026-12-28 as the draft advisory GHSA-h7f9-8vrm-g8h3; its detail is in
  the advisory and not here. The session's token is not given the permission. The fix is a change of its own in shared
  code, made before the switch. **Published 2026-12-28:** on the owner's word the other
  agent merged the fix through public PR #1620 (the advisory's fork could not merge it),
  released it as v2026.12.5, checked production, and published the advisory with
  v2026.12.5 as its patched version (`SESSION-LOG.md`, Session 18, The advisory).

### After the other agent's replies of 2026-12-28, five points, each as recommended (R976 to R980)

Ruled 2026-12-28. The owner forwarded four messages; the replies are in
`other-agent-replies-2026-12-28.md` and `lookup-replies/reply-members.md`. Facts: fifty
ids in one lookup give a reply of 1,140,058 bytes, about 23,000 a concept (measured by the
other agent); plan 15 caps a lookup's reply at 1 MiB and its search asks for 5 concepts
(read); R250's last step names "the two agents with the tool" (read); thirteen agents'
latest versions carry the tool, two of them the engine's, and the dev app calls through
the same two (the other agent's read); the third package in use is an account's own, with
a name that starts with `acct-` (the other agent's read).

**Settled by the replies with no ruling.** R125's gate is passed (R506). The member names
of the two replies and the request body `conceptIds` are confirmed, so plan 15's block on
`MEMBERS-NOT-CONFIRMED` is lifted. The bulk-load reply does not keep the order asked for
and leaves out an id the server does not hold. No rule in any of the 182 stored versions
uses arithmetic, so R949 refuses nothing in production (R965's question is answered). No
job is in flight, scheduled or parked. No account pins an example package, which was
R948's ground. The model service numbers an agent's versions in sequence, so plan 17's
version of `judgement` must be deployed before plan 23's.

**Two assumptions of the agent's corrected.** The third package was taken for a public
one whose registry was in doubt (R774, R780); it is an account's own, and the note of
2026-12-24 had dropped its prefix. "The two agents with the tool" (R250, R822) are two of
thirteen.

- **R976. A lookup by ids sends at most 25 ids in one request.** It closes what R564 left.
  The reply cap stays 1 MiB.
- **R977. The one account's own package is republished at a model swap by the bulk door,
  as any account's package, and reaches 32 only when its owner asks, by importing and
  publishing it.** It closes R780 and R820. Until then that account's jobs stay at 31 and
  the last step is not taken.
- **R978. The last step deletes only the two agents the engine uses.** The other agent
  lists the other eleven for the owner to decide one by one, before the MCP app is
  stopped. It refines R250 and R822.
- **R979. Dev refuses jobs below 32 before production's last step.**
- **R980. The other agent is asked for the literal words the `type` member takes** in a
  description (`message-synonym-words.md`). The hand-written lookup replies (R504) are
  written when the words are back.

**The strict-mode check is back** (2026-12-28, on the owner's word): the model service
accepts an `answer` that may be `null` in both schema forms and the model answers `null`
where the text does not settle the question, on a separate throwaway agent that is
deleted. `judgement`'s numbering is untouched, so plan 17's version is 2 and plan 23's is
3. Plan 23's `anyOf` fallback and its block are gone. No ruling was needed. Not checked by the planning agent: any of the other agent's reads.

### After the words of a description, two points, each as recommended (R981, R982)

Ruled 2026-12-28. Facts, from the other agent's second read of one bulk-load reply of 50
concepts, read only: `type` takes `FSN`, `SYNONYM` and `TEXT_DEFINITION`; the preferred
term's own description is a `SYNONYM`; descriptions that are not active are in the list;
the edition holds two languages, `en` and `fr`, and 45 of the 50 concepts have an active
full name in each; the top-level `fsn.term` matched the English full name in all 50.
Read: plan 15 took as synonyms every active description of the synonym's `type`; its
search asks for English only; the detector's language is English only (R521). Not given:
the language of the description that matches `pt.term`.

- **R981. A synonym is a description that is active, whose `type` is `SYNONYM` and whose
  `lang` is `en`,** other than the one equal to the preferred term. A `TEXT_DEFINITION` is
  never a synonym.
- **R982. The preferred term must be the `term` of an active English `SYNONYM`
  description** of its concept; a reply where it is not is an invalid reply. The other
  agent is asked which language that description had in the 50 concepts.

The hand-written lookup replies (R504) are written in `lookup-replies/`: invented ids,
each `999` and digits that fail SNOMED's check digit, invented English and French terms,
and every case plan 15's map meets. Checked by a script: every id is of the invented
form; the map's rules give the expected candidates for the three searches and refuse the
reply that omits an id and the reply whose preferred term is French.

### After the text-writer version was deployed, one point, as recommended (R983)

Ruled 2026-12-28. Facts: version 49 of `test-json` is deployed, with no tool, and the
service's `latest` for it is now 49 (the other agent's report); the specVersion 31 path
calls version 48 and never retries without it (the other agent's read); the 5 to 30
path's `SendPromptAsync` sends the prompt again with no version after any 400 (read by the
planning agent); that retry fired 0 times in 1,033 production runs in 90 days and 3 times
on dev (the other agent's telemetry read).

- **R983. The 5 to 30 path's retry without a version now reaches version 49, and that is
  accepted.** Such a prompt is written by the agent with no SNOMED tool. Nothing is lost
  or leaked, and the retry already ignored the pinned version before 49 existed. Removing
  the retry is a change of its own to shared code in use, outside Milestone 40; it is not
  planned. Plan 19's R580 points are all answered.

The owner's fact, not ruled: how the Web deploys (the runbook's steps 4 and 10); asked of the other agent by R984. A point
about today's Markdig was told to the owner and is not written here. Not checked: 32's
code; any host or browser behaviour; any dev or production fact; whether Durable restarts
an instance scheduled twice (plan 34 blocks on it); whether a builder's guard will match
the measured one.

### How the Web deploys, three points, each as recommended (R984 to R986)

Read for it (2026-12-28; `.github/` not opened): the engine's production deploy is
release-driven (`main_canada-east-ai-function.yml`) and dev's is by hand
(`docs/CONFIGURATION.md`, Environments); the Function App deploys only on
`src/Consultologist.Api/**` and the Web's deploy ignores api, tests, docs and markdown
(`AGENTS.md`; the first half is out of date, R991); the Web writes its commit into its build and Profile shows it beside the
engine's (`CONFIGURATION.md`, `Build:Commit`, #412); an open tab keeps the old Web until
its user clicks Reload (`CONFIGURATION.md`, "How a new build reaches an open tab"). Not
written anywhere the agent may read: what starts the Web's production deploy, and whether
the release workflow drains and resumes by itself.

- **R984. The workflows are read by the other agent, not the planning agent.** The
  planning agent writes `message-web-deploy.md` (four read-only questions: the Web's
  trigger and paths, the release's drain, anything else that deploys, deploys by hand);
  the owner forwards it, and the answers are written into plan 46's steps 4, 11, 13 and
  14. Basis: the facts are in files the planning agent does not open; the agent's
  judgement.
- **R985. Steps 4 and 11 check the Web's commit.** In a freshly loaded tab, Profile shows
  the Web's full commit as the merge commit of that step, and at step 4 the engine's as
  the release's. Basis: read (#412); no new code.
- **R986. A tab open since before step 4 keeps the old Web,** so R825's order holds only
  for tabs loaded since; step 13 says so and nothing forces a reload. What that Web shows
  for a 32 package and a 32 job is not verified: `plan-45`'s Task 1 reports it, by
  `plan-01`'s three Web tests run against `main`'s Web. Basis: read (#412, D10); not tried.

The decisions that rest on the reply wait for it: where the Web reaches production,
whether R825's order holds, and whether step 4's own drain is numbered.

### After the workflows were read, six points, each as recommended (R987 to R992)

Read by the other agent on 2026-12-28 (`other-agent-replies-2026-12-28.md`, "To
`message-web-deploy.md`"; the planning agent did not open `.github/`): the Web's production
deploy runs on every push to `main` outside `src/Consultologist.Api/**`, `tests/**`,
`docs/**`, `*.md` and `tests.yml`, and by hand, never on a release; a submodule pointer is
not ignored; every published release, and every start by hand, deploys the engine whatever
it changes, and a start by hand stamps only the commit; the release workflow neither drains
nor resumes, though `engine-v31.md` says it must.

- **R987. Runbook step 4 is one step in four parts, in this order:** the merge of
  `m40-build` into `main` (the Web deploys; Profile checked), a drain by hand, the release
  (the engine deploys; probe, attestation on every instance, Profile), Resume. Way back:
  the previous release inside a drain for the engine, a revert commit on `main` for the
  Web. One number, so no later step or ruling moves. Basis: read for the triggers; the
  order is the agent's judgement (jobs are parked only for the engine's deploy).
- **R988. The Web deploys at the merges of steps 4 and 11,** each before the release that
  follows (steps 4 and 13), so R825 holds as read. Step 11's merge moves the three
  submodule pointers and always deploys the Web; that Web holds what merged into
  `m40-build` since step 4 and meets step 4's engine, with 32 off, until step 13. Basis:
  read.
- **R989. From step 3 to the end,** no release is published but the runbook's and a fix
  forward, each inside a drain by hand; the engine's workflow is never started by hand in
  production; nothing is pushed to `main` outside the ignored paths but the runbook's
  merges and a fix forward. The "if the workflow drains by itself" passages are removed.
  Basis: read for the triggers and the stamp; the rule is the agent's judgement.
- **R990. A release is redeployed by re-running its workflow run,** which keeps its release
  event and tag, inside a drain; if it can no longer be re-run, by a start by hand on the
  release's tag, whose attestation then names the commit only, accepted for that redeploy.
  Basis: the agent's judgement; that a re-run keeps its event, and GitHub's 30-day limit on
  re-runs, are the agent's knowledge, not checked, and plan 46's "Not verified" says so.
- **R991. The notes' wrong fact is corrected:** plan 42 no longer says its change deploys
  because of its path, and the facts paragraph of R984 to R986 notes that `AGENTS.md`'s
  Function App filter is out of date. `AGENTS.md` is a protected path and is left as it
  is; the point is told to the owner, to correct by hand if wanted. Basis: read.
- **R992. The release workflow's missing drain is an ordinary public issue,** outside
  Milestone 40, drafted by the agent in conversation and posted on the owner's word as
  #1621 (2026-12-28).
  Nothing in `.github/` is changed by the agent; the runbook drains by hand either way.
  Basis: read (`engine-v31.md`; the other agent's read).

### Approving plans 01 to 03, four points, each as recommended (R993 to R996)

Read for it (2026-12-28): plans 01 to 03 in full, with nothing found that stops their build;
`factoryctl add plan` pins a plan read from the base branch on GitHub, `main`, where neither
the plans nor `package-format-v32/` are yet (`m40-planning` is 174 commits ahead, all under
`docs/`); the m40 build is not installed, and its config lists area 00 only; factoryctl on
the server is 0.4.0, a breaking release (`/usr/share/doc/factoryctl/docs/08-distribution.md`,
"Upgrading from 0.3.0 to 0.4.0"): a config needs `[sessions] claude_version` and an effort
level, and a runbook drops "Make the worktree"; `tests.yml` does not run for `m40-build`
(the other agent's read); `stop_on_plan_change = true`. Markdig is still 0.41.3, as plan
03's measurement used.

- **R993. Plans 01 to 03 are approved together, by one ordered list** in plan 01's owner
  actions: merge `m40-planning` into `main`; add `m40-build` to `tests.yml`; install the
  build on 0.4.0 and run `doctor` until every row passes; create the parent issue and the
  three area issues; `add plan` for 00, then `add area` and `add plan` for 01 and for 02.
  Plans 02 and 03 point to it. The build stops after area 02 until area 03 is approved.
  Basis: read for the commands and the base branch; together is the agent's judgement.
- **R994. A pinned plan's file changes only on the owner's word,** with `add plan` run
  again to replace the pin. A later ruling that bears on it is written into the later plan
  that builds it; a change to what the pinned plan itself builds goes to the owner first.
  Basis: read (`stop_on_plan_change`, `add plan`).
- **R995. The config and the runbook are brought to factoryctl 0.4.0:** the config gains
  `claude_version = "2.1.330"`, the installed version and the one 0.4.0 was tested with;
  the runbook's step 2 says the session starts in the area's worktree, made by the update,
  and no longer makes it; plan 01's list holds the upgrade's server steps. Basis: read.
- **R996. The sessions' effort level is `high`.** Basis: the agent's judgement, not
  measured; Milestone 39 passed none. Raised for one area if it stalls.

### R274's issue, posted, ruled 2026-12-31 (R997)

Read for it: R256 and R271 to R274; milestones 42 to 44 as GitHub describes them (43:
"measured in the beta, before XML", measurements and beta data; 44: only if the move to XML
is approved). The agent recommended no milestone, as R274 ruled.

- **R997. R274's issue goes in Milestone 43,** on the owner's word, changing R274's "in no
  milestone". Posted as #1628 with the four groups of R256 (E52, E53, E54, E56), R271 to
  R273's sentences, and the design's paths; no label. The refusals are still lifted only
  when a real package needs one; the beta shows whether any does. Basis: the owner's choice.

### factoryctl 0.5.0 and the server accounts, ruled 2027-01-01 (R998, R999)

Read for it: `factoryctl version` on the server, 0.5.0 (built 2027-01-01, tested with Claude
Code 2.1.330); factoryctl's `08-distribution.md`, "Upgrading from 0.4.0 to 0.5.0" (config
format 3 unchanged, no config, unit, settings or template change) and "Installing a build"
(0.5.0's order: `init accounts`, `init credentials`, the new `init checkouts`, `init units`
reloading systemd, the session socket, `stage config` seeding the template, the rulesets
printed by `setup`); `07-build-server.md`, "Accounts", "A project's next build on the same
pair" and "The two tokens' permissions". The m40 build was not yet installed.

- **R998. Plan 01's step 3 follows factoryctl 0.5.0's install order,** as `factoryctl setup
  m40` prints it, with the config unchanged: accounts, the admin's steps, credentials with
  the two fine-grained tokens (on `Consultologist-Factory`, R266; Only select repositories,
  the four of the build; the permissions of `07-build-server.md`; an expiry; the
  organisation's approval), checkouts, settings and units, the session socket, the template,
  the rulesets, `doctor` until every row passes, and `runbook` compared. `run` waits for
  steps 4 to 7. The config's header and comments say 0.5.0. Plan 01 is changed before `add
  plan` pins it (R994). Basis: read.
- **R999. The server accounts are `factory-build-1` and `factory-driver-1`,** replacing
  R266's `m40-build` and `m40-driver`, so that later builds (m41, m42 …) reuse the pair one
  after another, each after the one before is removed as `07-build-server.md` says; two
  installed builds never share it (`builds_clash`). The tokens and deploy keys stay for a
  later build only if its repositories are the same. The config's seven paths follow; the
  runbook's step 2 worktree path is changed by the owner's hand on `main`, before the first
  run. The branch `m40-build` keeps its name. Basis: the owner's choice; the reuse rules read.

### Milestone 41 brought to the GUI for specVersion 32, ruled 2027-01-01 (R1000 to R1003)

Read for it, by a helper the agent briefed and then spot-checked: Milestone 41's 14 open issues;
`design-32/` parts 01 to 10; `triage.md`; every "Milestone 41" in this file and in the plans.
Checked by the agent: a 32 package opens read-only and cannot be edited after Milestone 40
(`V31PackageView.razor`: "editing returns in a later release"; plan 03, "The Editor is
Milestone 41"); part 08 § 11's table "Waits for Milestone 41"; R250's note that #1450 still
describes all three stages as Milestone 41's; #1402 is in Milestone 44; plan 25 places
`GateDeriver` for the gate preview. Plans 35, 42, 43, 45 and 47 build none of the new issues.

- **R1000. The 14 open issues of Milestone 41 are updated for 32,** each changing only the
  points found out of date and ending with a short "Updated for specVersion 32" list of its
  sources. None is closed. Basis: read.
- **R1001. Five issues are created in Milestone 41:** the Editor opening, editing and saving a
  32 package, with what publish derives shown read-only as a section; formats at 32; the
  catalogue view and the `using` picker; History at 32 (part 08 § 11's list and the rest left
  to the record); Create at 32 (file inputs, rerun, release). Basis: read; the grouping is
  the agent's judgement.
- **R1002. #1470's trigger is a plain `enum` shown on Create, with no titles,** since every
  enum value is snake_case at 32 and "looks like codes" would match them all. Basis: the
  agent's judgement; no ruling defined it.
- **R1003. #1604's screens are removed before the 32 Editor's panes are built, in the same
  release as the 32 Editor,** so authors are never without an editor. Basis: the agent's
  judgement; no ruling covered the gap.

Kept open inside the issues: whether 32 node rows carry a general `reads` member (#1414); no
32 job has been tried in the Web yet.

### Secrets, environments and interaction limits before `run`, ruled 2027-01-02 (R1004 to R1007)

Asked by the other agent's read of `doctor m40` and of the repository's settings (2027-01-02,
read only; forwarded by the owner): `Consultologist-Blazor` has five repository-level secrets
(the two Static Web Apps' deployment tokens and the engine deploy identity's three Azure
sign-in ids); its six environments have no deployment rule and hold no secret, but the engine's
production deploy and the three registries' publishes sign in to Azure through federated
credentials trusting the environments `production` and `registry`; interaction limits are off.
Read by the agent: factoryctl's `06-safety.md` § 2 and § 8, `07-build-server.md` (the GitHub
settings table), `04-commands.md` (`doctor`'s `secrets` and `environments` rows; `run`'s
checks, which hold neither), and the other agent's read of the workflows in
`other-agent-replies-2026-12-28.md`. The agent did not open `.github/`. Found: `run` does not
refuse on either row; the Web's workflow runs only for `main` and pull requests into `main`, so a
session reaches its token only by opening a pull request into `main`; a session cannot add or
change a workflow file, create a release, dispatch a workflow, or (with the tag ruleset `run`
requires) push a tag, so the federated route is already closed by other layers; an environment's
tag-pattern rule passes `doctor` once its repository has the tag ruleset on all tags with no
bypass, which `setup` prints for every repository.

- **R1004. The two Static Web App deployment tokens move to one environment, `web-production`,
  allowed only from `main`,** named only by the production upload jobs. Pull request previews
  into `main` stop for the build; area pull requests never had them, and planning's are docs
  only. Bringing previews back is a question for after Milestone 40. Basis: the agent's
  judgement; that Azure offers no preview-only token is the agent's understanding, not checked.
- **R1005. The three Azure sign-in ids become repository variables** (`vars.…` in place of
  `secrets.…`), so no repository-level secret is left. They sign in to nothing on their own, and
  the repository is public, so they become readable there; the guard is R1006's rule on each
  federated credential's environment. Basis: the agent's judgement.
- **R1006. Deployment rules on the environments trusted by sign-in:** `production` allows `main`
  (a dispatch) and the tag pattern `v*` (a release); each content repository's `registry` allows
  the tag pattern `*-v*`. `dev` and `sweep` stay as they are (they reach only dev and preview
  resources, and the dev deploy for 32 is dispatched from `m40-build`). The other agent checks
  the patterns against the triggers before the owner applies them. A release or publish during
  the build needs the tag ruleset switched off briefly by the owner, and on again. Basis: read
  for what `doctor` accepts; the patterns the agent's judgement from the other agent's read.
- **R1007. Interaction limits on `Consultologist-Blazor` are set to `collaborators_only` for six
  months** (factoryctl's A8; `doctor` warns a month before they end), and the other agent's
  point 2 goes to the factoryctl agent as a suggestion for `doctor`: an environment with no
  secret can still be the key to a cloud sign-in. Not urgent: sessions cannot reach it today.
  Basis: read for A8; passing it on the agent's judgement.

The changes are to `.github/workflows/` and to the repositories' settings: the owner's by hand,
or the other agent's on the owner's word. The planning agent makes none of them
(`message-secrets-and-environments.md`).

### The content repositories' rulesets, and the Blazor settings, ruled 2027-01-02 (R1008 to R1010)

Asked by the other agent (2027-01-02): `setup`'s "m40: main and integration branch" ruleset,
printed for every repository, requires the checks `test` and `e2e` from `[gate]
required_checks`. Read by the agent: the three content repositories report `validate` (and
CodeQL) on pull requests and `publish` on pushes to `main`, never `test` or `e2e`; each has one
ruleset, "protect main branch" (pull request, deletion, no force push; no required check);
factoryctl's `03-build-model.md` and `06-safety.md` say sessions push a content repository's
integration branch directly, ungated (M39's choice), and plan 01's Task 4 does so. So the printed
ruleset would freeze those `main` branches and refuse every session's push to their `m40-build`.

- **R1008. The three content repositories do not get `setup`'s "m40: main and integration
  branch" ruleset.** `main` keeps "protect main branch", with `validate` added as a required
  check (the other agent first confirms it runs on pull requests into `main`); `m40-build` gets
  a ruleset of only `deletion` and `non_fast_forward`, active, no bypass; the tags get `setup`'s
  "m40: tags, no bypass" as printed. The other agent then runs `doctor m40`, read only, and
  reports the `rulesets` rows; a failure there on this layout belongs to R1009's bug. Basis: read;
  requiring `validate` the agent's judgement.
- **R1009. The mismatch goes to the factoryctl agent as a probable bug in `setup`:** the content
  repositories' printed ruleset takes its checks from `[gate] required_checks`, which only the
  build's own repository reports, and its pull-request rule on their integration branch
  contradicts the direct pushes factoryctl documents. Basis: read.
- **R1010. On `Consultologist-Blazor`, the other agent makes, on the owner's word:** `setup`'s
  "m40: main and integration branch" (required `test` and `e2e`, which already report on pull
  requests into `main`) and "m40: area branches, no force push" as printed; squash merging
  turned on (factoryctl #100: the gate squashes a pull request whose own commits change and put
  back a protected path); and R1007's interaction limits. `keep m40-planning` is untouched.
  Basis: read; R1007.

### The fifth read of plans 04 to 47, first round: plans 04 to 12, ruled 2027-01-02 (R1011 to R1017)

On the owner's word, eleven readers read plans 04 to 47 against the writing-plans skill's
self-review, the design, the rulings (R931 to R972's passages above all) and 31's code, read
only; their reports are outside the repository (`/home/factory/Projects/M40/scratch-fifth-read/`).
Verdicts: plan 25 ready; 33 plans ready with corrections; plans 06, 08, 09, 16, 17, 30, 34, 38,
43 and 46 not ready. Checked by the agent against the source: the 23 relation kinds in the six
recordings (plan 16 says 21); `GraphMailClient`'s twenty pages; `AdminDrain.QueryOf`'s comment
on the custom status; `Shared/Create31/RunView31.razor` printing the stored status; `NodeCall`'s
`if`; plan 46's step 35 naming `test-json`, the deployed name of 32's `text_writer`; the two
"rebase" passages; the runbook's row 03; the contract repositories' READMEs ("merging to `main`
publishes — there is no tag"). The other findings are the readers' own. The rulings come in
rounds, in build order.

- **R1011. R1006 is corrected: each content repository's `registry` environment allows the
  branch `main`,** not the tag pattern `*-v*`: the three publish on a merge to `main`, with no
  tag. `production` keeps `main` and `v*`. The agent took "the registries publish on tags" from
  the other agent's message without reading the READMEs. Basis: read.
- **R1012. The second plan of an area takes the area's id with a `b`** (`04b`, `05b`, `10b` …):
  its own `add area` and `add plan`, its branch `m40-area-<id>`, its issue titled for that id.
  `add plan` on the first plan's id would replace that plan's pin. It settles the "area id not
  chosen" notes of the seventeen second-pull-request plans. Basis: read (factoryctl's
  `04-commands.md` and `05-configuration.md`: the id's pattern; "adds or replaces").
- **R1013. The runbook's row and section for area 03 say file inputs, not the converter,**
  changed by the agent on the owner's word, with the config's comment and the 32 index.
  Basis: read (plan 04: "This plan is not the converter").
- **R1014. On a page with a text layer, a region of the service's answer that holds no
  text-layer word is written with the service's own words** (a stamp, a scanned signature, a
  picture with words). The page stays `text_layer`; the confidence gate still does not apply
  (R381). Files 11 and 12 get goldens through the text-layer arm. Basis: the reader's read of
  part 02 § 3.2 ("the text detected inside it"); the agent's judgement.
- **R1015. R418 is restated: a 32 message is refused when the reader could not list every
  attachment,** and the sender is told there are too many, with no number. Today's bound is
  twenty pages of Graph's listing, not twenty attachments. Plan 08's D3 (a bare read of an
  optional boolean refused) is deleted: R65 and part 03 § 7 refuse it on a `judgement`'s
  `answer` only. Basis: read.
- **R1016. At 32 `date.to_string` prints a date-time that carries an offset at its own clock
  time,** never moved to the machine's zone; 31's result is named in the pull request as a
  difference. Basis: the reader's measurement (`%H` gives 23 under UTC and 18 under Toronto for
  `…T15:04:05-08:00`); R441's aim.
- **R1017. An audio file's extraction row records the service as the name `speech` and the
  client library's version** (the shared result's extractor id), in plans 07 and 10. 31
  records no more. Basis: the readers' read of `ExtractionSteps.cs` and `AzureSpeechToText.cs`.

### The fifth read, second round: plans 13 to 22, ruled 2027-01-02 (R1018 to R1026)

- **R1018. The detector's closed lists are written by the planning agent into the planning
  folder** (categories, relation kinds, roles, assertion values), from Microsoft's public
  reference for model version `2023-12-01`, checked against the six recordings. The count of
  relation kinds is what that gives, changing R234's 21 (the recordings hold 23); a role is a
  closed list too. Plan 16 copies the file. Basis: measured; R234's rule that the lists are
  fixed for the pinned model version.
- **R1019. A text of white space only is not sent to the detector:** the engine gives empty
  findings and relations, which `onEmpty` handles, found before sending as `too_long` is. It
  changes plan 16's D11. Basis: the reader's read; the agent's judgement.
- **R1020. Plan 16's builder measures the stored row of a 60,000-character fictional text and
  blocks if the job fails;** `maxCharacters` is not lowered on a guess. Basis: the reader's
  measurement (about 31 bytes of mapped value for each character on one recording; R888's note).
- **R1021. Plan 14's D3 stands,** with the notice and the test the reader names for two inline
  formats of one type and different descriptions. Basis: the reader's judgement.
- **R1022. The catalogue's keyword check runs on each agent's `current` version only** (as R930
  for the contract test). `judgement` version 1 stays listed as it is (R71), deployed for 31;
  a 32 package pinned to it is published again. Plan 23 has the same rule for versions 1 and
  2; plan 13's D8 says so. Applied with it and needing no ruling: the `quote` description is
  R252's, word for word, and `plaintext`'s line is not sent for it; version 2 is deployed once
  area 09's pull request is merged into `m40-build`, and the owner compares the reported
  hash with the catalogue's. Basis: read.
- **R1023. A concept the map refuses (R519, R982) makes a lookup by ids invalid, and the node
  fails,** for now: said in plan 19, tested, and read for on dev; ruled again when item 6 of
  `message-synonym-words.md` is answered. Basis: read.
- **R1024. 32's agent definitions (`judgement@2`, `judgement@3`, `text_writer@49`) reach the
  public `agent-definitions` registry at the contracts' release,** published by the other agent
  through a script change made in plan 46; no build session publishes them. Basis: the reader's
  read of `publish-agent-definition.sh`.
- **R1025. A decision's reads at 32 hold `missing` and `missing_some` paths,** recorded as a 31
  fault fixed in V32 (plan 20, D19). Basis: the reader's read of 31's contract.
- **R1026. Plan 21's two choices stand:** an untyped list operand's undecided path is not
  reported (R844), and without `--write` a stale `dag.mmd` counts as "would change" (R247,
  R594); a package whose drawing cannot be compiled is listed as not compared, exit code 2.
  Basis: read.

### The fifth read, what the first two rounds left, ruled 2027-01-02 (R1027 to R1031)

Found by the agent while carrying out R1018: Microsoft's public reference (read 2027-01-02)
lists 36 categories and the four assertions' values, which agree with the recordings, and 37
relation kinds, which do not: the recordings hold `BodySiteOfExamination`, which it lacks. It
publishes no list of roles. The other four points are the revisers' of plans 04 to 12.

- **R1027. In `health_findings`, a relation's `kind` and a member's `role` are open:** the
  service's word in snake_case, held to the id pattern and nothing more. `category` and the
  four assertions stay closed lists. It changes R234 for the two members and replaces R1018's
  closed lists for them; `detector-lists.md` holds the closed lists and, for information, the
  38 kinds and 17 roles known. Basis: measured; the choice is the agent's judgement.
- **R1028. Two files on one rows input are refused,** with a sentence of their own (plan 11).
  Basis: the reviser's recommendation; the agent's judgement.
- **R1029. An uploaded image's hash is recorded once for each element** of a list of images,
  beside that element's stored hash (plan 12), reading R456 onto lists. Basis: the reviser's
  reading (two uploads that differ only in metadata clean to the same bytes).
- **R1030. At the email door a start refused as `converter-unavailable` is recorded as
  rejected attachments,** as one refused for `ocr-unavailable` is today (plan 06). Basis: the
  reviser's read.
- **R1031. A file Content Understanding read records the PDF extractor's id for a PDF and a new
  `layout/<library version>` id for an image file; the service's recorded name is one constant,
  `Azure AI Content Understanding`,** in the layout client (plans 06 and 07). Basis: the
  revisers' recommendations.

### The fifth read, third round: plans 23 to 34, ruled 2027-01-02 (R1032 to R1036)

Plans 23 to 29, 31 and 32 needed no ruling.

- **R1032. R959 covers the Create page's run rail:** for a 32 job it shows today's words,
  through the Web's values map, and `Shared/Create31/RunView31.razor` reads `title` and then
  `label` for its heading; one function and one line of one view, as R671, R692 and R907 allow
  for History (plan 30). Basis: the reader's read of the view; the agent's judgement.
- **R1033. Plan 34's four proofs of the Durable backend are its first task,** with two more
  cases for the mark read back (`getInputsAndOutputs: true`; an instance ended by hand and one
  failed in a later episode), and it **blocks** there where no Functions host and storage
  emulator can be run. The owner installs Azure Functions Core Tools 4 and Azurite for
  `factory-build-1` before that area starts. Basis: the reader's measurement on the planning
  machine (neither tool for this user); the build user's tools not checked.
- **R1034. Where a release's kinds cannot be read and the job's text has been dropped, nothing
  is scheduled, appended or alerted** (plan 34), narrowing R933: nothing can be sent any more.
  Basis: the reader's read; the agent's judgement.
- **R1035. An event's `atUtc` is in the record's clock form** (plan 33, D3); part 08 § 9.3's
  example is corrected to it. Basis: the reader's recommendation.
- **R1036. A marker sentence that is blank once its snippets are filled is refused at
  publish,** as the written empty string is (plan 29). Basis: the reader's read of part 06
  § 6.2 and R953.

### The fifth read, fourth round: plans 35 to 47, ruled 2027-01-02 (R1037 to R1045)

Plans 39 to 42, 44 and 47 needed no ruling. Plans 04 to 34 were revised before this round:
every finding was checked against the source by its reviser first, and none was refused.

- **R1037. Plan 38's guard holds the second condition of R931 to a wider pattern:** a `+`
  followed by `-`, `=` or `:`, where the `+` is the line's first character or comes straight
  after white space or `>` (`(?:^|[\s>])\+[-=:]`). A document whose prose outside a table holds
  such a run loses its grid tables and no text. Basis: the reader's measurement (eight
  documents that pass the narrower pattern with a repeat and a loss that cancel); the wider
  pattern was checked on those eight only.
- **R1038. A row, or a cell, whose whole text is a thematic break, a code fence or a footer
  mark is accepted as drawn** (a line or an empty block; no word is lost), and plan 38 names it
  under what the guard does not see. Basis: measured by the reader.
- **R1039. At the switch's step 35 the other agent deletes the agent `concept-extraction` and,
  of `test-json`, only the versions that carry the tool: never version 49 (32's `text_writer`)
  and never the agent.** If a single version cannot be deleted, nothing of `test-json` is
  deleted, and the stopped MCP app and the setting are relied on. The other agent is asked
  first whether one version can be deleted. It changes the words of R250 and R978. Basis: read
  (plan 13's `deployedName`; plan 19; the reply of 2026-12-28).
- **R1040. A later `m40-build` reaches plan 46's branch by a merge, not a rebase** (the switch's
  step 6, its check reworded), since the area branches' ruleset refuses a force push (R1010);
  the runbook's "Area 20c" says so, changed by the agent on the owner's word. Basis: read.
- **R1041. R961 stands for the provenance contract's number** (R946's point), and
  `TheProvenanceVersion_Is32s` stops holding a literal after the switch. Basis: the reader's
  recommendation.
- **R1042. Plan 43's fictional job state is written only by the entity's own operations:** the
  test writes their inputs, with fixed fictional values and the starter's own hash function,
  and never a state by hand (R969). Basis: the reader's read.
- **R1043. R986 stands, and the switch's step 13 has the owner ask the clinicians to reload
  after step 4,** since the report cannot show what an old tab draws for real 32 shapes.
  Basis: the reader's judgement.
- **R1044. For a release one of whose destinations has no `delivery` entry, plan 35's page
  shows one fixed line,** drafted "The log does not show whether this was sent to
  *destination*.", for the sentences sitting. Basis: plan 34's reviser.
- **R1045. Nine choices the revisers made in plans 13 to 33 stand:** a refused model is named
  by its entry's `title` (plan 13); the detector's `identity.name` is
  `text_analytics_for_health` (plan 16); a text that begins with blank lines has its first
  words as sentence 1 (plan 16); the id pattern on a relation's `kind` and `role` is the
  mapper's check (plan 16); the runner checks a too-long text before it counts a call (plan
  16); the events schema's `$id` is `urn:consultologist:provenance:13:schema:event` (plan 33);
  `whole` sits after `leaves` in a node row (plan 31); a rerun's source id is not read while
  its parameter is off (plan 32); "blank" in R1036 is empty or white space only (plan 29).
  Basis: each reviser's recommendation; not checked one by one by the agent.

### The fifth read, what the fourth round left, ruled 2027-01-02 (R1046 to R1048)

Measured by plan 38's reviser after R1037: the wider pattern trips all eight of the reader's
documents, and of 64 new hand documents three kinds still pass with a repeat and a loss that
cancel (a footnote or a footer opener with no space before `+-`; a `+-` as the first line of a
grid table's own cell; a stray full rule with a crafted cell). The 60,000 generated tables say
nothing of the pattern, since the generator writes no `+-` outside a table.

- **R1046. Plan 38 is held as not ready, and its pattern is patched no further.** Five reads
  have each found documents that pass it. Before the next ruling the agent makes one study:
  plan 38 and its measurements read whole; a generator that draws every kind of block opener;
  a check of another kind tried (the order of the rendering's words against the source's, not
  only their counts); and the same documents under the newer Markdig. One proposal then comes
  to the owner with its numbers. The plan keeps R1037 and R1038 as written meanwhile, with the
  three kinds recorded as not ruled. Basis: the agent's judgement; neither alternative is
  verified.
- **R1047. One exception to R1042: after the entity's operations have run, plan 43's test sets
  the clock members they stamp from the wall clock** (`createdAtUtc`, `completedAtUtc` and each
  History event's time) **to fixed values, and nothing else.** The shared entity gets no clock.
  Basis: the reviser's read of `ConsultGenerationState.cs` (`Create`, `FinalizeJob`).
- **R1048. If the sentences sitting is held after plan 45's pull request is merged, its Task 2
  is built as area `20e`, under a plan file of its own** that the planning agent writes then;
  factoryctl takes one plan file for one area. Held before area `20b` is built, Task 2 is
  built there. Basis: the reviser's read of factoryctl's `05-configuration.md`.

### Found by the verification of the corrections, ruled 2027-01-02 (R1049)

Six verifiers read the day's changes to plans 04 to 47 (but plan 38) against the findings, the
rulings, the code and the neighbouring plans. Found in plan 28: its Task 5 keys the composer's
`Placed` map by position in the numbered list and keeps no map by site, while plan 23's
`ComposeQuestion` renders a question's snippets with a request keyed by site, and plan 28 never
mentions a question.

- **R1049. A question's snippets are not entries of the numbered list and have no number.**
  After plan 28 the question's composer takes no `Placed` map: every snippet a question may
  place has `"if": null` (R614), so each is placed. Plans 23, 28 and 29 say so, with one test.
  Basis: read (plan 23, what a question may place; part 06 § 13.3); the choice is the agent's
  judgement.

- **R1050. R1047 is extended by one member: plan 43's helper also sets `DecidedAtUtc`, to the
  same fixed value as `createdAtUtc`.** `Initialize` copies it from `CreatedAtUtc` for a job
  that does not start deciding (`Seed`), and the job's answer carries it. Any other member
  that differs between two runs stays a block. Basis: the verifier's read of
  `ConsultGenerationState.cs`; the V32 starter's model never sets `Deciding` (searched).

### Plan 38's guard after the study, ruled 2027-01-02 (R1051 to R1053)

The study R1046 asked for (notes and every script in
`/home/factory/Projects/M40/scratch-fifth-read/study-38/`, outside the repository; read only;
fictional text). Run: 150,000 generated documents, 147,515 distinct, from 84 kinds of block
opener, under Markdig 0.41.3 and again under 1.8.0, with a twin of each document as the ground
truth, and 98 hand documents (101 with three written later by the reviser). Of 106,511 documents that carry words, 92,739 are faulty, 19,841
with a repeat and a loss of the same words. The plan's guard (R1037's pattern) passes 2,323 of
them and refuses all 23,059 sound tables that stand beside a line such as "K +: raised". A
check on the order of the words passes none of the 92,739 and refuses none of the sound
documents tried. Under 1.8.0 no document has a repeat, but the rendering with grid tables off
differs from 0.41.3 in 4.2% of the documents, so 31's output would move. Found besides, and
passed by the plan's guard on both versions: two paragraphs in a cell of a table inside a cell
printed run together. Not run: real text, the PDF writer, the browser, `\r\n` line endings,
openers inside cells beyond six kinds. Nothing in it shows a guard safe.

- **R1051. Plan 38's guard compares the words of the two renderings in order,** grid tables on
  and off, and no longer holds a pattern on the source: the words inside one table need only be
  its cells' words, each cell in its own order, and every line of a table region has the same
  indent and length (the study's "Q3", defined in its notes). R931's empty-block rule is kept.
  It replaces R1037's pattern and R931's second condition. Basis: measured.
- **R1052. A table row with a lone `+` at a column of the rule, after an empty cell, turns grid
  tables off for the document:** the `+` is otherwise not shown, under either guard (6,796
  generated documents). Basis: measured; the choice is the agent's judgement.
- **R1053. A mark drawn as a line in one place and printed as characters in another, which
  cancel in the order of the words, is accepted,** named in the plan beside R1038's kind (143
  generated documents; no word differs). Basis: measured.

### The end of the fifth read: plan 38's three points, the plans ruled ready, the runbook (R1054 to R1056)

After R1051 to R1053 plan 38's guard was rewritten, and a reader who saw none of the study's
code built it from the plan's text alone: its answers equal the recorded ones on the 150,000
stored documents and the 101 hand files, and the stated ones on the 45 documents the plan
writes out. Five sentences that left it a choice were made exact. Nothing shows the guard
safe. Every plan from 04 to 47 has had the fifth read, a reviser who checked each finding
against the source before applying it, and a verifier of the changes; the last hand edits had
a second pass.

- **R1054. Plan 38's three points:** R1052's "a column of the rule" is any column point 3
  remembers, from any rule segment (it catches a lone `+` in a table inside a cell, and costs
  33 of 642 generated nested tables); a mark as a later line of a cell (six generated
  documents) is accepted with R1038's kind; the writer's bound of 2 in 100 stands unchanged.
  Basis: the reviser's measurements.
- **R1055. Plans 04 to 47 are ruled ready to approve,** as R993 ruled plans 01 to 03. Each is
  approved by the owner's `add area` and `add plan` with its area id (R1012), a few areas ahead
  of the build, so that what an earlier area shows can still be written into a later plan
  before it is pinned (R994). Ready does not mean proved: nothing of 32 is built, every plan
  lists what only a build can show, and each blocks where it says. Basis: the day's reads; the
  agent's judgement.
- **R1056. The build runbook's table gains a row for each area from 04 to 20d, and its "Area
  20c" three points** (the `needs-decision` label once built; the contract branches merged in
  the same session as the area's branch; Task 1's branches from the pinned commit once the
  switch's step 3 is done), written by the agent on the owner's word. A new row's slice is
  left to its plan. Basis: plan 46's reviser and verifier.

### After the other agent's reads of the rulesets and the workflows, ruled 2027-01-02 (R1057 to R1061)

The other agent's reply (forwarded by the owner; its read of the workflows, not the planning
agent's). Done by it as ruled: on `Consultologist-Blazor`, `setup`'s two rulesets (main and
integration branch; area branches), squash merging, interaction limits `collaborators_only`
until 2027-07-01 (R1010); on each content repository, `validate` required on `main` and a
ruleset of `deletion` and `non_fast_forward` on `m40-build` (R1008). `doctor m40` then shows
`rulesets`, `approving reviews`, `squash merges` and `environments` passing; `area branches`
and `interaction limits` as "check by hand", checked by hand and right; `tag ruleset` and
`secrets` failing. Read by it: each content repository's `publish.yml` runs on a push to `main`
and on a dispatch, in the environment `registry`, and after publishing makes a tag itself with
`gh release create` under the workflow's own token; each Web workflow reads its deployment
token in two jobs (the build and deploy job, on push, dispatch and pull request; the close job,
on a closed pull request); the three Azure ids are read as secrets by the engine's production
workflow only, and the repository already holds variables for the tenant and the subscription.
The content repositories' existing ruleset is named "protect main" (R1008 wrote "protect main
branch").

- **R1057. The tag ruleset on `Consultologist-Blazor` is created now,** as `setup` prints it,
  by the other agent on the owner's word. Basis: read (`run` requires it; R1006).
- **R1058. Each content repository gets the tag ruleset as printed, with no bypass, and content
  publishes are held for the length of the build.** Their `main` changes only by the owner's
  merges, at the switch's steps 3 and 10; there the owner switches the ruleset off before the
  merge and on again after the publish job has ended, since that job makes a tag itself. No
  bypass is given to GitHub Actions: factoryctl forbids any, a write deploy key counting as
  the admin role. Plan 46's two steps say so. Not checked: whether `run` itself requires the
  tag ruleset on a content repository. Basis: the other agent's read; the agent's judgement.
- **R1059. R1004 is carried out by splitting each Web workflow's deploy job:** a production job
  (push to `main` and dispatch, in the environment `web-production`) and a pull-request job
  that builds with no token and skips the upload; the two close jobs are removed for the
  build. Basis: the other agent's read.
- **R1060. R1005 is carried out with one new repository variable, for the production deploy's
  client id,** the existing tenant and subscription variables reused once the owner has
  confirmed they hold the secrets' values, and the production workflow's three lines reading
  variables; the three secrets are deleted after a deploy has worked from them. Basis: the
  other agent's read.
- **R1061. The other agent prepares R1059 and R1060 as one pull request into `main`, which the
  owner reviews and merges,** and on the owner's word creates `web-production` limited to `main`
  and sets `production` to `main` and `v*`; each `registry` is limited to `main` (R1011). The
  planning agent opens no `.github/` folder and makes none of it. Basis: the owner's standing
  rule.

### The `security-guidance` plugin, ruled 2027-01-02 (R1062)

Asked by the other agent after `accept config m40` refused a template: the official
marketplace's catalogue copy holds the plugin `security-guidance`, whose `tests/` folder holds
made-up keys, and factoryctl refuses a template holding anything shaped like a secret. It
removed that folder from the catalogue copy only; the two plugins installed are unchanged.
Read by the agent in the plugin's README and `hooks.json` (versions 2.0.25 and 2.0.27, in the
planning machine's plugin cache): pattern warnings on each edit with no model; a model review
of the diff at every turn's end, on the newest Opus by default; an agent-driven review on every
commit and push, through another Claude Code process that wakes the session; a search of each
commit for live keys; and a `pip` install of the Agent SDK at a session's start.

- **R1062. M40's sessions do not get `security-guidance`.** A session's home is fresh each
  time, so the install would be tried again at every start; the reviews would use the
  session's sign-in on a model the build's config does not choose; a second process and a
  background wake-up do not fit a driver that checks for stray processes and waits for one
  receipt; and the installed copy holds the same `tests/`. The cover stays CodeQL on every pull
  request, the required checks, factoryctl's guard and the owner's review of `m40-build`. The
  pattern warnings and the key search alone could be added between areas, once the factoryctl
  agent has said whether a session's settings may carry the plugin's environment variables and
  how the `tests/` refusal is passed. A later refresh of the marketplace brings the catalogue's
  folder back, and `accept config` would refuse again. Basis: read; how it would behave in a
  session is the agent's judgement, not tried.

### Pinning every plan before the first run, ruled 2027-01-02 (R1063 to R1066)

The owner asked to approve all 47 plans at once. Read by the agent: the 47 plan files on `main`
are the ones on `m40-planning`, byte for byte; each fits factoryctl's limit of 131,072 bytes as
JSON (the largest is plan 38 at 117,972, then plan 34 at 110,295); each has its runbook row and
its id; no plan has an owner action still open before approval; and factoryctl 0.5.0's
`03-build-model.md`, `04-commands.md` and `05-configuration.md`: areas are built in the order
of `[areas] ids`, `add area` only appends, `add` is refused while the driver runs, the runbook
and every approved plan are protected on the base branch, and an area starts only when the
owner created its issue.

- **R1063. Every plan but plan 46 is approved before the first run,** with `add area` and
  `add plan` in the order of the runbook's table. It changes R1055's "a few areas ahead". What
  is given up: a correction to a pinned plan now costs a stop, the plan's change merged into
  `main` and brought into `m40-build`, and `add plan` again (R994 stands: only on the owner's
  word). Basis: read; that corrections will be few after five reads is the agent's judgement.
- **R1064. Area `20c` and plan 46 are added once area `20d` is merged,** after area `20e`
  where the sentences sitting made one (R1048). `add area` only appends and the driver builds
  in that order, so a `20c` listed now would be started straight after `20d`, with or without
  `20e`, and it is built last (R945). Every step of its release is the owner's, so the owner is
  at the server then. Basis: read (the runbook, plan 45's Owner action 2); the agent's
  judgement.
- **R1065. The agent creates the 44 area issues for areas `03` to `20d`,** `20c` included,
  under the owner's account, which this session posts as: the title each plan and the runbook
  give, the label `m40-area`, Milestone 40, the body of #1648, each a sub-issue of #1647.
  Basis: read (`issues_by = "owner"`; #1648).
- **R1066. The build runbook gains a section for the owner,** changed by the agent on the
  owner's word before the plans are pinned, since a change to it after the run starts stops
  the run: a release during the build takes the tag ruleset off and on again; a dev deploy
  waits for the owner's review (the `dev` environment, limited to `main` and `m40-build`, with
  the owner as required reviewer, set by the other agent on 2027-01-02); area `20c` is added
  last (R1064). Basis: the other agent's report and the agent's read of the environment.

### The first sentences sitting, round one, ruled 2027-01-02 (R1067 to R1075)

The owner asked to settle the sentences ahead of the build. The sitting the build acts on can
be held only after area 18c, since `plan-45`'s Task 2 takes the rulings from the two columns of
`sentence-review.md`, which area 18c builds. Rulings made now are kept here and in
`clinician-sentences.md`, and copied into those columns then; a row the build words otherwise
comes back to the owner in a second, short pass. Before the round, ten independent readers
read plans 01 to 47 and R165 to R1066 against `clinician-sentences.md`; the agent searched
each of the 49 wordings they quoted in its plan and found every one; what they found is that
file's section "Checked against the plans and the rulings". Round one took the points that
each decide many rows.

- **R1067. A sentence that named "7 days" names the account's own number,** as a placeholder:
  "The text was deleted \<n\> days after the job finished. Its hash is kept." It settles
  R723's four sentences (A12-002, the reason field's second line, the blocked document in a
  failed job, the release after the days). Not checked: that each place showing one can read
  the setting; the builder reports where one cannot. Basis: read (R723).
- **R1068. A file's refusal, and a sentence to a sender, names an input by its id,** never by
  its title. The drafts that say "\<input title\>" for a file or to a sender are changed to
  match. Basis: read (R411; plans 04, 08, 11); the agent's judgement that the id is the word a
  sender can act on.
- **R1069. Where 31 already refuses a file, 32 says 31's sentence:** a locked PDF, a damaged
  PDF, too many pages, an empty file, a busy or slow reader, a recording where transcription
  is off. The agent's drafts for those cases are withdrawn. Basis: read (plans 05, 06, 10).
- **R1070. "Publish a new version of the workflow to run it on this engine." stays** on
  S07-003, S07-004 and S07-005, and the seven start refusals of plans 24 to 30 for a package
  published before a switch (R877, R963) are one sentence with that ending. Basis: rule 6;
  `plan-41` asks for them as one group.
- **R1071. The model-version refusal names the model and ends with what a clinician can do:**
  "This workflow (\<package\>@\<version\>) was published for another version of \<model
  title\> than this engine runs. Run it again; if it is refused again, tell the operator." The
  edition refusal ends the same way, in place of R224's "Publish a new version…". Basis: read
  (R1045; R941, R942: the same sentence is a failed job's after an update); the ending is the
  agent's judgement.
- **R1072. The refusal below specVersion 32 is a third wording:** "This workflow is in an
  older format that no longer runs. Ask the operator to migrate it." It replaces both
  candidates of R839: the first names the package (R973), the second says "specVersion" to a
  clinician. It is applied only by a sitting's columns written after `plan-47` has merged
  (`plan-45`), or built directly where `sentence-review.md` already holds it (`plan-47`).
  Basis: read; the wording is the agent's judgement.
- **R1073. The sentences no screen shows in Milestone 40 are not ruled now:** the rerun
  verdict and its reasons, History's "not needed" line, and "the default was used". They go
  to Milestone 41's own review. Basis: read (R796, R25; plans 25, 32).
- **R1074. The release box and the log take `plan-35`'s drafts:** "Releasing sends it to: … The
  log below shows what was sent.", with no "now"; the log's lines with a capital and a full
  stop, and "the check could not run". The box keeps the drafts' first sentence for the kind
  of block ("This document was blocked because a check failed." and "This document was blocked
  because its check could not run, so nothing has checked it.") before that line and "A
  release can't be undone." after it. Basis: read (`plan-35` D3, D10; R706, R722).
- **R1075. The engine's sentence for an empty value is "A value this step needed came out
  empty. Check the inputs and run the workflow again."** It adds the instruction to R595's
  draft and replaces the draft that named the step. Basis: read (R595; rule 4); that the
  inputs are the usual cause is the agent's judgement.

### The first sentences sitting, round two: 31's 63 sentences, ruled 2027-01-02 (R1076 to R1082)

- **R1076. The 49 rows proposed unchanged are clear,** each keeping 31's words at 32 but for
  R1067's number of days in A12-002, and but for S04-005 (R1079). Basis: the ten readers found
  no plan or ruling that rewords one.
- **R1077. S06-032, A12-006 and S06-037 are clear as drafted:** "title" for "label" in the
  placeholder, the words unchanged. Basis: read (R173, R329; `plan-02`).
- **R1078. S09-015 is "The job reached \<limit\> calls, the most this engine runs for one
  job."** It replaces the draft's "calls to models and services". Basis: read (`plan-15` D4;
  R409).
- **R1079. S04-005 is "stopped after \<n\> passes, the most allowed; its condition still
  held".** Basis: R194 for what happens; the wording is the agent's judgement (rule 3).
- **R1080. Five rewordings stand as proposed:** S07-017 "The workflow
  \<package\>@\<version\> doesn't match what was published for it, so it can't be run. Tell
  the operator."; S04-002 and S08-002 "not run: the loop stops after \<n\> items"; S04-077
  "0 items: \<reference\> has no value"; S06-006 "released: check '\<id\>' didn't apply to
  this job". Each changes 32's copy only, when the rulings are applied. Basis: rules 4 and 7;
  the wordings are the agent's judgement.
- **R1081. The five migration notices have no 32 wording** (S10-005, A11-015, A11-018,
  A11-019, A11-020): they are 31's only. Whether they are taken out of 32's sentence list is
  the builder's to report in area 18c. Basis: read (`plan-01` D1).
- **R1082. `plan-42`'s notes and Verify lines stand as drafted,** "specVersion" included: the
  three notes in their forms for 31 and 32 and for 32 alone, "This page cannot check a record
  of specVersion \<n\>.", "This page cannot check a record that does not say its
  specVersion.", and the heading "Verify: not checked". Basis: read (R800, R801, R911); that
  the word is kept there and not in R1072's refusal is the agent's judgement.

### The first sentences sitting, round three: sentences new at 32, ruled 2027-01-02 (R1083 to R1091)

- **R1083. Eight rows that a plan holds letter for letter are clear:** "Why are you releasing
  it?"; "Write a reason before you release the document."; "This document has already been
  released."; "This document is blocked, so it can't be copied. Release it first."; "The text
  was copied, but the copy couldn't be recorded. This page will keep trying."; "To check a
  file you received, compare its SHA-256 with the one shown here."; "\<Deliverable title\>
  came out empty, so it was not sent."; "\<Deliverable title\> came out empty, so the job
  stopped. Check the inputs and run the workflow again." Basis: searched in plans 33 to 37.
- **R1084. The six failure sentences of a `detect` or `retrieve` step are clear as drafted,**
  each naming the detector or the service by its entry's `title`; "text too long" is said of
  a detector only. Basis: read (plans 15, 16).
- **R1085. A redirect: "\<Detector or service title\> answered this step's request with a
  redirect, which this engine does not follow. Tell the operator."** Basis: read (R513); the
  wording is the agent's judgement.
- **R1086. The draft for a reply that does not fit is withdrawn.** No plan builds a clinician
  sentence for it; what a clinician sees on such a failed step is ruled after area 18c, from
  what is built. Basis: read (plans 15, 16, 19).
- **R1087. The answers to an email:** "\<n\> of your \<total\> attachments don't match
  anything this workflow takes (\<kinds\>), so nothing was run. Name each file after what it
  is for (\<input ids\>) and send the message again."; "\<n\> of your attachments are for
  \<input id\>, which takes one file, so nothing was run. Send one of them and send the
  message again."; "This workflow needs \<input id\>, and the message didn't include it. Add
  it and send the message again."; and for R1015's case "Your message has too many
  attachments, so nothing was run. Send fewer and send the message again." Basis: read (R96,
  R411, R1015; `plan-08`); the fourth wording is the agent's judgement.
- **R1088. `plan-37`'s two lines for a delivery email are clear:** "\<title\> was not sent: it
  is blocked. Open it in History." and "\<title\> was not sent: it is held. Open it in
  History." Basis: read (R190, R738).
- **R1089. The release and copy doors' answers are clear as plans 33 to 35 draft them,** with
  two changes: "The job has no row with that key." becomes "This document couldn't be found in
  the job."; and the release after the days keeps its number, "This document can no longer be
  released: its text was deleted \<n\> days after the job finished." (R1067). Clear as
  drafted: "The record isn't sealed yet." (with "This page will keep trying." at the copy
  door); "This document has no text to copy."; "This job's log is full, so the copy wasn't
  recorded."; "The copy couldn't be recorded just now. This page will keep trying."; "This copy
  wasn't recorded: it wasn't all from one note."; "The service is being updated. Try again in
  a few minutes."; "The reason is too long. Use at most 2,000 characters."; "This document is
  not blocked."; "This document can't be released: its workflow can't be read. Tell the
  operator."; "The release couldn't be made just now. Try again."; "Your account can't release
  documents yet."; "This document can't be released because the job failed." Basis: searched
  in the plans; rule 7.
- **R1090. The log's other lines are clear as plans 35 and 37 draft them:** "Could not be sent
  to \<destination\>: the release did not start after three tries. Copy the note instead.";
  "Could not be sent to \<destination\> on \<date\>: its text had been deleted."; "The log
  does not show whether this was sent to \<destination\>."; "The job failed. A message saying
  so was sent to \<destination\> on \<date and time\>." Basis: read (R964, R1044, R749).
- **R1091. Clear as drafted:** the picker's "This run's log could not be read, so a deliverable
  released by hand is not listed." and "This run could not be read."; History's "detected by a
  model"; "A quote in the reply was not found in the text it names."; and the locale refusal
  "Set your language and region in your account settings before running this workflow.",
  which keeps "account settings" to match S06-008. **Changed:** the locale card's note is "Used
  by workflows that leave their language open. It sets how dates are written." Basis:
  searched in plans 09, 16, 17, 42; rule 7.

### The first sentences sitting, round four: the file rows and the open points, ruled 2027-01-02 (R1092 to R1099)

- **R1092. Five file drafts stand, with the input's id:** "The file for \<input id\> couldn't
  be read. Check that it opens, then send it again."; "\<input id\> takes text, and this file
  is a transcript. Send it under \<transcript input id\> instead."; "The file for \<input
  id\> is larger than \<limit\>. Send a smaller file."; "\<input id\> was given \<n\>
  files; the most is \<limit\>."; and the image limit as a count, "The image for \<input
  id\> has \<n\> pixels; the most is \<limit\>." The builder drafts each case in its own
  words; these replace them when the rulings are applied. Basis: read (R183, R463; plans 04,
  06, 10, 12).
- **R1093. The three drafts for a kind of file are withdrawn** (an old Word file or one with
  macros, a DICOM file, an archive). `plan-04` builds one sentence, "a file of the wrong
  kind", and it is ruled after area 18c. Basis: read (`plan-04` D12, D16).
- **R1094. The spreadsheet answers:** "The file for \<input id\> has no '\<column title\>'
  column. Add it and send the file again."; "The file for \<input id\> has a column this
  workflow doesn't use (column \<letter or number\>). Remove it and send the file again.";
  "The file for \<input id\> has more than one sheet, counting hidden ones. Keep one sheet
  and send it again."; "The file for \<input id\> has a value in row \<n\>, column
  '\<column title\>', that doesn't fit. Correct it and send the file again."; and
  `plan-11`'s "This input takes one spreadsheet. Send one CSV or XLSX file." An unknown
  column's header is never quoted. Basis: read (`plan-11` D2, D14; R453, R1028).
- **R1095. A release where nothing can be sent is clear as drafted:** "If you release it,
  nothing is sent, and you can copy it. A release can't be undone." Basis: `plan-35` says the
  same in meaning and gives no wording.
- **R1096. A check is named by its id in Milestone 40,** as at 31, in History's banner and on
  a document's row. Its title is taken up with Milestone 41's History. It closes Not sure 7.
  Basis: no plan of 40 draws a check's title; R25.
- **R1097. "isn't set up for this account" keeps 31's words** for `emr` and `zip`. It closes
  Not sure 11. Basis: read (plans 34, 35); rule 6.
- **R1098. "stopped early at \<position name\>" uses the name History shows for that item's
  row,** whatever the loop gives it. It closes Not sure 4. Basis: `plan-02`'s tests; the
  agent's judgement.
- **R1099. The other Not sure points are closed:** 1 is moot (every clinician row of the
  built list is ruled, whatever the count); 3 by R1081; 6 as three sentences (R1075, R1083),
  with "held: empty" beside an author's sentence left to Milestone 41; 8, the three limit
  sentences keep no instruction, as at 31; 9 by R1070 and R1071; 10 waits for area 18c, since
  each start check's sentence is the builder's; 15 needs no ruling. Basis: read.

**What the first sitting leaves for the second pass, after area 18c:** the cases whose words
are the builder's (`clinician-sentences.md`, "Checked against the plans and the rulings",
section 4); the one "wrong kind of file" sentence; what a clinician sees after a reply that
does not fit; what Create says for a file input it cannot fill, where today's sentence ends
"Tell the operator." for something that is by design; and any row the build words otherwise
than ruled. The rulings R1067 to R1099 are copied into `sentence-review.md`'s two columns once
that document exists, and R1072's refusal is applied only by a sitting's columns written after
`plan-47` has merged (`plan-45`).

**R1067 checked against the code, 2027-01-02, after the sitting, on the owner's word.** Read:
the setting is `retention.outputDays`, 1 to 30, and the deployment's `TextRetention__Days`
governs where an account has not chosen (`Auth/RetentionSettings.cs`,
`Jobs/TextRetentionSweep.cs`). The Api reads both. The Web reads the account's value through
the settings route, as Profile does, and for "not chosen" holds a constant of its own, 7
(`RetentionPreference.DefaultDays`), which is right only while the deployment's setting is 7
or unset. So every place can show a number. **Two of the four sentences speak of the past**
("The text was deleted \<n\> days after the job finished.", and the release after the
days): the account may have changed its setting since the text was deleted, and the sweep
deletes some time after the day is reached, so the setting read now is not a fact about that
deletion. The other two speak of what will happen (the reason field's line; "You can read it
here for \<n\> days after the job.") and the setting read now is the right number, until the
account changes it. Not ruled: whether the two past sentences drop the number, as `plan-34`'s
own draft does.

### After the first sitting, ruled 2027-01-02 (R1100, R1101)

- **R1100. The two sentences about a past deletion name no number of days.** A12-002 at 32 is
  "The text was deleted after the job finished. Its hash is kept.", and the release after the
  days is `plan-34`'s "This document can no longer be released: its text was deleted." The
  two sentences about what will happen keep "\<n\> days": "Your reason is kept until \<n\>
  days after the job finished. After that only its hash is kept." and "This document can't be
  released or copied because the job failed. You can read it here for \<n\> days after the
  job." It amends R1067 and R1089's second change. Basis: the note after R1099 (read in the
  code): the setting read today is not a fact about a deletion already made.
- **R1101. The ruled wordings are written into the plans as their drafts, before the build,**
  so that the builder builds them from the start: plans 04, 05, 06, 08, 09, 10, 11, 12, 13,
  15, 16, 20, 33, 34, 35 and 47 (sixteen; the agent said "about eleven" when asking). Each
  change is of wording only, with whatever in the plan rested on the old wording, and a row
  in the plan's Revisions. A plan already pinned is pinned again with `add plan`. Not
  changed: plans 24 to 30, since R1070 rules one sentence for their seven refusals and gives
  it no full wording; and no sentence of 31's own (R1076 to R1080), which `plan-01` copies
  unchanged and area 20b or 20e rewrites. With this the refusal below 32 (R1072) is built by
  `plan-47` itself and no longer waits for a sitting after area 20d. Basis: the plans say the
  builder builds each plan's own draft (read, plans 41, 45, 47); the agent's judgement.

### The ruled wordings written into the plans, and what the check of them found, ruled 2027-01-02 (R1102 to R1106)

Four revisers wrote the ruled wordings into fifteen plans (R1101; plan 12 was not changed),
and an independent reader checked every change against the rulings: no ruled sentence was
miswritten, and no change altered a refusal, a status, a signature or a task's order. The
agent wrote the placeholders plain (`<n>`), as the plans do, where the revisers had escaped
them; moved the new failure-sentence tests of plans 15 and 16 from Task 4, which writes no
failure sentence, to Task 6; and corrected one stale line in plan 34 and two statements in
plan 35's own account of its change. Accepted with no ruling: plan 15's edition refusal has
the ruled words where the setting differs and the builder's where it is absent, as plan 13
splits its model refusal; and "couldn't be read" is also a damaged Word file's sentence
(plan 05), which R1092 did not name.

- **R1102. Plan 04's count refusal names the input's id,** and the plan's constraint that a
  sentence holds a file's size, media type and hash at most says so: the id is the package's
  word and no part of a file. Basis: the checker's read; `TakeAll`'s signature.
- **R1103. The file-size and the image-pixels sentences stay the builder's own words,** and
  are taken out of R1092: the component that writes them (`FileIntake.Take`, and
  `ImageIntake.Clean` behind it) is given no input's id, and for an image no count of pixels.
  Handing it either is a change of design, not of wording. Both come to the second pass.
  Basis: two revisers and the checker.
- **R1104. At Resume the gate passes 30 for a parked job on the 5 to 30 orchestrator and 31
  for one on 31's;** the number is used only for the comparison with 32, since R1072's
  sentence names no version. Basis: the checker's read of plan 47; the two numbers are the
  agent's judgement.
- **R1105. A `retrieve` or `detect` node that fails on its first failure says a short form:**
  "\<Detector or service title\> is busy. Run the workflow again later." for `capacity`, and
  "\<Detector or service title\> \<timed out \| returned an error \| couldn't be reached\>.
  Run the workflow again later." for the three retried kinds. Basis: read (plans 15, 16:
  `onFailure` `fail` waits for nothing and tries nothing again); the wordings are the agent's
  judgement.
- **R1106. The unmatched-attachment answer puts the kinds after "attachments":** "\<n\> of
  your \<total\> attachments (\<kinds\>) don't match anything this workflow takes, so nothing
  was run. Name each file after what it is for (\<input ids\>) and send the message again."
  It amends R1087's first wording. Basis: the reviser's read of plan 08; R96.

**To pin again, where already pinned** (`add plan`, each with its area id): plans 04 (03), 05
(04), 06 (04b), 08 (05b), 09 (06), 10 (06b), 11 (06c), 13 (07), 15 (08), 16 (08b), 20 (11), 33
(16), 34 (16b), 35 (16c) and 47 (20d).

