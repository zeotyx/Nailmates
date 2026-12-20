// Keep both links visible if platform information is unavailable or masked.
function desktopOS(browser) {
  const hints = browser.userAgentData;
  const ua = browser.userAgent || "";
  if (hints?.mobile || /Android|iPhone|iPad|iPod|CrOS|Mobile/i.test(ua)) return;
  const os = hints?.platform || browser.platform || ua;
  if (/^Win|Windows NT/i.test(os)) return "windows";
  if (/Linux/i.test(os) && !/arm|aarch|i[3-6]86|riscv|ppc|s390/i.test(os+" "+ua)) return "linux";
}

const preferred = desktopOS(navigator);
if (preferred) {
  const link = document.getElementById(preferred);
  link.parentElement.prepend(link);
  link.classList.add("preferred");
  const other = document.querySelector(".downloads a:not(.preferred)");
  other.classList.remove("download");
  other.textContent = preferred === "windows" ? "Get Linux x86-64 instead" : "Get Windows instead";
}

// Keep the room code in the URL fragment. Never send it to the site.
function showInvite() {
  const panel = document.getElementById("invite");
  const button = document.getElementById("copyInvite");
  const message = document.getElementById("inviteMessage");
  const match = /^#join=(\d+\.\d+\.\d+)\/([ABCDEFGHJKLMNPQRSTUVWXYZ23456789]{12})$/.exec(location.hash);
  panel.hidden = !location.hash.startsWith("#join=");
  button.hidden = !match;
  button.textContent = "Copy invite link";
  message.textContent = match
    ? "Open Nailmates " + match[1] + ", choose Join Game and paste this link. Keep it private."
    : "This invite is incomplete. Ask the host for a new link.";
  button.onclick = async () => {
    try {
      await navigator.clipboard.writeText(location.href);
      button.textContent = "Invite copied";
    } catch {
      message.textContent = "Copy the full address from your browser and paste it into Join Game.";
    }
  };
}
showInvite();
window.addEventListener("hashchange", showInvite);
