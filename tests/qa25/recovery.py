"""Check archived save data after a disposable recovery run."""
from pathlib import Path
import sys

q = Path(sys.argv[1])
for role, data, totals in (("Host", b"", "321 3 2 True False"),
                           ("Guest", b"invalid test data", "654 6 1 False True")):
    users = q / ("p" + role) / "drive_c/users"
    slot = next(users.glob("*/AppData/LocalLow/Team Cherry/Hollow Knight/user1.dat"))
    archives = (slot.parent / "Nailmates/campaign-1").glob("recovery-*/user1.dat")
    log = (q / (role + ".txt")).read_text().split("recovery archive")[0]
    if not any(path.read_bytes() == data for path in archives):
        raise SystemExit(role + " failed to archive the damaged save")
    if slot.read_bytes() == data or "merged True" not in log or "personal " + totals not in log:
        raise SystemExit(role + " failed to load the expected checkpoint")
    print(role, "restored shared unlocks, personal inventory and quest choices")
