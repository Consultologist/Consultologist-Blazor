# Libraries by layer

*Point-in-time, 2026-12-09. Versions are from `Directory.Packages.props`.*

Everything is .NET 10 and C#. The browser apps are Blazor WebAssembly on Azure Static Web Apps, and
the engine runs as Azure Functions (isolated worker) with Durable Functions on Flex Consumption. All
data lives in Azure Storage tables and blobs, and models are reached through Azure AI Foundry. The
general pattern: libraries supply plumbing (UI kit, auth, Azure clients, parsers, the template and
JSON engines), and nearly all of the domain is custom code.

## 1. Front end: `Consultologist.Web`, `Consultologist.Admin`, and the shared `Consultologist.UI` component library

| Library | What it does |
|---|---|
| Blazor WebAssembly 10 (`Microsoft.AspNetCore.Components.*`) | Framework, routing, rendering |
| `Microsoft.Authentication.WebAssembly.Msal` 10 | Microsoft Entra sign-in in the browser |
| `Microsoft.FluentUI.AspNetCore.Components` (+ Icons) 4.13.1 | All UI controls and the theme |
| `Microsoft.Extensions.Http` | HttpClient factory |
| Markdig 0.41.3 (through PackageFormat) | Markdown preview in the Editor |
| `mermaid.min.js` (copied into `wwwroot/lib`) | The DAG diagram |

**Custom:**

- **Pages and components:** 10 pages and about 51 shared components, including the Workflow Editor,
  the Consults setup and result pages, History and provenance, `OneShotSelect`, and the
  label-activation wrapper.
- **About 71 services**, including the SSE client with resume (`AIEndpointService` reads
  `text/event-stream` and sends `Last-Event-ID`).
- **Small JS interop files:** Mermaid, downloads, focus, fragment scroll, app update.
- **The PWA service worker.**
- **The client-side package validation,** which runs the shared PackageFormat library in the
  browser.

## 2. The package format: `Consultologist.PackageFormat` (shared by Web and Api)

| Library | What it does |
|---|---|
| Scriban 7.2.5, pinned exactly | The template engine behind bodies, prompts and conditions |
| `Corvus.Text.Json.JsonLogic` 5.8.12 | JSON Logic evaluation at 31 |
| `Corvus.Text.Json.Validator` 5.8.12 | JSON Schema validation of values against formats |
| Markdig | Markdown parsing, and the conversion to plain text |
| .NET `Regex` (NonBacktracking) | `matches` and package tests |

**Custom.** This is the largest custom layer, about 190 files under `V31/` plus the 5–30 code:

- **The format itself:** the source parser (folders, `index.json`, front matter), id and scope
  resolution, the type system (`FormatTypes`, `TypeRegistry`, type equality and full equality), and
  the derived flags (reproducible, model-derived, run-dependent, profile-carrying).
- **The custom JSON Logic layer on top of Corvus:** the operations and functions (`has_word`,
  `terms_subset`, `all_pass`, dates…), and the type checker, printer and canonical form.
- **The Scriban dialect:** what's allowed and refused, read extraction, macros, snippets, parts, run
  spots (36 files in `Templates/`).
- **The compilers:** `resolve.json`, `lock.json`, and the publish report and notes.
- **`PlanRunner`, the scheduler for 31:** loops, while, if/case, calls, gates, and the record rows.
- **The 30 → 31 migration** and the earlier version raises, the diagram generator, and the test
  harness.
- **Every refusal sentence.**

Only Scriban, JSON Logic, JSON Schema and Markdown are borrowed, and each sits behind its own
interface. Swapping the two Corvus libraries for json-everything is #1458 and #1459.

## 3. The engine: `Consultologist.Api`

