set -eu
fixture=${1:?Supply an expendable normal save with Godhome unlocked}; mkdir -p build/260
G="$HOME/.local/share/Steam/steamapps/common/Hollow Knight/hollow_knight_Data/Managed"
Q=$(mktemp -d /tmp/nm22-XXXXXXXX); echo "$Q" >build/260/path
refs=(); for f in mscorlib System System.Core netstandard PlayMaker Assembly-CSharp MMHOOK_Assembly-CSharp UnityEngine UnityEngine.CoreModule UnityEngine.IMGUIModule UnityEngine.Physics2DModule UnityEngine.InputLegacyModule UnityEngine.ScreenCaptureModule Modding; do if test -f "$G/$f.dll";then refs+=("-r:$G/$f.dll");fi;done
compiler="$(dotnet --list-sdks | tail -1 | awk '{gsub(/[][]/,"",$2);print $2"/"$1"/Roslyn/bincore/csc.dll"}')"
dotnet "$compiler" -nologo -target:library -nostdlib "${refs[@]}" -out:"$Q/Probe.dll" tests/qa26/Probe.cs
for role in Host Guest;do
 game="$Q/$role"; prefix="$Q/p$role"
 mkdir -p "$game/hollow_knight_Data/Managed/Mods/"{SharedBoss,Probe}
 for f in "$G"/../../*;do if [ "$(basename "$f")" != hollow_knight_Data ];then ln -s "$f" "$game/";fi;done
 for f in "$G"/../*;do if [ "$(basename "$f")" != Managed ];then ln -s "$f" "$game/hollow_knight_Data/";fi;done
 M="$game/hollow_knight_Data/Managed"
 for f in "$G"/*.dll;do ln -s "$f" "$M/";done
 for mod in HKMP HkmpPouch;do mkdir "$M/Mods/$mod";cp "$G/Mods/$mod/$mod.dll" "$M/Mods/$mod/";done
 source=build/SharedBoss/SharedBoss.dll;cp "$source" "$M/Mods/SharedBoss/"
 cp "$Q/Probe.dll" "$M/Mods/Probe/"
 mkdir "$prefix"; WINEPREFIX="$prefix" WINEDEBUG=-all wineboot -i
 save="$prefix/drive_c/users/$USER/AppData/LocalLow/Team Cherry/Hollow Knight"
 mkdir -p "$save"
 cp "$fixture" "$save/user2.dat"
 (cd "$game"; env QAOUT="Z:$Q/" HKROLE=$role WINEDEBUG=-all WINEPREFIX="$prefix" timeout 400 wine hollow_knight.exe -screen-fullscreen 0 -screen-width 960 -screen-height 540 -logFile "$role.log" >console 2>&1) &
done
wait
python3 tests/qa26/measure.py
python3 tests/qa26/check.py "$fixture"
