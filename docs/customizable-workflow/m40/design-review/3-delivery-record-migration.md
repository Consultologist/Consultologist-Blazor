# Review 3: checks, deliverables, delivery, the record, the migration and the switch

Seat: the engineer who must build parts 07, 08 and 09.

**Read in full:** `design-32/index.md`, `CONVENTIONS.md`, `07-checks-deliverables-delivery.md`,
`08-record-and-patient-data.md`, `09-migration-and-switch.md`; of `01-files-and-members.md`,
§§ 4 to 8, 7.3 to 7.5, 9 to 13, 14.3, 15, 16, 18 and 19; `design-rulings.md` (R1 to R97);
`migration-round.md`; `review-delivery.md`.

**Searched or read in part:** parts 04, 05 (§§ 2.5 and 8 read), 06 and 10 of the design;
`gates.md` (rulings 14 to 16), `names.md` (G4, H22), `macros-round.md` (M10, M17, M18),
`open-decisions-proposals.md` (E64), `plan-01-scaffold.md` (D1), `audit.md` (snapshot);
31 parts 06 § 8, 08 §§ 3.1 and 11, 09 § 3.8, 10 §§ 1.6, 1.7 and 4; the 31 code
`src/Consultologist.Api/V31/DeliveryChannels.cs` and
`src/Consultologist.PackageFormat/V31/Run/Delivery.cs`; the fixture headers under
`tests/Fixtures/ByteEquivalence/` (counted with a read-only script).

**Not opened:** parts 02 and 03 of the design; `producers.md`, `input-kinds.md`,
`package-questions.md`, `patient-data.md`, `quick-rulings.md`, `triage.md`, `SESSION-LOG.md`,
`clinician-sentences.md`; 31 parts 01 to 05 and 07 (beyond the lines a search showed).

## Counts

| Class | High | Medium | Low | All |
|---|---|---|---|---|
| Wrong against its source | 1 | 0 | 0 | 1 |
| Cannot work | 1 | 1 | 0 | 2 |
| Gap a builder must guess | 0 | 3 | 2 | 5 |
| Contradiction | 0 | 1 | 3 | 4 |
| Example that breaks its own rules | 0 | 0 | 3 | 3 |
| Stale | 0 | 0 | 1 | 1 |
| **All** | **2** | **5** | **9** | **16** |

## Part 09's steps checked against each other: the short result

- **Every step has a slice or is listed as unplaced.** § 9.3 accounts for steps 1 to 62 with
  no step missing. Eight are listed as having no plan (5a, 29a, 29b, 37a, 40, 47a, 60, 60a).
- **Members written by two steps in two plans:** `prompt.markers.ordered` (15 and 45, F4),
  `entry.required` (21 and 31), `expect.reproducible` (13, 40 and 46), `dependsOn` (14 and 46),
  `extract` on a text input with `channel: image` (33a and 33c; part 10 Y5 has this one).
- **A step that undoes another:** 33a and 34 on one input (F7); 33c and 33d by order (F7).
- **A step whose stated effect is false:** 47a (F1), 29a (F2).
- **A step that cannot be a rewriter step:** 60 (F5).
- **Order:** § 5 leaves out three steps that change which nodes or ids exist (F11).

## Findings

### F1. Step 47a adds PDFs to a folder that was link-only at 31; the ruling's ground is not what the 31 code does
- **Class:** wrong against its source
- **Severity:** high
- **Where:** part 07 § 3.2 (lines 563 to 568), § 12; part 09 § 4.5, step 47a and "Why step
  47a" (lines 395, 427 to 432), § 13; part 01 § 11.2 (example);
  `src/Consultologist.Api/V31/DeliveryChannels.cs` lines 162 to 180;
  `src/Consultologist.PackageFormat/V31/Run/Delivery.cs` (`DeliveryPlan.Sends`).
