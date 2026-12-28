UNITY_TOOLS="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

unity_on_wsl() {
  case "${UNITY_WSL:-}" in
    0) return 1 ;;
    '') grep -qi microsoft /proc/version 2>/dev/null ;;
    *) return 0 ;;
  esac
}

windows_editor() {
  local version
  version=$(sed -n 's/^m_EditorVersion: //p' "$UNITY_TOOLS/../ProjectSettings/ProjectVersion.txt" 2>/dev/null | tr -d '\r')
  [ -n "$version" ] && printf '%s\n' "${UNITY_WINDOWS_EDITORS:-/mnt/d/Unity/Editors}/$version/Editor/Unity.exe"
}

if [ -z "${UNITY:-}" ] && unity_on_wsl; then
  UNITY_DEFAULT_EXE=$(windows_editor)
  [ -n "$UNITY_DEFAULT_EXE" ] && [ -f "$UNITY_DEFAULT_EXE" ] && UNITY="$UNITY_DEFAULT_EXE"
fi
UNITY="${UNITY:-/Applications/Unity/Hub/Editor/6000.6.10f1/Unity.app/Contents/MacOS/Unity}"
UNITY_ENV_VARS=(VUONTRA_SHOTS VUONTRA_SHOT_NAMES_ONLY VUONTRA_MONETIZATION VUONTRA_ANDROID_KEYSTORE/p VUONTRA_ANDROID_KEYSTORE_PASSWORD VUONTRA_ANDROID_KEY_ALIAS VUONTRA_ANDROID_KEY_PASSWORD)
UNITY_PROCESS='^(/Applications/Unity/Hub/Editor/[^ ]*/Unity\.app/Contents/MacOS/Unity|/init /mnt/[a-z]/.*/Unity\.exe) '

case "$UNITY" in
  *.exe) export UNITY_EXE="$UNITY"; UNITY=unity_wsl ;;
esac
if [ "${UNITY_GENTLE:-0}" = 1 ] && [ "$UNITY" != unity_gentle ]; then export UNITY_PLAIN="$UNITY"; UNITY=unity_gentle; fi

unity_gentle() {
  local arg previous= project= log
  if [ -z "${UNITY_EXE:-}" ]; then "$UNITY_PLAIN" -nographics "$@"; return; fi
  for arg in "$@"; do [ "$previous" = -projectPath ] && project=$arg; previous=$arg; done
  log="${UNITY_GENTLE_LOG:-${project:-$PWD}/Logs/gentle-unity.log}"
  mkdir -p "$(dirname "$log")"
  if [ -z "${UNITY_GENTLE_MASK:-}" ]; then
    echo "gentle: refused: no CPU mask for Unity.exe, so Unity did not start; tools/unity-gate.sh status says why" | tee "$log" >&2
    return 75
  fi
  if [ ! -f "$UNITY_TOOLS/windows/gentle-unity.ps1" ]; then
    echo "gentle: refused: tools/windows/gentle-unity.ps1 is missing, so Unity did not start" | tee "$log" >&2
    return 75
  fi
  UNITY_WSL_LAUNCH=gentle_launch unity_wsl -nographics "$@" > "$log" 2>&1
}

gentle_launch() {
  local script="$UNITY_TOOLS/windows/gentle-unity.ps1" exe=$UNITY_EXE encoded
  if command -v wslpath >/dev/null 2>&1; then script=$(wslpath -w "$script"); exe=$(wslpath -w "$exe"); fi
  encoded=$(printf '%s\n' "$@" | base64 | tr -d '\n')
  "${UNITY_GENTLE_POWERSHELL:-/mnt/c/Windows/System32/WindowsPowerShell/v1.0/powershell.exe}" -NoProfile -NonInteractive \
    -ExecutionPolicy Bypass -File "$script" -Exe "$exe" -Mask "$UNITY_GENTLE_MASK" -Priority "${UNITY_GENTLE_PRIORITY:-BelowNormal}" \
    -Arguments "$encoded"
}

gentle_refusal() {
  [ "${UNITY_GENTLE:-0}" = 1 ] && grep -m1 '^gentle: refused' "$PWD/Logs/gentle-unity.log" 2>/dev/null
}

unity_wsl() {
  local arg args=() shared
  if ! command -v wslpath >/dev/null 2>&1; then "${UNITY_WSL_LAUNCH:-$UNITY_EXE}" "$@"; return; fi
  shared=$(IFS=:; printf '%s' "${UNITY_ENV_VARS[*]}")
  for arg in "$@"; do
    case "$arg" in
      /*) args+=("$(wslpath -w "$arg")") ;;
      *) args+=("$arg") ;;
    esac
  done
  WSLENV="${WSLENV:+$WSLENV:}$shared" "${UNITY_WSL_LAUNCH:-$UNITY_EXE}" "${args[@]}"
}

windows_home() {
  local profile
  profile=$(cd /mnt/c 2>/dev/null && /mnt/c/Windows/System32/cmd.exe /d /c 'echo %USERPROFILE%' 2>/dev/null | tr -d '\r')
  if [ -z "$profile" ] || [ "$profile" = "%USERPROFILE%" ]; then
    echo "unity-env: UNITY is $UNITY_EXE, but cmd.exe gave no %USERPROFILE%, so the player save cannot be found" >&2
    return 1
  fi
  wslpath -u "$profile"
}

player_dir() {
  local settings="$UNITY_TOOLS/../ProjectSettings/ProjectSettings.asset" company product base
  company=$(sed -n 's/^  companyName: //p' "$settings" 2>/dev/null)
  product=$(sed -n 's/^  productName: //p' "$settings" 2>/dev/null)
  if [ -n "${UNITY_EXE:-}" ]; then base="$(windows_home)/AppData/LocalLow" || return 1
  else base="$HOME/Library/Application Support"; fi
  printf '%s\n' "$base/${company:-VuonTraTho}/${product:-Moon Rabbit Tea Garden}"
}

unity_categories() {
  local pick="!PlayMode"
  [ "${2:-}" = play ] && pick="PlayMode"
  [ "$1" -eq 1 ] && pick="$pick;!Slow"
  [ "${UNITY_GENTLE:-0}" = 1 ] && pick="$pick;!Graphics"
  CATEGORY=(-testCategory "$pick")
}

test_counts() {
  local sum
  sum=$(grep -o 'total="[0-9]*" passed="[0-9]*" failed="[0-9]*"' "$1" 2>/dev/null | head -1)
  TOTAL=$(sed -E 's/.*total="([0-9]+)".*/\1/' <<<"$sum"); PASSED=$(sed -E 's/.*passed="([0-9]+)".*/\1/' <<<"$sum"); FAILED=$(sed -E 's/.*failed="([0-9]+)".*/\1/' <<<"$sum")
  TOTAL=${TOTAL:-0}; PASSED=${PASSED:-0}; FAILED=${FAILED:-1}
}

