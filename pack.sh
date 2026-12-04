#!/usr/bin/env bash
set -euo pipefail

PROJECT="Nxa.Avalonia.Controls/Nxa.Avalonia.Controls.csproj"
OUTPUT="./artifacts"

echo "Building library..."
dotnet build "$PROJECT" -c Release

echo "Packing library..."
dotnet pack "$PROJECT" -c Release --no-build -o "$OUTPUT"

echo "Package created:"
find "$OUTPUT" -maxdepth 1 -name "*.nupkg" -print