- **Quotes:**
  - Part 07 § 3.2: "This changes 31, where the code attached password-protected PDFs whenever
    the account had a document password".
  - Part 09: "At 31 the code attached protected PDFs whenever the account had a document
    password. Adding `pdf` keeps 31's behaviour".
  - The 31 code, `EmailDeliveryChannel`: "`email`: today's link-only message
    (`EmailIntakeReply.Compose` for a completed job, nothing attached)". Its `ComposeAsync`
    returns `new Message(subject, body, null)` and never reads the password. Only
    `PdfDeliveryChannel` reads `DeliveryPassword` and attaches.
  - `Delivery.cs`: "one send: one kind, for one deliverable".
- **Why it is a fault:** At 31 a folder with `"delivery": ["email"]` already gets the link-only
  message and no PDF, with or without a document password. Step 47a rewrites it to
  `["email", "pdf"]`. At 32 that folder then sends a second message with each document attached
  as a PDF. The step that claims to keep 31 changes what leaves the engine, and it attaches
  patient documents where the author chose a link. No fixture has the case (all 25 lists are
  `["pdf"]`), so no run on dev would show it.
- **Also a gap:** no part says what `["email", "pdf"]` sends. Part 07 § 3.2 calls `pdf` "the
  same email"; § 5.1 says "Delivery runs once for each destination". The 31 code sends one
  message for each kind, so two messages. Part 01 § 11.2's example folder is
  `"kinds": ["email", "pdf"]`.
- **What would settle it:** a ruling by the owner. The code supports dropping step 47a and the
  "This changes 31" sentences: R45's rule is already 31's behaviour for a 31 package. The owner
  should also say whether `["email", "pdf"]` is one message or two.
- **Confidence:** sure of the 31 code for 31 jobs. Not checked: the 5 to 30 reply path
  (`SendEmailIntakeReplyActivity`), which may be what `review-delivery.md` read.

### F2. Step 29a's heading node becomes the loop's `returns`, so every other reader of the loop gets the heading too
- **Class:** cannot work
- **Severity:** high
- **Where:** part 09 § 4.3, step 29a (line 245), "Why step 29a", § 6.2 (lines 762 to 780);
  part 05 § 2.5 (the `.items` table and the `.value` row); `design-rulings.md`, R1.
- **Quotes:**
  - Part 09: "a node that writes the heading is added inside the loop, for example a `rendered`
    node that becomes the loop's `returns`. Its body is `## {{ item.value.<field> }}`, a blank
    line, then the item's text"; "The added node writes the same heading, so no document
    changes".
  - Part 05 § 2.5: "`value` | … | the value of `returns`"; "`content` | … | the text of
    `returns`"; "`.value` | the values of the items that completed".
- **Why it is a fault:** Once `returns` names the heading node, the loop's `.value`, each
  `.items` element's `value` and `content`, and `item.value` in any loop over those `.items`
  hold "## heading, blank line, text" in place of the text. The step is triggered only by a
  read of `.content`, but it changes every other read of the same loop. Concrete case: a
  deliverable reads `{{ node.sections.content }}` and a second one writes its own headings in
  `{{ for s in node.sections.value }}`; after the step the second has each heading twice. A
  check over `item.value` or a prompt that places `.value` changes the same way.
- **What would settle it:** a ruling or a correction. Either the step is refused or made a hand
  edit when the loop is also read through `.value` or `.items`, or the heading goes somewhere
  that only `.content` sees. Part 10 E86 lists the node's id, kind and plan as open, not this.
- **Confidence:** fairly sure. Not checked: how many of the 39 fixture loops whose `.content`
  is read are also read through `.value` or `.items`.

### F3. Step 51 moves a classifier whatever the macro's `if` does with its answer, and drops the node's own `if`
- **Class:** gap
- **Severity:** medium
- **Where:** part 09 § 4.7, step 51 (line 469); part 01 § 12.1 (lines 1282 to 1284, 1301,
  1310 to 1312); `gates.md`, ruling 14.
