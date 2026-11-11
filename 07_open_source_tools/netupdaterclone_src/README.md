# NetUpdaterClone — reconstructed updater source

This is the **source of the firmware updater**, recovered by decompiling the
shipped executable. It is what told us how the updater picks a revision, how
it loads images, and how it writes to the device — and it is what the
patched updater in `09_builds/updater_2.1/` is derived from.

## Provenance

| Item | Value |
|---|---|
| Original binary | `02_source_binaries/Digitech.RP.Series.Firmware.Updater.exe` (20,214,594 B) |
| Form | .NET 10 single-file bundle (x64, ReadyToRun) |
| App assembly | carved from file offset `0x52000` — archived as `05_evidence/updater_app.dll` (19,878,722 B) |
| App assembly SHA-256 | `d5cbc3063bc34915032add3b33691f06935b84b278f0a3bf2a3fb6c4e45810b7` |
| Assembly / module | `Digitech RP Series Firmware Updater` / `Digitech RP Series Firmware Updater.dll` |
| Version / MVID | 1.0.0.0 / `42ca7ab9-58dc-4693-8357-b19dd7c293b0` |
| Decompiler | `ilspycmd` 9.1.0.7988 (archived in `../ilspycmd/`) |
| Reconstruction command | `dotnet ../ilspycmd/ilspycmd.dll -p -o <this folder> 05_evidence/updater_app.dll` |

This is a **decompilation**, so it is a faithful but not necessarily
compilable-as-is reproduction. It was used as documentation, not rebuilt.

## What the source says (the facts we relied on)

| File | Fact |
|---|---|
| `NetUpdaterClone/MainForm.cs` | `BuildRevisionList()` keeps revisions where `VersionComparer.IsNewer(rev, device.CurrentVersion)`; the default "Newest" filter therefore hides anything not strictly newer than the device's version |
| `NetUpdaterClone/MainForm.cs` | `dryRunCheck` — the "SAFE TEST MODE: verify handshake only, write NOTHING to the device" checkbox on the confirm page |
| `NetUpdaterClone.Core/VersionComparer.cs` | `Compare`/`IsNewer` parse `major.minor`; a revision equal to or older than the device is never offered by default |
| `NetUpdaterClone.Core/FirmwareResources.cs` | `TryLoadByUrl()` maps an `ImageUrl` to an embedded resource by **filename suffix**, then falls back to HTTP |
| `NetUpdaterClone.Core/FirmwareDownloader.cs` | embedded resource first, HTTP second; image validity = first 4 bytes `00 5C 00 05` |
| `NetUpdaterClone.Core/DigBinImage.cs` | the `.DigBin` container is a stream of `(addr32 BE, len32 BE, data)` records; magic `0x05005C00` |
| `NetUpdaterClone.Core/TargetsDownloader.cs` | `UpdateTargets.xml` is read **from the exe's own folder first**, then the embedded copy, then HTTP |
| `NetUpdaterClone.Core/MidiTargetDevice.cs` | the update protocol: `0x71` enter update mode, `0x7B` flash map, `0x78` read map, `0x7A` write 256-byte block, ACK `0x7E`, NAK `0x7F`; all-`0xFF` blocks are skipped |
| `NetUpdaterClone.Core/SysexCodec.cs` | Super7 packing (1 MSB byte per 7 payload bytes) and the XOR/`0x7F` checksum |

### A bug worth knowing about

`MidiTargetDevice.PerformUpdate` skips empty blocks with

```csharp
if (!array.All(b => b == byte.MaxValue) || num6 <= num5) SendDataBlock(...);
```

`num6 <= num5` (segment size ≤ segment start) is true for every segment except
segment 0, so the all-`0xFF` optimisation only applies to bank 0. Measured on
the real flash: bank 0 has 58 all-`0xFF` blocks (skipped), banks 1-15 have 548
(written anyway). Harmless, but it is ~15 % of the traffic and explains the
7-minute flash. Not fixed — the stock updater behaves identically.

## Embedded firmware resources

The `.DigBin` blobs (18 MB) are **not** kept in git-friendly form here; they
are reproduced from the shipped executable:

```
powershell -ExecutionPolicy Bypass -File ../../04_analysis_scripts/extract_updater_resources.ps1
```

That script carves the app assembly out of the bundle and writes all 29
embedded resources here (including `NetUpdaterClone.Resources.UpdateTargets.xml`
and the RP500 images).

## Our patched variant

`09_builds/updater_2.1/Digitech.RP.Series.Firmware.Updater.exe` is the same
binary with five same-length edits (18 bytes differ in total):

| Edit | Offset | Change |
|---|---|---|
| embedded firmware | `0x121582C` | stock `rp500V20.DigBin` → our patched build |
| revision version | `0xAF8AA` | `2.0` → `2.1` |
| release date | `0xAF8BC` | `Dec 02, 2009` → `Nov 10, 2026` |
| XML `ImageUrl` | `0xAF90E` | `rp500V20` → `rp500V21` |
| resource name | `0x133664A` | `rp500V20` → `rp500V21` |

Reproduce with `04_analysis_scripts/patch_updater.py`.
