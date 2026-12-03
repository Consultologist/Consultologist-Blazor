#!/usr/bin/env bash
#
# #1570 (ruling 4): the fake `az` of ShowActiveJobsTests. It is copied to the test output and put first on PATH, as
# `az`, only by those tests; nothing else runs it. It answers from the canned files in FAKE_AZ_DIR and logs each call's
# arguments, one call a line, to FAKE_AZ_DIR/calls.log.
#
#   storage entity query --account-name A --table-name T                              entity-A-T.json
#   storage entity query --account-name A --table-name T --marker nextpartitionkey=P …  entity-A-T@P.json
#   storage blob list --account-name A --container-name C --prefix drain/parked/ --num-results '*'   blob-A-C.json
#
# A file printed is the call's output (exit 0). Where <name>.fail exists instead, the call fails (exit 1). A call it
# has no canned answer for, or one without --auth-mode login, fails loudly (exit 97) and is appended to
# FAKE_AZ_DIR/refused.log, so a test can tell a refusal from a canned failure.

set -u

dir="${FAKE_AZ_DIR:?fake az: FAKE_AZ_DIR is not set}"
call="$*"
printf '%s\n' "$call" >> "$dir/calls.log"

refuse() {
    echo "fake az: $1: $call" >&2
    printf '%s\n' "$1: $call" >> "$dir/refused.log"
    exit 97
}

args=("$@")
value_of() {
    local i
    for ((i = 0; i < ${#args[@]} - 1; i++)); do
        if [ "${args[$i]}" = "$1" ]; then
            printf '%s' "${args[$((i + 1))]}"
            return 0
        fi
    done
    return 1
}

[ "$(value_of --auth-mode)" = "login" ] || refuse "called without --auth-mode login"
account="$(value_of --account-name)" || refuse "no --account-name"

case "${1:-} ${2:-} ${3:-}" in
    "storage entity query")
        table="$(value_of --table-name)" || refuse "no --table-name"
        name="entity-$account-$table"
        if marker="$(value_of --marker)"; then
            case "$marker" in
                nextpartitionkey=*) name="$name@${marker#nextpartitionkey=}" ;;
                *) refuse "a --marker that does not start nextpartitionkey=" ;;
            esac
        fi
        ;;
    "storage blob list")
        container="$(value_of --container-name)" || refuse "no --container-name"
        # the script lists only the drain's folder, and every page of it
        [ "$(value_of --prefix)" = "drain/parked/" ] || refuse "a blob listing without --prefix drain/parked/"
        [ "$(value_of --num-results)" = "*" ] || refuse "a blob listing without --num-results '*'"
        name="blob-$account-$container"
        ;;
    *)
        refuse "no canned answer for"
        ;;
esac

if [ -f "$dir/$name.fail" ]; then
    echo "fake az: canned failure ($name)" >&2
    exit 1
fi

[ -f "$dir/$name.json" ] || refuse "no canned answer ($name.json) for"
cat "$dir/$name.json"
