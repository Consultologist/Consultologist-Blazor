# Markdig, Scriban and Mermaid on `\r\n` text

**Date: 2026-12-25.** Measured on the owner's word, for the line-ending plan
(`plan-03-line-endings.md`, "Not verified while planning"). Each library was given the same
text twice, once with `\n` and once with `\r\n`, and the two results were compared. Nothing
here is a ruling. All inputs are the repository's fictional fixtures and goldens, or written
for the test.

## Result

| Library | Version | Inputs | Result |
|---|---|---|---|
| Markdig | 0.41.3 | 615 texts: the 356 `.md` files of the 25 fixtures, the files of `tests/V31Templates/Golden`, and one hand-written document using every extension of the 31 pipeline | **The same for all 615.** The HTML is equal once the `\r\n` run's own line ends are read as `\n`; the parsed tree is equal node for node, soft and hard breaks and code lines included; the plain text is equal. The HTML of the `\r\n` run holds no `\r`: Markdig writes `\n` in its output whatever the input |
| Scriban | 7.2.5 | 19 hand-written templates: `~` and `-` on either side, `for`, `if`, `capture`, a statement over several lines, a comment, a raw block, no final line end, indented tags | **18 the same:** the `\r\n` template's output is the `\n` output with each break as `\r\n`, and no lone `\n` or `\r`. `~` and `-` treat `\r\n` as one line end |
| Scriban | 7.2.5 | the one other template: a string literal with a `\n` escape (`"a\nb"`, `array.join "\n\n---\n\n"`) | **Differs, as expected:** the escape is data and stays `\n`, so the output holds lone `\n`. This is the case R198 and R351 refuse at publish and step 59a rewrites |
| Scriban | 7.2.5 | the 278 fixture files that hold a tag, parsed and rendered with an empty, lenient context | **The same for all 278:** the same parse messages, and the same output |
| Mermaid | 12.3.0, the Web's own `lib/mermaid.min.js`, set up as `mermaid-interop.js` does (ELK, strict) | the 7 diagrams of `tests/V31Diagram/Golden`, in headless Chromium | **All 7 draw from `\r\n` text,** with no error, the same counts of boxes, edges and groups, and the same label texts as from `\n`. The SVG holds no `\r` |

## What this does not show

- **Markdig:** the pipeline was built in the test from the same calls as
  `ConsultMarkdown.Pipeline31`, without the repository's own `ConsultLinkSchemes` extension.
  The PDF and Word writers, which walk Markdig's tree, were not run; an equal tree is the
  reason to expect them equal.
- **Scriban:** 31's own context (`ComposeContext`, which overrides how text is written), its
  renderers and its dialect rules were not run. The fixture files were rendered with no
  values, so most branches and loops were not entered.
- **Mermaid:** the SVG is not the same byte for byte, but it is not the same for two runs of
  one `\n` text either, so bytes cannot be compared. Positions were not compared. One browser.
- Durable's history and Table Storage on `\r\n`: not tested; they need Azure.

## Files

`/home/factory/Projects/M40/scratch-lineendings/`, outside the repository: `net/Program.cs`
and `net/hand.md` (Markdig and Scriban), `mermaid/page.html` and `mermaid/page2.html` (the
second adds a control run).
