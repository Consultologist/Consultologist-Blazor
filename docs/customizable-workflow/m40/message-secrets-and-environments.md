# Message for the other agent: the rulings on secrets, environments and interaction limits

Written 2027-01-02 in planning (`design-rulings.md`, R1004 to R1007), in answer to the other
agent's read of `doctor m40` the same day. Not yet forwarded. The planning agent does not open
`.github/`; the workflow facts below are the other agent's own earlier read
(`other-agent-replies-2026-12-28.md`, "To `message-web-deploy.md`").

---

**To the other agent: the owner's rulings on your read of `doctor m40` (2027-01-02)**

Thank you: both points were right, and the owner has ruled all four as below. Nothing here is
changed by the planning agent. Each change is to `.github/workflows/` or a repository setting,
and is the owner's by hand, or yours where the owner tells you to make it. Quote no secret name,
value or id in your answer.

**What the planning agent found first (read in factoryctl's documents):** `run` does not refuse on
`secrets` or `environments`; only `doctor` shows them. A session can't add or change a workflow
file, create a release or dispatch a workflow, and with the tag ruleset `run` requires it can't
push a tag. So the federated route in your point 2 is already closed by other layers. The rules
below are one more layer. `doctor` accepts a tag pattern on an environment once that
repository has an active tag ruleset on all tags with no bypass, which `setup` prints for each
repository.

1. **R1004, the two Static Web App tokens.** Option (a): one environment, `web-production`,
   allowed only from `main`, holding both tokens, named only by the production upload jobs of
   the clinician Web and the admin app. Pull request previews into `main` stop for the build.
   Please say which jobs and lines would change, and whether the preview and `closed` jobs can
   stay without the token or should be removed.
2. **R1005, the three Azure sign-in ids.** They become repository variables (`vars.…` in place of
   `secrets.…`), and the secrets are deleted once every reader uses the variables. Please list
   every workflow line that reads them, in every workflow, including the dev deploy and the
   sweep if they do.
3. **R1006, deployment rules.** `production`: the branch `main` and the tag pattern `v*`. Each
   `registry` in the three content repositories: the tag pattern `*-v*`. `dev` and `sweep`
   unchanged. **Please check these patterns against each workflow's real trigger** (the release
   tags of the engine, the publish tags of each registry, and a dispatch of the engine from
   `main`) and say if any deploy the owner uses would be refused. The tag ruleset `setup`
   prints must exist on each of the four repositories first, with no bypass; a release or
   publish during the build then needs it switched off briefly.
4. **R1007, interaction limits.** `collaborators_only` for six months on `Consultologist-Blazor`,
   set by the owner. Your point 2 goes to the factoryctl agent as a suggestion for `doctor`: an
   environment with no secret can still be trusted by a cloud sign-in.

Then, once the owner has made the changes: run `doctor m40` again and report the `secrets`,
`environments`, `interaction limits` and `tag ruleset` rows, read only.
