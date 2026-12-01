# Model service errors: a guide for the operator

When a specVersion 31 job fails because of the model service, the operator's `job-failed` alert names the cause
(`Failure:`), the HTTP status of the service's last answer (`Status:`, or `none` when there was no response) and a
link to the cause's section below (`Guide:`). The job's record holds the same kind and status in the failed node row's
`failure` member. The alert and the record never hold the service's message, the prompt or the reply. The service's
message can repeat parts of the prompt, so the engine never reads it.

Each section says what the clinician was told and what to check. For the meaning of each HTTP status, see Microsoft's
[Troubleshoot common HTTP errors for Azure OpenAI](https://learn.microsoft.com/azure/foundry/openai/how-to/troubleshoot-errors).

This guide holds no recipe and no secret. It names no resource, deployment or key. Where to find those for this
installation is in the operator's own material, which is private.

How the engine decides the kind: it reads the HTTP status, and for a 400 it also reads the body's `error.code`, matched
against a fixed list (`content_filter`, `context_length_exceeded`). A step uses a response with HTTP 200 only when its
status is `completed`. The engine reads such a response in this order, before any of its text: if any entry of its
`content_filters` has `blocked: true`, it is `filtered`, whatever its status; else a status of `completed` is the reply;
`incomplete` with the reason `max_output_tokens` is `cut-off`, and with the reason `content_filter` `filtered`; any other
status, or none, is `server-error`. Each has status 200. The text of a reply that wasn't finished is never used, kept,
logged or shown. Part 09 § 3.4 of the package format holds the tables
(`docs/customizable-workflow/package-format-v31/09-engine-and-pages.md`).

An answer whose HTTP status no section below names (1xx, 3xx, or above 599) is not a model-service failure of a kind:
the job ends with A06-010, *"The engine couldn't finish this job. Tell the operator."*, and the engine's log names only
that status and the type of the error, never the service's message.

## capacity

**Status:** 429, the service's answer each time, until the call's waits passed 10 minutes in all.

**The clinician was told:** S09-010: *"The model service stayed busy for &lt;n&gt; minutes. Run the workflow again later."*

**Check:**

- The deployment's quota and rate limits (tokens and requests per minute) against the load at the time. A
  `capacity-wait` alert for the same job shows how long its calls waited.
- Whether other jobs or other clients share the deployment.
- The service's health in Azure Service Health, for a capacity incident in the region.

## server-error

**Status:** the last 5xx the service answered (500, 502, 503, 504, ...), or 200. The call was tried 5 times.

A status of 200 means the service answered, but didn't return a completed reply the engine could use: the response's
status was `failed`, or another that isn't `completed` (`incomplete` for a reason other than the two above, `cancelled`,
`queued`, `in_progress`, or a word the SDK doesn't know), or it had none.

**The clinician was told:** S09-011: *"The model service returned an error 5 times in a row. Run the workflow again
later."*

**Check:**

- The service's health in Azure Service Health, and the Foundry portal's notices, for the time of the job.
- Whether other jobs failed the same way at the same time (a service incident), or only this one.
- If it persists for more than a few minutes, open a support request with Microsoft, giving the time and the job's id.
  Don't give the prompt or the patient's details.
- For a status of 200: whether the format of the service's replies has changed, by comparing the versions of the SDKs
  the engine was built with (the OpenAI .NET SDK and Azure.AI.Projects) against the API version the service answers
  with, and the service's release notes. Don't open any patient's text to do this.

## timeout

**Status:** `none` or 408. `none`: no answer came within the engine's network time-out. 408: the service answered that
it timed out waiting for the request. The call was tried 5 times.

**The clinician was told:** S09-011: *"The model service timed out 5 times in a row. Run the workflow again later."*

**Check:**

- The service's health in Azure Service Health.
- The size of the job's inputs: a very long prompt, or a long reply, takes longer to answer.
- The engine's network time-out setting (`AzureAI__NetworkTimeoutSeconds`) against how long the model's answers usually
  take.

## connection

**Status:** `none`. The engine could not reach the service. The call was tried 5 times.

**The clinician was told:** S09-011: *"The model service couldn't be reached 5 times in a row. Run the workflow again
later."*

**Check:**

- The engine's network path to the Foundry endpoint: DNS, the virtual network, private endpoints and firewall rules.
- The endpoint the engine is configured with (`AzureAI__Endpoint`).
- The service's health in Azure Service Health.

## access

**Status:** 401 or 403. The call was not tried again: retrying doesn't change the service's answer.

**The clinician was told:** S09-020: *"The model service refused this engine's access. Tell the operator."*

**Check:**

- The engine's identity: that the managed identity the engine runs as is the one configured (`AZURE_CLIENT_ID`), and that
  it can still get a token.
- That identity's role assignment on the Foundry project, and that the assignment wasn't removed or narrowed.
- For a 403: the resource's network access rules (IP rules, private endpoints), and whether the resource was suspended.
  The troubleshooting page's *HTTP 403 Forbidden* section lists the causes.

## not-found

**Status:** 404. The call was not tried again.

**The clinician was told:** S09-021: *"The model service couldn't find something this workflow needs. Tell the
operator."*

**Check:**

- The agent's name and version that the workflow's bindings name: that the agent exists in the project, at that version.
- The model deployment the agent uses: that it exists and is not being replaced.
- The endpoint the engine is configured with (`AzureAI__Endpoint`), and the project it points at.

## filtered

**Status:** 400 (the content filter blocked the prompt) or 200: the response had a `content_filters` entry with
`blocked: true`, whatever its status, or its status was `incomplete` with the reason `content_filter`. The call was not
tried again: sending the same text would likely be blocked again. A `content_filters` entry with `blocked: false` only
labels the text, and is not a block.

**The clinician was told:** S09-022: *"The model service's content filter blocked this step. Running it again with the
same text may be blocked again. Tell the operator."*

**Check:**

- The deployment's content filter (guardrails) configuration in the Foundry portal. Look at the categories and severity
  thresholds, and at the portal's monitoring of blocked requests for the time of the job. Don't open or copy the
  patient's text to do this.
- Whether the configuration suits clinical text. Clinical notes can describe self-harm, violence or the body in ways a
  general-purpose filter blocks. A change to the filter is a decision for the owner and for Microsoft's approval
  process, not a fix for one job.

## too-long

**Status:** 400, with the code `context_length_exceeded`. The call was not tried again.

**The clinician was told:** S09-023: *"This step's text is too long for the model. Shorten the inputs and run the
workflow again."*

**Check:**

- The context window of the model the agent's deployment uses, against the size of the job's inputs. The engine's log
  line for the attempt (`V31 agent attempt.`) holds the prompt's length, never its text.
- Whether the workflow sends a whole document where a part of it would do. That is a change to the package, made by its
  author.

## cut-off

**Status:** 200. The service answered, but the response's status was `incomplete`, with the reason `max_output_tokens`:
the model's reply reached its length limit before it was finished. The call was not tried again: the same inputs would
likely be cut off again.

**The clinician was told:** S09-025: *"The model's reply for this step was cut off at its length limit. Tell the
operator."*

**Check:**

- Where the limit is set. The engine sends no output limit with a request, so the limit is the one in the agent's
  definition in Foundry (its maximum output tokens), or else the model's own maximum.
- The agent's definition, for its output limit, against the size of the reply the step asks for.
- Whether the step asks for more than one reply can hold. That is a change to the package, made by its author.
- An unfinished reply is never used, and nothing of the cut-off reply is kept: the record, the logs and the alert hold no
  text of it, so there is no text to open.

## rejected

**Status:** a 400 with any other code, or with no body the engine could read; or any other 4xx (for example 409, 413,
422 or 425). The call was not tried again.

**The clinician was told:** S09-024: *"The model service rejected this step's request. Tell the operator."*

**Check:**

- The shape of the request: the agent's definition (its tools, its response format) and the parameters the engine sends.
- That the agent's pinned version exists and can be called. Every request names the version the workflow pins, and a
  400 is never sent again.
- Never work around a 400 by leaving the version out. The record names the pinned version, so a request without it
  could run one that was never attested.
- The SDK versions the engine was built with (`OpenAI`, `Azure.AI.Projects` in `Directory.Packages.props`), against
  the API version the service accepts.
- The deployment's quota, for a status the troubleshooting page puts under quota or limits.
- The service's health in Azure Service Health.
