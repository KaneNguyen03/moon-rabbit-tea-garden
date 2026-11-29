#!/bin/bash
set -u
export LC_ALL=C
STATE="${UNITY_GATE_STATE:-/tmp}"
WAIT="$STATE/unity-wait"
RUNNING="$STATE/unity-running"
INFO="$STATE/unity-gate-info"
LOCK="$STATE/unity-gate.lock"
GUARD="$STATE/save-guard"
OVERRIDE="$STATE/unity-gate-rules.sh"
HISTORY="$STATE/unity-gate-history.tsv"
POLL="${UNITY_GATE_POLL:-5}"
MAX_WAIT="${UNITY_GATE_MAX_WAIT:-0}"
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
PC_DIR="${UNITY_GATE_PC_DIR:-/mnt/d/Projects}"
on_wsl() {
  case "${UNITY_GATE_WSL:-}" in
    0) return 1 ;;
    '') grep -qi microsoft /proc/version 2>/dev/null ;;
    *) return 0 ;;
  esac
}
if [ -n "${UNITY_GATE_BUSY:-}" ]; then BUSY="$UNITY_GATE_BUSY"
elif on_wsl; then BUSY="$PC_DIR/.pc-busy"
else BUSY="$STATE/unity-gate-busy"; fi
. "$ROOT/tools/unity-env.sh"

usage() {
  cat >&2 <<'EOF'
usage: tools/unity-gate.sh <priority> <command...>   waits for a Unity slot, then runs the command (lower priority number goes first)
       tools/unity-gate.sh status                    shows who holds Unity, who waits and for how long
       tools/unity-gate.sh held                      exits 0 when a parent process already holds a slot
       tools/unity-gate.sh busy [reason]             the PC is busy (the owner plays): no new run starts, runs holding a slot go on
       tools/unity-gate.sh busy --gentle [reason]    the owner plays, but runs that need no GPU may start gently: tools/test.sh and
                                                     tools/verify.sh --fast start Unity with -nographics, at low priority on about
                                                     30% of the processors, efficiency cores first (UNITY_GENTLE_SHARE);
                                                     shots, builds and full verify wait
       tools/unity-gate.sh free                      the PC is free again: waiting runs start
       tools/unity-gate.sh history [count]           shows recent finished runs, their wait and hold times
tools/verify.sh, tools/test.sh and tools/build.sh call this themselves (priority from UNITY_GATE_PRIORITY, default 50).
UNITY_GATE_MAX_WAIT=<seconds> gives up with exit 75 when no slot came in that time.
The busy flag is a file: UNITY_GATE_BUSY, else /mnt/d/Projects/.pc-busy (D:\Projects\.pc-busy) on the PC, else $STATE/unity-gate-busy.
Its first line is the reason; a line level=gentle makes it gentle, anything else holds every new run.
EOF
  exit 64
}

sees_processes() { ps -p 1 >/dev/null 2>&1; }

alive() {
  local message
  message=$(kill -0 "$1" 2>&1) && return 0
  case "$message" in *"not permitted"*) return 0 ;; esac
  return 1
}

unity_below() {
  local child
  for child in $(pgrep -P "$1" 2>/dev/null); do
    ps -o args= -p "$child" | grep -qE "$UNITY_PROCESS" && return 0
    unity_below "$child" && return 0
  done
  return 1
}

unity_projects() {
  local pid
  for pid in $(pgrep -f "$UNITY_PROCESS" 2>/dev/null); do
    ps -o args= -p "$pid" | grep -oE 'projectPath (/Users/[A-Za-z]|[A-Za-z]:\\)([^ ]| [^-])*'
  done | sort -u
}

unity_count() { unity_projects | wc -l | tr -d ' '; }

n() {
  local reserved=0 marker pid
  for marker in "$RUNNING"/*; do
    [ -e "$marker" ] || continue
    pid="${marker##*/}"
    if ! alive "$pid"; then rm -f "$marker"
    elif ! unity_below "$pid"; then reserved=$((reserved + 1)); fi
  done
  echo $(($(unity_count) + reserved))
}

