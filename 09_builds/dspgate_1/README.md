# DSPGATE-1 — prepared test images (NOT FLASHED)

> **STATUS: PREPARED ONLY. DO NOT FLASH YET.**
> The recovery path has **not** been proven on this unit. The previous
> experiment (S3b) bricked it and needed an external reflash. Establish the
> recovery path first (see §4).

This folder holds six RP500 images for the DSP gate experiment: does the
`72-1002` AudioDNA2 accept a variable-length block and convolve with it?

Everything here is a **minimal delta from stock 2.0**:

- **Two code bytes** at bank 15 `0xBE9F` / `0xBEA3` move the stream source from
  `0x2E3B` to `0xE100` (same instruction lengths, no new code, no changed
  branches, no early exit).
- A **data table** at bank 15 `0xE100..0xFFFD`:
  `stock descriptor (24) → payload (N) → [0xF5] → verbatim stock code 0x2E53…`.

Nothing outside bank 15 changes. The stream is byte-identical to stock after
the payload, so the DSP's own stopping rule is the only thing that ends it —
exactly as in stock.

---

## 1. Contents

| Variant | Payload | Len | `0xF5` | Stream bytes | Purpose |
|---|---|---:|---|---:|---|
| **V0_null** | zeros | 0 | no | 24 | **null patch** — must be indistinguishable from stock |
| V1_zeros24 | zeros | 24 | no | 48 | one extra 24-byte record |
| V2_zeros512 | zeros | 512 | no | 536 | 512 zero "coefficients" |
| V3_zeros512_f5 | zeros | 512 | yes | 537 | GSP shape: block + terminator |
| V4_impulse512_f5 | impulse | 512 | yes | 537 | 128-tap unit impulse |
| V5_zeros2048_f5 | zeros | 2048 | yes | 2073 | full GSP record size |

Each variant is a `.bin` (flat 1 MB, for the external programmer) and a
`.DigBin` (for the updater). `MANIFEST.tsv` has the sizes, stream lengths,
changed-byte counts and SHA-256 of every file; `SHA256SUMS` is the flat
checksum list.

The six `.bin` hashes:

```
V0_null         02b841d03ebe1abe6a49b8270767482bf0222cbd9e337974ab9e244e28e616ae
V1_zeros24      17f067a0a95125bf32401e53d24812a89c42bfd822dcc38dd5aa480438e7fbf6
V2_zeros512     9f3bc758b3dcffad4a0c63ef0b15359b8a4abfc6a8552af995f21618a821b63c
V3_zeros512_f5  99d15485b221c33cc8d8d53e946c17627aa51eae759b49e4842b7ef997824470
V4_impulse512_f5 fa02f894b3acf958b5d3cd6faeb3e0dba489fbc249ee754abf6d841b4f126aad
V5_zeros2048_f5 3af3620b8ee719d3ab51b9a416c9ea7493f61ac8c96935183170d6c932958e56
```

The V0 table is byte-identical to stock code `0x2E3B..0x4D38` (7,934 bytes) —
verified independently. V0 changing anything on the unit means the harness, not
the DSP.

---

## 2. What each image is for

The only variable is the payload in the middle of the stream. The stock
descriptor and everything after the payload are unchanged.

- **V0** proves build → package → flash → observe is sound. **Do not skip it.**
- **V2** asks the simplest question: does 512 extra bytes change anything?
- **V3** adds the GSP terminator shape.
- **V4** uses a real 128-tap impulse, in case zeros are optimised/ignored.
- **V5** uses the full GSP record size.

---

## 3. How to package an image (when you decide to flash)

The updater bundles a `.DigBin`; `patch_updater.py` swaps it in as a new
revision. Use a version above the device's `2.0` and above the existing local
builds (2.1–2.3), e.g. `3.0`:

```powershell
python 04_analysis_scripts\patch_updater.py `
  --image 09_builds\dspgate_1\V0_null.DigBin `
  --outdir 09_builds\updater_dspgate_V0 `
  --version 3.0 --date "Dec 01, 2026"
