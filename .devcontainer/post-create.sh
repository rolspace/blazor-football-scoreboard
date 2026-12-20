#!/usr/bin/env bash
set -euo pipefail

# Named volumes are created root-owned; hand them to the dev user.
sudo chown -R "$(id -u):$(id -g)" ~/.claude ~/.local/share/opencode ~/.config/opencode ~/.nuget 2>/dev/null || true

# OpenCode (Claude Code is installed by its dev container feature)
npm install -g opencode-ai

# Enforce Conventional Commits locally (see .githooks/commit-msg)
git config core.hooksPath .githooks || true

# Local HTTPS dev certificate used by Kestrel for https://localhost:500x
dotnet dev-certs https || true
# Public part only, written to the workspace so the host can trust it (see .devcontainer/README.md)
mkdir -p .devcontainer/certs
dotnet dev-certs https --export-path .devcontainer/certs/localhost.crt --format Pem || true

dotnet tool restore
dotnet restore

echo
echo "Ready. Start in order: API -> Blazor -> Worker (see CLAUDE.md)."
echo "  cd src/Hosts/Api && dotnet run --launch-profile Football.Api"
echo "Database: psql 'host=db user=postgres password=postgres dbname=footballscoreboard_db'"
