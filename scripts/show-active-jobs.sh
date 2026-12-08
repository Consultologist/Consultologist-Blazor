#!/usr/bin/env bash
#
# List the consult jobs still active, and say whether a release may be cut (#1302, #1570).
#
#   HOST_ACCOUNT=<host> INDEX_ACCOUNT=<records> ./scripts/show-active-jobs.sh
#   HOST_ACCOUNT=<host> INDEX_ACCOUNT=<records> TEXT_ACCOUNT=<text> ./scripts/show-active-jobs.sh --window 60
#
# The storage accounts are given, not built in (this repository is public,
# #397): HOST_ACCOUNT is the one AzureWebJobsStorage names (the Durable task
# hub), INDEX_ACCOUNT the one ConsultGenerationJobIndexStorage resolves to,
# and TEXT_ACCOUNT (optional) the one TextStorage__BlobServiceUri names, where
# a drain parks jobs: all in docs/CONFIGURATION.md. HUB (consultologistjobs),
# INDEX_TABLE (ConsultGenerationJobIndex) and PARKED_CONTAINERS
# ("personal-job-outputs org-job-outputs") override the names.
#
# Read-only, with your own az login (--auth-mode login, never an account key).
#
# WHAT COUNTS. The Durable task hub's own instance table is the truth about
# what is running: every ConsultGenerationOrchestrator (5-30) and
# ConsultGenerationOrchestratorV31 (31) instance whose RuntimeStatus is
# Running, Pending or Suspended. A suspended instance holds like a running
# one, and its line says "suspended: holds the release until it is resumed or
# terminated" (a drain does not finish it), unless its index row is Scheduled
# beyond the window, which sleeps through and adds ", suspended". A job's id
# is its instance id. The job index is read only for each live job's status
# and, for a scheduled one, its wake time; where a job has several index rows,
# a row that is not Queued gives the status. The index alone is NOT enough: it holds rows left at Queued by
# starts whose orchestration was never scheduled, which no drain would ever
# see finish. Those are listed as "no orchestration" and not counted. An index
# row at "Waiting for an update to finish" with no orchestration is a job
# parked by a drain, and is listed as parked.
#
# PARKED. With TEXT_ACCOUNT, the jobs a drain parked are read as the blobs
# drain/parked/<jobId>.json in PARKED_CONTAINERS. Without it, or if that
# listing fails, it says "Parked jobs: not checked. Ask the engine: GET
# Operator/Drain." (the parked jobs it did see still count).
#
# Every page of every table is read. A query that fails, an answer that is not
# the JSON expected, a row without a column read, or a full page (1000 rows)
# whose continuation marker is empty (the answer may have been cut) ends it
# with one line on stderr, exit 1, and no verdict.
#
# It prints one line per job (id, status, source, engine, wake time) and no
# user data beyond the ids, then one verdict (exit 0):
#
#   Safe to release              nothing running, no scheduled job wakes
#                                within the window, nothing parked
#   Wait: N job(s) running or due
#   No job is running, but N job(s) are parked by a drain: Resume before a release that uses the hold
#
# A scheduled job that wakes AFTER the window (--window, minutes, default 30)
# is listed but does not hold the release: it is asleep on a durable timer and
# wakes on the new code. What each verdict means for each kind of release is
# in docs/DURABLE_JOBS.md, "Draining before a release". Exit 2 is a usage
# error.

set -uo pipefail

WINDOW=30

while [ $# -gt 0 ]; do
    case "$1" in
        --window)
            [ $# -ge 2 ] || { echo "--window needs a number of minutes" >&2; exit 2; }
            WINDOW="$2"; shift 2 ;;
        -h|--help) awk 'NR > 1 && /^#/ { sub(/^# ?/, ""); print; next } NR > 1 { exit }' "$0"; exit 0 ;;
        *) echo "unknown argument: $1" >&2; exit 2 ;;
    esac
done

case "$WINDOW" in
    ''|*[!0-9]*) echo "--window must be a whole number of minutes" >&2; exit 2 ;;
esac

[ -n "${HOST_ACCOUNT:-}" ] || { echo "set HOST_ACCOUNT to the AzureWebJobsStorage account (docs/CONFIGURATION.md)" >&2; exit 2; }
[ -n "${INDEX_ACCOUNT:-}" ] || { echo "set INDEX_ACCOUNT to the job index account (docs/CONFIGURATION.md)" >&2; exit 2; }
command -v python3 > /dev/null || { echo "python3 is needed and was not found" >&2; exit 1; }

