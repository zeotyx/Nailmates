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
