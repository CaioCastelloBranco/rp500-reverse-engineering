# RP500 User-Cab Firmware — Build Roadmap

Status: Phase 0 **passed on hardware** (2026-11-10); Phase 1 **S1 closed**
(2026-11-11). Companion to `gsp1101_to_rp500_feasibility.md` (§13–14: the port
spec, corrected 2026-11-11) and `FINDINGS.md` (concise summary).

Facts re-verified 2026-11-11 — `verify_all.py` **253/253**,
`04_analysis_scripts/audit_claims.py` **95/95**,
`04_analysis_scripts/prove_claims.py` **7/7** (old claims 0/7).

**Goal:** the RP500 accepts a user IR (WAV) over USB-MIDI using the stock
Jcabinet protocol, stores up to ten of them, lists them as `USER 1..10` in the
cabinet menu, and plays them through the DSP.

---

## 0. The corrected model (read this first)

**The RP500's DSP link does one thing:** it streams a **fixed 24-byte
parameter descriptor** from code space to the DSP data port `0xD070` — bank 14
from `0x2DC2`, bank 15 from `0x2E3B`, both read with `MOVC A,@A+DPTR`. The
block is **identical in both cabinet banks** and is immediately followed by
code, so it is a cabinet-independent **DSP parameter descriptor**. There are
**no factory cabinet IRs**: the factory cabinets are parametric DSP models (a
strict scan for 128-tap coefficient blocks finds zero in every image we have),
so an impulse response only exists in the **user-cabinet feature**, which the
GSP1101 added in firmware C54. The host differentiates cabinets by writing DSP
registers from the per-model handlers.

The GSP1101 — which *does* have user cabinets — additionally has a **second,
variable-length DSP path**: 32 XRAM-sourced streams (2 per bank × 16 banks),
base `0x2445+index` (C48) / `0x2603+index` (C63), bounded by a length cell and
**terminated with `0xF5`**. The user IR is staged into that XRAM block
(`XRAM 0x1483+` → `XRAM 0x2603+`, count in `XRAM 0x14C3`) and streamed on that
path.

> **So the port is not a source swap.** Swapping `MOVC`→`MOVX` in the RP500's
> existing stream would change 24 bytes of parameters, not deliver an IR. The
> port is to **add** the GSP's terminated XRAM stream to the RP500 and point it
> at the staged user record.

**The gate is two-part**, and both halves must hold:

| | Question | Status |
|---|---|---|
| **G1** | Does the RP500's AudioDNA2 *accept* a terminated, variable-length block? | unmeasured |
| **G2** | Does it *render* that block as a convolution? | unmeasured |

G2 is the sharper one: the factory cabinets are *parametric models*, so an IR
is a different kind of data, and "a DSP that only implements parametric cab
models cannot render a user IR". Evidence for both: the RP500 and the GSP share
**23 addresses** in the host windows (RP500 v2.0, GSP C48, GSP C63) including
the complete handshake set — `0xD01E/1F/20, 0xD034, 0xD050, 0xD05A/5B,
0xD066/69/6D/6E/6F, 0xD070` and `0xE000/0xE200/0xE400/0xE800` — and the GSP
convolves with user IRs on the same part. But the RP500 firmware never
exercises that path, so **both halves have to be measured** (S3).

---

## Phase 0 — Reproducible build + hello-world on hardware (DONE)

| Item | Status | Artifact |
|---|---|---|
| Bank map: P1 low nibble = bank number; 16-bank table at `0x0200`; identical 0x2C80-byte prefix in all 16 banks | Done | `06_deliverable/rp500_bank_map.md` |
| `.DigBin` repack/unpack byte-exact | Done | `04_analysis_scripts/digbin_pack.py` |
| Hello-world: cab 24 `DIGISPKR`→`CAIO4X12`, flashed, unit shows new name | Done | `09_builds/rp500_v20_caio4x12.DigBin` |
| Updater rev 2.1 carrying the patched image, flashed | Done | `09_builds/updater_2.1/Digitech.RP.Series.Firmware.Updater.exe` |

Gate: hello-world string on a real RP500 — **PASSED** 2026-11-10 (log:
`05_evidence/2026-11-10_rp500_updater_flash.log`).

---

## Phase 1 — Port the user-cabinet feature

Each step is cheap, reversible and gated. Nothing in Phase 1 touches the
hardware until S3, and S3's hardware step is a *minimal* build.

### S1 — The DSP payload path (CLOSED)

