# 10. Open and unmeasured

This part is the register of everything the design of 32 leaves open. It adds no rule and answers
no question. This is its second version. The first was made from the first draft of parts 01 to
09; the owner then ruled 37 of its entries, D1 to D37, as R1 to R37 (`design-rulings.md`,
2026-12-21), and the nine parts were revised to state those rulings. This version was made by
reading the revised last section of each part ("Not ruled, and left to the plans") in full, with
enough of each part's body to understand a short line, and by merging the items that several
parts state in different words into one entry. Each entry names every part and section where it
appears. It holds 215 entries: 95 decisions for the owner (§ 1), 58 items left to a plan (§ 2),
50 things to measure or to check (§ 3), 7 things owed to the owner by an earlier ruling (§ 4) and
5 disagreements with the reference part or between two parts (§ 5), one of them closed while this
part was written. § 6 says what became of D1 to D37. § 7 gives the counts again, and the ten
entries most likely to block a build plan.

**The 215 and the 95 count the register as first written, not what is open now.** Since then 76
of the 95 decisions are settled: 20 ruled as R41 to R61, 45 answered as a batch and 11 ruled as
R65 to R76 (`design-rulings.md`; § 1). Nineteen were left then, each a plan's matter. **On 2026-12-23 the owner ruled thirteen of
them** (R142 to R145, R147 to R153 and R155 to R159), and two were found already ruled (E88
by R56 and R82, E91 by R60). E86, ruled in part by R99, was closed by R163. None is left: E26 was ruled on 2026-12-25 (R275). E76 was ruled on 2026-12-24 (R203) and E18 on 2026-12-25 (R267 to R270). None of the 95 waits on the owner. Each settled row says so.

**R204 to R211 have no row here.** They settle points that the rulings of 2026-12-24 left
open and that were never register entries: where the converter's service processes a file,
the extraction row's last names, the limits' names, what a folder loop's
condition may read, steps 59a and 59b, the locale's plan, and the once-on-dev run
(`design-rulings.md`, R204 to R211). R212 to R217 followed from the day's checks: R207's
origin `rerun` is withdrawn, a flow row carries its two hashes, the once-on-dev run uses the
fictional package, the report gains `notes`, a preview job is stamped with 32's own contract
version, and the log shares storage 13. The facts checked the same day are in that file's
section "What was left unchecked under R173 to R211". R218 to R247 followed on 2026-12-24
and 2026-12-25 (the SNOMED server's key, the service entry's `body` and `keyHeader`,
editions, the gate's members, the fictional package's findings, and `dag.mmd` in git); where
one answers a row here, the row says so.

