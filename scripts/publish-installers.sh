#!/usr/bin/env bash
# Publish the mod first. The published event builds both installer assets.
set -euo pipefail
v=${1:?version without v}
notes=${2:?release notes file}
[[ "$v" =~ ^[0-9]+\.[0-9]+\.[0-9]+$ ]]
zip="Nailmates-$v.zip"
(cd build && sha256sum -c "$zip.sha256")
gh release create "v$v" --target "$(git rev-parse HEAD)" --prerelease --title "Nailmates $v • ${3:-Preview}" --notes-file "$notes" "build/$zip" "build/$zip.sha256"
for i in {1..80}; do
  count=$(gh release view "v$v" --json assets --jq '.assets | length')
  if [[ "$count" -ge 6 ]]; then
    tmp=$(mktemp -d)
    trap 'rm -rf "$tmp"' EXIT
    for f in "Nailmates-Setup-$v.exe" "Nailmates-$v-Linux-x86_64.tar.gz"; do
      gh release download "v$v" -D "$tmp" -p "$f" -p "$f.sha256"
      gh attestation verify "$tmp/$f" -R zeotyx/Nailmates --signer-workflow zeotyx/Nailmates/.github/workflows/installers.yml --deny-self-hosted-runners
      test "$(sha256sum "$tmp/$f" | cut -d' ' -f1)" = "$(awk 'NR==1{print $1}' "$tmp/$f.sha256")"
    done
    exit 0
  fi
  sleep 10
done
echo 'Installer publication timed out. Check Actions before retrying.' >&2
exit 1