| Fact | Where |
|---|---|
| RP500 streams to `0xD070` from **two code-sourced sites** | bank 14 `0x9ABA`, bank 15 `0xBEAC` |
| both reads are `MOVC A,@A+DPTR` (code space) | `0x9AB6`, `0xBEA8` |
| sources | `0x2DC2` (bank 14), `0x2E3B` (bank 15) — **24 bytes, identical**, then code |
| a third path also writes `0xD070` | the 113-byte configuration block at bank 14 `0x2C80` / bank 15 `0x2CBB` (identical), copied into DSP registers `0xD000`–`0xD070`, skipping `0xD059` |
| the 16-bit byte counter | XRAM `0xFF24` (hi) / `0xFF25` (lo) |
| the source address | `base + counter` (DPTR built with `ADD A,#lo` / `ADDC A,R6`) |
| flow control | status `0xD06E` bits 2/3; the DSP's ready flag is read from `0xD070` |
| setup helper | bank 15 `0xDBB3` writes `0xD020` / `0xD05B` / `0xD06D` / `0xD06F` |
| **no length limit** | the host keeps sending as long as the DSP acknowledges; the `0x7FF8` compare (`0xBE3D`/`0xBE40`) is a **stall abort** on the *"status did not change"* path, not a byte cap. **Measured:** 118 650 bytes and still going, with an always-acknowledging DSP |
| cross-reference | the **RP1000 runs the same routine**, byte-for-byte identical except for the scratch counter cell (`0xFFAA/0xFFAB` vs `0xFF24/0xFF25`) — cross-reference structurally, never byte-for-byte |

The GSP's counterpart (the path we must add) lives in C63 bank 15 at `0x2F12`
and `0x3072`; it reads `XRAM 0x2603+index`, stops when `index == length`
(`XRAM 0x2704`) and writes **`0xF5`** to `0xD070` as the terminator.

**Empirical anchor:** `04_analysis_scripts/rp500_ucsim_stream.py` captures the
real stream under uCsim with a modelled DSP — the first 24 bytes at `0xD070`
are exactly the descriptor at `0x2E3B`, and everything after is code
(`05_evidence/2026-11-11_ucsim_dspstream_long.md`).

> **Consequence for the hook.** There is no "blob A vs blob B" to select: the
> descriptor is cabinet-independent. The hook we need is *"when `USER n` is
> active, run the new terminated XRAM stream instead of the descriptor
> stream"* — one `LJMP` in the replicated prefix (identical in all 16 banks),
> as established for S1 before the correction.

### S2 — Where user cabs live (storage)

The updater's own flash-map transaction shows the firmware flash is exactly
1 MB and is **fully overwritten** by an update. Yet the unit stores 100 user
presets (`RP500_OM_EN.txt` line 1929) — so the presets live on a **separate**
device. User cabs belong there (they survive updates), not in the firmware
image's `0x5FD0` free run (which would be wiped).

Work: locate that store via the pre-set bulk-dump path (`SEND BLOCK` /
`SEND PRESET`, bank 15), and answer two sub-questions —
(a) is it **writable** from firmware code, and (b) can firmware **read it
back** into XRAM for staging?

Gate: we know the read primitive, the write primitive and the address space
where cabs live.

*Fallback if the store is not writable:* keep the records in the `0x5FD0`
free run and document that a firmware update erases user cabs. Acceptable for
a proof of concept, not for a product.

### S3 — The gating experiment (G1 + G2)

**This is the only experiment that can stop the project.** It is non-
destructive and needs no UI.

**Half 1 — in the simulator (no hardware, no risk).** The bench already
exists and works (`rp500_ucsim_stream.py`: multi-bank uCsim with a modelled
DSP handshake, capturing the bytes at `0xD070`). What is left to do:

1. Build a stub that implements the GSP-style pull — XRAM source, index cell,
   length cell, `0xF5` terminator — in the `0x5FD0` free run.
2. Seed XRAM with a known 512-byte pattern (128 × int32, from
   `usercab_encode.py`) and point the stub's base at it.
3. Drive it from the existing cabinet-select path and capture the bytes at
   `0xD070`.

Gate: the 512 pattern bytes arrive **in order**, followed by `0xF5`. This
proves the host half; it says nothing about the DSP (G1 remains open until
hardware).

**Half 2 — on hardware (minimal build).** A stub that writes the 512-byte
record to `0xD070` followed by `0xF5`, triggered by the existing
cabinet-select path for **one** slot, with the rest of the firmware stock.
Listen, and look at the output.

Gate: **the DSP renders the 512 bytes as a convolution** (G2). Audio out =
proceed. Silence or a DSP error = **stop** — the feature is blocked in
hardware and that is a legitimate, publishable result.

*Safety:* this build is a minimal delta from the last known-good image; the
stock image stays on disk; the restore path is the same updater with the stock
image.

### S4 — The rest of the host work (only if S3 passes)