- **Quotes:**
  - Part 09: "A hand-wired classifier whose only reader is one macro's `if` … is moved into
    that macro's `classifier` struct … The read of its answer is removed from the macro's `if`;
    whatever else the `if` tests stays".
  - Part 01: "It is asked when the macro's own `if` holds"; "An answer of `null` leaves the
    macro unoffered"; "The struct has no `if`. The macro's own `if` gates its classifier".
  - Part 09, step 57a: "writes `=== false`".
- **Why it is a fault:** A generated classifier offers its macro on a yes. The step does not
  ask how the 31 `if` read the answer. Case 1: the `if` is `answer === false` (step 57a itself
  writes that form). The read is removed and the macro is now offered on yes: inverted. Case 2:
  the read sits inside an `or` with another test. Removing it turns "either" into "both".
  Case 3: the classifier node has its own `if`. The struct has no `if`, and no step says where
  the node's `if` goes, so the classifier is asked in runs where it was skipped.
- **What would settle it:** a correction to step 51: move only when the read is `=== true`
  (after step 57) at the top of the `if` or as a term of an `and`, and the node's own `if` is
  `null` or is joined into the macro's `if`; otherwise leave the node (step 53) with a notice.
- **Confidence:** fairly sure. Checked: all 11 reads of a `judgement` answer in the fixtures
  are `=== true`, so no fixture has case 1. Not checked: cases 2 and 3 in the fixtures.

### F4. `prompt.markers.ordered` is written by step 15 in the renames plan and by step 45 in slice 5
- **Class:** contradiction
- **Severity:** medium
- **Where:** part 09 § 4.2, step 15 (line 223); § 4.5, step 45 (line 392); § 9.3;
  `names.md`, G4 (line 154); `macros-round.md`, M10, M17, M18.