**An independent review was made on 2026-12-22** (`design-review.md`, in the folder above, with
its five files in `design-review/`). Of its 70 distinct findings, 36 were corrected in the
parts, 28 were ruled as R98 to R120 (three of them left to slice 5's plan: K29, K33b and K33c),
5 are checks and 1 is a plan's matter. All 5 checks are done: 1-F6 on 2026-12-22 and the other four on 2026-12-23, with R160 to
R162 ruled from them (`design-rulings.md`, "The four checks"). Each of the four is an entry
of § 3: what each Azure service keeps of the text it is sent
(R105; N21a), the deployed names of all five agents (1-F8; N45a), whether the old pins are
saved at the switch (3-F13; N45b), and what intake does with a file whose job is refused
(5-F18; N45c). The lettered entries were added after the register was counted, so the counts
in § 7 do not include them.

How to read an entry:

- **The ids are new, so that none collides with the first version's:** E for a decision, K for a
  plan item, N for a measurement or a check, W for something owed, Y for a disagreement between
  parts. The first version used D, L, M, O and X.
- **"Where" names the part, the section and the item,** as "04 § 13.1 (5)": part 04, § 13.1,
  item 5, by the numbers the revised parts carry. A section with no item number is a list of
  bullets, a table, or the part's body.
- **Quotes of the notes are copied from the parts,** with the notes file and the lines the parts
  give. This part did not re-read the notes.
- **An entry is in one group only.** Where a decision would be settled by a measurement, or a
  plan item hides a question, the entry says so and points to the other entry.
- **"May be a plan matter"** marks a decision that a slice's plan could perhaps settle without
  the owner. No note says so, and it is listed as a decision for that reason.
- **No entry proposes an answer.** An entry that was ruled, answered, closed or done since the
  register was written says so at its start, in bold, with the ruling or the proposal. Every
  other entry is open.

## 1. Decisions for the owner

**Since this register was written (2026-12-22):** the 95 entries below were sorted into three
groups (`open-decisions-proposals.md`). The 20 that were the owner's to rule are ruled, R41 to
R61, and each row below says so; E29 is ruled in part. Of the other 56, 45 proposed answers were
accepted as a batch and 11 were ruled (R65 to R76); each row says which. Nineteen were a
plan's matter: E6, E16, E18, E26, E27, E49, E62, E76 to E79, E81 and E85 to E91. Since
2026-12-23 only E18, E26 and E76 were left of the 95 (R141 to R163), and since 2026-12-24 only E18 and E26 (R203), and since 2026-12-25 only E26 (R267 to R270), which R275 settled the same day: none of the 95 is left. N17 and N22 were checked, and R39
and R40 followed. Six points left over were ruled after that, R77 to R82: the rows of E1, E40,
E43 and E64 and entries W1 to W3 of § 4 say what each changes. R86 to R95 followed the same
day: W1 is closed by the pairing round, W3 is drafted, W5 is ruled in part, and N12 is started.
R96 and R97 followed: the answer to an email with an attachment that matches no input never
writes the file's name, which narrows R54 (E17; part 02 § 6.3), and a `join` names its two
folders as plain reference strings (W1; part 03 § 9.4).
R98 to R103 followed the independent review's high findings: the rows of E40, E43, E67 and E86,
K33a and N20 say what each changes.
R104 to R120 followed the review's other findings. In this part they change the rows of E27,
K29, N17 and W1, § 2.3 and the table of § 7, and they add K33b, K33c, N21a and N45a to N45c.
The parts' own last sections say what each ruling changes there.
The counts in § 7 are those of
the register as first written.

These are the questions a builder would otherwise have to guess, where the guess changes what an
author, a clinician or the record sees.

### 1.1 Contradictions between two texts both in force

The 28 entries that stood here are ruled (§ 6). Three of the parts' sections on such places now
say that none is left: 01 § 20.2, 02 § 8.2 and 04 § 13.2. The revised parts still list six
places where two texts disagree. One is a decision and is below. The other five are elsewhere,
because the parts leave them to a plan or to a count: a `while` at its bound (K42), the
`detector` and `service` members of a row (K24), the macros round's counts (N50), where inline
formats are written (N30), and `onInvalid` on a deliverable (Y2).

**E1. Ruled 2026-12-22 (`design-rulings.md`, R65): four forms only, `=== true`, `=== false`,
`=== null`, `!== null`.** The four forms hold inside a list operation too
(`design-rulings.md`, R78). Was: decide which forms are refused on a `judgement` answer, beyond
`!== false`.

- `producers.md`, lines 894 and 895: "**Publish refuses `!== false` and a bare `!` on a
  `judgement`'s `answer`,** pointing to `=== true` or `=== false`".
- `migration-round.md`, lines 104 and 105: "`!== false` on a judgement's answer becomes
  `=== true` (at 31 the answer is never `null`)."
- **What the parts say of the two:** they agree on `!== false`. Neither says that `=== true` and
  `=== false` are the only forms allowed. Part 03 states the two refusals and lists the rest as
  not ruled; part 09 has no side chosen for a bare `!` in the migration.
- **Also open:** `!== true`, `=== null`, `!== null`, a bare read of the answer, a read inside
  `and`, `or` or a list operation; and whether the refusal covers nullable booleans of other
  classifier formats.
- **Why:** at 32 the answer can be `null`, so each form left allowed can read "not answered" as
  "no". The refusal sentence is K46; the rewriter's step is K54.
- **Where:** 03 § 15.1 (4), 03 § 15.2 (1), 09 § 14.1 (11); body 03 § 7, 09 § 4.9.

### 1.2 Patient data that leaves the engine, or is kept

No decision is left in this group. The nine that stood here are ruled as R20, R21 and R31 to R37
(§ 6). What is still open on patient data is in other groups:

- **The check owed by R21 is done (2026-12-21):** the SNOMED service has a search route that
  takes the term in the request's body, and the lookup is two requests (R39). N17 keeps only
  what was not tried; W7 is closed.
- **Where the patient-data mark may be written:** parts 01 and 02 differed from part 08; ruled
  as R38 while this part was written (Y1).
- **Unmeasured or unchecked:** the converter's processing location (N11), the law behind the
  mark (N47), the service mailbox's Sent Items (N20), and what `AccountClosure` does to records
  (N43).
- **The clinician's details and a model:** whether `profile.*` may be read in three new places
  that are sent to a model (E47).

### 1.3 Formats and inputs

| Id | The decision | Why it matters | Where |
|---|---|---|---|
| E2 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide the name, the type and the nullability of the manifest's locale member. | Every manifest carries it, the migration writes `en-CA` in it in slice 1, and the parts write no example of it. Fact (2026-12-22): `en-CA` has a hyphen and capitals, against the case rule for values. Part 01 § 4 reads the value as a language tag in its standard's own spelling; that reading is the agent's, not a ruling. | 01 § 20.1 (1), 06 § 21.1 (12); body 01 § 4, 02 § 2.9 |
| E3 | **Ruled 2026-12-22 (`design-rulings.md`, R55).** Was: Decide what the locale reaches: whether a rule or a template may read `run.locale`, and its type; whether `cat` still writes a number in the invariant culture; which built-ins and patterns depend on it; case mapping; and whether a test's `run` gains `locale`. | The same package gives different text in two locales, or does not, by these answers. | 01 § 20.1 (7), 03 § 15.1 (9), 03 § 15.1 (10), 06 § 21.1 (12); body 03 §§ 3.1 and 8, 06 § 2.6 |
| E4 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide whether a package may define a scalar format other than an enum file. | Publish either accepts or refuses such a format file. | 02 § 8.1 (1); body 02 § 1.2 |
| E5 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide the id of the format dialect at 32, and whether the rewriter rewrites each format file's `$schema`. | Every format file states it. The scaffold keeps 31's id, 32 changes the dialect, and parts 01 and 02 write 31's id in their examples. | 01 § 20.1 (8), 02 § 8.1 (2), 09 § 14.1 (13); body 01 § 14.1, 02 § 1.3 |
| E6 | Decide the name and the members of the registry file of keywords beside a `$ref`, and what the registry's `markdown` format file holds. | An author reads it to know what a narrowing may write; "there is no bare `markdown` whose own description could be sent". May be a plan matter. **Ruled 2026-12-23** (`design-rulings.md`, R151). `kind` gains a third value, `mark` (R164). | 01 § 20.1 (9), 02 § 8.1 (2); body 01 § 1.3 |
| E7 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide what counts as a "field" for the required `title`: an array's `items` schema and an entry of `$defs`. | Publish refuses a format file with a missing `title`; the notes mention only a property. | 02 § 8.1 (3); body 02 § 1.8 |
| E8 | **Ruled 2026-12-22 (`design-rulings.md`, R66).** Was: Decide how `x-evidence` and `x-patientData` are shown in a type string. | The type string is what an author and the record read; braces are shown only for `x-layout` and the `media_type` list. | 02 § 8.1 (4); body 02 § 1.4 |
| E9 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** **Corrected 2026-12-22, in part:** the spelling is already ruled by `producers.md`, round 9: a read is spelled as `resolve.json`'s `reads` list spells it, suffix included (`"input.consult_draft.content"`). The stored type of `source` stays open. Was: Decide the stored type of the `evidence` format's `source` member, and how a read is spelled in it. | The model is sent the reads as a closed list and must answer with one. Round 2 writes `"input.consult_draft"`; round 9 says only "as `resolve.json` lists them". | 02 § 8.1 (5), 04 § 13.1 (2); body 02 § 1.6, 04 § 2.3 |
| E10 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide the rules of `transcript_text`: its confirmed name; its answer on `null`; the line for a turn with no speaker; whether it is allowed outside a `computed` node; and whether it is versioned and listed in `requires.operations`. | The migration adds a node that calls it to every package with a transcript input. Its line ending is ruled (R14). | 02 § 8.1 (6), 03 § 15.1 (3), 09 § 14.1 (9); body 03 § 4.5, 02 § 4 |
| E11 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide the exact media-type strings of the `document` and `image` formats, and whether TIFF can be an `image` value and not only a scan for extraction. | A file of another type is refused at the door. The notes name PDF, DOCX, JPEG and PNG and write only `application/pdf`. | 02 § 8.1 (7); body 02 §§ 2.3 and 2.7 |
| E12 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide what a `rendered` node, a deliverable or a rule gets from a `.value` read of a file. | The notes say what a prompt gets and nothing else. | 02 § 8.1 (8); body 02 § 2.3 |
| E13 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide what `ocr` holds on an `image` input, where `false` would refuse every file, and whether a list of `document` or `image` may carry a `default`. | Publish must accept or refuse both; P19 names only the two formats. Part 02's table of `extract` leaves the `image` row's `ocr` open. | 02 § 8.1 (9); body 02 §§ 2.4 and 2.6 |
| E14 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide whether a text input with `"extract": null` still takes an earlier run's deliverable. | A text-format list "with `extract`" takes typed text, documents and earlier runs' deliverables; nothing is said for an input without it. | 02 § 8.1 (10); body 02 § 2.8 |
| E15 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide how the spreadsheet door matches a column to a property whose `title` is `""`. | Headers match `title`s, and a `title` may be empty. | 02 § 8.1 (11); body 02 § 5 |
| E16 | Decide what `WorkflowPackages/Current` does at 32, beyond serving the default: how `title`, `entry`, `source.extract` or a narrowed format reach its response. | A client reads it to fill Create. **Ruled 2026-12-23** (`design-rulings.md`, R152). | 02 § 8.1 (12); body 02 § 6.2 |
| E17 | **Ruled 2026-12-22 (`design-rulings.md`, R54).** Was: Decide the email door's detail: how an attachment's name is matched to an input id; whether one unnamed attachment refuses the whole message or only that file; and whether a `document`, `image`, `transcript` or rows input is treated differently from a text input. | A sender's email either starts a job or is answered with a refusal. | 02 § 8.1 (13); body 02 § 6.3 |
| E18 | **Ruled 2026-12-25** (`design-rulings.md`, R267 to R270). Decide the converter's output for each element of a DOCX (links, footnotes, emphasis, a picture, text boxes, tracked changes), and what "the characters written" are for an equation. | It is the text a model reads in place of the document. May be a plan matter: the notes say it "reads everything" and is pinned by golden files. | 02 § 8.1 (14); body 02 § 3.2 |
| E19 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide whether a lone `\r` in a package file is refused, as at 31, or converted. | Under the line-ending switch every stored file is `\r\n`; an import either fails or is changed silently. | 01 § 20.1 (13), 06 § 21.1 (14); body 01 § 1.1, 06 § 16.4 |
| E20 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide whether `profile.json` carries a `title` at its top. | Every other file kind does, under the `title` rule. | 01 § 20.1 (10), 07 § 13.1 (9); body 01 § 15 |
| E21 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide whether `title`, `instruction` and `text` join the reserved ids, and whether the rewriter renames an id that becomes reserved. | At 32 a path reads `.title`, `.instruction` and `.text`, and a macro in a folder could be named `instruction`. 31's migration renamed reserved ids. Fact (2026-12-22): 31's reserved-id list (31 part 01 § 6) does not hold every member a path reads: `stopped` and `history` are not on it. | 01 § 20.1 (11), 06 § 21.1 (16), 09 § 14.1 (15); body 01 § 18.1 |

### 1.4 The rule language

The forms refused on a `judgement` answer are E1. `reduce` is in 32 limited to a number (R40); what
is left of its test is N22. No issue is opened for a wider `reduce`; one is opened when a package
needs text or a list from it (`design-rulings.md`, R79).

| Id | The decision | Why it matters | Where |
|---|---|---|---|
| E22 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide the operands, the typing and the `null` answer of `missing_some`. | 32 accepts the operation and no ruling describes it. | 03 § 15.1 (5); body 03 § 4.4 |
| E23 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide what `reduce` gives on a `null` list, and `merge` with one `null` operand among several. | The `null` rules cover the other list operations; a gate built on these two can hold or not by the answer. | 03 § 15.1 (6); body 03 § 5.2 |
| E24 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide whether a rule may read a member of what `first` or `last` gives. | An author writes it to read one field of the last item. | 03 § 15.1 (7); body 03 § 4.3 |
| E25 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide whether `item.title` in a rule types as data or as text. | It decides which operations accept it. | 03 § 15.1 (8); body 03 § 3.2 |
| E26 | **Ruled 2026-12-25** (`design-rulings.md`, R275): none in Milestone 40; a timing in the operations' plan. Decide whether list operations have bounds beyond the 1,000 nodes and the 32 levels. | Nothing limits the work one rule can do over a long list. | 03 § 15.1 (12); body 03 § 12 |
| E27 | Confirm the printed form of `first`, `last`, `reduce`, `merge`, `missing_some`, `transcript_text` and pairing. | They follow "every other operation" by 31's rule; no ruling restates it for them. May be a plan matter. **Since R116 (2026-12-22):** `pair` and `join` leave 32, so pairing is no longer part of this entry. **Ruled 2026-12-23** (`design-rulings.md`, R147). | 03 § 15.1 (15) |
| E28 | **Ruled 2026-12-22 (`design-rulings.md`, R50).** Was: Decide whether a rule that reads an extracted input, a transcript among them, is model-derived. | Part 03's example writes `dependsOn.model` as `false`, and says the question belongs to part 04; part 04 does not list it. R11 rules the flag for `detect` and `retrieve` nodes only. | 03 § 15.1 (14); body 03 § 4.5 |

### 1.5 Nodes, producers and catalogues

| Id | The decision | Why it matters | Where |
|---|---|---|---|
| E29 | **Ruled 2026-12-22 (`design-rulings.md`, R57 and R71 to R76).** Was: Decide the member names of an agent, a detector, a service and a model catalogue entry, beyond `strictRejects`, `limits` and `retry`, the name of a detector's text argument included; how a release marks the one current version; whether an entry carries a `title`; and whether a service has one current version. | These entries replace `bindings.json`. Their member names "were never listed" (`names.md`, "Not re-read"), every `using` resolves against them, and R4 passes a `detect` node's text "under the name the detector's entry declares". Fact (2026-12-22): three places are corrected from rulings in force. A detector's entry does not hold the pinned model version, which sits in the model entry (`producers.md`, round 11). A service's entry may state more than one request (R39); the shape of that is open here. The edition is no argument of a node's `with` (`package-questions.md`, P24). Whether a new model version is still a new version of the detector's entry, as round 3 said, is not ruled (04 § 13.1 (16)). | 01 § 20.1 (12), 01 § 20.3, 04 § 13.1 (5), 04 § 13.3; body 01 § 17, 04 § 3.4 |
| E30 | **Ruled 2026-12-22 (`design-rulings.md`, R56) for which agents the catalogue holds; what each declares was not answered until R236 (2026-12-25).** Was: Decide which agents `agents/v32/` holds, which formats and producers each declares, and what becomes of `concept-extraction`. | An author can name only what the catalogue holds. | 04 § 13.1 (4); body 04 §§ 3.3 and 6 |
| E31 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide the findings format's members: the names of the codes list and the sentence number, the spelling of the enum values taken from the service, and the `length` of a span that crosses a line ending. **Not covered by the answer, and still not ruled:** the rest of the `health_findings` file, which no part writes out: the members of a relation, which members may be `null`, the text format of `span.text`, and the `title` of the format and of each field (04 § 4.3). **Ruled 2026-12-25** (`design-rulings.md`, R234); the titles are written with the file in slice 2. | Rules and templates read these members, and offsets must point at the right characters. The format's name is ruled (R10). | 04 § 13.1 (6); body 04 §§ 4.3 and 4.4 |
| E32 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide the values a key of `expect.reads` may hold beyond `false`, on a node and a deliverable, and the refusal sentence. | It is the one guard an author writes that can stop a publish. Whether a macro's `classifier` has `reads` at all is E40. | 01 § 20.1 (3), 04 § 13.1 (9), 07 § 13.1 (4); body 01 § 6.4, 04 § 8.2, 07 § 2.6 |
| E33 | **Ruled 2026-12-22 (`design-rulings.md`, R67).** Was: Decide whether a value that is `null` as a whole is empty for `onEmpty`. | It decides whether a `null` reply is tried again, or fails the node. | 04 § 13.1 (10); body 04 § 10.3 |
| E34 | **Ruled 2026-12-22 (`design-rulings.md`, R51).** Was: Decide how many calls an agent node may make when one reply is invalid and the next is empty. | Each `retry` "asks once more"; nothing says whether `onInvalid` and `onEmpty` share one second try. It sets cost and the row's retry numbers. | 04 § 13.1 (11) |
| E35 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide whether a 3xx answer to an `agent` call is `redirected` or, as at 31, has no kind and ends the job. | It decides whether the node's `onFailure` applies or the whole job ends (`reconciliation.md`, point 15). | 04 § 13.1 (12); body 04 § 11.1 |
| E36 | **Ruled 2026-12-22 (`design-rulings.md`, R52).** Was: Decide whether a `detect` or `retrieve` call counts against the 500 agent calls of a job (`jobAgentCalls`) or has its own limit. | A job with many such calls is either refused or not. | 04 § 13.1 (13), 08 § 15.1 (10); body 08 § 5.3 |
| E37 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide what reads the order of the producer values. | The values are stated as ordered, and no rule uses the order. | 04 § 13.1 (1); body 04 § 2.1 |
| E38 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide whether `attention` stays a reserved producer word. | Round 10 names only `grounded` as reserved; the opening of `producers.md` says `detected` "replaces `attention`". | 04 § 13.1 (15) |
| E39 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide whether `alwaysRun.reason` is one string or an array of lines. | The reason is required, and is shown in the publish report and in History. | 01 § 20.1 (2), 05 § 11.1 (17); body 01 § 6.3 |

### 1.6 Classifiers and macros

| Id | The decision | Why it matters | Where |
|---|---|---|---|
| E40 | **Ruled 2026-12-22 (`design-rulings.md`, R68).** R77, which narrowed it, is withdrawn: a macro's `classifier` may have `prompt.parts`, as any agent node (`design-rulings.md`, R103). Was: Decide the settings of the classifier a macro generates: whether the `classifier` struct has `onEmpty`; whether its `expect` has `reads`; its `prompt.format` and `prompt.markers`, which M10 requires "on every agent node"; and what a hand-wired classifier's `failIfEmpty` becomes when the migration moves it into a macro. | The generated node is a real agent node on the record, and the author has nowhere to write these members. Its id is K14. | 01 § 20.1 (5), 06 § 21.1 (10), 09 § 14.1 (4); body 01 § 12.1, 06 § 13.4 |
| E41 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** **Corrected 2026-12-22, in part:** the place relative to the marker sentence is already ruled by `macros-round.md`, M13: a classifier's prompt offers no marker, so it never gets the sentence. How the question is joined to the body stays open. Was: Decide how a classifier's question is joined to the body, and its place relative to the marker sentence. | It is the text the model answers; its place has not been tried on a model (N2). | 04 § 13.1 (8); body 04 § 7.4 |
| E42 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide whether `item.title` may be placed in a classifier's question. | Round 8 allows "the `item` of a loop over a snippet folder" and predates H23. | 05 § 11.1 (4) |
| E43 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** **Withdrawn in part (`design-rulings.md`, R103):** the refusal of a part in the body of a macro's `classifier` is withdrawn with R77; the classifier may have `prompt.parts` and place them in its body, as any agent node. The rest stands. Decide whether a classifier's `body` may place a snippet with an `if`, and the refusal of a part or a macro in it. | Publish must accept or refuse each. | 06 § 21.1 (8); body 06 § 13.2 |
| E44 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide how a snippet placement is spelled in a question, and whether a placed snippet may have an `if`. | An author writes the placement by hand. | 06 § 21.1 (9); body 06 § 13.3 |
| E45 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide whether a generated classifier is called when its macro is placed twice in one node and the `if`s above only one of the placements hold. | The macro has one classifier in the node, and R17 ("asked only when every `if` above it holds") does not name this case. The answer decides a paid call. | 06 § 21.1 (18); body 06 § 10.1 |
| E46 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide what the migration makes of a macro whose `if` reads more than one hand-wired classifier, one for each placing node. | A macro has one `classifier` struct, and gates ruling 14 speaks of one classifier (31 part 10 § 1.4, A10-078). | 09 § 14.1 (5) |
| E47 | **Ruled 2026-12-22 (`design-rulings.md`, R49).** Was: Decide whether `profile.*` may be read in a classifier's `body`, a `question` and a marker `sentence`. | All three are sent to a model, so 31's rule "the clinician's details are not sent to a model" would refuse them; they are new places at 32 and no ruling lists them. | 07 § 13.1 (10); body 07 § 4 |
| E48 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide whether the block-read refusal applies on a Markdown prompt. | 31 says "a prompt and a part are not judged"; `formats.md` names only the warning and the hard-break rule. | 06 § 21.1 (15); body 06 § 16.3 |
| E49 | Decide the template dialect's version at 32. | `lock.json` records it. The scaffold keeps 31's ids; no ruling says what the numbered marker, the named placement forms and the locale do to the version. **Ruled 2026-12-23** (`design-rulings.md`, R148). | 06 § 21.1 (17) |

### 1.7 Loops, functions and gates

| Id | The decision | Why it matters | Where |
|---|---|---|---|
| E50 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide what `.stopped`, `.passes` and `.history` give on a flow node skipped by its own `if`. | Every flow node may now be gated, and a reader of these members needs a value. Ruling 3 names `.value`, `.items` and `.content` only. | 05 § 11.1 (1); body 05 § 2.5 |
| E51 | **Ruled 2026-12-22 (`design-rulings.md`, R48).** Was: Decide how the loop's id and the position are written together for an unnamed item of a loop whose `title` is `""`. | It is the name a clinician sees for that item. | 05 § 11.1 (2); body 05 § 3 |
| E52 | **Moved out of Milestone 40 on 2026-12-25 (`design-rulings.md`, R256); refused inside a function until a later milestone.** Ruled 2026-12-22 (`design-rulings.md`, R70). Was: Decide how a whole snippet folder is passed into a function: the argument's spelling, the parameter's format, and `item.content` inside such a loop. | P46 allows it and gives no shape; no fixture defines a function (N29). | 05 § 11.1 (5); body 05 § 6 |
| E53 | **Moved out of Milestone 40 on 2026-12-25 (`design-rulings.md`, R256); refused inside a function until a later milestone.** Ruled 2026-12-22 (`design-rulings.md`, R70). Was: Decide whether a loop over a parameter that is passed a snippet folder counts as "a loop over a snippet folder". | M15's refusal and round 8's rule on `item` in a question both turn on it. | 05 § 11.1 (6) |
| E54 | **Moved out of Milestone 40 on 2026-12-25 (`design-rulings.md`, R256); refused inside a function until a later milestone.** Ruled 2026-12-22 (`design-rulings.md`, R70). Was: Decide what a generated classifier's body may read inside a function's sealed scope. | The body is written in a macro file outside the function. | 05 § 11.1 (7); body 05 § 6 |
| E55 | **Ruled 2026-12-22 (`design-rulings.md`, R70).** Was: Decide how a gate is derived for a node inside a function, and how a `call` counts as a reader. | Without it, nodes inside a function always run or never run. Fact (2026-12-22): #1527, a function's inner edges in `resolve.json`'s graph, was moved to Milestone 42 because "no reader in 32 needs them" (`quick-rulings.md`). A gate derived inside a function may need them. | 05 § 11.1 (8); body 05 § 6 |
| E56 | **Moved out of Milestone 40 on 2026-12-25 (`design-rulings.md`, R256); refused inside a function until a later milestone.** Ruled 2026-12-22 (`design-rulings.md`, R70). Was: Decide whether `detect` and `retrieve` nodes are allowed inside a function. | No ruling speaks of them. | 05 § 11.1 (18); body 05 § 6 |
| E57 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide how the union format of an `if` or `case` is written where no inline schema is allowed. | Formats are "always named" at 32; the author needs a file or a form to write. | 05 § 11.1 (9); body 05 § 5.3 |
| E58 | **Ruled 2026-12-22 (`design-rulings.md`, R69).** Was: Decide the gate for a reader inside nested loops, where the inner list is made for each outer item. | Ruling 9's `some` is over one list, and R15 rules only what a per-item condition may read. | 05 § 11.1 (10); body 05 § 7.4 |
| E59 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide whether `alwaysRun` is allowed on a node whose gate is over the size bound. | Ruling 10 allows it "only where publish cannot derive a gate"; A12 lists "a node with no derivable gate, and a gate over the size bound" as two things. | 05 § 11.1 (11); body 05 § 7.7 |
| E60 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Name every case where publish cannot derive a gate. | The rulings name two, and `alwaysRun` is refused anywhere else. | 05 § 11.1 (12); body 05 § 7.6 |
| E61 | **Ruled 2026-12-22 (`design-rulings.md`, R53).** Was: Decide what publish does with a node that nothing reads: refuse it, warn, or leave it with a gate that never holds. | #1547's title says such a node "doesn't run"; no ruling says what the author is told. | 05 § 11.1 (13) |
| E62 | Decide the publish note on calls in flight for a loop that always has a number. | 31 counts a `maxParallel: null` loop by its list's length or as unbounded (31 part 04 § 8). May be a plan matter. **Ruled 2026-12-23** (`design-rulings.md`, R149). | 05 § 11.1 (19) |

### 1.8 Checks, deliverables and delivery

| Id | The decision | Why it matters | Where |
|---|---|---|---|
| E63 | **Ruled 2026-12-22 (`design-rulings.md`, R47).** Was: Decide whether a check carries `alwaysRun` and `onEmpty`, and whether it is a root, as a deliverable is, or a reader with a derived gate and a skip reason of its own. | A check that is gated away blocks nothing, and one that always runs costs every job. H2 gives a check "the same structs as every node" and names only `expect` and `dependsOn`. | 01 § 20.1 (4), 05 § 11.1 (14), 07 § 13.1 (1), 07 § 13.1 (2); body 01 § 10, 07 § 1.2 |
| E64 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** The file's name `check_results` is ruled (`design-rulings.md`, R81). Decide whether a list of `check_result` is a built-in format or a file in each package. | Every check loop names it, now that formats are always named. | 07 § 13.1 (3); body 07 § 1.4 |
| E65 | **Ruled 2026-12-22 (`design-rulings.md`, R46).** Was: Decide where a deliverable's `onEmpty.sentence` is shown and recorded for `hold` and `fail`. | At 31 a held deliverable is recorded as *held: empty* and a failed one fails the job "naming the deliverable"; no ruling says which of those the sentence replaces. Under R24 this now reaches object-format deliverables too. | 07 § 13.1 (5); body 07 § 2.5 |
| E66 | **Ruled 2026-12-22 (`design-rulings.md`, R58).** Was: Decide whether Milestone 40 builds the account's kind-to-endpoint section. | 31 planned it together with the two channels (31 part 06 § 8), and P39 speaks of the channels only. | 07 § 13.1 (7); body 07 § 3.2 |
| E67 | **Ruled 2026-12-22 (`design-rulings.md`, R45).** R45 states what 31 already does: 31's `email` kind is link-only and only `pdf` attaches, so the migration step that added `pdf` (step 47a) is withdrawn (`design-rulings.md`, R98). Whether a folder listing both kinds sends one message or two is K33a. Was: Decide what the `email` kind sends when the folder does not list `pdf`. | It is what the recipient gets. The 31 design defines the `pdf` kind's message and its link-only fallback, and nothing for `email` alone. | 07 § 13.1 (8); body 07 § 3.2 |
| E68 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide whether a 31 job's PDF carries the job id in its footer. | PDFs are made in shared code, and P38 names only the copy, the log and release. The footer's place and wording are slice 5's (K31). | 07 § 13.1 (11) |
| E69 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide whether a release reason of only spaces is refused, and any limit on its length. | The reason is required and is the record of why a blocked note went out. | 07 § 13.1 (12) |
| E70 | **Ruled 2026-12-22 (`design-rulings.md`, R41).** Was: Decide whether the retries, the window and the operator alert of an ordinary delivery apply to a release's delivery that fails, and whether the release can be tried again. | A clinician who released a note needs to know whether it went. | 07 § 13.1 (13); body 07 § 5.1 |
| E71 | **Ruled 2026-12-22 (`design-rulings.md`, R42).** Was: Decide whether a released deliverable can be released again, or its release withdrawn. | Nothing says either; the log is append-only. | 07 § 13.1 (14) |
| E72 | **Ruled 2026-12-22 (`design-rulings.md`, R43).** Was: Decide whether a blocked deliverable in a job that failed can be released. | A failed job delivers nothing (31 part 06 § 8), and ruling 11 does not name this case. | 07 § 13.1 (15) |
| E73 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide how "sent alone" is formed for a released deliverable where the folder's bundle is `zip`: a plain attachment, or an archive of one. | It is the file the recipient opens. | 07 § 13.1 (16) |
| E74 | **Ruled 2026-12-22 (`design-rulings.md`, R44).** Was: Decide what the message after a release says, when the job has already sent "no document could be sent". | The recipient gets two messages about one job. | 07 § 13.1 (17) |
| E75 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** **Corrected 2026-12-22:** already ruled by `review-delivery.md`, rulings 6, 16 and 17: a manual copy of the whole text is a `copy`; only a copy of part of the text is a `copy_partial`. Was: Decide whether a manual copy of the whole text is a `copy` or a `copy_partial`. | The two kinds hash different text and read differently in the log. That each is an event kind of its own is ruled (R23). | 07 § 13.1 (19); body 07 § 7 |

### 1.9 The record

Nearly everything about the record's shape is left to slice 5's plan and is in § 2.5. Its storage
version's number is ruled (R27), and so is the place of its log (R26).

| Id | The decision | Why it matters | Where |
|---|---|---|---|
| E76 | **Ruled 2026-12-24** (`design-rulings.md`, R203). Decide what the new provenance contract version holds for 32. | Two notes say the contract changes and none lists the changes; 31's rule is that a contract version is released first and stamped on every job. May be a plan matter. | 08 § 15.1 (2); body 08 § 1.2 |
| E77 | Decide the rerun comparison's open points: the `reason` values, where and when outcomes are stored, how the verdict is derived, a leaf expected `false`, and the member naming the earlier job and the door. | The verdict is what the record tells a clinician about a rerun. May be a plan matter; the seed and History's line are K11 and K33. **Ruled 2026-12-23** (`design-rulings.md`, R155 to R159). | 08 § 15.1 (21); body 08 § 10 |

### 1.10 The migration

| Id | The decision | Why it matters | Where |
|---|---|---|---|
| E78 | Decide where the migration's report is kept at 32, and what it holds beyond notices, hand edits and renames. | It is all the author sees of the migration. 31's report held `options`, counts and compared texts and was attached to the publish record; 32 compares nothing. **Ruled:** as at 31, attached to the migrated version's publish record (`design-rulings.md`, R145). | 09 § 14.1 (1); body 09 § 1.2 |
| E79 | Decide where a package's hand edits and the agent's choices are stored, for the fixtures and the public packages. | 31 kept `hand-edits/` and `options.json` beside each package; A10 says only "records it in the notice". **Ruled:** as at 31, `hand-edits/` and `options.json` beside each package (`design-rulings.md`, R145). | 09 § 14.1 (2) |
| E80 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide what the rewriter writes in `question` before the hand edit (steps 47 and 52). | The package must refuse publish until the edit is made, and must still be a readable folder. | 09 § 14.1 (3) |
| E81 | Decide which notice step 56 writes for which `if`. | "A notice for each one it removes or leaves" (`gates.md`, ruling 7) does not say whether every `if` is meant or only the gates the 30-to-31 migration wrote, which the source does not mark. **Ruled:** one notice for every `if` on a node, removed or left (`design-rulings.md`, R144). | 09 § 14.1 (6) |
| E82 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** **Corrected 2026-12-22, in part:** the design's own examples of a macro choice at 32 now write the plain read, `{ "var": "input.<id>.value" }`, by `input-kinds.md`, § The input declaration (01 § 12.1, 02 § 2.4, 06 §§ 8.4 and 13.6). The rewriter's rule and how it tells a macro choice are answered by the same proposal and stated in part 09: the comparison becomes the bare read, and an input is a macro choice when it is an optional `boolean`, a macro's or macro folder's `if` reads it, and every read of it is `=== true`, or every read is `!== false` (09 § 4.4, steps 32, 32a and 32b; 09 § 14.1 (7)). Was: Decide the rule a macro's `if` becomes in step 32, and how the rewriter tells a macro-choice input from any other optional boolean. | "Their conditions become plain reads" has no example; a wrong guess changes which macros are offered. | 09 § 14.1 (7) |
| E83 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide whether the rewriter writes `email_body` on any input. | At 31 an email's body fills the input named `consult_draft`; P12 and P13 remove that rule, so without the channel a migrated package takes no body. Fact (2026-12-22): in the fixture `test/general` the input `consult_draft` is a list, and P13 puts `email_body` "only on a text input". | 09 § 14.1 (8) |
| E84 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide what step 29 does with two loops over one snippet folder whose `itemLabel`s name different fields. | One `title` for each folder item cannot serve both loops. | 09 § 14.1 (14) |
| E85 | Decide whether the rewrite of a read of an `.items` element's `label` (step 27) is a step of its own. | No ruling names it; without it a migrated rule reads a member that no longer exists. May be a plan matter. **Ruled:** a step of its own, reported in the renames line (`design-rulings.md`, R143). | 09 § 14.1 (22) |
| E86 | **Ruled in part 2026-12-22 (`design-rulings.md`, R99):** the node is a `rendered` node after the loop that writes each heading and each item's text from the loop's `.items`; every reader of the loop's `.content` is pointed at it; the loop, its `returns` and its `format` are unchanged. Not tried on a package. Still to decide for the heading node of step 29a: its id, its `if` where the loop has one, what the step reports, and which plan builds it. Also who writes its derived members if it is built before the formatter (09 § 5). | R1 gives the rule. The node is what keeps every delivered heading unchanged, and the author finds a node they did not write. May be a plan matter. **The rest ruled 2026-12-23** (`design-rulings.md`, R163). | 09 § 14.1 (24); body 09 §§ 4.3 and 6.2 |
| E87 | Decide the id and the shape of the `computed` node step 34 adds. | The author finds a node they did not write, and the package's reads are pointed at it. May be a plan matter. **Ruled 2026-12-23** (`design-rulings.md`, R150). | 09 § 14.1 (9) |
| E88 | Decide the map from 31's bindings to 32's catalogue entry names, for step 39. | The entries are written fresh with snake_case names (P33); the notes give examples only. It waits on E29. May be a plan matter. **Ruled (found settled on 2026-12-23):** each 31 agent's name in snake_case, and `text_writer` for 31's `test-json` (`design-rulings.md`, R56 and R82; part 09 § 4.5, step 39). | 09 § 14.1 (10) |
| E89 | Decide whether the rewriter writes `\r\n`, or leaves it to intake. | It decides whether a migrated folder on disk is in the stored form. May be a plan matter. **Ruled:** the rewriter writes `\r\n` itself (`design-rulings.md`, R142). | 09 § 14.1 (12); body 09 § 4.1 |
| E90 | Decide the snapshot's rules: in which plan it is first regenerated, whether each later slice regenerates it when it changes results on purpose, and whether the three hand-rewritten packages get one. Also which function or script makes it at 32: it is made from a package that publishes, after the hand edits, and not by `Migrate(files)`; and what migrates a test an author wrote. | The snapshot is what the fixtures' tests compare against. May be a plan matter. **Ruled 2026-12-23** (`design-rulings.md`, R153). | 09 § 14.1 (16); body 09 § 4.10 |
| E91 | Decide when step 62, the rewriting by hand of the three packages that do not publish at 31, is done, and in which slice. | It needed W2, closed by R80, and the fixtures are raised to "32 so far" at every slice. May be a plan matter. **Ruled (found settled on 2026-12-23):** in slice 6, among the migration's last steps (`design-rulings.md`, R60; part 09 § 4.11). | 09 § 14.1 (17) |
| E92 | **Answered 2026-12-22: the proposal in `open-decisions-proposals.md` was accepted by the owner.** Decide what the agent records after reading the run on dev, and who reads its record. | That reading is the whole proof of a migrated package beyond "it publishes at 32". | 09 § 14.1 (18); body 09 § 7 |
| E93 | **Ruled 2026-12-22 (`design-rulings.md`, R59).** Was: Decide the bulk publish door: its route under `Operator/`, which packages it takes, whether it moves pins, what it records, what owners are told, and whether the owner approves each run. | At a model swap every package in use must be published again before it runs (P25). 31's republish path moved pins and told owners; no ruling says the 32 door does. | 09 § 14.1 (19); body 09 § 10.1 |
| E94 | **Ruled 2026-12-22 (`design-rulings.md`, R60).** Was: Decide the switch beyond A19's four steps: the satellites, the go/no-go gate with its measured conditions, the production and operator pins, whether an account pinned to a public package moves when that package is published at 32, and what "the migration's last steps" in slice 6 are. | The switch is the one step that reaches every clinician. | 09 § 14.1 (20); body 09 §§ 9.3 and 11.2 |
| E95 | **Ruled 2026-12-22 (`design-rulings.md`, R61).** Was: Decide how, and by whom, the owner of an account package is told that it stays at 31 and stops when 31 is retired. | R30 rules that each is told, with a date, before the retiring starts; it does not say how or by whom. Their package stops running on a date they did not choose. | 09 § 14.1 (21); body 09 §§ 2 and 12 |

## 2. Left to a slice's plan

The notes leave these to a plan on purpose. An entry sits under the plan the notes name. Two
groups are added to the eight the slices give, because the notes name them: the line-ending plan
(§ 2.9), and items left to every slice's plan, to the writing of the spec text, or to a later
milestone (§ 2.10).

### 2.1 Slice 1: files and the converter (#1605)

| Id | Left to the plan | Where |
|---|---|---|
| K1 | **Ruled 2026-12-24** (`design-rulings.md`, R182). Which slice builds the narrowing mechanism: #1545 is listed in slice 2, and slice 1 uses it for the `media_type` lists and `extract.format`. Settled when the converter plan is written (`triage.md`). | 02 § 8.4 |
| K1a | Whether the mail service gives attachments in the sender's order. If it does, the refusal for an unmatched attachment says the position; if not, never (`design-rulings.md`, R96). **Read 2026-12-24:** Microsoft Graph's pages say nothing about the order of a message's attachments, and the attachment has no position member. So by R96 the refusal never says the position. | 02 § 6.3 |
| K2 | The refusal sentences for audio, email, DICOM and archives; for a transcript file on a text input; for an unnamed attachment; and for each file limit (`input-kinds.md`). **Drafted 2026-12-22** in `clinician-sentences.md`; ruled in slice 6's sitting. | 02 § 8.4 |
| K3 | **Ruled 2026-12-24** (`design-rulings.md`, R183). The Create page's widgets for files, how an agent declares the media types it accepts, and the limits' numbers, with their place in the header (`input-kinds.md`, § Open). | 02 § 8.4, 08 § 15.4; body 02 §§ 2.2 and 2.8 |
| K4 | **Ruled 2026-12-24** (`design-rulings.md`, R203): 8, with the line endings. The number of the new `effectiveInputHash` definition (`input-kinds.md`, § The converter). | 02 § 8.4, 08 § 15.4 |
| K5 | **Ruled 2026-12-24** (`design-rulings.md`, R181). The extraction row: its key, its section and its member names; what happens to 31's `kind` and `extractor` on an input's header entry; how the per-account confidence gate is accounted for; and extraction limits, which are outside the header's ten (`reconciliation.md`, points 25, 26 and 28). The row ceiling is N21. | 02 § 8.4, 08 § 15.1 (4), 08 § 15.1 (6), 08 § 15.4 |
| K6 | **Ruled 2026-12-24** (`design-rulings.md`, R184). Where an extraction's pinned text sits in a test file when the input is also read as `.value`. | 01 § 20.1 (7), 02 § 8.4 |

### 2.2 Slice 2: producers, and the nodes that name what answers them (#1606)

| Id | Left to the plan | Where |
|---|---|---|
| K7 | The publish sentences for an inline schema and for a bare `markdown`; the migration's naming notices and its handling of one shape used by several inputs; how "always named" reads with a function's formats (`formats.md`, "Left to the plan"). | 02 § 8.4, 09 § 14.4 |
| K8 | **Ruled 2026-12-24** (`design-rulings.md`, R185). The formatter: the script's name and arguments; the full list of what the stored form covers beyond the four rewrites and the derived members; its writing of the derived members; and which slice adds the rule rewrites, since the formatter is slice 2's and the operations are slice 3's (`package-questions.md`, P42; `producers.md`, round 11). | 03 § 15.1 (11), 03 § 15.4, 04 § 13.4, 09 § 14.4 |
| K9 | **Ruled 2026-12-25** (`design-rulings.md`, R277 and R279; the startup check covers `models.json` and `keywords.json` too). The startup check over the new catalogue files; `requires.features` and the closed `resolve.json` schema (`producers.md`, round 5). | 04 § 13.4, 08 § 15.4 |
| K10 | **Ruled 2026-12-25** (`design-rulings.md`, R277, R278 and R280). `resolve.json` and `lock.json`: what they show for a model; the `models` list beside `agents`; the `bindings` member; the name and shape of `leaves`; a generated entry's key; `documentVersion` and the schema's new entries; the stand-in's model entry (`producers.md`, round 11). The placement list is K36; the `features` spellings are K43. | 04 § 13.4, 08 § 15.1 (23), 08 § 15.4; body 08 § 12 |
| K11 | **Ruled 2026-12-24** (`design-rulings.md`, R186). The seed's value and who sets it, and the shape of the publish note for a node with no fixed seed (`producers.md`, round 11, "Left to the plan"). | 04 § 13.1 (9), 04 § 13.4, 08 § 15.1 (21), 08 § 15.4 |
| K12 | The migration that writes `using` (`producers.md`, round 11, "Left to the plan"). R29 rules that the step is built in the slice that changes the format. **Ruled since:** step 39 writes `using` (`design-rulings.md`, R29, R56, R82 and R134). | 09 § 14.4 |

The check of the SNOMED search route was done on 2026-12-21 (N17; `design-rulings.md`, R39).

### 2.3 Slice 3: the rule language and classifiers (#1607)

| Id | Left to the plan | Where |
|---|---|---|
| K13 | The checker, the printer's parser, the conformance vectors and `plainConverts` for the new operations; a conformance vector for each new `null` row (`producers.md`, round 6, "Left for the plan"). | 03 § 15.4 |

The pairing operations, `pair` and `join`, are not slice 3's and are not in 32
(`design-rulings.md`, R116). Pairing stays refused, as at 31. The pairing round's rulings, R90
to R97, are kept as the starting design, and #1485 moves to Milestone 44 on GitHub when the
owner gives the word to post; **read on GitHub 2026-12-25: #1485 is in Milestone 44, so the move is made** (W1). The type-check test
for `reduce` was done on 2026-12-21 and `reduce` is ruled in, limited to a number (N22; R40).

### 2.4 Slice 4: gates (#1608)

| Id | Left to the plan | Where |
|---|---|---|
| K14 | **Ruled 2026-12-24** (`design-rulings.md`, R187). The generated classifier's id and row key (`gates.md`, ruling 15), and so its stub key in a test and what a macro row's `classifier` member holds for it. | 01 § 20.1 (6), 04 § 13.4, 05 § 11.4, 06 § 21.1 (10), 06 § 21.4, 08 § 15.1 (12), 08 § 15.4, 09 § 14.4; body 05 § 7.10, 08 § 5.5 |
| K15 | How derived gates use `some`. **Corrected 2026-12-22:** no note leaves this to a plan; the list "Left to slice 4's plan" in `gates.md` does not hold it, and the citation was wrong. The stored form of a `some` gate over a loop's `.items` and over a snippet folder is not ruled and is put to the owner (`../design-review.md`, 2-F1 and 2-F2; part 03 § 15.4). What a per-item condition may read is ruled (R15); nested loops are E58. **Ruled since:** R102 and R115 (`design-rulings.md`). | 03 § 15.4 |
| K16 | The statement that gates cannot prevent every unused call, a check that blocks a finished deliverable among its cases. | 05 § 11.4, 07 § 13.1 (24) |
| K17 | The other parts that change with gates: scheduling, the diagram, `requires`, the sentences, the in-package tests and the conformance cases. | 05 § 11.4, 09 § 14.4 |
| K18 | Round 8's conditions for combining, checked against macros with different `if`s, for the day the switch exists (`gates.md`, ruling 17). | 05 § 11.4, 06 § 21.1 (11), 06 § 21.4 |
| K19 | The tests #1547 lists, the `case` branch test among them. | 05 § 11.4 |
| K20 | **Ruled 2026-12-25** (`design-rulings.md`, R233 and R281). `resolve.json`'s members for the gate and for where each part of it came from. The notes name no plan for this; it is put here with the gates. | 05 § 11.1 (15); body 05 § 7.8 |

The measurement of waiting for a gate is slice 4's too; it is N46.

### 2.5 Slice 5: record, review and delivery (#1609)

| Id | Left to the plan | Where |
|---|---|---|
| K21 | **Ruled 2026-12-24** (`design-rulings.md`, R173 and R174). The record's member names and groups (`names.md`, H1): whether a row's `label` becomes `title`; whether the flags regroup as `dependsOn`; what a `for` row writes for `parallel` now that it is one integer and `itemLabel` is gone; the deliverable row's and the delivery row's names. | 04 § 13.4, 05 § 11.4, 07 § 13.1 (22), 08 § 15.1 (1), 08 § 15.4 |
| K22 | **Ruled 2026-12-24** (`design-rulings.md`, R174). The members of a loop's row, now that `maxParallel` and `itemLabel` are gone; `format` on a flow node's row; whether the row keeps `itemNameHash` and `positionName`, and 31's cap of 120 characters on a name; the member that holds the full chain of `for`s. | 05 § 11.1 (3), 05 § 11.4, 08 § 15.1 (7), 08 § 15.1 (13), 08 § 15.1 (16) |
| K23 | **Ruled 2026-12-24** (`design-rulings.md`, R175). `skipReason` and `notNeededBy`: the shape of `notNeededBy`; their values on a row that ran; the value for a node in an untaken branch or skipped for one of 31's reasons; whether a derived gate's evaluation is a decision row; the decision site of an `if` flow node's `condition`. | 05 § 11.1 (16), 05 § 11.4, 08 § 15.1 (11); body 05 § 7.9, 08 § 5.4 |
| K24 | **Ruled 2026-12-24** (`design-rulings.md`, R176). The row's `binding` object after `bindings.json` was removed, and the `detector` and `service` members. Two passages of `producers.md` differ: lines 429 to 431, "The record needs no rename. A node row already has `"agent": { "name", "version", "binding" }` … A `detect` node's row has a `detector` member of the same shape."; lines 724 to 726, "round 10 removed `bindings.json` and dropped `via` … What the row's `binding` holds after that is not ruled". The names round then left the record to slice 5's plan (`names.md`, H1). | 04 § 13.1 (3), 08 § 15.1 (8), 08 § 15.2 (1), 08 § 15.4; body 04 § 3.2, 08 § 5.2 |
| K25 | **Ruled 2026-12-24** (`design-rulings.md`, R177). The row's member names for the model entry, the service's report, the declared mark, the service and the edition; for evidence (round 2's names are "illustrative"); and for the two retry numbers, with how an `onEmpty` retry and an `onFailure` of `fail` are shown. | 04 § 13.4, 08 § 15.1 (8), 08 § 15.1 (10), 08 § 15.1 (14) |
| K26 | **Ruled 2026-12-24** (`design-rulings.md`, R178). The member that holds a `retrieve` node's query on its row. | 04 § 13.1 (7), 08 § 15.1 (9); body 04 § 5.4 |
| K27 | **Ruled 2026-12-24** (`design-rulings.md`, R179). Per-leaf entries: their member names; how an input's kept values and per-leaf hashes sit on its record (`patient-data.md`, "Left to slice 5's plan"). Which lists are kept is ruled (R34). | 02 § 8.4, 08 § 15.1 (17), 08 § 15.1 (18), 08 § 15.4 |
| K28 | **Ruled 2026-12-24** (`design-rulings.md`, R180). Origins of a file read as `.value`, an email's body and a transcript file; the two default members' names, and whether "the door applied it" is an origin or a flag. | 08 § 15.1 (4), 08 § 15.1 (5); body 08 §§ 3.2 and 3.3 |
| K29 | **Ruled 2026-12-25** (`design-rulings.md`, R284 to R287). The log: where `events` is stored and served; its order under two events at once; its storage version; each entry's member names and the bytes its hash covers; what a `delivery` entry holds (`review-delivery.md`; the review's 5-F14, left to this plan on 2026-12-22, the owner not objecting: the "hashes of the bytes sent" in part 08 § 9.3's example is not a ruling). That it sits beside the sealed record is ruled (R26). | 07 § 13.1 (20), 08 § 15.1 (20), 08 § 15.4; body 07 §§ 8 and 9, 08 § 9.3 |
| K30 | **Ruled 2026-12-24** (`design-rulings.md`, R188). The hashed stages: what the plain-text projection is; where each hash sits in the record and what it is called; whether Copy copies the projection or the Markdown. | 07 § 13.1 (19), 07 § 13.1 (21), 08 § 15.1 (19), 08 § 15.4 |
| K31 | **Ruled 2026-12-24** (`design-rulings.md`, R189). The job id in the PDF footer: its place and wording. See E68. | 07 § 13.1 (11) |
| K32 | **Ruled 2026-12-24** (`design-rulings.md`, R190). What an email sender is told when their deliverable is blocked, and after a release (`review-delivery.md`, "Left to slice 5's plan"). | 07 § 13.1 (18); body 07 § 11 |
| K33 | How History orders and draws rows of the new kinds, `detect` and `retrieve` among them, and History's line for the rerun comparison (`reconciliation.md`, point 24; `producers.md`, round 11). Under R25 both wait for Milestone 41 on the screen; the parts still list them with these plans. | 08 § 15.1 (21), 08 § 15.1 (22), 08 § 15.4; body 08 § 11 |
| K33a | **Ruled 2026-12-24** (`design-rulings.md`, R191). Whether a folder that lists both `email` and `pdf` sends one message or two. At 31 it is one message for each kind (`design-rulings.md`, R98). | 07 §§ 3.2, 5.2 and 13.1 (8); 01 § 11.2 |
| K33b | **Ruled 2026-12-25** (`design-rulings.md`, R288). Who hashes a copy, and what the Web sends to the Api for it. Left to this plan on 2026-12-22, the owner not objecting (`design-rulings.md`, "Left to slice 5's plan"; the review's 5-F10). | body 07 §§ 7 and 8, 08 § 9.3 |
| K33c | **Ruled 2026-12-25** (`design-rulings.md`, R289). Where a copy made while the job is still `delivering` is recorded. The log starts at the seal, and its first entry holds the record's hash. Left to this plan on 2026-12-22, the owner not objecting (`design-rulings.md`, "Left to slice 5's plan"; the review's 3-F6). Not checked: whether the Web shows Copy during `delivering` today, and when a failed job's record gets its `recordHash`. | body 07 §§ 5.1, 7 and 8, 08 §§ 9.1 and 9.3 |

### 2.6 The placements plan, first in slice 5

| Id | Left to the plan | Where |
|---|---|---|
| K34 | **Ruled 2026-12-24** (`design-rulings.md`, R192). The scope of a placement's number: over one macro's placements, or over every macro placement of the node. | 06 § 21.1 (1), 06 § 21.4; body 06 § 8.3 |
| K35 | The engine's two marker sentences, word for word, and whether the order sentence is sent when exactly one placement is offered (`macros-round.md`, "Left to that plan"). **Tried 2026-12-25:** one wording of the two sentences, and the order sentence sent for one marker; neither did harm on the stand-in (`model-trials.md`). **Ruled 2026-12-25:** both sentences and when the order sentence is sent (`design-rulings.md`, R254), and how `resolve.json` and the record show it (R259, R260). Closed. | 01 § 20.3, 06 § 21.1 (2), 06 § 21.4, 09 § 14.4; body 06 § 11.2 |
| K36 | **Ruled 2026-12-25** (`design-rulings.md`, R259, R260 and R282). How `resolve.json` and the record show the marker sentence, and the shape of `resolve.json`'s placement list. | 06 § 21.1 (3), 06 § 21.4, 08 § 15.1 (15), 08 § 15.1 (23), 08 § 15.4 |
| K37 | **Ruled 2026-12-24** (`design-rulings.md`, R193). An author's `sentence`: the placement form of a snippet inside the string, and how more than one line is written. | 06 § 21.1 (4), 06 § 21.4; body 06 § 11.3 |
| K38 | The reply check's sentences for a missing or repeated numbered marker, and what the check says about a marker written without its number. | 06 § 21.1 (5), 06 § 21.4; body 06 § 12.3 |
| K39 | **Ruled 2026-12-25** (`design-rulings.md`, R283, changed by R290: every placement is listed). How a part's placements appear in the record, in `units`. | 06 § 21.1 (6), 06 § 21.4, 08 § 15.1 (15), 08 § 15.4 |
| K40 | The refusal sentences for a bare `macro.<id>` and a bare `part.<id>`. | 06 § 21.1 (7), 06 § 21.4 |
| K41 | **Ruled 2026-12-25** (`design-rulings.md`, M14 already rules it; found 2026-12-25, tests only are left). `ordered` over numbered placements, as M14 defines it (`placements.md`, "Left to the plan"). | 06 § 21.4 |

The measurement of the numbered marker is this plan's too; it is N1.

### 2.7 Slice 6: names, migration and the production switch (#1610)

| Id | Left to the plan | Where |
|---|---|---|
| K42 | **Ruled 2026-12-24** (`design-rulings.md`, R194). What a `while` does when it reaches `stop.max`. 31 part 04 § 3.2 says "reaching the bound is a named state: *"stopped at its bound of 3; the check never stopped holding"*; the run continues with the last pass's output"; `names.md`, lines 52 and 53, says "Not checked: how many sentences name a renamed member; what a `while` does when it reaches its `max`.", and leaves it to this plan (line 510). Part 05 quotes 31 and does not state it as 32's rule. | 01 § 20.1 (14), 05 § 11.2 (1), 05 § 11.4, 09 § 14.4; body 01 § 8.2, 05 § 4 |
| K43 | **Ruled 2026-12-24** (`design-rulings.md`, R195). The new spelling of the four hyphenated values outside authored files, of the record's hyphenated values (the full list is not written), and of the `requires.features` values. | 01 § 20.1 (15), 08 § 15.1 (3), 08 § 15.1 (23), 08 § 15.4, 09 § 14.4; body 01 § 2, 08 § 2 |
| K44 | The refusal sentence for each old name, such as `input.<id>.title`. | 03 § 15.4, 05 § 11.4, 09 § 14.4 |
| K45 | The sentences that name a renamed member: about 34 of 412, by word match (`audit.md`, fact 5, corrected 2026-12-23 from 382). | 05 § 11.4, 09 § 14.4 |
| K46 | The review of every sentence, once, after the renames (`names.md`, ruling 19): the engine's fixed sentence for an empty value (#1483; `names.md`, ruling 29); the new failure sentences and their ids; the catalogue's refusal of agents with tools (the refusal itself is built in slice 2 since R249; its sentence is still reviewed here); and the sentence for each new refusal of the rule language (a list operation's rule that is not a boolean, `item.parent` with nothing enclosing, a `merge` operand that is not a list, a `reduce` whose three types differ, `!== false` on a judgement's answer, an unformatted file). The clinician sentences in it are W3. | 03 § 15.1 (13), 04 § 13.4, 06 § 21.4, 07 § 13.1 (6) |

Whether K42, K43 and K44 move to the renames plan is Y3.

### 2.8 The renames plan

| Id | Left to the plan | Where |
|---|---|---|
| K47 | The plan for the renames and regroupings, and the name map its identity check uses (`migration-round.md`, "Left to the plans"). Under R29, #1474 is built with the renames. | 09 § 14.4; body 09 § 9.2 |
| K48 | **Ruled 2026-12-24** (`design-rulings.md`, R197). Which steps are pure renames, and so inside the identity check. Some of what the names rounds ruled changes behaviour: item naming (step 30), an added heading node (step 29a), a required `title` (step 28), a new `onFailure` (step 43), and a `parallel` that turns "uncapped" into 15 (step 10). No ruling splits the two; the planning agent's note that "the plan must split the two" is not a ruling. | 09 § 14.1 (23); body 09 § 9.2 |

### 2.9 The line-ending plan

| Id | Left to the plan | Where |
|---|---|---|
| K49 | **Ruled 2026-12-24** (`design-rulings.md`, R198 and R199). A `\n` literal in a rule under the line-ending switch: refused, rewritten or left; its meaning in each operation; and the migration's step (`quick-rulings.md`, #1465). | 03 § 15.1 (2), 03 § 15.4, 06 § 21.1 (13), 06 § 21.4, 09 § 14.1 (11), 09 § 14.4; body 03 § 10, 09 § 4.9 |
| K50 | **Ruled 2026-12-24** (`design-rulings.md`, R199). The join of a part's lines, and of the other array members (`text`, `instruction`, `question`, `classifier.body`), at 32. | 03 § 15.4, 06 § 21.1 (13), 06 § 21.4, 09 § 14.4; body 06 §§ 5.1 and 16.4 |
| K51 | **Numbers ruled 2026-12-24** (`design-rulings.md`, R203): 8, 5 and 8; the definitions' text is still the plan's. The three hash definitions after the switch. | 08 § 15.4, 09 § 14.4 |

### 2.10 Every slice's plan, the spec text, and later milestones

| Id | Left to | What | Where |
|---|---|---|---|
| K52 | each slice's plan | The wording of each notice, and the exact order of the rewriter's steps beyond A18 (`migration-round.md`, "Left to the plans"). **For the renames plan, ruled 2026-12-25:** the order is R325, and each notice is a draft sentence reviewed in slice 6 (R339). | 09 § 14.4 |
| K53 | the plans | **Ruled 2026-12-24** (`design-rulings.md`, R200). Which in-package tests the fixtures hold. | 09 § 14.4 |
| K54 | each slice's plan **Since ruled:** the `!== false` rewrite (R65) and the transcript node (R150). | The rewriter's steps each slice adds (`migration-round.md`, A15): the rewrite of `!== false` on a judgement's answer and the hand edit for a gate over the size bound (A12); the rewrite of a 31 `.title` read (`names.md`, H32); the `computed` node that flattens a transcript (`input-kinds.md`, § Transcripts). | 03 § 15.4 |
| K55 | the slices' plans | **Ruled 2026-12-24** (`design-rulings.md`, R196). The stub for a `detect` or `retrieve` node in an in-package test, which makes a call a test cannot make, and the stub keys of the new kinds (`reconciliation.md`, point 23). | 01 § 20.1 (7), 04 § 13.1 (14), 08 § 15.4 |
| K56 | the writing of the spec text | The reviewed sentence for a `detect` or `retrieve` node on a package's own format (`package-questions.md`, "Left where earlier rulings put them"). | 04 § 13.4 |
| K57 | Milestone 41 | The Editor's picker and its controls (`input-kinds.md`, § Text formats); the Editor's preview of each gate (#1558); in-app editing of a composed deliverable, whose whole design is #1616's. | 02 § 8.4, 05 § 11.4, 07 § 13.1 (25) |
| K58 | later milestones, by GitHub's current split (`triage.md`) | A classifier for each placement of one macro (#1614); body `if`s moved into headers (#1428); the combining switch's measurements (#1598 to #1600). | 05 § 11.4 |

## 3. To measure or to check

Each entry is a ruling, or a statement the parts make, that rests on something not measured or
not checked. The last column says what would settle it. Five entries are the remainders of the
new rulings, and each names its ruling: N17 (R21), N22 (R13), N25 (R1), N26 (R8) and N27 (R24).

### 3.1 On a model

| Id | What rests on it | What would settle it | Where |
|---|---|---|---|
| N1 | The numbered marker, the order sentence, the engine's two sentences and an author's own sentence have not been tried on a model. M1, M4, M10, M13 and M14, the numbering of `placements.md`, and the macro rows' "found once" rest on it. **Measured once, 2026-12-25,** on the stand-in: 400 of 400 replies valid, the number copied every time; the sentence made no measurable difference; a prompt order against the places asked fails every time (`model-trials.md`). | The measurement on fictional text that slice 5's placements plan makes. | 01 § 20.3, 06 § 21.3, 06 § 21.4, 08 § 15.3, 08 § 15.4, 09 § 14.3 (3), 09 § 14.4 |
| N2 | The classifier rulings of round B, P1 to P9: the `classifier` struct, a `quoted` judgement as a classifier, the generated classifier, `answer: null`, and the question placed after the body. "Not tried on a model: any of it." The question before the body against after it is to be added to #1598. **Tried once, 2026-12-25,** on the stand-in: `answer: null`, a quoted judgement and the question after the body. Two faults found: a quote from a Markdown source loses its markup, and a node that reads two texts cannot name the source unless the prompt tells them apart (`model-trials.md`). **Tried again 2026-12-25,** 40 new fictional notes and 320 calls: the question after the body and before it gave the same answer on 79 of 80 pairs, so no difference is shown on the stand-in. | A trial of each on a model, on fictional notes. | 01 § 20.3, 03 § 15.3, 04 § 13.3, 05 § 11.3, 06 § 21.3, 09 § 14.3 (3); body 04 § 7.4 |
| N3 | The line-ending switch, the marker measurement, and the join and the inline wording (#1522) were measured on one model, the closed-weight stand-in, and one task. | The same measurements again when an open-weight model is chosen (`package-questions.md`, P29; W5). | 02 § 8.3, 03 § 15.3, 06 § 21.3, 09 § 14.3 (3) |
| N4 | The `quoted` check was measured on one closed-weight model and eight fictional notes. | The same measurement on the models clients will use. | 04 § 13.3; body 04 § 2.3 |
| N5 | The replacement of the four concept nodes was measured once, on 2026-12-13, on the stand-in with loose and tight prompts. No match rate is set (`migration-round.md`, A14). | A match rate, and a measurement against it on the model clients will use. | 04 § 13.3, 09 § 14.3 (4); body 04 § 6 |
| N6 | `expect.reproducible` on an agent node has no agent definition with a fixed seed or decoding settings behind it today, and no open-weight model is chosen. | An agent definition that fixes both, and a rerun that compares. | 04 § 13.3; body 04 §§ 3.5 and 8.1 |
| N7 | The rerun comparison on the models clients will use. The stand-in gave the same 16 classifier answers on two runs of eight fictional notes, on one model. | Reruns on the chosen models. | 08 § 15.3 |
| N8 | A hosted model's identity is declared and not verified. | #1613, in a later milestone: a check by behaviour and by the server's own report. | 04 § 13.3, 08 § 15.3; body 04 § 3.5 |
| N9 | The cost of one call for each macro question is reasoned, not measured. | The measurements that decide on combining, #1598 to #1600. | 06 § 21.3 |
| N10 | The list operations were tried once, on the saved replies for eight fictional notes, with a small evaluator written for the trial and not the engine's; only `filter`, `map`, `some` and `last` were used. | The engine's evaluator run on the full set of operations. | 03 § 15.3 |

### 3.2 On a service

| Id | What rests on it | What would settle it | Where |
|---|---|---|---|
| N11 | The converter: its prices, its output over days, heading levels on scans, the processing location, and real Word files and real scans. | The converter slice's measurements on the document service. | 02 § 8.3; body 02 § 3.4 |
| N12 | **Started 2026-12-22 (R89):** day one, two fictional files (a PDF with a text layer, a PNG of pixels), `prebuilt-read` and `prebuilt-layout` with Markdown, api-version `2024-11-30`: two runs twenty seconds apart gave the same four hashes. Scripts and results are in `/home/factory/Projects/M40/scratch-extract/`, outside the repository. Days three (2026-12-24) and four (2026-12-25) gave the same hashes on both services. Later days are still to run. Not checked: that the resource used is the one the engine uses. An extraction is `reproducible: true` by rule (P27). The rule rests on a check over days that the converter slice has not yet made. | That check; if the service varies under one version, W4 follows. | 02 § 8.3, 04 § 13.3, 08 § 15.3 |
| N13 | Characters taken from a PDF's text layer (P22 and P23): the matching by position is not measured, how often the texts differ is not measured, and the one measured file is not on the planning machine. The ruling says what follows if it fails. **Measured 2026-12-25** on eight fictional PDFs (`../textlayer-measurement.md`): every one of 947 words matched one paragraph and one line by position; the service's text differed in five files, three times in a way that changes the meaning. Not measured: real PDFs. | A measurement on PDFs with a text layer. | 02 § 8.3, 08 § 15.3 |
| N14 | The four extra file kinds and `source.extract.ocr` (P18): whether anyone uses them, and whether the Markdown service takes TIFF, were not checked. | A count of use, and one TIFF sent to the service. **Checked 2026-12-24:** one fictional TIFF was taken by Document Intelligence (`prebuilt-read`, 2024-11-30) and by Content Understanding (`prebuilt-layout`, 2025-11-01), and Microsoft's pages list TIFF for both. Not checked: whether anyone uses the four extra kinds, which needs the production store. | 01 § 20.3, 02 § 8.3 |
| N15 | The health text detector did not pass its bar, and is built on the owner's ruling. Not checked: its price and limits on a paid tier, and Canada Central (`producers.md`, "Still to do"). | The three checks on the paid service. **Read 2026-12-24** in Microsoft's pages: 125,000 characters a document, 25 documents and 1 MB a request; 1,000 requests a second and a minute on the paid tier; priced by text record of 1,000 characters, in a row of its own; the price itself could not be read. No page states Canada Central for the health feature. Measured: the resource the planning trials used is in Canada East. | 04 § 13.3 |
| N16 | Sending a detector `\n` and converting the offsets back (P20) was not tried on the service. | One call with `\r\n` text, and its offsets compared. **Tried 2026-12-24:** one fictional text sent with `\n` and with `\r\n` gave the same five entities; each `\r\n` offset is the `\n` offset plus the line breaks before it. So P20's conversion holds. | 04 § 13.3 |
| N17 | **The three things left untried were measured 2026-12-24** by the other agent (`design-rulings.md`, "The 32 lookup measured on the server"): five ids, the `language` filter in the body, and the time of the pair. **Checked 2026-12-21, route found** (`design-rulings.md`, R39): a search by term is two requests, the term in the first one's body. **Changed 2026-12-22 (`design-rulings.md`, R104):** the second request is `POST /browser/{branch}/concepts/bulk-load`, with the ids in the body; the route was read in the server's route list and not called. Still not tried: the second request with five ids, the language filter on the body route, the time two requests take, and whether the two-request route gives the same matches as round 9's measured run. **Called 2026-12-23:** `bulk-load` on branch `MAIN` answered 200 (`design-rulings.md`, the note on R124 to R126). | A trial on fictional terms, in slice 2's plan. | 04 §§ 5.3, 6, 13.3 |
| N18 | The line endings of extracted documents were not measured (`quick-rulings.md`, #1465). | A read of what the converter and OCR return. **Measured 2026-12-24** on the saved results of two fictional files: Document Intelligence (`prebuilt-read` and `prebuilt-layout`) and Content Understanding return `\n` only, never `\r`. | 02 § 8.3, 03 § 15.3 |
| N19 | Hashing each attachment rests on PDFs made at send time and never stored. Whether two renders of one PDF give the same bytes was not measured, so a holder can check the file that was sent and nobody can yet re-make it; the unencrypted PDF has no hash for this reason. | Two renders of one PDF, compared byte for byte. | 07 § 13.3, 08 § 15.3 |
| N20 | Stopping the save to Sent Items was ruled without checking whether anyone relies on it to trace a sent message. Copies are still made there until slice 5 is built. **Read 2026-12-22 in `docs/CONFIGURATION.md`:** the intake mailbox keeps every folder for 30 days by its retention policy, the inbox, the accepted and refused messages and Sent Items among them. **Ruled (`design-rulings.md`, R101):** the owner shortens the policy to seven days; no engine work; it covers refused messages too, and it is about the product as it runs today, not only 32. **Done 2026-12-23 (R121, R122):** a one-day tag, so one to eight days, with deletion final; read back by the owner, not the agent. Every folder, Sent Items among them, held no visible item at 18:46 UTC. With one day of retention Sent Items can no longer be used to trace a sent message. | Nothing. The owner says Sent Items was not used for tracing, and nothing replaces it (`design-rulings.md`, R128). | 07 § 13.3, 08 § 15.3 |
| N21 | The 1 MiB ceiling on a row bears on findings lists, retrieved replies and extracted text, and is unmeasured for them (`reconciliation.md`, point 34). | The sizes of real replies and extractions against the ceiling. | 02 § 8.4, 08 § 15.3 |
| N21a | **R160's four points checked 2026-12-24** (`design-rulings.md`, "R160's four unchecked points"): no delete today; no Azure OpenAI call by `prebuilt-layout`; input, intermediates and result kept up to 24 hours; the `loggingOptOut` default disputed and moot. Every outside service that is sent patient text must be known to keep it no longer than it needs to answer (`design-rulings.md`, R105; the review's 5-F6). Not checked: what each Azure service keeps by default: the detector, the converter, the OCR service and speech-to-text. No member is added to a detector's entry until the facts are in, and a service that keeps more comes back to the owner. | The agent reads each service's own documentation and the design states what each keeps. Owed before the plans of slices 1 and 2. **Checked 2026-12-23:** Speech keeps nothing; Document Intelligence and Content Understanding keep up to 24 hours, with a delete operation; the Language service keeps the result 24 hours and logs input 48 hours unless `loggingOptOut` is set (`design-rulings.md`, "The four checks"). **Ruled** (`design-rulings.md`, R160). | 04 §§ 3.3, 4.2, 5.4, 13.1 (18) and 13.3; 08 §§ 8, 15.1 (28) and 15.3 |

### 3.3 In the fixtures or the code

| Id | What rests on it | What would settle it | Where |
|---|---|---|---|
| N22 | **Done 2026-12-21:** as first designed `reduce` failed round 10's test; the owner ruled it in limited to a number (`design-rulings.md`, R40). Still not done: the limit was judged by reading 31's checker, nothing was run, and no fixture uses `reduce`. | A conformance vector for each refusal, in slice 3's plan. | 03 §§ 4.4, 15.3 |
| N23 | **Read 2026-12-24 by the other agent** (`design-rulings.md`, "Two reads of production"): the 11 package versions at 31. Three packages are in use; two are the fixtures `general` and `test/general` by source hash, and the third is an account's copy that differs in four files. The live packages were never read. Every count behind the rulings is of the fixtures (`audit.md`, "How it was done"; `names.md`, `gates.md` and `macros-round.md`, "Read and counted"). | A read of the packages in production. | 03 § 15.3, 05 § 11.3, 06 § 21.3, 09 § 14.3 (6) |
| N24 | **Answered in count 2026-12-24** (`design-rulings.md`, "Two reads of production"): 182 package versions, 11 at 31; 4 accounts and 3 pins; three packages in use, none with a gate check. "No-one is depending on these specific packages" is the ground for A7 to A10. The packages in production and who owns them were not checked; P25's cost, publishing every package in use again at a model swap, was accepted and not sized. | A list of the packages in production, with their owners and pins. | 04 § 13.3, 09 § 14.3 (2) |
| N25 | **Read 2026-12-24** (the same section): 25 reads of a loop's `.content` across the 11 versions at 31, one in each package in use, all in packages of the fixtures' names. R1: a loop's `.content` writes no heading, and step 29a's node keeps each heading. The node sits after the loop and reads `.items` (R99); that was not tried on a package. The ruling rests on a count of the fixtures. Not checked: whether documents outside the fixtures rely on a loop's automatic heading. | N23, with a search for a deliverable that reads a loop's `.content`. | 05 § 11.3, 09 § 14.3 (10) |
| N26 | R8: the fields are `media_type`, `start_ms` and `end_ms`. Whether anything reads the camelCase names today was not checked. | A search of the code, the fixtures and the packages for the three old names. **Searched 2026-12-24:** no `mediaType`, `startMs` or `endMs` as a data field in `src`, `external` or the fixtures; four hits in `tests` are a parameter's name. The production packages were not read. | 02 § 8.3 |
| N27 | R24: an object-format deliverable can be empty, and its `onEmpty` then acts. Not checked: whether any package has one that the ruling would now hold or fail. | A search of the fixtures and the packages for a deliverable on an object format, with its `onEmpty`. **Searched 2026-12-24:** the fixtures hold 63 deliverables, every one on a text format and none on an object format, so R24 reaches no fixture. | 07 § 13.3, 09 § 14.3 (11); body 07 § 2.5 |
| N28 | **Read 2026-12-24** (the same section): no read of a choice's title in any of the 11 versions at 31. H32's rewrite of a read at `input.<id>.value.title` (step 26) rests on "No fixture has the old read; the live packages were not read". | N23. | 02 § 8.3, 09 § 14.3 (8) |
| N29 | P46 was not checked against the fixtures: whether any passes a snippet folder into a function. `formats.md` found that no fixture defines a function. | A search of the fixtures. **Searched 2026-12-24:** no fixture defines a function (each `functions/index.json` has no items) and none has a `call`, so none passes a snippet folder into one. | 05 § 11.3, 09 § 14.3 (9) |
| N30 | Step 35 and its cost. `formats.md`, lines 14 to 16: "Inline formats are used only on inputs. In the 25 migrated fixtures 33 formats are written inline, all on inputs … All 169 nodes name their format." Part 01 § 8.1 shows a `for` node with a named list format, and a throwaway script run while part 09 was written found that 41 of the 223 node and check headers under `migrated/` hold an inline `format`, each a `for` node's list. | The count with hand edits applied, and a count of distinct shapes; neither was done. **Counted 2026-12-24 with hand edits applied:** 215 node and check headers; 40 hold an inline `format`, each a `for` node's list, in two shapes: a list of `markdown_block` (38) and a list of `plaintext` (2). | 09 § 14.2 (1), 09 § 14.3 (1) |
| N31 | **The `follow_up` case is ruled 2026-12-24:** `gates.md`, ruling 5, covers it, and the count's label "gated for each item" was wrong (`design-rulings.md`, R202). The gates round's counts were made by text search, on the raw migration output. | The counts again on the packages with hand edits applied. **Counted again 2026-12-24 with hand edits applied,** by the same scripts: 107 top-level nodes; 26 with every reader gated (was 27); 3 with an `if` of their own; 6 `if` flow nodes (was 5); 38 macros (was 42); 9 body `if`s outside renderers (was 13). **One top-level node is now read only by a per-item-gated node inside a loop, where the raw count was 0:** `follow_up` in `example-problem-list`. | 05 § 11.3; body 05 § 9 |
| N32 | The details part 05 cites from #1547's body are in the issue only; `gates.md` ruling 10 and `SESSION-LOG.md` point to it as decided on 2026-11-30, and the notes files do not repeat them. | A copy of those details into the notes, or a ruling that the issue's body stands. **Done 2026-12-24:** the issue's body, as last edited on 2026-12-21, is copied into `gates.md` as an appendix. | 05 § 11.3; body 05 §§ 7.1, 7.3, 7.8 and 7.11 |
| N33 | The fixtures have no ordered node, so no existing package exercises `prompt.markers.ordered: true` (`audit.md`, facts of 2026-12-21). | A fixture that has one. | 06 § 21.3 |
| N34 | The template dialect's white-space rules on `\r\n` text, the `~` marker among them, are not recorded as tested. | A test of each rule on `\r\n` text. | 06 § 21.3; body 06 § 16.4 |
| N35 | The `null` rules: how many conditions compare an optional value was not counted (`quick-rulings.md`, #1453). | A count over the fixtures. **Counted 2026-12-24,** by a text match on the input's id: 134 written conditions in the fixtures, of which 30 read one of the 26 optional inputs, in 10 packages. | 03 § 15.3 |
| N36 | The other roots inside a list operation were read in the evaluator library's documentation for 5.8.12, and not run. | A test in the engine's evaluator. | 03 § 15.3 |
| N37 | The cost for each element of a list operation, under the evaluator's lock, is unmeasured (`reconciliation.md`, point 11). | A timing on a long list. | 03 § 15.3 |
| N38 | The choice of libse rests on the engine's fixtures and three more files. | More real transcript files. | 02 § 8.3 |
| N39 | The fixtures' tags were not checked against the latest public packages (`audit.md`). | A comparison of each tag with the public repository. **Compared 2026-12-24:** the fixtures are vendored at each package's last 30 version (v2026.11.x). The public repository has a later tag, v2026.12.1, for ten of the thirteen, which is their 31 form; three compared (`general`, `example-prior-letters`, `example-problem-list`) equal the fixture with its hand edits, apart from the manifest's version and `dag.mmd`. The three with no later tag are the three that do not publish at 31. | 09 § 14.3 (5) |
| N40 | The whole set of the rewriter's steps has not been walked through on one package (`SESSION-LOG.md`, the agent's concerns; not a ruling). | One fixture taken through every step by hand. | 09 § 14.3 (7) |
| N41 | **Ruled 2026-12-24** (`design-rulings.md`, R201). Releasable blocks in a migrated package have no stated check: the proof is "the package publishes at 32, and an agent reads one run on dev", and it compares no 32 package with its 31 version (`audit.md`, round A, item 3). | A named check for each change of behaviour with no step. | 07 § 13.3 |
| N42 | The `null` list from a skipped production loop follows from two rulings read together (`gates.md`, ruling 3; `quick-rulings.md`, #1461). No note states the combined effect on a gated deliverable, and how many fixture packages it reaches was not counted. | The count, and a ruling that states the effect. **Counted 2026-12-24:** none of the 40 fixture loops has an `if`, so the case reaches no fixture. The combined effect is stated in part 07 § 1.3. | 07 § 13.3; body 07 § 1.3 |
| N43 | Keeping a closed account's email in its log entries was ruled without reading what `AccountClosure` does to records today. The reading is left to slice 5's plan, checked against ruling 19. | A read of `AccountClosure`. **Read 2026-12-24** (`Auth/AccountClosure.cs`): closing an account deletes every record row and record blob of its jobs. So today nothing of a closed account's records stays, which is ruling 19's first case; at 32 the log has to be deleted by the same closure. | 07 § 13.1 (23), 07 § 13.3, 08 § 15.1 (20), 08 § 15.4 |
| N44 | The reply's hash line: readers outside the repository were not checked (`patient-data.md`, "Left to slice 5's plan"). | A search for what reads the line. **Searched 2026-12-24:** the subscription's six Application Insights components hold no saved query, its one query pack holds three queries and none names a hash, and it has no workbook and no scheduled query rule. Not checked: a query kept on a person's own machine. | 08 § 15.3, 08 § 15.4 |
| N45 | Unnamed attachments are refused (P14); how often they are sent was not counted. | A count over the mailbox's past messages. | 02 § 8.3 |
| N45a | The deployed names of all five agents (the review's 1-F8). All five are renamed to snake_case, and the check on whether a catalogue name must equal the name the agent is published under in the model service is made for `test_json` alone (R82). Today's code asks the model service for the deployed agent by the catalogue's name. Not checked: whether the engine has a mapping between the two names, and what characters the model service allows in a name. | One read of how the 31 reader maps a catalogue name to the deployed name; then the same condition on all the renames, or a stated mapping. **Checked 2026-12-23:** no map exists; the five deployed names use hyphens; R134's member answers it for all five. | 04 §§ 3.3 and 13.3; 09 step 39 |
| N45b | Whether the old pins are saved at the switch (the review's 3-F13). The switch moves every account pinned to a public package to its 32 version, and "going back is setting a pin"; no step saves the version each pin had. Not checked: whether any account is pinned to a public package today, and how an account's pin is set outside 31's `Operator/RestorePin`. | That check; then one line saying that the switch records each pin it moves, and who sets a pin back and how. **Checked 2026-12-23:** 31 saved the pins and 32 does not; an account may also follow a public package by `latest` or by having no pin (`design-rulings.md`, "The four checks"). **Ruled** (`design-rulings.md`, R161). | 09 §§ 10.2 and 11.2 |
| N45c | What intake does with a file whose job is refused at its start (the review's 5-F18). File bytes are stored with a job's retained text and dropped seven days after completion; a refused job has no completion. Not checked: the upload code and 31 part 09. | A read of what 31's intake does with such an upload; then a sentence in the design. **Checked 2026-12-23:** 31 writes inputs only after every start check, and has no file bytes; 32 has no stated rule (`design-rulings.md`, "The four checks"). **Ruled** (`design-rulings.md`, R162). | 02 §§ 2.3 and 2.6; 08 § 7.5 |

### 3.4 Other

| Id | What rests on it | What would settle it | Where |
|---|---|---|---|
| N46 | The cost of waiting for a gate (`gates.md`, ruling 12) is reasoned, to be measured in slice 4. | Slice 4's measurement. | 03 § 15.4, 05 § 11.3, 05 § 11.4 |
| N47 | The patient-data mark, and "a number or date cannot be derived as safe", rest on law that the agent recalled and did not re-read (`patient-data.md`, "Read and counted"). | A reading of the law. **Read 2026-12-24,** through a subagent, in the law's own text: 45 CFR 164.514(b)(2)(i)(C) is as recalled, with three details (only dates "directly related to an individual"; the year too where it shows an age over 89; such ages may be kept as "90 or older"), and Safe Harbor also needs no "actual knowledge" under (b)(2)(ii). PHIPA s. 4(2) is as recalled, and neither the Act nor O. Reg. 329/04 has a list of identifiers or a safe-harbour rule. The agent's reading, not legal advice. | 02 § 8.3, 08 § 15.3 |
| N48 | An author's own `sentence` cannot be checked at publish against what the engine checks; the publish report, which lists each one, is the only guard (`macros-round.md`, M10 and M12). | Nothing at publish; only a person reading the report. | 01 § 20.3, 06 § 21.3 |
| N49 | "Download record" rests on the agent's reading of an answer numbered for another question; the owner confirmed the reading (`package-questions.md`, P45). | Nothing more; it is listed because the parts list it. | 07 § 13.3 |
| N50 | The macros round's counts. `macros-round.md`, lines 53 and 54 (M4) and line 92 (M16), say 25 of 42 fixture macro files repeat the wording; `audit.md`, lines 221 to 223, corrects this to 22 of 39 with the hand edits applied. Part 06 uses the audit's numbers. | Nothing more; the notes still carry the old numbers. | 06 § 21.2 (1); body 06 § 19 |

## 4. Owed to the owner by an earlier ruling

A ruling says the owner is asked, or decides, at a later point. Nothing here is a new question.

| Id | What is owed | When | Where |
|---|---|---|---|
| W1 | **Closed 2026-12-22: the round was held, then R116 took `pair` and `join` out of 32; #1485 moves to Milestone 44.** Pairing stays refused, as at 31: a `pair` of two loops' `.items` has no format a package can write and no place that can hold it. R90 to R97 are kept as the starting design. This reverses the placing of #1485 in slice 3 (`quick-rulings.md`). The move is made on GitHub when the owner gives the word to post; **read on GitHub 2026-12-25: #1485 is in Milestone 44, so the move is made**. What the round ruled (R90 to R95; R86 changed R84's timing to now), kept for Milestone 44 and not in force at 32: two operations: `pair`, by position, for two lists from one source with every item kept, and `join`, for two snippet folders by a named field. The author names the two members of each element; the result is a list of objects matched against the format the node names. Exactly two lists. A `join`'s field is named once and must be a closed type in both folders' formats. Publish refuses what it cannot prove, and the sentences go to the sentence review. Both are versioned and listed in `requires.operations`. Not checked: whether the rule library accepts a list of name-and-list pairs as an operand; nothing was run. Was: the pairing operation (#1485), its name, its typing, and whether pairing by position and joining by key are one operation or two. | Done. | 03 § 15.1 (1), 03 § 15.4; body 03 § 9.4 |
| W2 | **Closed 2026-12-22 (R80):** the agent chooses the `max` that `example-nested-note` needs and reports it. It starts from 8 on the `sections` loop and 6 on `paragraphs`, takes the largest values that publish, and writes them in the notice. Nothing returns to the owner (`design-rulings.md`, R80). **Since 2026-12-23 the values are 16 and 16, not the largest that publish** (R136). Was: the one `max` that `example-nested-note` needs, which was ruled as not guessed (`migration-round.md`, A21; 31 part 10 § 1.4, A10-081). | Done. | body 09 §§ 3 and 4.11 |
| W3 | **Drafted 2026-12-22 (`design-rulings.md`, R87, which changed R85's timing only):** the agent drafted the 63 clinician sentences in `clinician-sentences.md`, in the folder above, each with its 31 wording beside it. They are drafts; none is ruled. The owner rules them in one sitting, when the owner chooses. A sentence that a later slice changes is redrafted then. The review of the author sentences stays in slice 6 (K46). The 63 are the clinician sentences of the sentence review, which the owner decides and the migrating agent does not (`migration-round.md`, A10; `names.md`, ruling 19). **Still owed:** the owner's ruling of the drafts. | When the owner chooses; one sitting. | body 09 §§ 1.1 and 9.3 |
| W4 | Whether an extraction stays `reproducible: true` by rule, if the converter slice's check over days shows that the document service varies under one version: "the owner is asked again" (`package-questions.md`, P27). | After N12, and only if it fails. | body 02 § 2.6, 04 § 8.1, 08 § 4 |
| W5 | **Ruled in part (`design-rulings.md`, R88): Milestone 43 owns the choice of the open-weight models.** 32 goes to production on the closed-weight stand-in and the models "are chosen later" (`package-questions.md`, P29). **Still owed:** the test a model must pass is not ruled. The agent's draft (open-weight, runnable where patient data may go, acceptable notes on the fictional fixtures against the stand-in's) has no measure for "acceptable". | In Milestone 43. | 09 § 14.4; body 09 §§ 10.1 and 11.2 |
| W6 | **Not an open question (2026-12-22):** it is a step of the switch, by the owner's standing rule that nothing merges without the owner's word. Kept here only so the number stays. The owner's approval of each content release, which is a separate pull request, at the switch (31 part 10 § 1.6, kept where no ruling changes it). | At the switch. | body 09 § 11.2 |
| W7 | **Closed 2026-12-21:** the SNOMED service has a route that takes the term in the request's body, so nothing returns to the owner (`design-rulings.md`, R39). | Done. | 04 § 5.3 |

## 5. Disagreements with the reference part, and between parts

Parts 02, 03, 05, 06 and 09 each state that they found no disagreement between the notes and
`01-files-and-members.md` on their topic. Parts 04 and 08 make no such statement and report
none. Part 07 reports one, Y2. Part 09 § 14.2 (1) sets a note against part 01 § 8.1 and the
fixtures; a count settles it, and it is N30. The other entries were found by this part while
merging, and by six checks made on purpose (§ 5.2).

### 5.1 The entries

**Y1. Where the mark `"x-patientData": false` may be written: parts 01 and 02 against part 08.
Ruled as R38 while this part was written; part 08 is corrected.**

- Part 01 § 14.1: "**`x-patientData` is written on a leaf in a format file, or in the narrowing
  where a named format is used,** and nowhere else." Part 02 § 1.7 says the same, and shows the
  narrowing form on an input: `"format": { "$ref": "number", "x-patientData": false }`.
- Part 08 § 7.2, as it stood when this part's reading began: "**The mark is written on the leaf
  in the package's own format file,** `{ "type": "number", "x-patientData": false }` (part 01
  § 14.1; `design-rulings.md`, R31)", with no narrowing form.
- `design-rulings.md`, R38, added during the writing: "**The patient-data mark may be written in
  both places the patient data round allowed** … R31 answered only the case that ruling left
  open, a leaf inside an object format". Part 08 § 7.2 now reads "**The mark is written in one
  of two places**", and the three parts agree.
- **What is left:** R38 records that "the owner answered by quoting the question with its
  recommendation, which the agent read as 'yes'". No part's last section lists that reading.

**Y2. `onInvalid` on a deliverable: the notes against part 01.**

- `names.md`, lines 107 and 108: "**`onInvalid` and `onEmpty` each hold a struct, `{ "action":
  …, "sentence": … }`,** on nodes and on deliverables."
- Part 01 § 11.1 gives a deliverable `onEmpty` only, as the 31 schema does and as the same
  ruling's action list ("a deliverable's are `release`, `hold` and `fail`") implies.
- Part 07 keeps to part 01: a deliverable has no `onInvalid`.
- **Where:** 07 § 13.2 (1).

**Y3. The plan that owns three items of `names.md`: parts 01, 03, 05 and 08 against part 09.** **Answered 2026-12-25:** K42 and K43 are ruled (R194, R195), and R312 puts the spellings and the refusals of old names in the renames plan, with the record's values in slice 5.

- Part 01 § 20.1 (14) and § 20.1 (15), part 03 § 15.4, part 05 § 11.4 and part 08 § 15.4 leave
  to "slice 6's plan", with no caution: what a `while` does at its `max`, the hyphenated values
  outside authored files, and the refusal sentence for each old name.
- Part 09 § 14.4 writes "slice 6's plan, as written before A16" for two of them, and adds: "The
  three items that `names.md` leaves "to slice 6's plan" were written when the renames were in
  slice 6. No ruling says whether they move to the renames plan with A16."
- The renames plan is the second plan and slice 6 is the last, so the two readings put the same
  work at opposite ends of the build. The items are K42, K43 and K44.

**Y4. What History shows in Milestone 40: the sections that state R25 agree; other sections of
parts 02, 05, 06, 08 and 09 still say "History shows" with no milestone.**

- In agreement, each citing R25: part 07 § 10 ("the Release button, Copy, the log and the
  hashes"), part 08 § 11 (the same four, and a table of what "waits for Milestone 41"), and
  part 05 § 7.6 and § 7.9 ("History shows it from Milestone 41; in Milestone 40 it is in the
  downloaded record").
- Part 08 § 11 lists as waiting for Milestone 41: "item names by `title` or by position", "a
  generated classifier like any node", "each row's format, without the package" and "a claimed
  leaf as claimed".
- Part 05 § 3: "**Where the names are shown:** the rail, progress, History and the record."
  Part 09 § 4.3: "The rail, progress, History and the record show "Section 2" where they showed
  a name drawn from the data".
- Part 05 § 7.10: "it appears in `resolve.json`, the record, the diagram and History". Part 06
  § 13.1: "**It appears in `resolve.json`, the record, the diagram and History like any
  node**".
- Part 02 § 1.7: "History shows a claimed leaf as claimed", and in its example "After seven
  days History still shows `6` for this input". Part 08 § 5.1: "so that History shows it
  without the package"; part 08 § 7.6, of `standard_year`: "History shows it as claimed".
- None of these sentences names a milestone. Read with part 08 § 11 they describe Milestone 41;
  read alone they describe 32.
- **Brought into line on 2026-12-21, after this part was written:** the sentences in parts 02
  § 1.7, 05 §§ 7.10 and 7.12, 06 § 13.1 and 08 §§ 5.1 and 7.6 now say "from Milestone 41" and
  cite R25. **Left as written, and not checked:** the two on item names (part 05 § 3, part 09
  § 4.3). 31's History already shows an item's name from the record, so a 32 name may need no
  new screen; whether that holds for a 32 job was not checked in the code, and part 08 § 11
  lists item names as waiting.

**Y5. What the migration writes in `extract` on a text input: part 09 step 33a against what
part 02 states.**

- Part 09 § 4.4, step 33a: "A text-format input, other than one with `channel: transcript`,
  which step 34 changes, gets `"extract": { "format": <its own format>, "ocr": true }` in
  `source`; on a list input `format` names the element's format", citing
  `input-kinds.md`, § Extraction, and P15 and P16. Step 33c writes the same `extract` on "a
  text input with `channel: image`", citing R5.
- Part 02 § 2.5 states only R5's two cases: "An input it makes a `transcript` input gets
  `"extract": { "format": "transcript", "ocr": false }`. A text input that had `channel: image`
  gets the input's own format with `"ocr": true`", and adds "The steps are part 09's."
- Part 02 does not contradict step 33a: § 2.6 says "A text input takes a document only when it
  has an `extract`. 31's implicit extraction becomes this member". It also does not state it,
  and R5 names `ocr: true` only for the input that had `channel: image`. Under step 33a every
  migrated text input gets that value, so step 33c changes only the channel.

### 5.2 Checked, with no disagreement found

- **The form of `expect.reproducible`.** Parts 01 § 6.4, 03 § 11.2, 04 § 8.1, 06 § 13.4, 07 § 1.2
  and 09 (step 40) state R2 in the same words: every leaf on an object format, a nested leaf by
  its path, a list as one leaf. Every example with an object format writes the per-leaf object,
  the three `classifier` structs included (01 § 12.1, 06 § 13.6, 09 § 6.4). Every bare `true`
  or `false` in an example sits on a text, number or list format. The first version's X2 is
  closed.
- **A `judgement` with `"x-evidence": "none"`.** Part 09 § 6.4 writes
  `{ "answer": false, "reason": false, "evidence": false }` on such a classifier, so the
  `evidence` leaf is named there too. No part says so in words: part 06 § 13.4 gives the reason
  "A list is one leaf, so `evidence` is named once", and under `"none"` the member is restricted
  to `null` (part 02 § 1.6). No part's last section lists the point.
- **`ocr` on an `image` input.** Parts 01 and 02 state the same rule since E13 was answered:
  `ocr` must be `true` on an `image` input that sets `extract`, and `false` is refused at
  publish (01 §§ 5 and 5.3; 02 §§ 2.6 and 8.1 (9); `open-decisions-proposals.md`, E13).
- **The copy, the log and the storage version.** Parts 07 and 08 state R23, R26, R36 and R27 in
  the same words; part 09 § 8 agrees on storage 13.
- **Item names of a loop over `.items`.** Parts 01, 03, 05, 07, 08 and 09 state R22 alike.

## 6. Ruled since the first version

Each line gives the first version's entry and the ruling in a few words (`design-rulings.md`,
2026-12-21). The first version's other entries, D38 to D130 and the L, M, O and X groups, are
carried into this version under new ids where they are still open.

| First version | Ruling | In a few words |
|---|---|---|
| D16 | R1 | A loop's `.content` writes no heading; a node writes it, and the migration adds that node, after the loop by R99. Remainders: N25, E86. |
| D1 | R2 | `expect.reproducible` on an object format always names every leaf; a nested leaf by its path; a list is one leaf. |
| D2 | R3 | On a file input `extract.format` names the text format of `.content`; P15 holds where the value is the extracted thing. |
| D8 | R4 | A `detect` node's text is an argument in `with`; a `detect` or `retrieve` node has no body. |
| D3 | R5 | The migration writes `{ "format": "transcript", "ocr": false }` on a transcript input, and `ocr: true` on a text input that had `channel: image`; `channel` is `null` on both. |
| D4 | R6 | An input may not be inline Markdown, as at 31. |
| D5 | R7 | `ambient_note` may sit on a list of a text format, as at 31. |
| D6 | R8 | The catalogue formats' fields are `media_type`, `start_ms` and `end_ms`. Remainder: N26. |
| D7 | R9 | Audio fills a `transcript` input; there is still no audio input type. |
| D9 | R10 | The detector's entry is `health_text` and its format `health_findings`. |
| D10 | R11 | A `detect` node's output is model-derived; a `retrieve` node's is not. |
| D11 | R12 | A classifier's format is still flat, plus the one `evidence` member. |
| D12 | R13 | `reduce` and `item.accumulator` are in 32 only if round 10's type-check test passes. The test failed; R40 rules `reduce` in, limited to a number. Remainder: N22. |
| D13 | R14 | `transcript_text` writes `\r\n` between turns. |
| D14 | R15 | A `some` gate is derived only when the per-item condition reads `item.value` and values outside the loop. |
| D15 | R16 | The agent making a hand edit may write `alwaysRun` with its reason; the rewriter never does. |
| D17 | R17 | A generated classifier is asked only when every `if` above its macro holds. Remainder: E45. |
| D18 | R18 | The guard for a nullable value in a macro's question sits in the macro's own `if`. |
| D19 | R19 | A placement inside a template `if` or `for` stays refused. |
| D29 | R20 | A retry after a failed quote is fixed engine text, and never carries the quote or the passage. |
| D30 | R21 | An argument that can hold patient text goes in the request's body; a service entry may only use such a route. The route was checked and R39 states it; remainder: N17's trials. R104 widens it: every argument goes in the body, and `sentIn` is gone. |
| D22 | R22 | A loop over another loop's `.items` names each item by that element's `title`. It also closes D87. |
| D20 | R23 | A copy is an event kind of its own, `copy` and `copy_partial`. |
| D21 | R24 | An object-format deliverable can be empty, by P32, and its `onEmpty` then acts. Remainder: N27. |
| D23 | R25 | The History work in Milestone 40 is the smallest: Release, Copy, the log and the hashes. It also closes X3; see Y4. |
| D24 | R26 | The log sits beside the sealed record, and its name is `events`. |
| D25 | R27 | 32's record storage version is 13. Remainder: the contract's changes, E76. |
| D26 | R28 | Naming a new format file and removing the marker wording are not hand edits; the rewriter does both by rule. |
| D27 | R29 | The `using` and `question` steps are built in the slice that changes each, and #1474 with the renames. |
| D28 | R30 | Retiring 31 starts once 32 is in production, the public packages are migrated and every other owner has been told, with a date. Remainder: E95. |
| D31 | R31 | The mark is written on the leaf in the package's own format file; it is in `formatHash` and not in `typeHash`. Read with R38. |
| D32 | R32 | The built-in `check_result` marks `passed` and `total`. |
| D33 | R33 | A classifier's rendered question is kept for life. |
| D34 | R34 | A list is kept for life only when its elements are a closed type. |
| D35 | R35 | A release does not change how long the text is kept. |
| D36 | R36 | A log entry for an account with no email holds the account's id and `null`. |
| D37 | R37 | Only the job's owning account may copy a note. |
| none | R38 | Added after the 37: the mark may also be written in the narrowing where a named format is used. It closes Y1. |

## 7. Counts, and the entries most likely to block a build plan

| Group | Section | Entries |
|---|---|---|
| Decisions for the owner | § 1 | 95 |
| of them: contradictions between two texts | § 1.1 | 1 |
| of them: patient data that leaves or is kept | § 1.2 | 0 |
| of them: by topic | §§ 1.3 to 1.10 | 94 |
| Left to a slice's plan | § 2 | 58 |
| To measure or to check | § 3 | 50 |
| Owed to the owner by an earlier ruling | § 4 | 7 |
| Disagreements with the reference part, and between parts | § 5 | 5 |
| All | | 215 |

The ten entries below are this part's judgement, not a ruling. They are ordered by the plan they
would stop, in the order of plans of part 09 § 9.1: the renames, the line-ending switch, the
converter, then slices 2 to 6.

| Rank | Entry | Why it is likely to block |
|---|---|---|
| 1 | K48, the pure renames | The renames plan is the next plan after the scaffold, and its identity check covers pure renames only; no ruling says which steps those are. |
| 2 | E86, the heading node of step 29a | R1 makes the rewriter add a node when `itemLabel` goes, which is renames work. R99 rules the node's kind and place, and it is not tried on a package; the node's id and the plan that builds it are not said. |
| 3 | E2, the manifest's locale member | Slice 1 adds the locale to every manifest and the rewriter writes it; the member has no name. |
| 4 | E5, the dialect's id at 32 | Every format file states it, slices 1 and 2 add keywords to the dialect, and the rewriter either rewrites each `$schema` or does not. |
| 5 | E29, the catalogue entries' members | Slice 2 writes `agents/v32/`, the detector and the service entries and the startup check over them; almost no member name is ruled, and every `using` resolves against them. |
| 6 | N17, the SNOMED search route | **Done 2026-12-21:** the route exists and the lookup is two requests (R39). The second is now a `POST` with the ids in the body, read in the route list and not called (R104). It no longer blocks slice 2's plan. |
| 7 | N22, the type-check test for `reduce` | **Done 2026-12-21:** `reduce` is in 32 limited to a number (R40). It no longer blocks slice 3's plan. |
| 8 | W1, the pairing operation | **Closed 2026-12-22:** the round was held, then R116 took `pair` and `join` out of 32; #1485 moves to Milestone 44. Slice 3's plan builds no pairing, so it does not block that plan. |
| 9 | E40, the generated classifier's settings | Slice 4 generates a real agent node from each macro's `classifier`, and three required members of that node have no source. |
| 10 | N1, the numbered marker on a model | The placements plan, first in slice 5, and five rulings of the macros round rest on a marker form that no model has been shown. |
