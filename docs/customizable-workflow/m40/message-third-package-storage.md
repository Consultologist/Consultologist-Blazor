# Message for the other agent: how the third package in use is stored

Written 2026-12-27 in planning. **Forwarded by the owner and answered on 2026-12-28** (`other-agent-replies-2026-12-28.md`): the package is held in an account's registry, and its full name starts with `acct-`; the note of 2026-12-24 had left the prefix off, so the last two sentences of the paragraph below rest on a shortened name. R977 rules what follows. The text below is the message as it was sent.

**Why it is asked.** The bulk publish door of specVersion 32 treats a package as public
when it is held in a public registry, and as an account's own when it is held in an
account's registry (`design-rulings.md`, R774). The only rule in today's code for "an
account's own package" is a name that starts with `acct-`
(`WorkflowPackageNaming.cs:105`). Your read of 2026-12-24 found a third package in use,
`test/general/general@v2026.12.1`, and called it an account's own copy. Its name does not
start with `acct-`.

**What to read, in production, read only:**

1. Which registry holds `test/general/general@v2026.12.1`: a public one or an account's.
   Give the container or table and the key's shape, with no account id in the answer.
2. Whether an ownership row exists for it, and whether the engine's own publish path
   could have written it, or only the content repository's CI or a script.
3. The exact text of the pin that names it, as stored (the reference only).
4. Whether any other package in use has a name that does not start with `acct-` and is
   not in the content repository.

**What not to do.** Change nothing. Send no patient data and no account id in the reply.
