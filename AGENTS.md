# AGENTS.md

This file provides guidance to AI coding agents working with code in this repository.

## Commands

```bash
dotnet build Consultologist.sln          # build every project
dotnet test Consultologist.sln           # run both suites (API + client render)
dotnet test --filter FunctionCorsTests   # run a single test class
dotnet run --project src/Consultologist.Web   # frontend on http://localhost:5000
cd src/Consultologist.Api && func start       # backend (Azure Functions Core Tools)
```

Prerequisites: .NET 10 SDK (pinned in `global.json`) and the WASM workload (`dotnet workload install wasm-tools`).

All `bin`/`obj` output is centralized to `build/bin|obj/<ProjectName>/` via `Directory.Build.props` — project folders never contain build artifacts. NuGet versions are centralized in `Directory.Packages.props` (central package management; `Version=` on a `PackageReference` will not build).

## Architecture

Two independently deployed applications in one solution, a shared format library, plus two test projects:

- **`src/Consultologist.Web`** — standalone Blazor WebAssembly PWA (Fluent UI). Auth is Microsoft Entra ID via MSAL (`Microsoft.Authentication.WebAssembly.Msal`); config lives in `wwwroot/appsettings.json`. Deployed to Azure Static Web Apps.
- **`src/Consultologist.PackageFormat`** — the workflow package format as a class library (#450): manifest records, the validator, the wire value, conditions, fans, rendering, the stamp. Referenced by the Api; no Azure or engine dependency (`docs/customizable-workflow/package-format-library.md`).
- **`src/Consultologist.Api`** — .NET 10 isolated Azure Functions. Deployed to a separate Azure Function App (the SWA's `api_location` is intentionally empty); the frontend calls it cross-origin, so every HTTP function applies `FunctionCors` manually and new endpoints must too.
- **`tests/Consultologist.Api.Tests.csproj`** — xUnit + NSubstitute against the Api project. `Consultologist.Api.csproj` grants `InternalsVisibleTo` to it.
- **`tests/Consultologist.Web.Tests/`** — bUnit render tests for the client (#224). `dotnet build` type-checks Razor markup but never renders it, so bind expressions and component wiring fail only at runtime; these cover the pages with a demonstrated failure history (Consults setup and result, History provenance).

### Consult generation flow (the core feature)

`Jobs/ConsultGenerationJobs.cs` (~2,700 lines) holds the Durable Functions pipeline: an HTTP starter, an orchestrator, per-section activities, and a durable entity tracking job state. Activities call `Agents/AgentSectionGenerator`, which drives Azure AI Foundry agents. Progress events are persisted to Azure Table Storage (`Jobs/ConsultGenerationJobEventStore`, `...JobIndexStore`) so the browser can stream them via SSE **with resume support** (`Last-Event-ID`) — see `docs/SSE_RESUME.md` and `docs/CONSULT_GENERATION_EVENTS.md`. `Agents/ConsultGeneration.cs` is the older direct (non-durable) SSE endpoint over the same generator. The frontend consumes streams through `Services/AI/AIEndpointService`.

### Auth chain (Api)

`Auth/BearerTokenValidator` (Entra JWT validation) → `Auth/AccountAuthorizer` → `Auth/AccountStore` (Azure Tables: app users + provider identity links). HTTP functions resolve the account per request; `AccountAuthorizer.IsActive` gates disabled accounts.

### Conventions and constraints

- Namespaces mirror folders (`Consultologist.Api.Jobs`, `Consultologist.Web.Services.AI`, `Consultologist.PackageFormat`, …).
- `[Function("Name")]` strings and durable orchestrator/entity/activity class names are the deployed contract — renaming a function string or an activity class affects the live Function App and any in-flight durable orchestrations; namespaces are safe to change.
- The scoped-CSS bundle is named after the assembly: `wwwroot/index.html` links `Consultologist.Web.styles.css`. Renaming the Web project breaks this link unless index.html is updated.
- CI is path-filtered: the Function App deploys only on `src/Consultologist.Api/**` changes; the SWA deploy ignores api/tests/docs/markdown changes but builds previews for every PR. Tests run in their own workflow.
- Design docs live in `docs/` (indexed by `docs/README.md`); `docs/research/` is historical point-in-time material — don't update it to match later refactors.

## Traps

Each of these has cost real debugging time. They are listed by **symptom**,
because the symptom never points at the cause.

### NSubstitute returns `""` for unstubbed strings, not `null`

*Symptom: a null-check branch is never taken, and the code proceeds with an
empty id.* Auto-values give `string.Empty` for `string` and
`Task<string?>` — so `if (folderId == null)` is false on a substitute that
was never told what to return. Check `string.IsNullOrWhiteSpace` instead of
`== null` at any boundary a test can reach.

### The last matching NSubstitute stub wins

*Symptom: a `NullReferenceException` deep inside the code under test, nowhere
near the stub.* A helper that ends with
`.TryAcquireAsync(Arg.Any<string>(), …).Returns(allowed)` silently overrides
a specific `.TryAcquireAsync("user-1", …).Returns(refused)` set **before** it,
so the test runs the wrong path and dies on the first unstubbed thing it
meets. Construct first, override after — and put the override in a named
helper so the ordering requirement is visible.

### `gh pr edit` and `gh issue close` fail on this repo

*Symptom: `GraphQL: Projects (classic) is being deprecated … (repository.pullRequest.projectCards)`.*
Nothing is wrong with the PR or the token. Use REST:

```bash
gh api -X PATCH repos/OWNER/REPO/pulls/N -F body=@body.md
gh api -X PATCH repos/OWNER/REPO/issues/N -f state=closed
```

### JSON response casing is not uniform

*Symptom: a client reads a field and gets an empty value with no error.*
Records serialize **PascalCase** (`DocumentExtractionResponse` → `"Text"`),
while anonymous objects keep their declared casing (`new { error = … }` →
`"error"`). The same endpoint therefore answers `Text` on success and `error`
on refusal. Scripts should read both (`d.get("Text") or d.get("text")`);
`scripts/show-extraction.sh` and `scripts/verify-rate-limit.sh` do.

The worker also writes **every member of a record, nulls included**, so a
typed manifest came back as `"Results": null` beside `"Deliverables": […]`
and the editor's reader, stopping at the first key it found, read no
deliverables (#1066). The content and ingest responses now carry the
manifest as its canonical camelCase JSON without nulls
(`WorkflowPackageContentResponse.For`), one camelCase island inside the
PascalCase envelope; the Web reader treats a null-valued key as absent either
way.

### A test file may hold more than one class

*Symptom: `CS0103: The name '_field' does not exist in the current context`
on a test that looks correctly placed.* `ConsultGenerationJobStarterTests.cs`
holds `ConsultGenerationJobStarterTests`, `ResolveEffectiveInputsTests` and a
`file static` helper. Anchoring an edit on "the last test in the file" lands
in the wrong class. Check the enclosing class before adding a test.

### An App Insights query returns nothing and the data is there

*Symptom: a Kusto query with an explicit `timestamp > todatetime(…)` filter
returns zero rows for a window you know had traffic.* Two independent causes,
and neither errors — both just answer "none", which reads exactly like
"it never happened".

**`--offset` clamps the range regardless of the query text.** It defaults to
`PT1H`, so any filter reaching further back is silently intersected to the
last hour. Pass an offset at least as wide as the window (`--offset P3D`).

**There is more than one component.** The function app's is
`e3f91af5-af22-43b6-a9d8-6cc0aa0cfde7` (`canada-east-ai-function`, in
`consultologist_group` — *not* the hostname prefix). Querying
`0b51e6cf-8720-48f6-9c84-6ed68c4e9914` instead produced a whole session of
false "no telemetry" conclusions.

**The component holds no clinical text since #245 (2026-08-26)**, and the
traces from before were purged. A query that expects to read a prompt or a
response out of `Host.Function.Console` is looking in the wrong place — the
Durable orchestration history has them for seven days; telemetry has their
lengths and SHA-256s. `Diagnostics__LogPromptText=true` is the dev/test-only
switch and must never be set on `canada-east-ai-function`.

Sanity-check any new query against a time range known to have data **before**
trusting an empty result. An absence is evidence only once the read path is
proven — the recurring wrong turn of Milestone 16, three times over.

### A FluentSelect pick runs its handler twice in the browser and once in bUnit

*Symptom: one pick adds two of something, and the select keeps showing the
pick instead of its "choose…" option.* A `FluentSelect` whose options are
child-content `FluentOption`s reaches `ValueChanged` from two paths — the
select's `change` (emitted by the web component while the click still bubbles)
and then the option's own `@onclick` — and bUnit's `.Change()` drives only the
first, so every test sees one call. A constant `Value=""` never resets the DOM
either: the parameter is unchanged between renders, so no patch is sent, and
each option keeps the `Selected` it toggled itself. Use
`Shared/WorkflowEditor/OneShotSelect` for any "pick to act" select (#1136): a
pick recreates the select, so the pair's second half finds no handler and is
dropped, and the new instance rests.

### A Remove inside a Create slot puts the thing back

*Symptom: clicking a Remove (or Remove all) on the Create page leaves an
empty row behind, or drops a chip that was just added — the handler ran, and
the DOM disagrees.* Every input slot is a `<label>`; a click whose target the
re-render removed reaches the label with no interactive target, and the
browser runs the label's activation: a synthetic click on the first labelable
descendant (a chip's Remove — #510; "+ Add entry" once the last row is gone —
#1137; the unchosen row's text door — #1143). `@onclick:stopPropagation` stops
Blazor's bubbling, not this.
`FluentButton.OnClick` cannot carry the modifier, so wrap the button in a
`<span @onclick:preventDefault="true" @onclick:stopPropagation="true">` —
never a wrapper that holds a file input, checkbox, select or date input. bUnit
has no browser: pin the wrapper's `blazor:onclick:preventdefault` attribute in
markup, and verify live.

### A test that reads a sibling checkout is green on CI and red on the one machine that has it

*Symptom: three tests fail with "The package is already at specVersion 26"
after a content bump, and CI never noticed.* A test that `return`s when
`~/Projects/…/consultologist-workflows` is absent runs nowhere CI runs, so its
expectations rot silently until the content moves and the one developer with
the checkout sees red the suite never reported (#1229). What a test proves
must live on an in-repo fixture; if it truly needs the sibling's content, pin
the tag it expects (`git show <tag>:packages/<name>/manifest.json`) and fail
loudly when it is not there — never skip.

### `az functionapp show --query state` is null on Flex Consumption

*Symptom: `state`, `defaultHostName` and `availabilityState` all return
`None`.* The Flex Consumption shape does not populate them through those
JMESPath paths. Probe the app over HTTP instead — `GET /api/HttpProbe`
returns 204 — which is better evidence anyway.

### A specVersion 31 `manifest.json` doesn't fit the 5–30 manifest model

*Symptom: a `JsonException` (an endpoint answers 500, or a script says
"manifest.json does not parse") that names `$.inputs` and
`List<WorkflowInputSpec>`, on a package that validates.* At 31, `inputs` is an
object keyed by id. The 5–30 `WorkflowPackageManifest` expects a list, so
deserialising a 31 `manifest.json` straight into it throws. Three doors and two
scripts had this fault in area 19 (#1571). To read one member of a stored
manifest at any version, use `JsonDocument`, or read the version first with
`WorkflowPackageManifestJson.TryReadSpecVersion`. To read a 5–30 package, go
through `WorkflowPackageManifestJson.Read`, which refuses 31 with a sentence.

### An HTTP function whose route begins with `Admin` answers 404

*Symptom: a new endpoint answers 404 on the deployed app, with an empty body,
while `az functionapp function list` shows it and its tests pass.* The host
logs *"The 'X' function is in error: The specified route conflicts with one or
more built in routes"* at startup and never maps it. It reserves a route that
begins with `admin` (any case), even under the `api` prefix, although the docs
name only the root `/admin`. The drain, the bulk publish and the pin restore
shipped on `Admin/…` in v2026.12.1 and were dead until they moved to
`Operator/…`. `FunctionRegistrationTests.NoHttpRoute_BeginsWithAReservedSegment`
guards it; operator endpoints go under `Operator/`.
