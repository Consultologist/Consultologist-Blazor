# Milestone 40 planning: the patient data round

The round for #1448 (mark which values can contain patient data), in slice 5 (#1609). The issue
was read in full with its three comments, with round 7's rules on `kept` (`producers.md`) and
parts 04 and 08 of the 31 design. Nothing here is built.

**State: the round is finished (2026-12-17).** Every question is ruled, and the round is
posted on #1448 on the owner's word.

## Read and counted (2026-12-17)

The 25 migrated fixture packages, with a throwaway script in
`/home/factory/Projects/M40/scratch-gates/`, outside the repository. The live packages were not
read.

- **The loop-label rule is already built at 31** (part 04 § 2.7, decided on #1388). A name drawn
  from package text is kept past the retention sweep. A name drawn from an input or a model's
  output follows the 7-day rule, and History then shows the position name. Reasons always use
  position names. The issue's body predates this.
- **Labelled loops:** 24 of 41. 17 read a snippet folder, 4 an input list, 3 a node's output.
- **Round 7 keeps booleans, enums and constants for life,** for every producer, whatever they
  were derived from.
- **31 keeps numbers derived from patient data:** a check's `passed` and `total` counts stay for
  the life of the record (part 08).
- **Numbers and dates are rare.** Input leaves: 50 Markdown, 16 enum, 14 boolean, 4 number,
  2 date. The format files hold 27 strings, 7 enums, 1 boolean and no number or date.
- **The law, recalled by the agent and not re-read:** HIPAA's Safe Harbor list names dates other
  than the year and ages over 89. Ontario's PHIPA has no list: information is identifying if it
  could foreseeably identify someone, alone or with other information. So no type is safe by
  law, and a number or date cannot be derived as safe.

**Telemetry, read in the code after the owner's ruling 11:**

- The 31 engine's own activities log no output hash; they log the package's `resolveHash`.
  **Corrected 2026-12-26: this line is false.** Three of 31's log lines write hashes of
  replies, values and rendered text for every job (`design-rulings.md`, R683, with the files
  and lines). R683's condition is that no real patient data is processed while a job below
  32 can start; versions 5 to 30 log such hashes too, from shared code
  (`Jobs/RunComputedNodeActivity.cs`, `Jobs/RunPromptNodeActivity.cs`; worded so 2026-12-27). Ruling 14 below was made without knowing it.
- **The shared model caller logs the length and SHA-256 of every prompt and every reply**
  (`Agents/AgentSectionGenerator.cs`, through `PromptDiagnostics.Describe`; #245). The 31 engine
  calls models through it. So a reply that is one enum value or one date has a reversible hash
  in telemetry today.
- The engines before 31 also log each node's `OutputHash` (`Jobs/RunPromptNodeActivity.cs`,
  `Jobs/RunComputedNodeActivity.cs`).

## Ruled by the owner (2026-12-17)

1. **Loop labels: 32 keeps 31's rule unchanged.** No label check is tied to the new mark.
   **Amended on 2026-12-18** (`names.md`, H16 and H30): a loop's `itemLabel` is gone and no
   name is drawn from an input or a model's output, so an item's name is package text or a
   position name and is kept for life. 31's seven-day rule for drawn names has nothing left to
   govern.
2. **`kept` means "the value cannot hold free text".** It does not mean "the value says nothing
   about the patient": a kept `true` on "is this urgent?" is a fact about a patient, held for
   the life of the record. The design says so plainly.
3. **A plain `string` and every text format are refused the mark.** No author's claim is
   allowed on free text.
4. **A number or date leaf is patient data by default,** its value dropped after seven days. It
   is kept for life only where the author marks it as not patient data. The mark is the
   author's recorded claim: publish does not check it through the node's reads, and lists every
   claim in the publish report.
5. **No keyed hash.**
6. **The whole-output hash stays for life, as 31 has it,** also when the output is one date or
   one number (the owner, over the agent's recommendation to drop it after seven days). Dropping
   it would make a rerun of such a node report `cannot_compare` after a week, which clashes with
   what `reproducible` is for. The hash is kept under patient-data handling.
7. **An unmarked number or date leaf claimed `reproducible` gets its own plain hash, kept for
   life.** This closes round 7's gap ("no hash of its own until #1448"): on an object format a
   rerun says which leaf differed after seven days, for every leaf. The mark of ruling 4 then
   buys one thing: History shows the value itself after the week.
8. **Inputs follow the same rule.** An input's kept leaves (booleans and enums, and a marked
   number or date) stay on the input's record for life; everything else is dropped after seven
   days as today. This settles what round 8 left open.
9. **The mark is written on a leaf in a format file, or in the narrowing where a named format is
   used,** and nowhere else. Only the "not patient data" value exists. It is refused on a
   boolean, enum or constant (already kept) and on the built-in `number` and `date` themselves.
   Its name (`x-phi` in the issue) goes to the names round (#1595).
10. **`resolve.json` says why each leaf is kept,** as an enum of two values: closed by its type,
    or claimed by the author. History shows a claimed leaf as claimed.
11. **Telemetry stays as it is: no kept value and no per-leaf hash is sent to it.**
12. **The 31-to-32 migration writes no mark.** Nothing is claimed that an author did not claim.
13. **The design states the handling rule:** a hash of a small value (a boolean, a date, a
    number, an enum) can be reversed by trying every value, so such hashes are patient data, and
    the record as a whole is handled as patient data for its life.
14. **The shared model caller stops logging the SHA-256 of a reply and keeps its length.** It
    keeps the prompt's length and hash. A reply can be one small value, so its hash is the value
    in disguise; a prompt always holds free text. A reply is still matched by job, node and
    attempt. The change is in shared code, so it also applies to 31 jobs, in telemetry only.
    Not chosen: dropping both hashes, or leaving the line and handling telemetry as patient
    data, which #245 was written to avoid.

## Left to slice 5's plan

- **What reads the reply's hash line:** no script or query in the repository does. One test pins
  the line's form (`tests/PromptDiagnosticsTests.cs`), and `docs/CONFIGURATION.md` describes it;
  both change with the code. Queries saved outside the repository were not checked.
- How the kept values and per-leaf hashes of an input sit on its record.
- Whether the change needs a new storage version, decided once for the slice.

## For the names round (#1595)

The mark (`x-phi` in the issue), and the enum saying why a leaf is kept.
