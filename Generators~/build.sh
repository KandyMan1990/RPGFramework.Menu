#!/bin/bash
# Builds the menu command generator into Runtime/Generators, or into the path given, with a Unity install's own
# compiler: the newest under /Applications/Unity/Hub/Editor, or UNITY_ROOT's. It targets .NET Standard 2.0, as Unity
# asks of a generator, against Roslyn 5.0 (Microsoft.CodeAnalysis.CSharp 5.0.0 in the NuGet cache) and the
# System.Collections.Immutable the install carries. The build is deterministic, so the same source and compiler give
# the same bytes, which is how verify.sh checks the committed DLL against this folder.
#
#   build.sh [output.dll]
set -euo pipefail

HERE=$(cd "$(dirname "$0")" && pwd)
OUTPUT="${1:-$HERE/../Runtime/Generators/RPGFramework.Menu.Generators.dll}"
UNITY_ROOT="${UNITY_ROOT:-$(ls -d /Applications/Unity/Hub/Editor/* 2>/dev/null | sort -V | tail -1)}"
SCRIPTING="$UNITY_ROOT/Unity.app/Contents/Resources/Scripting"
PACKAGES="${NUGET_PACKAGES:-$HOME/.nuget/packages}"

DOTNET="$SCRIPTING/DotNetSdk/dotnet"
CSC=$(ls "$SCRIPTING"/DotNetSdk/sdk/*/Roslyn/bincore/csc.dll 2>/dev/null | sort -V | tail -1)
NETSTANDARD=$(ls "$SCRIPTING"/DotNetSdk/sdk/*/ref/netstandard.dll 2>/dev/null | sort -V | tail -1)
IMMUTABLE="$SCRIPTING/BCLExtensions/TargetingPacks/netstandard2.1/ref/System.Collections.Immutable.dll"
ROSLYN="$PACKAGES/microsoft.codeanalysis.common/5.0.0/lib/netstandard2.0/Microsoft.CodeAnalysis.dll"
ROSLYN_CSHARP="$PACKAGES/microsoft.codeanalysis.csharp/5.0.0/lib/netstandard2.0/Microsoft.CodeAnalysis.CSharp.dll"

for f in "$DOTNET" "$CSC" "$NETSTANDARD" "$IMMUTABLE" "$ROSLYN" "$ROSLYN_CSHARP"; do
    [ -f "$f" ] || { echo "build.sh: missing $f" >&2; exit 1; }
done

mkdir -p "$(dirname "$OUTPUT")"

"$DOTNET" exec "$CSC" -nologo -noconfig -nostdlib -deterministic -optimize+ -debug- -warnaserror \
    -nowarn:1701,1702 -target:library -out:"$OUTPUT" \
    -r:"$NETSTANDARD" -r:"$IMMUTABLE" -r:"$ROSLYN" -r:"$ROSLYN_CSHARP" \
    "$HERE"/*.cs