```

Then run the patched `Digitech.RP.Series.Firmware.Updater.exe` from that folder.
If the wizard offers a **SAFE TEST MODE / verify handshake, write nothing**
option, use it first.

For the external programmer, use the flat `.bin` and the procedure in
`09_builds/recovery_stock_1mb/README.md` and `TECHNICIAN_BRIEF.md`.

---

## 4. Non-negotiable preconditions

1. **A proven recovery path.**
   - External: XGecu T48 / TL866II + TSOP-48 0.5 mm adapter.
   - Stock image: `09_builds/recovery_stock_1mb/stock_1mb.bin`, SHA-256
     `718fda7de9206838d5e4945d7cff0c890c3573dc68c81142df23f7dab765fa11`.
   - **Read the full 2 MB before erasing** (the upper half holds the spare
     space; do not destroy it).
   - The MIDI updater alone is **not** a proven recovery from a failed boot.
2. Stock baseline recordings of one preset, fixed gain, cab on and cab off
   (digital/USB if possible).
3. The updater can still see the unit **before** anything is written.
4. One variant per flash; record the result before the next.

If (1) is not true: **do not flash.** The decision tree in
`05_evidence/agent_dspgate_report.md` §4 starts with exactly this gate.

---

## 5. Observation

Exercise the stream without a power cycle: select a preset with an amp, change
the amp model away and back (that re-runs the DSP re-init), and listen.

| Outcome | Reading |
|---|---|
| V0 differs from stock in any way | harness/flash fault — stop |
| Boot/panel/MIDI normal, audio identical for V0–V4 | **ambiguous** — the DSP may have stopped at 24 or ignored the bytes. Not a "no" |
| Audio changed in the cab stage, stock restores it | gate open (weak) — the block reaches the cab engine |
| Audio silent/fizzy, panel normal | gate open (strong) — consumed, but the format is unknown |
| Panel/MIDI hang, audio gone | interface wedged; power-cycle, then restore |
| Unit does not boot | restore via programmer |

**"Audio identical" is not a negative result.** A DSP that accepts 512 bytes
into an unused slot sounds exactly like one that refused them. The tie-break is
a stream-end telemetry variant or a bus capture.

---

## 6. Rollback

1. Power-cycle; if the unit still enumerates as MIDI, flash
   `09_builds/updater_2.3_stock` (or 2.1).
2. If it enumerates as `FFFF:FFFE` (DFU) and the MIDI updater cannot see it,
   the documented DFU route is unproven — go to the external programmer.
3. Program `stock_1mb.bin` into U26 with the technician brief; verify, reseat,
   boot, confirm `VID_1210 / PID_0016`.

---

## 7. Rebuild

```powershell
python 04_analysis_scripts\agent_dspgate_probe.py --build-only --payload zeros   --length 0
python 04_analysis_scripts\agent_dspgate_probe.py --build-only --payload zeros   --length 24
python 04_analysis_scripts\agent_dspgate_probe.py --build-only --payload zeros   --length 512
python 04_analysis_scripts\agent_dspgate_probe.py --build-only --payload zeros   --length 512 --terminator
python 04_analysis_scripts\agent_dspgate_probe.py --build-only --payload impulse --length 512 --terminator
python 04_analysis_scripts\agent_dspgate_probe.py --build-only --payload zeros   --length 2048 --terminator
```

Outputs go to `%TEMP%\opencode\dspgate\`; the script prints each SHA-256 and
writes the `.DigBin` next to the `.bin`.

---

## 8. Evidence

- `05_evidence/agent_dspgate_report.md` — full analysis, simulator results,
  failure modes, decision tree.
- `05_evidence/agent_dspgate_patch.md` — the patch sheet with the exact bytes.
- `05_evidence/2026-11-11_ucsim_dspstream_long.md` — the old capture, with the
  correct reading (host has no length cap; the model has no DSP).
- `06_deliverable/rp500_port_hooks.md` — where the patch attaches.
- `09_builds/recovery_stock_1mb/` — the way back.
