# RP500 updater with 2.1 firmware (cabinet rename build)

This is a patched copy of the supplied
`Digitech.RP.Series.Firmware.Updater.exe`. The original was **not** modified;
it is still at `02_source_binaries/Digitech.RP.Series.Firmware.Updater.exe`.

## What changed

The updater bundles its own `UpdateTargets.xml` and firmware images as .NET
manifest resources. The RP500 entry gained a revision **2.1** that carries our
patched RP500 image:

| Field | Before | After |
|---|---|---|
| revision | `2.0` | `2.1` |
| release date | `Dec 02, 2009` | `Nov 10, 2026` |
| image URL | `.../rp500/rp500V20.DigBin` | `.../rp500/rp500V21.DigBin` |
| embedded resource | `rp500V20.DigBin` (stock) | `rp500V21.DigBin` (patched) |

All edits are the same length as what they replace, so every metadata offset,
heap entry and resource size is untouched. The file is 20,214,594 bytes in both
versions; 18 bytes differ.

## What the firmware changes

Cabinet index 24 is renamed in the menu:

```
DIGISPKR  ->  CAIO4X12
```

That is the only change: 8 bytes at flat image offset `0x4355E`
(`bank4:0x355E`). The cab list is a 28-entry pointer table at `bank4:0x478E`
pointing at 9-byte records; presets store the cab **index**, so nothing else
in the firmware changes behaviour.

## Why 2.1 rather than reusing the 2.0 slot

`MainForm.BuildRevisionList()` filters with
`VersionComparer.IsNewer(revision.Version, device.CurrentVersion)`. The RP500
reports `2.0`, so the default "Newest" filter would hide an image labelled
`2.0` as "already up to date", and anything older would be hidden too. A
strictly greater version is the only one offered by default.

The device still reports `2.0` after flashing (the image carries no version
field we patched), so the updater keeps offering `2.1`. That is deliberate:
it makes re-flashing during experiments a single pass.

## How to flash

1. Run `Digitech.RP.Series.Firmware.Updater.exe` from this folder.
2. Connect the RP500, power it on, click **Next**.
3. The wizard will scan; select the RP500 and click **Next**.
4. On the revision page, choose **2.1 - Nov 10, 2026** and click **Next**.
5. On the confirm page:
   - check **"SAFE TEST MODE: verify handshake only, write NOTHING"** for a
     first run — it performs the handshake and reports the flash map without
     writing;
   - then confirm again without it to write the firmware.
6. Do not disconnect or power off during the write. The image is 16 records /
   1,048,576 data bytes; the updater writes every non-`0xFF` block the device
   declares.
7. After the write, the unit resets and asks for the calibration procedure.

A session log is written next to the exe as
`Digitech RP Series Firmware Updater.log` — keep it if anything looks wrong.

The sibling `UpdateTargets.xml` is an exact copy of the embedded one. The
updater prefers a file next to the exe over the embedded copy, so it is
authoritative here; deleting it makes the embedded copy take over (same
content).

## Flash result (2026-11-10)

Flashed on a physical RP500, dry run first:

| Item | Value |
|---|---|
| Dry run | handshake OK, flash map `maxBlock=256`, 16 segments x 64 KB, 1,048,576 bytes to write, no writes |
| Real write | 4,039 data blocks (4,038 unique + 1 retry), 7 m 03 s |
| Errors | 1 NAK (`0x0C`) at address `0x0F0000`, retried and acknowledged |
| Safety stops | none |
| Result | unit boots; cab menu last entry reads **CAIO4X12** (X-Edit unchanged — it uses its own name table) |

Log: `05_evidence/2026-11-10_rp500_updater_flash.log`.

## Safety

- The `.DigBin` container has no checksum or signature, and the updater does
  not compare the image against the revision number.
- If the image does not boot, the unit is expected to fall back to the bootloader's flashing
  process (per the open-source uploader author). That is a reported behaviour, not one we test
  by flashing a broken image; keep `01_source_firmware/rp500V20.DigBin` handy as the known-good
  restore image.
- This build is a pure display patch; it is the recommended first flash.

## Reproduce from source

```
python 04_analysis_scripts/digbin_pack.py verify 01_source_firmware/rp500V20.DigBin
python 04_analysis_scripts/patch_cab_name.py --old DIGISPKR --new CAIO4X12
python 04_analysis_scripts/patch_updater.py
python verify_all.py            # 132 checks, all pass
```

Patched updater SHA-256:
`52441e27b13ec702a9789c567f2e286728d1c0f7c9c040a016b2c58c6ffd69c1`

Firmware image SHA-256:
`0e5bb52fcc0348735da75e8ec6bacf19a72c24e622ef5baad2063e83576e8a8f`