export HOST_ACCOUNT INDEX_ACCOUNT WINDOW
export TEXT_ACCOUNT="${TEXT_ACCOUNT:-}"
export HUB="${HUB:-consultologistjobs}"
export INDEX_TABLE="${INDEX_TABLE:-ConsultGenerationJobIndex}"
export PARKED_CONTAINERS="${PARKED_CONTAINERS-personal-job-outputs org-job-outputs}"
if [ -n "$TEXT_ACCOUNT" ] && [ -z "${PARKED_CONTAINERS//[[:space:]]/}" ]; then
    echo "PARKED_CONTAINERS names no container to list on TEXT_ACCOUNT" >&2
    exit 2
fi

python3 -I - <<'PY'
import json, os, re, subprocess, sys
from datetime import datetime, timedelta, timezone

PAGE = 1000
V31 = "ConsultGenerationOrchestratorV31"
HUB_FILTER = "(Name eq 'ConsultGenerationOrchestrator' or Name eq 'ConsultGenerationOrchestratorV31') and (RuntimeStatus eq 'Running' or RuntimeStatus eq 'Pending' or RuntimeStatus eq 'Suspended')"
QUEUED, SCHEDULED, WAITING = "Queued", "Scheduled", "Waiting for an update to finish"
SUSPENDED = "Suspended"
SUSPENDED_NOTE = "suspended: holds the release until it is resumed or terminated"
INDEX_FILTER = " or ".join(f"Status eq '{s}'" for s in ("Running", QUEUED, SCHEDULED, WAITING, "delivering"))
PARKED_PREFIX = "drain/parked/"


class ReadFailed(Exception):
    pass


def az(args, what):
    """One az call's JSON answer. Its own output on stderr is not shown: the one line is ours."""
    try:
        done = subprocess.run(["az", *args], stdin=subprocess.DEVNULL, capture_output=True, text=True)
    except OSError:
        raise ReadFailed(f"{what} could not be read: az could not be run")
    if done.returncode != 0:
        raise ReadFailed(f"{what} could not be read (az login? RBAC?)")
    try:
        return json.loads(done.stdout)
    except ValueError:
        raise ReadFailed(f"{what} could not be read: az's answer is not JSON")


def table(account, name, query_filter, columns, required, what):
    """Every row of every page. The projection keeps the marker, so no page is missed."""
    projection = "{items: items[].{" + ", ".join(f"{c}: {c}" for c in columns) + "}, nextMarker: nextMarker}"
    rows, marker, seen = [], None, set()
    while True:
        args = ["storage", "entity", "query", "--account-name", account, "--auth-mode", "login",
                "--table-name", name, "--filter", query_filter, "--num-results", str(PAGE)]
        if marker:
            args += ["--marker", f"nextpartitionkey={marker[0]}", f"nextrowkey={marker[1]}"]
        page = az(args + ["--query", projection, "--output", "json"], what)
        if not isinstance(page, dict) or not isinstance(page.get("items"), list):
            raise ReadFailed(f"{what} could not be read: az's answer is not a page of rows")
        for row in page["items"]:
            missing = [c for c in required if not isinstance(row, dict) or not isinstance(row.get(c), str) or not row[c]]
            if missing:
                raise ReadFailed(f"{what} could not be read: a row has no {missing[0]}")
            rows.append(row)
        # Only an empty marker ends the read: one missing, null or renamed is an answer not understood.
        nxt = page.get("nextMarker")
        if nxt == {}:
            if len(page["items"]) >= PAGE:
                raise ReadFailed(f"{what} could not be read: a full page came with no continuation marker")
            return rows
        if (not isinstance(nxt, dict) or not isinstance(nxt.get("nextpartitionkey"), str)
                or not isinstance(nxt.get("nextrowkey"), str)):
            raise ReadFailed(f"{what} could not be read: its continuation marker is not the shape expected")
        marker = (nxt["nextpartitionkey"], nxt["nextrowkey"])
        if marker in seen:
            raise ReadFailed(f"{what} could not be read: the same continuation marker came twice")
        seen.add(marker)


def parked_blobs(account, containers):
    """The jobs parked in each container listed (id -> container), and whether every listing was read."""
    parked = {}
    for container in containers:
        try:
            names = az(["storage", "blob", "list", "--account-name", account, "--auth-mode", "login",
                        "--container-name", container, "--prefix", PARKED_PREFIX, "--num-results", "*",
                        "--query", "[].name", "--output", "json"], "the parked jobs")
        except ReadFailed:
            return parked, False
        if not isinstance(names, list) or not all(isinstance(n, str) and n.startswith(PARKED_PREFIX) for n in names):
            return parked, False
        for name in names:
            job_id = name[len(PARKED_PREFIX):]
            parked[job_id[:-5] if job_id.endswith(".json") else job_id] = container
    return parked, True


WAKE = re.compile(r"(\d{4})-(\d{2})-(\d{2})[T ](\d{2}):(\d{2}):(\d{2})(?:\.(\d+))?(Z|[+-]\d{2}:\d{2})?")


