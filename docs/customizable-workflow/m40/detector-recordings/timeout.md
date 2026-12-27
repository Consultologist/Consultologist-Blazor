# The detector's time limit

`300`

The line above is `timeoutSeconds` for the `health_text` entry, in seconds, ruled by the
owner on 2026-12-27 (R887; `plan-16-detect.md`, D14). The same day R888 capped the
detector's final answer at 8 MiB.

## Measured 2026-12-27

One job, one document, the request of `plan-16-detect.md` (API `2023-04-01`, model version
`2023-12-01`, `loggingOptOut` `true`, `Utf16CodeUnit`), on the Language resource in Canada
East. Time is from the first byte sent to the answer that says `succeeded`. Fictional notes
only; the larger texts are the eight fictional notes of
`docs/research/Detected-Producer-Test-Notes.md`, joined and repeated to the size.

| Text, in characters | Runs | Seconds, each run | Findings | The reply, in bytes |
|---|---|---|---|---|
| 5 to 1,550 (the seven recordings, nine calls) | 9 | 2.8 to 4.0 | 0 to 86 | 500 to 46,000 |
| 5,000 | 3 | 5.6, 4.1, 7.0 | 265 | 134,000 |
| 25,000 | 3 | 19.0, 19.0, 19.1 | 1,292 | 666,000 |
| 60,000 | 3 | 39.3, 25.0, 24.0 | 3,100 | 1,604,000 |
| 125,000 | 3 | 87.6, 82.6, 130.3 | 6,426 | 3,327,000 |

- The service takes the job in 0.5 to 1.0 second at every size. The rest is the wait.
- The poll was each half second for the recordings and each second for the larger texts,
  so a time is up to one poll longer than the job.
- A reply passes 1 MiB between 25,000 and 60,000 characters of these notes. In the reply to
  `01-clinic-note`, 58 of each 100 bytes are the `links` of its findings.
- The reply's size differed by some hundreds of bytes between runs of the same text at
  60,000 and 125,000 characters. The replies were not kept, so what differed was not read.

Not measured: another day or hour; another region or tier; more than one job at once; a
text with fewer findings for its size than these notes; a real note.