| Concern | Library | Custom on top |
|---|---|---|
| Hosting | `Microsoft.Azure.Functions.Worker` 2.51 + Sdk, Http.AspNetCore, Timer | `FunctionCors` applied to each function by hand, and the `Operator/` routes |
| Orchestration | `Extensions.DurableTask` 1.16.5 | The orchestrators (5–30 in `Jobs/`, 31 in `V31/`), activities, the job entity, the drain and hold, the record sealer |
| Model calls | `Azure.AI.Projects` 2.0.1, `.Agents`, `Azure.AI.Extensions.OpenAI` (OpenAI SDK) | `AgentSectionGenerator`, retry and `onInvalid`, the agent bindings and attestation (YAML parsed with YamlDotNet) |
| Storage | `Azure.Data.Tables` 12.11, `Azure.Storage.Blobs` 12.26 | Event store with SSE resume, job index, record rows and blobs, the package registry, text retention, account store |
| Identity to Azure | `Azure.Identity` (DefaultAzureCredential, user-assigned managed identity) | none; no keys anywhere |
| User auth | `Microsoft.IdentityModel.Protocols.OpenIdConnect` 8.15, `System.IdentityModel.Tokens.Jwt` | `BearerTokenValidator`, `AccountAuthorizer`, `AccountStore`; the Epic, Cerner and LinkedIn id-token validators |
| Document input | PdfPig (PDF), `DocumentFormat.OpenXml` (DOCX), AngleSharp (HTML), `Azure.AI.DocumentIntelligence` (OCR), `Azure.AI.Speech.Transcription` | The extractors and the OCR confidence gate |
| PDF output | PDFsharp-MigraDoc 6.2.4 | The Markdown-to-MigraDoc walker in `ConsultDocumentPdf` (replacing it is #1540) and the embedded fonts |
| Email | none: plain HttpClient to Microsoft Graph | `GraphMailClient`, intake claims, replies |
| Payments and marketplace | none | Stripe checkout and webhook (custom HMAC check in `StripeSignatureValidator`), Marketplace fulfilment |
| Telemetry | `Microsoft.ApplicationInsights.WorkerService` + Functions integration | Telemetry that records lengths and hashes only, never clinical text |
| Rate limiting | none | `AccountRateLimiter` |

## 4. Content and protocol specs (separate repos, as submodules under `external/`)

- **`consultologist-package-format`:** the format spec, the JSON Schemas and the conformance
  vectors.
- **`consultologist-agents`:** agent definitions and bindings.
- **`consultologist-provenance`:** the provenance spec.
- **`consultologist-workflows`:** the packages, published by CI with OIDC to a blob registry.

All four are authored by the project: they are data and specs, not libraries.

## 5. Tests, CI and tooling

- **Libraries:** xUnit 2.9.3, NSubstitute 5.3, bUnit 2.8.6, Playwright (end-to-end and
  accessibility), coverlet.
- **CI:** GitHub Actions for tests, Function App deploys (prod and dev) and the two Static Web Apps.
- **Custom:** the golden tests and conformance corpus, `FunctionRegistrationTests`, the
  release-driven deploy, and the scripts under `scripts/`.

## Satellites (separate repos)

The Copilot agent is .NET 10 on App Service with the `Microsoft.Agents.*` SDK 1.8.77. The Zoom app
is paused. Both talk to the engine only through its public HTTP API.

## Where the line falls

| Layer | Bought | Built |
|---|---|---|
| UI | Framework, component kit, sign-in, diagram rendering | Every page, the Editor, the SSE client |
| Format | Template engine, JSON Logic, JSON Schema, Markdown | Language, types, resolver, compilers, scheduler, migration, sentences |
| Engine | Hosting, durable orchestration, Azure clients, file parsers, PDF layout, JWT handling | Pipeline, record, auth model, registry, delivery, rate limiting |
| Platform | All Azure services | Settings and topology only |

The custom share is largest in the package format and the engine's run and record logic. That's
the part #1487 (weighing a standard against our own engine) and #1391 and #1422 (workflow standards
and the Serverless Workflow export) are about. A standard workflow language or engine would replace
part of the 31 scheduler and resolver. It wouldn't replace the type system, the flags or the
record, which no standard offers.
