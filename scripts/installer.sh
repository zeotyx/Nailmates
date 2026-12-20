#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
version=$(sed -n 's/^ internal const string Current="\([0-9.]*\)";/\1/p' installer/Manage.cs)
mcs -r:System.Drawing -r:System.Windows.Forms -r:System.IO.Compression -resource:build/SharedBoss/SharedBoss.dll,SharedBoss.dll -resource:installer/vault.png,vault.png -resource:installer/nail.cur,nail.cur -resource:installer/nail-active.cur,nail-active.cur -target:winexe -out:"build/Nailmates-Setup-$version.exe" -r:System.Web.Extensions installer/Setup.cs installer/Manage.cs installer/Window.cs
mcs -out:build/VerifyMetadata.exe installer/VerifyMetadata.cs
mono build/VerifyMetadata.exe "build/Nailmates-Setup-$version.exe" "$version"