power() {
  BATTERY=$(pmset -g batt 2>/dev/null | grep -o '[0-9]*%' | head -1 | tr -d '%'); BATTERY=${BATTERY:-100}
  WATTS=$(pmset -g ac 2>/dev/null | awk '/Wattage/{gsub("W","",$3); print $3}'); WATTS=${WATTS:-0}
  ON_AC=$(pmset -g batt 2>/dev/null | grep -c "AC Power")
  FREE=$(memory_pressure 2>/dev/null | tail -1 | grep -o '[0-9]*%' | tr -d '%'); FREE=${FREE:-0}
  SWAP=$(sysctl -n vm.swapusage 2>/dev/null | awk '{gsub("M","",$6); printf "%d", $6}'); SWAP=${SWAP:-0}
}

lim() {
  power
  if [ "$ON_AC" -eq 0 ] && [ "$BATTERY" -lt 30 ]; then echo 0
  elif [ "$WATTS" -lt 60 ] && [ "$BATTERY" -le 50 ]; then echo 1
  elif [ "$SWAP" -gt 5120 ]; then echo 2
  elif [ "$FREE" -gt 25 ] && { [ "$BATTERY" -gt 30 ] || [ "$ON_AC" -gt 0 ]; }; then echo 3
  else echo 2; fi
}

load_override() { [ -f "$OVERRIDE" ] && . "$OVERRIDE"; return 0; }

HAVE_LOCK=0
lock() {
  until mkdir "$LOCK" 2>/dev/null; do
    [ -n "$(find "$LOCK" -maxdepth 0 -mmin +2 2>/dev/null)" ] && rmdir "$LOCK" 2>/dev/null
    sleep 0.2
  done
  HAVE_LOCK=1
}
unlock() { rmdir "$LOCK" 2>/dev/null; HAVE_LOCK=0; }

first() { ls "$WAIT" | sort -n | head -1; }

old_gate_pids() {
  local pid
  for pid in $(pgrep -f "^[^ ]*bash [^ ]*unity-gate\.sh $1 " 2>/dev/null); do
    [ -e "$INFO/$pid" ] || echo "$pid"
  done
}

prune() {
  local entry name file
  for entry in "$WAIT"/*; do
    [ -e "$entry" ] || continue
    name="${entry##*/}"
    case "$name" in
      *.*.*) alive "${name##*.}" || rm -f "$entry" ;;
      *) [ -n "$(find "$entry" -mmin +1 2>/dev/null)" ] && [ -z "$(old_gate_pids "$name")" ] && rm -f "$entry" ;;
    esac
  done
  for file in "$INFO"/*; do
    [ -e "$file" ] || continue
    alive "${file##*/}" || rm -f "$file"
  done
}

holder() {
  local pid=$$
  while [ "${pid:-0}" -gt 1 ]; do
    [ -e "$RUNNING/$pid" ] && { echo "$pid"; return 0; }
    pid=$(ps -o ppid= -p "$pid" 2>/dev/null | tr -d ' ')
  done
  return 1
}

player_save() { local dir; dir=$(player_dir) || return 1; printf '%s\n' "$dir/save.json"; }

span() {
  local seconds=$1
  if [ "$seconds" -ge 3600 ]; then echo "$((seconds / 3600))h$(((seconds % 3600) / 60))m"
  elif [ "$seconds" -ge 60 ]; then echo "$((seconds / 60))m$((seconds % 60))s"
  else echo "${seconds}s"; fi
}

age() { echo $(($(date +%s) - $(file_time "$1" 2>/dev/null || date +%s))); }

busy_problem() {
  local dir
  [ -e "$BUSY" ] && return 0
  dir=$(dirname "$BUSY")
  if [ ! -d "$dir" ]; then printf 'its folder %s is missing or cannot be reached' "$dir"
  elif ! ls "$dir" >/dev/null 2>&1; then printf 'its folder %s cannot be read' "$dir"; fi
}

