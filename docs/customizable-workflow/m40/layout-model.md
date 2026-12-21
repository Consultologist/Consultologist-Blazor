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
  **Decided since** (§ The converter, below): from the structured result.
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
  **Amended:** it goes to Content Understanding, not the layout model (§ The converter), and
  its characters are taken from its own text layer (`package-questions.md`, P22 and P23).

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

## The measuring half, step two: the service candidates (2026-12-01)

Run the same day with the owner's signed-in account. One analyzer was created and deleted
(below); nothing else was created in Azure.

**What was run.** Three fictional files with the same content: the DOCX of step one; a two-page
PDF written with MigraDoc 6.2.4, the engine's own PDF library, with a drawn bar chart and a
formula typed as text; and page one of that PDF as a 200 dpi grey image, turned 0.7 degrees,
blurred and speckled, standing for a scan.

| Resource (both Canada Central) | Kind | Layout model, API 2024-11-30, Markdown output | Content Understanding, API 2025-11-01 |
|---|---|---|---|
| `consult-docintel-cacentral` | Document Intelligence; keys disabled, so called with the account | answers | refused: "API … not matching any APIs in resource" |
| `consultologist-canada-central-re` | AI Services | answers, with the same bytes as the other resource | answers |

**Confirmed.** `prebuilt-layout` with Markdown output works in Canada Central at API 2024-11-30.
Content Understanding's `prebuilt-layout` is set to `tableFormat: html`, and a call cannot change
it: `markdown` needs an analyzer of our own created on the resource (below).

**Same bytes.** Each file was sent three times to each service (the DOCX twice to Content
Understanding), within one hour. Every repeat gave the same bytes. Over days or across a service
update: not checked.

| | Layout model's Markdown | Layout model's structured result | Content Understanding's Markdown |
|---|---|---|---|
| Headings, PDF | title and five of nine; three headings above tables were taken as captions, **two of them put on the wrong table**, and one became the figure's caption | the same five, as `sectionHeading` with no level | all nine, levels right |
| Headings, scan | as the PDF | as the PDF | all found, **levels wrong** (level 3 written as 5) |
| Headings, DOCX | all nine, one level down under the title | all nine | all nine; level 3 written as 4 |
| Lists, PDF and scan | **not lists:** each item is a paragraph starting with the marker read as text (`·`, `.`, `o`, `1\.`, `a.`); nesting is lost; stray checkbox marks in the PDF | the same paragraphs, with no list role | the same |
| Lists, DOCX | **markers lost:** plain paragraphs, bullets and numbers gone | the same | the same |
| Tables | HTML, spans right | cells with row and column spans, and header cells marked (PDF and scan) | HTML, spans right |
| Paragraphs and a list in a cell | joined into one line | one string | PDF: joined with `<br>`; DOCX: **joined with no space** ("cell.Cell bullet oneCell bullet two") |
| `Beta \| pipe` in a cell | kept | kept | PDF: **the pipe became a line break**; scan and DOCX: kept |
| Bold and italic | lost | lost | kept from the DOCX only |
| Link | lost | lost | kept from the PDF and the DOCX |
| Figure | PDF and scan: a `<figure>` with the chart's labels; DOCX: nothing | elements listed | image syntax, with the chart's labels or the picture's description as its text |
| Formula | PDF: read as text, **`√` as `V`**, superscript lost; DOCX: `BSA= H×W 3600` | the same | PDF: as the layout model; DOCX: LaTeX in `$…$` |
| Markdown's characters in text | `#` and `1.` at a line's start escaped; `*`, `_`, `[` not; a typed tag passed through | plain text, nothing escaped | the same as the layout model |
| Page header and number | HTML comments | paragraphs with a role | HTML comments, in a different spelling |
| Pages counted | PDF 2, scan 1, DOCX 1 | | not reported in the result |

**What it shows.**

- **No service writes a list.** For a PDF or a scan the markers arrive as text, so the engine's own
  step would have to recognise them and rebuild the nesting, which is a guess. For a DOCX the
  markers are gone, so nothing can rebuild them.
- **DOCX through a service fails the owner's rule,** on lists. With step one, own code is
  confirmed for DOCX.
- **The layout model's Markdown cannot be used as it is.** It attaches headings to the wrong
  tables as captions. Its structured result has the tables right but no heading levels.
- **Content Understanding reads the PDF's structure best** (every heading, the link, no wrong
  caption) but changed a cell's text and got the scan's heading levels wrong.
- **Text cannot be escaped after the service has written Markdown,** since a `*` the author typed
  and a `*` the service wrote look the same. Only the structured result gives plain text that the
  engine can escape itself.
- **Every candidate needs the engine's own table writer,** from HTML or from cells.
- **A digital PDF is still read by OCR for some characters:** the square root sign came back as
  `V`.

**Content Understanding with `tableFormat: markdown`.** With the owner's leave, one analyzer was
created on `consultologist-canada-central-re` (based on `prebuilt-document`, the layout settings,
`tableFormat: markdown`), used on the three files and deleted; a read after the delete answered
404. The PDF and the scan were each sent twice and gave the same bytes.

- **Every table is a pipe table.** A merged cell's text is **repeated in each position it
  covers:** `| North | Week 1 | 10 |` then `| North | Week 2 | 12 |`, and `Measurements` twice in
  the header. Each value stays under its own header, but the result no longer says the cells
  were merged, and a reader sees the text twice.
