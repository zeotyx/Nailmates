#!/bin/bash
set -eu
cd "$(dirname "$0")/.."
app=build/Nailmates
cc -Os -s -o "$app" installer/linux/launcher.c
python3 - <<'PY'
import zipfile
with zipfile.ZipFile("build/Nailmates","a",zipfile.ZIP_DEFLATED) as z:
    for name in ["installer/linux/__main__.py","installer/vault.png","docs/images/nail.png","docs/images/nail-active.png","build/SharedBoss/SharedBoss.dll"]:
        z.write(name,name.split("/")[-1])
PY
tar -czf build/Nailmates-0.21.1-Linux-x86_64-r2.tar.gz -C build Nailmates
