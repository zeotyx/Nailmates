#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
mcs -r:System.Drawing -r:System.Windows.Forms -r:System.IO.Compression -resource:build/SharedBoss/SharedBoss.dll,SharedBoss.dll -target:winexe -out:build/Nailmates-Setup-0.21.0.exe installer/Setup.cs