is_busy() { [ -e "$BUSY" ] || [ -n "$(busy_problem)" ]; }

is_gentle() { [ -f "$BUSY" ] && [ -z "$(busy_problem)" ] && grep -qx 'level=gentle' <(tr -d '\r' < "$BUSY" 2>/dev/null); }

needs_no_gpu() {
  local tool=$1 arg fast=0
  shift
  case "$tool" in
    tools/test.sh|*/tools/test.sh) return 0 ;;
    tools/verify.sh|*/tools/verify.sh)
      for arg in "$@"; do
        case "$arg" in
          --fast) fast=1 ;;
          *) return 1 ;;
        esac
      done
      [ $fast -eq 1 ] ;;
    *) return 1 ;;
  esac
}

windows_cpus() {
  (cd /mnt/c 2>/dev/null && /mnt/c/Windows/System32/cmd.exe /d /c 'echo %NUMBER_OF_PROCESSORS%' 2>/dev/null) | tr -d '\r '
}

windows_cpu_classes() {
  local script="$ROOT/tools/windows/cpu-sets.ps1"
  [ -f "$script" ] && command -v wslpath >/dev/null 2>&1 || return 1
  script=$(wslpath -w "$script")
  (cd /mnt/c 2>/dev/null && timeout 60 /mnt/c/Windows/System32/WindowsPowerShell/v1.0/powershell.exe -NoProfile -NonInteractive \
    -ExecutionPolicy Bypass -File "$script" 2>/dev/null) | tr -d '\r' | grep -E '^[0-9]+ [0-9]+$'
}

cpu_classes() {
  local cache="$STATE/unity-gate-cpu-classes" found
  if [ -n "${UNITY_GATE_CPU_CLASSES:-}" ]; then
    tr ' ' '\n' <<<"$UNITY_GATE_CPU_CLASSES" | tr ':' ' ' | grep -E '^[0-9]+ [0-9]+$'
    return
  fi
  [ -z "${UNITY_GATE_CPUS:-}" ] || return 1
  if [ -s "$cache" ]; then cat "$cache"; return; fi
  on_wsl || return 1
  found=$(windows_cpu_classes) || return 1
  [ -n "$found" ] || return 1
  printf '%s\n' "$found" > "$cache.$$" 2>/dev/null && mv -f "$cache.$$" "$cache" 2>/dev/null
  printf '%s\n' "$found"
}

cpu_ranges() {
  local cpu first= last= out=
  for cpu in $(sort -n); do
    if [ -n "$last" ] && [ "$cpu" -eq $((last + 1)) ]; then last=$cpu; continue; fi
    [ -z "$first" ] || out="$out${out:+,}$first$([ "$first" = "$last" ] || echo "-$last")"
    first=$cpu; last=$cpu
  done
  [ -z "$first" ] || out="$out${out:+,}$first$([ "$first" = "$last" ] || echo "-$last")"
  printf '%s' "$out"
}

gentle_mask() {
  local classes cpus share use picked kinds lowest how mask=0 cpu
  share="${UNITY_GENTLE_SHARE:-30}"
  case "$share" in ''|*[!0-9]*) share=30 ;; esac
  if classes=$(cpu_classes) && classes=$(awk '$1 < 62' <<<"$classes") && [ -n "$classes" ]; then
    cpus=$(wc -l <<<"$classes" | tr -d ' ')
    use=$(((cpus * share + 50) / 100)); [ "$use" -ge 1 ] || use=1; [ "$use" -le "$cpus" ] || use=$cpus
    picked=$(sort -k2,2n -k1,1nr <<<"$classes" | head -n "$use")
    kinds=$(cut -d' ' -f2 <<<"$classes" | sort -u | wc -l | tr -d ' ')
    lowest=$(cut -d' ' -f2 <<<"$classes" | sort -n | head -1)
    if [ "$kinds" -le 1 ]; then how="one core type, highest-numbered"
    elif [ -z "$(awk -v low="$lowest" '$2 != low' <<<"$picked")" ]; then how="efficiency cores only"
    else how="every efficiency core, then the lowest class"; fi
    picked=$(cut -d' ' -f1 <<<"$picked")
  else
    cpus="${UNITY_GATE_CPUS:-}"
    [ -n "$cpus" ] || ! on_wsl || cpus=$(windows_cpus)
    case "$cpus" in ''|*[!0-9]*|0) return 1 ;; esac
    [ "$cpus" -le 62 ] || cpus=62
    use=$(((cpus * share + 50) / 100)); [ "$use" -ge 1 ] || use=1; [ "$use" -le "$cpus" ] || use=$cpus
    picked=$(seq $((cpus - use)) $((cpus - 1)))
    how="highest-numbered, core types unknown"
  fi
  for cpu in $picked; do mask=$((mask | (1 << cpu))); done
  printf '%s %s %s %s %s\n' "$mask" "$use" "$cpus" "$(cpu_ranges <<<"$picked")" "$how"
}

