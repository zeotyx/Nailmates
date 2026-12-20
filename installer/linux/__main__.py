"""Per-user GTK launcher for Steam app 367520."""
import fcntl
import hashlib
import io
import json
import os
from pathlib import Path
import re
import shutil
import subprocess
import sys
import tempfile
import threading
import urllib.request
import zipfile

HOME = Path.home()
DATA = Path(os.environ.get("XDG_DATA_HOME") or HOME / ".local/share")
APP = DATA / "nailmates"
ENTRY = DATA / "applications/nailmates.desktop"
SELF = Path(sys.argv[0]).resolve()
MOD = "Mods/SharedBoss/SharedBoss.dll"
VERSION = "1.5.78.11833"
API = "https://github.com/hk-modding/api/releases/download/1.5.78.11833-77/moddingapi.v77."
PACKAGES = {
    "linux": (API+"linux.zip", "5d2327d76b2c48e2694e43e90689d867eaa9ac1d9e6fd2998c93087de7b61ddb"),
    "windows": (API+"windows.zip", "bc9f0db3d0916b05cd5a2420bb602fb1b239ce3ff6c289fd84bffb682fb8f1d6"),
    "HKMP": ("https://github.com/Extremelyd1/HKMP/releases/download/v2.4.3/HKMP.zip","1a31d197e4a843d012daabfa940298ac58f1502bda51e9611d875a8a62e70948"),
    "HkmpPouch": ("https://github.com/PrashantMohta/HkmpPouch/releases/download/v2.0.0r/HkmpPouch.zip","654782b5ffb2a79eeb008d5e39d287b8e55addb9695e8aeb598efc828c2b9e42"),
}


def digest(data):
    return hashlib.sha256(data).hexdigest()


def asset(name):
    with zipfile.ZipFile(SELF) as z:
        return z.read(name)


def atomic(path, data, mode=0o644):
    path.parent.mkdir(parents=True, exist_ok=True)
    with tempfile.NamedTemporaryFile(dir=path.parent, delete=False) as f:
        temp = Path(f.name)
        try:
            f.write(data)
            f.flush()
            os.fchmod(f.fileno(), mode)
            os.replace(temp, path)
        finally:
            temp.unlink(missing_ok=True)


def package(key):
    url, expected = PACKAGES[key]
    cache = APP / "packages" / expected
    if not cache.exists() or digest(cache.read_bytes()) != expected:
        with urllib.request.urlopen(url, timeout=40) as response:
            data = response.read(32*1024*1024)
        if digest(data) != expected:
            raise ValueError("Download verification failed for "+key)
        atomic(cache, data)
    data = cache.read_bytes()
    if digest(data) != expected:
        raise ValueError("Invalid cached package")
    return zipfile.ZipFile(io.BytesIO(data))


NATIVE = ("hollow_knight.x86_64","hollow_knight","Hollow Knight.x86_64")

def game_type(root):
    native = any((root / n).is_file() for n in NATIVE)
    proton = (root / "hollow_knight.exe").is_file()
    if native and proton:
        raise ValueError("Mixed native and Proton files. Verify your Steam installation first.")
    if not native and not proton:
        raise ValueError("Select the Steam folder containing Hollow Knight.")
    return "linux" if native else "windows"


def steam_clients():
    system = HOME/".local/share/Steam"
    flat = HOME/".var/app/com.valvesoftware.Steam/.local/share/Steam"
    clients = {}
    for client, command in [(system, ["steam"]), (HOME/".steam/steam", ["steam"]),
                            (flat, ["flatpak","run","com.valvesoftware.Steam"])]:
        client = client.resolve()
        index = client/"steamapps/libraryfolders.vdf"
        if not index.is_file():
            continue
        paths = re.findall(r'"path"\s+"([^"]+)"',index.read_text())
        # Flatpak may record its private Steam directory under the sandbox path.
        libraries = {client}
        for path in paths:
            library = Path(path).resolve()
            if client == flat.resolve() and library == system.resolve():
                library = client
            libraries.add(library)
        clients[client] = (command, sorted(libraries))
    return clients.values()


