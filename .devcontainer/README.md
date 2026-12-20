# Dev container

Open the repository in VS Code and run **Dev Containers: Reopen in Container**. The container starts
.NET 10, Postgres 17 (seeded from `scripts/localdb`), Adminer, Claude Code and OpenCode. Start the
apps in order: API, Blazor, Worker (see `CLAUDE.md`).

## Trusting the HTTPS certificate on the host

The apps serve `https://localhost:5001` (API) and `https://localhost:5002` (Blazor) with the ASP.NET
Core dev certificate, which is generated inside the container. Until your host trusts it, the browser
shows a certificate warning, and the Blazor app's calls to the API can fail.

The container exports the public certificate to `.devcontainer/certs/localhost.crt` in the repository
(git-ignored), which is visible on the host. The certificate is kept in a volume, so it stays the same
across rebuilds and you only need to trust it once. Deleting the container volumes creates a new one;
trust it again then.

Run the command for your host OS from the repository root, then restart the browser.

### Windows (PowerShell)

```powershell
Import-Certificate -FilePath .devcontainer\certs\localhost.crt -CertStoreLocation Cert:\CurrentUser\Root
```

Windows asks you to confirm the installation. Needs no administrator rights.

### macOS

```bash
sudo security add-trusted-cert -d -r trustRoot -k /Library/Keychains/System.keychain .devcontainer/certs/localhost.crt
```

### Linux

Linux has no single trust store, so trust it in each place you need.

System store, used by curl and similar tools:

```bash
# Debian / Ubuntu
sudo cp .devcontainer/certs/localhost.crt /usr/local/share/ca-certificates/aspnet-devcert.crt
sudo update-ca-certificates

# Fedora / RHEL
sudo cp .devcontainer/certs/localhost.crt /etc/pki/ca-trust/source/anchors/aspnet-devcert.crt
sudo update-ca-trust
```

Chrome, Chromium and Edge use their own NSS database (needs `certutil`, from `libnss3-tools` on
Debian/Ubuntu or `nss-tools` on Fedora):

```bash
mkdir -p "$HOME/.pki/nssdb"
certutil -d "sql:$HOME/.pki/nssdb" -A -t "C,," -n "aspnet-devcert" -i .devcontainer/certs/localhost.crt
```

Firefox: Settings > Privacy & Security > Certificates > View Certificates > Authorities > Import, and
select `.devcontainer/certs/localhost.crt` with "Trust this CA to identify websites".

### WSL

If you run VS Code on Windows with the repository in WSL, the browser is a Windows one. Use the Windows
command, with the path of the file as seen from Windows.