Receiver (`0x7A` data + `0x73` commit, Super7 unpack, XOR/`0x7F` checksum,
handshake reply) → storage (10 × 2048 B, atomic commit: write → verify → flip)
→ staging (copy into XRAM, the GSP's `0x1483+` → `0x2603+` step) → the new
terminated XRAM stream → UI (cab table 28 → 38 entries, `USER 1..10`, and the
"position the slot before uploading" behaviour).

Gate: the unit shows `USER 1..10` and accepts a WAV through stock Jcabinet.

### S5 — Verify on hardware

Upload with the **stock Jcabinet app**, select `USER 1`, listen, power-cycle.

Gate: the IR survives a reboot.

---

## Phase 2 — Housekeeping (DONE)

| Item | Status | Artifact |
|---|---|---|
| Every load-bearing claim re-derived from the images | Done | `04_analysis_scripts/audit_claims.py` (95/95) |
| Every **changed** claim proved with a discriminating test (old vs new) | Done | `04_analysis_scripts/prove_claims.py` (7/7), `05_evidence/claims_ledger.md` |
| Archive under version control, byte-exact | Done | git `main`, tag `baseline-2026-11-11`; `00_master/TOOLCHAIN.md` "Version control" |

---

## Toolchain (installed, proven)

| Tool | Version | Role |
|---|---|---|
| SDCC | 4.5.0 | mcs-51 **compiler** (`sdcc`), assembler (`sdas8051`), linker (`sdld`) |
| uCsim `s51` | 0.8.15 | 8051 **simulator** (bank switch + DSP handshake + stream capture) |
| Zig | 0.17.1 | host compiler for the "compile twice" test oracle |
| `at51`/`delsum`/`biodiff` | 8051Enthusiast | 8051 RE toolbox |
| Git | 2.56.0 | version control for the archive |

Pattern: **compile twice, test once** — portable C → host build = oracle, SDCC
build = what goes into the firmware. Verified end to end with
`04_analysis_scripts/ucsim_check.py`.

The stock firmware runs under the simulator (3.65 billion ticks), the
bank-switch mechanics are proven (3 001 switches, 0 spurious hits; reset path
selects bank 15), and the DSP handshake is modelled in
`04_analysis_scripts/rp500_ucsim_dsp.py`; the stream capture lives in
`04_analysis_scripts/rp500_ucsim_stream.py`.

---

## Risk register

| Risk | Likelihood | Mitigation |
|---|---|---|
| **The DSP rejects or cannot render the IR block (G1/G2)** | ~30% | **The one real gate** — S3 tests it before anything else is written; if it fails, the project stops with a documented negative result |
| Bad image | low | Bootloader fallback is reported by the uploader author; never tested destructively; every build stays a minimal delta from stock, and the stock image stays on disk |
| Bank space / reachability | low | `0x5FD0` free run for stubs; proven all-`0xFF` (24 528 bytes) |
| Atomicity failure (power loss mid-store) | low | Free-sector write + pointer flip; the GSP's own warning ("factory reset") is the thing to avoid |
| The user-data store is not writable | medium | Fallback in S2: keep records in the free run and document that firmware updates erase them |
| Bank/hook mistakes | low | Emulator unit tests before flashing |
| **Single-analyst interpretation error** | ~3–5% | Mitigated: uCsim's independent disassembler agrees with ours; the emulator's behaviour matched the static prediction; the manuals are independent human sources; every changed claim has a discriminating test in `claims_ledger.md`. **Residual:** no second reviewer — a full prose re-read against the ledger and an independent re-derivation in Ghidra would close it |

---

## Build outputs

| File | What it is |
|---|---|
| `09_builds/rp500_v20_caio4x12.bin` | patched 1 MB flat image (hello-world) |
| `09_builds/rp500_v20_caio4x12.DigBin` | same image in the updater container |
| `09_builds/flash_ready/rp500V20.DigBin` | drop-in name for any 2.0 slot |
| `09_builds/updater_2.1/Digitech.RP.Series.Firmware.Updater.exe` | updater with a 2.1 RP500 revision carrying the patched image |

**What we will not attempt:** new DSP commands or register-level changes (the
register map is shared with the GSP), stereo user IRs (the manual specifies
left channel only, applied to both outputs), a GSP-identical UI.

---

## Reproduce everything

```
python verify_all.py                        # 253 assertions
python 04_analysis_scripts/audit_claims.py  #  95 assertions
python 04_analysis_scripts/prove_claims.py  #   7 claims proved
python 04_analysis_scripts/digbin_pack.py verify 01_source_firmware/rp500V20.DigBin
python 04_analysis_scripts/patch_cab_name.py --old DIGISPKR --new CAIO4X12
python 04_analysis_scripts/patch_updater.py
python 04_analysis_scripts/rp500_ucsim_stream.py --runs 3000   # DSP stream capture
```

The cab list is a 28-entry pointer table at `bank4:0x478E` pointing at 9-byte
records from `bank4:0x3486`; the record is the menu string, so one 8-byte edit
renames the cabinet. `patch_cab_name.py` refuses to run if the old name is not
unique in the image.

Commit discipline: verify → commit, in that order, so the tree is never
committed in a state where the checks fail.

---

## Next action

**S2 — the storage location.** It is static, cheap, and it decides whether
staging into XRAM is cheap (a read-back primitive exists) or needs a full
flash path. It also settles the fallback question before S3 is written.