def when(value):
    """A wake time, or None when there is none or it does not parse (the job is then due). Parsed here, not by
    fromisoformat, so the 7 fractional digits Azure writes read alike on every python3."""
    match = WAKE.fullmatch(str(value)) if value else None
    if not match:
        return None
    year, month, day, hour, minute, second, fraction, zone = match.groups()
    offset = timedelta(0)
    if zone and zone != "Z":
        offset = timedelta(hours=int(zone[1:3]), minutes=int(zone[4:6])) * (1 if zone[0] == "+" else -1)
    try:
        return datetime(int(year), int(month), int(day), int(hour), int(minute), int(second),
                        int((fraction or "0")[:6].ljust(6, "0")), tzinfo=timezone(offset))
    except ValueError:
        return None


def deciding(rows):
    """The rows that give a job's status: those not Queued, or all of them when every one is (#1326)."""
    return [r for r in rows if r["Status"] != QUEUED] or rows


def main():
    env = os.environ
    live = table(env["HOST_ACCOUNT"], env["HUB"] + "Instances", HUB_FILTER,
                 ["PartitionKey", "Name", "RuntimeStatus"], ["PartitionKey", "Name", "RuntimeStatus"], "the task hub")
    index_rows = table(env["INDEX_ACCOUNT"], env["INDEX_TABLE"], INDEX_FILTER,
                       ["JobId", "Status", "Source", "ScheduledAtUtc"], ["JobId", "Status"], "the job index")
    parked, checked = (parked_blobs(env["TEXT_ACCOUNT"], env["PARKED_CONTAINERS"].split())
                       if env["TEXT_ACCOUNT"] else ({}, False))

    index = {}
    for row in index_rows:
        index.setdefault(row["JobId"], []).append(row)
    jobs = {}
    for row in live:
        jobs[row["PartitionKey"]] = row

    window_end = datetime.now(timezone.utc) + timedelta(minutes=int(env["WINDOW"]))
    holding = 0
    for job_id in sorted(jobs):
        engine = "31" if jobs[job_id]["Name"] == V31 else "5-30"
        rows = deciding(index.get(job_id, []))
        status = "/".join(sorted({r["Status"] for r in rows})) or jobs[job_id]["RuntimeStatus"]
        wakes = [when(r.get("ScheduledAtUtc")) for r in rows]
        sleeps = bool(rows) and all(r["Status"] == SCHEDULED and w is not None and w > window_end
                                    for r, w in zip(rows, wakes))
        source = rows[0].get("Source") if rows else None
        suspended = jobs[job_id]["RuntimeStatus"] == SUSPENDED
        if sleeps:
            note = (f"wakes {min(wakes):%Y-%m-%d %H:%MZ}, after the window (sleeps through the release)"
                    + (", suspended" if suspended else ""))
        else:
            holding += 1
            known = [w for w in wakes if w is not None]
            note = (SUSPENDED_NOTE if suspended
                    else f"wakes {min(known):%Y-%m-%d %H:%MZ}, within the window"
                    if status == SCHEDULED and known and len(known) == len(wakes) else "holds the release")
        print(f"{job_id:34} {status:10} {source or '-':8} {engine:4} {note}")

    if not jobs:
        print("No job is running.")

    orphans = {job_id: deciding(rows) for job_id, rows in index.items() if job_id not in jobs}
    waiting = sorted(j for j, rows in orphans.items() if any(r["Status"] == WAITING for r in rows))
    stale = sorted(j for j in orphans if j not in waiting)
    if stale:
        print()
        print(f"{len(stale)} index row(s) say active but have no orchestration (not counted):")
        for job_id in stale:
            print(f"  {job_id:34} {'/'.join(sorted({r['Status'] for r in orphans[job_id]}))}")

    print()
    all_parked = set(waiting) | set(parked)
    if not checked:
        print("Parked jobs: not checked. Ask the engine: GET Operator/Drain.")
        if all_parked:
            print(f"Parked jobs seen ({len(all_parked)}):")
    elif all_parked:
        print(f"Parked jobs: {len(all_parked)}")
    else:
        print("Parked jobs: none.")
    for job_id in sorted(all_parked):
        where = parked.get(job_id)
        print(f"  {job_id:34} {'drain/parked/ in ' + where if where else 'index: ' + WAITING + ', no orchestration'}")

    print()
    if holding:
        print(f"Wait: {holding} job(s) running or due")
    elif all_parked:
        print(f"No job is running, but {len(all_parked)} job(s) are parked by a drain: "
              "Resume before a release that uses the hold")
    else:
        print("Safe to release")


try:
    main()
except ReadFailed as failure:
    print(failure, file=sys.stderr)
    sys.exit(1)
except Exception:
    print("show-active-jobs failed before a verdict", file=sys.stderr)
    sys.exit(1)
PY
