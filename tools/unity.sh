#!/bin/bash
set -u
cd "$(dirname "$0")/.."
. tools/unity-env.sh
if [ $# -eq 0 ] || [ "${1:-}" = "--which" ]; then
  printf '%s\n' "${UNITY_EXE:-$UNITY}"
  exit 0
fi
tools/unity-gate.sh held || exec tools/unity-gate.sh "${UNITY_GATE_PRIORITY:-50}" tools/unity.sh "$@"
"$UNITY" "$@"
