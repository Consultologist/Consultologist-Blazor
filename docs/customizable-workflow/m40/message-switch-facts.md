# Message for the other agent: production facts the switch to 32 needs

Written 2026-12-27 in planning. **Forwarded by the owner and answered on 2026-12-28:** every item below has its answer in `other-agent-replies-2026-12-28.md`, and the rulings that follow are R976 to R980 (`design-rulings.md`). The text below is the message as it was sent.

**Why it is asked.** The plan for turning specVersion 32 on (area 20) records every stored
pin before it moves one, and sets pins back from that record (`design-rulings.md`, R161,
R810 to R812). Its last step deletes two agents and stops the MCP app (R250). The plan
needs these facts, which the planning agent may not read.

**What to read, in production, read only. Give no account id in the reply.**

1. Each account's stored workflow package pin, as written: an exact version, `latest`, a
   name alone, or none. Give a count for each distinct pin, and a count of accounts with
   none.
2. The value of `WorkflowPackages__Default`, and whether the operator account has a pin of
   its own.
3. Whether any 31 job is in flight or scheduled for later, and the latest scheduled time
   if so. The same for any job below 31 (specVersion 5 to 30): whether one is in flight,
   scheduled for later or parked by a drain, and the latest scheduled time if so. No job
   id is needed.
4. Which two deployed agents carry the SNOMED tool: their names and versions. Whether
   anything other than those two calls the MCP app, by its request log for the last 30
   days if one is kept.
5. What reads the setting `Terminology__InfoUrl` in the deployed app, if you can tell.
6. How `test/general/general@v2026.12.1` is stored. This is already asked in
   `message-third-package-storage.md`; one answer serves both.
7. How many rules in the stored workflow packages use an arithmetic operation of the rule
   language: `+`, `-`, `*`, `/`, `%`, `min` or `max`. For each, the operation and what its
   operands read (an input, a node's value, a literal), with no value and no patient
   text. At 32 arithmetic over a value that may be `null` is typed as able to be `null`
   (`design-rulings.md`, R949, R965), so such a rule may be refused at publish, and the
   count says whether any stored package is touched. A count of packages read and a count
   of such rules is enough; no package name is needed for a count of none.

**What not to do.** Change nothing, delete nothing, stop nothing. A second message will
ask for the two agents to be deleted and the app stopped, and it is sent only when the
owner takes that step.

**After the answers (2026-12-28).** Item 4 was asked on a wrong count: thirteen agents carry
the tool, and the engine uses two of them. The second message will ask for those two to be
deleted, and for a list of the other eleven for the owner to decide one by one before the
MCP app is stopped (R978). Item 6's package is an account's own (R977). Item 7's count is
none.