- **Quotes:**
  - Step 15, built in the renames plan: "`parts`, `ordered` on an agent node | `prompt.parts`,
    `prompt.markers.ordered`".
  - Step 45, built in "slice 5, the placements plan": "Every agent node gets `"markers":
    { "ordered": <the node's value today>, "sentence": true }` in `prompt`".
  - `names.md`, G4: "`prompt: { format, parts, ordered }`". `macros-round.md`, M18: "It is
    built in Milestone 40, in slice 5's placements plan".
- **Why it is a fault:** Two plans, second and eighth in the order, each claim to write
  `markers.ordered` from the 31 value. If the renames plan writes it, `markers` exists from
  plan 2 with one member, although M18 builds `markers` in slice 5. If the renames plan writes
  G4's `prompt.ordered`, slice 5 renames it a second time, which A16 was ruled to avoid ("every
  later slice is then written once with the final names"). The builder of the renames plan
  cannot tell which.
- **What would settle it:** a correction naming one owner of the move. The same is needed, less
  urgently, for `entry.required` (steps 21 and 31) and `prompt` (steps 15 and 44): say what the
  partly filled struct looks like after the renames plan.
- **Confidence:** sure of the two rows. Not checked: whether a later line of `names.md` moves
  G4's `ordered`.

### F5. Step 60 is listed as a mechanical rewriter step, but nothing at 32 can make the snapshot
- **Class:** cannot work
- **Severity:** medium
- **Where:** part 09 § 4.10, step 60 (line 597); § 1.1; § 8; § 13 ("Callers"); § 14.1 item 16;
  31 part 10 § 4; `plan-01-scaffold.md`, D1.
- **Quotes:**
  - Step 60: "The one stored test of each package, `tests/migration_snapshot.json`, is made
    again at 32 | Mechanical (regenerated)".
  - 31 part 10 § 4: "`outputs` stubbed per agent node, item and pass from the harness (§ 3.1)
    … and `expect` holding the resulting prompts and deliverables **by hash**".
  - Part 09 § 8: "What the copy leaves out: the 30-to-31 migration, its comparison harness".
    § 13: "Callers | … | the script only". § 7: "no comparison harness".
- **Why it is a fault:** The snapshot is the output of a stubbed run: stub values made from
  the formats, then the hashes of the prompts and deliverables. That needs the package to
  publish and run. `Migrate(files)` returns files and cannot run a package, and a package with
  an open hand edit does not publish (step 47b leaves `"question": []`), so the hashes cannot
  exist when the rewriter returns. The tool that made stubs at 31 is not copied to 32.
- **Also:** a test an author wrote, in a package migrated on request (§ 2), has only step 60a
  and step 28. Nothing moves its `outputs` keys when step 51 removes a node or step 54 moves
  one, or numbers the markers in its stubs. A13 said the rewriter does this; A20 read A13 as
  the snapshot only.
- **What would settle it:** a correction: say which tool makes the snapshot, that it runs
  after the hand edits, and where the stub maker lives at 32. § 14.1 item 16 and part 10 E90
  ask only which plan and how often.
- **Confidence:** fairly sure. Not checked: whether `V32` keeps any stub-making code outside
  the five harness files D1 names.

### F6. A copy made while the job is `delivering` has no place: the log starts at the seal
- **Class:** gap
- **Severity:** medium
- **Where:** part 07 §§ 5.1 (lines 682 to 691), 7 and 8 (lines 900 to 904); part 08 §§ 9.1 and
  9.3; 31 part 09 § 3.8.
- **Quotes:**
  - Part 07 § 5.1: "The job enters `delivering`, with the document viewable throughout";
    "The record is sealed when delivery ends".
  - Part 07 § 8: "Events after the seal go into a log beside the sealed record"; "the first
    holds the record's hash".
  - 31 part 09 § 3.8: "Delivering has its own 15-minute window".
- **Why it is a fault:** A released note can be read, and so copied, for up to 15 minutes
  before the record is sealed. A `copy` entry in that time has no record hash to chain from,
  and the log is defined as holding what happens after the seal. The builder must choose:
  disable Copy until the seal, hold the entry and write it after the seal, or write it into
  the record. The same question holds for a job that fails with released deliverables left in
  History: no part says whether that record is sealed and so whether its copies can be logged.
- **What would settle it:** a ruling by the owner, or a line in slice 5's list.
- **Confidence:** fairly sure. Not checked: whether the Web shows Copy during `delivering`
  today, and when a failed job's record gets its `recordHash`.

### F7. Steps 33a and 34 write different `extract` values on one input, and steps 33c and 33d depend on an order that is not given
- **Class:** contradiction
- **Severity:** low
- **Where:** part 09 § 4.4, steps 33a, 33b, 33c, 33d, 34 (lines 283 to 287).
- **Quotes:**
  - 33a: "A text-format input gets `"extract": { "format": <its own format>, "ocr": true }`".
  - 34: "An input with `channel: transcript` becomes a `transcript` input, with `"extract":
    { "format": "transcript", "ocr": false }`".
  - 33b: "An input that is not text, and that step 34 does not change".
  - 33d: "when it is a text input and its channel is `null`. Where it … holds another channel,
    no channel is written". 33c: "its `channel` becomes `null`".
- **Why it is a fault:** A 31 text input with `channel: transcript` is a text-format input, so
  33a applies to it as written; 33b excludes step 34's inputs and 33a does not. For
  `consult_draft` with `channel: image`, 33d writes `email_body` if it runs after 33c and a
  notice if it runs before.
- **What would settle it:** a correction: 33a excepts the inputs of step 34, and 33d says
  whether it tests the 31 channel or the channel after 33c.
- **Confidence:** sure. No fixture has either case: every fixture input has `channel: null`.

### F8. Step 42 gives every `computed` node an `onEmpty`; a check is a `computed` leaf and may carry none
- **Class:** contradiction
- **Severity:** low
- **Where:** part 09 § 4.5, steps 38, 40 and 42 (lines 385 to 389); part 07 § 1.1 and § 1.2;
  part 01 § 10; `design-rulings.md`, R47.
- **Quotes:**
  - Step 42: "Every `computed` and `call` node gets `"onEmpty": { "action": "accept",
    "sentence": false }`".
  - Part 07 § 1.1: "A check is a `computed` leaf with an empty body". § 1.2: "A check carries
    no `alwaysRun` and no `onEmpty`".
  - Step 38 names the exception for `alwaysRun`: "A check and a check loop get no `alwaysRun`".
- **Why it is a fault:** Step 38 shows that "every node" includes checks unless excepted.
  Step 42 has no exception, so read the same way it writes a member R47 forbids. Step 40's
  "On a `computed` or `rendered` node: every leaf `true`" must include checks, since a check
  needs the per-leaf form. The two steps use "`computed` node" in two senses.
- **What would settle it:** a correction: step 42 excepts checks, and step 40 names them.
- **Confidence:** sure.

### F9. The format files the rewriter makes carry made-up titles in the examples; the rewriter "makes up no title"
- **Class:** example breaks rules
- **Severity:** low
- **Where:** part 09 § 1.3 (line 69); step 28 (line 243); steps 35a and 35b notes (lines 351 to
  365); § 6.2 (lines 757 to 759); part 07 § 1.6; part 01 § 10.
- **Quotes:**
  - § 1.3: "It makes up no title. Where none existed it writes `""`".
  - § 6.2: "`formats/sections.json` is new (step 35) … The file and each field in it carry
    `"title": ""` (step 28)".
  - Step 35b: `{ "$schema": "urn:consultologist:spec:32:dialect", "title": "Check results",
    "type": "array", "items": { "$ref": "check_result" } }`. Step 35a: `"title": "Note or
    class"`.
- **Why it is a fault:** Steps 35a and 35b show files the rewriter writes, with titles nobody
  wrote at 31. Step 35's own example has `""`. The builder of step 35b must choose between
  E64's JSON and the rule.
- **What would settle it:** a correction: either `""` in both examples, or one sentence
  saying `check_results` gets a fixed title as it gets a fixed name.
- **Confidence:** sure of the texts. E64 as accepted holds the title "Check results".

### F10. § 9.3 cites R86 for the clinician sentences; R86 is the pairing round
- **Class:** stale
- **Severity:** low
- **Where:** part 09 § 9.3 (lines 1046 to 1047) against § 1.1 (line 41) and
  `design-rulings.md`.
- **Quotes:**
  - § 9.3: "the owner rules them in one sitting (§ 1.1; `design-rulings.md`, R86 and R87)".
  - § 1.1: "(`design-rulings.md`, R85 and R87)".
  - R86: "The pairing round is held now". R85: "The 63 clinician sentences".
- **Why it is a fault:** A wrong ruling number.
- **What would settle it:** a correction to R85 and R87.
- **Confidence:** sure.
- **Same sentence:** "The sentence review runs once, in slice 6 after the renames" was written
  when the renames were in slice 6. They are plan 2 now (A16).

### F11. § 5's order names two steps that change which nodes exist; three more do, and the formatter is built after one of them
- **Class:** gap
- **Severity:** low
- **Where:** part 09 § 5 (lines 649 to 658); steps 5a, 29a, 34, 46; § 9.3.
- **Quotes:**
  - § 5: "First, the steps that change which nodes exist: unwrapping an `if` flow node (step
    54) and moving a hand-wired classifier into its macro (step 51) … Then the formatter's
    derived members (step 46)".
  - Step 34 (slice 1): "A `computed` node is added that flattens it". Step 29a: "a node that
    writes the heading is added inside the loop". Step 5a: "An id that becomes reserved at 32
    is renamed".
