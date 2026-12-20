# SDK version is pinned by global.json (10.0.100); the 10.0 image satisfies it via roll-forward.
FROM mcr.microsoft.com/devcontainers/dotnet:10.0

RUN apt-get update && export DEBIAN_FRONTEND=noninteractive \
    && apt-get install -y --no-install-recommends postgresql-client ripgrep \
    && rm -rf /var/lib/apt/lists/*
