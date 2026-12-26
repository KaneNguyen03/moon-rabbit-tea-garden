#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")"
if [ -z "${DOTNET:-}" ]; then
  DOTNET=$(command -v dotnet || true)
  if [ -z "$DOTNET" ] && [ -n "$(command -v wslpath)" ]; then
    . ../unity-env.sh
    UNITY_DOTNET="$(dirname "${UNITY_EXE:-$UNITY}")/Data/DotNetSdk/dotnet.exe"
    [ -f "$UNITY_DOTNET" ] && DOTNET="$UNITY_DOTNET"
  fi
  DOTNET="${DOTNET:-/Applications/Unity/Hub/Editor/6000.6.10f1/Unity.app/Contents/Resources/Scripting/DotNetSdk/dotnet}"
fi
if [ "${1:-}" = "--which" ]; then printf '%s\n' "$DOTNET"; exit 0; fi
mkdir -p obj
{
  echo '<Project><ItemGroup>'
  for f in ../../Assets/Tests/EditMode/*.cs; do
    grep -qE 'UnityEngine|UnityEditor|VuonTra\.Game|VuonTra\.EditorTools' "$f" || echo "    <Compile Include=\"$f\" />"
  done
  echo '</ItemGroup></Project>'
} > obj/pure-tests.props
echo "core-tests: $(grep -c Compile obj/pure-tests.props) test files without Unity references"
"$DOTNET" test CoreTests.csproj --nologo -v q --logger "console;verbosity=minimal" "$@"
