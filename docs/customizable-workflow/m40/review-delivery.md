# Milestone 40 planning: the review, release and delivery round

The round for #1446 (review, approve, edit and copy a deliverable), #1524 (release a blocked
deliverable) and #1443 (hash every stage of what is delivered), in slice 5 (#1609). Each issue
was read in full; none has comments. Nothing here is built.

**State: the round is finished (2026-12-18).** Every question is ruled, and the round is
posted on #1446, #1524 and #1443 on the owner's word. #1615 (Milestone 44) and #1616 (Milestone 41) were created
on the owner's word.

## Read in the code and the 31 design (2026-12-18)

- **Delivery is automatic at the end of a job.** The orchestrator runs `DeliveryRunner`, which
  emails the released deliverables: a link-only message, or password-protected PDFs when the
  account has `delivery.documentPassword`. `emr` and `zip` have no channel and are recorded as
  not sent.
- **The record is sealed when delivery ends** (part 08), and `recordHash` is set then.
- **A deliverable ends** `released`, `held` (composed empty), `failed`, `skipped` or `blocked`
  (part 06 § 7). What #1524 calls "refused" is `blocked`: its gate check returned `pass: false`
  or could not run. The blocked text is kept for seven days and shown in History with copy
  prevented.
- **Copy note runs in the browser only** and makes no call to the Api. There is no editor for a
  composed deliverable, no approval concept and no PDF download in the Web.
- **No delivered bytes are hashed.** The record holds the composed text's hash and, for each
  destination, sent / not sent / failed with times.
- **PDFs** are made at send time by PDFsharp-MigraDoc 6.2.4 and never stored. They are encrypted
  with the account's password; with no password no PDF is sent. So no unencrypted PDF ever
  leaves the engine today.
- **Email** goes through Microsoft Graph `sendMail` with `saveToSentItems = true`: the service
  mailbox keeps every sent message with its attachments, outside the 7-day rule. Graph builds
  the message, so its full bytes are not available to hash. "Sent" means Graph accepted the
  request.
- **Identity:** an action is tied to one account (`AppUserId`). No roles or memberships exist.
  The record's header holds no user id.

**Not measured:** whether two renders of one PDF give the same bytes. **Not checked:** what the
service mailbox holds now, and whether anyone relies on it to trace a sent message.

## Ruled by the owner (2026-12-18)

1. **No approval step for a deliverable that passes** (the owner, over the agent's
   recommendation of a package member). A released deliverable goes out at once, as at 31.
   Whether a clinician approves a note is recorded in the EMR, which is not the engine's
   concern. The only review the engine asks for is the release of a blocked deliverable.
2. **Only the signed-in user of the job's owning account may release a blocked deliverable.**
   An organisation role waits until roles exist.
3. **The clinician has the final say on every blocked deliverable.** 32 has no "never
   overridable" member and no levels. One release path serves every block: the clinician sees
   the check's result, writes a required reason and releases. The reason is free text, so it
   is dropped after seven days and its hash kept. A migrated package's blocks become
   releasable, which the design states as a change from 31.
4. **Stages hashed (#1443):** the composed text (today), the plain-text projection, and the
   bytes sent: each attachment and the message body. No hash is recorded for the unencrypted
   PDF: the engine never sends one, so the hash would match no file anyone holds (the agent
   first recommended it, and corrected that). It and the promise that a PDF re-renders byte
   for byte go to Milestone 42 with #1540.
5. **The engine stops saving sent messages to Sent Items.** The change is in shared code, so it
   applies to 31 jobs too.
6. **A copy is recorded** as a delivery of kind "copy": who, when, and the hash of the copied
   text. The Web calls the Api for it.
7. **Events after the seal go into a log beside the sealed record.** Each entry holds the
   hash of the entry before it, and the first holds the record's hash. The record is never
   reopened. Entries hold ids, times and hashes, and are kept for life. (Ruling 13 adds the
   account's email to each entry.) To be revisited after
   the move to XML: #1615, in Milestone 44.
8. **In-app editing is #1616, in Milestone 41.** #1446 keeps only the recorded copy in
   Milestone 40. An edit is recorded as the hash of the text before and after, with who and
   when, and no hash of the diff. The owner leans to each changed span getting a "clinician"
   producer; that design is #1616's.
9. **Web work in Milestone 40 is the smallest that lets a release be tried on dev:** a Release
   button with its reason, the Copy button calling the Api, and the log shown in History.
   Every other screen waits for Milestone 41.
10. **A deliverable blocked because its check could not run is released the same way,** and
    the screen says the check did not run. The owner noted it may deserve a stronger warning
    later; the log entry says which of the two it was, so that can be added.
11. **A release sends the deliverable to its declared destinations at once and enables Copy.**
    It is possible only while the blocked text exists (seven days). `held` and `failed`
    deliverables have nothing to release.
12. **A released document carries no mark.** The release is shown in the log and History.
13. **Each log entry holds the account's internal id and its email** (the owner added the
    email, as the readable one). Read in the code: an account's email can be absent. The
    email is the clinician's own data, kept for the life of the record.
14. **Each PDF carries the job id in its footer.**
15. **Milestone 40 shows the hashes in History.** A "check this file" page waits for
    Milestone 41; until then a holder compares with any SHA-256 tool.

16. **A copy goes ahead when its recording fails,** with a visible warning, and the page
    keeps trying to record it. The log shows uses of copy on the page (the button, and a
    manual select-and-copy); a screenshot, a printout or retyping cannot be seen.
17. **A manual copy of part of the text is recorded as a partial copy, with who, when and the
    hash of the selection** (the owner, over the agent's recommendation of no hash). A
    selection can be one word, so the hash can be reversed; it is handled as patient data
    like every small-value hash (`patient-data.md`, ruling 13).
18. **"Download record" gives the sealed record and its log together.** The agent read the
    owner's answer this way; the answer was numbered Q23 and spoke of the selection's hash.
19. **A closed account's email stays in its log entries** (the owner, over the agent's
    recommendation to blank it). The clinician still stands by those records. Either the
    whole set is deleted with every account detail, or, where records must be kept, contact
    information stays so a document can be matched to the person responsible for it.

## Left to slice 5's plan

- What `AccountClosure` does to records today, checked against ruling 19.
- What the plain-text projection is at 31, and whether Copy note copies it or the Markdown.
- The log's storage, its order under two events at once, and its storage version.
- What an email sender is told when their deliverable is blocked, and after a release.
- The job id's place and wording in the PDF footer.

## For the names round (#1595)

The log's name, and the kinds of its entries: a release, a later delivery, a copy and a partial
copy.

## To state in the design

"Sent" means Microsoft Graph accepted the request; no delivery status is read back.
