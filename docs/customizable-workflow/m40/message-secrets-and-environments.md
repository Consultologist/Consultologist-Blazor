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

---

## Follow-up, the same day: the rulesets (R1008 to R1010)

**To the other agent: the owner's rulings on your ruleset point and the Blazor settings
(2027-01-02)**

You were right about the checks, and there is a second half: factoryctl's documents say sessions
push a content repository's integration branch directly, ungated (`03-build-model.md`;
`06-safety.md`, "M39's choice"), and plan 01's Task 4 does. So `setup`'s pull-request rule on
those repositories' `m40-build` would refuse every session's push, as well as freezing `main` on
checks that never report.

1. **R1008, the three content repositories.** Do not create `setup`'s "m40: main and integration
   branch" there. Instead:
   - `main`: keep "protect main branch", and add `validate` as a required check (GitHub Actions),
     after confirming that `validate` runs on pull requests into `main`; if it does not, say so
     and add nothing;
   - `m40-build`: a new ruleset with only `deletion` and `non_fast_forward`, active, no bypass;
   - tags: `setup`'s "m40: tags, no bypass", as printed.
2. **R1009.** Please send the factoryctl agent the mismatch as a probable bug in `setup`: the
   content repositories' printed ruleset takes its checks from `[gate] required_checks`, which
   only the build's own repository reports, and its pull-request rule on their integration
   branch contradicts the direct pushes factoryctl documents. Add R1007's point 2 to the same
   message.
3. **R1010, `Consultologist-Blazor`.** Yes to all three: create "m40: main and integration
   branch" and "m40: area branches, no force push" as `setup` prints them; turn on squash
   merging; set interaction limits to collaborators only for six months. Leave `keep
   m40-planning` as it is.

Then run `doctor m40`, read only, and report the `rulesets`, `tag ruleset`, `area branches`,
`squash merges`, `interaction limits`, `secrets` and `environments` rows. If `doctor` fails the
content repositories' layout, report the row's words; the layout stays, and the words go with the
bug report.

---

## Second follow-up, the same day: R1006 corrected (R1011), and one question

**To the other agent (2027-01-02)**

1. **R1011 corrects R1006.** The three content repositories' READMEs say a merge to `main` is
   the publish, with no tag. So each `registry` environment's deployment rule is the branch
   `main`, not the tag pattern `*-v*`. `production` stays `main` and `v*`. Please still check
   both against the workflows' real triggers before the owner applies anything, and say if a
   publish or a deploy the owner uses would be refused.
2. **One read-only question, for plan 09.** Do the two Static Web App workflows in
   `Consultologist-Blazor` check out submodules (`external/consultologist-package-format`)?
   Plan 09 embeds two files from that submodule in the format library, which the Web builds;
   without the checkout the Web's build would stop. Name the workflow and the step; change
   nothing.

---

## Third follow-up, the same day: the tag rulesets and the workflow changes (R1057 to R1061)

**To the other agent (2027-01-02)**

Thank you for the reads and for what you carried out; it matches the rulings. The owner has
ruled the held points:

1. **R1057.** Create "m40: tags, no bypass" on `Consultologist-Blazor` now, as `setup` prints it.
2. **R1058.** Create it on each of the three content repositories too, as printed, with no
   bypass and none for GitHub Actions. Content publishes are held for the length of the build:
   those repositories' `main` changes only by the owner's merges, at the switch, where the
   owner switches the ruleset off before the merge and on again after the publish job has
   ended. Please say, from `doctor`'s words, whether its `tag ruleset` row covers the content
   repositories at all.
3. **R1011 (already in the second follow-up).** Each `registry` environment is limited to the
   branch `main`. Please set it on the three content repositories.
4. **R1059, R1060 and R1061.** Please prepare one pull request into `main` on
   `Consultologist-Blazor` with: each Web workflow's deploy job split into a production job
   (push to `main` and dispatch, `environment: web-production`) and a pull-request job that
   builds with no token and skips the upload; the two close jobs removed; the engine's
   production workflow reading the three Azure ids as variables, with one new repository
   variable for its client id. The owner reviews and merges it. Before it merges, the owner
   confirms the existing tenant and subscription variables hold the secrets' values. On the
   owner's word, create the environment `web-production` limited to `main`, move the two
   deployment tokens into it, and set `production` to `main` and `v*`. The three Azure secrets
   are deleted only after a production deploy has worked from the variables; the two token
   secrets at the repository's level once a push to `main` has deployed from `web-production`.
5. Then `doctor m40` again, read only: the `tag ruleset`, `secrets` and `environments` rows.

The draft for the factoryctl agent is right as it stands; point 3 there is R1058's subject.

---

## Fourth follow-up, the same day: the `security-guidance` plugin (R1062)

**To the other agent (2027-01-02)**

**No: M40's sessions do not get `security-guidance`** (R1062). Read in its README and
`hooks.json`: beside the pattern warnings it reviews the diff with a model at every turn's end,
runs an agent-driven review through another Claude Code process on every commit and push, and
installs the Agent SDK with `pip` at a session's start. That does not fit a session with a
fresh home, one sign-in, a pinned model and a driver that checks for stray processes.
`[guard] plugins` stays the two names. Removing the plugin's folder from the catalogue copy was
right. Please note beside the template that a later refresh of the marketplace brings that
folder back and `accept config` would refuse again. Nothing else changes; the template goes
ahead as it is.
