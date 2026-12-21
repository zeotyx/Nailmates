"""Validate the two Wine clients after the extended Godhome test."""
import re
from pathlib import Path
from sys import argv

root = Path(Path("build/250/path").read_text().strip())
fixture = Path(argv[1]).read_bytes()
stamps = set()
errors = []
for role, personal in [("Host", "321 3 2 True False"), ("Guest", "654 6 1 False True")]:
    log = (root / (role + ".txt")).read_text()
    for token in ("connected True", "linked True", "merged True", "personal " + personal,
                  "pin GG_Workshop", "reconnected True", "tier1 True", "awards 7",
                  "frame True", "comfort ", "result Radiance", "standing True"):
        if token not in log:
            errors.append((role, token))
    for mode in (1, 2, 5):
        if not re.search(fr"pose {mode} got {mode} local [A-Za-z ]+\d+/\d+ remote [A-Za-z ]+\d+/\d+", log):
            errors.append((role, "pose", mode))
    match = re.search(r"matched True (\d{17})", log)
    if not match:
        errors.append((role, "checkpoint"))
    else:
        stamps.add(match[1])
    users = root / ("p" + role) / "drive_c/users"
    saves = list(users.glob("*/AppData/LocalLow/Team Cherry/Hollow Knight/user2.dat"))
    if len(saves) != 1 or saves[0].read_bytes() != fixture:
        errors.append((role, "solo slot changed"))
    elif not any((saves[0].parent / "Nailmates/Victories").glob("Victory-*.png")):
        errors.append((role, "album"))
if len(stamps) != 1:
    errors.append("mismatched checkpoints")
if errors:
    raise SystemExit(str(errors))
print("Two-client campaign, poses, reconnect and victory checks passed")
