import os
import shutil
import subprocess
import tempfile
from pathlib import Path

app = Path("build/Nailmates").resolve()
with tempfile.TemporaryDirectory() as temp:
    home = Path(temp)
    env = dict(os.environ, XDG_DATA_HOME=temp, HOME=temp, WINEPREFIX=temp+"/test")
    root = home/"modded game"
    managed = root/"hollow_knight_Data/Managed"
    for file in ("Assembly-CSharp.dll","Mods/SharedBoss/SharedBoss.dll","Mods/HKMP/HKMP.dll","Mods/HkmpPouch/HkmpPouch.dll"):
        dest = managed/file
        dest.parent.mkdir(parents=True,exist_ok=True)
        dest.write_bytes(b"MZ Modding SharedBoss")
    launcher = home/"nailmates"
    launcher.mkdir()
    (launcher/"game").write_text(str(root))
    native = root/"hollow_knight.x86_64"
    native.write_text('#!/bin/sh\npwd > launched\n')
    native.chmod(0o755)
    subprocess.run([app,"--play"],env=env,check=True)
    assert (root/"launched").read_text().strip()==str(root)
    print("Selected native path and cwd passed")
    native.unlink()
    (root/"hollow_knight.exe").touch()
    runner = home/"wine"
    runner.write_text('#!/bin/sh\necho "$1" > launched\n')
    runner.chmod(0o755)
    env["PATH"]=temp+":"+env["PATH"]
    subprocess.run([app,"--play"],env=env,check=True)
    assert (root/"launched").read_text().strip()==str(root/"hollow_knight.exe")
    print("Selected Wine path and cwd passed")
    import runpy
    module = runpy.run_path("installer/linux/__main__.py")
    (managed/"Mods/SharedBoss/SharedBoss.dll").unlink()
    for path in (root,home/"absent"):
        try:
            module["launch"](path)
        except ValueError:
            continue
        raise AssertionError("Unexpected fallback")
    print("Missing game and missing mod refused")
    library = home/".local/share/Steam/steamapps"
    steamgame = library/"common/Hollow Knight"
    steamgame.mkdir(parents=True)
    (library/"appmanifest_367520.acf").write_text('"installdir" "Hollow Knight"')
    (library/"libraryfolders.vdf").write_text(f'"path" "{library.parent}"')
    route = module["steam_command"]
    route.__globals__["HOME"] = home
    assert route(steamgame)==["steam","-applaunch","367520"]
    flat = home/".var/app/com.valvesoftware.Steam/.local/share/Steam/steamapps"
    shutil.copytree(library,flat)
    (flat/"libraryfolders.vdf").write_text(f'"path" "{flat.parent}"')
    assert route(flat/"common/Hollow Knight")==["flatpak","run","com.valvesoftware.Steam","-applaunch","367520"]
    print("Both Steam clients routed independently")
    (flat/"libraryfolders.vdf").write_text(f'"path" "{library.parent}"')
    assert route(flat/"common/Hollow Knight")[0]=="flatpak"
    external = home/"External Drive/steamapps"
    shutil.copytree(library,external)
    (library/"libraryfolders.vdf").write_text(f'"path" "{external.parent}"')
    try:
        route(external/"common/Hollow Knight")
        raise AssertionError("Multiple copies in one client accepted")
    except ValueError:
        pass
    (library/"appmanifest_367520.acf").unlink()
    assert route(external/"common/Hollow Knight")[0]=="steam"
    (flat/"libraryfolders.vdf").write_text(f'"path" "{external.parent}"')
    try:
        route(external/"common/Hollow Knight")
        raise AssertionError("Ambiguous ownership accepted")
    except ValueError:
        pass
    print("Flatpak sandbox paths, external library and ambiguous installs passed")
