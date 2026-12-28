#!/bin/bash
set -u
cd "$(dirname "$0")/.."
. tools/unity-env.sh
if [ "${1:-}" = "--changed" ]; then
  shift
  FILTER=$(python3 -I tools/test_areas.py "$@") || exit 1
  if [ -z "$FILTER" ]; then echo "test: ok (tools/test-areas.tsv maps no Unity test to these files)"; exit 0; fi
  set -- --fast "$FILTER"
fi
FAST=0
if [ "${1:-}" = "--fast" ]; then FAST=1; shift; fi
if [ $# -ne 1 ] || [ -z "$1" ] || [ "${1#-}" != "$1" ]; then
  cat >&2 <<'USAGE'
usage: tools/test.sh <filter>            EditMode tests whose full name matches the filter, a regular expression (Unity -testFilter)
       tools/test.sh --fast <filter>     the same without the [Category("Slow")] tests
       tools/test.sh --changed           the tests tools/test-areas.tsv maps to the files changed since main, without the Slow ones
       tools/test.sh --changed <path>... the same for the files named

Tests marked [Category("PlayMode")] run in a second Unity process after the others, in the same gate slot, and count in the same result.
USAGE
  exit 64
fi
FILTER=$1
[ $FAST -eq 1 ] && set -- --fast "$FILTER"
tools/unity-gate.sh held || exec tools/unity-gate.sh "${UNITY_GATE_PRIORITY:-50}" tools/test.sh "$@"
unity_categories $FAST
gentle_skips test "$FILTER"
STARTED=$SECONDS
RESULTS="$PWD/Logs/TestResults-filter.xml"
LOG="$PWD/Logs/test-filter.log"
mkdir -p Logs
PLAY_RESULTS="$PWD/Logs/TestResults-play.xml"
PLAY_LOG="$PWD/Logs/test-play.log"
rm -f "$RESULTS" "$LOG" "$PLAY_RESULTS" "$PLAY_LOG"
PLAYER_DIR=$(player_dir) || exit 1
"$UNITY" -batchmode -projectPath "$PWD" -runTests -testPlatform EditMode -testFilter "$FILTER" ${CATEGORY[@]+"${CATEGORY[@]}"} -testResults "$RESULTS" -logFile "$LOG" >/dev/null 2>&1
rm -f "$PLAYER_DIR/TestResults.xml" "$PLAYER_DIR/PerformanceTestResults.json"
cs=$(grep -E "error CS[0-9]+" "$LOG" 2>/dev/null | head -5)
if [ -n "$cs" ]; then printf '%s\n' "$cs" >&2; echo "test: FAIL (compile errors, see Logs/test-filter.log)"; exit 1; fi
if [ ! -f "$RESULTS" ] && refusal=$(gentle_refusal); then echo "test: FAIL ($refusal; see Logs/gentle-unity.log)"; exit 75; fi
if [ ! -f "$RESULTS" ]; then echo "test: FAIL (no results, see Logs/test-filter.log)"; exit 1; fi
test_counts "$RESULTS"
total=$TOTAL; passed=$PASSED; failed=$FAILED
if play_mode_due $FAST "$FILTER"; then
  "$UNITY" -batchmode -projectPath "$PWD" -runTests -testPlatform EditMode -testFilter "$FILTER" "${CATEGORY[@]}" -testResults "$PLAY_RESULTS" -logFile "$PLAY_LOG" >/dev/null 2>&1
  play_mode_result $? "$PLAY_RESULTS" "$PLAY_LOG"
fi
rm -f "$PLAYER_DIR/TestResults.xml" "$PLAYER_DIR/PerformanceTestResults.json"
total=$((total + PLAY_TOTAL)); passed=$((passed + PLAY_PASSED))
took="$((SECONDS - STARTED)) s in Unity"
if [ "$total" -eq 0 ] && [ -z "$PLAY_PROBLEM" ]; then
  if [ "${UNITY_GENTLE:-0}" = 1 ]; then echo "test: FAIL (\"$FILTER\" matches only Slow or Graphics tests or none; a gentle run skips Graphics, so run it when the PC is free)"; exit 1; fi
  if [ $FAST -eq 1 ]; then echo "test: FAIL (\"$FILTER\" matches only Slow tests or none; tools/test.sh \"$FILTER\" runs the Slow ones too)"; exit 1; fi
  echo "test: FAIL (no test matched \"$FILTER\")"; exit 1
fi
[ "$failed" -eq 0 ] || failed_names "$RESULTS" >&2
if [ -n "$PLAY_PROBLEM" ]; then echo "test: FAIL ($passed/$total passed, $PLAY_PROBLEM)"; exit 1; fi
if [ "$failed" -ne 0 ]; then echo "test: FAIL ($passed/$total passed, see Logs/TestResults-filter.xml)"; exit 1; fi
echo "test: ok ($passed/$total, $([ "$PLAY_TOTAL" -gt 0 ] && echo "$PLAY_TOTAL of them in a play-mode process, ")$took$([ "${UNITY_GENTLE:-0}" = 1 ] && echo ", gentle"))"
