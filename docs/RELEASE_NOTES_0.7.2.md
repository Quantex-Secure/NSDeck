# NSDeck 0.7.2 preview — draft recovery

Reopening a zone now compares your saved edits with the provider's records by content. Unchanged records no longer appear as pairs of additions and deletions when the provider returns fresh record IDs.

## Reviewing an existing draft

- Review the remaining rows in **Pending Changes**. Use **Undo** beside an unwanted edit or **Clear All** to discard the whole draft. The Apply dialog now lists pending deletions.
- Confirming discard during refresh or navigation clears the draft once the zone loads. A cancelled or failed read keeps the draft.
- A draft that already matches the provider clears automatically. If the zone changed in another way, use **Action → Restore Saved Draft** to review differences before applying.
- New records on Azure DNS, Google Cloud DNS, and Route 53 default to the existing record set's TTL. For older drafts with conflicting TTLs, edit the pending record to match the set.

## Windows x64 downloads

Close NSDeck before updating. The installer and application are Authenticode-signed and timestamped. The .NET runtime is included.

- `NSDeck-Setup-0.7.2.exe` installs NSDeck for the current user.
- `NSDeck-0.7.2-win-x64.zip` contains the portable application and notices.
- `NSDeck-0.7.2.exe` runs without installation.
- `NSDeck-0.7.2-SHA256.txt` lists all three package hashes.

Check that Windows reports a valid signature. Compare the SHA-256 hash with the matching entry in the checksum file.

```powershell
Get-AuthenticodeSignature .\NSDeck-Setup-0.7.2.exe | Format-List Status, SignerCertificate, TimeStamperCertificate
Get-FileHash .\NSDeck-Setup-0.7.2.exe -Algorithm SHA256
```
