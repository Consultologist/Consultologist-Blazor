# Milestone 40 planning: session log

Where the planning stands at the end of each session, newest first. Read `README.md` first, then this
file, then re-read the milestone on GitHub: issues are added to it while M39 is built.

## Session 18 (2026-12-20)

**The macro round's points were narrowed, and nothing is ruled** (`macros-round.md`, committed
at `fadf341a`). The round is still to be held, in Milestone 40 or 43, not decided. No issue is
opened and nothing is posted.

- **Three points remain:** how to tell an ordered macro from one the model places; a way to
  set the sentence used in the prompt; a conditional `macro.x.content`.
- **The owner's later thought on the first:** the node decides order, not the macro file; the
  macro's text tells the model its condition was met and to place the marker; an ordered node
  appends a sentence saying to place the markers in order.
- **Two points withdrawn by the owner:** one sentence for ordered and another for placed
  macros (order is the node's job), and whether a rendered node reading `macro.x.content`
  makes `ordered` obsolete (not necessary).
- **Read in part 05 § 8 for it:** `ordered` is already a member of the agent node, and a macro
  file has none; `ordered: true` only checks the reply, and the engine tells the model nothing
  about order; the macro's prompt text is its `instruction`, which today "says only where".
- **Session 17's entry below says five points.** It is left as the record of that day.

**On 2026-12-21 the owner withdrew the option of several questions on one macro** (#1614's
comment of 2026-12-17; `gates.md`, ruling 16). A macro keeps one question, and one text under
several questions is written one way only: separate macros placing one shared snippet. Posted
on #1614 on the owner's word. Read on GitHub the same day: #1614 is in Milestone 43, where `gates.md`
says Milestone 42.

**The same day the owner asked whether a macro's `question` may place a snippet.** It may, by
round 8 and the gates round's ruling 13. Found unsettled and saved in `macros-round.md`:
whether a macro's question may place `item`, since one macro can be placed inside a loop and
outside one.

**Round 8's example was amended for H32, and posted on #1416 on the owner's word.** The owner
asked whether the example's read had been updated; it had not. `producers.md` now carries a
line under the example (`{{ input.note_type.value.title }}` at 32), and the note at the top of
`names.md` lists the read as a fourth thing the last round changes. Committed at `2c959422`.

**The macros round was held on 2026-12-21** (`macros-round.md`, M1 to M20), posted on #1457,
#1476, #1534, #1595 and #1609 on the owner's word. Nothing is built.

- **On the node:** `"markers": { "ordered", "sentence" }` inside `prompt`, on every agent node.
  `sentence` is `true` for the engine's words or the author's string, never `false`. The
  engine puts it at the end of the prompt and leaves it out when no marker is offered. An
  ordered node now tells the model, where 31 only checked.
- **The owner chose the node's `sentence` over the agent's recommendation of fixed engine
  text,** and plain-text snippets in it over plain text alone. The agent came to agree on the
  first. The publish report prints every author's sentence in full.
- **On the macro:** `instruction` stays the name, required, with no default; it says what the
  text is and where it goes. The repeated wording on how to write a marker leaves it. Nothing
  states that a condition was met.
- **Placements name their member:** `{{ macro.x.instruction }}`, `{{ part.x.text }}`.
- **Not added:** `macro.x.content` in a rendered node or a deliverable. Text the engine places
  stays a snippet with its own `if`.
- **A macro's question may place `item`,** refused where the macro is placed outside a loop
  over a snippet folder.
- **Built in Milestone 40,** in slice 5's placements plan, with a measurement on fictional
  text.
- **Not checked:** the live packages; why 15 of 42 fixture macro files have no marker in their
  instruction; any sentence on a model.

**The table of rounds in Session 17's entry gains one row:** Macros, #1457, #1476, #1534, #1595
and #1609, held 2026-12-21, `macros-round.md`, M1 to M20. Four rounds were then added on the
owner's word to the seven the triage planned.

**After the macros round the owner asked for the agent's thoughts on all the rounds. Nothing
here is ruled.**

- **What holds the design together:** explicit over default; one way to do each thing; one
  word with one meaning (`title`, `sentence`, `.value`, `instruction`); members grouped by
  topic.
- **The agent's concerns:**
  - there is no single 32 design: the rulings sit in about thirteen notes files, and
    `names.md` has been amended four times, with node shapes that are out of date;
  - **nothing says how a migrated package is proved to work.** 31 was proved by comparing
    bytes; at 32 every prompt changes (numbered markers, line endings, the marker sentence,
    removed wording), and no round decided what replaces that proof. The agent calls this
    the one real gap, needing a round;
  - many things are reasoned and not measured, several resting on one measurement in slice 5;
  - the counts come from 25 test fixtures, which have no ordered node, no snippet with an
    `if` and no labelled choice; the live packages are unread;
  - the migration is long and has not been walked through on one package;
  - slice 5 keeps growing;
  - renames are planned last (the triage: "so they happen once", decided before the names
    rounds), which now means building slices 1 to 5 with 31's names and touching most of the
    code twice;
  - four rounds were added after the triage's list was empty.
- **The agent on its own work:** several rulings were made and withdrawn because a question
  came before an example or rested on an unchecked statement. Examples first from now on.
- **The agent's proposed order, not ruled:** stop adding rulings unless building forces one;
  write the 32 design as one set of documents; decide how a migrated package is proved; walk
  the migration on paper through two or three fixtures; read the live packages once; look
  again at building the renames last.

**The owner then asked for the whole set of notes to be gone over, to see whether more rounds
are needed** (`audit.md`). Three independent reviewers each read all sixteen files; the agent
checked about twenty of their main findings, which held. Nothing is ruled and no ruling was
changed.

- **Yes, more rounds are needed:** about forty-five open decisions, sorted into four rounds
  (A the migration and the production switch; B classifiers and the one a macro generates; C
  inputs; D models, editions and reruns) and a batch of eighteen quick rulings.
- **The most serious:** the notes never say what the migration is or how a migrated package
  is proved; two rulings on a classifier's `question` clash; the combining switch is both in
  and out of Milestone 40; `judgement` no longer fits the definition of a classifier; a
  generated classifier has no place to get its settings from.
- **Also listed:** eleven notes to bring up to date with no ruling needed, and six facts for
  the agent to find.
- **Not done:** no GitHub issue was read; the live packages were not read; the stale notes
  are not yet fixed.
- **The agent recommends round A first.** Not ruled.

**The owner chose the package's questions first, and all were ruled the same day**
(`package-questions.md`, P1 to P45), each posted on its issue on the owner's word (31 issues).

- **Classifiers (P1 to P9):** a quoted judgement is a classifier; a macro with a question
  writes a `classifier` struct with its body, question, `producer`, `format`, `using` and
  settings; the combining switch stays out of Milestone 40; a node read only by a `while` is
  needed whenever the `while` is.
- **Inputs (P10 to P23):** `extract.format` always names the input's own format; `ocr` says
  what is accepted; email applies a default to a required input it cannot ask for; an email's
  body goes to the input marked `email_body`, the `consult_draft` rule is removed and an
  unnamed attachment is refused; a detector is sent `\n` and its offsets are converted back;
  a PDF's characters come from its text layer and its structure from the service, subject to
  a measurement.
- **Models and reruns (P24 to P30):** the catalogue pins a service's edition; a job is refused
  when the deployment's model differs from the pinned one; a rerun names its earlier job;
  round 11 stands on who writes `reproducible`; 32 goes to production on the stand-in.
- **Quick rulings (P31 to P45):** `onInvalid` is `retry` or `fail`; catalogue names are
  snake_case; one storage version for the 32 record; the formatter is built in slice 2.
- **Read in the code for it:** how email and forms fill a 31 package's inputs, what
  `ambient-note` does, and which file kinds the extractor accepts.
- **What remains:** the migration round (eleven questions, plus an operator's bulk publish
  door after P25); the stale notes; the facts to find; #1485's pairing operation.
- **Not tried on a model:** anything in the classifier rulings. Not measured: the matching in
  P23. The live packages are still unread.

**About those posts** (committed at `961b19a6`; 31 comments, all sent):

- Three of the issues are closed (#1461, #1427, #1441). The ruling answers their question, so
  it was posted there; none was reopened.
- #1435 is about saved email files as an input, not the email door. It was the closest home
  for the four email rulings (P10, P12 to P14); no issue exists for the door itself.
- Some rulings are on two or more issues where each owns the question, such as P27 on #1438,
  #1440, #1441 and #1466.
- The six rulings that change an earlier one (P7, P10, P12 to P14, P17, P24, P31) carry no
  pointer yet in the earlier notes; that joins the list of notes to bring up to date.

**The migration round was then held** (`migration-round.md`, A1 to A19), each ruling posted on
its issue on the owner's word.

- **The owner first accepted 31's full method, then said nobody depends on these packages.**
  The agent recommended undoing four of the six rulings just made, and the owner agreed. A3 to
  A6 are kept in the notes as replaced or narrowed.
- **In force:** one rewriter with notices and hand edits, the agent choosing freely; a
  classifier moved into its macro with the question a hand edit; the proof is "publishes at
  32, its own tests pass, an agent reads one run on dev", with no comparison with 31; only the
  public packages and the fixtures are migrated; no rollback script; only a bulk publish door.
- **The rewriter's steps:** each new required member gets the value that keeps what 31 did; a
  broken rule is rewritten where an exact equivalent exists and is otherwise a hand edit;
  tests are migrated too; the four concept nodes are rewritten by hand in slice 2.
- **The order changed:** each slice adds its steps to the rewriter; **the renames are built
  straight after the scaffold** and proved by an identity check with the names mapped; the
  order of plans is the scaffold, the renames, the line-ending switch, then the converter and
  the rest. `triage.md` is changed to say so.
- **Every decision `audit.md` listed now has an answer.** Left: the stale notes, the six facts
  to find, #1485's pairing operation, and a plan for the renames.
- **Not checked:** the packages in production and who owns them (the owner's statement is the
  only source); the size of the renames plan.

**The list of rounds gains six rows from 2026-12-21,** after the macros round already noted:

| Round | Notes |
|---|---|
| The audit of the notes | `audit.md` |
| B. Classifiers | `package-questions.md`, P1 to P9 |
| C. Inputs | `package-questions.md`, P10 to P23 |
| D. Models, editions and reruns | `package-questions.md`, P24 to P30 |
| Quick rulings | `package-questions.md`, P31 to P45 |
| A. The migration and the production switch | `migration-round.md`, A1 to A19 |

All are committed, pushed and posted on their issues.

**After the migration round the owner asked again for the agent's thoughts on all the rounds.
Nothing here is ruled.**

- **Better than a week before:** the decisions are complete as far as the agent can find; the
  audit by three independent readers found two real clashes and about forty-five gaps, and the
  agent would use the method again; the migration is small; renames come first.
- **The agent's concerns:**
  - the design exists only as history: about 270 rulings in nineteen notes files, with the
    stale notes still unfixed. The agent now calls this the main risk;
  - 64 rulings were made in one day, many accepted in batches on the agent's recommendation,
    and only about twenty of the reviewers' findings were checked by the agent;
  - the lighter proof rests on in-package tests whose number and coverage are not counted;
  - **"renames" is not all renames:** item naming, the marker sentence and a required `title`
    change behaviour, and the identity check covers only the pure renames. The plan must split
    the two;
  - many things a model will see are untried, or tried on the closed-weight stand-in only;
  - the milestone is large, and nothing was moved out during the week;
  - "nobody depends on these packages" came late and is not verified; earlier rounds were not
    gone over again in its light.
- **The agent on its own work:** four migration rulings were made and undone within minutes
  because a heavy process was recommended before asking what was at stake. That question
  comes first from now on.
- **The agent's proposed order, not ruled:** fix the stale notes; find the open facts, adding
  what the in-package tests cover; write the 32 design as one set of documents and have it
  read by independent reviewers; split the renames plan into pure renames and changes of
  behaviour; write one measurement plan for everything a model will see; then look at the
  milestone's size.

**The stale notes were then fixed, on the owner's word:** about fifty dated pointers across
fourteen files, each beside the earlier passage, which was left as written. `README.md` has
the current status and a table of the notes; `plan-01-scaffold.md` lists where it is stale;
`triage.md` has the milestones as GitHub holds them (the owner split Milestone 42 into 42, 43
and 44). Not fixed: the record's `binding` object after `bindings.json` was removed, which
needs a ruling in slice 5's plan. Not done: a full re-read of every file afterwards.

**The open facts were then found, on the owner's word** (`audit.md`, "Facts for the agent to
find"), and three rulings followed, posted on #1610 and #1595.

- **What the fixtures are:** thirteen of the 25 are the public packages, copied from their
  release tags, so the counts already covered them. `migrated/` is the 30-to-31 migration's raw
  output; a package's valid 31 form has `hand-edits/` laid over it. **Every count in the notes
  before this was made on `migrated/` alone,** and one was wrong by more: `label` members are
  448, not 131 (the count had read only `.json` files). The corrected table is in `audit.md`.
- **Three public packages do not publish at 31** (`example-macros`, `example-macros-warnings`,
  `example-nested-note`).
- **No package has a test an author wrote;** each has at most one snapshot of hashes written
  by the migration.
- **The other facts:** the macros with no marker were placed by the engine at 30; 7 classifiers
  in the public packages; a loop can run over a function's parameter; 34 of 382 sentences name
  a renamed member; the six issues from the names round all have their note.
- **None of it changed a rule of the 32 format** (the owner asked). Ruled: A20, the proof is
  "publishes at 32, and an agent reads one run on dev"; A21, the three packages are rewritten
  for 32 by hand, with the owner asked for `example-nested-note`'s `max`; P46, a snippet folder
  passed into a function keeps its files' titles as item names.
- **Not checked:** whether the vendored tags are the latest; packages owned by accounts;
  whether any fixture passes a snippet folder into a function.

**The 32 design was then written as one set of documents, on the owner's word**
(`design-32/`, an index, ten parts and `CONVENTIONS.md`; about 11,600 lines). It is a first
draft and is not reviewed.

- **How:** part 01 (every file kind and member) was written first as the reference; parts 02
  to 09 were written in parallel by separate writers, each from the notes, the 31 design and
  part 01; part 10 merges every part's closing list; the agent wrote the index and the
  conventions. Every writer ran on the session's model. Each statement cites its ruling, and
  a gap is written "Not ruled" and never filled.
- **Checked by script:** every JSON example parses or is a marked fragment; the main structs
  have the same members in every example; old names appear only in examples labelled "At 31".
- **Not done:** the agent has not read the parts end to end; no writer read every notes file
  in full (each part says what it read); no independent review has been made.
- **What it brought out:** part 10 holds 243 open entries, 130 of them decisions for the
  owner. Among them 28 places where two texts in force disagree and 9 on patient data. The
  agent's earlier statement that every decision had an answer was wrong: the audit found what
  the notes left open between rounds, and writing each topic out in full found what no round
  had reached.
- **It sits in `m40/design-32/`,** since the agent may write only a runbook and a short index
  in `package-format-v32/`.

**The 37 entries that could not wait were then ruled, on the owner's word**
(`design-rulings.md`, R1 to R37): the 28 places where two texts in force disagreed and the 9
on patient data. Each was ruled as the agent recommended.

- **A correction came first.** At H30 the agent had said that numbering a loop's items changes
  only the rail and History. That is wrong where a document uses a loop's standard `.content`,
  which at 31 writes `## <item name>` over each item: 6 fixture loops over data, two in public
  packages. R1 settles it: `.content` writes no heading at 32, a node in the loop writes it,
  and the migration writes that node by rule, so no document changes.
- **Among the others:** `expect.reproducible` names every leaf of an object format (R2; the
  agent's `classifier` example had been wrong); a `detect` node's text is an argument in
  `with` (R4); the new catalogue fields are `media_type`, `start_ms`, `end_ms` (R8); a retry
  after a failed quote never carries the quote (R20); patient text never goes in a request's
  address (R21); a copy is its own kind of event (R23); the log sits beside the record (R26);
  storage version 13 (R27); naming a format file is not a hand edit (R28).
- **The nine parts were revised to match,** each by its own reviser, with 248 citations to
  the rulings. Checked by script: every example parses, no old spelling is left, and every
  one-value `reproducible` sits on a format that is not an object.
- **One question came out of the agent's own wording** and is put to the owner: R31 names one
  place for the patient-data mark where the earlier ruling allows two, and the revisers read
  it both ways, so part 08 disagrees with parts 01 and 02.
- **Part 10 is being rewritten from the revised parts;** the version committed with this is
  the first one and its pointers are stale.
- **Owed by the agent:** the type-check test for `reduce` (R13) before slice 3's plan; the
  check of the SNOMED search route (R21) before slice 2's plan.
- **R38, ruled after that** (committed at `12344581`): the patient-data mark may be written
  in both places, on a leaf in a format file and in a narrowing. Part 08 § 7.2 was corrected,
  so parts 01, 02 and 08 agree again. The owner answered by quoting the question with its
  recommendation, which the agent read as "yes".
- **Part 10 was then rewritten from the revised parts:** 215 entries, down from 243. 95 are
  decisions for the owner (one a contradiction, none on patient data), 58 are left to a
  slice's plan, 50 are to measure or check, 7 are owed by an earlier ruling, and 5 are
  disagreements between the parts or with part 01, the one on the mark's place listed as
  closed by R38. Its last section maps each of the 37 old entries to its ruling. The writer's
  script confirmed that every numbered item of the nine closing lists is cited.
- **Not complete:** the comparison between parts covers about sixteen points, not every
  statement; six places still say "History shows" with no milestone, against R25; the agent
  has not read the design end to end; no independent review has been made.
- **The "History shows" places were then brought into line with R25,** on the owner's word:
  seven sentences in parts 02, 05, 06 and 08 now say "from Milestone 41". One fact is not in
  the downloaded record meanwhile, as R25 has it, but in `resolve.json`: why a leaf is kept.
  Left as written and not checked in the code: the two sentences on item names, since 31's
  History may already show a 32 job's names with no new screen.

**The two checks the agent owed were then done, on the owner's word** (`design-rulings.md`,
"The two checks the agent owed"). The owner saved the session before answering; nothing below
is ruled, and the design's parts are not yet changed for either.

- **R21, the SNOMED route: there is one.** `POST /{branch}/concepts/search` takes `termFilter`
  in its JSON body; one search for the fictional term "asthma" answered 200 with 251 concepts.
  The one-request route of round 9 takes the term only in the address, so the lookup becomes
  two requests. Not tried: the second request with five ids, the language filter, the
  latency.
- **Seen and not tested:** the server's route list includes routes that write (create or copy
  a concept, admin actions) and declares no sign-in scheme. The agent called none of them and
  told the owner it should be checked.
- **R13, `reduce`: it does not pass round 10's test.** Read in 31's checker: the accumulator's
  type is defined through the rule's own result, which is circular; typed from the starting
  value alone, a sum and a count are refused, since a whole literal is `integer` and
  arithmetic returns `number`. The reading of "no special case" is the agent's.
- **Asked and waiting:** whether the owner accepts that `reduce` and `item.accumulator` move
  to an issue (the agent suggests Milestone 44), and whether the design states the
  two-request lookup.

**Where the session stopped (2026-12-21):** everything is committed and pushed up to
`2b6eca8f`, except the two results above, which are in `design-rulings.md` and this entry,
uncommitted then, and committed since in `43dd9992`. Nothing is posted about them.

**Next, when the owner returns:** the two answers; then bring part 03 (`reduce`), part 04 (the
lookup) and part 10 (entries N17, N22 and W7) into line. After that, in the agent's proposed
order and none of it ruled: a short brief of 32 for the owner; one complete fictional package
written at 32; the sorting of the 95 open decisions; an independent review of the design; the
milestone's size.

**The owner returned (2026-12-21) and answered one of the two.** The two-request lookup is
ruled (R39) and written into part 01, part 04 (§§ 5.3, 6, 13.3) and part 10 (N17 keeps only
what was not tried, W7 is closed). On `reduce` the owner asked whether it can be
limited in what it takes instead of being left out; the agent put a limited form to the owner
(a number only) and the owner ruled it in (R40). Part 03 and part 10 (N22) are changed to
match. Both checks are closed. Committed and pushed as `43dd9992`; nothing is posted.

**Where the session stopped, second save (2026-12-21):** the branch is committed and pushed up
to `517b5c80`. Nothing is posted on GitHub about the design, R1 to R40 or the two checks.

- **Waiting for the owner:** whether the write routes the SNOMED server lists, with no
  declared sign-in, are open (the agent tests none of them); whether an issue is opened for a
  wider `reduce`; #1485's pairing operation; the `max` for `example-nested-note`; the 63
  clinician sentences.
- **Proposed by the agent and not ruled, in its order:** a short brief of 32 for the owner;
  one complete fictional package written at 32; the sorting of the 95 open decisions; an
  independent review of the design; the milestone's size.
- **Waiting on `factoryctl` 0.3.0:** the runbook, the `index.md` of `package-format-v32/`, the
  revision of the scaffold plan.

**The 95 open decisions were then sorted (2026-12-21 and 22), on the owner's question.**
The agent's sorting: 19 the owner's to rule (group A), 57 that follow from rules already set
(group B), 19 a plan's matter (group C). The owner agreed that the agent proposes an answer
for each of the 57 in one file, to accept as a batch or strike singly, and that group A is a
grilling round.

- **The 57 proposals are written** (`open-decisions-proposals.md`), by four writers. One, E61,
  does not follow and moves to group A (now 20). The writers found 17 places where the design
  disagrees with a note or with itself; the file lists them, and none is corrected. The agent
  has not read each proposal itself. None is ruled.
- **Group A, first round, is ruled (2026-12-22):** R41 to R48 in `design-rulings.md`, on what
  a clinician or a recipient sees (E70, E71, E72, E74, E67, E65, E63, E51), each as
  recommended. The design's parts are not yet changed for them; they are changed in one pass
  when group A is ruled.
- **Group A, second round, is ruled (R49 to R57), each as recommended:** E47 `profile.*` refused in a classifier's
  body, a question and a marker sentence; E28 an input is model-derived when it accepts OCR
  or is a transcript; E34 one shared second try for a bad reply; E36 `detect` and `retrieve`
  calls count against the job's 500; E61 a node nothing reads is refused unless it carries
  `alwaysRun`; E17 an attachment matches an input id by its name before the extension, case
  ignored, and one unmatched file refuses the whole message; E3 `run.locale` readable as a
  closed choice, `cat` invariant, a test's `run` gains `locale`; E30 32 starts with 31's five
  agents in snake_case and drops `concept_extraction` when the four nodes are replaced; E29
  an agent's instructions stay in its definition file and the entry holds the hash.
- **Group A, third round, is ruled (R58 to R61), each as recommended:** E66, E93, E94, E95.
  All 20 of group A are ruled. Parts 01 to 07 and 09 are changed to state R41 to R61, by
  three revisers, and part 10 marks each entry ruled. Checked by script: every JSON example
  still parses (the two marked fragments of part 09 apart). The agent has not read the
  revised parts through.
- **The three gaps below are ruled since (R62 to R64), each as recommended,** and a fourth
  reviser applied them, with the made-up agent names marked in the examples, `locale` in
  every test's `run`, and the E29 proposal corrected.
- **Gaps the revisers found, as they were put to the owner:** R50 makes every migrated
  text input model-derived, since step 33a writes `ocr: true` on each; whether a check loop
  carries `alwaysRun` (R47 names only a check); whether `profile.*` is refused in a
  hand-written classifier node's question too (R49 names a macro's). Settled from the notes
  without a ruling: decoding settings and the seed stay in the agent's definition file
  (round 11). The E29 proposal still writes `decoding` in the entry and is to be corrected.
- **The 57 proposals wait for the owner's reading:** accept as a batch, or strike singly.
- **Where the session stopped, third save (2026-12-22):** the proposals file, R41 to R48 and
  this entry are committed and pushed in the commit after `cba1eeb0`. Nothing is posted.

**The 17 listed disagreements were then worked through, on the owner's word (2026-12-22),**
by one corrector; `open-decisions-proposals.md` marks each. This pass is the commit after `2f145519`.

- **Corrected, a ruling decides it (7):** `source` reads end in `.content` (round 9); a
  service entry may state more than one request (R39); the edition is not an argument (P24);
  part 05's cases with no derivable gate (R15); a macro choice's `if` is a bare read of a
  required boolean (`input-kinds.md`, "plain reads"; the examples wrote `=== true`); a
  classifier gets no marker sentence (M13); a manual copy of the whole text is a `copy`
  (review round, rulings 6, 16, 17).
- **Corrected in part (1):** `modelVersion` is off the detector entry (round 11). Round 3's
  "a new model version is a new detector version" is not clearly withdrawn, and is listed as
  not ruled. Parts 04 § 4 and 08 § 5.2 still record a detector row's model version.
- **Not corrected (1):** the `$ref` form on a catalogue entry; #1426 does not decide it. It
  stays with E29.
- **Wait on a proposal (4):** E14, E40, E73, E23. **Noted as facts (4):** beside E2, E21, E55,
  E83 in part 10.
- **New, not edited:** part 09 § 6.3 still says the notes do not show what a macro's `if`
  becomes.

**The 56 proposals were then settled (2026-12-22).** The agent read all of them and brought
the owner the ones it doubted.

- **45 accepted as a batch** (two with an addition, E15 and E64); listed in
  `design-rulings.md`, "The 56 proposed answers".
