#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
version=$(awk '/^m_EditorVersion:/ {print $2}' ProjectSettings/ProjectVersion.txt)
editor=${UNITY_EDITOR:-"$HOME/Unity/Hub/Editor/$version/Editor/Unity"}
if [[ ! -x "$editor" ]]; then
    echo "Set UNITY_EDITOR to the Unity $version executable" >&2
    exit 1
fi
mkdir -p Logs
args=(-projectPath "$PWD" -batchmode -nographics)
case "${1:-open}" in
    open) exec "$editor" -projectPath "$PWD" ;;
    prepare) args+=(-quit -executeMethod GreenFields.Editor.BuildFarm.Prepare) ;;
    web) args+=(-quit -buildTarget WebGL -executeMethod GreenFields.Editor.BuildFarm.Web) ;;
    EditMode|PlayMode) args+=(-runTests -testPlatform "$1" -testResults "$PWD/Logs/$1.xml") ;;
    *) echo "Usage: $0 [open|prepare|EditMode|PlayMode|web]" >&2; exit 2 ;;
esac
exec "$editor" "${args[@]}" -logFile "$PWD/Logs/$1.log"
