#!/usr/bin/env bash
# Run from the Unity project root, with Unity closed: bash build-macos.sh 1.0.0
set -euo pipefail
ROOT="$(cd "$(dirname "$0")" && pwd)"
VERSION="${1:-}"
if [[ ! "$VERSION" =~ ^[0-9]+\.[0-9]+\.[0-9]+$ ]]; then
  echo "Usage: bash build-macos.sh 1.0.0"
  exit 2
fi
if [[ ! -f "$ROOT/ProjectSettings/ProjectVersion.txt" ]]; then
  echo "Put this script in the Unity project root." >&2
  exit 2
fi
EDITOR_VERSION="$(sed -n 's/^m_EditorVersion: *//p' "$ROOT/ProjectSettings/ProjectVersion.txt" | head -n 1 | tr -d '\r')"
UNITY="${UNITY_PATH:-/Applications/Unity/Hub/Editor/$EDITOR_VERSION/Unity.app/Contents/MacOS/Unity}"
if [[ ! -x "$UNITY" ]]; then
  echo "Unity $EDITOR_VERSION not found. Set UNITY_PATH to your Unity executable." >&2
  exit 2
fi
if ! command -v xmllint >/dev/null 2>&1 || ! command -v ditto >/dev/null 2>&1; then
  echo "This macOS release script needs xmllint and ditto." >&2
  exit 2
fi
STAMP="$(date +%Y%m%d-%H%M%S)"
RUN="$ROOT/Builds/ProjectHorizon-v$VERSION-$STAMP"
mkdir -p "$ROOT/Builds"
mkdir "$RUN"
APP="$RUN/ProjectHorizon-v$VERSION-macOS.app"
RESULT="$RUN/test-results.xml"
echo "Running Edit Mode tests (logs will be saved under $RUN)"
"$UNITY" -batchmode -nographics -projectPath "$ROOT" -buildTarget StandaloneOSX -runTests -testPlatform EditMode -assemblyNames Horizon.EditModeTests \
    -testResults "$RESULT" -logFile "$RUN/test.log"
# The XML is required, and the overall result and test counts must indicate success.
[[ -s "$RESULT" ]] || { echo "No test report. Build stopped." >&2; exit 1; }
OUTCOME="$(xmllint --xpath 'string(/test-run/@result)' "$RESULT")"
COUNT="$(xmllint --xpath 'string(/test-run/@passed)' "$RESULT")"
FAILED="$(xmllint --xpath 'string(/test-run/@failed)' "$RESULT")"
if [[ "$OUTCOME" != "Passed" || ! "$COUNT" =~ ^[0-9]+$ || "$COUNT" -lt 13 || "$FAILED" != "0" ]]; then
  echo "Tests did not pass. Build stopped; see $RESULT." >&2
  exit 1
fi
echo "$COUNT tests passed. Building macOS app..."
"$UNITY" -batchmode -quit -projectPath "$ROOT" -buildTarget StandaloneOSX -executeMethod HorizonMacBuild.Build \
    -horizonOutput "$APP" -horizonVersion "$VERSION" -logFile "$RUN/build.log"
[[ -d "$APP/Contents/MacOS" ]] || { echo "No app produced. See build.log." >&2; exit 1; }
ditto -c -k --sequesterRsrc --keepParent "$APP" "$RUN/ProjectHorizon-v$VERSION-macOS.zip"
printf 'Version: %s\nUnity: %s\nTests passed: %s\nBuild: succeeded\n' "$VERSION" "$EDITOR_VERSION" "$COUNT" > "$RUN/release-summary.txt"
echo "Release saved in $RUN"