- **Why it is a fault:** Steps 29a and 34 add nodes and step 5a changes ids, so they also
  belong before step 46 and before step 56. Step 34 is built in slice 1 and the formatter in
  slice 2, so in slice 1 nothing is named to write the new node's `dependsOn` and
  `expect.reproducible`. Step 29a has the same question if it is built in the renames plan.
- **What would settle it:** a correction to § 5, and a line saying who writes the derived
  members of an added node before slice 2.
- **Confidence:** fairly sure.

### F12. From when the release reason's seven days count is said only in an example
- **Class:** gap
- **Severity:** low
- **Where:** part 07 § 6.1 (lines 756 to 757) and § 6.4 (lines 847 to 848); part 08 § 7.5
  (table head and line 570) and § 9.3 (lines 732 to 733); `design-rulings.md`, R35.
- **Quotes:**
  - Part 07 § 6.1: "Its text is dropped after seven days and its hash is kept". § 6.4, after a
    release on day two: "Five days after that, the reason's text and the note's text are
    dropped".
  - Part 08 § 9.3: "Seven days after the job the note's text is gone … After seven days the
    reason's text is gone". § 7.5: "Dropped seven days after completion".
  - R35: "A release does not change how long the text is kept: seven days from the job".
- **Why it is a fault:** R35 rules the note's text only. Part 07's example and part 08's table
  head put the reason on the job's clock; part 08's example gives it a sentence of its own with
  no start. On the job's clock a reason written on day seven is dropped within hours. The
  builder of the sweep needs the rule stated once.
