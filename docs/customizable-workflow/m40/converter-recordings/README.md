# Recorded service answers for the converter plan

**Made 2026-12-25 by the planning agent** (`design-rulings.md`, R380), for Task 1 of
`../plan-06-converter-service.md`. Every file is invented for this purpose and holds no
patient data. The builder copies the files and their answers; it does not make them again.

## How they were made

- **Service:** Azure Content Understanding, analyzer `prebuilt-layout`, API `2025-11-01`,
  `processingLocation=geography`, the file's bytes as the request body, the default string
  encoding (`codePoint`).
- **Twice each.** For all sixteen files the two answers' `result.contents` were equal.
- **Stored:** the whole final response of the first run, as `<file name>.json`, indented,
  with the top-level `id` replaced by `recorded`. No answer holds a host name, a key, a GUID
  or a carriage return (searched).
- **Files 1 to 8** are the PDFs of `../textlayer-measurement.md`, the same bytes; their
  answers equal the ones measured then. **Files 9 to 16** are new: pages written as HTML and
  rendered by headless Chromium (a screenshot for the scan, print-to-PDF for the rest), the
  TIFF made from the PNG with Magick.NET, page two of file 14 turned with PDFsharp, and
  file 15 written by hand as a PDF with a JPEG image and text in rendering mode 3.
- **Scripts:** `/home/factory/Projects/M40/scratch-recordings/`, outside the repository.

## What each holds

| # | File | Holds |
|---|---|---|
| 1 to 8 | `01-plain.pdf` to `08-mixed.pdf` | as measured: two columns, a table, formulas (3 in file 6), a header, a footer and page numbers (file 7) |
| 9 | `09-scan.png` | a heading, two paragraphs, a ruled table with `columnHeader` cells. **The unit is `pixel`,** and every position is in pixels |
| 10 | `10-scan.tiff` | the same content and the same words as file 9 |
| 11 | `11-figure.pdf` | one `figures` entry with `id`, `elements`, `span`, `source` and a `caption` with its own `elements`. The words drawn in the picture are read, and are the image's alt text in the Markdown. The caption comes before the image in the Markdown |
| 12 | `12-table.pdf` | `columnHeader` cells; a cell with `rowSpan` 2; a cell with `columnSpan` 2; a cell with two `elements`, whose `content` joins them with `\n` and whose Markdown joins them with `<br>` |
| 13 | `13-mixed.pdf` | three pages, the second a scanned image. **Nothing in the answer says which page was read by OCR** |
| 14 | `14-rotated.pdf` | page two has `angle` 90.1, and its `width` and `height` are swapped |
| 15 | `15-scan-hidden-text.pdf` | the answer is that of the scan: the service read the picture, not the invisible text |
| 16 | `16-astral.pdf` | **no character outside the Basic Multilingual Plane.** The page shows U+1D6FC; the service returned `α` (U+03B1) |

## What the recordings show that the plan did not expect

- **The service returns no character outside the Basic Multilingual Plane.** A second page
  with U+1D11E, U+10330 and U+1D400 came back as `&`, `λ` and `A`. So no recording can
  exercise a span after such a character; that test needs a hand-written answer. It also
  shows again that the service reads the page's picture even where a text layer exists.
- **Word confidences are low on PDFs with a perfect text layer:** the lowest word is 0.07 in
  file 2 and 0.23 in file 1. This supports R381 (no confidence gate on a text layer).
- **Heading levels: 3 of 12 are wrong in files 9 to 16,** all after page one. In file 13 the
  scanned page's first-level heading is `##` and page three's second-level heading is `#`.
  In file 14 page two's second-level heading is `#`. R385 asks for this to be brought back.
- **An image file's answer is in pixels, a PDF's in inches.** The plan's page type must
  carry the unit.
- **A scanned page inside a PDF joins its two paragraphs with one line end** (file 13),
  where the same page alone keeps them apart (file 9).

## Read back with PdfPig 0.1.15

A letter has a `RenderingMode` and a page has a `Rotation` (page two of file 14 reads 90).
The scanned page of file 13 has no letters and one image. File 15 has 219 letters and one
image.

## Not done

One day, one region. No real scan with noise or skew, no photograph, no handwriting. No
file larger than 90 KB. No failing or refused file.
