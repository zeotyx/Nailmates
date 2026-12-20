#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
mcs -r:System.Drawing -r:System.Windows.Forms -r:System.IO.Compression -resource:build/SharedBoss/SharedBoss.dll,SharedBoss.dll -resource:installer/vault.png,vault.png -resource:installer/nail.cur,nail.cur -resource:installer/nail-active.cur,nail-active.cur -target:winexe -out:build/Nailmates-Setup-0.21.1.exe -r:System.Web.Extensions installer/Setup.cs installer/Manage.cs installer/Window.cs