- **What would settle it:** one sentence in part 08 § 9.3, or a ruling if the owner wants the
  reason kept seven days from the release.
- **Confidence:** fairly sure. Not opened: `patient-data.md`.

### F13. "Going back is setting a pin", but the switch moves every account's pin and nothing saves the old ones
- **Class:** gap
- **Severity:** medium
- **Where:** part 09 § 10.2 (lines 1099 to 1101); § 11.2 (lines 1150 to 1153); § 10.1;
  31 part 10 § 1.7.
- **Quotes:**
  - § 10.2: "There is no rollback script and no restore door"; "Going back is setting a pin,
    since 31 keeps running".
  - § 11.2: "the operator pin, the production pin and every account pinned to it move to the
    32 version in the same step"; "Not checked: whether any account is pinned to a public
    package today".
  - 31 part 10 § 1.7: the restore "reads the pins the bulk publish saved before its first
    publish".
- **Why it is a fault:** After step 4 of the switch, each account that followed a public
  package is pinned to its 32 version. To go back, someone must set each of those pins to the
  version it had. No step saves that version, no door sets another account's pin, and the bulk
  publish door (which also moves pins) records "the old version and the new" only for its own
  runs. With zero such accounts this is two pins; with many it is not doable by hand.
- **What would settle it:** the check § 11.2 lists as not made, then one line: the switch
  records each pin it moves, and who sets a pin back and how.
- **Confidence:** fairly sure. Not checked: how an account's pin is set today outside 31's
  `Operator/RestorePin`.

### F14. § 1.1 says publish refuses until every hand edit is made; four hand-edit steps leave a package that publishes
- **Class:** contradiction
- **Severity:** low
- **Where:** part 09 § 1.1 (lines 15 to 17), § 4 "Kind" (line 168); § 4.3 step 29b note (lines
  254 to 255); steps 53, 53a, 55.
- **Quotes:**
  - § 1.1: "Publish refuses the package until an agent has made each of those hand edits".
  - Step 29b note: "`""` is a valid `title`, so publish refuses only if 32 tracks open hand
    edits apart from the files, which is not ruled".
- **Why it is a fault:** The refusal works where the rewriter leaves something invalid (47b's
  empty question, a node with no gate). Step 29b's output is valid. § 14.1 item 2 asks where
  hand edits are stored, not whether publish reads them. Step 55 has the opposite problem: two
  nodes with one id cannot both be written, and the step does not say what the rewriter writes
  before the agent chooses.
- **What would settle it:** a ruling on whether publish at 32 reads open notices, and one line
  on step 55's output before the edit.