- **R65 to R70:** E1 (four forms only on a judgement's answer), E8 (`judgement {no
  evidence}`), E33 (`null` as a whole is empty), E40 (a macro's `classifier` has `onEmpty` and
  the whole `prompt`), E58 (a coarser gate for nested loops, not a refusal), E52 to E56 (the
  five on functions, marked not tried).
- **R71 to R76:** E29, the four catalogue entry kinds, with `packageFormats` renamed
  `anyPackageFormat` and round 11 replacing round 3's `modelVersion`.
- **Of part 10's 95 decisions, 19 are left, each a plan's matter.**

**Where the session stopped, fourth save (2026-12-22).** The proposals' statuses, R65 to
R76, part 10's marks and parts 04, 07, 08 and 09 are in the commit after `daf390d6`. Parts
01, 02, 03, 05 and 06 follow in a later commit, when their reviser has reported. Nothing is
posted.

- **Running when saved:** one reviser writing the 45 accepted answers into parts 01, 02, 03,
  05 and 06 (parts 04, 07, 08 and 09 are done). Its work may be half-made in those files; do
  not commit them before it reports.
- **Next, without asking:** one more pass to state R65 to R76 in the parts; make E73 say it
  covers only the case where a PDF is sent (R45); check every JSON example parses.
- **Then, proposed and not ruled:** one complete fictional package written at 32; trying the
  marker sentence and the quoted classifier on fictional notes; the milestone's size; an
  independent review of the design.
- **Waiting for the owner from before:** the SNOMED server's write routes; whether an issue
  is opened for a wider `reduce`; #1485's pairing operation; the `max` for
  `example-nested-note`; the 63 clinician sentences; the name `check_results` (E64); whether
  `test_json` is renamed.

**The design's parts state everything ruled up to R76 (2026-12-22).** Two more passes by
revisers followed the fourth save: the 45 accepted answers into parts 01, 02, 03, 05 and 06,
then R65 to R76 into all nine parts, with three small fixes (E73 against R45; `profile.json`
is a registry file the rewriter leaves alone; part 09's step lists by slice).

- **Checked by script:** every JSON example in parts 01 to 09 parses (the two marked
  fragments of part 09 apart); the catalogue members have one set of names in parts 01 and
  04; `judgement {none}` is gone. The agent has not read the revised parts through.
- **Found by the revisers and open:** a classifier's body refuses a part "because the struct
  declares no parts" (E43), while R68 gives the struct `prompt.parts`; listed as not ruled in
  parts 01 and 06. Eight migration steps have no slice named (5a, 29a, 29b, 37a, 40, 47a, 60,
  60a). R65 does not say whether it holds inside a list operation, as E1 proposed. Part 04's
  line on a ranking search was corrected for R73.
- This pass is the commit after `8f264495`.

**Where the session stopped, fifth save (2026-12-22).** The branch is committed and pushed up
to `678e7cdc` then. Nothing is posted on GitHub about the design, the rulings, the proposals
or the two checks.

**After that save the owner ruled six of the points below (R77 to R82), each as
recommended:** `prompt.parts` is `null` on a macro's `classifier`; the four forms hold inside
a list operation; no issue for a wider `reduce`; the agent chooses the `max` for
`example-nested-note`; the name `check_results`; `test_json` becomes `text_writer` after one
check. The rulings are in the commit after `678e7cdc`; the design's parts follow in the next
one, when their reviser has reported. Still open of the list below: the pairing operation,
the 63 sentences, and the SNOMED server's write routes.

- **Waiting for the owner's word:** whether a classifier may have parts, or `prompt.parts`
  must be `null` on one (E43 against R68); whether R65's four forms hold inside a list
  operation (the agent would say yes); the name `check_results` (E64); whether `test_json` is
  renamed; the SNOMED server's write routes, which the agent does not test; whether an issue
  is opened for a wider `reduce`; #1485's pairing operation; the `max` for
  `example-nested-note`; the 63 clinician sentences.
- **Proposed next by the agent, none started and none ruled:** one complete fictional package
  written at 32; an independent read of the whole design; trials on a model of the marker
  sentence and a quoted classifier, on fictional notes; the milestone's size.
- **Left to plans:** 19 of part 10's decisions, 58 other items, and the eight migration
  steps with no slice named.
- **Waiting on `factoryctl` 0.3.0:** the runbook, the `index.md` of `package-format-v32/`, the
  revision of the scaffold plan.

**Where the session stopped, sixth save (2026-12-22).** Committed and pushed up to
`ba3e4529`. One reviser was still stating R77 to R82 in the design's parts when saved; those
files may be half-changed, so check `git status` and the parts' JSON examples before
committing them. Next after that, on the owner's word and not started: one complete
fictional package written at 32.

**After the sixth save (2026-12-22):** the reviser reported, and R77 to R82 are stated in
parts 01 to 07, 09 and 10. The owner then accepted the recommendation on the other three of
the nine points too: R83 (the SNOMED server's write routes are checked by whoever runs it,
then read-only mode or a proxy), R84 (the pairing operation gets its own round before slice
3's plan) and R85 (the 63 sentences are drafted by the agent and ruled in slice 6). No design
question waits for the owner. Checked: every JSON example in the parts parses. This is the
commit after `ba3e4529`.

**Where the session stopped, seventh save (2026-12-22).** Committed and pushed up to
`26617894`, and this paragraph in the commit after it. No agent is running. Nothing is
posted on GitHub about the design, R1 to R85, the proposals or the two checks.

- **No design question waits for the owner.**
- **For the owner, on how to proceed (proposed, none ruled, none started):** one complete
  fictional package written at 32; a read of the whole design by readers who wrote none of
  it; trials on a model of the marker sentence and a quoted classifier, on fictional notes;
  the milestone's size; whether to post the design and the rulings.
- **Owed by the agent:** before the renames plan, whether an agent's catalogue name must
  equal the name it is published under (R82); the `max` for `example-nested-note` when its
  hand rewrite is done (R80); the facts listed as not counted beside R51, R53, R60 and R62.
- **By their own timing:** the pairing round before slice 3's plan (R84); the 63 sentences in
  slice 6 (R85). **The owner's to arrange:** the check of the SNOMED server (R83).
- **Not done:** the agent has not read the design's revised parts through.

**After the seventh save (2026-12-22), R86 to R97.** The owner asked how the five items "not
yet due" could be solved, and ruled each as recommended.

- **R86 and R90 to R95, R97: the pairing round is held.** Two operations, `pair` and `join`;
  the author names the two members; exactly two lists; a `join`'s field named once; both
  versioned. A `join` names its folders as plain strings (R97), after a reviser found that
  the agent's example read `snippet.*` in a rule. W1 is closed.
- **R87: the 63 clinician sentences are drafted** in `clinician-sentences.md`: 49 unchanged,
  9 changed, 5 retired, and 43 new ones 32 needs. None is ruled. The writer found the
  sentence list has 412 rows, not 382 (346 authors, 63 clinicians, 3 operators). The agent
  has not read the file through.
- **R88: Milestone 43 owns the choice of open-weight models.** The test is not ruled.
- **R89: the extraction check is started.** Day one: two fictional files, two models each,
  two runs twenty seconds apart, all the same. Scripts and results in
  `/home/factory/Projects/M40/scratch-extract/` (`run.py`, then `compare.py`). **Run it
  again on each later day a session is open.** Not checked: that the resource used is the
  engine's; a real scan; a DOCX.
- **R96: the refusal for an unmatched attachment never writes the file's name;** it says the
  count and each file's kind, and the position only if slice 1's plan finds the order
  reliable (K1a). This narrows R54.
- The design's parts state R83 to R97. Checked: every JSON example in the parts
  parses. This is the commit after `f775c148`.

**Where the session stopped, eighth save (2026-12-22).** Committed and pushed up to
`c99ee653`. No agent is running. Nothing is posted on GitHub about the design, R1 to R97, the
proposals, the sentences or the checks.

- **No design question waits for the owner.**
- **For the owner to read when the owner chooses:** `clinician-sentences.md`, one sitting;
  start with the five changes that rest on wording rules alone and the five retirements.
- **For the owner, on how to proceed (proposed, none ruled, none started):** one complete
  fictional package written at 32; a read of the whole design by readers who wrote none of
  it; trials on a model of the marker sentence and a quoted classifier; the milestone's size;
  whether to post the design and the rulings.
- **Owed by the agent:** another run of the extraction check on each later day
  (`cd /home/factory/Projects/M40/scratch-extract && python3 -I run.py && python3 -I
  compare.py`); a read of `clinician-sentences.md`; the check on an agent's deployed name
  before the renames plan (R82); the `max` for `example-nested-note` (R80); the facts not
  counted beside R51, R53, R60 and R62; the note that `names.md` and `audit.md` say 382
  sentences where the list has 412.
- **The owner's to arrange:** the check of the SNOMED server's write routes (R83).

**The independent read of the design was then made, on the owner's word (2026-12-22).** Five
reviewers who wrote none of it, each from one seat, with no list of suspected faults:
`design-review.md` sorts their 81 findings (70 distinct) and `design-review/` holds the five
reports. 28 need a ruling (5 high), 36 are corrections (1 high), 5 are checks, 1 is a plan's.
Nothing in the design is changed for them yet.

- **Confirmed by the agent:** the email example still names a file to the sender (found by
  three reviewers); R45's ground was wrong, since 31's `email` kind is already link-only, so
  step 47a would add PDF attachments; R77's reason was false; the intake mailbox keeps
  inbound mail for 30 days by `docs/CONFIGURATION.md`; the extraction check of R89 calls
  Document Intelligence where the Markdown route uses Content Understanding.
- **Not confirmed by the agent:** the other 65.
- **Rulings a finding says are wrong or cannot work:** R1 (step 29a), R20, R21, R45, R47, R50,
  R77, R82, R89, R90 and R91. The table is in `design-review.md`.
- In the commit after `1a646a34`.

**Where the session stopped, ninth save (2026-12-22).** Committed and pushed up to
`1a646a34` then; the review and what followed are in the commit after it. Nothing is posted.

- **Put to the owner and not answered:** whether the agent goes ahead, in this order, with
  (1) the 36 corrections, each confirmed against its source first; (2) a round on the 28
  findings that need a ruling, highest first, after the agent has verified the high ones it
  has not checked (R1's heading node, R20's passage on the row, the check loop's gate);
  (3) the extraction check changed to call Content Understanding for the Markdown route.
- **Owed by the agent besides:** the extraction check on later days; a read of
  `clinician-sentences.md`; the facts beside R51, R53, R60, R62, R80 and R82.
- **Proposed after the review's findings are settled, not ruled:** one complete fictional
  package at 32; trials on a model; the milestone's size; whether to post.

**After the ninth save (2026-12-22).** The owner said yes to the three steps.

- **The 36 corrections are made,** by two correctors who confirmed each against its source;
  none failed to hold. Seven were made in part (`design-review.md` lists them). Checked:
  every JSON example in the parts parses.
- **The agent checked the three high findings it had not:** R1's heading node, R20's passage
  on the row, and the check loop's gate. Each holds (`design-rulings.md`, last note).
- **The extraction check is corrected:** `run_cu.py` calls Content Understanding, the
  Markdown route's service. Run all three on later days:
  `cd /home/factory/Projects/M40/scratch-extract && python3 -I run.py && python3 -I run_cu.py
  && python3 -I compare.py`.
- **The ruling round on the 28 findings is started:** the first six are put to the owner
  (R45 and step 47a; R1's heading node; R20's passage; the intake mailbox; the check loop's
  gate; R77's parts). Twenty-two remain to ask.
- In the commit after `1a646a34`.

**The review's 28 findings were then ruled (2026-12-22), R98 to R120,** in three rounds, each
as recommended, and the design's parts state them.

- **Reversed or corrected by these rulings:** R1's migration (R99: the heading node sits after
  the loop), R20's wording (R100), R45's ground and step 47a (R98), R50 (R110: Markdown
  extraction is model-derived), R54 (R111), R74's `sentIn` and R39's second request (R104),
  R77 (R103, withdrawn), and R90 to R97 (R116: `pair` and `join` leave 32).
- **The owner's to arrange:** the intake mailbox's retention to seven days (R101); the SNOMED
  server (R83), whose proxy must now pass two `POST` routes.
- **Waiting for the word "post":** moving #1485 to Milestone 44 with a note (R116).
- **Checks owed by the agent from the review:** what each Azure service keeps of what it is
  sent (R105), before the plans of slices 1 and 2; whether all five agents' catalogue names
  are tied to deployed names; whether old pins are saved at the switch; what intake does
  with a file whose job is refused. Part 10 lists them as N21a and N45a to N45c.
- **Left not ruled by the revisers:** listed at the end of `design-rulings.md`.
- Checked: every JSON example in the parts parses (two marked fragments in part 09 apart);
  no `sentIn`, `"pair"` or `"join"` is left outside text that says they were removed.
- In the commit after `1a646a34`.

**Where the session stopped, tenth save (2026-12-22).** Committed and pushed up to
`1078cb9b`. No agent is running. Nothing is posted on GitHub about the design, R1 to R120,
the proposals, the sentences, the review or the checks.

- **No design question waits for the owner.** Five follow-ons are listed, not ruled, at the
  end of `design-rulings.md`.
- **Posted on the owner's word after this save:** #1485 moved to Milestone 44, with a comment
  saying why pairing leaves 32 and where the starting design is (R116). It is the only thing
  posted from this session's design work.
- **The owner's to arrange:** the intake mailbox's retention to seven days (R101); the SNOMED
  server's write routes, with a proxy that passes two `POST` routes (R83, R104).
- **For the owner to read when the owner chooses:** `clinician-sentences.md` (63 drafts and 44
  new).
- **Owed by the agent:** the extraction check on later days (`run.py`, `run_cu.py`,
  `compare.py` in `/home/factory/Projects/M40/scratch-extract/`); the four checks from the
  review (part 10, N21a and N45a to N45c); the facts beside R51, R53, R60, R62, R80, R82 and
  R118; a read of the revised parts, which no one has read through since the review.
- **Proposed next, none ruled, none started:** one complete fictional package at 32; trials
  on a model of the marker sentence and a quoted classifier; the milestone's size, and
  whether functions and `reduce` belong in it; whether to post the design and the rulings.

**Where the session stopped, eleventh save (2026-12-22).** Committed and pushed up to
`45239f59`, and this paragraph in the commit after it. No agent is running. Posted from this
session's design work: only #1485's move to Milestone 44.

- **Explained to the owner, who asked what "yours to arrange" meant:** the intake mailbox's
  retention is an Exchange setting (30 days today, 7 ruled, R101); the SNOMED server lists
  write routes with no declared sign-in, untested by the agent, and a proxy must pass
  `POST /{branch}/concepts/search`, `POST /browser/{branch}/concepts/bulk-load` and `GET`
  (R83, R104). The agent called the server the more urgent of the two.
- **Proposed by the agent and not answered:** for any ruling that rests on what 31 does, the
  agent reads the code first and says so in the question. Two of the nine reversed rulings
  (R45, R77) rested on a fact about 31 it had not read.
- **Everything else is as the tenth save lists it.**

**Twelfth save (2026-12-22): the mailbox and the SNOMED server are ruled, R121 to R127.**
Committed and pushed. Posted on the owner's word: #1617 in Milestone 44 (a key on the SNOMED
server).

- **The mailbox:** a one-day tag, since Exchange applies tags about weekly (R121, changing
  R101); single item recovery off and the deleted-item period zero (R122);
  `docs/CONFIGURATION.md` corrected later on `main` on the owner's word (R123). The commands
  the agent gave are from memory and not checked against documentation.
- **The SNOMED server:** a rule in front of it, not read-only mode, which would refuse the
  term search (R124, read in Snowstorm's source at 10.9.1); done now, apart from Milestone 40
  (R125); the owner checks it with a request the agent writes (R126).
- **The FHIR way was checked and does not work on 10.9.1 (corrected on 2026-12-23, above: it works with the value set in the body):** `POST /fhir/ValueSet/$expand`
  answers 404 for every body tried.
- **Owed by the agent:** the one write-method request for R126, when the owner asks for it.
- **#1617 has no label, by the owner's choice:** it does not need XML; it is in Milestone 44
  because that is when the server's contract can change. This reason is not on the issue.
- **#1617 was then moved to Milestone 43,** on the owner's word, as a decision only, with a
  note on the issue giving the reason and why it has no label. The building waits for the
  next format version. Committed and pushed.

**Where the session stopped, thirteenth save (2026-12-22).** Committed and pushed up to
`2a0d2fba`, and this paragraph in the commit after it. No agent is running.

- **Posted from this session:** #1485's move to Milestone 44, and #1617 (opened, then moved
  to Milestone 43 with a note). Nothing else of the design or R1 to R127 is posted.
- **The owner's to do, apart from Milestone 40:** the mailbox commands (R121, R122), the first
  of which shows any hold; then the SNOMED rule (R124), after the MCP app's routes are read.
- **Owed by the agent when asked:** the one write-method request that must be refused, and
  the two read-only requests after it (R126); the correction of `docs/CONFIGURATION.md` is a
  separate change on `main` on the owner's word (R123).
- **Not checked:** the Exchange commands, which are from the agent's memory; the mailbox
  itself; the SNOMED CT licence; whether a later Snowstorm answers a posted FHIR expand.
- **Everything else owed is as the tenth and eleventh saves list it.**

**Adopted by the owner afterwards (2026-12-22):** before any ruling that rests on what 31 or an
outside service does, the agent reads the source and says so in the question. It is written in
`README.md`, "How the owner works". Committed and pushed.

**The mailbox is done (2026-12-23), by the owner's report.** R121 and R122 were carried out
on `consults@consultologist.ai`; the values are in `design-rulings.md`. The tag is now named
`Consults Intake 1-Day Delete`. Exchange accepted a deleted-item period of 0. Committed and
pushed.

- **To confirm on 2026-12-24:** the Inbox and Purges at 0.
- **Now due, on the owner's word:** R123, correcting `docs/CONFIGURATION.md` on `main`.
- **Raised in the report and not the agent's:** `Operators__AlertAddress` "never consults@",
  and creating and testing `support@consultologist.ai`. The agent knows nothing of either.
- **Still the owner's:** the SNOMED rule (R124), after the MCP app's routes are read.

**Where the session stopped, fourteenth save (2026-12-23).** Committed and pushed up to
`a36b7a4c`, and this paragraph in the commit after it. No agent is running. Nothing is posted
beyond #1485's move and #1617.

- **The owner asked for the mailbox commands again;** the agent then checked each command and
  parameter name in Microsoft's documentation and gave the address in full.
- **Open, in order:** the check on 2026-12-24 (Inbox, Purges and Sent Items empty); R123 on
  the owner's word, as a branch from `main` with one commit and a pull request; the SNOMED
  rule and its check (R124 to R126).
- **Everything else owed is as the tenth, eleventh and thirteenth saves list it.**

**A second report from the owner (2026-12-23), on the two matters the first one raised.**
Neither is Milestone 40's and the agent measured neither. Committed and pushed.

- **`Operators__AlertAddress` is set on production to `support@consultologist.ai`,** not the
  intake mailbox. `OperatorWeeklySummarySchedule` is `0 0 13 * * 1`. The weekly summaries
  arrived there on 7, 14 and 21 December.
- **`support@consultologist.ai` is a shared mailbox, created 2026-11-30,** that accepts
  outside senders; an outside test on 2026-12-22 arrived. Two people have Full Access and
  Send on Behalf, and no one has Send As, by design: every reply names the person who
  answered. Send As is not to be granted.
- **For R123's change to `docs/CONFIGURATION.md`:** the report asks that the on-behalf rule
  for `support@` be recorded too. That file does not mention `support@` (searched), so it
  would be a new line beside `Operators__AlertAddress`.

**A third report from the owner (2026-12-23): the mailbox change is confirmed.** The agent
measured none of it. Committed and pushed. The check set for 2026-12-24 is no longer owed.

- **Confirmed 15:23 to 16:03 UTC:** every setting reads back as changed, with no holds; every
  subfolder of Recoverable Items is at 0; the Inbox holds no mail (`VisibleItemsInFolder` 0);
  no mail arrived in the two days before. A full crawl of the assistant was run at 15:25.
- **The Inbox still holds 5 hidden folder-associated items,** about 40 KB: view settings,
  rule data and the assistant's own state, not mail. Retention never applies to them and
  Exchange recreates them. The owner tried to delete them and could not without a Windows
  machine; they are left in place. **To check for leftover mail, read `VisibleItemsInFolder`,
  not `ItemsInFolder`.**
- **Not in any of the three reports:** the count in Sent Items.
- **`support@`:** a re-check confirmed that no one has Send As.
- **R123 is done as pull request #1618 into `main`,** on the owner's word: branch
  `docs/intake-mailbox-retention`, one signed commit (`89b49f17`), `docs/CONFIGURATION.md`
  only. It corrects the mailbox paragraph and adds where production sends operator alerts.
  Not merged; merging is the owner's.

**Where the session stopped, fifteenth save (2026-12-23).** Committed and pushed up to
`e6e0c615`, and this paragraph in the commit after it. No agent is running.

- **Posted from this session:** #1485's move to Milestone 44; #1617 (opened, moved to
  Milestone 43 with a note); pull request #1618. Nothing of the design or R1 to R127.
- **#1618 was open then;** it is merged, as the paragraph below says.
- **The mailbox is closed:** R121 to R123 are done.
- **Open, the owner's:** the SNOMED rule (R124), after the MCP app's routes are read; then
  the agent writes the request that must be refused and repeats the two reads (R126).
- **Everything else owed is as the tenth, eleventh and thirteenth saves list it.**

**#1618 is merged (2026-12-23), on the owner's word,** with a merge commit (`59e4ba53` on
`main`); all its checks had passed. The mailbox item is closed: R121 to R123 are done. The
branch `docs/intake-mailbox-retention` was left on the remote. `m40-planning` does not have
the change until `main` is next brought into it. Committed and pushed.

**The two leftovers are done (2026-12-23), at the owner's request.** Committed and pushed.

- **`main` is merged into `m40-planning`** with a signed merge commit, `794c1130`, pushed.
  `main` was two commits ahead, both #1618's, so this branch's `docs/CONFIGURATION.md` now
  says one day and nothing else came in. A merge, not a rebase, since the branch is pushed.
- **The branch `docs/intake-mailbox-retention` is gone.** GitHub had deleted it on the remote
  at the merge; the agent had wrongly said it was still there. The local copy is deleted.
- **The design still said 30 days, and seven as the plan, in nine places** (parts 02, 07, 08
  and 10). The owner asked whether the report's "update your docs" was done; a search of the
  whole repository found these. They now say one to eight days since 2026-12-23. Left as
  written, being records of their day: R101's own text, and `design-review/5-patient-data.md`.
- **Open, the owner's:** the SNOMED rule (R124), after the MCP app's routes are read; then
  the agent's request and reads (R126). Everything else owed is as the tenth, eleventh and
  thirteenth saves list it.

**A fourth report from the owner (2026-12-23, 18:46 UTC), on the mailbox's leftovers.** The
agent measured none of it. Committed and pushed.

- **Every folder of the intake mailbox holds no visible item:** Sent Items, Deleted Items,
  Drafts, Junk, Outbox, Archive, `Processed`, `Queued`, `Rejected` and all of Recoverable
  Items. Hidden items only: Inbox 5, Calendar 3, the top folder 1, the Recipient Cache 1.
- **Sent Items at 0 shows the tag removing a sent copy:** the weekly summary of 21 December
  was sent from this mailbox and its copy is gone.
- **No organisation-wide retention policy or hold:** `Get-OrganizationConfig` shows
  `InPlaceHolds` empty and `ElcProcessingDisabled` False.
- **Open, the other agent's:** after the next real referral, check that it is gone within
  about eight days.
- **Ruled the same day:** nothing replaces Sent Items for tracing, which nobody used (R128);
  `support@` stays without a retention rule for now, recorded as open (R129).

**The SNOMED rule is in place (2026-12-23, about 20:04 UTC).** The
agent read the MCP app's source (only `GET`), found nginx in front of the server, and wrote
the rule; the owner's other agent added it on the server, to two locations, with one pattern
widened. The agent then measured: four requests off the list answer 403, and the two lookups
the design uses, a `GET` search and `GET /version` answer 200. R124 to R126 are done; the
facts are in `design-rulings.md` beside R126.

- **Follows from the rule:** Snowstorm's FHIR `POST` routes are refused too.
  On the owner's word one more line passes five FHIR read operations by `POST`; it is on
  the server since 20:28 UTC and the agent measured `$lookup` at 200 at 20:30 UTC. FHIR
  writes stay refused (by the other agent's report).
- **A finding of 2026-12-22 is corrected:** `POST ValueSet/$expand` answers 404 only when the
  value set is named by `url`, through a fault in Snowstorm 10.9.1's code. With the value set
  given in the body it answers 200 (measured). No ruling changes.
- **Not done:** a consult run through the engine after the rule.
- **Raised, not ruled:** search terms sit in the server's nginx access log for 14 days (by
  the report), and in the MCP app's own log, whose keeping is not checked.

**Sixteenth save (2026-12-23).** Committed and pushed before it:
`9f7afa23`, `d8657e36`, `398ada8c`. **The two items the owner had to arrange are both
finished:** the intake mailbox (R121 to R123, R128, R129) and the SNOMED server (R124 to
R126). The owner confirmed the second on asking.

- **Beside the SNOMED item, not part of it:** no consult run through the engine since the
  rule; that the deployed MCP app is the commit read (`0137d0f4`) is not checked; search
  terms in logs is raised and not ruled; whether the other agent corrects its note on the
  server is the owner's to say there.
- **The other agent's:** after the next real referral, check it is gone from the intake
  mailbox within about eight days.
- **Still owed by the agent, from earlier saves:** the extraction check on later days; the
  four checks from the review; the uncounted facts beside R51, R53, R60, R62, R80, R82 and
  R118; a read-through of the revised design parts and `clinician-sentences.md`; the
  sentence count corrected from 382 to 412.
- **The agent's proposal for what comes next, not ordered by the owner:** one complete
  fictional package at 32, the two model trials, then the milestone's size.
- **Waiting on `factoryctl` 0.3.0:** the runbook, `index.md` at `package-format-v32`, and the
  scaffold plan's revision.
- **Posted of all this:** #1485's move, #1617 and pull request #1618. Nothing else of the
  design or R1 to R129.

**The three SNOMED follow-ups are done (2026-12-23), by the other agent's report.** The note on the server is corrected; a dev smoke made 60 lookups through the
rule, all 200; the deployed MCP app is the commit read. The app's term line is not in its
log (kept 90 days), by the default filter and not by choice. Read by the agent after: a
failed lookup does write the address, term included.

- **Checked by the other agent, and it does:** the `dependencies` table of that Application
  Insights component holds 4,122 records with the term in the address, since 2026-09-25,
  kept 90 days.
- **Ruled (R130 to R132):** search terms are clinical text and stay out of logs; the MCP
  app sends them in a body, fixed now by the other agent, apart from Milestone 40; the
  records already kept are deleted once the fix is deployed, and the nginx log ages out.
- **The fix stopped at its comparison, and the cause is found:** the app sends `active=true`,
  a name Snowstorm ignores, so today's searches without a tag return inactive concepts. A
  `POST` with no `activeFilter` gives the same bytes as today's `GET` (measured, four cases).
- **R131's fix is released** as `v2026.12.1` (`ff2fefaa`), deployed; the agent read the
  released source and it is as ruled.
- **Verified on dev by the other agent:** 61 searches by `POST`, all 200, and no term in new
  `dependencies` records or nginx lines.
- **R132's deletion is submitted and pending:** 4,123 dependency records and 22 warning
  traces (not 2). Owed: the counts after, expected 0 and 0.
- **Open, the other agent's:** R133's change, which it holds until the purges complete.
- **Done while the purges are pending:** the sentence count is corrected from 382 to 412 in
  `names.md`, `audit.md` and the design's parts 09 and 10 (counted again: 382 `S` rows, 30
  `A` rows).
- **The uncounted facts beside seven rulings are found, on the owner's word** (the last
  section of `design-rulings.md`). No fixture node is read by nothing
  (R53); no `computed` node reads a text input (R62); 31 never asks again after an empty
  reply (R51); six of nine hand-wired classifiers move, two are undecided (R118). **One
  finding reaches two rulings:** the model service allows no underscore in an agent's name,
  so the snake_case catalogue names of R56 and R82 cannot be deployed names. Two questions
  are put to the owner. Ruled on the first: R134, the entry gains a member for the deployed
  name and the catalogue names keep underscores. Ruled on the second: R135, a classifier stays a node
  when its macro's marker sits in a snippet; six of the nine move and three stay. Still open:
  R60 (needs the production store) and R80.
- **R80 is measured and closed by R136:** `example-nested-note` gets 16 and 16 (first 8 and
  6, changed by the owner the same day), about 850 steps of 10,000 with 31's publisher; checked once more at 32.
  **R60 is the last of the seven,** waiting on a count from the production store.
- **The 32 design's limits were re-read on the owner's word, and a gap was ruled** (R137 to
  R140): 31's three publish estimates carry over; publish counts every call the run counts;
  each request of a `retrieve` is one call; whatever has a row is one instance. Written into
  the design's part 05 § 2.1 and part 04 § 11.4. R136's values are 16 and 16, written as
  `stop.max`.
- **Ruled (R133):** the app then filters out inactive concepts, as its own change and
  release after R131's, with one fictional consult read on dev before and after.

**Six more rulings on 2026-12-23 (R141 to R146),** each as recommended, after the owner asked
what could be answered now (`design-rulings.md`, last section): the MCP app stays through
Milestone 40; the rewriter writes `\r\n`; the `label` rewrite is its own step; step 56
writes a notice for every `if`; the report and hand edits are kept as at 31; nothing is
posted until a fictional package is written at 32. Found on the way: the macro round is held,
not open, and E88 and E91 were already ruled; both rows are marked in part 10. Next round,
after reading: E6, E16, E27, E49, E62, E76, E77, E87, E90 and #1617.

**Eight more rulings the same day (R147 to R154),** each as recommended: the printed form of
the new operations, the template dialect's version, the note on calls in flight, the
transcript node's id, `keywords.json` and its members, `WorkflowPackages/Current` by addition
only, the snapshot's rules, and a key on the SNOMED server, done now instead of in
Milestone 43 (#1617). The key is the other agent's work and is not done. Left of the plan
matters: E77, E76, E18, E26.

**The rerun comparison's five open points are ruled (R155 to R159),** each as recommended:
seven `reason` values, outcomes on the new job's rows, the verdict's derivation, an outcome
for a leaf expected `false` that does not count, and `rerunOfJobId`. A message on R154 for
the other agent was given to the owner to forward.

**R141 to R159 are written into the design's parts** (2026-12-23, on the owner's word): parts
01, 02, 03, 04, 05, 06, 08 and 09, each beside the passage that said "not ruled". R146, on
posting, has no place in the design.

**The four checks owed from the review are made** (2026-12-23; `design-rulings.md`, last
section). What each Azure service keeps is read (nothing, 24 hours, 24 hours, and 24 hours
with a 48-hour input log). The five deployed agent names are read and R134 answers that
finding. The old pins and the refused job's file are confirmed as gaps. Three questions were
put to the owner.

**Those three questions are ruled (R160 to R162),** each as recommended, and written into
parts 04, 08 and 09: 24 hours at a service is acceptable with `loggingOptOut` and a delete
after each result; the switch records the pins it moves; a refused job's file is deleted at
the refusal, with a daily sweep behind it.

**The revised design parts were read through** (2026-12-23). Five readers each read one or
two parts against R1 to R162; the agent checked each finding against the text before changing
it. About 110 stale passages are corrected in parts 01 to 09, `index.md`, `CONVENTIONS.md`
and part 10's opening: counts made on 2026-12-23 that parts still called "not counted", R82's
check (answered by R134), the services' retention (R160), the `bulk-load` route (called, not
only read), R89's correction, R110's limit on the `ocr: false` way out, and today's rulings
where an older passage still said "not ruled". **Left as found:** three "not ruled" body
items of part 08 and three of part 09 that their last sections do not list again; nine
passages the readers marked unsure; and places where a ruling is stated in one part and
only absent, not contradicted, in another. Also found: four of the 95 decisions are left,
not three, since E86 is ruled in part. `clinician-sentences.md` is not read through yet.

**E86 is closed by R163** (2026-12-23), as recommended: the heading node is `<loop id>_text`,
carries the loop's `if`, is reported by one notice each, and is built in the renames plan.
Three of the 95 decisions are left: E18, E26 and E76.

**R164 (2026-12-23), as recommended:** `kind` in `keywords.json` gains `mark`, for
`x-patientData`, which changes no type. It amends R151 and is written into parts 01 and 02.

**`clinician-sentences.md` is read through** (2026-12-23), by the agent, against R1 to R164.
No draft contradicts a ruling. Three rows are added for rulings made after the drafts: two
files for one single input (R111), and the rerun's verdict and its seven reasons (R155 to
R157). Two statements about counts are corrected: the file's note on `names.md`, and the
README's "43 new", which was 44 rows and is now 47. Still drafts only, ruled in slice 6.

**Six points the read-through found unlisted are ruled (R165 to R170),** each as recommended,
and written into parts 08 and 09: the locale in `runFacts`, who reads the log, the class of
a list of objects, no placeholder between plans, step 40 in slice 3, and
`Operator/RepublishPackages`.

**The passages the readers were unsure of are tightened** (2026-12-23): eight loose wordings
in parts 02, 03 and 09, and four rulings that part 08 did not carry (R42 and R43, R46, R138
to R140, R148 with R151). The last one, "Not read: 31's code for its republish
path", was then read on the owner's asking: 31 built the re-render check and no republish
path, so R59's door is new code (`design-rulings.md`, "31's republish path").

**R171 (2026-12-23), as recommended:** the scaffold plan also makes
`rerender-workflow-packages-v32.cs`. Found by checking the plan: of 31's four scripts it
copied one and named the re-render script nowhere. The plan's list of revisions owed has
the line.

**Task 10 of the scaffold plan is rewritten for R171** (2026-12-23, on the owner's word): the
script among its files, the three tests of 31's script kept in Task 7's copy with a fourth
on the stamp it reads, a run over one published 32 version, and a line in Verification.
Read for it: 31's tests of the script are in `tests/V31Publish/ScriptsTests.cs`, which Task 7
copies. **The agent first said the copied tests would fail for want of the file; that was
wrong.** The renaming rule never changes a lowercase `v31` inside a string, so the copied
tests would have passed while reading 31's scripts. Fixed in the plan: Task 7 copies that
file in part and searches the whole copy for `v31`; Task 10 adds the script tests by hand
with a test that the 32 scripts name no 31 target. Also read: the script compares a stamp
with `PublishedStamp.SpecVersion` (line 225), which becomes 32 by the namespace rename. The rest of the plan's
list of revisions owed is unchanged.

**Counted for the scaffold's renaming rule** (2026-12-23): the nine test folders and the one
test file Task 7 copies hold 117 lines with a lowercase `v31`, in 26 files. Nearly all name
a contract folder (`"v31"`, `v31/conformance/...`, `agents/v31`), a script, or an activity
(`deliver-v31`). The two V31 source folders hold about 35 more. The rule as written reaches
none of them. **Ruled, R172:** the rule gains the whole token `v31` and the bare
word `V31`; Tasks 5, 7 and 10 are rewritten for it.

**Seventeenth save (2026-12-23).** Committed and pushed before it, oldest first: `e2d539e3`,
`e52653dc`, `763a64e9`, `8d114bac`, `c8b07beb`, `5e9d1f42`. The rulings run to R172.

- **Done since the sixteenth save:** R130 to R172; the four checks owed from the review; the
  read-through of the nine design parts and of `clinician-sentences.md`, with what they
  found corrected; the scaffold plan's Tasks 5, 7 and 10 rewritten (R171, R172).
- **Of the 95 decisions three are left:** E18 and E26 wait on building, E76 is a list for
  slice 5's plan. No question waits on the owner.
- **Waiting on the owner:** forwarding the message on the SNOMED key (R154); the word to
  start the fictional package at 32, which R146 puts before any posting; R129 whenever the
  owner wishes.
- **Waiting on the other agent:** the two purge counts; R133's change and its re-measure;
  the count for R60; the key on the SNOMED server once the message is forwarded; after the
  next real referral, that it is gone from the intake mailbox within about eight days.
- **Offered, not ordered:** sorting part 10's plan items (about 62) and its things to measure
  or check (about 46 not marked done) into "answered since", "can be ruled now" and "needs
  building". Those two counts are by the rows' marks and are approximate.
- **Still owed by the agent:** the extraction check on later days; R136 checked again when
  `example-nested-note` is rewritten at 32; the four points not checked under R160, before
  slices 1 and 2 build.
- **Unchanged:** the scaffold plan's other stale points wait for its one revision, which
  also waits on `factoryctl` 0.3.0. Nothing of the design or the rulings is posted except
  #1485's move, #1617 and pull request #1618. #1617 itself does not yet say R154.

**The register's plan items and checks are sorted** (2026-12-24, on the owner's word;
`register-sort.md`). Of the 62 plan items: 4 answered since, 28 that can be put to the owner
now (most are names in the record), 18 a plan's own detail, 6 sentences for slice 6, 2
waiting on a measurement, 4 for a later milestone. Of the 54 checks: 10 done, 16 the agent
can make now, 5 that need the production store, 8 that need a model, 12 that need building,
1 a question, 2 later. Five rows of part 10 are marked. Nothing is ruled, and no row's
source is read yet.

**The 16 checks are made** (2026-12-24, on the owner's word; `register-sort.md`, last
section), with K1a. All are facts, none a ruling. Three used one fictional call each to an
Azure service; two were read by subagents (the law, and Microsoft's pages). Each row of part
10 carries its result. Raised by them: one fixture node read only by a per-item-gated node
(N31); account closure must delete the 32 log (N43); the detector used in the trials is in
Canada East (N15). #1547's body is copied into `gates.md`. The parts carry them too: on the owner's word each
result was written beside the passage that said "not checked", 27 passages in parts 01 to 05
and 07 to 09.

**The record's names are ruled** (2026-12-24; `design-rulings.md`, R173 to R181). The first of
three rounds on the 28 plan items: K5 and K21 to K28, nine questions holding 34 points, all
ruled as recommended, after 31's record design and row code were read. Rows are regrouped
(`title`, `dependsOn`); `binding` leaves the row; `skipReason` gains `nothing_to_run`; the
derived gate is a decision with the site `needed`; per-leaf entries are `leaves`; three new
origins (`file`, `email_body`, `default`); the extraction row has its key, section and
members. Written into parts 04, 05 and 08 and marked on nine rows of part 10. Left open by
them: the values of `pages[].read`, the new limits' names, the origin of a rerun's inputs.
Next: round two (the single decisions) and round three (line endings and migration), each
after its source is read.

**The single decisions are ruled** (2026-12-24; `design-rulings.md`, R182 to R196). The second
round: K1, K3, K6, K8, K11, K14, K30 to K32, K33a, K34, K37, K42, K43 and K55, fifteen
questions, all ruled as recommended. Three subagents read 31's code first (delivery and the
PDF; the runner, the record's values, tests and ids; the catalogue, the formatter and the
limits). Changed by them: the plain-text form is not hashed in Milestone 40 (one stage out of
ruling 4 of `review-delivery.md`); publish refuses a folder listing both `email` and `pdf`;
a failed 32 job tells an email sender; an agent entry gains `mediaTypes`; the seed goes to
Milestone 43. The note under R181 is corrected: the record does hold a file's media type.
Written beside 32 passages in parts 01 to 09 and marked on fifteen rows of part 10. Four of
the 28 plan items remain, for round three: K48, K49, K50 and K53.

**Line endings and the migration's checks are ruled** (2026-12-24; `design-rulings.md`, R197
to R200). The third round: K48, K49, K50 and K53, four questions holding 14 points, all
ruled as recommended, after the agent read 31's joins and counted the fixtures' literals.
The renames plan has two stages, each with its own proof; a literal holds `\r\n` only, in a
rule and in a template; every array of lines and a loop's `.content` are joined with
`\r\n`; each fixture holds its one snapshot. Found on the way: 31 joins a `description` and
a loop's items too, and two fixture bodies write `\n` in a template literal. **All 28 plan
items that could be put to the owner are now ruled** (R173 to R200). Left of the register:
N41, the `follow_up` per-item case, and what waits on a model, the production store or
building (`register-sort.md`).

**N41 and the `follow_up` case are ruled** (2026-12-24; `design-rulings.md`, R201 and R202).
A change with no migration step is checked once for all packages, or as a line of a fixed
reading list that the agent marks for each package's run; a `wrong` line that no hand edit
mends makes the entry `ask the owner`. `follow_up` needed no new rule, and the count's label
for it was wrong; the case showed R15 and R115 meeting, and a folder loop's condition may now
read `item.id`. **Nothing of the register is left for the owner to rule today.** What is
left waits on a model trial, the production store, or building.

**R160's four unchecked points are checked** (2026-12-24; `design-rulings.md`, the section
after R162). Facts only. The engine deletes no service result today, and the SDK it pins
has the call. `prebuilt-layout` calls no Azure OpenAI model as configured. Content
Understanding keeps the input, the intermediates and the result for up to 24 hours;
`Delete Result` answered 204 on one fictional result and the result then read 404. The
`loggingOptOut` default is disputed between Microsoft's pages and does not matter, since
R160 has the engine write it out. Found beside them: `processingLocation` is chosen for
each request, a line for slice 1's plan. One fictional analysis was made and its result
deleted; nothing else was changed on Azure.

**The provenance contract for 32 is ruled** (2026-12-24; `design-rulings.md`, R203), which
closes E76. One contract version: storage 13 and one new number in each hash list (8, 5 and
8), in the versions file's `preview` block and changing in place until the production
switch; a storage 13 section written in full; each slice's plan writes its part; one
release before the switch. Two of the 95 decisions are left, E18 and E26, and both wait on
building.

**R182 and R183 are written where they were owed** (2026-12-24): `triage.md` puts the
narrowing mechanism in slice 1, and part 01 § 17.1 lists `mediaTypes` as a member of an
agent entry, which now has nine members of its own; part 04's table follows.

**A fourth round is ruled** (2026-12-24; `design-rulings.md`, R204 to R211): the small
points R173 to R203 left open, eight questions, all as recommended. **R204 is not small:**
the converter's service processes a file anywhere in the world unless the request says
otherwise, so the engine writes `processingLocation=geography` on every request, a fourth
condition under R160. Measured: `geography` is accepted in Canada Central. Every converter
trial so far left it out; the files were fictional. Also ruled: the extraction row's last
names, the limits' names and `jobCalls`, the origin `rerun`, `item.title` and `item.value`
in a folder loop's condition, steps 59a and 59b, the locale's own plan in slice 1, and
`composer-gates` with the `changes` member. Owed: `prebuilt-read` checked for the same
setting before slice 1 builds. Three fictional analyses were made on Azure and the one
result deleted.

**`prebuilt-read` is checked** (2026-12-24; `design-rulings.md`, the note after R211).
Document Intelligence has no `processingLocation`: it processes and stores in the region of
the resource, by Microsoft's page, and its analyze operation takes no parameter that names
a place. So the OCR route needs no fourth condition. Not checked: the region of
production's OCR resource. Read only.

**The day's "not checked" and "not done" lists are gone through** (2026-12-24;
`design-rulings.md`, its last section). A subagent read all 127 inserts back against
R173 to R211: none wrong in substance, twelve corrected for wording or form, and about
forty passages that still showed the old state marked. Two subagents read 31's code for
fifteen unchecked facts. **One fact given to the owner was wrong:** a rerun of a 31 job
records its inputs as `typed`, not as `document` with `kind: "rerun"`; R207 was ruled on
it. Others that bear on a ruling: 31's `resolve.json` holds format hashes for flow nodes
(R174); `composer-gates` needs its hand edits and cannot be made to block by an input
alone (R211); the publish report has no member for a note (R186); a preview job would be
stamped with 31's contract version (R203). `Delete Analyze Result` answered 204 on one
fictional result. Not doable by the agent: the Help page's sentence, the region of
production's OCR resource, and proof that a delete removes the input file.

**Five points from those checks are ruled** (2026-12-24; `design-rulings.md`, R212 to
R217), all as recommended. R207 is withdrawn: a rerun's inputs are recorded as 31 records
them, and no origin `rerun` exists. A flow node's row carries its two hashes (R174 changed
on that point). The once-on-dev run uses the fictional package of R146, which gets a
deliverable gated by a check an input decides (R211 changed). The publish report gains
`notes`. A preview job is stamped with 32's own contract version. The log shares storage
13, and the reading list has nine ids. Owed: the contract's own script checked for an
unreleased version, before the scaffold is revised.

**The SNOMED key's two open points are ruled** (2026-12-24; `design-rulings.md`, R218 and
R219), on the other agent's report, checked from outside with four read-only requests. The
same host serves a public SNOMED browser page that the key check would break; it is removed
when the check goes on, after a 14-day count of who requests it. Every path passed to
Snowstorm needs the key, Swagger and the API documentation included. The reply for the
other agent was given to the owner to forward. Nothing is changed on the server yet: R154
waits behind R133 and R132's purges. Owed by the agent once the check is on: four
requests from outside, each expected to answer 401 or 404.

**R133 is started** (2026-12-24, the owner; `design-rulings.md`, R220), on the other agent's
report: R132's data is gone (4,123 to 0, 22 to 0) though Azure still shows both purges
pending, and the browser page is not in real use (one address of 149 called the API through
it). The `57.131` reader in the server's log is the planning agent's own machine. R154 stays
queued after R133. Waiting on the other agent: R133's time-out measurement and release.

**R133's first step is measured, and 32 follows it** (2026-12-24; `design-rulings.md`,
R221). The other agent's time-out did not repeat; a search by term alone returned 5 to 8
retired concepts in its top 10 without `activeFilter` and none with it. The planning agent
reproduced the counts from outside with eight read-only requests. **R221:** at 32 the
SNOMED service's first request sends `activeFilter: true`. Found on the way: the host's
IPv6 address does not answer, which may explain the time-out of 23 December; a message for
the other agent was given to the owner. The pull request for R133 is being made.

**R133 is done** (2026-12-24, the other agent's report; `design-rulings.md`, the note
after R221): merged as `ba96b48`, released as `v2026.12.2`. One fictional consult on each
side: retired concepts looked up 4 before and 0 after. Next for the other agent is R154,
with R218 and R219. Once the key check is on, the planning agent can no longer read the
SNOMED server, since it is not given the key; its four checks from outside expect a refusal.

**R154 is started** (2026-12-24, the owner). The other agent writes the MCP app's change
first; merging, the release and turning the check on are each on the owner's word. Owed by
the planning agent when the check is on: the four requests from outside. Still to check:
how a service's catalogue entry writes a request's fixed argument, for R221.

**The SNOMED host answers over IPv6, and R154 is prepared** (2026-12-24, the other agent;
checked from outside for IPv6: ten requests, five over each family, all 200). The key check
is not on. The header is `X-Snowstorm-Key`; the key is in a root-only file on the server
and in a key vault; the app's change is pull request 7. The four requests owed when the
check goes on are now eight, four over each family.

**The SNOMED key check is on** (2026-12-24 about 22:11 UTC, the other agent; R154, R218
and R219 done). Checked from outside: ten requests without the key, five over each family,
all 401, and a made-up key 401. The planning agent can no longer read the server. **R222**
(the owner, through the other agent, and confirmed the same day): the browser page has a switch, off by
default; on, every request needs the key or a sign-in.

**Loose ends closed** (2026-12-24, on the owner's word; `design-rulings.md`, "Loose ends
closed"). #1617 is commented and closed. The extraction check's third day gave the same
hashes on both services, with `processingLocation=geography` on the converter's. The
contract repository does not refuse an unreleased version, so R216 stands; two lines for
the scaffold's revision are noted. A service entry has no place for a fixed argument, so
R221's `activeFilter` needs a ruling on where it is written. The key vault role is kept;
the Help page's words go to the other agent; the time-out of 23 December is closed as
likely IPv6.

**The Canadian licence terms are read** (2026-12-24, through a subagent; a reading, not
legal advice). They repeat clauses 2.7 and 2.2.4, so R154's reading stands. New from them:
use in Canada only, a yearly statement, sub-licences with a register and a notice, and an
upgrade to each new release within 180 days, which bears on P24's pinned edition. Three
points are put to the owner and not ruled.

**R223** (2026-12-24): a request in a service entry gains `body`, the fixed members of that
request's body; the SNOMED entry writes `activeFilter: true` and the limit of five there.

**R224** (2026-12-24): the licence's 180 days. Both SNOMED agreements ask for an upgrade to
a new release within 180 days. P24 stands; the deployment's settings say which edition it
serves, a job whose package pinned another is refused at its start, and the owner runs the
bulk publish door at each move, at least twice a year. The days are the owner's to keep.

**R224's unchecked points are checked** (2026-12-24). The server holds the International
Edition of 2025-11-30, imported 2025-12-21 (read from the MCP app's public endpoint). The
International Edition is released monthly and the Canadian quarterly. **So the server is
about thirteen months behind, and on the agent's reading past the licence's 180 days.**
Put to the owner; loading a release is the other agent's work. A package is not a
"Licensee Product" by the agreement's definition, so the duty falls on the server.

**R225** (2026-12-24): the server is brought up to date now, by the other agent: a fictional
consult on dev, the import of the current International release, a second consult, and the
counts of what changed. Waiting on its report of the new version and date.

**R224's three open points are closed** (2026-12-24). The refusal's sentence is drafted in
`clinician-sentences.md` (48 new rows now); new sentences have no ids until built. The
setting's name is `Services__<entry name>__Edition`, with no default (R226).
The edition and its cadence were checked, which led to R225.

**R225's task is with the other agent** (2026-12-24, sent by the owner). Owed to the notes
when it reports: the new version and import date, the two consults' numbers, the list of
code systems, and the date for the next move.

**The server's update is put off one month** (2026-12-24; `design-rulings.md`, R227). The
other agent surveyed and imported nothing: one code system, the International Edition of
20251130, and no Canadian Edition. Its plan for the import is recorded. The owner updates
the server around **2027-01-24**, after looking at how everything works together. Held
state: "edition held at 2025-11-30". **For the next session: remind the owner of this date.**

**Two older points looked at again** (2026-12-24). R123 is done: pull request #1618 was
merged on 2026-12-23, and a line in `design-rulings.md` that still said "not merged" is
corrected. R129, the support mailbox with no retention rule, stays open as it is, by the
owner.

**Two reads of production came back from the other agent** (2026-12-24). Production's OCR
resource is in Canada Central. The store holds 182 package versions, 11 at 31; 4 accounts
and 3 pins; no package in use has a gate check. R60 and N24 are answered. N23, N25 and N28
still need the packages' content read; R60's question never reached the other agent and
is sent again with them.

**The content read came back** (2026-12-24). The public `general` and `test/general` are
the repository's fixtures by source hash, apart from the manifest's version. The third
package in use is an account's copy that differs in four files. 25 reads of a loop's
`.content` across the 11 versions at 31, one in each package in use; no read of a choice's
title. N23, N25 and N28 are answered, and the switch records one pin (R161).

**The 32 lookup is measured on the server** (2026-12-24, the other agent, with the key). The
second request returns five of five ids; `language` in the body filters; the pair takes a
median of 0.51 s warm and 2.1 to 6.6 s on a first pass, without the internet hop; a dated
path answers as `MAIN`. Raised and not ruled: which language the lookup asks for. The
other agent is also fixing `get_terminology_info`'s ignored `active=true`, on the owner's
word. It is merged (`00556db`) and released as `v2026.12.4`, read from the public endpoint.

**R132 is closed** (2026-12-25; `design-rulings.md`, R228). Both purges read "completed"
with counts 0 and 0. On the owner's word the nginx log was not left to age out: the other
agent removed all 516 lines holding `term=` or `ecl=`, without reading a term. Nothing of
R130 to R132 is left. The loose ends 12 to 15 are all closed. Still held: the server's
edition, to about 2027-01-24 (R227).

**R229 to R231** (2026-12-25). The lookup is English in Milestone 40, written as
`"language": ["en"]` in the entry's `body`; a French lookup waits for a Canadian Edition.
Five names: `keyHeader`, `deployedName`, `Services__<name>__Address`,
`Services__<name>__Key` and `Detectors__<name>__Address`. Two small rules: a fixed member
may not share a name with an argument, and a rerun on a retired edition is refused like
any other job.

**Work started on the owner's word of 2026-12-25** ("as well do these"). The extraction
check's fourth day agrees with the first three (six file-and-model pairs, four runs each,
one result each). The Help page on `main` still says "as plain text": the fix has not been
made. `factoryctl` 0.3.0 is installed on this machine (built 2026-12-21), so the wait named
in session 15 may be over. A subagent is writing the fictional package at 32 into
`fictional-package-32/`, with a list of every place the design did not tell it what to
write.

**R232 and R233** (2026-12-25). The reason `edition` is dropped from the comparison's
reasons, six remain, and its draft sentence is taken out. The gate's members in
`resolve.json` are named: `if`, and `gate { rule, readers }` with each reader's `needs`.

**The fictional package at 32 is written** (2026-12-25; `fictional-package-32/`), by a
subagent that had only the design: 41 package files, a README, and `FINDINGS.md`, saved by
the planning agent from its report. Every file parses. 18 findings: 3 that block (the
`health_findings` format, the `concept_list` format at 32, and what each starting agent
declares), 9 with two readings, 6 small. Five of the small ones (F14 to F18) are corrected in parts 01,
04 and 05 and in `CONVENTIONS.md`. The other 13 (F1 to F13) went to the owner as questions,
after their source was read, and are ruled: **R234 to R246**, all as recommended. Among
them: the `health_findings` file's members; a new format `concept_candidates` for the
lookup; what each starting agent declares (E30 was not really closed); a check may be built
from a plain value; the stored form is two spaces and the tables' member order; a test's
values are treated as real text is. The package itself is not yet changed for them.

**R247** (2026-12-25, on the owner's suggestion): `dag.mmd` is committed for every package
kept in git; the formatter writes it and the check script refuses a stale one. On the
owner's word two subagents are at work: one brings the fictional package in line with
R234 to R246, the other reads back every insert since commit `58b07459`.

**The second read-back is in and applied** (2026-12-25). 140 changed passages read against
R173 to R246: 131 clean. Three faults of substance (a wrong date, two dropped points of
R234, and step 29a still called "not ruled"), two misplaced notes, three of form, and
eleven passages left behind; all are corrected. R242, R243, R245 and R246 had no passage in
the parts at all and now have one. R247 is written into parts 01 and 03.

**The fictional package is in line with R234 to R246** (2026-12-25, a subagent; every file
parses). Changed: the lookup returns `concept_candidates`, the member order follows part 01's
tables, the test's strings use plain line breaks with the span's offset recounted, and both
deliverables are pinned by text composed by hand, which no engine checked. Its README lists
twelve things still guessed. For R238, four examples in part 01 were reordered to match their
tables (`using` after `format` in §§ 7.2, 7.6 and 7.7; `prompt` after `question` in § 12.1).
**R248:** the member order does not reach inside a format file; the package's three format
files are back in the usual schema order.

**R249** (2026-12-25): the 32 catalogue refuses an agent with tools from the end of slice 2,
not slice 6, as the last step of the plan that replaces the four concept nodes. An entry
gets no member for tools. The owner asked to be sure that in the end no agent has tools;
31 keeps its own until it is retired (R141).

**The scaffold plan is revised, and the runbook and the index are written** (2026-12-25, on
the owner's word; factoryctl 0.3.0 is installed here). `plan-01-scaffold.md` is area 00:
its stale list is worked in, the old Task 1 is gone, and a table at its end lists each
revision with its source. `package-format-v32/BUILD-RUNBOOK.md` is factoryctl's skeleton
with the build's names, four areas, the three verification commands and the project's
rules; `package-format-v32/index.md` says what 32 is and what the scaffold changes.
`factoryctl-m40.toml` is a proposal for the build's config. **Three of session 15's rulings
no longer fit factoryctl 0.3.0** (2, 10 and 13: the session copying the plan, and the
approval as the owner's comment): 0.3.0 approves a plan with `factoryctl add plan`, from
`main`, by its hash. Ruled: they give way to it (`design-rulings.md`, R251). Also for the owner: 0.3.0 runs one build per server
and the test build is installed here; each submodule has a `.github/` folder, which the
tamper check may refuse (`factoryctl doctor` shows it); `tests.yml` needs `m40-build`.

**The two model trials are run** (2026-12-25, on the owner's word; `model-trials.md`). On the
stand-in model and the eight fictional notes: 416 drafting calls for the numbered marker and
the marker sentences, 292 classifier calls for 32's `judgement`. The marker held (400 of 400
outside one scenario built to conflict). The classifier's `null` held (84 of 84). Three
things found: a quote that crosses Markdown bold is not found, because `quote` is
`plaintext` and its description says "no markup"; a quoted node reading two unlabelled texts
names the wrong source for half its quotes; and `ordered: true` against the places asked
fails on every run. Scripts and replies are in `/home/factory/Projects/M40/scratch-trials/`,
outside the repository. Azure: fictional text only was sent, with `store: false`.
Ruled after them: R252 (the quote's own description), R253 (a publish note for a quoted
node with two texts), R254 (the two marker sentences), R255 (no check for the order trap).

**The milestone's size is measured** (2026-12-25, on the owner's word; `milestone-size.md`).
Milestone 39 as built: 21 areas, 25 pull requests, 15 days, 1,399 commits, 256,358 lines
added. Milestone 40 as designed: a design 1.46 times 31's, and a proposed list of 21 plans
against 31's 15 that were not fix rounds. So about one and a half times, by two rough
measures; no time is estimated. Two things have no user: the five groups of new rules for
functions, and `reduce`. Ruled: four of the five groups move out and are refused inside a
function (R256; the fifth, gates across a call, has to stay); `reduce` stays (R257); the 21
plans are the working order (R258). The other agent then read production's store, read-only:
none of its 182 versions defines a function or has a `call`.

**Three points left by R253 and R254 are ruled** (2026-12-25): `resolve.json` shows
`prompt.markers` as written (R259); an agent node's row gains `markerSentence` (R260); the
note for a quoted node with several texts is `several_texts` with its reads as `reasons`
(R261). K35 is closed.

**Three checks made on the owner's question of what can be checked now** (2026-12-25; no
ruling). The extraction check's fourth day (R89, 13:37 UTC, 3.5 days after the first): all
six file-and-model pairs gave the hash of every earlier run, five runs each. The saved
replies of the marker trial were searched for a macro's own text: no reply wrote a
telephone number, and no reply on a note that says nothing of bone health wrote of it.
`ApiMock` was read: every body it serves can be set by a test, except a row's text, which
is tied to `Fixtures31`.

**R262 to R265** (2026-12-25): the provenance version `v2027.01.1` is kept; the extraction
check runs once each session; the two licence points go to Infoway in one message the
owner sends; the build waits for factoryctl 0.4.0. The config proposal gained the three
sections it lacked (`[notify]`, `[doctor]`, `[paths]`). Two measurements were started on
the owner's word: the converter's output for each element of a Word file (for E18), and
the question after or before the body on 40 new fictional notes.

**Both measurements are back** (2026-12-25). The Word file: `docx-measurement.md`; it is a
comparison only, since at 32 the engine reads a Word file itself. E18 is put to the owner in
four questions, with the config's seven; none is answered yet. The question's place: 79 of
80 pairs the same after and before, so no difference is shown (`model-trials.md`).

**R266 to R270** (2026-12-25): the config's values (accounts, aliases, session account, 8
sessions, 30 minutes, ntfy); and E18, what the converter writes for each element of a Word
file, with tracked deletions and comments left out and counted. One of the 95 decisions is
left, E26.

**R271 to R276** (2026-12-25): the three refusal sentences of R256; no milestone named
for lifting them, with one issue to draft; no new bound on list operations (E26, the last
of the 95 decisions); no engine rule for a source that contradicts itself.

**R277 to R289** (2026-12-25): the shapes left to plans: `requires.models` and the
features list, the stand-in's entry, gates and the placement list in `resolve.json`,
`units`, the log's entries, storage and download, and how a copy is hashed and recorded.
K9, K10, K20, K29, K33b, K33c, K36, K39 and K41 are closed. #1485 was found already in
Milestone 44.

**R290** (2026-12-25, the owner's own): parts and snippets are recorded as macros are;
`units` lists every placement, placed or not, with `placed`. It changes R283.

**Six reads** (2026-12-25, after the commit `60f284e5`): the catalogue files' tags, the
stand-in's model string, how a note is shown, a list's length, the canonical form, the
session account's access. Two faults in part 08 § 12.4 corrected.

**R291 to R297** (2026-12-25): R290 on deliverables' and `rendered` nodes' rows; the
extraction row's three new counts; where a picture and a floating box go; content
controls; a hand selection on Create is a partial copy; the timing's 10 MB list; the
stand-in's `identity.version`.

**Four more reads, and R298 to R301** (2026-12-25, after the commit `426215ef`): a snippet
placed twice in one body is decided once; a table whose cell holds more than one line is a
grid table; a check box is written from its state; every hand selection is a partial copy
(changes R288).

**N13 is measured** (2026-12-25, `textlayer-measurement.md`): on eight fictional PDFs every
word matched by position; the service misread three things in a way that changes the
meaning, so P23 is needed and holds.

**R302 to R306** (2026-12-25): the order and joining of the text layer's words, formulas
from the text layer, a broken word left as it is, and `textLayerDiffers` as one number.

**The renames plan is drafted** (2026-12-25, after the commit `b678707c`; ordered by the
owner): 306 lines, twelve tasks, in a scratch folder outside the repository while an
independent check reads it. **R307 to R315** rule the nine points the draft raised: where
steps 4, 5a and 37a go, the agents' renames, stage 2's wider list, R195's spellings, hashes
under the name map, the record keeping 31's names, and one pull request for both stages.

**The draft was checked by an independent reader** (2026-12-25): twenty findings, six
high. **R316 to R322** rule the seven that needed the owner: every loop row's `outputHash`
in stage 2's list, step 25 moved to slice 2, step 28 split, `documentVersion` 2, the
report's `names` list, only 31's values accepted, and the built-in formats' titles.

**The renames plan is in the folder** (2026-12-25): `plan-02-renames.md`, 306 lines, eight
tasks, revised for all twenty findings. It is not approved. Three stale places in part 09
are corrected: the heading node's id in § 6.2, the derived members in § 5, and a note on
the loop counts in § 4.3.

**The plan's own decisions are rulings, R323 to R333** (2026-12-25, on the owner's word
"Rule all of these, as much as possible"). Two reads were made first, of 31's code and of
the fixtures' loops. They closed five of the plan's unverified points, corrected R163's
count (41 loops, not 40), added eighteen files to the plan's lists, and found three points
that are not ruled: the publish notes that change with step 10, the body hashes that change
at stage 2, and ten sentences whose rule is gone. **R334 to R339** rule those and three smaller
points: the notes join stage 1's list, the body hashes are stage 2's eighth entry, the ten
sentences are removed, `bindings` keeps `via`, the reader stays string-based, and notices
are drafts for slice 6.

**The line-ending plan (area 02) is drafted** (2026-12-25, on the owner's word), in
`/home/factory/Projects/M40/scratch-plans/plan-03-line-endings.md`: six tasks. **R340 to
R347** rule its eight open points: the comparison with 31 kept for this one area, `* -text`
on golden folders, packages in git left as `\n`, trailing white space trimmed as today,
`\r\n` in the engine's own text and in `dag.mmd`, the pattern rule, and the unnumbered
final write. **The draft was checked by an independent reader:** fifteen findings, six
high. **R348 to R355** rule the eight points that needed the owner; the rest are corrections.
**The plan is in the folder:**
`plan-03-line-endings.md`, 308 lines, six tasks, not approved. Counted beside it: in the
fixtures' JSON files one string holds a line break (a snapshot's signature), and no line
of an array does. **R356 to R358** rule the three points the revision left: such a line
is split, a file over a byte bound is a hand edit, and the two guards of 31's contract
change.

**Markdig, Scriban and Mermaid were tested on `\r\n` text** (2026-12-25, on the owner's word;
`lineending-libraries-measurement.md`): the same result as for `\n` from each. Not run: 31's
own template context, the PDF and Word writers, Durable history and Table Storage.

**The plan for area 03 is drafted** (2026-12-25, on the owner's word), in
`/home/factory/Projects/M40/scratch-plans/plan-04-files-and-converter.md`: seven tasks. Area 03
is file inputs, `mediaTypes` and the narrowing of a named format; the converter is area 04.
**R359 to R367** rule its nine open points: the area's scope, where `entry.default` and
`email_body` go (area 05), a plan of their own for transcripts and spreadsheets, the record's
first change, no sending of files to a model yet, `image` refused until EXIF removal is
measured, `extract` on a list refused, a file's `.value` readable, and one pull request.

**EXIF removal was measured** (2026-12-25, on the owner's word; `exif-measurement.md`):
Magick.NET removes everything and turns the picture upright, with a small loss on a JPEG;
own code that drops segments keeps the pixels bit for bit and leaves the picture on its
side; SkiaSharp does not apply the orientation; ExifLibNet leaves planted text; ImageSharp
does not build without a licence key. **The draft was checked by an independent reader:**
twenty findings, nine high. **R368 to R372** rule the five points that needed the owner: a
rerun with a file refused, Create blocking Start on a file input, OCR off for one input in
the shared extractor, Magick.NET for EXIF removal, and images built with transcripts and
spreadsheets. **The plan is in the folder:** `plan-04-file-inputs.md`, 333 lines, seven
tasks, not approved. **R373** rules the one point the revision left: `resolve.json` holds a narrowed
reference as written, with `propertyOrder` from the base format.

**The converter plan (area 04) is drafted** (2026-12-25, on the owner's word), in
`/home/factory/Projects/M40/scratch-plans/plan-05-converter.md`: eight tasks. **R374 to R385**
rule its twelve open points, among them: the official client library, the delete of results
for every version, the recordings made by the planning agent, and two pull requests (Word,
then the service). **The draft was checked by an independent reader:** thirty-three
findings, ten high. **R386 to R398** rule the thirteen points that needed the owner: raised
text, a table's header row, fields, symbol fonts, lists, headings by outline level, other
embedded content, headers still dropped, a minimal escape, a file error against a service
error, three text-layer cases, and stale recordings. **The two plans are in the folder:**
`plan-05-converter-word.md` (284 lines, five tasks) and `plan-06-converter-service.md` (294
lines, six tasks), not approved. **R399 to R401** rule the three points the revision left: an unmapped symbol is
counted in `dropped.symbols`, the origin's OCR member is filled on the Markdown route, and the
shared OCR client logs status and error code only.

**The sixteen recordings are made** (2026-12-25, on the owner's word; R380), in
`converter-recordings/`: each file sent twice, the two answers equal for all sixteen, ids
scrubbed. They showed: the service returns no character outside the Basic Multilingual
Plane; an image file's positions are in pixels; nothing says which page was read by OCR;
word confidences are low even on a perfect text layer; and 3 of 12 heading levels are
wrong, all after page one (R385 asks for this to come back). PdfPig exposes a letter's
rendering mode and a page's rotation. The service plan is corrected for these. **R402**
confirms R385: the service's heading level is kept, and the design says a level after page
one is not reliable.

**The plan for area 05 is drafted** (2026-12-25, on the owner's word), in
`/home/factory/Projects/M40/scratch-plans/plan-07-doors-and-extraction-rows.md`: nine tasks.
**R403 to R413** rule its eleven open points, among them: two pull requests (the record,
then the package and doors), Create showing a default, the `form_response` origin here,
snake_case for new origin values, and nothing for a file on Create. **The draft was checked
by an independent reader:** thirteen findings, three high. It found R404's ground false
(Create never sends `false` for an untouched boolean); the ruling stands on another ground,
and its note is corrected. **R414 to R418** rule the points that needed the owner: page
confidences in the shared OCR result, a rerun copying its files (changing R212 for a file),
a questionnaire file's origin, attachments the email door ignores, and a refusal past twenty
attachments. The owner asked what the other answers to R416 were, and kept it as ruled.
**The two plans are in the folder:** `plan-07-extraction-rows.md` (302 lines, six tasks) and
`plan-08-entry-and-doors.md` (265 lines, six tasks), not approved. **R419 to R423** rule the five points the revision left: the record names
of a form's two ids, the twenty-attachment refusal for 32 only, both kinds of signature
file, the shared storage list gaining 13, and the email reader passing on its resolved
package for every version.

**The locale plan (area 06) is drafted** (2026-12-25, on the owner's word), in
`/home/factory/Projects/M40/scratch-plans/plan-09-locale.md`: six tasks, one pull request.
Measured for it: no fixture's output changes when raised, since their one date pattern
gives the same bytes under `en-CA`. **R424 to R436** rule its thirteen open points, among
them: locale data as two files in the contract, all ten differing pattern letters served
from it, an account setting with a Profile card, nothing for numbers, and no new member in
`lock.json`. **The draft was checked by an independent reader,** who ran a script under
three machine settings: fourteen findings, four high. **R437 to R441** rule the five points
that needed the owner: twelve pattern letters (amending R425), the run mark without a run
spot, what `needs.locale` means, a notice for patterns whose output changes, and `%Z` and
`%s` refused. **The plan is in the folder:** `plan-09-locale.md`, 364 lines, six tasks, not
approved. **R442 and R443** rule the two points the revision left: an ordinary space in
`en-CA`'s time pattern, and `formatsInLocale` at the top level of `resolve.json`.

**The plan for transcripts, spreadsheets and images is drafted** (2026-12-25, on the owner's
word), in `/home/factory/Projects/M40/scratch-plans/plan-10-transcripts-spreadsheets-images.md`:
nine tasks. **R444 to R461** rule its eighteen open points, among them: three pull requests,
cue times in the shared speech-to-text result, what a spreadsheet cell becomes, what a
workbook is refused for, and a picture never sent to a model in Milestone 40. Two are
settled by measurement first: the CSV library (R451) and the pixel limit (R457).

**Both were measured** (2026-12-25): `csv-measurement.md`, and a new section of
`exif-measurement.md`. Only CsvHelper, with strict options, refuses every malformed form;
its version 34 is a new major with a new interface. Magick.NET needs about 10 MB for each
million pixels, reads a picture's size without decoding it, and gives other bytes when its
memory limit is too small. **The draft was checked by an independent reader:** twenty-six
findings, eleven high. **R462 to R475** rule the fourteen points: CsvHelper with strict
options, 50 million pixels with images cleaned one at a time, libse without SkiaSharp's
native files, leading zeros in a workbook, row caps as for typed rows (changing R455),
filtered sheets refused, the single-platform Magick.NET package (measured after the round:
the same bytes, 103 MB), and Create's drop for a transcript and a rows input. **The three plans are in the
folder:** `plan-10-transcripts.md` (264 lines, seven tasks), `plan-11-spreadsheets.md` (253
lines, five tasks) and `plan-12-images.md` (231 lines, four tasks), in that merge order, not
approved. **R476 to R478** rule the three points the revision left: JPEG quality fixed at
90, a rerun carrying over `uploadedSha256`, and comments, pictures and charts on a sheet left
unread. Every plan of slice 1 is now written: twelve plans, none approved.

**The plan for area 07, the catalogues and `using`, is drafted** (2026-12-25, on the owner's
word), in `/home/factory/Projects/M40/scratch-plans/plan-13-catalogues-and-using.md`: six
tasks. Counted for it: 120 agent nodes in the fixtures. **R479 to R492** rule its fourteen
open points, among them: named formats built here and the one `markdown` format as a second
pull request, the row's `binding` replaced by `model` now, the run asking the catalogue entry
where it once read `via`, and the entries keeping versions 48 and 1. **The draft was checked
by an independent reader:** fourteen findings, four high. It found the agent had described
steps 35 and 36 the wrong way round in R479 and R492; both are corrected in place. **R493 to
R497** rule the five points: the split follows the step numbers, a definition file for each
version of an agent, a publish note where the host's model differs, the stand-in entry's
values, and how step 35 names a format. The revision gave two plans; step 36's tasks and
the whole second plan were new, so **a second independent reader checked them:** twelve
findings, three high, among them that step 35 as drafted would make every loop fail publish.
**R498 to R502** rule the five points: how a worked-out type fits a named format, a list
named after what it holds (amending R497), the suffix for a taken name, a function's inline
format, and the definition file's name and hash form. **The two plans are in the folder:**
`plan-13-catalogues-and-using.md` (386 lines, nine tasks, two switches) and
`plan-14-formats-always-named.md` (228 lines, four tasks), not approved, with no unruled
point. Counted for R499: of the 46 shapes, 25 are `markdown_block_list`, 2 are
`plaintext_list`, and 19 are named after a holder.

**Two checks on the owner's word** (2026-12-26). The extraction check's fifth day (R89, R263;
00:24 UTC): all six file-and-model pairs gave the hash of every earlier run, five runs each.
R136's values counted again under 32's rules, on paper: `example-nested-note` with `max` 16
and 16 comes to 864 instances of 10,000 and 279 calls of 500. The publish itself is still
owed, once a 32 publisher exists.

**The plan for area 08, `retrieve` and `detect`, is drafted** (2026-12-26, on the owner's
word), in `/home/factory/Projects/M40/scratch-plans/plan-15-retrieve-and-detect.md`: seven
tasks. **R503 to R515** rule its thirteen open points, among them: two pull requests,
hand-written SNOMED replies with invented content, the detector's recordings made by the
planning agent, Canada East for the detector, no host list, and every redirect refused. **The
draft was checked by an independent reader:** nineteen findings, six high. **R516 to R524**
rule the nine points: the sentence rule written out as version 1, the per-leaf form of
`expect.reproducible` on the new kinds, `fail` on a failure or an empty answer for these
kinds, a concept's type from its full name, 30 seconds for a service request, the language
`en`, a wrong model version as a final failure, invented names and marked ids in the
recordings, and the size limit in code points. **The two plans are in the folder:**
`plan-15-retrieve.md` (318 lines, seven tasks) and `plan-16-detect.md` (344 lines, seven
tasks), not approved. **R525** rules the one point the revision left: R522's failure is an invalid
reply. **A message for
the other agent is written, not sent** (`message-terminology-reply-shape.md`, R504, R506).
Owed by the agent: the detector's recordings and its time (R505, R523).

**The plan for area 09, `quoted` and the evidence list, is drafted** (2026-12-26, on the
owner's word), in `/home/factory/Projects/M40/scratch-plans/plan-17-quoted-and-evidence.md`:
seven tasks. **R526 to R539** rule its fourteen open points, among them: step 37 here, the
`null` answer left to area 12, white space and NFC in the matching rule, own code for the
nearest passage, and `leaf` on an evidence entry. **The draft was checked by an independent
reader:** sixteen findings, five high. The draft could not work as written: the deployed
`judgement` agent has a strict two-member schema built in, and the engine sends no schema to
a bound agent. The check also found two faults in what the agent had put to the owner
(R532's "in the retry"; the claim under R538 and R539), corrected in place. **R540 to R546**
rule the seven points: a second version of the `judgement` definition, a start-up check of
the composed form, the nearest passage never sent to a model, a rendered read not a source,
`expect.reads` over every read, a quote within one leaf, and `extracted` refused. **The
plan is in the folder:** `plan-17-quoted-and-evidence.md`, 319 lines, seven tasks, not
approved. **R547 to R549** rule the three points the revision left: a quoting node's
prompt also ends with its schema (amending R486), one sentence in the agent's instructions
keeps `evidence` at `null`, and the answer stays a boolean in version 2. **Measured for
R548** on the stand-in, 288 fictional calls: `null` in 96 of 96 with the sentence, in none of
96 without it; a quoting judgement gave a list in 96 of 96, with 88 of 92 quotes found.

**The plan for area 10, the concept nodes replaced, is drafted** (2026-12-26, on the owner's
word), in `/home/factory/Projects/M40/scratch-plans/plan-18-concept-nodes.md`: eight tasks.
Counted for it: 22 concept nodes under eight names in five packages, not the four the notes
speak of. **R550 to R563** rule its fourteen open points, among them: the six other nodes
replaced the same way, area 11 built before area 10 (changing R258's order), two pull
requests, a second lookup by a list of ids, and `text_writer` version 48 leaving the 32
catalogue. **The independent check came back** with fifteen findings, six high; eight were
corrected with no ruling, and **R564 to R570** rule the other seven: the id lookup's answer
format, `text_writer`'s shortened instructions, the accepted gap between the two pull
requests, `""` for an unmatched concept's `type`, which detected findings become concepts,
a detected concept's `term`, and the real SNOMED ids already in the repository left as they
are. The message for the other agent gained a fifth point (a reply for 50 ids). **The plans are in
the folder:** `plan-18-concept-fields.md` (177 lines, four tasks) and
`plan-19-concept-nodes-replaced.md` (378 lines, six tasks), not approved; `terms_subset`
2.0.0 moved into the first. **R571 to R575** rule the five points the second left: `negative` and
`negative_possible` dropped, no concept without a SNOMED code, a code not held kept with no
id, several requests above the cap (noted in plan 15's D5), and `parallel` 4. Committed and
pushed as `45fe6b0a`. **A second independent read of plan 19** then gave twenty findings,
three high; sixteen are corrected with no ruling, and **R576 to R580** rule the rest: every
final concept node accepts an empty list, P28's rule is dropped for 32, publish counts one
call for the lookup by ids, R561 stays with a test over the hand-edit folders, and the
three blocks on the other agent come before approval. Both plans are revised in place for
it: plan 18 is 190 lines, plan 19 is 459 lines, six tasks. **R581 to R583** rule what that
revision left: an empty id list counts one call, the guard on a definition with `tools`
stays, and area 11's plan builds `onEmpty` on a `computed` node. Committed and pushed as
`d940690d`.

**The plan for area 11, the rule language, is drafted** (2026-12-26, on the owner's word), in
`/home/factory/Projects/M40/scratch-plans/plan-20-rule-language.md`: twelve tasks in two
parts. Counted for it: 133 rules in the fixtures, none using a list operation; 6 `computed`
leaves. Measured on a throwaway probe: 1,000 items nested twice in 376 ms. **R584 to R595**
rule its twelve points, among them: two pull requests (thirty plans), `first` and `last`
not nullable for typing, plan 19's propose assembly rewritten as two lists merged, `onEmpty`
on a `call` node too, and one time limit for `matches` in a rule. **The independent check came back:** Part A close, Part B not ready;
fifteen findings corrected with no ruling, and **R596 to R599** rule four: a file with `\n`
is not unformatted, a `reduce` over a list that can hold `null` is refused, the formatter
rewrites a lone break in every string, and a deliverable's `if` may not read text through
a list operation's item. **The plans are in the folder:** `plan-20-list-operations.md` (341
lines, seven tasks) and `plan-21-formatter.md` (284 lines, five tasks), not approved. Plan
19 was changed with them: its propose assembly is two lists merged (R586), and its
hand-written files are in the stored form. Part 03 states R591, R597 and R600. **R600 to
R603** rule what the revision left: three run-time cases, a native path as unformatted, the
derived-members step kept, and an unreadable file refused by its own sentence. Twenty-one
of thirty plans were then written. Committed and pushed as `8ac1edc7`.

**The plan for area 12, leaves and classifiers, is drafted** (2026-12-26, on the owner's
word), in `/home/factory/Projects/M40/scratch-plans/plan-22-leaves-and-classifiers.md`:
eleven tasks in two parts. Counted for it: 45 agent nodes with an object format and 59
leaves; 17 classifiers, 9 on `judgement`. **R604 to R618** rule its fifteen points, among
them: two pull requests (thirty-one plans), a kept leaf holds its value on a row, every
classifier has a `question` after its body, the words a model reads for `null`, and a trial
of those words on the stand-in (the owner's word given, R612). A message for the other
agent is written and not sent (`message-judgement-version-3.md`). **Measured for R611**, on
the stand-in, 288 fictional calls: `null` on 48 of 48 unsettled questions and on none of 96
settled ones; under today's words the same 48 all answered `false`. **The independent
check came back:** Part A close, Part B not ready; eighteen findings corrected with no
ruling, and **R619 to R623** rule five: version 3's instructions word for word, three reads
of an answer, the rewriter on a template's test, the formatter's claims counted under R606,
and one rule for an empty object on every agent node. **The plans are in the folder:**
`plan-22-leaves.md` (260 lines, five tasks) and `plan-23-classifiers-and-null.md` (345
lines, seven tasks), not approved. Plan 07's two lines on `leaves` are corrected (R605), and
part 04 § 7.4 states the condition on R610's join. **R624 to R626** rule what the revision
left: a placed `null` answer writes nothing, plan 19's choosing and proposing nodes accept
an empty result, and which forms a template may use on an answer. Twenty-three of
thirty-one plans were then written. Committed and pushed as `6d872782`.

**The plan for area 13, gates and the generated classifier, is drafted** (2026-12-26, on
the owner's word), in
`/home/factory/Projects/M40/scratch-plans/plan-24-gates-and-generated-classifier.md`:
fourteen tasks in three parts. The agent had called the area "the macros"; it is slice 4,
gates and the generated classifier, and the correction was told to the owner. Counted for
it: 55 flow nodes, 6 `if` wrappers all unwrapped, 58 `if`s for step 56 to judge, 39 macros
of which six move to a generated classifier. **R627 to R638** rule its twelve points, among
them: three pull requests (thirty-three plans), a gate that would wait on its own node
leaves that term out, and the macro's offer joined into its placement rule. **The
independent check came back:** not ready to cut. The reviewer's own deriver, run over all
25 fixtures, lost no value, but the rule table had holes outside them; twenty-nine findings
corrected with no ruling, and **R639 to R646** rule eight: when a generated classifier is
needed (amending R281), the own `if` decided first, the coarse rule for two more cases, a
wait on a flow node's state kept, step 56's normal form, a gate over the depth bound
refused, and flipped stub answers accepted. **The plans are in the folder:**
`plan-24-flow-node-if.md` (191 lines, four tasks), `plan-25-derived-gates.md` (400 lines,
five tasks, with a worked derivation on `edge-gated-leaf`) and
`plan-26-generated-classifier.md` (283 lines, five tasks), not approved. Part 05 § 7.8
states R639. **R647 to R649** rule what the revision left: the order in which gates are
fixed when a circle could form, the derived half kept out of `resolve.json`, and a
package's own test passing over an unnamed `needed` decision. Twenty-six of thirty-three
plans were then written. Committed and pushed as `a2eed688`.

**The plan for area 14, placements and markers, is drafted** (2026-12-26, on the owner's
word), in `/home/factory/Projects/M40/scratch-plans/plan-27-placements-and-markers.md`:
fourteen tasks in three parts. Counted for it: 43 placement tags for step 48, 15 nodes that
place a macro, 22 instructions with the old wording, each holding the macro's only marker.
**R650 to R661** rule its twelve points, among them: three pull requests (thirty-five
plans), R634 corrected (`parts` and `ordered`; the agent's error), the old wording line
becoming the marker alone, a fault of its own for a marker without its number, and a
72-call trial on the stand-in (the owner's word given, R658). **Measured for R653:** an
instruction that is the marker alone works, 24 of 24; one that says "If …; otherwise
nothing" loses its marker where its condition is false, 2 valid of 15. The agent first
told the owner that three migrated instructions have that wording; that was false (they
were hand-edited at 31), an independent reviewer found it, and the notes are corrected in
place. **The independent check came back:** not ready to cut; sixteen findings corrected
with no ruling, and **R662 to R664** rule three: two one-line Web changes so History says
nothing false, a wording line removed whole where a second marker stands, and the
"otherwise nothing" warning in step 49's notice with six files left to step 62. **The
plans are in the folder:** `plan-27-placement-forms.md` (198 lines, four tasks),
`plan-28-numbered-placements.md` (314 lines, five tasks) and `plan-29-marker-sentences.md`
(286 lines, five tasks), not approved. Plan 26 is corrected for R651 and R652, and part 08
§ 12's example is fixed. **R665 to R668** rule what the revision left: a marker with no
number gives one sentence, the publish note for a struct names the macro once, a marker for
a macro the node never places, and plan 26's placed-twice test moved to plan 28.
Twenty-nine of thirty-five plans were then written. Committed and pushed as `7f86acfb`.

**The plan for area 15, the record, kept values and reruns, is drafted** (2026-12-26, on
the owner's word), in
`/home/factory/Projects/M40/scratch-plans/plan-30-record-kept-values-and-reruns.md`: twelve
tasks in three parts. Thirteen items carried by earlier plans were checked and hold.
Counted for it: 101 `label`s, 349 flag members and 99 statuses change in six record
goldens; 77 fixture inputs, 24 of them a single closed value. **R669 to R682** rule its
fourteen points, among them: three pull requests (thirty-seven plans), an alias table in
the Web's row reader, a single closed value kept in `whole` (not `leaf`, which names a
path elsewhere), `rerunOfJobId` accepted at the Api, and what "the same engine version"
means. **The independent check came back:** not ready to cut. Its gravest finding: three
of the engine's own log lines write hashes of replies and small values for every job, in
31's frozen code and so in 32's copy, against what part 08 said. The owner asked how this
clashed with earlier rulings, had the logging filter checked (it works on paper, at the
cost of four log lines), and ruled **R683**: the lines stay for 31 on the condition that no
real patient data is processed while a 31 job can still start; 32's copies lose the hashes.
**R684 to R694** rule the other eleven, among them: a row skipped the same way on both
sides matches, a rendered row's `inputHash` becomes a hash of what it read, the verdict is
stamped at the seal, and four History views may change. Part 08 §§ 8 and 13,
`patient-data.md` and part 09 § 10 are corrected. **The plans are in the folder:**
`plan-30-record-names.md` (272 lines), `plan-31-kept-values.md` (262 lines) and
`plan-32-rerun-comparison.md` (337 lines), five tasks each, not approved. **R695 to R700**
rule what the revision left: R685 inside hash definition 8, a run-dependent computed row
compared only on equal run facts, a failed rerun as `cannot_compare`, the `check_result`
file left unmarked, where `whole` is carried, and a rerun sealed when it finishes.
Thirty-two of thirty-seven plans were then written. Committed and pushed as `8284e0be`.

**The plan for area 16, the log, release and the recorded copy, is drafted** (2026-12-26, on
the owner's word), in
`/home/factory/Projects/M40/scratch-plans/plan-33-events-release-and-copy.md`: thirteen
tasks in three parts. Found for it: R286's path for the log is the progress stream's today;
the sealer rebuilds a record from every row in the job's partition, so the log needs its
own; three rulings no plan builds (R106 with R237, R46, R24). **R701 to R716** rule its
sixteen points, among them: three pull requests (thirty-nine plans), the route
`RecordEvents` (amending R286), a release sent to the address read when the job started, a
reason of at most 2,000 code points kept only as a hash after the sweep, "not found" for
another account with two drafted sentences withdrawn, and area 17 taking the three unbuilt
rulings. **The independent check came back:** not ready to cut. Two high findings: a
release's orchestration id would be readable by any signed-in account through an existing
job route with no owner check, and a reason's text could outlive the sweep. Twenty-eight
findings corrected with no ruling, and **R717 to R723** rule seven: a release needs the
standing to start a job, the door refuses during a drain, a send whose text is gone is
final, a failed send is retried up to three times, a released deliverable in a failed job
can be copied, an emailed job's release goes to the sender, and "7 days" sentences go to
slice 6. The agent then read today's shared code for the first finding: a job id is a
random 128-bit value, so the path with no owner check answers only to a caller who already
holds the id, in a short window after a job starts; the agent had told the owner "any
signed-in account" without that limit, and corrected it. **The plans are in the folder:**
`plan-33-events-log-and-copy.md` (367 lines, six tasks), `plan-34-release.md` (353 lines,
six tasks) and `plan-35-release-and-log-screens.md` (232 lines, three tasks), not approved.
**R724 to R728** rule what the revision left: the retry's count, which hand selections are
recorded, the line for an account that cannot yet release, how the example package makes a
check not run, and one orchestration for each try of a send. Thirty-five of thirty-nine
plans were then written. Committed and pushed as `76e5b470`.

**The plan for area 17, delivery, is drafted** (2026-12-27, on the owner's word), in
`/home/factory/Projects/M40/scratch-plans/plan-36-delivery.md`: fourteen tasks in three
parts. Read for it: the Sent Items flag and the PDF footer are each in shared code that
31's frozen channel calls, so both claims in part 08 § 13 hold; a check skipped by its own
`if` releases its deliverable, so R727 does not work. **R729 to R743** rule its fifteen
points, among them: three pull requests (forty-one plans), a check may not take its whole
result from another node, Sent Items off for every message, and a failed 32 job's message.
R743's own remedy for R727, a division by zero, was read after the ruling and does not
work either (it gives `null`); the agent asked before reading, and the point is back with
the owner. **The independent check came back,** with two measurements of its own: not
ready to cut. Markdig's grid tables print a line twice in one case and drop a cell's text in
another; a check's row keeps a literal `failWith` and never the value's `message`, so the
risk stated under R715 was not real; the Web would draw a 32 note with 31's pipeline.
Sixteen findings corrected with no ruling, and **R744 to R752** rule nine: the fixture's
check made to fail with `first`, a pipeline that never drops or repeats a line, a literal
`failWith` for a check built with `object`, a failed job's message after the seal as a log
entry, and the Web's three call sites. A point about today's intake code was told to the
owner and is not written in this public repository (R752). **Measured for R745:** the
newest Markdig, 1.8.0, cures the repeated line and still loses a cell's text; 24 of 500
generated texts lose a word, against 66 on 0.41.3; a guard that compares the words rendered
with and without grid tables leaves none. **The plans are in the folder:**
`plan-36-publish-rules-and-empty.md` (265 lines, four tasks),
`plan-37-delivery-row-and-messages.md` (308 lines, six tasks) and `plan-38-grid-tables.md`
(288 lines, five tasks), not approved. Plan 34's fixture is changed for R744. **R753 to R758** rule what the revision left: Markdig stays at 0.41.3 with a
guard that compares, the whole document goes without grid tables when it trips, a table
that does not fit the page is drawn stacked, `failWith: null` for a check that reads
another, the Profile card's preview left at 31, and no log entry for a failed job with no
address. Thirty-eight of forty-one plans are written; every plan of slices 1 to 5 is
written. **Area 18's first draft** (2026-12-27, in a scratch folder, 432 lines, nine
tasks: step 62 and the proof over the 25 fixtures, the bulk publish door, the list of
drafted sentences). **R759 to R771** rule its thirteen points: three pull requests
(forty-three plans); the door publishes no public package, formats first, takes one package
for each call and records a run in the script's file; three choices of 31's notes stand;
how a pin is set back is area 20's; steps 57c and 63 are in part 09's table. **The
independent check came back:** not ready to cut, twenty findings. The publisher the door
would reuse writes the publishing account's pin by itself; a public package's pin move had
no guard; one macro package has 18 open hand edits, not 16. **R772 to R779** rule eight
points: the pin move names `to` and is refused unless the source is equal, a version not
the latest is refused, "public" is by registry, a republished version is reused, and a
swap runs inside a drain. A message for the other agent asks how the third package in use
is stored (`message-third-package-storage.md`, not sent). **The plans are in the folder:**
`plan-39-last-steps-and-proof.md` (266 lines, four tasks), `plan-40-republish-door.md`
(319 lines, five tasks) and `plan-41-sentence-list.md` (168 lines, one task), not approved.
Forty-one of forty-three plans are written. Read after R774: with a public container
configured, the code reads every name outside `acct-` from the public container alone, so
by R774 the third package in use is public too. **R780 to R786** rule what the revision
left: the third package waits for the other agent's reply, R772 compares source after
formatting, the migration report is carried, the script refuses a write run outside a
drain, the `to` call is on substitutes until area 20, and `republishedFrom` is optional.
**Area 19's first draft** (2026-12-27, on the owner's word, in a scratch folder, 252 lines,
five tasks): the previous-run picker for a hand-released deliverable, the browser's record
check on 32's own library, three notes that say 31, a corpus of the 25 fixtures at 32 and
the proof over them. **R787 to R797** rule its eleven points: two pull requests (forty-four
plans), `no-store` on the job, rows, record and log answers, and a rerun's line and the
Rerun button left to Milestone 41. **The independent check came back:** not ready to
cut, fifteen findings. R794 was not in the draft; the check's own proof could pass with
nothing checked; Profile's gate was missed; one fact the agent gave was false (plan 07
does name the record check). **R798 to R802** rule five points: `no-store` on the stream
and the zip, the picker's log read may schedule an owed send, the notes follow what the
engine admits, a record of another version is not checked, and two SNOMED ids are allowed
in the corpus. **The plans are in the folder:** `plan-42-picker-check-and-notes.md` (342
lines, five tasks) and `plan-43-web-corpus-and-proof.md` (237 lines, three tasks), not
approved. Forty-three of forty-four plans are written; only area 20 has none. **A miscount corrected:**
the totals written since area 17 were each one too high (three added for area 17 where two
were due); they are corrected here, in `design-rulings.md` and in `milestone-size.md`.
**R803 to R809** rule what the revision left: five other routes stay without `no-store`, the
picker reads a log only for a run with a blocked deliverable, and an unknown version
prints one line. **Area 20's first draft** (2026-12-27, on the owner's word, in a scratch
folder, 333 lines, nine tasks, a 24-step runbook for the owner). Read for it: a stored
`latest` pin is used before the default, so R161's way back does not reach it. **R810 to
R825** rule its sixteen points: a route pair for public pins, stored `latest` pins recorded
and set back as exact, four pull requests (forty-seven plans), the last step as a setting.
A message for the other agent asks the production facts the switch needs
(`message-switch-facts.md`, not sent). **The independent check came back:** not ready to
cut, sixteen findings. The pin route as drafted could hold neither R811 nor R812; the
runbook called a route production did not yet have; nothing proved 32 in production before
the tags; a parked or rescheduled job could pass or be destroyed by the last step's
refusal. **R826 to R834** rule nine points: the pin move by account from the record, two
drains with a fictional 32 job between them and `general` tagged last, the registry as the
proof of a package's 32 version, the contracts merged after go, and fix forward after the
first tag. **The plans are in the folder:** `plan-44-public-pins-and-packages.md` (275
lines, four tasks), `plan-45-wordings-and-profile-preview.md` (134, two),
`plan-46-lists-contracts-and-release.md` (233, three; the owner's runbook of 31 steps, then 34 after the second read, is
here) and `plan-47-refusal-below-32.md` (192, four), not approved. **All forty-seven plans
of the milestone are written.** **R835 to R842** rule what the revision left: the contracts
merged with 32 still a preview before the first release, `restore_latest`, a job parked
below 32 ended at Resume, and the refusal's sentence put beside its earlier draft in
`clinician-sentences.md`. Owed by the agent: the detector's recordings
(R505) and a message for the other agent (R504). (The sixteen recordings of R380 were made on 2026-12-25, and the detector's on 2026-12-27.)

**(After this paragraph was written: the third independent read and R889 to R930 on 2026-12-27, with 288 more calls to the stand-in for R896; the fourth read and R931 to R972 on 2026-12-28. The rulings run to R972. All of it is committed and pushed in one commit on 2026-12-28.)** **State at the third save of 2026-12-27.** It replaces the second save's paragraph of the
same day. Committed and pushed on `m40-planning`, each signed: area 18 `238ac745`, area 19
`a4093b13`, area 20 `b727fceb`, the second save `f8e4c668`, the second read with R843 to
R885 `e22face6`, the marker sentence's trial with R886 `1e4f4fc9`, the extraction check's
sixth day `1fb6a2d1`, the detector's recordings with R887 and R888 `c49a0b7d`. This
paragraph was written at the save and is not committed. No agent is running. Nothing of
this session's work is posted on GitHub. Calls made this session to outside services, all
with fictional text or files: 256 to the stand-in model (32, 144, 80), 30 for the
extraction check, 25 to the detector. Nothing was created in Azure. No third independent
read has been made of the plans as revised after the second read. Scratch folders added
outside the repository: `scratch-second-read`, `scratch-detector-recordings` (it holds the
detector's unchanged answers, which never enter the repository). The rulings run from R1 to R1062. **All forty-seven
plans are written (01 to 47); 01 to 03 are ruled ready (R993) and 04 to 47 since (R1055, 2027-01-02); none is pinned.** Drafts and reviewers' scripts are in scratch
folders outside the repository (`/home/factory/Projects/M40/scratch-plans` and the
`scratch-area…` folders).

- **Where it stands at the end of 2026-12-28.** Every message forwarded so far is
  answered (`other-agent-replies-2026-12-28.md`). The advisory for R752 is published
  and its fix released (below), so nothing about code in use is held back from the notes
  any more. No plan is pinned and nothing of Milestone 40 is built. Plans 01 to 03 are
  ruled ready to approve (R993 to R996); the approval is plan 01's owner list, which starts
  with merging `m40-planning` into `main`. Checked at the end of the day: `main`'s two
  commits since the branch point (the advisory's fix and its merge) touch no file this
  branch changes, and `git merge-tree` merges the two cleanly.
- **`m40-planning` merged into `main`** (2026-12-29, on the owner's word): plan 01's list,
  step 1. `main`'s ruleset wants a pull request and the `test` check, so it went as #1622
  (docs only, 213 files). Its checks passed: `test`, `e2e`, CodeQL's four analyses, and the
  Web's deploy job, which built only the pull request's preview, removed at the close. Merged
  with a merge commit, `126a97b7`; the branch's head is an ancestor of `origin/main`.
  Nothing reached production: the Web ignores `docs/**` and `*.md`, and only a release
  deploys the engine. GitHub deleted the remote `m40-planning` at the merge, as it does for
  every merged pull request; the local branch is kept, and a later push of planning notes
  would make it again, only on the owner's word. The plan paths in steps 5 to 7 now exist on
  `main`.
- **The session log merged into `main` too** (2026-12-29, on the owner's word): the entry
  above, committed as `b327f72d`, went as #1623, merged with a merge commit, `913d4da3`.
  Its first `test` run failed on one client render test,
  `TimeZoneProfileTests.WhileTheReadIsPending_TheSelectTheBrowserButtonAndSaveAreDisabled`,
  whose wait gave up after its 3 seconds; every other test passed, and the change was this
  one file. This session's token may not re-run a job (403), so the owner re-ran it, and it
  passed. The test is flaky under load; an issue for it only if it fails again. GitHub again
  deleted the remote `m40-planning` at the merge.
- **And that entry merged as #1624** (2026-12-29, on the owner's word): `c0626b94`, merged
  with a merge commit, `2b2bb62e`. Its first `test` run failed the same way on another
  client render test, `LetterDetailsProfileTests.WhileAReadIsPending_TheInputsAndSaveAreDisabled(pendingRead: 3)`;
  the owner re-ran it and it passed. `main`'s own push run of the same code had passed a
  minute before. Read on `main`: both tests wait with bUnit's default, which is 1 second
  (bUnit 2.8.6's documentation) and never changed in this repository; 196
  `WaitForAssertion` calls share it, and six classes already pass their own `Settle` of 5
  or 10 seconds. **Posted on the owner's word as #1625:** set
  `BunitContext.DefaultWaitTimeout` once for the client render tests, to 10 seconds; tests
  only; a check that no test relies on a JSInterop call with no result giving up after
  1 second. The tests came from M39's #1509, which this agent does not post on; #1625 does
  not name it. Who builds it is the owner's choice (code, so not the planning agent). Until
  then a failed job is re-run by the owner, since this session's token may not.
- **How the Web deploys is settled** (2026-12-28). **R984 to R986:** the workflows were
  asked of the other agent (`message-web-deploy.md`); steps 4 and 11 check Profile's two
  commits; a tab open since before step 4 keeps the old Web, and `plan-45`'s builder
  reports what it shows for 32. The other agent read the workflows the same day: the Web
  deploys on a push to `main` outside the ignored paths, never on a release; every
  published release deploys the engine whatever it changes; nothing drains by itself.
  **R987 to R992:** step 4 is one step in four parts (merge, drain by hand, release,
  Resume); the Web deploys at steps 4 and 11, so R825 holds; from step 3 no release,
  start by hand or push but the runbook's; a release is redeployed by re-running its run;
  plan 42's wrong fact is corrected; the missing drain is a public issue, posted on the
  owner's word as #1621. Not checked: GitHub's limit on re-runs (R990).
- **Plans 01 to 03: the approval round** (2026-12-28). **R993 to R996:** approved together
  by one ordered list in plan 01's owner actions (merge into `main`, `tests.yml`, the install
  on factoryctl 0.4.0, the issues, three `add plan`); a pinned plan changes only on the
  owner's word; the config and the runbook brought to 0.4.0 (`claude_version` 2.1.330, the
  runbook's step 2); effort `high`. Done since: step 1 (the merge, above); step 2, below.
- **Plan 01's step 2 done** (2026-12-29, by the owner's hand): `m40-build` added to
  `tests.yml`'s `push` and `pull_request` branch lists, beside `m39-build`, as #1626 (2 lines
  added, none removed; every check passed), merged at 20:08:20Z as `93cc30a9`. Asked to do
  it, the agent kept the rule on `.github/` on the owner's choice and gave the lines from the
  owner's screenshot of the file; it did not open the file or the pull request's diff. The
  first "merged" was early (the pull request was still open, ready); the owner merged it
  after. `m40-build` does not exist on GitHub yet (404); the trigger applies once it does.
- **The two log commits since #1624 opened as #1627** (2026-12-29, on the owner's word to
  merge): `5d3d28b1` and `890b37cc`, docs only. At this save its checks were still running;
  it merges once `test` and `e2e` pass (a failed `test` on #1625's flaky wait is re-run by
  the owner).
- **#1627 merged** (2026-12-29): with a third log commit, `546ecf7a`, pushed while it was
  open; every check passed first time; merge commit `01f6258a`.
- **Checked against the notes, on the owner's questions (2026-12-29 to 12-31):** the mailbox
  (R121 to R123) and the SNOMED rule (R124 to R126) were done on 2026-12-23; the fictional
  package at 32, the two model trials and the milestone's size (R256 to R258) on 2026-12-25.
  The agent also set out what is left of plan 01's list (steps 3 to 7) and, from factoryctl's
  `04-commands.md`, how `add area` (an id in `[areas] ids`) differs from `add plan` (the
  area's pinned plan, read from `main`).
- **R274's issue was owed and not written** (found 2026-12-31): no draft or issue existed.
  Drafted, then posted on the owner's word as **#1628**, in Milestone 43 (the agent had
  recommended none, as R274 said); **R997** records the change. No label.
- **R997 merged into `main`** (2026-12-31, on the owner's word): the save above, `edc40f40`,
  went as #1629 (five files under `m40/`); every check passed first time; merge commit
  `b62eaef7`. GitHub deleted the remote `m40-planning` at the merge, as before. Next is still
  the owner's step 3 of plan 01's list.
- **#1630 merged** (2027-01-01): the log entry above, `32493170`; every check passed first
  time; merge commit `99e9bfd9`. Two watches raced to merge it: one merged, the other was
  refused "Merge already in progress" (405); nothing else happened.
- **factoryctl 0.5.0 and the server accounts** (2027-01-01). The server now has factoryctl
  0.5.0 (seen by the owner's `factoryctl version`). Read in its `08-distribution.md`: no config
  change; a new build installs in a new order (accounts, credentials, the new `init
  checkouts`, the session socket, the template seeded by `stage config`, the rulesets printed
  by `setup`). **R998:** plan 01's step 3 follows that order, with the two tokens spelled out.
  The owner asked for new accounts rather than `fctest`'s (the config already named new ones,
  R266) and, once it was clear from `07-build-server.md` that a pair may serve later builds
  one after another, never two installed at once, chose generic names. **R999:**
  `factory-build-1` and `factory-driver-1`; the config's seven paths follow; the branch
  `m40-build` keeps its name. The agent folded its question on the tokens into R998, since
  factoryctl prescribes them and R266 names the machine account. **The owner's by hand on
  `main`, before the first run:** `BUILD-RUNBOOK.md` step 2's worktree path,
  `/home/m40-build/…` to `/home/factory-build-1/…`. These changes reach `main` before `add
  plan m40 00`, which pins plan 01 as `main` has it.
- **Keeping `m40-planning`** (2027-01-01). The owner asked whether it and `m40-build` can be
  kept despite the repository deleting a merged pull request's branch. Read in factoryctl's
  `07-build-server.md`: a ruleset's `deletion` rule keeps a branch; `setup`'s rulesets give
  `m40-build` one, which `run` and `doctor` require (without it step 4's merge into `main`
  would delete it); area branches must not have one. For `m40-planning` the agent gave the
  owner a ruleset with only a `deletion` rule to create (this session's token cannot); not
  made yet (the repository's one ruleset is `protect main`). Meanwhile, on the owner's word
  to merge and keep the branch, the save `e26f427f` went as **#1632** from a copy,
  `m40-planning-merge`, at the same commit: every check passed first time, merge commit
  `f5f6167e`; GitHub deleted only the copy, and `m40-planning` stayed at `e26f427f`.
- **Milestone 41 brought to 32** (2027-01-01, on the owner's word). Its description now says
  Milestone 40's package format, specVersion 32 (was Milestone 39's). Of its 14 open issues
  the agent read, eight were changed as listed to the owner: #1410, #1413, #1418 and #1404
  (aimed at Milestone 39's format; #1404 also drops `agents/bindings.json`, removed at 32),
  and #1450, #1473, #1423 and #1470 (a fact moved from 31 to 32). Left as they were: #1616,
  #1604, #1558, #1421, #1414, #1411 (history only, or already at 32).
- **The rulesets made by the owner** (2027-01-01): `keep m40-planning` and `keep m41-planning`,
  each active with only a `deletion` rule and no bypass (read by the agent). **#1633** merged
  (`d01dad60`, from a copy opened before the agent saw the rulesets; merge commit `028457d4`);
  `m40-planning` stayed. Later merges are opened from `m40-planning` itself.
- **The fictional package in Milestone 41** (2027-01-01, on the owner's word): an "Example at
  32" paragraph, pointing to `fictional-package-32/` on `main` with the files suited to each,
  added at the end of 11 issues: #1410, #1411, #1413, #1414, #1418, #1421, #1423, #1470,
  #1558, #1616, #1473. Not added to #1404, #1450, #1604.
- **Milestone 41 reviewed for a 32 GUI** (2027-01-01). A helper read the 14 issues, the 32
  design, the triage, the rulings and the plans; the agent spot-checked its main facts. The
  gap: nothing covers editing a 32 package, and several issues describe 31's members.
  **R1000 to R1003**, all as recommended: update the 14, create five (the 32 Editor with
  publish's derived marks, formats, the catalogue and `using`, History at 32, Create at 32),
  #1470's trigger, #1604's order. **Posted the same day:** the helper drafted the 19 texts;
  the agent checked that each issue was unchanged since fetched, that each diff touched only
  the named points, and that no account id, count or attribution appeared. New, in Milestone
  41: **#1634** (the Editor at 32, with publish's derived marks as a section), **#1635**
  (formats at 32), **#1636** (the catalogue view and `using`), **#1637** (History at 32),
  **#1638** (Create at 32); no labels. The 14 updated, each with an "Updated for specVersion
  32 (2027-01-01)" section; titles changed for #1450 (no longer a placeholder), #1470 (the new
  trigger) and #1604 (the same release as #1634). Milestone 41 now has 19 open issues. Left
  to the owner: #1418's title ("if with classifier link"), and #1634's pointer to
  `AGENTS.md`'s traps, which is advice from there and not from the 32 design.
- **#1639 merged** (2027-01-01): straight from `m40-planning`, which the ruleset kept (merge
  commit `71cf92f6`). **The runbook's worktree path changed by the agent, on the owner's
  word** (the runbook on `main` is otherwise the owner's to change): `BUILD-RUNBOOK.md` step 2
  now says `/home/factory-build-1/Projects/Consultologist-Blazor-worktrees/m40-area-{area}`
  (R999); merged with this entry.
- **Secrets, environments and interaction limits** (2027-01-02). The other agent, running
  the install to factoryctl 0.5.0's step 8 with every credential passing, reported `doctor`'s ✗
  on `Consultologist-Blazor`'s five repository-level secrets, environments trusted by federated
  sign-in with no deployment rule, and interaction limits off (the owner forwarded it). **R1004
  to R1007**, all as recommended: the two Static Web App tokens to an environment
  `web-production` limited to `main`, previews into `main` stopped for the build; the three
  Azure ids to repository variables; `production` limited to `main` and `v*`, each `registry`
  to `*-v*`; interaction limits `collaborators_only` for six months, and the gap sent to the
  factoryctl agent. The reply is `message-secrets-and-environments.md`, for the owner to
  forward; the changes are the owner's by hand or the other agent's. #1640 merged (merge
  commit `e4e083c3`). The ntfy topic explained: set only in the server's copy of the config.
- **The rulesets** (2027-01-02). The other agent found `setup`'s "main and integration branch"
  ruleset requires `test` and `e2e` on the content repositories, which report only `validate`
  and `publish` (read by the agent), and the agent found its pull-request rule would also refuse
  the sessions' direct pushes to their `m40-build`. **R1008 to R1010**, all as recommended: the
  content repositories keep "protect main branch" with `validate` required, get a
  deletion-and-no-force-push ruleset on `m40-build` and the tag ruleset; the mismatch goes to the
  factoryctl agent as a probable `setup` bug; on `Consultologist-Blazor` the other agent makes
  the two printed rulesets, squash merging and the interaction limits. The follow-up is appended
  to `message-secrets-and-environments.md`. The other agent's first pull came before
  `5a92d601` was pushed; #1641's first merge call was refused while `test` ran, and was retried.
- **The fifth read of plans 04 to 47** (2027-01-02, on the owner's word, with the
  writing-plans skill as its measure). Eleven readers, read only; reports in
  `/home/factory/Projects/M40/scratch-fifth-read/` (most readers could not write their own
  file, and the agent saved each from the reader's output). Verdicts: plan 25 ready; 33 ready
  with corrections; 06, 08, 09, 16, 17, 30, 34, 38, 43 and 46 not ready. The fourth read's
  corrections hold in plans 20, 39 and 47; plan 38's guard fails again (eight new documents);
  plan 34's table holds but its mark is not read back by default; plan 46's step 35 would
  delete 32's text writer and its step 6 needs a force push. The agent checked nine findings
  against the source (listed above R1011). **R1011 to R1017** rule the first round (plans 04
  to 12, and R1006 corrected: the contract repositories publish on a merge to `main`);
  **R1018 to R1026** the second (plans 13 to 22). Done on them so far: the runbook's area 03,
  the config's comment and the 32 index say file inputs (R1013); four revisers applied every
  finding of plans 04 to 12, each checked against the code first, none refused; the agent made
  the names agree across the nine plans and corrected two design passages on ICU data (R424,
  R431). Area ids now: 04b (plan 06), 05b (08), 06b, 06c, 06d (10, 11, 12). **Found while
  carrying out R1018:** Microsoft's reference lists 37 relation kinds and not
  `BodySiteOfExamination`, which the recordings hold, and publishes no list of roles; put to
  the owner (kinds and roles open, categories and assertions closed) and not yet answered.
  **R1027 to R1048** followed in three more rounds (the detector's open kinds and roles;
  plans 23 to 34; plans 35 to 47; plan 38 held; the clock exception; area `20e`). Twenty-one
  revisers in all applied every finding of plans 04 to 47 but plan 38's guard, each checked
  against the source first, none refused. Area ids (R1012): 04b, 05b, 06, 06b to 06d, 07, 07b,
  08, 08b, 09, 10, 10b, 11, 11b, 12, 12b, 13, 13b, 13c, 14, 14b, 14c, 15, 15b, 15c, 16, 16b,
  16c, 17, 17b, 17c, 18, 18b, 18c, 19, 19b, 20, 20b, 20c, 20d for plans 06 to 47 in order
  (plans 04 and 05 are 03 and 04; 20e if the sitting is late, R1048). Written by the agent:
  `detector-lists.md`; `message-switch-questions.md` (three questions for the other agent, not
  forwarded); the runbook's area 03 and "Area 20c" (merge, not rebase), on the owner's word;
  design corrections in parts 02, 04, 08 and 09 (ICU data; relation kinds; the events' clock
  form; the one order without step 47; step 35). `message-judgement-version-2.md` brought to
  R1022. **The corrections were then verified** (six verifiers over the day's diffs, then one
  second pass over the last hand edits): 30 plans held as corrected; small fixes were made in
  plans 04, 06, 10, 16, 22, 23, 24, 29, 31, 33, 39, 43, 45 and 46 (mostly a ruling made after
  the plan was revised, and two sentences the agent's own hand edits had broken); **R1049**
  (a question's snippets are not in the numbered list) and **R1050** (`DecidedAtUtc` fixed
  with the created time) came from it. **Plan 38** (R1046): the study ran 150,000 generated
  documents under Markdig 0.41.3 and 1.8.0; **R1051 to R1053** replace the pattern with a
  check on the order of the words, refuse a lone `+` after an empty cell, and accept the
  mark-only cancels. The plan's guard section was rewritten, and a reader who saw none of the
  study's code built the guard from the plan's text alone: 0 differences on the 150,000 stored
  documents and the 101 hand files; five sentences that left it a choice were made exact.
  Nothing shows the guard safe; not run: real text, the PDF writer, the browser, `\r\n`
  beyond a few documents. Every scratch folder of the day is under
  `/home/factory/Projects/M40/scratch-fifth-read/`. **R1054 to R1056** end it: plan 38's three points; **plans 04 to 47
  ruled ready to approve** (none is pinned; each is pinned by the owner a few areas ahead of the
  build); the build runbook's rows for areas 04 to 20d and three points in "Area 20c", written
  by the agent on the owner's word. The titles of plans 11, 12, 23, 28, 29, 40 and 41 now carry
  their area ids. **Still open:** part 02 § 1.4's "pinned in `lock.json`" is unchecked against R277. **For the
  owner on the server, before area 16b:** Azure Functions Core Tools 4 and Azurite for
  `factory-build-1` (R1033). **For the sitting:** R839's first candidate names the package,
  against R973; plan 35's line shows after every release until the next read.
- **#1642 merged** (2027-01-02; merge commit `ad6bfd75`): the fifth read and R1011 to R1056,
  from `f0a384c0`; `m40-planning` stayed. **The other agent's reply** (the same day) reports
  R1008 and R1010 carried out, `doctor`'s rows, and that each content repository's publish job
  makes a tag itself; **R1057 to R1061** rule the tag rulesets (all four repositories; content
  publishes held for the build, the ruleset off around the switch's two merges), the split of
  the Web workflows' jobs, the Azure ids as variables, and that the other agent prepares the
  workflow pull request. Plan 46's steps 3 and 10 carry the toggle. The third follow-up is in
  `message-secrets-and-environments.md`. The other agent's draft for the factoryctl agent
  (R1009, with the tags finding) is the owner's to forward.
- **#1643 merged** (2027-01-02; merge commit `d6b31bfa`), with R1057 to R1061. **R1062:** M40's
  sessions do not get the `security-guidance` plugin (asked by the other agent after `accept
  config` refused a template for the made-up keys in that plugin's `tests/`; the agent read
  the plugin's README and hooks); the answer is the message's fourth follow-up.
- **#1644 merged** (2027-01-02; merge commit `0cc496ab`), with R1062, from `debf0b94`;
  `m40-planning` stayed. Everything of the day is on `main`; the rulings run to R1062. Four
  merges were made that day after #1641: #1642 (the fifth read, R1011 to R1056), #1643 (R1057
  to R1061), #1644 (R1062) and the one that carries this entry.
- **#1645 merged** (2027-01-02; merge commit `9a050c01`): the entry above. **Carried out the
  same day by the other agent and the owner** (the other agent's three reports; the agent read
  the rulesets, the environments' branch limits and the runs back from GitHub): "m40: tags, no
  bypass" active on this repository and on the three content repositories (R1057, R1058);
  each `registry` limited to `main` (R1011); the workflow pull request #1646 merged by the
  owner (R1059, R1060), after which both Web deploys and the engine deploy succeeded, the
  engine as release `v2027.01.1` with the tag ruleset off for about ten seconds;
  `web-production` limited to `main`, `production` to `main` and `v*`, `sweep` to `main`,
  `dev` to `main` and `m40-build` with the owner as required reviewer; the old repository
  secrets deleted (the other agent's word: this session's token cannot list secrets or read
  the interaction limit); plan 01's owner action 4 done as the parent #1647 and the areas
  #1648 to #1650. **Answered:** both Static Web App workflows check out submodules, so plan 09
  needs no change; `doctor`'s tag ruleset row reads the build's repository only, so the
  content repositories' are checked by hand. **Noted:** the key the planning sessions sign
  with expires on 2027-02-17; #163 and #164 in the other agent's words are the factoryctl
  agent's issues, not this repository's.
- **Every plan but plan 46 to be pinned before the first run (R1063 to R1066; 2027-01-02).**
  The agent's checks: the 47 files on `main` equal `m40-planning`'s; each fits 131,072 bytes
  as JSON (plan 38: 117,972); rows and ids agree; no owner action open before approval (plans
  19, 23 and 40 had them, all answered); plan 46's R1058 edit agrees with the other agent's
  report. Area `20c` is added after `20d` is merged (R1064). **The agent created the 44 area
  issues, #1651 (area 03) to #1694 (area 20d), in the runbook's table order but `20c` (#1693)
  before `20d` (#1694),** each labelled `m40-area`, in Milestone 40, a sub-issue of #1647
  (R1065); the Slice line of each says "As its plan says". **The runbook gained a section for
  the owner,** by the agent on the owner's word (R1066). Found by a search of the plans'
  owner actions for set phrases, so perhaps not all: before area 07, the stand-in model's name
  and version from the other agent (plan 13); before area 16b, Functions Core Tools 4 and
  Azurite for `factory-build-1` (plan 34). `m40-build` did not exist in any of the four
  repositories when read. The owner's `add area` and `add plan` loop is in the session's reply.
- **#1695 merged** (2027-01-02; merge commit `c71df140`), with R1063 to R1066. The loop of
  `add area` and `add plan` and the steps after it were written as a message for the other
  agent, in the session's reply.
- **The first sentences sitting (R1067 to R1099; 2027-01-02).** The owner asked to settle the
  sentences ahead of the build. Read by the agent: `plan-45`'s Task 2 takes rulings only from
  the `Ruling` and `Ruled wording` columns of `sentence-review.md`, which area 18c builds, so
  the sitting the build acts on waits for 18c; rulings made now are kept in
  `design-rulings.md` and `clinician-sentences.md` and copied there then. **Ten independent
  readers** (eight over plans 01 to 47, two over R165 to R1066) read against
  `clinician-sentences.md`; their reports are outside the repository, in
  `/home/factory/Projects/M40/scratch-sentences/`. The agent searched each of the 49 wordings
  they quoted in its plan and found every one, and checked ten cited rulings. Found: most new
  sentences have no wording (the builder's, about 60 cases); about 50 wordings in plans and
  rulings had no row; about 35 rows were stale. `clinician-sentences.md` gained the sections
  "Checked against the plans and the rulings" and "Ruled at the first sitting"; its 63 and 49
  rows were left in place, since `plan-41` joins to them by count and place. No plan was
  changed. **Four rounds:** the points across rows (R1067 to R1075); 31's 63 sentences (R1076
  to R1082); the sentences new at 32 (R1083 to R1091); the file rows and the Not sure points
  (R1092 to R1099). **Left for a second pass after area 18c:** the builder's sentences, the
  "wrong kind of file" sentence, a reply that does not fit, Create's words for a file input,
  and any row built in other words than ruled. Checked afterwards on the owner's word (the note after R1099): every place can
  show a number, but the two sentences about a past deletion would state today's setting, which
  may not be the one that applied; put to the owner.
- **#1696 merged** (2027-01-02; merge commit `68e38a8f`), with R1067 to R1099. **The ruled
  wordings written into the plans (R1100 to R1106).** R1100 takes the number of days out of
  the two sentences about a past deletion, after the agent read the retention setting in the
  code. R1101: four revisers wrote the ruled wordings into fifteen plans as their drafts
  (04, 05, 06, 08, 09, 10, 11, 13, 15, 16, 20, 33, 34, 35, 47; plan 12 unchanged), and one
  independent reader checked every change: no sentence miswritten, no behaviour changed,
  eight findings, applied or ruled (R1102 to R1106). Plans 24 to 30 were not changed (R1070
  gives their one sentence no full wording), nor any sentence of 31's own. The refusal below
  32 is now built by `plan-47` itself. **The fifteen plans must be pinned again where already
  pinned;** the list with area ids is after R1106. The briefs and reports are in
  `/home/factory/Projects/M40/scratch-sentences/`.
- **Waiting on the owner:** forwarding `message-secrets-and-environments.md` (the third and
  fourth follow-ups) and `message-switch-questions.md`; the workflow pull request and the settings of
  R1057 to R1061 before `run`; plan 01's list, from its third step: the install on factoryctl 0.5.0 in
  `setup`'s order with `doctor` until every row passes,
  the parent issue and the three area issues, and the three `add plan`; then the plans after
  03 in build order; the sentences sitting (R85, R760), where the refusal below 32 has two
  candidate wordings in one row (R839), held last, before plan 45's Task 2; to confirm
  R683's condition before R250's step is called done. Told to the owner, a protected path
  and the owner's to edit by hand: `AGENTS.md` says the Function App deploys only on
  `src/Consultologist.Api/**` changes, and every release deploys it (R991; #1621 says so
  too).
- **Messages still to go:** `message-synonym-words.md` item 6 (in which language the
  description matching `pt.term` is; asked, not answered; blocks nothing);
  `message-judgement-version-2.md`, sent only once plan 17 is approved and area 09's pull
  request is merged into `m40-build` (R1022; it was "once its contracts task has pushed the
  file"); `message-judgement-version-3.md` item 3, only on the owner's
  word once area 12's contracts are merged.
- **Ruled after a reply from the other agent:** who republishes the third package in use
  (R780); how the one account's own 31 package reaches 32 (R820). Plan 44's first task
  blocks on the same reply.
- **The third independent read of plans 20 to 47** (2026-12-27, on the owner's word): ten
  readers, one for each of areas 11 to 20, each told to read the plans before the second
  read's findings. 169 findings. Verdicts: plan 38 and plan 40 not safe as written; plan
  34, plan 43's second task and plan 46's first two tasks not buildable as written; plan
  46's runbook not yet safe in two places; the rest sound with corrections. The agent
  opened the code behind the main findings and re-ran two measurements (the grid-table
  guard on a lone `+`, the JSON writer on a lone surrogate); each held. **R889 to R916** rule twenty-eight
  points, each as recommended. Ten revisers applied the findings to plans 20 to 47, and two
  passes corrected the design's parts and the points between plans. The runbook was then 35
  steps: not undoable 9, 15, 20, 24, 26, 34; last return before step 22. R896's trial ran
  (288 calls): the question after the note gives the same answers. Found while revising: no
  plan could run a scenario at 32, so plan 39 has 25 scenario files written by hand; nine
  loops are skipped whole at 32, which plan 25 now lists. **R917 to R930** rule the fourteen
  points the revisers left, and are written into the plans and the design's parts. No
  fourth read has been made of the plans as they now stand. Three things to look at, from
  the last pass: R921 adds an activity to every 32 job's orchestration (plan 47 blocks if
  replay breaks); plan 23's notice steps 57e and 57f now run before plan 26's step 51,
  and whether a notice can name a file step 51 removes is not checked; plan 29 reads R928
  within M19 and M20's limits. Reports are in
  `/home/factory/Projects/M40/scratch-third-read/`.
- **The fourth independent read** (2026-12-28, on the owner's word "check all the not
  checked items"): eleven readers, one for each of areas 11 to 20 and one across all 47
  plans. Verdicts: plan 20 (two silent wrong answers), plan 34 (a release that fails after
  a send was accepted), plan 38 (the guard, a third time) and plan 46's runbook (two
  places) not safe as written; plan 39's scenario work, plan 43's first task and plan
  47's second task not buildable as written; the rest sound with corrections. Across the
  plans: every name, file and number tested agrees, all 86 migration steps have one
  builder, and the rewriter's stated order holds a cycle in five early plans. Checked by
  the agent: the scenario files' form and R863's words (read); a bar in a table key and in
  an instance id, and synchronous writes to a response body (Microsoft's documentation);
  the code behind the main findings (read); two of the readers' Markdig cases (re-run).
  Recounted for the first time by a reader: plan 25's gates (39, 14, 9 and 49, nine loops
  hold; "12" and "32 nodes, 11 levels" do not). Two points about code in use were told to
  the owner and are not written here. **R931 to R960** rule thirty points, each as
  recommended. Eleven revisers applied the findings; two passes follow for the design's
  parts and the points between plans. The runbook is 36 steps: not undoable 3 and 16 (each
  in one respect), 10, 19, 25, 27, 35; last return before step 23. The rewriter's steps
  have one stated order. Plan 34 holds the release's states as a table. The build runbook
  (`package-format-v32/BUILD-RUNBOOK.md`) has a row and a section for plan 46's area
  (R944). R946 leaves one point with the owner: the provenance contract's number at step
  3 against plan 01's D15 and R262. Both passes are done: the design's parts carry R931
  to R960, and twenty-two plans were made to agree on the points between them. **R961 to
  R972** rule the twelve points the revisers left, and are written into nineteen plans,
  the design's parts and `message-switch-facts.md` (a seventh item, on arithmetic in
  production rules). By R972 no fifth read of whole plans is made: every passage changed
  on 2026-12-28 has been read by nobody since. Two of plan 21's own choices stay not
  ruled and are marked so. Committed and pushed with this note. **R973 to R975** (committed as `95f45c43` and pushed): a package's name is not an
  account id for the log-line rule; the pipelines' point is an ordinary public issue,
  posted on the owner's word as #1619 (measured first: the fault is in Markdig 0.41.3 and
  not in 1.8.0); the owner opened the advisory by hand on 2026-12-28, as the private draft
  GHSA-h7f9-8vrm-g8h3. Its fix, a change of its own in shared code, is recorded under
  **The advisory** below. Calls of 2026-12-28 to outside
  services: three searches of Microsoft's public documentation, nothing else. Reports are in `/home/factory/Projects/M40/scratch-fourth-read/`.
- **The other agent's replies** (2026-12-28, forwarded by the owner) are recorded in
  `other-agent-replies-2026-12-28.md` and `lookup-replies/reply-members.md`. **R976 to
  R980** rule five points: 25 ids in one lookup; the one account's own package reaches 32
  on its owner's request; the last step deletes only the engine's two agents of thirteen;
  dev refuses below 32 first; one more message, `message-synonym-words.md`. Plan 15's
  block on the member list is lifted. Owed by the agent once the words are back: the
  hand-written lookup replies (R504). `message-text-writer-version.md` is written for
  plan 19's first owner action; the agent had told the owner that question was already
  asked, and no message for it existed. The strict-mode check is back: both schema forms are accepted and
  `null` is answered, on a throwaway agent that is deleted; `judgement`'s numbering is
  untouched, and plan 23's fallback and its block are gone. Committed and pushed. The synonym words are back
  (a second read): `type` is `FSN`, `SYNONYM` or `TEXT_DEFINITION`, and the edition holds
  English and French. **R981, R982:** synonyms are English only, and a preferred term that
  is no English synonym is an invalid reply. The agent wrote the hand-written lookup
  replies (R504) and lifted plan 15's last block. Plan 19 waits only on the text-writer
  version. Committed and pushed. **The text-writer version is deployed** on the owner's
  word as `test-json` version 49, SHA-256 recorded in plan 19; the planning agent read the
  5 to 30 retry without a version first, and **R983** accepts that it now reaches 49.
  Plans 15 and 19 have nothing left that stops approval. Committed and pushed. The
  deployed file was then kept as `agent-definitions/test-json@49.yaml`, its hash checked.
- **The advisory** (R752) was drafted in conversation on the owner's word. Opening it
  through the API was refused: the session's token lacks the permission. The owner opened
  it by hand the next day (GHSA-h7f9-8vrm-g8h3).
  **The fix** (2026-12-28, on the owner's word; the one exception to "no code" until
  building starts, outside Milestone 40): email intake now passes mail from outside the
  tenant on `dmarc=pass` alone. SPF and DKIM passing for some other domain no longer pass
  a message, and `dmarc=bestguesspass`, `none` and `temperror` are refused. A domain with
  no DMARC record cannot use email intake; all four account domains publish one
  (`p=none` for two, `p=quarantine` for two; a DMARC policy does not change the header's
  `pass` or `fail`). The change is in `EmailAuthenticationResults.Passes`, its tests,
  `docs/ASYNC_DELIVERY.md` and `docs/CONFIGURATION.md`. The full Api suite passed (13,016
  tests). This session could not reach the advisory's private fork: the global git
  rewrite rule sends that address to the main repository's deploy key, and the token
  cannot see the fork. The other agent, on the owner's word, applied the patch unchanged
  and signed it with the owner's key `333983ABC7132E90` (`0bf80fcc`, the same tree as this
  agent's commit). It pushed it to the fork as `advisory-fix-1` and opened the fork's PR
  #1. A pushed branch alone does not show on the advisory page; only a pull request inside
  the fork does (this agent had said otherwise). The fork's PR could not be merged: the
  `main` ruleset requires the `test` check, Actions do not run in an advisory's private
  fork, and the ruleset has no bypass. On the owner's word the other agent then carried
  the same commit through public PR #1620 (`test` and e2e passed), merged it as
  `2794220d`, checked that no job was running, and cut v2026.12.5 (deploy finished
  23:18 UTC). It then checked production: `Public/Engine` reports v2026.12.5 at
  `2794220d`, the probe answers 204, 11 requests with 0 failures and 0 exceptions. It
  closed the fork's PR #1 unmerged, because GitHub refuses to publish while the fork has
  an open pull request, set the ecosystem to "other", and published the advisory at
  23:23 UTC with v2026.12.5 as its patched version and a cleaned description. GitHub
  deleted the branch of #1620 on merge. This agent's worktree, branch and patch file were
  then removed.
- **Owed by the agent, on the owner's word:** the real publish of `example-nested-note` at 32 when a 32 publisher exists
  (R136); the extraction check in the next session (R263). The sixteen converter recordings (R380) and the detector's (R505) are made; nothing is
  owed under either.
- **To be asked again by ruling:** a text-layer word in no box (R397); spreadsheet limits
  (R455, R471); the cap on ids and the lookup's `parallel` (R564, R575); the list
  operations' bound (R590); the grid-table guard with the first real converted files
  (R754, R873).
- **The detector's recordings are made** (R505, R523; 2026-12-27, on the owner's word):
  seven fictional texts in `detector-recordings/`, names and ids invented. The job's time
  is measured (3 to 4 seconds for a note; 83 to 130 at 125,000 characters) and the reply's
  size (1 MiB passed between 25,000 and 60,000 characters). **R887:** `timeoutSeconds` is 300. **R888:** the
  detector's final answer is capped at 8 MiB. Both are in plan 16 and the design's examples.
- **The extraction check's sixth day** (R89, R263; 2026-12-27, 21:33 UTC, on the owner's
  word): all six file-and-model pairs gave the hash of every earlier run, five runs each,
  30 calls, none failed (`design-rulings.md`).
- **The owner's runbook for the switch** is in `plan-46-lists-contracts-and-release.md`, 36
  steps since the fourth read (35 after the third). Not undoable: step 3's contract release in one respect, the contracts' release, the first record at storage 13, the first
  public tag at 32, the first Resume and the messages to account owners, the two agents
  deleted with the MCP app stopped.
- **Not checked by anyone, across the plans:** anything on 32's code, since none exists;
  any dev or production fact; the content repository and its CI; the release and deploy
  workflows; every branch name against factoryctl.
- **The second independent read of plans 20 to 47** (2026-12-27, on the owner's word): ten
  readers, one for each area. Twelve plans sound with corrections, plan 45 sound, and five
  not buildable or not safe as written (26, 32, 38, 42, and plan 46's runbook). **R843 to
  R870** rule twenty-eight points; about ninety more are corrected with no ruling. **All
  ten areas' plans are revised in place,** each finding checked against the code first;
  the runbook in plan 46 is 34 steps. **Measured for R850** (32 calls to the stand-in,
  fictional): text written twice in 1 of 8 and 1 of 4 letters with the new wording, against
  0 of 7 and 0 of 3 with 31's line kept. **Measured for R857:** the guard, with two
  additions, trips on every fault and on 34 of 2,358 well-formed tables, exactly those the
  library rendered unfaithfully. **R871 to R885** rule fifteen further points; the larger
  trial (R871) made 144 calls to the stand-in on fictional notes: text written twice in 4 of
  40 letters with the new wording (3 of 40 read by hand) against 0 of 35 with 31's line, a
  difference chance gives about once in 7 to 13; with 31's line the marker is left out
  whenever the instruction's own condition is false (5 of 5), which 32 refuses (R664). The
  owner then ordered a further trial of two stronger wordings of the engine's own sentence
  (80 calls, fictional): text written twice in 0 of 40 and 0 of 40, by the rule and by
  reading, with the marker still written every time (`model-trials.md`). **R886**
  (2026-12-27): the shorter of the two becomes the draft, written into R254, part 06 and
  plan 29; step 49 and the reading-list line stay as ruled. Committed and pushed. No third read has been made of the plans as revised.
  Condensed reports are in `/home/factory/Projects/M40/scratch-second-read/`.
- **The agent's errors this session, each recorded where it was made:** area 13 called
  "the macros"; R634; the "otherwise nothing" count after the R658 trial; the ground of
  R678; R727 and R743 asked before the code was read; area 16's first finding overstated;
  area 18's Q3 and R774 asked before the publisher and the container factory were read;
  the plan total one too high from area 17 to area 19; a false fact in area 19's first
  round (plan 07 does name the record check); area 20's Q5 asked before
  `clinician-sentences.md` was read.

**R250** (2026-12-25): the owner meant "by the end of Milestone 40". A last step is added to
slice 6, after the switch and on the owner's word: no job starts below 32, the one
account's own 31 package is migrated first, the two agents with the tool are deleted and
the MCP app is stopped. It changes R141 and ends the way back to 31, so it is taken only
when the owner says so. The rest of #1450 stays in Milestone 41. #1450's text on GitHub is
not changed. Not checked by any engine: types, gates, derived members, hashes.

## Session 17 (2026-12-18)

**The review, release and delivery round is held** (#1446, #1524, #1443; `review-delivery.md`),
posted on the three issues on the owner's word. Nothing is built.

- **No approval step for a deliverable that passes** (the owner, over the agent's recommendation
  of a package member). The only review the engine asks for is the release of a blocked one.
- **The clinician has the final say on every block:** one release path with a required reason,
  no "never overridable" member, no levels. Only the job's owning account releases. A release
  sends to the declared destinations at once, within the seven days the text exists.
- **Events after the seal go into a chained log beside the sealed record.** #1615 (Milestone 44)
  revisits this after the move to XML.
- **In-app editing is #1616, in Milestone 41,** with the owner's leaning that each changed span
  gets a "clinician" producer. Milestone 40 builds only the smallest Web changes: a Release
  button, the Copy button calling the Api, the log in History.
- **A copy is recorded,** a partial copy with the hash of its selection; a copy goes ahead when
  the recording fails. Log entries hold the account's id and email, kept when an account closes.
- **Hashed:** the composed text, the plain-text projection, each attachment and the message
  body. Nothing for the unencrypted PDF, which is never sent; the agent first recommended it
  and corrected that.
- **Found in the code:** sent emails are saved to the service mailbox's Sent Items with their
  attachments, outside the 7-day rule. The engine stops saving them.
- **Not measured:** whether two renders of one PDF match. **Not read:** what account closure
  does to records today.

**The names round is held too** (#1595, #1523, #1483; `names.md`), with a round on grouping
members into structs that the owner added. Both are posted on the owner's word.

- **The case rule:** a key the format defines is camelCase; a value, and every name an author
  chooses, is snake_case. It covers the record of a 32 job, so slice 5 has a new storage
  version. The two catalogue fields become `is_snomed_concept` and `is_active`.
- **Renames:** `ret` to `returns`, a branch's `when` to `values`, the `if` kind's decision to
  `condition`. `max` and `until` keep their names. No aliases; publish refuses an old name.
- **`onInvalid` and `onEmpty` are structs,** `{ action, sentence }`, where `sentence` is
  `false`, `true` (the engine's words) or the author's string, never `null`. `onEmpty` replaces
  `failIfEmpty` and a deliverable's `whenEmpty`, gains `retry` on `agent` nodes, and is new on
  `detect` and `retrieve`.
- **Grouped by topic** (the owner, over the agent's narrower rule): `expect: { reproducible,
  reads }`, `dependsOn: { model, run, profile }`, `prompt: { format, parts, ordered }`,
  `stop: { until, max }`, and a body is always `{ nodes, returns }`. `parallel` is one integer
  from 1 to 15. `if`, `alwaysRun`, `label`, `description` and `question` stay flat.
- **`onFailure` is a third struct** on `agent`, `detect` and `retrieve` nodes (the owner asked
  that the retry of a failed call be explicit): `retry` or `fail`, with the engine's sentence
  only. Attempts and waits stay engine settings, recorded in each job's `limits`.
- **The sentence review (#1483)** runs once, in slice 6 after the renames.
- **The agent's corrections in the round:** `limit` and `maxPasses` withdrawn for one `max`;
  `x-patient-data` changed to `x-patientData`; "five hyphenated values" holds for the package
  files only, since the record was not in the schemas counted.

**Where the session stopped:** all seven grilling rounds are done, each committed, pushed and
posted. Nothing is held and nothing is unposted.

**Next, on the owner's word:** the slice plans, the line-ending plan and the converter plan.
The build runbook still waits for `factoryctl` 0.3.0 (session 15). `m40-planning` is ahead of
`main`.

**Left unchecked by the last two rounds, for whoever plans slices 5 and 6:**

- what account closure does to records today (the owner ruled that a closed account's email
  stays in its log entries);
- what the service mailbox's Sent Items holds now; copies are still made there until slice 5
  is built;
- the full list of hyphenated values in the package files and in the record;
- how many of the 382 sentences name a renamed or moved member;
- what a `while` does when it reaches `stop.max`;

**Checked after the rounds, on the owner's request:** a changed catalogue entry does not force
new hashes in published packages; they keep the entry version pinned at publish. The agent's
reason was wrong and is corrected in `names.md` (G24). The cost of putting retry numbers in an
entry is that they reach a package only when it is published again.

**Ruled after that check, and posted on #1595 and #1602:** a catalogue entry always writes `serviceAttempts`
and `capacityWaitMinutes`, each an integer or `null` (the owner's proposal). `null` means the
engine's setting applies; `0` keeps its plain meaning. A node's row states the numbers in
force. Every entry starts with `null` (`names.md`, G25 to G28).

**One question open, written on #1602 as not settled:** whether a `models.json` entry also
carries `serviceAttempts` and `capacityWaitMinutes`, or only the entries `using` names (agent,
detector, service), which is what the owner ruled. **Settled later the same day:** it carries
none (H35, below).

**A further round, "Grouping outside nodes", is held** (`names.md`, H1 to H35), on the owner's
wish to group members everywhere as on nodes. Posted on #1595 and #1602 on the owner's word.

- **Structs outside nodes:** a check takes `expect` and `dependsOn`; a function has
  `body: { nodes, returns }`; a deliverables folder has `delivery: { kinds, bundle }`; an input
  has `entry: { required, default }` and `source: { channel, extract }`; a renderer's `input`
  is `accepts`. A deliverable's `if` and `check` stay flat, and a test's `expect` keeps its
  name beside a node's.
- **Retry numbers are keyed by what failed** (the owner, over the agent's recommendation):
  `"retry": { "error": { "attempts" }, "capacity": { "waitMinutes" } }`, each an integer or
  `null`. A `models.json` entry carries none.
- **Every `label` becomes `title`,** JSON Schema's word. It is required in every authored file
  and on every field of a format, as a string that may be `""`; an empty one shows the id.
- **A loop's `itemLabel` goes.** An item is named by its own file's `title`, otherwise by the
  loop's `title` and its position. A folder item's header becomes `{ title, value }`. No name
  is drawn from an input or a model's output, so an item's name is never patient data. Lost:
  drawn names on the rail and in History during the first week, in 7 fixture loops.
- **Reads:** `item.title` is readable; a labelled choice's title is read after `.value`
  (`input.<id>.value.title`); an input's, a node's and a named folder item's own `title` are
  refused for now.
- **Withdrawn on the way:** refusing `title` as an author's field name (the agent had said it
  removed an ambiguity; part 02 § 5.3 shows there is none, and the agent corrected that), and
  naming a data loop's items from a field called `title` (chosen on a misunderstanding).
- **Not checked:** the live packages; whether a loop can run over a function's parameter;
  which screens show a format's own `title`; the retry names of other libraries were recalled.

**After that round the owner asked for the agent's thoughts again. Nothing here is ruled.**

- **What got simpler:** one word for a display name; one sentence for a loop's item names; one
  rule for reads (`.title` before `.value` is the thing's own name, after it belongs to the
  data). Dropping names drawn from data removes the record's handling of them.
- **The agent's concerns:** two rulings were made and withdrawn, one on the agent's overstated
  claim and one because the row and the item were shown side by side too late; `names.md`
  holds three sets of rulings with later ones amending earlier ones, and other notes and
  posted comments still say `label`; the migration gained many steps and no package has been
  walked through all of them; the migration writes many empty titles, so "required"
  guarantees little until they are filled; the cost of numbered items on the rail is not
  measured; the record's rows and `limits` still use the old words, for slice 5 to decide;
  the sentences naming `label` or `itemLabel` are not counted.
- **The agent's proposed order is unchanged and not ruled:** one 32 design from the notes, a
  paper walk of the migration through two or three fixtures, one read of the live packages.
- **Not done:** notes on #1478, #1546, #1474, #1466, #1593 and #1609, whose earlier comments
  may use the old names. The owner named only #1595 and #1602.

**The rounds held after the triage, listed for the owner at the close of the session.** All are
committed, pushed and posted.

| Round | Issues | Held | Notes |
|---|---|---|---|
| Quick rulings, batches 1 and 2 | 18 issues | 2026-12-17 | `quick-rulings.md` |
| 11. Models and reproducibility | #1602, #1466, #1478 | 2026-12-17 | `producers.md` |
| Formats | #1426, #1546, #1522 | 2026-12-17 | `formats.md` |
| Placements | #1457, #1476 | 2026-12-17 | `placements.md` |
| Gates | #1547, #1592, #1534 | 2026-12-17 | `gates.md` |
| Patient data | #1448 | 2026-12-17 | `patient-data.md` |
| Review, release and delivery | #1446, #1524, #1443 | 2026-12-18 | `review-delivery.md` |
| Names | #1595, #1523, #1483 | 2026-12-18 | `names.md`, 1 to 29 |
| Grouping on nodes | #1595 | 2026-12-18 | `names.md`, G1 to G23 |
| Retry numbers | #1595, #1602 | 2026-12-18 | `names.md`, G24 to G28 |
| Grouping outside nodes | #1595, #1602 | 2026-12-18 | `names.md`, H1 to H35 |

The last three were added on the owner's word to the seven the triage planned.

**Saved for a later round, at the owner's request:** five points on macros (`macros-round.md`):
telling an ordered macro from one the model places, setting the sentence placed in the prompt
for each, a conditional `macro.x.content`, and whether a rendered node reading
`macro.x.content` makes `ordered` obsolete. The round is in Milestone 40 or 43, not decided.
Nothing is ruled or posted.

**After the rounds, the owner asked for the agent's thoughts on all of them. Nothing here is
ruled.**

- **The agent's concerns:** the 31-to-32 migration now has many steps, each ruled alone and
  never checked together on one package; every count came from the 25 fixtures, with the live
  packages unread; the rulings sit in about ten notes files where later rounds amend earlier
  ones, with no single 32 design; some costs were reasoned and not measured.
- **The agent's proposed order before the slice plans:** write the 32 design as one set of
  documents from the notes; walk the migration steps through two or three fixtures on paper;
  read the live packages once for the counts that decided rulings.
- **The owner's point on authoring:** stricter rules and an engine checker should make a
  package easier for an AI agent to write with a clinician's input. The agent agrees: 32 is
  heavier to write by hand and lighter to write by agent. What a checker cannot judge stays
  with the clinician: intent (is an empty list acceptable), the claims nobody verifies
  (`x-patientData`, `alwaysRun`, `reproducible` on an agent node), and wording for clinicians.
  It makes the sentence review (#1483) matter more, since those sentences are an agent's
  feedback, and it points Milestone 41's Editor at asking the clinician those questions.

**Issues created in the session:** #1615 (Milestone 44, the chained log after the move to XML)
and #1616 (Milestone 41, in-app editing).

## Session 16 (2026-12-17)

**The first batch of quick rulings is taken: ten issues.** Nothing is built. The rulings are in
`quick-rulings.md`, with what was read and measured for each, and `triage.md` is corrected.

- **#1471 was already decided** (round 6) and was listed among the quick rulings by its title. It
  is designed, in slice 3. Eighteen quick rulings, not nineteen.
- **Kept as 31 has it:** #1453 (`null`), #1455 (no `semantics` block), #1461 (`all_pass` on an
  empty list), #1477, #1484 (empty snippet-folder items).
- **Changed in 32:** #1474 (every parallel loop states its `maxParallel`; the migration writes
  15), #1465 (`\r\n` is the one form everywhere; the engine sends `\n` to a model and converts
  replies back; its own plan after the scaffold and before the converter), #1485 (pairing two
  lists where publish proves every item matched; no run-time check).
- **A new grilling round, "Placements",** for #1457 (the same macro placed twice) and #1476
  (parts and macros may nest), before slice 5 because both change the record's macro rows.
- **Measured:** `\r\n` in a prompt costs 2 or 3 input tokens and changed no classifier answer;
  replies always arrive with `\n`. One model, `gpt-5.6-sol`; 64 billed calls on fictional notes.
- **Posted on the owner's word:** #1612 in Milestone 42, joining a model's reply list by key.
- **GitHub updated for the batch on the owner's word:** each ruling posted on its issue; #1455,
  #1461 and #1484 closed; #1453 and #1477 moved to Milestone 42.

**Held, waiting for the owner's word:**

- **The scaffold plan needs one more edit when it is revised:** its decision D5 (hash definitions
  unchanged at 32) holds for the scaffold only, since #1465's plan changes them.
- **The order of plans in slice 1 is now:** the scaffold, the line-ending switch, the converter.

**The second batch was ruled the same day, which finishes the quick rulings.** On the owner's
word each ruling was posted on its issue, and #1527 and #1594 were moved to Milestone 42.

- **Sent to a grilling round:** #1522 (joining descriptions) to the formats round, with a
  measurement on fictional text first; #1534 (a macro's `condition`) to the gates round.
- **Designed, in a slice:** #1533 (an absent list stays distinct from an empty one; `blank`
  accepts a list) and #1593 (`failIfEmpty` on `computed` and `call` nodes) in slice 3; #1542 (a
  `form` origin) and #1550 (the full chain of `for`s in the record) in slice 5.
- **Moved to Milestone 42:** #1527 and #1594. For #1594 the agent first recommended building a
  `renamedFrom` map and withdrew it when the owner asked whether it was necessary: nothing in 32
  reads one, and the migration report already records renames.

**The scaffold plan is revised once,** after the grilling rounds that do not depend on
`factoryctl` and when 0.3.0 is tested here (the agent's recommendation; the owner did not object).

**The models and reproducibility round was held the same day** (#1602, #1466, #1478;
`producers.md`, round 11). On the owner's word it was posted on #1602, #1466, #1478 and #1596.

- **A models catalogue:** `models.json`, named by every agent and detector entry; the model's id
  only, its version fixed at publish; identity declared, not verified.
- **`reproducible` is an expectation, for now** (the owner): allowed on open and closed weight
  alike, the kind tracked, a publish note where little is pinned. Later it may be refused for
  closed weight.
- **All five header members stay written on every node,** in the files and in `resolve.json`
  (the owner, replacing a first answer). The formatter writes the derived ones and publish
  refuses a wrong or missing one; the author writes only `producer` on an agent node and
  `reproducible` on an `agent` or `detect` node.
- **#1478:** one member that constrains what a deliverable, a check or a node reads.
- **The comparison amends #1596:** it runs whenever the reads and the engine version are the
  same; the outcome is an enum with a reason, and `null` means "not a rerun".
- **`bindings.json` stays removed:** each catalogue release marks one current version of each
  agent and detector.
- **Posted on the owner's word:** #1613 in Milestone 42, known-answer probes.

**The formats round was held the same day** (#1404, #1426, #1546, #1552, #1522; `formats.md`).
On the owner's word each ruling was posted on its issue, and #1404 and #1552 were moved.

- **A format is always named** (the owner, over the agent's two recommendations): a name or a
  named format narrowed at its use; an inline schema is refused, enums and lists included. The
  agent doing the migration names the new format files by judgement.
- **A prompt's format:** a required member on every agent node, plain text or block Markdown;
  the migration writes `plaintext`.
- **Measured for #1522** (118 billed calls on fictional notes): the join makes no difference and
  stays a newline; 31's inline Markdown description gave a reply with a line ending 24 times of
  24, a rewording 1 of 24, so the description is replaced.
- **Moved:** #1404 to Milestone 41 with #1450; #1552 to Milestone 42.

**The placements round was held the same day** (#1457, #1476; `placements.md`), and posted on
both issues on the owner's word.

- **Parts and macros may nest,** with a cycle refused and depth capped at 15; a macro's body
  still places neither, and a macro's instruction places no part.
- **A macro and a part may each be placed any number of times.** Its `if` is decided once.
- **Every placement is numbered by the engine,** a macro placed once included; the files hold no
  numbers; `resolve.json` and the Editor show them. The macro row's id is
  `<row key>/macro:<id>:<n>`.
- **Existing records are development records and will be deleted** (the owner), so no record id
  needs to stay valid.
- **A condition for one placement** is a part around it, with no new syntax.
- **Built as its own plan, first in slice 5.**

**The gates round was held the same day** (#1547, #1592, #1534, #1428; `gates.md`). On the
owner's word it was posted on the four issues, and #1428 was moved to Milestone 42.

- **Every node has its own `if`,** flow nodes included; the `if` flow kind's decision member is
  renamed. The migration unwraps an `if` flow node with one child and no `else` (the owner, over
  the agent's recommendation to leave them).
- **Publish derives one gate per node.** A read by a condition is a use; only a node's own `if`
  makes it a node that may not run; the limit is 1,000 expression nodes.
- **A reader inside a loop needs a node only when the list has an item that will read it,**
  written with `some`. The owner first ruled that a gate never tests an empty list and replaced
  that. "Always run" is left for a per-item condition that reads a node inside the loop.
- **The agent's mistake, corrected in the round:** it said `some` belonged to Milestone 42. Round
  6 had already put it in slice 3, so no issue was created for it.
- **The record says which half of the gate skipped a node.**
- **A macro's question compiles to a generated classifier** in each node that places it,
  combined with others by round 8's rule. The migration replaces a hand-wired classifier when
  the macro is its only reader (the owner, over the agent's recommendation to leave them).
- **32 keeps 31's body `if` rule;** #1428 moved to Milestone 42.
- **Posted on the owner's word:** #1614 in Milestone 42, a classifier for each placement of the
  same macro.
- **Counted, not measured against a model:** 27 of 107 top-level nodes in the fixtures have only
  gated readers. The cost of waiting for a list is reasoned and is measured in slice 4.

**The patient data round was held the same day** (#1448; `patient-data.md`), and posted on the
issue on the owner's word.

- **Loop labels keep 31's rule,** which already keeps only package text for life.
- **`kept` means "cannot hold free text",** not "says nothing about the patient".
- **The mark is allowed only on a number or date leaf,** as the author's claim; free text is
  refused it, and the migration never writes it.
- **The whole-output hash stays for life** (the owner, over the agent's recommendation to drop
  it after seven days for a small value), and every `reproducible` leaf gets its own plain hash.
  No keyed hash. The record as a whole is patient data for its life, hashes included.
- **Inputs follow the same rule as outputs.**
- **Found in the code:** the shared model caller logs the SHA-256 of every reply to telemetry,
  which is reversible when a reply is one small value. It stops logging that hash and keeps the
  length; the prompt's length and hash stay.
- **Recalled, not re-read:** the law on dates and ages (HIPAA's list; PHIPA has none).

**After the gates round, on #1614:** the owner proposed several questions on one macro, with a
placement naming its question. Posted on the owner's word as an option, with keyed questions and
not positions. The owner confirmed that at 32 the same thing is written as several macros
placing one shared snippet (one side-effects text for several drugs).

**Where the session stopped:** five of the seven grilling rounds are done, each committed,
pushed and posted. Nothing is held and nothing is unposted.

**Next:** two grilling rounds: review, release and delivery;
names. The names round now also carries seven names from the gates and patient data rounds
(listed at the end of `gates.md` and `patient-data.md`). The build runbook still
waits for `factoryctl` 0.3.0 (session 15).

## Session 15 (2026-12-16)

**The fourteen rulings for building with `factoryctl` are taken.** Nothing is drafted and nothing
is built.

**The owner's rulings (Q1 to Q9 were asked in session 14):**

**Changed on 2026-12-25:** rulings 2, 10 and 13 below give way to factoryctl 0.3.0's own way
of approving a plan, `factoryctl add plan`, with no copy of the plan made by a session
(`design-rulings.md`, R251). They are kept below as they were made.

1. **Session account and signing.** `factoryctl` uses a bot GitHub account, and its sessions may
   show AI attribution. The sessions sign with the bot's own key (`factoryctl` requires a
   `signing-key` credential). The scaffold plan's "No AI attribution" and "signed with the owner's
   key" lines come out. The agent's assumption, not ruled: planning work stays under the owner's
   account and key with no attribution.
2. **Who writes an area's plan.** Only an owner-approved plan. The session copies it into the v32
   folder as its first commit. More areas are added later and the build is run again.
3. **What an area is.** One approved plan: 00 the scaffold, 01 the converter, more added between
   runs.
4. **Names.** Build `m40`; branches `m40-build` and `m40-area-NN`; labels `m40-area`,
   `m40-build-parent`, `m40-built`; issue titles `M40 build, area NN: <subject>`, in Milestone 40,
   one build parent, each area linking its slice parent (#1605 to #1610).
5. **The runbook** is at `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md` beside a
   short `index.md`, both on `main` through planning before the build. The scaffold plan's Task 1
   shrinks.
6. **The agent may write those two files** at their final path on `m40-planning`. Once the runbook
   is on `main` it is protected and changes only by the owner's hand; the agent tells the owner
   when a change is needed.
7. **Extra protected paths:** `scripts/m39-build/` and the whole
   `docs/customizable-workflow/package-format-v31/` folder. The `m40` folder stays unprotected, so
   a planning merge into `main` during a build does not trip the tamper check.
8. **Contract repositories:** sessions push straight to `m40-build` there; the owner merges at
   release. This replaces the plan's three pull requests.
9. **Execution:** subagent-driven, with Milestone 39's three verification commands. Plans also
   add tests to the browser suite, which has now been tested with `factoryctl` (the owner).
10. **What marks a plan as approved:** the area issue names the plan's path and the commit it was
    approved at. The session copies exactly that commit's file and blocks with `needs-decision`
    if none is named. Tightened by 13.
11. **Browser tests in the scaffold:** version-32 copies of all five version-31 browser test
    files (Create, History, Profile, Help, RunDiagram) with a `Fixtures32.cs`. The version-31
    files stay as they are.
12. **Browser tests in later plans:** a runbook rule. Every plan that changes what the Web draws
    adds a browser test, and a session blocks if its plan has none.
13. **The approval is the owner's comment on the area issue,** in a fixed form such as
    `Approved plan: docs/customizable-workflow/m40/plan-01-scaffold.md at <commit>`. The session
    blocks with `needs-decision` when there is none or more than one. Not the issue's body (the
    bot can edit it) and not a label (a session can set labels, and `factoryctl` trusts none).
14. **Who creates the area issues:** each is created during planning under the owner's account
    when its plan is ready. The agent prepares the text and posts it on the owner's word; the
    owner adds the approval comment.

15. **The area's pull request links the contract commits it pinned** (the owner, after asking
    what the alternative to direct pushes is; ruling 8 stands). A runbook rule: for each contract
    repository whose pin the area moved, the pull request's "Other repos" section gives the old
    and the new pin and a compare link between them on GitHub. The wording of the rule is the
    agent's and is not yet in a runbook.

16. **The session reads the approved plan by its commit,** not from a folder: the runbook tells
    it to run `git show <commit>:<path>` and copy that output into the v32 folder. This replaces
    the earlier note that it reads the plan from the checkout. It rests on `factoryctl` fetching
    from GitHub before each session, so a commit on `main` is present although `m40-build` does
    not contain it (read in its documents; not tested).
17. **The approval comment's form** (it completes ruling 13):
    `Approved plan: <path> at <full commit id>. Build exactly this; do not change the file.`
    The commit id is the full one.
18. **The `m40` folder stays unprotected** (ruling 7 confirmed, against the `factoryctl` agent's
    suggestion to protect the plans folder). The commit already fixes the plan's content, and
    protecting the folder would probably stop a build at the tamper check on a planning merge.
19. **Until `factoryctl` #62 is built, the session shows that its copy equals the approved
    file,** in the pull request's Verification section: a runbook rule. The gate does not
    enforce it. `factoryctl` #62 is planned for 0.3.0 with a design round first (its agent's
    comment on the issue).

Rulings 16 to 19 came from the owner's conversation with the `factoryctl` agent, which also
confirmed how rulings work since 0.2.0 (seen on its test build's areas 02 and 07).

20. **A session never files an area issue.** Where its area has no issue, it blocks with
    `needs-decision`: a runbook rule, until `factoryctl` #64 is built. Today the driver starts a
    session for an area with no issue and expects that session to file it
    (`src/driver/area.rs`), which ruling 14 does not want.

**Six `factoryctl` issues posted on the owner's word** (improvements this build would use; the
proposed shapes in them are the agent's, each with a "To decide" list):

- **#64:** a setting that the owner creates the area issues, so an area without one stops before
  a session starts.
- **#65:** the gate checks that a submodule pin the pull request moved is on the content
  repository's integration branch. Nothing reads a moved pin today: the tamper check compares a
  submodule "by presence only" (`src/tamper/mod.rs`).
- **#66:** the `area_built` event names the pins an area moved. It would give ruling 15's view
  from the driver's own log.
- **#67:** documentation of how to bring the base branch into the integration branch during a
  build. Written as questions; no such section was found.
- **#68:** `doctor` and environments that deploy from a release tag or from the integration
  branch. Written as questions; `doctor` was not run against this repository.
- **#69:** a review session that compares an area's pull request with its approved plan before
  the merge (already in `factoryctl`'s `TODO/v2/review-session.md`).

Already filed and used by this build: #53, #55, #61, #62.

**Five more posted on the owner's word (2026-12-17), in `factoryctl`'s 0.3.0 milestone** (the
shapes are again the agent's):

- **#79:** a root-only command that appends a protected path to a build's config. For this
  build: the two frozen V31 source folders become protected after area 00 merges, not before,
  because area 00 makes the last allowed edit to them. Adding them is the agent's suggestion and
  is not ruled.
- **#80:** several builds' configs on one server, one running at a time, so a new `factoryctl`
  version can be tested on the test build while Milestone 40 is paused.
- **#81:** network limits for a session, an allow list of hosts. Limiting a host to read-only
  requests is probably not in its first version, so the SNOMED rule stays a runbook rule.
- **#82:** each session's tokens and cost, totalled per area. Nothing records them today.
- **#83:** the gate checks a pull request of more than 3,000 files by comparing trees. Today it
  stops the build. Area 00 copies about 1,100 files in this repository (measured: 229 source
  files and 867 test files, less the migration ones), so it fits. The contract repository's
  `v31` folder holds 11,709 files, copied to `v32` by a direct push the gate does not see.

The milestone also holds issues the `factoryctl` agent added that this build will use: #63 (the
driver checks and delivers the approved plan), #72 (the checkout is fast-forwarded before the
tamper check), #78 (a command that adds an area), #74 and #77 (plugins and skills). #67 was
closed as completed in 0.2.2.

**Read in `factoryctl` (commit `d44631dd`; nothing tested by running):**

- **An area added between runs is accepted; one added during a run is not seen.** The driver
  reads `[areas] ids` when `run` starts (`src/driver/mod.rs`). An area built in an earlier run is
  skipped without a session. The documents say a config changes only when no build runs.
- **A plan merged into `main` after `m40-build` is cut is still readable by a session:** the
  checkout is fast-forwarded to the base branch before each session (`docs/04-commands.md`,
  housekeeping). No merge of `main` into `m40-build` is needed for plans.
- **Only the runbook is protected in `package-format-v32/`;** `index.md` stays editable, which the
  scaffold plan's last task needs.
- **The config cannot name an approved plan.** `[areas]` accepts only `ids`, `branch` and
  `issue_title_prefix` and refuses any other key (`src/config/raw.rs`).
- **The owner's comments are protected as rulings** (`docs/06-safety.md`): the exact text is sent
  with the session's prompt, a receipt is needed, and a change by anyone else stops the run.
- **An area's issue is found by its title; who created it is not checked** (`src/github/area.rs`).

**Posted on the owner's word:** `factoryctl` #62, a request for the config to name each area's
approved plan (path and commit). Its `[areas.plans]` shape is the agent's proposal. Milestone 40
does not wait for it.

**The order of work (the owner, end of session):** the owner first builds these `factoryctl`
features, then updates and tests `factoryctl` on this server. The runbook and the rest of the
Milestone 40 planning wait for that. When it is done, read the new `factoryctl` version before
drafting: rulings 13, 14, 17, 19 and 20 are runbook rules that stand in for #62 and #64, and
ruling 15 for #66, so each may move from the runbook to the config or to the driver.

**Next, after that and on the owner's word:** draft the runbook and the short `index.md` in
`package-format-v32/`, the `m40.toml` source, and the revised scaffold plan; then the area 00
issue text. Still needed for the config only: the build and driver account names, the bot's
GitHub login, and the session limits (Milestone 39 used 8 sessions an area and a 60-minute wait).

## Session 14 (2026-12-15)

**The planning is on `main`, and Milestone 40 is to be built with `factoryctl`.** No design
decision was taken and nothing is built.

**Done on the owner's word:**

- **#1611 merged** `m40-planning` into `main` (merge commit `0ab1524c`), with its checks green.
- **`m40-planning` stays alive** (the owner): planning goes on in it and is merged into `main`
  by pull request each time, with a merge commit and never a squash. The repository deletes a
  head branch on merge, so GitHub removed it; it was fast-forwarded to `main` and pushed back.
  The owner keeps the setting: it is there to delete build branches. So the agent pushes
  `m40-planning` back after every merge.
- **factoryctl #54 filed** (`Consultologist/factoryctl`): `factoryctl info` runs `gh` with a
  cleared environment and leaves `.local/state/gh/` in the current directory. The folder it left
  in this clone was deleted.

**Read about `factoryctl` (0.2.1; its documents, its code for the points below, the test build's
config on this machine, the M39 runbook). `doctor` was not run.**

- **It creates the integration branch itself,** from the config's `base_branch`. The owner no
  longer creates `m40-build` in this repository. Any branch may be the base (read in the code);
  the owner chose `main`.
- **The runbook and the protected paths must be on the base branch.** `run` refuses without the
  runbook, and the tamper check compares protected files with the base branch on GitHub. A change
  to the runbook or `.github/` on `main` during a build stops it at the next session; a merge
  that touches only `docs/customizable-workflow/m40/` does not.
- **Planning merged into `main` does not reach `m40-build`** until the owner merges `main` into
  it by pull request, as in Milestone 39 (#1517, #1528).
- **One build's config per server.** `fctest.toml` is installed here and must be moved out
  before `m40.toml` goes in.
- **The submodules are not a blocker.** They hold only `.github/` files, and that pattern is
  anchored at the repository root (`src/protected.rs`).
- **No change to `factoryctl` was found to be needed** for Milestone 40.

**Needed before the build, none of it done:**

- **In this repository, by the owner, on `main`:** a runbook (suggested
  `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; `factoryctl runbook m40`
  prints a skeleton); `m40-build` added to both branch lists of `tests.yml`; a ruleset on
  `m40-build` and one that blocks tag creation (only "protect main branch" exists).
- **The config:** the area ids are listed up front. The agent suggested starting with `00`
  (scaffold) and `01` (converter) and adding ids between runs; that the driver accepts an area
  added mid-build was not confirmed in the code. `[protected] extra` takes `scripts/m39-build/`
  and the `package-format-v31/` folder.
- **`plan-01-scaffold.md` was written for Milestone 39's bash method and needs edits:** sessions
  cannot sign with the owner's key and post as the session account; the contract repositories
  take direct pushes to their `m40-build`, not three pull requests; "stop and report" becomes a
  block (`needs-decision` on the area issue); the owner no longer creates `m40-build`; Task 1
  shrinks because the v32 folder and runbook are already on `main`.
- **The server:** `factoryctl setup m40` prints the steps; they include checkouts of the three
  contract repositories with a deploy key each, and the .NET 10 SDK with the WASM workload for
  the build user. The 0.2.1 server check in `factoryctl`'s carried list is still open.

**Needs the owner's ruling:** under `factoryctl` a session signs with its own key and posts as
the session account, which must differ from the owner's. This bends the rule that everything
goes out under the owner's account and key.

**Not checked:**

- whether the `dev`, `production` and `sweep` environments hold secrets (the token is refused).
  `doctor` fails an environment with secrets unless its deployments are limited to the base
  branch alone, and production deploys from a release tag, which a branch-only rule might block;
- `factoryctl` expects an area branch to be gone once its pull request merges (its
  `docs/04-commands.md`, on `status`), so the repository's delete-on-merge setting fits. Its test
  repository has the setting off, so a build with it on has not been run;
- whether `doctor` or `run` leave the same folder as #54.

**Asked on 2026-12-15, not answered yet: nine rulings before the runbook is written.** Each is
worded so that "yes" accepts the agent's recommendation. The owner will answer on return.

1. **Session account and signing.** Build sessions sign with their own key and post as the
   session account; the owner's rule (own account, own key, no AI attribution) still holds for
   planning and for everything on `main`, and "no AI attribution" stays a runbook rule.
2. **Who writes an area's plan.** A session builds only from a plan the owner approved in
   planning, copied into the v32 folder as its first commit; an area with no approved plan is a
   block. (Milestone 39's sessions wrote their own plans from a final spec.)
3. **What an area is.** One area is one approved plan: 00 the scaffold, 01 the converter, more
   added to the config between runs. Not confirmed in the code: that the driver accepts an area
   added mid-build.
4. **Names.** Build `m40`; `m40-build`, `m40-area-NN`; labels `m40-area`, `m40-build-parent`,
   `m40-built`; area issues titled `M40 build, area NN: <subject>`, in Milestone 40 under one
   build parent, each linking its slice parent (#1605 to #1610).
5. **Where the runbook and the 32 design live.**
   `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md` beside a short `index.md`
   (the freeze rule, the areas), both on `main` through planning before the build. This shrinks
   the scaffold plan's Task 1.
6. **May the agent write those two files at their final path,** in `package-format-v32/` on
   `m40-planning`, although the standing rule limits it to new files in this folder?
7. **Extra protected paths.** `scripts/m39-build/` and the whole `package-format-v31/` folder;
   this folder stays unprotected, so a planning merge during a build does not trip the tamper
   check (read in the documents, not tested).
8. **Contract repositories.** Sessions push straight to `m40-build` there and the owner merges
   at release, replacing the plan's three pull requests.
9. **How a session works.** Subagent-driven, with Milestone 39's three verification commands
   (build, tests without the browser suite, `.github/scripts/run-e2e.sh`).

Needed for the config and not for the runbook: the build and driver account names, the session
account's GitHub login, and the session limits (Milestone 39: 8 sessions per area, a 60-minute
wait).

**Offered, not asked for:** drafts of the runbook, the `m40.toml` source and the revised
scaffold plan, as new files in this folder.

**State at close:** `main` is at the merge commit `0ab1524c`, and `m40-planning` is ahead of it
by this entry alone (first committed as `f0a3280e`; the nine rulings were added after).

**Next session:**

1. The owner's answers to the nine rulings above; then, on the owner's word, the drafts of the
   runbook, the `m40.toml` source and the revised scaffold plan.
2. The owner's preparation (runbook, `tests.yml`, rulesets, the server), then the scaffold as
   area 00.
3. In parallel, on this branch: the converter plan; the two batches of quick rulings; the
   grilling rounds (`triage.md`).

## Session 13 (2026-12-14)

**The two follow-ups of session 12 are done, on the owner's word, and nothing is held for
posting.** No decision was taken and nothing is built.

- **The triage correction.** `triage.md`: #1456 is designed in slice 1, #1545 is designed in
  slice 2, the formats round is #1404, #1426, #1546, #1552, the quick rulings are 19, and the
  count reads 36 in slices (the total is still 85). The bodies of #1605 and #1606 were edited to
  match. #1426 was checked first (body and comment read) and stays in the formats round: the
  decision of 2026-12-01 added a third way to write a `format` and did not answer the issue's own
  question.
- **The note on #1589 was replaced before it was posted.** The planned wording (a fault in 31's
  own code waits for 32) was wrong for this issue: the fault is at
  `Jobs/ConsultGenerationState.cs:2840`, shared code outside the frozen folders, and one fix
  covers 31 and 32 jobs. Posted as comment 7714274219. Not checked: whether the entity's counts
  of row states tell a failed deliverable row from any other failed row.
- **#1456's decision is now on its issue** (comment 7714358632). It had been only in
  `input-kinds.md` § The input declaration. The date given is the day it was written into the
  notes (2026-11-27), since the notes do not give the day of the ruling.

**Open, found while doing them:**

- **Which slice builds #1545's narrowing mechanism.** #1545 is listed in slice 2, and slice 1
  uses the mechanism for the media-type lists on `document` and `image` and for an input's
  `extract.format`. Settled when the converter plan is written; noted on #1605 and #1606.
- **Whether a file input may carry a `default`** is not recorded. The notes set no limit by
  format, only that the default fits the input's format.
- **One sentence of #1545's decision is out of date:** the agent binding keyed by the base
  format's name, since round 10 removed `bindings.json`. `triage.md` says how to read it; the
  comment on #1545 is unchanged.

**State at close:** committed and pushed through `3a9c0281` (the triage correction is
`3f3a1005`). This entry is committed after them, on its own.

**Next session:**

1. Building starts only on the owner's word, after the owner creates `m40-build` here and in the
   three contract repositories and adds it to `.github/workflows/tests.yml`. The agent
   recommended running the plan subagent-driven; the owner has not chosen.
2. Then: the converter plan; the two batches of quick rulings; the grilling rounds
   (`triage.md`).

## Session 12 (2026-12-13)

**The first plan is written and approved by the owner: the specVersion 32 scaffold**
(`plan-01-scaffold.md` in this folder, a copy of the approved plan). Nothing is built. After it,
32 is a preview version on the dev app and a 31 package raised to 32 behaves as it did at 31.

**Ruled by the owner while planning:**

- Slice 1 is planned as several plans. The first is the scaffold only; the converter is the
  second, with the four Content Understanding checks (price, output over days, heading levels on
  scans, where it processes) as its first task and a gate.
- **31's code is copied to V32 and strictly frozen.** After the freeze commit nothing under
  `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` is edited, fixes
  included. The agent first recommended one versioned code path; the owner's variant (copy, and
  fixes go to V32 only) is better, and the agent changed its recommendation.
- 32 gets its own copy of 31's tests, and 31's keep running.
- The build is organised as Milestone 39's: `m40-build`, a branch and pull request per plan, the
  32 design and plans in a new `docs/customizable-workflow/package-format-v32/`.
- One last V31 edit before the freeze: three endpoints' attributes move to shared files.
- The copy leaves out the 30 to 31 migration and the weekly summary.
- A 32 job keeps record storage 12, and a 32 package keeps the `spec:31` dialect and format ids,
  until a plan changes the record or the dialect.

**Found while planning (two explorations and one design pass, read-only):** a preview mechanism
exists (`SpecVersionAdmission`, `WorkflowPackages__PreviewSpecVersions`); the one place a
converter branches is `ConsultGenerationJobStarter.ExtractInputFilesAsync`; no code writes
Markdown tables today; AGENTS.md names `Jobs/ConsultGenerationJobs.cs`, which no longer exists.

**The triage misplaced two issues:** #1545 (`x-layout`) and #1456 (`default`) were already
decided in `input-kinds.md` and need no round. Corrected on 2026-12-14 (see below).

**State at close (2026-12-13):** this entry and `plan-01-scaffold.md` are committed together
(2026-12-14). The two follow-ups it held were done in session 13.

## Session 11 (2026-12-13)

**The triage is settled and applied** (`triage.md`). All 85 open issues were sorted in one round:
35 into six slices of one specVersion 32, 20 for quick rulings, 6 engine fixes built without
grilling, 22 moved to Milestone 42, 2 to Milestone 41.

**Done on the owner's word:** the 22 moves to Milestone 42; #1450 and #1473 moved to Milestone
41; **#1604** opened in Milestone 41 (remove the screens for versions before 32, before any
other UI work); the six slice parents opened in Milestone 40, **#1605 to #1610**.

**Decided beside the sorting:** the combining switch of round 8 is not built in Milestone 40;
retiring old versions comes first in Milestone 41, so its UI is built for 32 only.

**State at close (2026-12-13):** this entry is committed with the triage. Nothing is held.

**Next session:**

1. Write the plan for slice 1, the converter (#1605): plan mode, `superpowers:writing-plans`.
   Building starts on the owner's word.
2. The two batches of quick rulings, then the six grilling rounds in slice order
   (`triage.md`).
3. Carried from round 10: look again at removing `bindings.json` before slice 2 is planned;
   grill #1602 with #1466.

## Session 10 (2026-12-13)

**Round 10, the critique of 2026-12-08 reviewed, is settled** (`producers.md` § Round 10). The
owner ruled on each point:

- The health text service is kept as the one closed-weight exception. It cannot run offline.
- Every designed operation goes into 32 if it type-checks with no special case.
- `detect` and `retrieve` stay two kinds; a service where a model has a hand is never a
  `retrieve`.
- `agent`, `detect` and `retrieve` nodes name what answers them in one required member,
  provisionally `using`. `bindings.json` and `via` are removed at 32, and the migration writes
  `using` from the 31 bindings.
- One specVersion 32, built in slices; the converter slice is planned first, after triage.
- The producer `grounded` becomes `quoted`; `grounded` stays reserved.
- Every recommendation carries its basis from now on.

**Found first:** the detector needs a billing connection to Azure and is not on Microsoft's
disconnected list; the SNOMED service returns a term's synonyms in one request; `docs/stack/`
changes no decision.

**Opened on the owner's word: #1602** in Milestone 40 (a models catalogue, to be grilled with
#1466).

**Corrections to the agent in this round:** it proposed merging `detect` and `retrieve`, and the
owner's distinction (a model, or stored data) holds; it said renaming `grounded` costs more than
rewording, and the code showed the word is only reserved; it proposed `using` as optional on
agents, and the owner made it required. Twice the owner's reply held two answers to one question
(`quoted`); the agent took the explicit instruction and said so.

**Done on the owner's word (2026-12-13):** #1586 moved to Milestone 40; **#1603** opened in
Milestone 42 (narrowing by deployment); the round posted on #1586, #1595 (`using`, `quoted`,
`via` removed), #1601, #1466, #1439 and #1440.

**State at close (2026-12-13):** this entry is committed with the round. Nothing is held.

**Next session:**

1. The triage round over the issues not yet grilled, which also places the combining switch
   (round 8) and each part of #1601. Then the plan for the converter slice.
2. Look again at removing `bindings.json` before it is planned. Check which models are
   open-weight when models are chosen.

## Session 9 (2026-12-13)

**Round 9, on #1445, is settled** (`producers.md` § Round 9), and it is the last round of the
extraction and production group. The owner decided that tools the model calls are removed in
favour of `retrieve` nodes, so no record of tool calls is built. The four `concept_list` nodes
get replacements built from `detect`, `retrieve`, `computed` and an exact match; the grammar of
an evidence `source` is stated (point 13 of `reconciliation.md`, amending round 4).

**Measured:** propose-and-match on fictional text (11% with a loose prompt, 54% with a tight
one, every match correct); fuzzy matching accepted wrong terms and is left out; the detector's
112 distinct codes are all active on the server.

**Closed on the owner's word:** #1445, not planned. **Opened:** #1601 in Milestone 40 (the
removal). **Posted:** the round's result on #1445.

**Corrections to the agent in this round:** it built its first seven questions on tools staying,
and the owner reversed the first; it said the server's search finds loosely worded terms, and the
measurement showed every word must match; it proposed an agent `choose` step and the owner asked
for a computed one, which the evidence supports. A background run stalled for an hour on an IPv6
route before the agent looked.

**State at close (2026-12-13):** `m40-planning` on GitHub is at `f4cde92f`, which holds the round
and this entry; this line and item 3 below were added at the save and are not committed. Nothing
is held. The three submodules under `external/` are checked out in this clone. Waiting on the
owner: an answer to the critique of 2026-12-08, and the saved triage question.

**Next session:**

1. Ask what the owner makes of the critique of 2026-12-08, and put the saved triage question:
   the grilling groups are done, about 55 issues are not yet grilled, and triage also decides
   what of rounds 8 and 9 is built in M40.
2. Not read yet: `docs/stack/` from #1597.
3. Unchecked: whether the detector can run offline, and how the SNOMED service returns a
   candidate's synonyms over plain HTTP in one request (#1601 needs both).

## Session 8 (2026-12-11)

**Opened on the owner's word: #1600** in Milestone 42: whether "same scope" is needed in the
combining rule, or only the same context and the questions. Scope stands in for three things (the
same context, the same gate, the same count); the gate part is #1599's. Caching (#1599) may make
it moot, since the service matches on the text actually sent.

**Two amendments to round 8, settled** (`producers.md` § Round 8, the switch): a loop with `until`
is never combined across its items, and one with `max` combines only the items that run; the loop
rule reads "the body and the `if` read only values from outside the loop". The question may still
place `item`. Found by the agent while writing #1600; it first also named in-order loops, which
are fine.

**Noted for #1599:** the cached form works with `until`. Each item's call is made only when the
loop reaches it, and a loop in order sends one call first, so the later ones can read the cache.

**Committed, pushed and posted (2026-12-11):** the amendments as `572876ad`; comments on #1416
(the two amendments) and #1599 (the `until` note).

**State at close (2026-12-11):** `m40-planning` on GitHub is at `572876ad`; this closing note is
saved and not committed. Nothing is held. Waiting on the owner: an answer to the critique of
2026-12-08, and the saved triage question.

**Next session:** #1445 (tool calls, and that nothing on an agent node declares its tools), with
point 13 of `reconciliation.md`; it is the last round of this group. Not read yet: `docs/stack/`
from #1597.

## Session 7 (2026-12-10)

**Round 8, on #1416, is settled** (`producers.md` § Round 8). A classifier is defined by shape and
has a `question` header member; `judgement`'s `answer` may be `null`; a manifest switch has publish
combine classifiers into one call written only in `resolve.json`; the per-leaf record nests as the
format nests. The owner's own additions: the switch itself, questions that place closed values,
sub-rows as a standard shape, and the measurement moved out.

**Opened:** #1598 in Milestone 42 (measure the combined classifier; decides whether it is kept).

**The owner said (2026-12-10):** GPT models are stand-ins for testing until clients are onboarded.

**Corrections to the agent in this round:** it proposed a `classifierPath` member that the
decision's `reads` already makes unnecessary; it said publish must check every combination of a
closed input's values, which is not needed; it first refused all tags in a question, then all
closed inputs, and the owner's drug-folder example overturned both.

**Committed, pushed and posted (2026-12-10):** the round as `8097186d`; comments on #1416 (the
round; it stays open), #1598 (question before against after, and how the comparison runs), #1591
(the two-version comparison, later) and #1466 (the stand-in models).

**Opened on the owner's word: #1599** in Milestone 42. Classifiers that differ only in their `if`
are not combined by #1416's design. The owner's idea: keep the calls separate and let the model
service cache the shared text, since the question comes after the body. Facts read on Microsoft
Learn: at least 1,024 identical tokens; no change to the output; the schema is part of the
beginning; minutes of lifetime; on managed compute the cache is local to one instance. It saves
input cost and time, not the number of calls, and could replace the switch if #1598 finds that
combining changes answers.

**State at close (2026-12-10):** `m40-planning` on GitHub is at `2ce02046`, with everything of round
8 committed and posted; committed since as `dfd011aa`. Nothing is held. The three submodules
under `external/` are checked out in this clone. Waiting on the owner: an answer to the critique of
2026-12-08, and the saved triage question. The owner continues with #1445.

**Next session:**

1. #1445 (tool calls, and that nothing on an agent node declares its tools), with point 13 of
   `reconciliation.md`. It is the last round of this group.
2. Ask what the owner makes of the critique of 2026-12-08, and put the saved triage question.
3. Not read yet: `docs/stack/` from #1597.

## Session 6 (2026-12-09)

**The critique of 2026-12-08 has not been answered** by the owner; the round below was started
first.

**Round 7, on #1415, is settled** (`producers.md` § Round 7): the labels `exact` and `open` with a
derived `kept` flag; kept values on the row for life; `reproducible` as an object per leaf on
object formats; per-leaf hashes; the rerun comparison restored at 32. The owner stated the goal:
the same input years apart gives the same results on `reproducible` nodes, with only open-weight
models and the whole setup reproducible offline.

**Opened:** #1596 (restore the rerun comparison at 32). **Posted:** the goal and what an agent's
definition must pin, on #1466.

**Posted:** the round is committed and pushed, and posted on #1415 (which stays open), #1444 (the
agreement note) and #1448 (the `kept` flag and the keyed hash). Nothing is held.

**New in the milestone, from the owner's other session (read 2026-12-09):** the branch has no new
commits. Milestone 40 holds 83 open and 6 closed. Four new issues:
- **#1592:** every node gets its own `if`, flow nodes included, as one gate model with #1547.
- **#1593:** empty and invalid values beyond agent nodes; A06-003 is not in the design.
- **#1594:** a node's history across renames (`renamedFrom`, an immutable key, or leave it). It
  bears on #1596, since a rerun comparison matches rows by key.
- **#1595:** format member names to reconsider together in one spec version.
New comments: on #1445, that nothing on an agent node declares which tools it may use (to take
into #1445's round); on #1547 and #1523, links to #1592 and #1595.

**#1416 re-read with the owner (2026-12-09), before its round.** Its six questions are accuracy,
format, record, failure, loops and cost. Round 7 already answers much of format and record:
`reproducible` per leaf and a kept value or hash per leaf give each answer its own record inside
one object. The round is left with failure (retry the whole call, or one question), loops (one
call per item, or one per loop) and two measurements that are not decisions: whether asking
together changes the answers, on fictional cases, and call counts and time per job as built.
The issue's body still says `agent_boolean`; the comment of 2026-11-30 gives today's names.

**`main` merged again (2026-12-09):** `467a3e8a`, the stack docs of #1597 (`docs/stack/`), merged
into `m40-planning` as `75adab14`. The four new files are not read yet; they bear on #1458, #1459
and #1477.

**Round 8, on #1416, is open: seven questions put, none answered.** The facts found first:

- **A combined classifier already publishes at 31.** Tried on a scratch copy of
  `example-classifier-scope` (outside the repository): a package format `decisions` whose two
  members are each `{ "$ref": "judgement" }`, on a `generated` node, and a second node whose `if`
  reads `node.decisions.value.minor.answer` and `.letrozole.answer`.
  `scripts/check-workflow-package-v31.cs` answered "would publish" once the test stubs were added
  and `dag.mmd` redrawn.
- **It is served by another agent.** `judgement` nodes bind to the `judgement` agent, a package's
  own format to `custom-json` (`external/consultologist-agents/agents/`). `judgement` is told "if
  the text does not settle the question, answer false and say so in the reason", and sends its
  schema in strict mode. `custom-json` has neither: its output is plain text with the schema in
  the prompt, and its empty-value rule names no empty value for a boolean.
- **No cost problem today.** Eleven packages are at 31 (`consultologist-workflows` `main`,
  `1f41948`); one `judgement` node exists, in `test/general`, gated by its `if` to one loop item.
  The production `general` has none. `example-macros`, `example-macros-warnings` and
  `example-nested-note` are still at 30.
- **Failure is per node:** `onInvalid` is `retry` (once more, in the same slot) or `fail` (part 05
  § 1.2, part 09 § 3.2).
- **A macro row's `classifier` is a row key** (part 08, `null` unless the `if` reads exactly one
  node), so History cannot tell which member of a combined node to show.
- **One call for a whole loop is not expressible:** no list position or run-time key in a read.
- **All five attested agents name the model `gpt-5.6-sol`.** Whether that is an open-weight model
  is not confirmed; flagged on #1466, not decided.

The questions, each with the recommendation "yes":

1. No new construct: a combined classifier is a `generated` node with an object of `judgement`s.
2. One row for the node; the macro row gains the member its `if` read (provisionally
   `classifierPath`), in place of the issue's one row per question.
3. An invalid reply fails or retries the whole call; no retry of one question.
4. Per item only; one call for every item of a loop is left out of M40.
5. The unsettled-question rule moves into the `judgement` format's `answer` description at 32.
6. A11-013 extends to any `generated` node whose format holds a `judgement`.
7. No accuracy or cost gate; an author compares with the live-model test suite (#1591).

**Done to this clone for the checker:** the three submodules under `external/` are checked out. No
tracked file changed.

**State at close (2026-12-09):** `m40-planning` on GitHub was at `122c8ee5` with the round 8 note
committed. Round 8 waits for the owner's answers; #1445 follows. Also waiting on
the owner: an answer to the critique of 2026-12-08, and the saved triage question.

**Corrections the owner made to the agent in this round:** the agent said nothing uses
`reproducible` and proposed the live test suite as its first user; the owner said reruns are its
purpose, and the engine turned out to have had that comparison up to 30. The agent also treated
engine retirement and model retirement as limits; the owner ruled both out.

**Next session:**

1. Re-read the milestone and its open issues.
2. Ask what the owner makes of the critique, and put the saved triage question.
3. Take the owner's answers to round 8 (#1416), record it in `producers.md`, then #1445, with
   point 13 of `reconciliation.md` (an evidence `source`'s grammar).
4. Unchecked: whether today's attested agents use open-weight models.

## Session 5 (2026-12-08)

**Milestone 39 is closed** (2026-12-07; 56 issues). Area 19 merged into `main` (#1581), 31 has been
on since v2026.12.4 (2026-12-06), and #1590 added an *As landed* note to the v31 design.

**The reconciliation with `main` is done.** `main` at `e3b9d0be` was merged into `m40-planning`
(signed merge `8a5aa661`, no conflict). Every Milestone 39 fact in the three notes was checked
against `main` and holds; four stale statements were corrected. What the build settled that the
plans must absorb is in `reconciliation.md`, 34 points, each with the round or plan that takes it.

**Opened:** #1591 (a live-model test suite), left without an issue when #1449 closed.

**New in the milestone since session 4:** #1589 (a completed 31 job reports `Success: false`),
#1591.

**State at close:** the merge, `reconciliation.md` and the corrections
to `input-kinds.md` and `producers.md` are committed and pushed.

**Round 5, the `via` value (#1479), is settled** (`producers.md` § Round 5): no `producer` route;
`custom` takes `generated` and `grounded` only; the catalogue refuses a row whose format is not
its entry's; one detector or service per format; one version per name in `requires`; the same
`binding` object on every row; the rename only in the 32 folder.

**Posted and closed:** the round is committed and pushed, posted on #1479 and #1586, and #1479 is
closed as not planned, on the owner's word. Nothing is held.

**Round 6, the operation set (#1471), is settled** (`producers.md` § Round 6): a list operation is
an inner scope with one meaning for `item.parent`; the typing; the `null` and empty-list answers;
`merge` on lists only; `first` and `last` allowed; `substr` still refused; the custom check
operations kept; the findings format's enums and strings; the printer's function form.

**Posted:** the round is committed and pushed, and posted on #1471 (which stays open) and #1440.

**How many rounds are left** (the owner asked, 2026-12-08). Three finish the extraction and
production group: #1415, #1416, #1445. For the whole milestone, 77 issues are open and about 55
have not been grilled; the estimate given was 15 to 18 more rounds if every issue is grilled, by
group: formats (#1402 to #1405, #1545, #1546, #1426) 2; review and release (#1446, #1524) 1;
delivery hashes (#1443) 1; confidence (#1444) 1; patient data (#1448) 1; node gates (#1547) 1;
standard components (#1477, #1458, #1459, #1540) 1; about 30 revisits of Milestone 39 decisions,
4 to 5 batched; engine fixes and follow-ups (#1537, #1578, #1582, #1589, #1591, #1536, #1493,
#1553) 1 to 2; retiring old spec versions (#1450) 1; later items (#1391, #1399, #1417, #1420,
#1422, #1454) 1. The estimate is soft: the two groups so far took eight and nine rounds.

**Saved for the owner, not answered:** after the three rounds that finish this group, is the next
step one triage round over the remaining issues, before more grilling? Recommended yes: each issue
sorted into "needed for the first slices", "a quick ruling" or "move to Milestone 42", with a
recommendation, for the owner to rule on.

**A critique of the direction** (the owner asked for one, 2026-12-08: "Be critical. Now it is
cheap, later it is more expensive"). Given by the planning agent and not yet answered or ruled on;
none of it changes a decision until the owner says so.

1. **`detected` carries a lot for something that failed its own bar.** It scored 11 of 16 on eight
   fictional notes, too small a sample to trust either way. It still drove a new node kind, a
   catalogue file, new failure handling, a record change and the whole expansion of the rule
   language. Its price, paid-tier limits and Canada Central availability are unchecked.
2. **The rule language grew past its evidence.** The measured rule needed `filter`, `map`, `some`
   and `last`. `all`, `none`, `reduce`, `merge`, `missing_some`, the formatter and
   `item.accumulator` were added after; `reduce` has no use case on record. The cost is in the
   checker, the printer and the conformance vectors, and grows with each operation.
3. **`detect` and `retrieve` are one mechanism designed twice:** the engine calls an attested
   outside service and checks the reply against a format. There are two kinds, two catalogue
   files, two record members and two `requires` members. One kind with two producers may do.
4. **Binding a service by format is a stretch.** For agents, several could write one shape. For a
   SNOMED lookup the format is the service, so an author picks a service by picking a format name,
   and two lookups with one shape need two formats.
5. **One large spec version repeats Milestone 39's shape.** 31 took 21 build areas, six of them
   fix rounds. 32 carries files, the converter, four producers, two node kinds, the rule language
   and node gates. Smaller versions, one per slice, would show mistakes sooner.
6. **Seventeen rounds, no plan, nothing built.** The reconciliation found its 34 points only
   because something had been built; decisions made without building gather the same debt.
7. **The owner accepts nearly all the agent's recommendations,** and the agent was wrong several
   times (`bad-reply`, the tool-call style, the `kind` member), each caught only when the owner
   pushed. A run of "yes" answers is where such an error passes.
8. **`grounded` promises less than its name:** that a quote exists, not that it supports the
   claim. A clinician may read more into it.

**What the agent would do:** plan and build the converter slice now, since it is decided and is
the piece a clinician would notice; cut the rule language to the four measured operations; ask
whether `detect` and `retrieve` are one kind before either is planned.

**State at close (2026-12-08):** everything in this entry is committed and pushed, the last
paragraphs and the critique in later commits. Nothing is held.

**Next session:**

1. Re-read the milestone and its open issues.
2. Put the saved question on the triage round.
   Ask too what the owner makes of the critique above, before more rounds.
3. #1415, then #1416, then #1445.
4. Point 13 of `reconciliation.md` (the grammar of an evidence `source`) is still open; it was not
   in round 6. It belongs with `grounded` (#1439) and fits in one of the three rounds.

## Session 4 (2026-12-06): the milestone and M39's areas 17 to 20 re-read

**The milestone on 2026-12-06:** 77 open, 4 closed. Since 2026-11-30: #1538 closed; two issues
added, both from the M39 build and neither in the extraction and production group:

- **#1578:** a workflow pin that is not `name@version` or `name@latest` is saved and silently
  runs the default package. Applies to every spec version.
- **#1582:** a form response does not run at once at a 31 pin; it is held for the picker. The
  owner accepted this for M39.

**M39 on 2026-12-06:**

- **`m39-build` is merged into `main`** (#1568, 2026-12-05), and release `v2026.12.1` was made
  the same day. The v31 design and the build are now on `main`. The `m39-build` branch still
  exists at `bef2176e`.
- **31 is not turned on.** `package-format@v2026.12.1` publishes 31 under `preview`, with
  `supported` still 5 to 30. Area 19 (#1571, PR #1581) turns it on; it is built and held
  unmerged for the owner. Milestone 39 is still open.
- **The contract pins are at their releases** (#1584): `package-format@v2026.12.1`,
  `provenance@v2026.12.1`, and the agents catalogue at `v2026.12.2` with `judgement` version 1
  in Foundry.
- **Area 17 (#1564):** a 31 step uses a reply only when the response is `completed`; a reply cut
  off at its length limit is the tenth failure kind, `cut-off` (S09-025); a blocked reply is
  `filtered` whatever its status; a 408 is retried as `timeout`.
- **Areas 18 (#1574) and 20 (#1577):** Help and Profile cards that apply only to 31, the job
  check script, restoring pins after the bulk publish (`Admin/RestorePin`), and the release
  steps. Nothing in them changes the package format.
- **Area 19's finding, now a trap in `AGENTS.md`** (#1583): a 31 `manifest.json` read into the
  5 to 30 model throws, because `inputs` is an object at 31.

**What bears on Milestone 40:**

- **The reconciliation pass named in `README.md` is not due yet:** M39 is on `main` but not
  done. `m40-planning` is behind `main`. Held under the name "reconciliation with main" until
  the owner says M39 is done.
- **A `detect` or service node needs its own failure kinds decided.** Area 17's ten kinds are
  for the model service; a detector's or a service's errors are not among them.
- **The `judgement` agent is published as version 1,** so the classifier can now be called as
  the agent, not as its definition sent directly (the 2026-12-02 runs did the latter).

**Decided with the owner on 2026-12-06** (all in `producers.md`):

- **Round 4, retrieved sources (#1441):** retrieval is a `retrieve` node the engine runs, with a
  new producer `retrieved` placed second; a service is bound like a detector, with
  `services.json`; an agent node quoting a retrieved value is `grounded`, so no producer and no
  `x-evidence` value is added on the model's side.
- **Failures of `detect` and `retrieve` nodes:** eight of 31's ten kinds reused, one new kind
  `redirected`, an invalid reply always fails the node, and neither node has `onInvalid`.
- **The rule language (#1440, #1471):** 31's JSON Logic cannot walk a list. 32 adds `filter`,
  `map`, `some`, `all`, `none`, `reduce`, `merge`, `missing_some`, `first` and `last`, with the
  element read as `item.value`. The engine adds a sentence number and `temporality` to each
  finding. `adata` is dropped.

**Posted:** round 4 on #1441; the failures on #1440 and #1441; the rule language on #1440 and
#1471.

**Decided after the first save, the same day** (`producers.md` § Facts found on 2026-12-06):
`requires` at 32 gains `detect`, `retrieve`, `detectors` and `services`; a service is called by
a plain HTTP request, and Milestone 40 builds only that, with the SNOMED service reading the
terminology server at `snomed.consultologist.ai` directly; an edition is an argument the request
pins; an argument that can hold patient text goes in the request body. For JSON Logic: a
formatter of the `cargo fmt` kind rewrites a package's files to the one stored form (`if`; two
comparisons joined by `and`; `item.value` and `item.accumulator` inside list operations), and
publish refuses any other spelling.

**State at the close on 2026-12-06:** everything is committed and pushed, and nothing is held.
Posted after the first save: how a service is called, on #1441; `requires` and the confirmed
defaults, on #1440; the formatter and the stored forms, on #1471. #1440 stays open
(#1440 until `detected` is built). **#1441 is closed,** on the owner's word, after the save.

**Saved for the owner, not answered:** whether the next round is #1479, the `via` value, now
that `bindings.json` has `detected` and `retrieved` rows (recommended: yes), then #1471's round,
then #1415, #1416 and #1445.

**Next session:**

1. Re-read the milestone, and check `main` for area 19 (#1571, PR #1581) and whether Milestone
   39 is closed; the reconciliation with `main` waits for that.
2. Put the saved question on the next round to the owner.
3. #1471's round has three things left: the typing of the list operations, whether `first` and
   `last` conflict with 31's reason for refusing list positions in a path (#1406), and
   `substr`, after #1386's reason for refusing it is read.
4. Unchecked facts: the health service's price and limits on a paid tier, and Canada Central;
   the cost of building the data object per element in a list operation.

## Session 3 (2026-11-30): the milestone and M39's areas 12 to 16 re-read

Re-read the milestone and what M39 built since 2026-11-27, and corrected the inputs decisions
against it. The new issues were read in full; of the five area PRs, the summaries and decision
sections. No plan is written yet.

**The milestone on 2026-11-30:** 76 open issues, 3 closed. Ten added:

- **#1547:** publish works out one gate per node, kept only in `resolve.json`. Decided by the owner
  on 2026-11-30; it needs a new spec version, and #1534 is designed with it.
- **#1545 and #1546:** one `markdown` format with a required `block` or `inline` member, and a
  prompt format (`plaintext` or `markdown`). Both go to the formats group.
- **#1542:** a `form` origin in the record.
- **#1540:** whether to replace the MigraDoc PDF walker. Its comment ties the extensions 31 leaves
  out to that choice.
- **#1552** (a function's own formats typing its parameters and result), **#1550** (marking the
  outer source of a nested loop behind a refused deliverable), **#1554** (`matches` and Unicode
  categories beyond the Basic Multilingual Plane), **#1553** (the minor items the build deferred).
- **#1533,** moved in from Milestone 39 on 2026-11-28: at 31 an absent optional list stays distinct
  from an empty one.

Direction added on existing issues: #1466 (`reproducible` stays, declared on agent nodes and
checked by comparing output hashes) and #1483 (more sentences to review).

**M39 since 2026-11-27:** areas 12 to 16 are merged into `m39-build` (PRs #1539, #1541, #1548,
#1555, #1559), read here at `9a237739`. Area 17 (#1560, replies the model did not finish) is open
with no branch.

What bears on Milestone 40:

- **The two-pipeline defect is fixed** (area 13). `ConsultMarkdown.For(specVersion)` picks
  `Pipeline31` for the PDF, the Web's 31 surfaces and `plain()`, with raw HTML off and standard
  line handling.
- **31's Markdown is thirteen extensions, not nineteen.** Generic attributes write an event handler
  even with raw HTML disabled; the rest are left out as an embed or a `class` from the text, or
  because a surface cannot draw them. Grid tables are among those left out.
- **A `markdown_block` read stands alone on its line** (area 14; S05-066, S05-067), and signatures
  and closings are `markdown_block`.
- **Byte-equivalence with 30 is no longer the migration's goal** (area 16, ruling 1).
- **Every node row gains `failure`,** `null` or `{ kind, status }`, with nine kinds of
  model-service error and a tenth, `cut-off`, coming in area 17.
- **Create draws a 31 input from its format** (area 12): a boolean is a three-state select that
  starts unset, and a blank optional input is left out.
- **A migrated gate reads each source flow's decision, not its state** (area 16, ruling 4). #1547
  must decide what happens to these gates, which look like the author's own `if`.

**Decided with the owner:**

- **"One Markdown" is M39's thirteen extensions,** correcting #1451's "all nineteen". A comment on
  #1451 says so.
- **A table with spans is still written as a grid table,** and the next spec version, which
  Milestone 40 builds, adds grid tables to the pipeline, with the PDF walker drawing merged cells.
  Settled. The other left-out extensions wait for #1540.
- **`extract.format` follows #1545,** decided with the formats group. Whatever the names, `extract`
  writes its own layout (`block`) and does not take it from the input.

- **The producer value for a model's reading of the input without generation is `detected`,**
  replacing the reserved `attention`. It names the guarantee, not the mechanism. `adata` gets no
  value of its own: a transformation after the reading is a `computed` node. 31 stays as built
  (it reserves and refuses `attention`); the next spec version uses `detected`. Decision on #1440.

- **A named format may be narrowed where it is used** (2026-12-01), decided as a general
  mechanism for the next spec version: `{ "$ref": "markdown", "x-layout": "inline" }`, standard
  JSON Schema that can only add or narrow. The details are in `input-kinds.md` § Text formats and
  on #1545 and #1426:
  - one `markdown` format, with `x-layout` required on every reference and no default;
  - `markdown_block` and `markdown_inline` retired with no aliases, rewritten by the migration;
  - the agent binding keyed by the base name and producer; an agent node may use a narrowed format;
  - identity is the base name plus the added keywords, so block and inline stay different types;
  - a closed list of what may sit beside a `$ref`: `x-layout` on `markdown`, and a shorter list of
    media types on `document` and `image`, which replaces a package declaring its own file format;
  - `extract.format` written the same way.

  It lifts three 31 rules, read in part 02 on `m39-build`: an inline schema carries no layout
  annotation, annotations sit only at a format file's root, and an agent's format is never inline.
  It is shown with braces (`markdown {block}`, `document {application/pdf}`); the Editor's picker
  chooses the format and then its narrowing, with the layout starting unset (Milestone 41, with
  #1558); and the record's row stores the format as written, name and keywords together, at the
  cost of a new record storage version. Each entry on the closed list is distinguishing (different
  types, as `x-layout`) or restricting (a narrower type that fits the wider one, as the
  `mediaType` list).
  The model learns the layout from the registry's text: `x-` keywords are stripped from the
  format sent, so the registry holds, for each `x-layout` value, the whole description of the
  narrowed format, which is 31's description of `markdown_block` or `markdown_inline`, unchanged.
  Standard keywords that strict mode accepts go in the schema as they are. One registry file
  holds the closed list (base format, keyword, kind, allowed values, and the text for each value
  of a keyword of ours), versioned with the spec, pinned in `lock.json` and covered by the
  format's hash. The row's member is named `format` and holds what the source wrote: a name, the
  reference with its keywords, or an inline schema in full; `null` for the flow kinds. The agent
  row's `binding.format` stays the base name. Improving the inline wording waits for a measured
  change with #1522.

**The old producer names, cleaned up on GitHub.** The ruling of 2026-11-18 on #1439 (formats
describe shape only; every node writes `producer`) is what M39 built: `generated` and `computed`
in use, `grounded`, `extracted` and `attention` reserved. #1438, #1439, #1440 and #1441 were
retitled to the `producer` values, and #1415, #1416, #1430, #1444, #1445, #1448, #1478 and #1479
each got a note mapping the old names. Their bodies are left as written.

**Milestone 40's description** on GitHub now lists the ten new issues and #1538.

**#1538's reading half is done,** in [`layout-model.md`](layout-model.md). Nothing was run, and
the library facts come from project pages read by a lookup agent. What it found:

- **No option of the layout model writes Markdown tables,** and it also writes figures as HTML
  tags and formulas in `$` syntax. Lists are not among its documented elements.
- **Content Understanding, the newer service, has a `tableFormat` setting** (`html` or
  `markdown`), is offered in Canada Central and counts a DOCX by its own pages. What it does with
  merged cells is not confirmed.
- **No .NET library was found that writes grid tables,** and no in-process library clearly keeps
  a DOCX's tables and lists.
- **Not confirmed:** the prices (the pricing pages loaded without figures), the layout model's
  Markdown output in the Canadian region, and whether output is stable over time.

Decided from it: Content Understanding in Canada Central is a candidate to measure; a figure is
written as a Markdig figure block, without its picture; a formula is kept as the characters
written; the extraction row counts both.

**#1538's measuring half was run on 2026-12-01,** ahead of building, by the owner's exception:
throwaway scripts outside the repository, on a fictional DOCX, PDF and scan-like image, and calls
to the two Canada Central resources with the owner's account. One Content Understanding analyzer
was created and deleted. The results are in [`layout-model.md`](layout-model.md) and on #1538.

- **DOCX libraries:** DocSharp and Mammoth with ReverseMarkdown give the same bytes on each run,
  but neither keeps merged cells or blocks in a cell, and both drop the equation.
- **Services:** none writes a list; the layout model's Markdown puts headings on the wrong tables
  as captions; Content Understanding's Markdown tables repeat a merged cell's text.
- **Decided:** DOCX by the engine's own code on the Open XML SDK; PDF and scans through Content
  Understanding in Canada Central, the Markdown built from its structured result; lists from a
  PDF or scan are kept as read, with no engine rule; prices, stability over days, heading levels
  on scans and the service's processing location are checks for the converter slice.
- **Lists:** the other routes were read (Docling, liteparse, Textract, Google, Mistral, tagged
  PDFs with iText or PdfPig, PDFBox). Each reads the PDF itself, so each would replace the PDF
  converter. The owner prefers a packaged tool to a custom rule; choosing one is #1565, in
  Milestone 42. A rule of the engine's own would have been `computed` after `extracted`.
- **#1538 is closed** with these decisions (2026-12-01).
- **Milestone 42 is retitled "deferred from Milestone 40"** (2026-12-01). It holds what moves
  out of Milestone 40 as decisions are made, and is organised later, possibly into more than one
  milestone.


**The extraction and production group was started on 2026-12-01,** in
[`producers.md`](producers.md). Round 1 settled the `extracted` producer (#1438): recorded by the
engine on the extraction row, one value for every way of reading a file, not readable by a package
in this version, with page-level confidence when a service read the file. `reproducible` keeps
its name with a sharper definition (a re-run is expected to match, and a difference is a fault);
extraction is `true` for both kinds, and an agent may be declared `true` by its author (#1466).

**Transcripts become their own format** (#1432, retitled): a list of turns with speaker, text and
times in milliseconds. The engine no longer flattens a transcript file; a `computed` node does,
with a new operation. Audio and video stay outside the engine, and whether a recording becomes an
upload is #1566, in Milestone 42. The details are in `input-kinds.md` § Transcripts. Two libraries
were measured for reading `.vtt` and `.srt` files, and the owner chose libse, with a check beside
it that refuses a malformed file.

**Round 2 settled the `grounded` producer** (#1439): the author declares it and the engine checks
every quote by an exact match after a fixed normalisation, against what the node read; a quote not
found fails the node. A new registry format `evidence` (a list of `{ source, quote }`) carries the
quotes, and `judgement` gains it as a member narrowed by `x-evidence`, whose values are the
strings `"none"` and `"quoted"`. The keyword narrows any format with a nullable evidence member,
an author's own included. The record keeps each quote's place in the original text.

**The session went on, on 2026-12-02.** `x-evidence` was widened to any format with a nullable
evidence member. On `m39-build`, area 17 (#1560) is still open and area 18 has merged (#1574,
with commits under #1570 after it); **area 18 is not read yet,** and must be before a plan is
written. No issue has joined Milestone 40 since #1554.

**Round 3 settled the shape of `detected`** (#1440): a new node kind `detect` that names a
detector from the catalogue and returns findings with offsets, with the answer made by a
`computed` node; `reproducible: true`; built only if a measurement passes a bar set beforehand.
The first measurement ran Text Analytics for health on sixteen fictional sentences: 13 correct by
one fixed rule, every negation and hedge among them. Today's classifier, sent as its attested
definition because the `judgement` agent is not published yet, got 16 of 16. A small entailment
model run with ONNX Runtime got 11, missing two negations. Neither detector meets the bar on this
set; the bar is judged on a larger one. The details are in `producers.md`.

**On eight whole fictional notes and two questions,** the classifier got 16 of 16 and the health
service 11 (13 with line wraps removed). A classifier carrying `evidence` kept every answer and
all 70 of its quotes passed the exact match. The write-up is in
`docs/research/Findings-Detected-Producer.md` and the notes beside it; both files sit outside the
M40 folder at the owner's request.

**The owner stopped on 2026-12-02 to think and settled the round on 2026-12-04**
(`producers.md` § What is built, and how a detector is bound). `detected` is built in Milestone
40 with Text Analytics for health as its first detector, by the owner's ruling, though it did not
pass the bar. A `detect` node names a format and the detector is picked by a `detected` row in
`bindings.json`, with the attested detectors in a new `detectors.json`. The owner also ruled that
a package can call services under `.consultologist.ai`; its shape is decided with #1441.

**State at the close on 2026-12-04:** everything is committed and pushed. Posted: the eight-note
results and the round's decisions on #1440, and the `grounded` classifier's results on #1439.
Opened in Milestone 42: #1585 (attention readings as a second detector) and #1586 (an author's
choice among several bindings). #1479 was read for #1586; it is not grilled yet. #1440 is left
open. The scripts and raw replies are in `/home/factory/Projects/M40/scratch-detect/` (outside
the repository; the 173 MB model was not kept).

**After the close, the same day:** binding rows become `{ name, version }` for agents and
detectors alike at 32, a `detect` row in the record gets a `detector` member shaped like `agent`,
and the next spec version is written as 32. `m39-build` moved on 2026-12-04: the contract pins
are at their releases (`v2026.12.1`) and area 19 is merged. Posted on #1440 as a second comment; committed and pushed.

**Next session:**

1. Re-read the milestone, and check `m39-build` for area 17 and anything after it.
2. Read areas 18 and 19 on `m39-build`.
3. Grill grounding in retrieved sources (#1441): it is expected to add a value to `x-evidence`,
   and it now carries the API node (the node kind, the producer of its value, and how a query
   holding patient text is recorded).
4. Then #1479 (the `via` value, now with `detected` rows in `bindings.json`), #1415, #1416 and
   #1445. Ask the owner whether #1440 closes.

## Session 2 (2026-11-26 and 2026-11-27): the inputs group, eight rounds

Re-read the milestone, read what M39 built since 2026-11-21, and grilled the owner on the inputs
group. The decisions are in [`input-kinds.md`](input-kinds.md). The owner ruled the group settled
enough; what is left waits on #1538 or on M39's areas 12 and 13. No plan is written yet.

**The milestone on 2026-11-27:** 66 open issues, 3 closed.

- **Added:** #1534 (a macro's `condition`, a plain-language question compiled to a `judgement` node
  at publish), filed from the M39 build on 2026-11-25. #1458 and #1459, moved in as a measuring
  spike under #1477. #1536 (the 1 MiB row ceiling, and replies travelling the Durable history
  twice) and #1537 (a reaper for dead orchestrations), filed this session from M39's rulings on
  #1508 and #1509. #1538 (the layout model as the document-to-Markdown converter), with its
  findings in [`layout-model.md`](layout-model.md).
- **Closed as decided:** #1429 (no HTML text format), #1451 (one Markdown, Markdig with
  `UseAdvancedExtensions`) and #1427 (`channel` keeps its name).
- **Moved out:** #1433 (FHIR, HL7 v2, CDA), to the new Milestone 42 (structured clinical data).

**M39 since 2026-11-21:** areas 07 to 11 are merged into `m39-build` (PRs #1529, #1530, #1531,
#1532, #1535), read here at `94b66aec`. Area 12 is in progress on `m39-area-12` with no pull request;
area 13 has no branch. The area PRs and rulings were read through digests; of the built files, only
part 02 § 8 was read directly.

What bears on Milestone 40:

- **The document-to-Markdown converter is M40's,** under #1442. The record's `converter` is always
  `null`, and `effectiveInputHash` definition 7 is "extracted text, as at 30" (PR #1531 decision 12;
  PR #1535).
- **Extraction is recorded for each document input** in the job header: the parsers `text`, `vtt`
  and `srt`, and the OCR model with its dated API version. Image and ambient-note origins are
  written as `document`.
- **Blank inputs:** a blank optional input reads `null`; a blank required text input is refused at
  the start; trailing white space is kept where 30 trimmed it.
- **An absent optional list is `null`,** not empty. #1533 (Milestone 39) moves to M40 if M39's
  end-of-build review does not settle it.
- **`resolve.json` carries `propertyOrder`** beside every `properties`, compiled only. An input's
  `Format` is served as one compound JSON Schema document.
- **Per-run macro choices are boolean inputs,** sent by Create as `Inputs`.
- **The migration writes `date.to_string "%d %b %Y"`** for 30's date inputs, so English month names
  are in migrated packages' bytes (#1452).
- **Deliverables end `skipped`, `failed`, `held`, `blocked` or `released`.** The "refused" of
  #1524's title is `blocked` in the record, kept with its composed hash.
- **`emr` and `zip` have no delivery channel yet,** and the kind-to-endpoint mapping was named as
  M40 work under #1443.
- **A package that cannot migrate keeps running at 30** until 30 is retired (#1450), with no
  backfill.
- **`onInvalid` is `retry` or `fail`;** `flag` is gone.
- **#1483 gained four named sentences:** S05-025, S05-032, S05-046 and S05-052.
- **The emailed PDF and the Web's previews do not render with the spec's Markdown.**
  `ConsultMarkdown.Pipeline` is `DisableHtml`, `UsePipeTables` and
  `UseSoftlineBreakAsHardlineBreak`; part 02 § 5.2 and `PlainConversion` say
  `UseAdvancedExtensions`. The owner ruled it an M39 defect and carries it to the M39 build, for
  area 12 or 13; it is not posted on M39's issues from here.

**The note for the M39 build,** as given to the owner to carry:

> On `m39-build` at `94b66aec`, `ConsultMarkdown.Pipeline` (the emailed PDF and the Web's
> `MarkdownPreview`) is `DisableHtml` + `UsePipeTables` + `UseSoftlineBreakAsHardlineBreak`. Part 02
> § 5.2 and `V31/PlainConversion.cs` say `UseAdvancedExtensions`. Ruled 2026-11-27: one pipeline
> everywhere, `UseAdvancedExtensions` with `DisableHtml`; fix in area 12 or 13.
>
> Also ruled: line handling is standard Markdown's, so a single line ending is no longer a break.
> `ConsultMarkdown.Pipeline`'s own comment says prompt and standards sources are written line per
> line and rely on the hard-break extension. How those sources keep looking the same (for example
> by writing explicit breaks) is M39's to decide.

**Found while planning:** a comparison of Corvus and json-everything (licence, JSON Schema, JSON
Logic, maintenance), summarised in the comments on #1458 and #1459. JSON Logic has no published
specification; the closest effort is the volunteer json-logic organisation.

**Next session:**

1. Re-read the milestone and its open issues, and check `m39-build` for areas 12 and 13.
2. Check whether M39 fixed its two Markdown pipelines.
3. Do #1538's reading half: documentation, pricing, regions, and which libraries exist for DOCX and
   for HTML tables. Nothing is run; the measuring half waits for building to start.
4. Grill the owner on the next group, extraction and production (#1438, #1439 and its sub-issues,
   #1415, #1416, #1445), unless they choose another.

## Session 1 (2026-11-21): the milestone re-read

Read `README.md` and `AGENTS.md`, then re-read Milestone 40's description and open issues. Nothing was
planned or decided.

**The milestone on 2026-11-21:** 64 open issues, none closed. The description and the issue list
matched `README.md` § Scope, and no issue had been added since the README was written. The newest
issues, #1522, #1523, #1524 and #1527, were filed from the M39 build. (#1525 and #1526 are pull
requests.)

**Comments that change an issue's scope:**

- **#1439, the package author's ruling of 2026-11-18 (v31 design revision 4).** It replaces the
  `x-producer`/`genr8_*` ruling of the same day. Formats describe shape only, with no producer
  families and no prefixes, and every node header writes `producer`. So the names in the titles of
  #1438 (`ocrxt_*`) and #1439 (`atten`, `adata`, `agent`, `genr8`) are out of date. Plan with the
  newer ruling, and check it against what M39 built.
- **#1478.** The `modelDerived` and `runDependent` flags moved into M39 (every node header writes
  them). M40 keeps only letting a read require a flag's value, for example
  `"requires": { "modelDerived": false }`.
- **#1479.** `"producer"` is reserved in `via` at specVersion 31, and refused until this issue lands.

**Rulings already written into the issue bodies:**

- **#1522.** For M39, descriptions in the format sent to the model are joined with a newline (ruled on
  #1504). M40 decides between a space and a newline, based on what models actually do with each.
- **#1523.** For M39, the checker exempts registry and catalogue formats from the id pattern (ruled on
  #1504). M40 removes the exemption by renaming the fields (`isSnomedConcept`, `isActive`). That
  cascades into new hashes, new versions of the attested agents, and changes to the renderers.
- **#1524.** For M39, a refused deliverable is withheld, not erased (ruled on #1507). M40 lets a
  clinician release it after review, as a recorded override.
- **#1527.** For M39, a function's inner edges are missing from `resolve.json`'s `graph`, and `.items`
  loops get both a `for` and an `aligned` edge (area 05, PR #1525, decisions D7 and D40). Changing
  either is a contract change.

**Related issues in no milestone:** #1458 (moving the JSON Logic evaluator from Corvus to
json-everything) and #1459 (moving value validation from Corvus.JsonSchema to JsonSchema.Net). Both fit
the move towards standard components in #1477. Ask the owner whether to add them to M40.

**Next session:**

1. Re-read the milestone and its open issues. Note any new ones here.
2. `git fetch origin m39-build` and check which areas have been built since 2026-11-21 (area 07 was in
   progress then). Read each new area PR's "Decisions made during build" section.
3. Grill the owner on the first group: the inputs chain (#1442 and its sub-issues #1430–#1437, then
   #1429, #1451, #1452), unless they choose another.
