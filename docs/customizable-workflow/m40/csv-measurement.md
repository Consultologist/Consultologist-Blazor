# Three CSV libraries compared

**Date: 2026-12-25.** Measured on the owner's word, for R451 (`design-rulings.md`): the
CSV library is chosen after measuring. Nothing here is a ruling. Every input is text
written for the test. .NET 10; the script is in `/home/factory/Projects/M40/scratch-csv/`,
outside the repository.

| | CsvHelper 34.1.0 | Sylvan.Data.Csv 1.4.4 | Sep 0.19.0 |
|---|---|---|---|
| Licence, read from the package | MS-PL or Apache 2.0 | MIT | MIT |
| Quoted comma, doubled quote, a line break inside quotes (`\r\n` and `\n` kept as written) | right | right | right |
| Empty fields, a trailing comma, lone `\r` line ends, no final line end | right | right | right |
| Leading zeros and spaces (` 0412 `, `007`) | kept | kept | kept |
| A byte-order mark, given as text | removed | kept in the first field | kept in the first field |
| A blank line inside the file | skipped by default; kept with an option | a row of one empty field | a row of one empty field |
| Rows of unequal length | accepted by default; **refused with an option** | accepted; the caller can count fields | accepted, or **refused with an option** |
| A quote that is never closed | recovered by default (the rest of the file becomes one field); **refused with an option** | **refused** | accepted silently |
| A quote inside an unquoted field | accepted by default; **refused with an option** | accepted | accepted, and the rest of the line joins the field |
| Text after a closing quote (`"a"b`) | accepted as `ab` by default; **refused with an option** | **refused** | accepted as `ab` |
| A `sep=,` first line | **taken away silently, with every option tried** | a row | a row |
| A semicolon file read with a comma | one field for each line | the same | the same |
| About 10 MB, 97,825 rows of 8 columns, every field made a string | 180 ms, 45 MB allocated | 251 ms, 45 MB | 129 ms, 45 MB |

- **Only CsvHelper, with its strict options, refuses all three malformed forms and rows of
  unequal length.** Its refusal names the record and the byte offset, and no field's text.
- **CsvHelper 34 is a new major version with a new interface,** released in November 2026.
  The interface the agent knew from earlier versions does not exist in it. It also removes
  a `sep=` line without being asked, which R454 would rather refuse.
- **Sylvan refuses two of the three malformed forms** and has no option for the third or
  for unequal rows; the caller would check the field count itself.
- **Sep refuses none of the malformed forms.**
- Speed and memory do not separate them at this size.

Not measured: other encodings than UTF-8; a file of 100 MB; a hostile file made to exhaust
memory (a field of many megabytes); each library's behaviour when cancelled.