def steam_command(root):
    root = root.resolve()
    apps = root.parent.parent
    if apps.name != "steamapps" or root.parent.name != "common":
        return None
    manifest = apps/"appmanifest_367520.acf"
    if not manifest.is_file():
        raise ValueError("No Steam manifest for this folder. Check the selected library.")
    info = manifest.read_text()
    if not re.search(r'"installdir"\s+"'+re.escape(root.name)+r'"', info):
        raise ValueError("This folder does not match the Steam installation.")
    owners = []
    for command, libraries in steam_clients():
        registered = [lib/"steamapps" for lib in libraries
                      if (lib/"steamapps/appmanifest_367520.acf").is_file()]
        if apps in registered:
            if len(registered) != 1:
                raise ValueError("Multiple Hollow Knight copies in one Steam client. Check Steam Storage.")
            owners.append(command)
    if len(owners)!=1:
        raise ValueError("Cannot identify a unique Steam client for this library. Check Steam Storage.")
    return owners[0]+["-applaunch","367520"]


def launch(root):
    if not root or not root.is_absolute() or not root.is_dir():
        raise ValueError("Saved game folder is missing. Open Nailmates and choose your modded folder.")
    platform = game_type(root)
    managed = root/"hollow_knight_Data/Managed"
    required = [MOD,"Mods/HKMP/HKMP.dll","Mods/HkmpPouch/HkmpPouch.dll","Assembly-CSharp.dll"]
    for name in required:
        path = managed/name
        if not path.is_file() or path.read_bytes()[:2] != b"MZ":
            raise ValueError("Missing or invalid "+name+". Run Check and install first.")
    if b"SharedBoss" not in (managed/MOD).read_bytes() or b"Modding" not in (managed/"Assembly-CSharp.dll").read_bytes():
        raise ValueError("Nailmates or Modding API is missing. Run Check and install first.")
    env = os.environ.copy()
    cmd = steam_command(root)
    if cmd:
        exe = root/"hollow_knight.exe" if platform=="windows" else next(root/n for n in NATIVE if (root/n).is_file())
    elif platform=="linux":
        exe = next(root/n for n in NATIVE if (root/n).is_file())
        cmd = [str(exe)]
    else:
        exe = root/"hollow_knight.exe"
        wine = shutil.which("wine")
        if not wine:
            raise ValueError("Standalone Windows copies require Wine.")
        env.setdefault("WINEPREFIX",str(APP/"wine"))
        cmd = [wine,str(exe)]
    APP.mkdir(parents=True,exist_ok=True)
    with (APP/"launch.log").open("a") as log:
        print("Launching",exe,file=log,flush=True)
        return subprocess.Popen(cmd,cwd=root,env=env,stdout=log,stderr=subprocess.STDOUT,start_new_session=True)


def find():
    if (APP/"game").exists():
        root = Path((APP/"game").read_text())
        return root
    games = []
    for _, libraries in steam_clients():
        for library in libraries:
            root = library/"steamapps/common/Hollow Knight"
            if root.is_dir():
                games.append(root)
    if games:
        return next((g for g in games if (g/"hollow_knight_Data/Managed"/MOD).is_file()),games[0])
    return None


def register(root):
    target = APP/"Nailmates"
    if SELF != target:
        atomic(target, SELF.read_bytes(), 0o755)
    atomic(APP/"game", str(root).encode())
    atomic(APP/"nail.png", asset("nail-active.png"))
    exe = str(target).replace("%","%%")
    for ch in ('\\','"','`','$'):
        exe = exe.replace(ch,'\\'+ch)
    exe = exe.replace('\\','\\\\')
    atomic(ENTRY, f"""[Desktop Entry]
Type=Application
Name=Nailmates
Comment=Play or manage Hollow Knight co-op
Exec="{exe}"
Icon={APP}/nail.png
Terminal=false
Categories=Game;AdventureGame;
Keywords=Hollow Knight;Multiplayer;Co-op;
Actions=Play;

[Desktop Action Play]
Name=Play Hollow Knight
Exec="{exe}" --play
""".encode())


