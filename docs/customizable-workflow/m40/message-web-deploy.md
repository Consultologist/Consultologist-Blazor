# Message for the other agent: how the Web and the release deploy

Written 2026-12-28 in planning (`design-rulings.md`, R984). **Forwarded and answered the
same day** (`other-agent-replies-2026-12-28.md`, "To `message-web-deploy.md`"). The text as
sent follows. The planning agent does not open `.github/`, so these facts are asked of the
agent that may read it.

**Why it is asked.** Milestone 40's switch to specVersion 32 is a runbook the owner follows
(`plan-46-lists-contracts-and-release.md`, "The owner's runbook for the switch"). Its
steps 4, 11, 13 and 14 depend on when the Web reaches production and on whether the
engine's release drains by itself. The repository's documents say only that the Function
App's production deploy is release-driven (`main_canada-east-ai-function.yml`), that it
deploys only on changes to `src/Consultologist.Api/**`, and that the Static Web App's
deploy ignores api, tests, docs and markdown changes and builds a preview for every pull
request.

---

Please read the workflows under `.github/workflows/` in `Consultologist-Blazor` on `main`,
and change nothing. Make read requests only: no workflow is run, re-run or dispatched.

1. **The Web's production deploy.** What starts it: a push to `main`, a published release,
   a tag, or more than one of these? Which paths does it ignore, or require? Does a
   release by itself deploy the Web when the release's commit changes nothing under
   `src/Consultologist.Web/`?
2. **The engine's release and the drain.** Does `main_canada-east-ai-function.yml` call
   `POST Operator/Drain`, poll `GET Operator/Drain`, and call `POST Operator/Resume` by
   itself? If so: in which order relative to the deploy; with what time limit on the wait;
   whether it runs `scripts/show-active-jobs.sh` or checks that every instance has been
   replaced; and as which kind of account (say only "an operator account" or not; no id).
   If not, say so: then the drain is the owner's by hand, as it was for v2026.12.5.
3. **Anything else that deploys.** Does a push to `main` or a release deploy or publish
   anything besides the Function App and the Web (another app, a package, the content
   repository)?
4. **By hand.** Can the Web's production deploy, or the engine's, be started by hand
   (`workflow_dispatch`), and from which workflow file?

For each answer, name the workflow file and the trigger or step it rests on. Quote no
secret, no credential's name or value, and no account or tenant id.
