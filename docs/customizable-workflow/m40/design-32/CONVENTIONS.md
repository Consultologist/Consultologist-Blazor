# The 32 design: how these documents are written

This folder holds the design of specVersion 32 as one set of documents, written from the
planning notes in the folder above (`docs/customizable-workflow/m40/`). The notes stay the
record of how each decision was made; these documents say what the decisions add up to.

## Rules for every part

- **State the current answer only.** Use 32's names and shapes throughout (`title`, never
  `label`). Where 32 differs from 31, say so once, in a "Changes from 31" table at the end of
  the part, with the 31 name or behaviour beside the 32 one.
- **Cite the ruling behind each statement,** in brackets at the end of the sentence or the
  table row, as the notes file and the ruling's id: (`names.md`, H16), (`package-questions.md`,
  P7), (`producers.md`, round 8), (`gates.md`, ruling 12). Where 32 keeps 31's rule with no
  ruling of its own, cite the part of the 31 design: (31 part 05 § 8.6).
- **A later ruling overrides an earlier one.** The order, oldest first: `input-kinds.md` and
  `layout-model.md` (2026-11-26 to 12-01); `producers.md` rounds 1 to 10 (to 12-13);
  `triage.md` and `quick-rulings.md` (12-13 to 12-17); `producers.md` round 11, `formats.md`,
  `placements.md`, `gates.md`, `patient-data.md` (12-17); `review-delivery.md`, then `names.md`
  rulings 1 to 29, then G1 to G28, then H1 to H35 (12-18); `macros-round.md` M1 to M20,
  `package-questions.md` P1 to P46, `migration-round.md` A1 to A21 (12-21). Dated pointers
  beside older passages ("Amended", "Changed later") say where a later ruling changed them.
- **Not in force:** `names.md` H9, H13 and H25 to H28 (withdrawn); `migration-round.md` A3 to A6
  (replaced by A7 to A9); several questions on one macro (withdrawn, `gates.md` ruling 16); the
  switch that combines classifiers (designed, not built in Milestone 40).
- **Never fill a gap.** Where the notes do not say, write "**Not ruled:** …" in the place the
  answer would go, and list it again in the part's last section, "Not ruled, and left to the
  plans". Where a ruling rests on something not measured or not checked, say so beside it.
- **Do not copy counts from the notes** unless `audit.md`'s corrected table gives them.
- **Conform to `01-files-and-members.md`** for every member name and shape. If the notes
  disagree with it, keep to it in the text and report the disagreement in the part's last
  section; do not write a second version of a shape.
- **Examples are fictional.** No patient data, no real names of people.

## Style

- Short, plain sentences. One idea in each. Words a non-native reader of English knows.
- A bold lead-in for each bullet; tables for members, options and comparisons.
- JSON examples in fenced blocks, complete enough to be valid as written.
- Lines wrapped at about 100 characters. No AI attribution anywhere.
- Each part starts with one paragraph saying what it covers and which parts it leans on.

## The parts

| File | Covers |
|---|---|
| `index.md` | What 32 is, its principles, the parts, the slices and the order of plans |
| `01-files-and-members.md` | The package's files, the case rule, `title`, and every member of every file kind |
| `02-formats-and-inputs.md` | Formats and their keywords; inputs, files, extraction and the converter |
| `03-rule-language.md` | The rule language: operations, `null`, lists, pairing, the formatter |
| `04-nodes-and-producers.md` | Node kinds, producers, `using` and the catalogues, classifiers, `expect`, the `on…` structs |
| `05-loops-functions-gates.md` | Loops, functions, item names, and the gate model |
| `06-templates-and-macros.md` | Prompts, parts, snippets, macros and their markers |
| `07-checks-deliverables-delivery.md` | Checks, deliverables, delivery, release, copy, the email door |
| `08-record-and-patient-data.md` | The record, what is kept, hashes, the log, reruns |
| `09-migration-and-switch.md` | The rewriter, its steps, the proof, the order of plans, turning 32 on |
| `10-open-and-unmeasured.md` | Everything left to a plan, owed to the owner, or not yet measured |