failed_names() {
  grep -o 'name="[^"]*" fullname="[^"]*" methodname[^>]*result="Failed"' "$1" | sed -E 's/.*fullname="([^"]*)".*/  failed: \1/' | head -20
}

play_mode_due() {
  local fast=$1 filter=$2 names answer
  local ask=()
  PLAY_TOTAL=0; PLAY_PASSED=0; PLAY_PROBLEM=; PLAY_EXPECTED=0
  [ "$fast" -eq 1 ] && ask+=(--skip Slow)
  [ "${UNITY_GENTLE:-0}" = 1 ] && ask+=(--skip Graphics)
  [ -z "$filter" ] || ask+=(-- "$filter")
  names=$(python3 -I "$UNITY_TOOLS/play_tests.py" ${ask[@]+"${ask[@]}"}); answer=$?
  case $answer in
    0) PLAY_EXPECTED=$(printf '%s\n' "$names" | wc -l | tr -d ' ') ;;
    4) return 1 ;;
    3) ;;
    *) PLAY_PROBLEM="tools/play_tests.py could not list the play-mode tests"; return 1 ;;
  esac
  unity_categories "$fast" play
}

play_mode_result() {
  local code=$1 results=$2 log=$3 refusal
  if [ ! -f "$results" ]; then
    if refusal=$(gentle_refusal); then PLAY_PROBLEM="play mode: $refusal"; else PLAY_PROBLEM="play mode: no results, Unity exit $code, see ${log#"$PWD/"}"; fi
    return 1
  fi
  test_counts "$results"
  PLAY_TOTAL=$TOTAL; PLAY_PASSED=$PASSED
  if [ "$TOTAL" -lt "$PLAY_EXPECTED" ]; then PLAY_PROBLEM="play mode: Unity ran $TOTAL tests, at least $PLAY_EXPECTED were expected"
  elif [ "$FAILED" -ne 0 ]; then failed_names "$results" >&2; PLAY_PROBLEM="play mode: $FAILED failed, see ${results#"$PWD/"}"
  elif [ $code -ne 0 ]; then PLAY_PROBLEM="play mode: Unity exit $code, see ${log#"$PWD/"}"
  fi
  [ -z "$PLAY_PROBLEM" ]
}

gentle_skips() {
  local label=$1 names
  shift
  [ "${UNITY_GENTLE:-0}" = 1 ] || return 0
  if ! names=$(python3 -I "$UNITY_TOOLS/gpu_tests.py" "$@" 2>&1); then
    echo "$label: gentle run (-nographics) skips tests marked [Category(\"Graphics\")], but cannot name them: $names"
    return 0
  fi
  if [ -z "$names" ]; then echo "$label: gentle run (-nographics), no test in this run needs the GPU"; return 0; fi
  echo "$label: gentle run (-nographics) skips $(printf '%s\n' "$names" | wc -l | tr -d ' ') tests marked [Category(\"Graphics\")]; run them when the PC is free:"
  printf '%s\n' "$names" | sed 's/^/  skipped: /'
}

file_time() { stat -c %Y "$1" 2>/dev/null || stat -f %m "$1"; }

unity_editor_open() {
  local project=${1:-$(cd "$UNITY_TOOLS/.." && pwd)} lock script answer code
  lock="$project/Temp/UnityLockfile"
  [ -f "$lock" ] || return 1
  if [ -n "${UNITY_EXE:-}" ]; then
    script="$UNITY_TOOLS/windows/editor-lock.ps1"
    if command -v wslpath >/dev/null 2>&1; then script=$(wslpath -w "$script"); lock=$(wslpath -w "$lock"); fi
    answer=$(cd /mnt/c 2>/dev/null; "${UNITY_LOCK_POWERSHELL:-/mnt/c/Windows/System32/WindowsPowerShell/v1.0/powershell.exe}" \
      -NoProfile -NonInteractive -ExecutionPolicy Bypass -File "$script" -Path "$lock" 2>&1)
    code=$?
    case $code in
      0) return 0 ;;
      1) return 1 ;;
      *) echo "unity-env: could not test the lock on $lock (exit $code${answer:+: $(printf '%s' "$answer" | tr -d '\r')}); counting the Editor as closed, and Unity refuses a project it holds anyway" >&2; return 1 ;;
    esac
  fi
  pgrep -if "Unity.app/Contents/MacOS/Unity .*-projectPath $project( |\$)" >/dev/null
}
