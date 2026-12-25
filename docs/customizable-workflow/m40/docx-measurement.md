# What the converter's service returns for each element of a Word file

**Date: 2026-12-25.** Measured for E18 (`design-32/10-open-and-unmeasured.md`), on the
owner's word, through a subagent. One fictional Word file holding each element was sent twice
to each service. Nothing here is a ruling.

## What this does and does not show

At 32 a Word file does not go to the service: the engine reads it with the Open XML SDK
(`design-32/02-formats-and-inputs.md`, § 3.1). So this is not the converter's output for a
Word file. It shows what the service would do with each element, as a comparison for E18's
choices, and it measures again the ground for own code: the service keeps no list of a Word
file, and writes its table as HTML, which the pipeline shows as typed characters.

## Setup

- **The file** is `elements.docx`, 8,247 bytes, an invented clinic letter. It was built by
  hand as a zip, since the planning machine has no Word library. Every XML part parses.
  **Not checked: that Word itself opens it.** Both services took it with no warning.
- **Content Understanding** `prebuilt-layout`, API 2025-11-01,
  `processingLocation=geography` (the converter's service): two runs, the same Markdown and
  the same structured result, 1,501 characters.
- **Document Intelligence** `prebuilt-layout`, API 2024-11-30, Markdown, for comparison: two
  runs, the same result, 1,355 characters.
- **Line endings:** `\n` only in both.
- **Files:** `/home/factory/Projects/M40/scratch-docx/`, outside the repository
  (`make_docx.py`, `send.py`, `elements.docx`, `cu-1.md`, `cu-1.json`, `di-1.md`,
  `di-1.json` and the second runs).

## Element by element

| In the file | Content Understanding's Markdown | Document Intelligence, where it differs |
|---|---|---|
| Heading 1, heading 2 | `# …`, `## …` | |
| Bold, italic | plain words, no `**` or `*` | |
| Underline | **the word is taken out of its sentence:** it is a paragraph of its own before it, and the sentence ends "and this is ." | the word stays in place, unmarked |
| Hyperlink | `[the Example Clinic site](https://clinic.example/directions)` | the link's text only; the address is nowhere |
| Footnote | the mark is dropped; the note's text is a paragraph of its own straight after, with no number | the same; its JSON gives the paragraph the role `footnote` |
| Endnote | as the footnote: straight after its paragraph, not at the end | |
| Bulleted list | plain paragraphs, no `-` | |
| Numbered list | plain paragraphs, no numbers | |
| Table | an HTML `<table>` with `<td>` cells and no `<th>` | |
| Inline picture with alt text | `![the alt text](figures/1.1)`; the words drawn in the picture are not read | nothing at all |
| Text box | its sentence, inline at the box's place, once | |
| Tracked insertion | the inserted text, unmarked | |
| Tracked deletion | **the deleted text does not appear,** in the Markdown or the JSON | |
| Comment | the anchor's text unmarked; the comment's text is the document's last paragraph, after the footer, with no author | the comment's text is nowhere |
| Header | `<!-- PageHeader: … -->` at the top | `<!-- PageHeader="…" -->` |
| Footer with a page number | `<!-- PageFooter: … page 1 -->` once, near the end | its own syntax |
| Equation, x = (a+b)/2 | LaTeX, inline: `$x = \frac{a + b}{2}$` | the characters `x= a+b 2`; the fraction is lost |
| Line break inside a paragraph | one `\n` inside the paragraph | a blank line: two paragraphs |
| Page break | nothing; the result says one page | |

**Beyond the Markdown,** Content Understanding's structured result for a Word file holds
only the Markdown, the kind, page numbers, the analyzer's id, the media type and a path: no
list of links, figures or footnotes. `figures/1.1` points at nothing that came back.

## Not made, not checked

- Whether the underline result is the service's behaviour or an effect of the hand-built
  file. The link's own run is underlined too and stayed in place.
- A floating picture or text box; strikethrough, highlight; nested lists; merged cells; a
  table's header row; a picture with no alt text; an equation on its own line; a tracked
  change of format; a reply to a comment.
- One file, one day, two runs each.
