#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
G=${1:?Pass the absolute path to hollow_knight_Data/Managed}
mkdir -p build/SharedBoss
compiler="$(dotnet --list-sdks | tail -1 | awk '{gsub(/[][]/,"",$2);print $2"/"$1"/Roslyn/bincore/csc.dll"}')"
refs=(); for f in mscorlib System System.Core System.IO.Compression UnityEngine.JSONSerializeModule netstandard Assembly-CSharp MMHOOK_Assembly-CSharp UnityEngine UnityEngine.CoreModule UnityEngine.UI UnityEngine.UIModule UnityEngine.IMGUIModule UnityEngine.Physics2DModule UnityEngine.ImageConversionModule UnityEngine.InputLegacyModule UnityEngine.TextRenderingModule UnityEngine.ScreenCaptureModule MonoMod.RuntimeDetour PlayMaker Mods/HKMP/HKMP Mods/HkmpPouch/HkmpPouch;do refs+=("-r:$G/$f.dll");done

art=()
for f in art/*.png; do art+=("-resource:$f,${f##*/}"); done
dotnet "$compiler" -nologo -target:library -nostdlib -deterministic -out:build/SharedBoss/SharedBoss.dll "${refs[@]}" "${art[@]}" src/*.cs