gentle_terms() {
  local mask use cpus list how
  if read -r mask use cpus list how < <(gentle_mask) && [ -n "${UNITY_EXE:-}" ] && [ -z "${how##*unknown*}" ]; then
    printf -- 'nothing: the core types could not be read (tools/windows/cpu-sets.ps1), so gentle runs wait rather than risk performance cores (the fallback would be CPUs %s, mask 0x%X)' "$list" "$mask"
  elif read -r mask use cpus list how < <(gentle_mask); then
    printf -- '-nographics, %s priority, CPUs %s (mask 0x%X, %s of %s logical processors, %s)' "${UNITY_GENTLE_PRIORITY:-BelowNormal}" \
      "$list" "$mask" "$use" "$cpus" "$how"
  elif [ -n "${UNITY_EXE:-}" ]; then
    printf -- 'nothing: Windows gave no processor count, so Unity.exe cannot be held to a CPU mask and gentle runs wait'
  else
    printf -- '-nographics, no CPU limit on this machine'
  fi
}

gentle_ready() {
  GENTLE_PROBLEM=
  [ -n "${UNITY_EXE:-}" ] || return 0
  local mask use cpus list how
  if ! read -r mask use cpus list how < <(gentle_mask); then
    GENTLE_PROBLEM="Windows gave no processor count, so Unity.exe cannot be held to a CPU mask"; return 1
  fi
  case "$how" in
    *unknown*) GENTLE_PROBLEM="the core types could not be read (tools/windows/cpu-sets.ps1), so the mask could land on performance cores"; return 1 ;;
  esac
  if [ ! -f "$ROOT/tools/windows/gentle-unity.ps1" ]; then GENTLE_PROBLEM="tools/windows/gentle-unity.ps1 is missing"; return 1; fi
}

busy_line() {
  local reason problem
  problem=$(busy_problem)
  if [ -n "$problem" ]; then
    printf 'the busy flag %s cannot be checked (%s), so the gate holds every new run as if the PC were busy; fix the folder or set UNITY_GATE_BUSY' "$BUSY" "$problem"
    return 0
  fi
  reason=$(head -1 "$BUSY" 2>/dev/null | tr -d '\r' | sed 's/[[:space:]]*$//')
  printf 'the PC is busy%s (%s) for %s: %s' "$(is_gentle && echo ', gentle')" "${reason:-no reason given}" "$(span "$(age "$BUSY")")" "$BUSY"
}

busy() {
  local level=
  if [ "${1:-}" = --gentle ]; then level=gentle; shift; fi
  local reason="${*:-busy}"
  if ! { printf '%s\n' "$reason"; [ -z "$level" ] || printf 'level=%s\n' "$level"; } > "$BUSY" 2>/dev/null; then
    echo "unity-gate: cannot write the busy flag $BUSY; the gate still holds new runs while its folder cannot be checked" >&2
    exit 1
  fi
  echo "unity-gate: $(busy_line)"
  if [ -n "$level" ]; then
    echo "  gentle: tools/test.sh and tools/verify.sh --fast start with $(gentle_terms); every other run waits for tools/unity-gate.sh free"
  else
    echo "  no new Unity run starts until tools/unity-gate.sh free; runs already holding a slot go on"
  fi
}

