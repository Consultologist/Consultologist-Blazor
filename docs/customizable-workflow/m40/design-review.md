# Milestone 40 planning: an independent read of the 32 design

On 2026-12-22 the owner asked for the whole design (`design-32/`) to be read by readers who
wrote none of it. Five reviewers read it, each from one seat, with no list of suspected
faults. Each had to quote both places for a contradiction and to open a source before saying
the design is wrong against it. Things the design lists as open were not findings.

**State (later on 2026-12-22): the 36 corrections are made.** Two correctors confirmed each
against its source before changing anything; none failed to hold. Seven were made only in
part, because the rest needs the owner or has no source: 1-F9 (the `health_findings` file is
still unwritten), 1-F12 (a list of files with `extract`), 3-F3 (a moved classifier's own
`if`), 3-F5 (the snapshot's caller at 32), 3-F11 (derived members before slice 2), 4-F12 and
5-F17 (who reads the log). Two corrections rest on the corrector's reading and are worth a
look: 3-F9 (the made format files get `""` as title) and 3-F4 (step 15 writes
`prompt.ordered`, step 45 moves it). **The 28 that need a ruling are not ruled.** The agent
confirmed eight findings itself: the five named below, and 3-F2, 5-F2 and 2-F1. The
extraction check was corrected for 1-F6 (`design-rulings.md`, the note on R89).

| Reviewer | Seat | Read in full | Findings | Report |
|---|---|---|---|---|
| 1 | builds inputs, files, the converter, producers | parts 02, 04, part 01 in part | 17 | [`design-review/1-inputs-producers.md`](design-review/1-inputs-producers.md) |
| 2 | builds rules, loops, gates, templates, macros | parts 03, 05, 06 | 17 | [`design-review/2-rules-loops-templates.md`](design-review/2-rules-loops-templates.md) |
| 3 | builds delivery, the record, the migration | parts 07, 08, 09 | 16 | [`design-review/3-delivery-record-migration.md`](design-review/3-delivery-record-migration.md) |
| 4 | checks the design is one design | part 01, every example and table of parts 02 to 09, part 10 | 13 | [`design-review/4-names-and-shapes.md`](design-review/4-names-and-shapes.md) |
| 5 | patient data and what a clinician sees | parts 07, 08, parts 02 and 04 in part, the drafted sentences | 18 | [`design-review/5-patient-data.md`](design-review/5-patient-data.md) |

**81 findings, 70 distinct** once the ones found by more than one reviewer are counted once.
A finding is named by its reviewer and number (`3-F1`); the full text, with quotes, is in the
reviewer's report.

| Settled by | High | Medium | Low | All |
|---|---|---|---|---|
| A ruling by the owner | 5 | 19 | 4 | 28 |
| A correction (the sources decide) | 1 | 8 | 27 | 36 |
| A check | 0 | 3 | 2 | 5 |
| A slice's plan | 0 | 1 | 0 | 1 |

The sorting is the agent's, from each reviewer's own "what would settle it".

**What the reviewers found sound:** all 104 JSON examples of parts 02 to 09 use the names and
structs of part 01; none uses a removed name (reviewer 4, by script and by reading).

## Rulings of the last two days that a finding says are wrong or cannot work

| Ruling | Finding | In short |
|---|---|---|
| R45, and the migration's step 47a | 3-F1 | The ruling said 31 attached PDFs to an `email` folder whenever the account had a password. The 31 code sends `email` link-only and attaches only for `pdf`. So R45 changes nothing for 31 packages, and step 47a would add PDF attachments where the author chose a link. Confirmed by the agent in `V31/DeliveryChannels.cs` |
| R1, and step 29a | 3-F2 | The heading node becomes the loop's `returns`, so `.value` and `.items` get the heading too, not only `.content` |
| R77 | 2-F4, 4-F5 | Its reason was false: a part's text is a header member, not a file. Confirmed by the agent |
| R47, with the gate rules | 2-F1 | The documented check-loop `if` reads `item.state`, which the closed list of what a gate may read refuses |
| R90, R91 | 2-F5 | A `pair` of two loops' `.items` has no format a package can write |
| R50 | 1-F7 | A Markdown input with `ocr: false` counts as not model-derived, though a service gives its structure |
| R89 | 1-F6 | The check started calls Document Intelligence; the Markdown route uses Content Understanding. Confirmed by the agent |
| R20 | 5-F2 | A failed quote's nearest passage is "on the row", and rows are never rewritten, so it would be kept for life |
| R21 | 1-F5, 5-F4 | The address check bars every `string`, and concept ids are strings; and a number or date may still go in an address |
| R82 | 1-F8 | All five agents are renamed, but the check on deployed names is made for one |

## For the owner to rule

| Finding | Severity | What it says | Also found by | Checked by the agent |
|---|---|---|---|---|
| 2-F1 | high | The standard check loop falls into the "no derivable gate" case, and a `some` gate over `.items` cannot copy the per-item condition |  |  |
| 3-F1 | high | Step 47a adds PDFs to a folder that was link-only at 31; the ruling's ground is not what the 31 code does |  | confirmed by the agent in the 31 code |
| 3-F2 | high | Step 29a's heading node becomes the loop's `returns`, so every other reader of the loop gets the heading too |  |  |
| 5-F2 | high | The nearest passage of a failed quote is "on the row" and also under the seven-day rule |  |  |
| 5-F3 | high | The intake mailbox keeps every inbound email past seven days, and the design is silent |  | confirmed in `docs/CONFIGURATION.md` |
| 1-F11 | medium | A `null` argument on a `detect` or `retrieve` node has no stated behaviour |  |  |
| 1-F2 | medium | The email door does not say how a list input is filled, or what happens when the body and a file name the same input; the code has rules for both |  |  |
| 1-F3 | medium | `extract.format` on a list of rows or a list of text: the input's own format, or the element's | 4-F11 |  |
| 1-F4 | medium | The spreadsheet door does not say how a cell becomes a typed value |  |  |
| 1-F5 | medium | A service argument that is a concept id cannot be sent in the address, though the design says it may | 5-F5 |  |
| 1-F7 | medium | A Markdown input with `"ocr": false` is "not model-derived", yet a service gives its structure |  |  |
| 2-F2 | medium | A `some` gate over a snippet folder has no stored form: a rule may not read `snippet.*` |  |  |
| 2-F4 | medium | The reason given for R77 is false: a part's text is not a file | 4-F5 | confirmed in part 01 § 7.2 |
| 2-F5 | medium | A `pair` of two loops' `.items` cannot be given a format, and no site can hold it |  |  |
| 2-F6 | medium | A `while` body node that nothing reads: refused outright, or allowed with `alwaysRun` |  |  |
| 2-F7 | medium | Moving a hand-wired classifier into a macro: its own `if`, its place and its number of calls are not said |  |  |
| 3-F6 | medium | A copy made while the job is `delivering` has no place: the log starts at the seal |  |  |
| 4-F4 | medium | Part 08 names a leaf inside a list; R2 says a list is one leaf and nothing inside it is named | 5-F8 |  |
| 5-F10 | medium | Nothing says who hashes a copy, or what the Web sends to the Api for it |  |  |
| 5-F11 | medium | Where the release reason's text is held for its seven days is not said |  |  |
| 5-F12 | medium | "A prompt always holds free text" is not true, so a prompt's hash in telemetry can be reversed |  |  |
| 5-F4 | medium | A number or date is "patient data by default", yet may be sent in a request's address |  |  |
| 5-F6 | medium | A service must state that it logs no queries; a detector and the extraction services need not |  |  |
| 5-F7 | medium | A check's `message` is kept for life in one table and dropped by the leaf rule |  |  |
| 3-F12 | low | From when the release reason's seven days count is said only in an example |  |  |
| 3-F14 | low | § 1.1 says publish refuses until every hand edit is made; four hand-edit steps leave a package that publishes |  |  |
| 5-F13 | low | The "equals the default" flag keeps an unmarked number or date for life |  |  |
| 5-F14 | low | What a `delivery` entry holds: part 08 says hashes of the bytes sent, part 07 says not said |  |  |

## Corrections, where the sources decide

| Finding | Severity | What it says | Also found by | Checked by the agent |
|---|---|---|---|---|
| 1-F1 | high | The email example tells the sender the file's name, which R96 forbids | 4-F1, 5-F1 | confirmed by the agent |
| 1-F10 | medium | Part 08 still lists as not ruled what part 04 states as ruled by R52 | 4-F3 |  |
| 1-F9 | medium | The `health_findings` format is not written anywhere; part 04 says its file is part 02's |  |  |
| 2-F3 | medium | Examples read a loop's body node by its qualified path; the rule is the bare id | 4-F2 |  |
| 3-F3 | medium | Step 51 moves a classifier whatever the macro's `if` does with its answer, and drops the node's own `if` |  |  |
| 3-F4 | medium | `prompt.markers.ordered` is written by step 15 in the renames plan and by step 45 in slice 5 |  |  |
| 3-F5 | medium | Step 60 is listed as a mechanical rewriter step, but nothing at 32 can make the snapshot |  |  |
| 4-F9 | medium | Part 08 lists what `requires.operations` holds and leaves out `pair` and `join` |  |  |
| 5-F9 | medium | The clinician is told the reason "is kept for 7 days"; the design drops it 7 days after the job |  |  |
| 1-F12 | low | The file kinds "accepted wherever `extract` is set" do not fit a `document` input, and a list of files with `extract` has no row |  |  |
| 1-F13 | low | Part 04 § 3.5 says the milestone that owns the choice of model is not decided; R88 decided it |  |  |
| 1-F14 | low | "31 has the first four" leaf kinds: the table's first four are not 31's |  |  |
| 1-F15 | low | A detector that ranks stored records is said to pin a data edition; a detector entry has no member for one |  |  |
| 1-F16 | low | "A package's format file is an object, an array or an enum" leaves out the union file the same parts require | 2-F15 |  |
| 1-F17 | low | `index.md` calls all 215 entries of part 10 open, and counts 95 decisions for the owner, when 76 of them are settled | 2-F13, 4-F13 |  |
| 2-F10 | low | Part 01's macro example writes an instruction the macros round forbids |  |  |
| 2-F11 | low | "So no document changes" does not hold for an empty or a long item name |  |  |
| 2-F12 | low | Part 05 § 6 cites "(§ 7.2.1)" to "(§ 7.10)" for 31's sections, inside a part that has its own § 7 |  |  |
| 2-F14 | low | Three lists of what `item` carries in a loop over `.items` differ |  |  |
| 2-F16 | low | A macro placed through a snippet that has an `if`: whether its classifier is asked is not said |  |  |
| 2-F17 | low | "How derived gates use `some`" is cited as left to slice 4 by `gates.md`; that list does not hold it |  |  |
| 2-F9 | low | Two parts disagree on whether two points about a `judgement` answer are rules |  |  |
| 3-F10 | low | § 9.3 cites R86 for the clinician sentences; R86 is the pairing round |  |  |
| 3-F11 | low | § 5's order names two steps that change which nodes exist; three more do, and the formatter is built after one of them |  |  |
| 3-F15 | low | § 6.1's migrated node names `note_writer`, a name step 39 cannot write |  |  |
| 3-F16 | low | Part 07 § 2.6's example says a `computed` node that reads only an input is not model-derived |  |  |
| 3-F7 | low | Steps 33a and 34 write different `extract` values on one input, and steps 33c and 33d depend on an order that is not given |  |  |
| 3-F8 | low | Step 42 gives every `computed` node an `onEmpty`; a check is a `computed` leaf and may carry none |  |  |
| 3-F9 | low | The format files the rewriter makes carry made-up titles in the examples; the rewriter "makes up no title" |  |  |
| 4-F10 | low | Part 05's item-name example redefines `snippets/standards` and its items break part 01's format |  |  |
| 4-F12 | low | Small mismatches between an example and the part it points at |  |  |
| 4-F7 | low | Part 10's E82 row says "Answered" and "stay open" at once; parts 02 and 09 state the rule |  |  |
| 4-F8 | low | Part 10 § 5.2 says `ocr` on an `image` input is open; parts 01 and 02 state the rule |  |  |
| 5-F15 | low | `clinician-sentences.md` still gives R54's "told which file" as the reason for the redrafted sentence |  |  |
| 5-F16 | low | The list of small-value hashes leaves out a quote's hash and a query's hash |  |  |
| 5-F17 | low | Who may read a job's text, its log and "Download record" is not stated at 32 |  |  |

## Checks

| Finding | Severity | What it says | Also found by | Checked by the agent |
|---|---|---|---|---|
| 1-F6 | medium | The check that extraction's `reproducible: true` rests on does not call the service the Markdown route uses |  | confirmed: the Markdown route is Content Understanding |
| 1-F8 | medium | All five agents are renamed to snake_case, but the check on deployed names is made for one |  | confirmed; answered by R134 |
| 3-F13 | medium | "Going back is setting a pin", but the switch moves every account's pin and nothing saves the old ones |  | confirmed: 31 saved them, 32 does not |
| 4-F6 | low | Part 10 lists E88 and E91 as open; part 09 says both are ruled |  | confirmed; both rows marked |
| 5-F18 | low | A file sent for a job that is refused at its start has no stated retention |  | confirmed: 31 holds nothing of a refused start |

## Left to a slice's plan

| Finding | Severity | What it says | Also found by | Checked by the agent |
|---|---|---|---|---|
| 2-F8 | medium | Pairing: what "one source" means for publish is not defined, and § 9.2 reads as refusing lists that § 9.1 allows |  |  |