def snapshot(root, platform, backup):
    if platform == "windows":
        folder = root.parent.parent/"compatdata/367520/pfx/drive_c/users/steamuser/AppData/LocalLow/Team Cherry/Hollow Knight"
    else:
        folder = Path(os.getenv("XDG_CONFIG_HOME") or HOME/".config")/"unity3d/Team Cherry/Hollow Knight"
    for src in folder.glob("*.dat*"):
        if src.is_file():
            atomic(backup/"saves"/src.name, src.read_bytes(), 0o600)


def game_running():
    for path in Path("/proc").glob("[0-9]*/comm"):
        try:
            if path.read_text(errors="ignore").lower().startswith("hollow_knight"):
                return True
        except (FileNotFoundError, PermissionError, ProcessLookupError):
            continue
    return False


def install(root, report=print):
    platform = game_type(root)
    managed = root/"hollow_knight_Data/Managed"
    assembly = (managed/"Assembly-CSharp.dll").read_bytes()
    if VERSION.encode("utf-16le") not in assembly:
        raise ValueError("Select 1.5.78.11833 in Steam → Properties → Game Versions & Betas.")
    report("Checking "+("native Linux" if platform=="linux" else "Proton")+" files…")
    with package(platform) as z:
        files = {n:z.read(n) for n in z.namelist() if n.endswith((".dll",".so")) and "/" not in n}
    if assembly != files["Assembly-CSharp.dll"]:
        if platform=="windows" and digest(assembly)!="fcc01e0df1b841a8faf6b5e39f27030f63204ad02f430b3defa262134ae4e8a0":
            raise ValueError("Unknown game DLL. Verify the game in Steam first.")
        if platform=="linux" and (b'Modding' in assembly or not assembly.startswith(b'MZ')):
            raise ValueError("Unknown Linux API. Restore the original Steam files first.")
    for name in ("HKMP","HkmpPouch"):
        report("Checking "+name+"…")
        with package(name) as z:
            files[f"Mods/{name}/{name}.dll"] = z.read(name+".dll")
    files[MOD] = asset("SharedBoss.dll")
    for p in (managed/"Mods").rglob("*"):
        if p.name.lower() in ("hkmp.dll","hkmppouch.dll","sharedboss.dll","nailmates.dll") and str(p.relative_to(managed)) not in files:
            raise ValueError("Move this duplicate outside Mods first: "+str(p))
    changes = {}
    known_public = {'dcc9608cb5b213394fdeed369cb6cf8d85f32554578c83a195e8e9493c6c6986', '2f2ee76a3068bbc077e3c19b64fa20c5b7fc36f8bca44bde14e6d2665e8bff97', '138c761551e695fdf70fe63fc45fe8dc091f7ebcb5e80bd086d104692939f1f9', 'd5a2295b4adefbbf6c1fa483df17356a3eb18b59b80c245521890d878b54bcfe', '33ab1f57806362b222d63f1826dc6a5ddad2791c97994a59cd86b8207613a9c7', 'cf6f9948ade076a7176f58cffdf90931fdddb1950090ada9edcee3df849633f4', '8b1360505650f70af8c5ddb14096af6d846ec945f302ac67db33c86f8d7a71fb', 'b8a7f1f91aa5c2a591b3e93d1ac2323aa161a0a1c0b4666a54cc8c8f4c6df940', '62a617b9b3082226441927722c386e2bb1a151ffca32f3b52928ca64f925a63b'}
    custom = False
    for name, data in files.items():
        dest = managed/name
        if dest.resolve()!=managed.resolve()/name or dest.is_symlink():
            raise ValueError("Linked game file refused: "+name)
        old = dest.read_bytes() if dest.exists() else None
        if old == data:
            continue
        if old is not None and name.startswith("Mods/"):
            if name==MOD and digest(old) in known_public:
                changes[name] = old
                continue
            if name==MOD and old.startswith(b'MZ') and b'SharedBoss' in old:
                custom = True
                continue
            raise ValueError("Existing mod differs. Back it up and move it outside Mods: "+name)
        changes[name] = old
    if changes:
        if game_running():
            raise ValueError("Close Hollow Knight before installing.")
        report("Backing up saves and original files…")
        backup = Path(tempfile.mkdtemp(prefix="restore-", dir=APP))
        snapshot(root, platform, backup)
        for name, old in changes.items():
            if old is not None:
                atomic(backup/name, old)
        atomic(backup/"changed.json", json.dumps(list(changes)).encode())
        written = []
        try:
            for name in changes:
                atomic(managed/name, files[name])
                written.append(name)
            for name,data in files.items():
                if not (custom and name==MOD) and (managed/name).read_bytes()!=data:
                    raise ValueError("Verification failed: "+name)
        except Exception:
            for name in reversed(written):
                if changes[name] is None:
                    (managed/name).unlink()
                else:
                    atomic(managed/name, changes[name])
            raise
    register(root)
    return ("Existing custom mod preserved." if custom else "All 12 files verified.")+" Open Nailmates from Applications → Games."


