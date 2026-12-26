# Release and signing

Run `build-release.ps1` to execute the privacy scan and tests, create the self-contained Windows executable, produce a ZIP archive, and generate SHA-256 checksums for the executable and ZIP.

The ZIP includes the versioned executable, Windows DNS JEA installer, Apache license, project notice, dependency notice, and the official .NET third-party notice file from the SDK used for the build.

If Inno Setup 6 or later is installed and `ISCC.exe` is available, the same command compiles the per-user installer from `installer\NSDeck.iss`.

To Authenticode-sign the executable and installer, install a trusted code-signing certificate in the Windows certificate store and pass its thumbprint:

```powershell
.\build-release.ps1 -CertificateThumbprint "CERTIFICATE_THUMBPRINT"
```

Alternatively, use [Azure Artifact Signing with SignTool](https://learn.microsoft.com/en-us/azure/artifact-signing/how-to-signing-integrations). Supply the SDK-compatible client library and a local metadata file identifying the signing endpoint, account, and certificate profile. Keep the metadata and credentials outside version control.

```powershell
.\build-release.ps1 -ArtifactSigningDlib $dlibPath -ArtifactSigningMetadata $metadataPath -ReleaseBaseUri $releaseBaseUri
```

The script signs the application before packaging it, signs the finished installer, and verifies both signatures and timestamps before recording their SHA-256 checksums. Ensure `ISCC.exe` is on PATH when building the installer. Local builds and the packaging workflow remain unsigned by default.

Automatic updates require a stable HTTPS release location and signing identity. Those external values must be chosen before an updater can safely be enabled; the application must never install an unsigned update merely because a remote version number is newer.

Supplying `-ReleaseBaseUri` fills the generated `update-manifest.json` with the versioned executable's HTTPS address:

```powershell
.\build-release.ps1 -ReleaseBaseUri "https://downloads.example.com/nsdeck"
```

Host the manifest and executable at that location, then enter the manifest address on the application's Updates settings tab. The application asks before downloading and verifies the manifest SHA-256 against the streamed artifact. Starting that artifact additionally requires Windows Authenticode validation and a match to the trusted publisher thumbprint configured independently in Settings. Unsigned previews remain download-only in the updater; silent installation is disabled.

## Preview packaging

The `Package preview release` workflow accepts an existing tag, checks it against the project version, runs the release build, and uploads reviewable artifacts. It does not publish automatically. It uses Inno Setup when that compiler is present on the Windows runner.

For this preview:

```powershell
$releaseBaseUri = "https://github.com/Quantex-Secure/NSDeck/releases/download/v0.7.2-preview.1"
.\build-release.ps1 -ArtifactSigningDlib $dlibPath -ArtifactSigningMetadata $metadataPath -ReleaseBaseUri $releaseBaseUri
```

Publish the versioned executable, portable ZIP, installer, SHA-256 file, and `update-manifest.json` as a GitHub **prerelease**, using `docs/RELEASE_NOTES_0.7.2.md`. The tag must refer to the source used to build those artifacts. Confirm the release notes accurately describe the signatures on the uploaded files.