free() {
  if [ -n "$(busy_problem)" ]; then echo "unity-gate: $(busy_line)" >&2; exit 1
  elif is_busy; then rm -f "$BUSY" || exit 1; echo "unity-gate: the PC is free again; waiting runs start ($BUSY removed)"
  else echo "unity-gate: the PC was not marked busy ($BUSY)"; fi
}

clean_field() { printf '%s' "$1" | tr '\t\r\n' '   '; }

record_run() {
  local priority=$1 queued=$2 started=$3 ended=$4 code=$5 command=$6 outcome=$7
  { { printf '%s\t%s\t%s\t%s\t%s\t%s\t%s\t%s\t%s\n' "$ended" "$priority" "$((started - queued))" "$((ended - started))" "$code" \
    "$(clean_field "$PWD")" "$(clean_field "$command")" "$$" "$outcome"; } >> "$HISTORY"; } 2>/dev/null || true
}

history() {
  local count=${1:-20} rows wait_total=0 hold_total=0 finished priority waited held code checkout command pid outcome
  case "$count" in ''|*[!0-9]*|0) usage ;; esac
  if [ ! -s "$HISTORY" ]; then echo "unity-gate: no finished runs recorded in $HISTORY"; return 0; fi
  rows=$(tail -n "$count" "$HISTORY")
  echo "unity-gate: last $(printf '%s\n' "$rows" | wc -l | tr -d ' ') finished runs (state in $STATE)"
  while IFS=$'\t' read -r finished priority waited held code checkout command pid outcome; do
    [ -n "$finished" ] || continue
    wait_total=$((wait_total + waited)); hold_total=$((hold_total + held))
    printf '  %s  waited %s  held %s  exit %s  %s  priority %s  pid %s  %s  $ %s\n' "$(date -d "@$finished" '+%Y-%m-%d %H:%M:%S' 2>/dev/null || date -r "$finished" '+%Y-%m-%d %H:%M:%S')" \
      "$(span "$waited")" "$(span "$held")" "$code" "${outcome:-ran}" "$priority" "$pid" "$checkout" "$command"
  done <<<"$rows"
  echo "total waited $(span "$wait_total"), total held $(span "$hold_total")"
}

field() { sed -n "s/^$2=//p" "$INFO/$1" 2>/dev/null | head -1; }

gentle_note() {
  local terms
  terms=$(field "$1" gentle)
  [ -z "$terms" ] || printf '  [gentle: %s]' "$terms"
}

describe() {
  local pid=$1 priority=${2:-} where what args
  if [ -e "$INFO/$pid" ]; then
    priority=$(field "$pid" priority); where=$(field "$pid" checkout); what=$(field "$pid" command)
  else
    args=$(ps -o args= -p "$pid" 2>/dev/null)
    where=$(lsof -a -d cwd -p "$pid" -Fn 2>/dev/null | sed -n 's/^n//p' | head -1)
    what=$(printf '%s\n' "$args" | sed -E 's/^.*unity-gate\.sh [^ ]+ //')
    [ -n "$priority" ] || priority=$(printf '%s\n' "$args" | sed -nE 's/^.*unity-gate\.sh ([^ ]+) .*/\1/p')
    [ -n "$args" ] || { where="not visible from this process"; what="?"; }
  fi
  printf 'priority %s  pid %s  %s  $ %s' "${priority:-?}" "$pid" "${where:-?}" "${what:-?}"
}

