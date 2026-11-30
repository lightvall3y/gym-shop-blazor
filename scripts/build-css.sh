#!/usr/bin/env bash
# Builds web/GymShop.Web/wwwroot/app.css with the Tailwind standalone CLI (no Node needed).
#   scripts/build-css.sh           one-off (minified)
#   scripts/build-css.sh --watch   rebuild on change, for development
set -euo pipefail
root="$(cd "$(dirname "$0")/.." && pwd)"
bin="$root/tools/tailwindcss"
if [ ! -x "$bin" ]; then
  os=$(uname -s | tr '[:upper:]' '[:lower:]'); [ "$os" = darwin ] && os=macos
  arch=$(uname -m); case "$arch" in x86_64) arch=x64 ;; aarch64|arm64) arch=arm64 ;; esac
  mkdir -p "$root/tools"
  echo "Downloading Tailwind CLI ($os-$arch)..."
  curl -sL -o "$bin" "https://github.com/tailwindlabs/tailwindcss/releases/download/v4.3.5/tailwindcss-$os-$arch"
  chmod +x "$bin"
fi
web="$root/web/GymShop.Web"
if [ "${1:-}" = "--watch" ]; then exec "$bin" -i "$web/Styles/app.css" -o "$web/wwwroot/app.css" --watch; fi
exec "$bin" -i "$web/Styles/app.css" -o "$web/wwwroot/app.css" --minify