- **Blocks in a cell are still joined with `<br>` tags,** which the engine shows as the characters
  typed. From the DOCX they are still joined with no space.
- **The rest is as with HTML tables:** the same headings, the same lists as paragraphs, and the
  PDF's `|` in a cell still turned into a line break.
- The analyzer's record says `processingLocation: geography`. What that means for where the
  content is processed was not read.

So this setting removes the need for a table writer only by giving up merged cells, which the
owner ruled the engine keeps as grid tables.

**Still to do.** The prices, from the portal, and whether the output holds over days. One
fictional document was used, so real scans and Word files will show more.

## The converter, as decided after the measuring half (the owner, 2026-12-01)

A fourth thing was read from the replies already received: **Content Understanding's structured
result.** On the PDF it marked all nine headings (the layout model's marked five). It gives each
table's cells with row and column spans and header cells, keeps the lines inside a cell apart,
lists the links, and its text is plain. Each paragraph carries its position on the page, and the
left edge of a nested list item sits further right than its parent's (1.07 against 1.32 inches on
the PDF; 221 against 270 pixels on the scan).

- **DOCX:** the engine's own code, reading the file directly with the Open XML SDK.
- **PDF and scans:** Content Understanding on the AI Services resource in Canada Central, with the
  engine building the Markdown from the structured result. Its own Markdown is not used.
- **Lists from a PDF or a scan:** kept as read, one paragraph per item with the marker as text.
  The engine has no rule of its own that rebuilds them (below).
- **Checks for the converter slice:** the prices, the output over days, heading levels on scans.
  Levels are taken as the service gives them until then.

#1538 was closed with these decisions on 2026-12-01.

## Lists from a PDF or a scan: the routes read (2026-12-01)

**Decided by the owner:** the paragraphs are kept as read, with no engine rule. A packaged tool is
preferred over a custom one, and choosing one is #1565, in Milestone 42.

**A rule of the engine's own was possible and is not adopted.** Content Understanding gives each
paragraph its position, and a nested item's left edge sits further right (above). A marker
pattern plus that indent is how Apache PDFBox and the Rust library liteparse detect lists. Such a
rule adds structure the page did not state, so its result would be `computed`, after the
`extracted` text, not `extracted` alone (the owner's point).

**The routes,** read from vendor pages by two lookup agents; none was run.

| Route | What it gives for lists | Canadian processing | What it costs |
|---|---|---|---|
| Docling (IBM, MIT), self-hosted as `docling-serve` | items with the marker, a numbered flag and nesting; also tables and OCR for scans | wherever it is hosted | a Python container with machine-learning models to run and pin; same bytes on each run is not stated |
| liteparse | Markdown lists by marker and indent | in a container of our own | Rust with TypeScript and Python bindings; merged-cell tables and scans not confirmed |
| AWS Textract, layout feature | a `LAYOUT_LIST` block over its items; no numbered flag, no nesting | Canada (Central), per a 2023 announcement; price there not confirmed | a second cloud; nesting and kind still ours to work out |
| Google Document AI layout parser | numbered or bullet, nested entries | appears to be US and EU only; not confirmed | ruled out unless a Canadian region is confirmed |
| Mistral OCR 4, through Azure | a list block | no: a Canadian deployment may process in any Azure region | ruled out |
| A tagged PDF's own structure | real lists, as Word wrote them | in process | no permissive .NET library reads it: PdfPig 0.1.16 gives marked content only; iText 9 reads it but is AGPL or commercial |
| Apache PDFBox | none: its list patterns only help it split paragraphs | in a container (Java) | not a converter: no tables, no Markdown |
| A newer Azure version | none: Content Understanding's 2026-06-01 preview still has no list role | | |

- **Each tool reads the PDF itself, not Content Understanding's result.** None can add lists to
  that result without custom merging. So each is a candidate to be the whole PDF converter, and
  must pass the same test: headings, merged-cell tables, scans, the same bytes on each run.
- **Either container would run beside the engine** in a Canadian region, since the Function App
  runs .NET only.
- **Tags are often absent.** Word's "Save as PDF" writes them when its accessibility option is on;
  "Print to PDF" and LibreOffice's default export do not, and scans have none.
- **iText behind a separate AGPL service** is a common pattern and defensible, since two programs
  at arm's length over a network are generally separate works. iText's own terms dispute it. It
  would need a lawyer's opinion or a commercial licence, for a gain limited to tagged PDFs. This
  is not legal advice, and iText's terms were not re-read.
- **No NuGet package that detects lists from text and positions was found.**
- **Content Understanding has a processing-location setting.** Its 2026-06-01 preview defaults a
  call to `global`. On `consultologist-canada-central-re`, `prebuilt-layout` and
  `prebuilt-document` both say `processingLocation: geography`. Whether that means Canada for a
  Canada Central resource is not confirmed, and is a check for the converter slice.
- **The planning machine has no Docker, Python installer, Node or Java,** so Docling and liteparse
  were not run.

## To investigate (#1538): the measuring half

The reading half is above. The measuring half (calls to the service and throwaway scripts, on
fictional documents) waits for Milestone 40's building to start, as the first task of the converter
slice. **Since then:** both steps of the measuring half were run on 2026-12-01 (above). To the list below the reading half adds: one call to confirm `prebuilt-layout` with Markdown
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
