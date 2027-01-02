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
  `package-questions.md` P1 to P46, `migration-round.md` A1 to A21 (12-21);
  `design-rulings.md` R1 to R40 (12-21); then, all on 12-22, `design-rulings.md` R41 to R64,
  the 45 proposals of `open-decisions-proposals.md` that the owner accepted as a batch (cited
  by entry number, as E57, with no R-number), and `design-rulings.md` R65 to R120; then R121 to R172 (12-22 and 12-23), and R173 to R227 (12-24) and R228 to R996 (12-25 to 12-28), R997 (12-31), R998 to R1003 (2027-01-01), and R1004 to R1066 (2027-01-02). Dated
  pointers beside older passages ("Amended", "Changed later") say where a later ruling changed
  them.
- **The rulings of `design-rulings.md` run from R1 to R1066,** and a later one overrides an
  earlier one there too. R77 is withdrawn (R103), so R68 stands whole. R80 changes
  `migration-round.md` A21. R86 and R87 change the timing of R84 and R85. R96 narrows R54, and
  R111 amends it. R98 withdraws the migration step R45 led to. R99 replaces R1's node for the
  migration. R100 corrects R20's "on the row". R104 changes R21, R39 and R74. R110 widens R50.
  R116 takes `pair` and `join` out of 32: R90 to R97 are kept as a starting design and are not
  in force, and #1485's placing in slice 3 (`quick-rulings.md`) is reversed. R212 withdraws
  R207. R213 changes R174, and R214 changes R211. R222 changes R218, R227 changes R225, R228
  changes R132, and R232 changes R155. R247 changes R246 on one point, and R185. R250 changes R141, and ends A9's way back once
  its step is taken. R251 changes rulings 2, 10 and 13 of 2026-12-16 on how a plan is approved. R252 narrows
  `producers.md`, round 2: `quote` stays text, with its own description in place of `plaintext`'s. R256 changes R70: four
  of its five groups of rules for functions are not in force in Milestone 40. R290 changes R283: `units` lists
  every placement, placed or not. R300 refines R294, and R301 changes R288: every hand selection is a partial copy. R340 narrows R197: the comparison with 31 is kept through area 02. R362 changes R314: storage 13 starts in area 05. R886 adds a sentence to R254's first marker sentence. R887 closes R505's time limit, and R888 adds the detector's cap beside R520. R889 changes R857 and R872; R894 withdraws R862's remedy; R897 widens R664; R899 changes R586 on one point; R901 narrows R598; R905 refines R685 and R852; R909 replaces R882 and the scenario half of R868; R910 widens R808; R915 changes R884. R917 narrows R908; R920 changes R864; R921 widens R863; R923 widens R844. R931 adds to R857, R872 and R889; R932 and R934 refine R720; R936 widens R859 and R891; R937 refines R918 and corrects R909 and R919; R939 refines R807; R941 changes R863; R943 ends R883's block; R945 changes R833; R947 changes R828; R948 changes R827 and R916; R949 replaces R922; R951 narrows R923; R953 completes R928; R958 corrects R930. R961 reverses R946 on the number and rewords R203; R963 widens R877. R976 closes R564; R977 closes R780 and R820; R978 refines R250 and R822. R761 and R767 amend R59: the bulk publish door publishes no public package, and takes one package for each call. R764 changes what "the same content" means in R59. R772 completes R761, R776 widens R762, and R777 narrows R766. R781 fixes how R772 compares source, and R783 completes R778. R798 widens R794, R800 completes R791, and R801 completes R790. R806 completes R801. R810 is an exception to A9's one door, and R811 corrects R161 for a stored `latest` pin. R826 and R831 reshape R810's route pair, and R827 sets the order of A19's steps. R835 completes R829, and R836 adds a direction to R826's move. From the second read of plans 20 to 47: R843 narrows R585, R845 corrects R601's wording, R846 completes R626, R853 changes R179, R857 replaces R753's comparison, R861 narrows R775, and R866 corrects R798. R872 completes R857, R874 narrows R847, R880 completes R107, and R882 changes R868. R410 narrows P26 until Milestone 41. R551 changes the order of R258: area 11 is built before area 10. R560 narrows R71 for a version that R249 refuses. R577 ends R249 for 32 (no plan builds the refusal), R583 moves `onEmpty` on a `computed` node from slice 3 (step 42) to area 11, R587 widens R583 to a `call` node, R584 makes area 11 two plans (thirty in all), R586 changes plan 19's propose assembly, R604 makes area 12 two plans (thirty-one in all), R606 settles two readings of R179, R615 widens R65 to a template's own condition, R627 makes area 13 three plans (thirty-three in all), R631 widens R102 to a loop over another loop's items, R639 amends R281's wording on when a generated classifier is needed, R647 completes R630 with an order, R650 makes area 14 three plans (thirty-five in all), R651 corrects R634 (`parts` and `ordered`), R662 is an exception to R25 (two one-line Web changes), R671 is another (an alias table in the Web's row reader), R692 amends R671 (four views may change), R684 amends R680, R686 adds to R681, R693 amends R678 (the verdict is stamped at the seal), R696 corrects part 08 § 10.3 for a `computed` and a check row, R702 amends R286 (the log's route), R703 corrects R284 (seven common members), R701 makes area 16 three plans (thirty-nine in all), R714 withdraws two drafted clinician sentences, R721 reads R43 as being about delivery, R724 completes R712, R727 adds to R716, R743 withdraws R727's way (a skipped check releases), R744 replaces R727 and R743's remedy, R745 amends R740, R753 replaces the guard R745 described, R757 makes R751's three sites two until area 20, R748 narrows R730, R749 amends R739, R751 is a fourth exception to R25, R730 narrows R237, R729 makes area 17 three plans (forty-one in all; first written as forty-two), R698 meets R32 and R689 together, R683 sets a condition on real patient data that patient data's ruling 14 did not foresee, R669 makes area 15 three plans (thirty-seven in all), R663 adds to R653, R665 completes R654, R666 completes R657, R641 and R645 apply the coarse rule to two more cases, R619 fixes R611's draft words, R626 fixes how R615 reads against the template dialect, R622 reads R606's "the author" to include the formatter, R623 changes what plan 15 left for an empty object on an agent node, R596 answers what R342 left (a file with `\n` is not unformatted), R597 tightens R40, R598 extends R198 to every string, R591 changes part 03 § 12's limit on `matches`, R578 narrows R138 for the lookup by ids, R576 sets aside the old `failIfEmpty` sentences of the concept nodes, and R571 fixes R568's "not negated". R534 adds `leaf` to R177's evidence entry. R540 amends R538 and R539 (the `judgement` agent gets a second version), R541 refines R531, R547 amends R486 (a quoting node's prompt also ends with its schema), and R542 corrects R532 (the nearest passage is never sent to a model). R518 widens R321 for `retrieve` and `detect`, and R523 widens R505. R491 corrects R236's wording on `concept_extraction`'s format. R499 amends R497: a list of a named format is named after what it holds. R493 corrects the descriptions in R479 and R492: step 36 is the one `markdown` format, steps 35 to 35b are "a format always named". R469 adjusts R452, R471 changes R455, R472 adds to R453, and R474 refines R371. R437 amends R425 (twelve pattern letters, not ten), and R439 refines R428. R415 changes R212 for a file, and R417 narrows R54. R386 adds to R267, R388 widens R299, and R400 widens R374. R348 changes R340 on how a hash is compared, and R351 and R352 widen R198. R311, R316, R334 and R335 widen R197's closed lists, and R317 and R318 change which steps its two stages hold.
- **What is open.** Of part 10's 95 decisions, all are settled (E76 on 2026-12-24, R203; E18 and E26 on 2026-12-25, R267 to R270 and R275), where it was 76 and 19 on 2026-12-22, each to a
  slice's plan. None of the 95 waits on the owner.
- **An independent review was made on 2026-12-22** (`../design-review.md`): 81 findings, 70
  distinct. 36 are corrected, where the sources decide. 28 are ruled by the owner (R98 to
  R120, with three left to slice 5's plan). 5 need a check, of which one is done (1-F6). 1 is a
  plan's matter.
- **Not in force:** `design-rulings.md` R77 (withdrawn by R103), R90 to R97 (kept as a
  starting design by R116) and R207 (withdrawn by R212); `names.md` H9, H13 and H25 to H28 (withdrawn);
  `migration-round.md` A3 to A6 (replaced by A7 to A9); several questions on one macro
  (withdrawn, `gates.md` ruling 16); the switch that combines classifiers (designed, not built
  in Milestone 40).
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
| `03-rule-language.md` | The rule language: operations, `null`, lists, why pairing stays refused, the formatter |
| `04-nodes-and-producers.md` | Node kinds, producers, `using` and the catalogues, classifiers, `expect`, the `on…` structs |
| `05-loops-functions-gates.md` | Loops, functions, item names, and the gate model |
| `06-templates-and-macros.md` | Prompts, parts, snippets, macros and their markers |
| `07-checks-deliverables-delivery.md` | Checks, deliverables, delivery, release, copy, the email door |
| `08-record-and-patient-data.md` | The record, what is kept, hashes, the log, reruns |
| `09-migration-and-switch.md` | The rewriter, its steps, the proof, the order of plans, turning 32 on |
| `10-open-and-unmeasured.md` | Everything left to a plan, owed to the owner, or not yet measured |
