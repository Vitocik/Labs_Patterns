#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
dotnet restore TrajectoryMovementLab.sln
dotnet run --project src/Presentation.Console/Presentation.Console.csproj
