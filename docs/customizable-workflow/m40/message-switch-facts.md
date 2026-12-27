# Message for the other agent: production facts the switch to 32 needs

Written 2026-12-27 in planning. It is not sent. The owner forwards it.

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
   if so. No job id is needed.
4. Which two deployed agents carry the SNOMED tool: their names and versions. Whether
   anything other than those two calls the MCP app, by its request log for the last 30
   days if one is kept.
5. What reads the setting `Terminology__InfoUrl` in the deployed app, if you can tell.
6. How `test/general/general@v2026.12.1` is stored. This is already asked in
   `message-third-package-storage.md`; one answer serves both.

**What not to do.** Change nothing, delete nothing, stop nothing. A second message will
ask for the two agents to be deleted and the app stopped, and it is sent only when the
owner takes that step.
