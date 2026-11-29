#!/bin/bash
set -u
cd "$(dirname "$0")/.."
. tools/unity-env.sh
case "${1:-}" in
  -h|--help)
    cat >&2 <<'USAGE'
usage: tools/unity.sh [--which]     prints the Unity editor this machine uses
       tools/unity.sh <unity args>  runs that editor with the arguments, queued through tools/unity-gate.sh
Relative arguments are read from the repository root, not from the folder you call it in.
USAGE
    exit 64 ;;
esac
if [ $# -eq 0 ] || [ "${1:-}" = "--which" ]; then
  printf '%s\n' "${UNITY_EXE:-$UNITY}"
  exit 0
fi
tools/unity-gate.sh held || exec tools/unity-gate.sh "${UNITY_GATE_PRIORITY:-50}" tools/unity.sh "$@"
"$UNITY" "$@"
