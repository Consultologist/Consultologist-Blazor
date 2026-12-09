# Frameworks by layer

*Point-in-time, 2026-12-09.*

The layer view of [libraries-by-layer.md](libraries-by-layer.md), with the frameworks in each layer
and what is custom code running inside them. A framework calls your code (hosting, UI,
orchestration, test runners); a library is called by it.

## 1. Front end: `Consultologist.Web`, `Consultologist.Admin`, `Consultologist.UI`

| Framework | What it runs |
|---|---|
| **Blazor WebAssembly** (ASP.NET Core 10) | Component rendering, routing, dependency injection, the app's startup |
| **Fluent UI Blazor** 4.13.1 | The component system and theme every page is built from |

**Custom code inside them:** the 10 pages, about 51 shared components (the Workflow Editor,
Consults, History and provenance), about 71 services (including the SSE client with resume), the JS
interop files and the PWA service worker.

## 2. The package format: `Consultologist.PackageFormat`

**No framework.** It's a plain C# class library, called by the front end and the engine. Scriban,
Corvus JSON Logic, Corvus JSON Schema and Markdig are libraries it calls.

**All of the language is custom:** the parser, resolver, type system, flags, compilers
(`resolve.json`, `lock.json`), the 31 scheduler (`PlanRunner`), the migration and the refusal
sentences.

## 3. The engine: `Consultologist.Api`

| Concern | Framework | Custom code inside it |
|---|---|---|
| Hosting and HTTP | **Azure Functions, isolated worker** 2.51 | Each HTTP function, with CORS applied by hand (`FunctionCors`), plus the `Operator/` routes and the timers |
| Orchestration | **Durable Functions** (Durable Task) 1.16.5 | The orchestrators (5–30 in `Jobs/`, 31 in `V31/`), activities, the job entity, the drain and hold, the record sealer. Durable supplies replay, durable timers and entities; the workflow semantics are custom |
| Model calls | none (Azure AI Projects and the OpenAI SDK are libraries) | `AgentSectionGenerator`, retries, `onInvalid`, bindings, attestation |
| Storage | none (Azure Tables and Blobs SDKs) | The event store and SSE resume, job index, record store, registry, retention, account store |
| Auth | none (IdentityModel and JWT are libraries) | Bearer validation, `AccountAuthorizer`, the Epic, Cerner and LinkedIn validators |
| Documents in, PDF out | none (PdfPig, OpenXml, AngleSharp, Document Intelligence, Speech, MigraDoc) | The extractors, the OCR gate, the Markdown-to-PDF walker |
| Email, payments, marketplace | none | `GraphMailClient` over raw HTTP, the Stripe webhook's HMAC check, Marketplace fulfilment |
| Telemetry | none (the App Insights SDK, hooked in through the Functions host) | Telemetry that records only lengths and hashes |
| Rate limiting | none | `AccountRateLimiter` |

## 4. Content and specs (`consultologist-workflows`, `-package-format`, `-provenance`, `-agents`)

**No framework.** These repos are data and specs, with shell and Python scripts run by GitHub
Actions (`validate.yml`, `publish.yml`). All of it is custom.

## 5. Tests, CI and tooling

| Framework | Where |
|---|---|
| **xUnit** (test runner) | Every test project |
| **bUnit** | Rendering tests of the components in `Web.Tests` and `Admin.Tests` |
| **Playwright** | End-to-end and accessibility tests in `Web.E2E.Tests` |
| **GitHub Actions** | Tests, the Function App deploys and the two Static Web Apps |

NSubstitute and coverlet are libraries. **Custom:** the golden tests, the conformance corpus,
`FunctionRegistrationTests`, the release-driven deploy and `scripts/`.

## Satellites

| Repo | Framework | Custom inside it |
|---|---|---|
| Copilot agent | **ASP.NET Core** + **Microsoft 365 Agents SDK** 1.8.77 | Intake, the engine client, the result messages (`ConsultOutcome`) |
| Zoom app (paused) | **ASP.NET Core** + **Microsoft.Identity.Web** | The panel, sign-in by page token, polling |
| SNOMED MCP server | **Azure Functions** + the **Functions MCP extension** | The MCP tools over Snowstorm, the attestation |
| Marketing site | **Astro** 7; `api/` on **Azure Functions** (net9.0) | Pages; the contact endpoint |
| Smart panel | none (plain JS + MSAL browser) | All of it |
| factoryctl | **clap** (Rust CLI) | All the commands |

## The pattern

| Layer | Framework | Custom share |
|---|---|---|
| Front end | Blazor WASM + Fluent UI | Every screen and service |
| Package format | **none** | 100%: the language and scheduler |
| Engine hosting | Azure Functions | The handlers, CORS, the routes |
| Engine orchestration | Durable Functions | Every workflow semantic and the record |
| Engine services | none | All the domain logic, over Azure SDK libraries |
| Content and specs | none | 100% |
| Tests and CI | xUnit, bUnit, Playwright, GitHub Actions | The tests and goldens themselves |

The frameworks sit only at the edges: rendering, hosting, durable execution and test running. The
core, from the format through the scheduler to the record, uses none. That makes it both the main
asset and the main maintenance cost, which is why #1487 and #1391 ask whether a workflow framework
should take over part of it.
