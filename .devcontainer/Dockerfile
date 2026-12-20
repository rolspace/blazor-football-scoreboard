FROM mcr.microsoft.com/devcontainers/dotnet:10.0

RUN apt-get update && export DEBIAN_FRONTEND=noninteractive \
    && apt-get install -y --no-install-recommends postgresql-client ripgrep \
    && rm -rf /var/lib/apt/lists/*

# global.json pins SDK 10.0.100 without roll-forward, and the image ships a newer feature band
# (10.0.4xx), which the SDK resolver rejects. Install the exact pinned SDK, like CI does.
RUN curl -fsSL https://dot.net/v1/dotnet-install.sh -o /tmp/dotnet-install.sh \
    && bash /tmp/dotnet-install.sh --version 10.0.100 --install-dir /usr/share/dotnet \
    && rm /tmp/dotnet-install.sh

# Pre-create the parents of the volume mounts so they are owned by vscode. Otherwise Docker creates
# them as root and tools (e.g. OpenCode needing ~/.local/state) fail with EACCES.
RUN mkdir -p /home/vscode/.claude /home/vscode/.nuget /home/vscode/.config/opencode \
        /home/vscode/.local/share/opencode /home/vscode/.local/state \
        /home/vscode/.aspnet/dev-certs /home/vscode/.dotnet/corefx/cryptography \
    && chown -R vscode:vscode /home/vscode/.claude /home/vscode/.nuget /home/vscode/.config \
        /home/vscode/.local /home/vscode/.aspnet /home/vscode/.dotnet
