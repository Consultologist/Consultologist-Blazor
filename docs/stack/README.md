# The stack

What Consultologist is built on, as of 2026-12-09: the libraries and frameworks each layer uses, and
what is custom code. These pages are point-in-time; `Directory.Packages.props` and each repo's
project files are the source of truth for versions.

- [libraries-by-layer.md](libraries-by-layer.md) — the engine repo's stack, layer by layer: which
  libraries each layer uses, and what is custom
- [frameworks-by-repo.md](frameworks-by-repo.md) — the frameworks every Consultologist repo uses,
  and where
- [frameworks-by-layer.md](frameworks-by-layer.md) — the same layer view as the first page, with the
  frameworks at each layer and the custom code that runs inside them

A **framework** here is something that calls your code: hosting, UI, orchestration, test runners. A
**library** is something your code calls.