status() {
  local used limit marker entry name pid count=0 waiting=0 line project
  load_override
  used=$(n 2>/dev/null); limit=$(lim 2>/dev/null)
  for entry in "$WAIT"/*; do [ -e "$entry" ] && waiting=$((waiting + 1)); done
  echo "unity-gate: ${used:-?} of ${limit:-?} slots in use, $waiting waiting (state in $STATE)"
  if is_gentle; then
    echo "GENTLE: $(busy_line)"
    echo "  tools/test.sh and tools/verify.sh --fast start with $(gentle_terms)"
    echo "  shots, builds and verify without --fast wait until tools/unity-gate.sh free; runs already holding a slot go on"
  elif is_busy; then
    echo "HOLD: $(busy_line)"
    echo "  no new run starts until tools/unity-gate.sh free (or the file is deleted); runs already holding a slot go on"
  else
    echo "hold: none; tools/unity-gate.sh busy [reason] holds every new run while the owner uses the PC"
  fi
  sees_processes || echo "  warning: this process cannot see other processes (the Claude Code sandbox hides them), so the slot count is too low and names are missing; run status outside the sandbox"
  echo "running:"
  for marker in "$RUNNING"/*; do
    [ -e "$marker" ] || continue
    pid="${marker##*/}"; count=$((count + 1))
    echo "  held $(span "$(age "$marker")")  $(describe "$pid")$(gentle_note "$pid")"
  done
  [ $count -gt 0 ] || echo "  nobody"
  echo "waiting, next first:"
  count=0
  for name in $(ls "$WAIT" 2>/dev/null | sort -n); do
    entry="$WAIT/$name"; count=$((count + 1))
    case "$name" in
      *.*.*) line=$(describe "${name##*.}") ;;
      *) pid=$(old_gate_pids "$name" | head -1)
         if [ -n "$pid" ]; then line=$(describe "$pid" "$name"); else line="priority $name  no process found for this entry (from the old /tmp gate; removed by the next waiter when over a minute old)"; fi ;;
    esac
    echo "  waited $(span "$(age "$entry")")  $line"
  done
  [ $count -gt 0 ] || echo "  nobody"
  echo "Unity batch or editor processes, one line per project:"
  count=0
  while read -r project; do
    [ -n "$project" ] || continue
    count=$((count + 1)); echo "  ${project#projectPath }"
  done < <(unity_projects)
  [ $count -gt 0 ] || echo "  none"
  if [ -f "$OVERRIDE" ]; then echo "limit: $limit, from the override file $OVERRIDE"
  else echo "limit: $limit (battery ${BATTERY:-?}%, AC $([ "${ON_AC:-0}" -gt 0 ] && echo yes || echo no) at ${WATTS:-?} W, swap ${SWAP:-?} MB, memory free ${FREE:-?}%)"; fi
}

gate_exit() {
  local code=$1 now outcome
  [ $HAVE_LOCK -eq 1 ] && unlock
  if [ "$RECORDED" -eq 0 ]; then
    now=$(date +%s)
    if [ -n "$running_since" ]; then outcome="interrupted while running"
    elif [ "$code" -eq 75 ]; then outcome="gave up"
    else outcome="interrupted while waiting"; fi
    record_run "$priority" "$started" "${running_since:-$now}" "$now" "$code" "$command" "$outcome"
  fi
  rm -f "$entry" "$RUNNING/$$" "$INFO/$$"
}

RECORDED=1
priority= started= entry= running_since= command=

