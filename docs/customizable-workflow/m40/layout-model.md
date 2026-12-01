# Milestone 40: the layout model as the document-to-Markdown converter

What was found on 2026-11-27 about Azure Document Intelligence's layout model (`prebuilt-layout`),
which the inputs group chose for turning PDFs and scanned pages into Markdown
([`input-kinds.md`](input-kinds.md) § The converter). The investigation that follows from it is
[#1538](https://github.com/Consultologist/Consultologist-Blazor/issues/1538).

Everything here was read from documentation and project pages. Nothing was run.

## What was found

- **Its Markdown is not Markdig's.** At the current API version (2024-11-30) it writes tables as
  HTML tables, to keep merged cells, and writes page headers, footers, numbers and breaks as HTML
  comments. With raw HTML disabled, all of that would show as typed characters, so the converter
  cannot pass its output through.
- **It costs more.** Microsoft's Q&A answers put it at about US$10 for 1,000 pages against about
  US$1.50 for today's `prebuilt-read`, with the read included in the price. This is not confirmed
  on the pricing page or for the Canadian region.
- **It returns the same content as structured data.** Paragraphs carry roles (title, section
  heading, page header, footer), and tables carry cells with row and column spans, alongside the
  Markdown.
- **It reads DOCX too,** extracting the embedded text as it is; embedded images are not supported.
- **Not confirmed:** that Markdown output is available in the Canadian region the engine uses.

## Sources

| Fact | Source |
|---|---|
| Markdown output with `outputContentFormat=markdown`; tables as HTML tables at 2024-11-30; paragraph roles; table cells with spans; DOCX read as embedded text | [What is the Document Intelligence layout model?](https://learn.microsoft.com/azure/ai-services/document-intelligence/prebuilt/layout?view=doc-intel-4.0.0) |
| Page headers, footers, numbers and breaks as HTML comments | [Understanding Document Intelligence Layout API Markdown output format](https://learn.microsoft.com/azure/ai-services/document-intelligence/concept/markdown-elements?view=doc-intel-4.0.0) |
| About US$10 against US$1.50 for 1,000 pages, the read included | Microsoft Q&A answers [1896086](https://learn.microsoft.com/answers/a/1896086) and [12439288](https://learn.microsoft.com/answers/a/12439288) |
| Limits: 2,000 pages and 500 MB for a PDF on the paid tier; a password-locked PDF must be unlocked first | the layout model page, § Input requirements |
| The engine calls `prebuilt-read` through `Azure.AI.DocumentIntelligence` 1.0.0 | `AzureDocumentIntelligenceOcr.cs` and `Directory.Packages.props` on `m39-build` at `94b66aec` |

## What the owner has decided around it

- **The service, or an off-the-shelf component, is preferred over custom code.** Whether the
  Markdown is built from the service's Markdown or from its structured result is not decided; #1538
  finds the smallest step between the service's output and the engine's Markdown.
- **A table with no spans is written as a pipe table, and one with spans as a grid table,** for DOCX
  and PDF alike. Grid tables are not in 31's pipeline (Milestone 39, area 13), and the next
  spec version adds them (settled 2026-11-30).
- **Page headers, footers and page numbers are dropped** from the Markdown, and page breaks too. The
  extraction's record row says how many were dropped.
- **The higher price is accepted.** A `plaintext` extraction keeps using `prebuilt-read`, so an
  author who does not need structure does not pay for it.
- **Content Understanding in Canada Central is accepted as a candidate to measure** (2026-11-30).
  It is the only service option that may give Markdown tables without a step of the engine's own.
- **A figure is written as a Markdig figure block** (2026-11-30): the text detected inside it in
  the block, and its caption as the block's caption, so a reader can tell chart labels from body
  text. The figures extension is in 31's pipeline and both surfaces draw it. The picture itself is
  not carried; that waits for images in deliverables (#1430).
- **A formula is kept as the characters written** (2026-11-30). If a later spec version adds
  mathematics to the pipeline (tied to #1540), drawing it is a new converter version, and showing
  the characters should stay a choice: the LaTeX is the OCR model's reading of an image.
- **Figures and formulas are counted on the extraction row,** like dropped headers.
- **A PDF with a text layer** goes to the layout model for `markdown_block`, since its text layer
  has no headings or tables to read; for `plaintext` it is parsed locally, as today.

## The reading half (2026-11-30)

Read from documentation and project pages only. Nothing was run. "Not confirmed" means no primary
source was found, not that the answer is no.

### The layout model (Document Intelligence 4.0, API 2024-11-30)

- **No option writes Markdown tables.** Tables are HTML at this version, with `rowspan`, `colspan`
  and a `<caption>`. A table's footnote follows as an ordinary paragraph.
- **More than tables is not plain Markdown.** Figures are wrapped in `<figure>` and `<figcaption>`
  tags; formulas are written as `$…$` and `$$…$$`; barcodes as images; selection marks as ☒ and ☐.
- **Lines inside a paragraph are kept as single line endings,** which the engine's Markdown reads
  as spaces.
- **Lists are not among the documented elements.** How a bulleted or numbered list comes out is
  not confirmed.
- **A DOCX is billed by characters:** each 3,000 characters is one page. Embedded images are not
  read. Page-header and page-footer roles are detected in DOCX; page numbers are not.
- **The price is still not confirmed on the pricing page,** whose figures did not load. Microsoft's
  Q&A answers say about US$10 for 1,000 pages for layout against about US$1.50 for read, with one
  answer giving US$1.50 for layout. Nothing found is specific to a Canadian region.
- **The region is not confirmed either, but the API version is already in use.** The engine's SDK
  (1.0.0) defaults to 2024-11-30 and calls `prebuilt-read` on a Canadian resource today. The
  documentation limits only the preview versions to three regions and says nothing for the GA
  version. Whether `prebuilt-layout` with Markdown output answers on that resource needs one call.
- **Nothing is said about the same file giving the same output over time.** A layout container
  for 4.0 exists (April 2025), which would pin the model by its image tag; its price and hosting
  were not read.

### Content Understanding, the newer service

Microsoft is bringing Document Intelligence and Content Understanding together in Foundry. It has
its own `prebuilt-layout` analyzer, and three things differ:

- **It has a `tableFormat` setting,** `html` (the default) or `markdown`. The documentation
  recommends `markdown` for "simple tables"; what it does with merged cells is not confirmed.
- **It is offered in Canada Central,** not Canada East, and data at rest stays in the chosen
  region. The engine's speech resource is already in Canada Central.
- **A DOCX is counted by its own pages,** and `.doc` is accepted too.

Also: content-extraction analyzers such as `prebuilt-layout` use no language model. The pricing
explainer's worked example uses US$5 for 1,000 pages of content extraction; the pricing page's own
figures did not load. Page headers, footers, numbers and breaks are still HTML comments. Detected
hyperlinks are written as Markdown links. Annotations (highlights, comments) can be left out with
`annotationFormat: none`.

### Libraries

| Component | Licence | Runs | What was found |
|---|---|---|---|
| Mammoth for .NET 1.13.0 | BSD-2-Clause | in process | DOCX to HTML only. Its author deprecates Markdown output in the Python version and recommends HTML followed by a separate converter. Merged cells: not confirmed. |
| DocSharp.Docx 0.21.0 | MIT | in process, on the Open XML SDK | DOCX to Markdown. Tables keep "only basic cell content"; most list formatting is lost; merged cells: not confirmed. |
| MarkItDown (Microsoft) | MIT | Python | Mammoth to HTML, then its own HTML-to-Markdown step. Needs a second runtime. |
| Pandoc | not read | an external binary | Reads DOCX, accepting tracked changes by default and dropping comments. Its grid tables can span rows and columns; how its writer handles a spanned table: not confirmed. |
| Aspose.Words | commercial, from about US$1,175 | in process | Its Markdown output was not confirmed. |
| ReverseMarkdown 6.3.1 | MIT | in process | HTML to Markdown. Header column spans are handled; body-cell spans: not confirmed. Its defaults pass unknown tags and lists in cells through as raw HTML, so it would need configuring. |
| Html2Markdown 8.1.2 | Apache-2.0 | in process | HTML to pipe tables when asked. A spanned position becomes an empty cell. A cell with several lines leaves the whole table as raw HTML. |
| Markdig 0.41.3 | BSD-2-Clause | in process | Has a `NormalizeTableRenderer`; whether it writes grid tables or spans: not confirmed. |

- **No .NET library was found that writes grid tables.** Pandoc is the only candidate, and its
  behaviour on spans is not confirmed.
- **No library states that its output is the same bytes on every run.**

### What this means for the decisions

- **The grid-table half has no off-the-shelf writer in .NET,** as far as was found. Writing a
  merged-cell table as a grid table is likely a small piece of the engine's own code whichever
  source the table comes from: the layout model's structured cells, its HTML, or a DOCX.
- **For DOCX, no in-process library clearly keeps tables and lists.** The candidates to measure
  are the layout service, DocSharp, Mammoth followed by an HTML step, and own code on the Open XML
  SDK.
- **Content Understanding is a third candidate for PDF and scans,** beside the layout model's
  Markdown and its structured result. It moves the resource to Canada Central.
- **Figures and formulas needed a rule** like the one for page headers: the layout model writes
  HTML tags for one and `$` syntax for the other. The owner gave both the same day (above).

### Sources for the reading half

| Fact | Source |
|---|---|
| The layout model's Markdown elements | [Markdown output format](https://learn.microsoft.com/azure/ai-services/document-intelligence/concept/markdown-elements?view=doc-intel-4.0.0) |
| Page units by file type; roles by file type | [the layout model](https://learn.microsoft.com/azure/ai-services/document-intelligence/prebuilt/layout?view=doc-intel-4.0.0) |
| Preview versions limited to three regions; the 4.0 layout container | [What's new in Document Intelligence](https://learn.microsoft.com/azure/ai-services/document-intelligence/whats-new?view=doc-intel-4.0.0) |
| `tableFormat` | [Content Understanding analyzer reference](https://learn.microsoft.com/azure/ai-services/content-understanding/concepts/analyzer-reference) |
| Content Understanding's Markdown | [Document analysis: Markdown representation](https://learn.microsoft.com/azure/ai-services/content-understanding/document/markdown) |
| Its regions | [Region and language support](https://learn.microsoft.com/azure/ai-services/content-understanding/language-region-support) |
| Its page counting and file types | [Service quotas and limits](https://learn.microsoft.com/azure/ai-services/content-understanding/service-limits) |
| Its pricing example | [Pricing explainer](https://learn.microsoft.com/azure/ai-services/content-understanding/pricing-explainer) |
| The engine's OCR resource and region rule | `docs/CONFIGURATION.md` on `m39-build`, § OCR for image-only PDFs |
| The libraries | each project's repository and NuGet page: [Mammoth](https://github.com/mwilliamson/dotnet-mammoth), [DocSharp](https://github.com/manfromarce/DocSharp), [MarkItDown](https://github.com/microsoft/markitdown), [Pandoc](https://pandoc.org/MANUAL.html), [ReverseMarkdown](https://github.com/mysticmind/reversemarkdown-net), [Html2Markdown](https://github.com/baynezy/Html2Markdown), [Markdig](https://github.com/xoofx/markdig) |

## The measuring half, step one: the DOCX libraries (2026-12-01)

Run on the planning machine as throwaway scripts outside the repository, by the owner's exception
of 2026-12-01. Step two, the service candidates, waits for an Azure sign-in.

**What was run.** One fictional DOCX, written by hand as WordprocessingML so its bytes are fixed
(not saved by Word). It holds a title, three heading levels, bullet and numbered lists with a
nested level, a simple table, a table with a column span and a row span, a table whose cell holds
two paragraphs and a list, a link, a footnote, a picture with a caption, an equation, a soft line
break, a page header, and text using Markdown's characters. A second copy adds paragraphs that
start with `#`, `1.`, `-` and a typed tag. Each output was parsed with 31's thirteen extensions
plus grid tables, raw HTML disabled. Versions: DocSharp.Docx 0.21.0, Mammoth 1.13.0,
ReverseMarkdown 6.3.1, Html2Markdown 8.1.2.24, Markdig 0.41.3, on .NET 10.

| | DocSharp | Mammoth, then ReverseMarkdown | Mammoth, then Html2Markdown |
|---|---|---|---|
| Same bytes, five conversions in one process and two separate processes | yes | yes | yes |
| Headings | kept; the title also becomes a level 1 | kept; the title is a plain paragraph | as ReverseMarkdown |
| Lists, with nesting | kept; every numbered item is written `1.` | kept, numbered 1, 2, 3 | kept |
| Simple table | a pipe table | a pipe table | left as HTML |
| Merged cells | spans dropped without a mark; each value stays in its column | **values move:** the row under a row span shifts one column left, and a spanned header is written twice | left as HTML |
| Paragraphs and a list in a cell | `<br />` tags, and the list as text | `<br>` tags and an HTML `<ul>` | left as HTML |
| Markdown's characters in text | escaped, but for a paragraph starting `1.`, which becomes a list | **not escaped at a line's start:** `# …` becomes a heading, `1. …` and `- …` become lists | not checked |
| Soft line break | a `<br>` tag | a hard break | not checked |
| Footnote | plain `[2]` text, not a footnote | a numbered list at the end with a back link | not checked |
| Picture | dropped, with its description | written as an image with the bytes inline | as ReverseMarkdown |
| Caption | a plain paragraph | a plain paragraph | a plain paragraph |
| Equation | **dropped** | **dropped** (Mammoth's HTML has none) | dropped |
| Page header | **written at the top of the body** | left out | left out |

ReverseMarkdown gave the same bytes with its defaults and with unknown tags set to bypass.

**What it shows.**

- **Both libraries give the same bytes on each run.** That half of the owner's rule is met. It was
  not checked across machines or library versions.
- **Neither keeps tables.** DocSharp loses spans silently. ReverseMarkdown puts values under the
  wrong headers, which is worse than losing them. Neither writes a grid table, and both write
  HTML tags for blocks in a cell, which the engine shows as the characters typed.
- **Neither keeps a formula as the characters written,** the owner's rule of 2026-11-30.
- **ReverseMarkdown is unsafe on text:** a paragraph the author typed as `# note` comes out as a
  heading.
- **Html2Markdown is out:** it left every table as HTML, the simple one included.
- **Mammoth's HTML, before any Markdown step, is faithful.** It keeps headings, nested lists, both
  spans, the blocks in a cell and the picture's description, and leaves the page header out. It
  loses only the equation, and writes the title as a paragraph (its style map can change that).

**What this means for the DOCX choice.** By the owner's rule, own code is chosen, since neither
off-the-shelf route keeps tables. There are two shapes of own code to choose between, and step two
bears on the choice:

- **Own code from the DOCX,** on the Open XML SDK: reads everything, the equation included.
- **Mammoth to HTML, then own code from HTML to Markdown.** The layout service also writes its
  tables as HTML, so one HTML-table-to-grid-table writer could serve DOCX, PDF and scans. The
  equation needs a separate read of the DOCX.

**Limits of this step.** One hand-written file. A file saved by Word has more in it: tracked
changes, text boxes, content controls, lists numbered through styles, nested tables. Those are for
the converter slice's fixtures.

## To investigate (#1538): the measuring half

The reading half is above. The measuring half (calls to the service and throwaway scripts, on
fictional documents) waits for Milestone 40's building to start, as the first task of the converter
slice. To the list below the reading half adds: one call to confirm `prebuilt-layout` with Markdown
output in the Canadian region; Content Understanding's `tableFormat: markdown` on merged cells; how
each service writes lists; and the prices, read from the portal.

- The smallest step from the service's output to the engine's Markdown: its Markdown with the HTML
  tables rewritten and the comments removed, by an off-the-shelf library if one keeps spans; or
  Markdown built from the structured result. Measured on fictional documents.
- Whether an option or an API version writes Markdown tables in place of HTML ones.
- DOCX: through the layout model as well, through an off-the-shelf library, or the engine's own
  deterministic code. Own code is chosen only if neither of the others keeps headings, lists and
  tables or gives the same bytes on each run.
- The price on the pricing page for the engine's region, and how a DOCX's pages are counted.
- Markdown output and API version 2024-11-30 in the Canadian region.
- Whether the same file gives the same output over time, since the output is hashed.