def run(root, report=print):
    APP.mkdir(parents=True, exist_ok=True)
    with (APP/"lock").open("a") as lock:
        fcntl.flock(lock, fcntl.LOCK_EX | fcntl.LOCK_NB)
        return install(root, report)


def gui():
    import gi
    gi.require_version("Gtk","3.0")
    from gi.repository import Gtk, Gdk, GdkPixbuf, GLib

    def image(name, w, h):
        loader = GdkPixbuf.PixbufLoader()
        loader.set_size(w,h)
        loader.write(asset(name))
        loader.close()
        return loader.get_pixbuf()

    root = find()
    win = Gtk.Window(title="Nailmates")
    win.set_icon(image("nail-active.png",32,32))
    win.set_resizable(False)
    win.set_position(Gtk.WindowPosition.CENTER)
    css = Gtk.CssProvider()
    css.load_from_data(b"""
    #menu { background:#060811; }
    #menu label { color:#d5e0f5; font:16px Georgia,serif; }
    #menu #title {font:42px Georgia,serif;color:white;}
    #menu button {border:1px solid #72859c;border-radius:22px;background:#0a101d;box-shadow:none;}
    #menu button:hover, #menu button:focus {background:#233650;border-color:white;}
    #menu button:disabled label {color:#738294;}
    """)
    Gtk.StyleContext.add_provider_for_screen(Gdk.Screen.get_default(),css,600)
    menu = Gtk.Fixed()
    menu.set_name("menu")
    win.add(menu)
    menu.put(Gtk.Image.new_from_pixbuf(image("vault.png",680,484)),0,0)

    def label(text,y,h):
        obj = Gtk.Label(label=text)
        obj.set_line_wrap(True)
        obj.set_max_width_chars(58)
        obj.set_justify(Gtk.Justification.CENTER)
        obj.set_size_request(590,h)
        menu.put(obj,45,y)
        return obj

    label("Nailmates",29,48).set_name("title")
    label("Linux     ·     Hollow Knight 1.5.78.11833",75,24)
    platform = label("",134,34)
    folder = label("",171,32)
    folder.set_ellipsize(2)
    status = label("Close the game before installing. Your existing custom mod will be kept.",210,92)
    buttons = []

    def button(title,x,y,width,action):
        b = Gtk.Button.new_with_label(title)
        b.set_size_request(width,42)
        b.connect("clicked",action)
        menu.put(b,x,y)
        buttons.append(b)
        return b

    def refresh():
        folder.set_text(str(root) if root else "Choose your Hollow Knight folder")
        try:
            kind = game_type(root) if root else None
        except ValueError:
            kind = None
        platform.set_text({"windows":"Steam   /   Proton","linux":"Steam   /   Native Linux"}.get(kind,"Steam"))
        ready = bool(kind and (root/"hollow_knight_Data/Managed"/MOD).is_file())
        play.set_sensitive(ready)
        setup.set_sensitive(bool(root))
        setup.set_label("Check and install" if ready else "Install Nailmates")
        if ready and ENTRY.exists():
            status.set_text("Play opens this game through its Steam library." if root.parent.parent.name=="steamapps" else "Play opens the modded folder shown above.")

    def choose(_):
        nonlocal root
        d = Gtk.FileChooserDialog(title="Hollow Knight",transient_for=win,action=Gtk.FileChooserAction.SELECT_FOLDER)
        d.add_buttons("Cancel",Gtk.ResponseType.CANCEL,"Select",Gtk.ResponseType.OK)
        if d.run()==Gtk.ResponseType.OK:
            root = Path(d.get_filename())
            refresh()
        d.destroy()

    def finish(message):
        for b in buttons:
            b.set_sensitive(True)
        refresh()
        status.set_text(message[:195])
        status.set_tooltip_text(message)
        win.set_deletable(True)

    def start(_):
        for b in buttons:
            b.set_sensitive(False)
        win.set_deletable(False)
        def worker():
            try:
                result = run(root,lambda text: GLib.idle_add(status.set_text,text))
            except Exception as exc:
                result = str(exc)
            GLib.idle_add(finish,result)
        threading.Thread(target=worker).start()

    button("Choose folder",58,319,254,choose)
    button("Steam versions",368,319,254,lambda _:subprocess.Popen(["xdg-open","steam://gameproperties/367520/betas"]))
    setup = button("Install Nailmates",58,402,254,start)
    def play_selected(_):
        try:
            process = launch(root)
            status.set_text("Starting Hollow Knight from the selected folder…")
            def check():
                if process.poll() is not None and process.returncode:
                    status.set_text("Launch failed. See "+str(APP/"launch.log"))
                else:
                    status.set_text("Launch requested for the selected folder.")
            GLib.timeout_add_seconds(6,check)
        except (OSError,ValueError) as error:
            status.set_text(str(error))
    play = button("Play Hollow Knight",368,402,254,play_selected)
    refresh()
    win.connect("destroy",Gtk.main_quit)
    win.show_all()
    def cursor(name):
        return Gdk.Cursor.new_from_pixbuf(win.get_display(),image(name,32,32),0,0)
    normal, active = cursor("nail.png"), cursor("nail-active.png")
    win.get_window().set_cursor(normal)
    for widget in buttons:
        widget.connect("enter-notify-event",lambda w,e: win.get_window().set_cursor(active))
        widget.connect("leave-notify-event",lambda w,e: win.get_window().set_cursor(normal))
    if "--preview" in sys.argv:
        def capture():
            p = Gdk.pixbuf_get_from_window(win.get_window(),0,0,680,484)
            p.savev("linux-preview.png","png",[],[])
            Gtk.main_quit()
        GLib.timeout_add(450,capture)
    Gtk.main()


if __name__=="__main__":
    if "--play" in sys.argv:
        try:
            result = launch(find()).wait()
            if result:
                raise ValueError("Game exited with an error. Check "+str(APP/"launch.log"))
        except (ValueError,OSError) as exc:
            import gi
            gi.require_version("Gtk","3.0")
            from gi.repository import Gtk
            alert = Gtk.MessageDialog(text=str(exc),buttons=Gtk.ButtonsType.OK)
            alert.run()
            alert.destroy()
            sys.exit(1)
    elif "--install" in sys.argv:
        print(run(Path(sys.argv[2]).resolve()))
    else:
        try:
            gui()
        except (ImportError, ValueError) as error:
            message = "Nailmates needs Python 3, PyGObject and GTK 3.\n"+str(error)
            if shutil.which("zenity"):
                subprocess.run(["zenity","--error","--no-markup","--text",message])
            else:
                sys.exit(message)