- **Confidence:** sure of the texts.

### F15. § 6.1's migrated node names `note_writer`, a name step 39 cannot write
- **Class:** example breaks rules
- **Severity:** low
- **Where:** part 09 § 6.1 (lines 688, 707 to 711); step 39 and its map (lines 386, 398 to
  406).
- **Quotes:**
  - § 6.1: "After every slice's steps the header is: … `"using": "note_writer"`"; "`note_writer`
    is a made-up name … not in the catalogue of R56"; "No hand edit was needed, so the script
    exits 0".
  - Step 39: "The name written is the 31 agent's name in snake_case (`judgement`,
    `classification`, `concept_extraction`, `custom_json`), and `text_writer`".
- **Why it is a fault:** The example is shown as the rewriter's output for a `markdown_block`
  agent node, which step 39 maps to `text_writer`. The package as shown would be refused at
  publish. § 6.4 uses the real name `judgement`. The text admits the name is made up, so this
  only misleads a reader who copies the block.
- **What would settle it:** a correction to `text_writer` (or `test_json`, pending R82).
- **Confidence:** sure.

### F16. Part 07 § 2.6's example says a `computed` node that reads only an input is not model-derived
- **Class:** example breaks rules
- **Severity:** low
- **Where:** part 07 § 2.6 (lines 462 to 464); part 01 § 6.5; part 09 step 33a note;
  `design-rulings.md`, R50 and R62.
- **Quotes:**
  - Part 07: "If `node.visit_date_text` is a `computed` node that reads only an input, its
    `dependsOn.model` is `false` and the package publishes".
  - Part 01 § 6.5: "An input that accepts OCR (`"ocr": true`) or is a transcript is
    model-derived".
  - Part 09: "Step 33a makes every migrated text input model-derived".
- **Why it is a fault:** The sentence holds for a date or a choice. It is false for a text
  input with `"ocr": true`, which is every text input of a migrated package. An author who
  reads the example would expect `"model": false` to pass and get a refusal.
- **What would settle it:** a correction: name the input's kind in the example.
- **Confidence:** sure.

## The five that matter most

1. **F1.** Step 47a rests on a wrong reading of the 31 code. It adds PDF attachments to
   folders that were link-only, and nobody has said what `["email", "pdf"]` sends.
2. **F2.** The heading node of step 29a changes every `.value` and `.items` read of the loop,
   not only `.content`. "No document changes" does not hold.
3. **F3.** Step 51 can invert a macro's condition or drop a classifier's own `if`.
4. **F5.** The snapshot of step 60 has no tool to make it at 32 and cannot be made before the
   hand edits.
5. **F6.** A copy in the 15 minutes before the seal has nowhere to be recorded.

F4 and F13 come next: both stop a plan's builder (the renames plan, the switch).

## The design as a whole

- **Part 09 is a list of about 80 steps with the order left out.** § 5 orders five of them. The
  steps were added by several writers (the lettered ones), and each was checked against its
  ruling, not against its neighbours. A table of "reads what, writes what" for each step would
  have shown F4, F7 and F8.
- **"Keeps 31" is asserted, not checked, wherever no fixture has the case.** F1, F2 and F3 are
  all in that group. The proof (§ 7) compares nothing with 31, so none would be found later.
- **The rulings are trusted for facts about the code.** R45's ground came from a one-line
  summary in a notes file. Parts 07 and 09 repeat it four times.
- **Parts 07 and 08 repeat each other** on release, copy, the log and the hashed stages
  (07 §§ 6 to 9 against 08 § 9). The repeats agree today; F12 is where they started to drift.
- **Each part's last section mixes open items with "Ruled" and "Answered" items.** In part 09
  § 14.1, 15 of 27 items are closed, one of them in part. A builder scanning for what is open reads the closed ones.
- **Part 08 is honest about names** and gives almost none, by H1. A builder of slice 5 gets
  rules without a single row shape; the plan will have to write the record's schema first.
