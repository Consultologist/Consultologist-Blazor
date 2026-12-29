# A PDF's text layer against the converter's service

**Date: 2026-12-25.** The measurement of N13 (`design-32/10-open-and-unmeasured.md`), ordered
by the owner and run through a subagent. Nothing here is a ruling.

## What was tested

By P23 a PDF with a text layer takes its structure from the service and its characters from
its own text layer, matched by position. By P22 the engine counts how many characters differ
(`textLayerDiffers`, R181). Not measured before: whether the matching works, and how often
the two texts differ.

## Setup

- **Eight fictional PDFs,** nine pages, 947 words, invented clinic text, made with PDFsharp
  6.2.4 (the engine's own library) with one embedded font.
- **The text layer** was read with PdfPig 0.1.15, the engine's library at its pinned version,
  as words with their boxes.
- **The service:** Content Understanding `prebuilt-layout`, API 2025-11-01,
  `processingLocation=geography`. One run each. For a PDF its result holds words, lines and
  formulas with polygons, paragraphs with a role and a polygon, and tables whose cells have
  polygons.
- **The matching rule:** a text-layer word belongs to the service element whose box holds the
  word's centre.
- **Files:** `/home/factory/Projects/M40/scratch-textlayer/`, outside the repository
  (`tool/Program.cs`, `send.py`, `compare.py`, and `pdf/` with each file's results).

## Counts

| File | Case | Words | In one paragraph | In one line | Paragraphs with the same text | Words that differ |
|---|---|---|---|---|---|---|
| 01 | prose, a large heading | 95 | 95 | 95 | 5 of 5 | 0 |
| 02 | ligatures, quotes, dashes | 51 | 51 | 51 | 0 of 2 | 17 |
| 03 | words broken across lines | 42 | 42 | 42 | 2 of 2 | 0 |
| 04 | two columns | 84 | 84 | 84 | 3 of 3 | 0 |
| 05 | a ruled table | 50 | 50 | 50 | 18 of 22 | 4 |
| 06 | symbols, accents, bullets | 110 | 110 | 110 | 4 of 10 | 14 |
| 07 | two pages, header, footer | 446 | 446 | 446 | 13 of 15 | 4 |
| 08 | a side note, an unruled table | 69 | 69 | 69 | 9 of 10 | 3 |
| All | | 947 | 947 | 947 | 54 of 69 | 42 |

- **Every word fell in exactly one paragraph box and one line box.** At the grain of single
  words, 937 matched one service word; the other 10 sit in three regions the service turned
  into formulas, which hold no words.
- **About 98 of 5,334 characters differ,** by a diff-based estimate.

## How the service's text differs from the text layer

| Kind | Count | Example, text layer to service |
|---|---|---|
| dash or hyphen | 11 | `3–5` to `3-5` |
| ligature | 10 | `Ofﬁce` to `Office` |
| quote | 3 | `“It` to `"It` |
| ellipsis | 1 | `differs…` to `differs...` |
| superscript, subscript, fraction | 3 | `m²` to `m2`; `B₁₂` to `B12`; `½` to `1/2` |
| spacing | 1 | `Reference` with a raised `1` to `Reference1` |
| another character | 13 | below |

- **Three misreadings change the meaning:** `± 1` came back as `\neq 1` inside a formula;
  `HbA1c` as `HbAlc`; `µg` as `ug`.
- **Three stretches became formulas** (`≥ 100`, `≤ 50`, `12 × 9 mm ± 1`): LaTeX in the
  service's Markdown, where the text layer has the right characters.
- **Bullets and middle dots** came back as full stops (two of three, and four of four).
- **Read rightly:** every accented letter, `°C`, `√16`, `≠`, `%`.

## Where the simple rule was not enough

- **Order inside a paragraph.** Ordering words by baseline, then left to right, put a raised
  footnote mark before its word. Ordering by the service's line, then left to right, gave
  every one of the 69 paragraphs its words in the right order.
- **Joining.** One space between words gives `Reference 1` where the page shows
  `Reference1`. The service has it as one word.
- **Formulas.** The service's formula regions hold no words; its LaTeX is its own reading.
- **A word broken at a line's end** stays broken on both sides: `esomep- razole`.

## The structure the service gave

Two columns read left then right. Header, footer and page number given their roles on both
pages. Headings marked. Bullets and numbers as plain paragraphs, no list. The ruled table
right, with its empty cell; the unruled one with a wrapped cell as a row of its own. One
paragraph split in two after a short line.

## What it means

- **P23 holds on these files:** the rule matched every word.
- **P23 is needed:** the service returns its own reading even when a text layer exists, and
  three of its misreadings change the meaning.
- **`textLayerDiffers` will rarely be 0:** typographic quotes, dashes and ligatures alone gave
  30 of 264 characters on one file with nothing misread.

## Not made, not checked

A second run of each file. Real PDFs from Word, a records system or a print driver; kerned or
justified text. A scan with hidden text; rotated pages; right-to-left text; a font with no
Unicode map; text as outlines. Merged cells, a table across pages, footnotes, nested lists.
Whether a real file's text layer can itself be wrong.
