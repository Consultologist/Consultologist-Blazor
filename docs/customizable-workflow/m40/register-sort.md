# Milestone 40 planning: the register's plan items and checks, sorted

Part 10 of the design (`design-32/10-open-and-unmeasured.md`) lists 62 items left to a
slice's plan (§ 2, ids `K`) and 54 things to measure or check (§ 3, ids `N`). On 2026-12-23
the owner asked for them sorted, as the 95 decisions were. This file is the sort, made by
the agent on 2026-12-24 from one reading of the two sections. **It rules nothing.** No row
was checked against its part's body for this sort, and the grouping is the agent's
judgement.

## The 62 plan items

| Group | Count | Entries |
|---|---|---|
| Answered or drafted since | 4 | K2 (drafted in `clinician-sentences.md`), K12 (step 39; R29, R56, R82, R134), K15 (R102, R115), K54 (R65, R150; the rewrite of a `.title` read is step 26) |
| Can be put to the owner now | 28 | K1, K3 (how an agent declares its media types), K5, K6, K8 (which slice adds the rule rewrites), K11, K14, K21 to K28, K30, K31, K32, K33a, K34, K37, K42, K43, K48, K49, K50, K53, K55 |
| A plan's own detail, with no question for the owner | 18 | K4, K7, K9, K10, K13, K16, K17, K19, K20, K29, K33b, K33c, K36, K39, K41, K47, K51, K52 |
| Sentences, for the one sitting in slice 6 | 6 | K38, K40, K44, K45, K46, K56 |
| Waits on a measurement | 2 | K1a (the mail service's order of attachments; the agent can read its documentation now), K35 (the marker sentences, on a model) |
| A later milestone | 4 | K18, K33, K57, K58 |

- **Most of the 28 are names:** the record's rows and members (K5, K21 to K28), the
  generated classifier's id (K14), the spelling of the hyphenated values (K43). The names
  rounds left the record to slice 5's plan (`names.md`, H1); they can be ruled before it.
- **Each needs its source read before it is asked** (`README.md`, "Read the source before
  the question"): 31's record for the names, 31's rule for a `while` at its bound (K42),
  and so on. None is read for this sort.
- **Ruled since, 2026-12-24:** K5 and K21 to K28, the record's names (`design-rulings.md`,
  R173 to R181), the fifteen single decisions (R182 to R196), and K48, K49, K50 and K53
  (R197 to R200). None of the 28 remains.
- **K3's other two points** stay where they are: the Create page's widgets are Milestone
  41's, and the limits' numbers wait on what the document service accepts.

## The 54 things to measure or check

| Group | Count | Entries |
|---|---|---|
| Done, or nothing more to do | 10 | N17, N20, N21a, N22, N45a, N45b, N45c, N48, N49, N50 |
| The agent can check now, from the repository, a service's documentation or one fictional call | 16 | N14 (one TIFF), N15, N16, N18, N26, N27, N29, N30, N31, N32, N35, N39, N42, N43, N44, N47 |
| Needs the production store, which the agent does not read | 5 | N23, N24, N25, N28, N45 |
| Needs a trial on a model | 8 | N1, N2, N3, N4, N5, N6, N7, N9 |
| Needs building, or is the slice's own measurement | 12 | N10, N11, N12 (started), N13, N19, N21, N33, N34, N36, N37, N40, N46 |
| A question for the owner | 1 | N41 (a named check for each change of behaviour that has no migration step); N42 becomes one once its count is made |
| A later milestone, or nothing can settle it now | 2 | N8, N38 |

- **N17's row is out of date in one point:** the `bulk-load` route was called on 2026-12-23
  and answered 200 (`design-rulings.md`, the note on R124 to R126). Corrected in the row.
- **The five that need the production store** are the same read: a list of the packages in
  production, their owners and pins, and a search of them. It is the count asked of the
  other agent for R60, widened.
- **N37 is E26's measurement,** and N40 is what the fictional package at 32 would do.

## What this makes of "how many questions"

About 29 or 30 questions can be put to the owner now, from this sort: the 28 plan items,
N41, and N42 after its count. The agent's earlier guess was 15 to 30. Some of the 16 checks
may raise one more each when made, as the four review checks raised three.

## The 16 checks, made 2026-12-24

Each is a fact found by the agent; none is a ruling. Fictional inputs only: one text to the
detector and one image to each document service. The production store was not read.

| Entry | What was found |
|---|---|
| N14 | **Checked 2026-12-24:** one fictional TIFF was taken by Document Intelligence (`prebuilt-read`, 2024-11-30) and by Content Understanding (`prebuilt-layout`, 2025-11-01), and Microsoft's pages list TIFF for both. Not checked: whether anyone uses the four extra kinds, which needs the production store. |
| N15 | **Read 2026-12-24** in Microsoft's pages: 125,000 characters a document, 25 documents and 1 MB a request; 1,000 requests a second and a minute on the paid tier; priced by text record of 1,000 characters, in a row of its own; the price itself could not be read. No page states Canada Central for the health feature. Measured: the resource the planning trials used is in Canada East. |
| N16 | **Tried 2026-12-24:** one fictional text sent with `\n` and with `\r\n` gave the same five entities; each `\r\n` offset is the `\n` offset plus the line breaks before it. So P20's conversion holds. |
| N18 | **Measured 2026-12-24** on the saved results of two fictional files: Document Intelligence (`prebuilt-read` and `prebuilt-layout`) and Content Understanding return `\n` only, never `\r`. |
| N26 | **Searched 2026-12-24:** no `mediaType`, `startMs` or `endMs` as a data field in `src`, `external` or the fixtures; four hits in `tests` are a parameter's name. The production packages were not read. |
| N27 | **Searched 2026-12-24:** the fixtures hold 63 deliverables, every one on a text format and none on an object format, so R24 reaches no fixture. |
| N29 | **Searched 2026-12-24:** no fixture defines a function (each `functions/index.json` has no items) and none has a `call`, so none passes a snippet folder into one. |
| N30 | **Counted 2026-12-24 with hand edits applied:** 215 node and check headers; 40 hold an inline `format`, each a `for` node's list, in two shapes: a list of `markdown_block` (38) and a list of `plaintext` (2). |
| N31 | **Counted again 2026-12-24 with hand edits applied,** by the same scripts: 107 top-level nodes; 26 with every reader gated (was 27); 3 with an `if` of their own; 6 `if` flow nodes (was 5); 38 macros (was 42); 9 body `if`s outside renderers (was 13). **One top-level node is now read only by a per-item-gated node inside a loop, where the raw count was 0:** `follow_up` in `example-problem-list`. |
| N32 | **Done 2026-12-24:** the issue's body, as last edited on 2026-12-21, is copied into `gates.md` as an appendix. |
| N35 | **Counted 2026-12-24,** by a text match on the input's id: 134 written conditions in the fixtures, of which 30 read one of the 26 optional inputs, in 10 packages. |
| N39 | **Compared 2026-12-24:** the fixtures are vendored at each package's last 30 version (v2026.11.x). The public repository has a later tag, v2026.12.1, for ten of the thirteen, which is their 31 form; three compared (`general`, `example-prior-letters`, `example-problem-list`) equal the fixture with its hand edits, apart from the manifest's version and `dag.mmd`. The three with no later tag are the three that do not publish at 31. |
| N42 | **Counted 2026-12-24:** none of the 40 fixture loops has an `if`, so the case reaches no fixture. The combined effect is stated in part 07 § 1.3. |
| N43 | **Read 2026-12-24** (`Auth/AccountClosure.cs`): closing an account deletes every record row and record blob of its jobs. So today nothing of a closed account's records stays, which is ruling 19's first case; at 32 the log has to be deleted by the same closure. |
| N44 | **Searched 2026-12-24:** the subscription's six Application Insights components hold no saved query, its one query pack holds three queries and none names a hash, and it has no workbook and no scheduled query rule. Not checked: a query kept on a person's own machine. |
| N47 | **Read 2026-12-24,** through a subagent, in the law's own text: 45 CFR 164.514(b)(2)(i)(C) is as recalled, with three details (only dates "directly related to an individual"; the year too where it shows an age over 89; such ages may be kept as "90 or older"), and Safe Harbor also needs no "actual knowledge" under (b)(2)(ii). PHIPA s. 4(2) is as recalled, and neither the Act nor O. Reg. 329/04 has a list of identifiers or a safe-harbour rule. The agent's reading, not legal advice. |
| K1a | **Read 2026-12-24:** Microsoft Graph's pages say nothing about the order of a message's attachments, and the attachment has no position member. So by R96 the refusal never says the position. |

**What they raise:**

- **N31:** one fixture node, `follow_up` in `example-problem-list`, is read only by a node
  gated for each item inside a loop. The gates round counted none. Whether the rules already
  ruled for a per-item reader cover it was not re-read.
  **Re-read 2026-12-24 and ruled:** they do. The node is read by a decision, which is a use
  (`gates.md`, ruling 5), and the reader has no gate of its own; the label "gated for each
  item" was wrong. The case led to R202, which lets a folder loop's condition read `item.id`
  (`design-rulings.md`, R202). N41 is ruled as R201.
- **N43:** closing an account must also delete the 32 log, which is new storage that today's
  closure does not know. A line for slice 5's plan.
- **N15:** the detector the trials used is in Canada East, and no page states the health
  feature for Canada Central. Also read: Microsoft's pages disagree on whether
  `loggingOptOut` is on by default for the health feature (the REST reference says no, three
  other pages say yes), which is why R160 has the engine write it out.
- **N39:** the public packages at v2026.12.1 are what the 31-to-32 migration starts from, and
  for the three compared they are the fixtures with hand edits. The other seven were not
  compared.
- **The checks left for others:** N23, N24, N25, N28 and N45 need the production store; the
  second half of N14 and of N26 does too.