run() {
  priority=$1; shift
  case "$priority" in ''|*[!0-9]*) usage ;; esac
  [ $# -ge 1 ] || usage
  if holder >/dev/null; then exec "$@"; fi
  if ! sees_processes || ! mkdir -p "$WAIT" "$RUNNING" "$INFO" "$GUARD" 2>/dev/null || ! [ -w "$WAIT" ]; then
    echo "unity-gate: cannot see other processes or cannot write the queue in $STATE, so the command did not run. The Claude Code sandbox causes both; run the command outside it." >&2
    exit 73
  fi
  local name save stamp code waited limit told=0 gentle=0 unready=0 mask use cpus list how
  command="$*"
  save="${UNITY_GATE_SAVE:-}"
  [ -n "$save" ] || save=$(player_save) || exit 1
  started=$(date +%s)
  name="$priority.$started.$$"
  entry="$WAIT/$name"
  printf 'priority=%s\ncheckout=%s\ncommand=%s\nqueued=%s\n' "$priority" "$PWD" "$*" "$started" > "$INFO/$$"
  RECORDED=0
  trap 'gate_exit $?' EXIT
  trap 'exit 143' TERM
  trap 'exit 130' INT
  trap 'exit 129' HUP
  : > "$entry"
  echo "unity-gate: queued at priority $priority; tools/unity-gate.sh status shows the queue" >&2
  while true; do
    gentle=0; unready=0
    if is_gentle && needs_no_gpu "$@"; then
      if gentle_ready; then gentle=1; else unready=1; fi
    fi
    if is_busy && [ $gentle -eq 0 ]; then
      if [ $told -eq 0 ] && [ $unready -eq 1 ]; then
        echo "unity-gate: waiting, $(busy_line); gentle mode cannot start \"$*\" lowered: $GENTLE_PROBLEM. It waits for tools/unity-gate.sh free" >&2
      elif [ $told -eq 0 ] && is_gentle; then
        echo "unity-gate: waiting, $(busy_line); gentle mode starts only runs that need no GPU (tools/test.sh, tools/verify.sh --fast), not \"$*\"; tools/unity-gate.sh free lets it go" >&2
      elif [ $told -eq 0 ]; then
        echo "unity-gate: waiting, $(busy_line); tools/unity-gate.sh free lets runs go" >&2
      fi
      told=1
    else
      [ $told -eq 1 ] && echo "unity-gate: $([ $gentle -eq 1 ] && echo 'the PC is in gentle mode now' || echo 'the PC is free again')" >&2
      told=0
      load_override
      limit=$(lim)
      lock
      prune
      if [ "$(first)" = "$name" ] && [ "$(n)" -lt "$limit" ]; then
        : > "$RUNNING/$$"; rm -f "$entry"; unlock; break
      fi
      unlock
    fi
    waited=$(($(date +%s) - started))
    if [ "$MAX_WAIT" -gt 0 ] && [ "$waited" -ge "$MAX_WAIT" ]; then
      echo "unity-gate: no slot after $(span "$waited") (UNITY_GATE_MAX_WAIT=$MAX_WAIT); the command did not run" >&2
      exit 75
    fi
    sleep "$POLL"
  done
  running_since=$(date +%s)
  echo "unity-gate: slot after $(span $((running_since - started)))" >&2
  if [ $gentle -eq 1 ]; then
    export UNITY_GENTLE=1
    if read -r mask use cpus list how < <(gentle_mask); then export UNITY_GENTLE_MASK=$mask; else unset UNITY_GENTLE_MASK; fi
    echo "gentle=$(gentle_terms)" >> "$INFO/$$"
    echo "unity-gate: gentle run ($(busy_line)): Unity starts with $(gentle_terms); tests marked [Category(\"Graphics\")] are skipped" >&2
  fi
  stamp="$(date +%Y%m%d-%H%M%S)-p$priority-$$"
  [ -f "$save" ] && cp -p "$save" "$GUARD/$stamp.json"
  "$@"
  code=$?
  RECORDED=1
  record_run "$priority" "$started" "$running_since" "$(date +%s)" "$code" "$command" ran
  if [ -f "$GUARD/$stamp.json" ] && ! cmp -s "$save" "$GUARD/$stamp.json"; then
    [ -f "$save" ] && cp -p "$save" "$GUARD/$stamp.after.json"
    echo "$(date) PRIO $priority: player save changed during the run (kept both copies, save NOT touched)" >> "$GUARD/changed.log"
    echo "unity-gate: the player save changed during this run; the copy from before is $GUARD/$stamp.json" >&2
  fi
  exit $code
}

case "${1:-}" in
  status) status ;;
  held) holder >/dev/null ;;
  busy) shift; busy "$@" ;;
  free) free ;;
  history) shift; [ $# -le 1 ] || usage; history "${1:-}" ;;
  ''|-h|--help) usage ;;
  *) run "$@" ;;
esac
