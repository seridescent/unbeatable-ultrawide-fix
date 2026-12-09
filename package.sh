#!/usr/bin/env bash
# Build UltrawideFix and zip it in the layout users merge into their game folder:
#   dist/UltrawideFix-<version>.zip -> BepInEx/plugins/UltrawideFix/UltrawideFix.dll
# Needs `dotnet` (on macOS/Linux: nix shell nixpkgs#dotnet-sdk_8). Pass MSBuild
# properties through, e.g. ./package.sh -p:GamePath=/path/to/UNBEATABLE
set -euo pipefail
cd "$(dirname "$0")"
version=$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' UltrawideFix.csproj)
stage=$(mktemp -d)
trap 'rm -rf "$stage"' EXIT
dotnet build -c Release -o "$stage/build" "$@"
mkdir -p "$stage/zip/BepInEx/plugins/UltrawideFix" dist
cp "$stage/build/UltrawideFix.dll" "$stage/zip/BepInEx/plugins/UltrawideFix/"
rm -f "dist/UltrawideFix-$version.zip"
(cd "$stage/zip" && zip -qr - BepInEx) > "dist/UltrawideFix-$version.zip"
unzip -l "dist/UltrawideFix-$version.zip"
