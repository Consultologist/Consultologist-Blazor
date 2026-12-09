# Frameworks by repo

*Point-in-time, 2026-12-09.*

Every Consultologist repo with code is built on a framework. Most are Microsoft .NET 10 frameworks,
plus Astro for the marketing site. A framework here is anything that runs your code and decides when
to call it (hosting, UI, orchestration, test runners); [libraries-by-layer.md](libraries-by-layer.md)
covers the libraries, which your code calls.

## Frameworks by repo

| Repo | Framework | Where |
|---|---|---|
| **Consultologist-Blazor (the engine)** | **Blazor WebAssembly** (ASP.NET Core 10) | `src/Consultologist.Web`, `src/Consultologist.Admin`, `src/Consultologist.UI` |
| | **Fluent UI Blazor** 4.13.1 | The same three projects |
| | **Azure Functions, isolated worker** 2.51 | `src/Consultologist.Api` |
| | **Durable Functions (Durable Task)** 1.16.5 | `src/Consultologist.Api/Jobs` (5–30) and `src/Consultologist.Api/V31` (31) |
| | xUnit, bUnit, Playwright | `tests/` |
| **consultologist-copilot-agent** | **ASP.NET Core** (`Microsoft.NET.Sdk.Web`) | `src/Consultologist.CopilotAgent` |
| | **Microsoft 365 Agents SDK** 1.8.77 (`Microsoft.Agents.Hosting.AspNetCore`, `.Authentication.Msal`) | The same project: the bot host and Teams activity handling |
| | xUnit | `tests/` |
| **consultologist-zoom-app** (paused) | **ASP.NET Core** (`Microsoft.NET.Sdk.Web`) | `src/Consultologist.ZoomApp` |
| | **Microsoft.Identity.Web** 4.18 (Entra sign-in middleware) | The same project |
| | xUnit, with `Mvc.Testing` | `tests/` |
| **snomed-snowstorm-mcp** | **Azure Functions, isolated worker** + the **Functions MCP extension** 1.3.0 | The root project: the SNOMED terminology MCP server |
| **The marketing site** (consultologist.ai) | **Astro** 7 (+ RSS, sitemap, TypeScript checks) | The repo root |
| | **Azure Functions, isolated worker** (net9.0) | `api/`: the contact endpoint, through Azure Communication Email |
| **factoryctl** (Rust) | **clap** 4 (the command-line framework) | `Cargo.toml`, the CLI. The rest are libraries (serde, nix, regex…) |
| **fctest-sandbox** | xUnit, Playwright | `tests/` only; `src/Sandbox` has no framework |
| **consultologist-smart-panel** | **None.** Plain HTML and JS, with only the MSAL browser library (`@azure/msal-browser@5` from esm.sh) | `index.html`, `app.js`, `entra.js` |
| **consultologist-workflows**, **-package-format**, **-provenance** | **None.** Content and specs, with shell and Python scripts | GitHub Actions only (`validate.yml`, `publish.yml`) |
| **packages** (the apt repository), **vps-setup**, **fctest-content** | **None.** Shell scripts and config | `publish.yml` in packages |

Every repo with CI runs it on **GitHub Actions**. In the engine, the Static Web Apps and Function App
deploys come from it.

## What's custom

- **The engine's core, `Consultologist.PackageFormat`, uses no framework:** the format, resolver,
  compilers and the 31 scheduler (`PlanRunner`) are plain C#. The frameworks sit at the edges:
  hosting (Functions, ASP.NET Core), orchestration (Durable), UI (Blazor, Fluent) and bot hosting
  (Agents SDK).
- **The engine runs its own workflow language on top of Durable Functions.** Durable supplies
  durable execution, replay and timers. The meaning of loops, branches, gates and the record is
  custom. A workflow framework such as Microsoft Agent Framework or a Serverless Workflow runtime
  would compete with that layer, which is what #1391, #1422 and #1487 weigh.
