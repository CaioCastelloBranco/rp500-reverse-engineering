# RP500 User-Cab Firmware — Build Roadmap

Status: Phase 0 **passed on hardware** (2026-11-10). Companion to
`gsp1101_to_rp500_feasibility.md` (§13–14: port spec) and `FINDINGS.md`
(concise summary). Facts re-verified 2026-11-11 — `verify_all.py` 253/253,
`04_analysis_scripts/audit_claims.py` 94/94.

**Goal:** The RP500 accepts a user IR (WAV) over USB-MIDI using the stock
Jcabinet protocol, stores up to ten of them, lists them as `USER 1..10` in the
cabinet menu, and plays them through the **existing** DSP path.

---

## 0. The corrected model (read this first)

**The RP500's DSP link does one thing:** it streams a **fixed 24-byte
parameter descriptor** from code space to the DSP data port `0xD070` — bank 14
from `0x2DC2`, bank 15 from `0x2E3B`, both read with `MOVC A,@A+DPTR`. The
block is **identical in both banks** and is immediately followed by code, so it
is a cabinet-independent **DSP parameter descriptor**. There are **no factory
cabinet IRs**: the factory cabinets are parametric DSP models (a strict scan
for 128-tap coefficient blocks finds zero in every image we have), so an
impulse response only exists in the **user-cabinet feature** — which the
GSP1101 added in firmware C54. The host differentiates cabinets by writing
DSP registers from the per-model handlers.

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

**The single gate:** the RP500's AudioDNA2 must be able to **convolve with a
user IR** — not merely accept bytes. The factory cabinets are *parametric
models*, so an IR is a different kind of data entirely, and "a DSP that only
implements parametric cab models cannot render a user IR". Same chip family,
same host interface as the GSP — **23 addresses are common to all three
images** (RP500 v2.0, GSP C48, GSP C63), including the complete handshake set:
the DSP-window registers `0xD01E/1F/20, 0xD034, 0xD050, 0xD05A/5B, 0xD066/69/6D/6E/6F,
0xD070` and the command ports `0xE000/0xE200/0xE400/0xE800` — so the
capability is very likely present. But the RP500 firmware never exercises that
path, so it has to be **measured**.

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

Each step is cheap, reversible, and gated.

### S1 — The DSP payload path (structure known)

| Fact | Where |
|---|---|
| RP500 streams to `0xD070` from **two code-sourced sites** | bank 14 `0x9ABA`, bank 15 `0xBEAC` |
| both reads are `MOVC A,@A+DPTR` (code space) | `0x9AB6`, `0xBEA8` |
| sources | `0x2DC2` (bank 14), `0x2E3B` (bank 15) — **24 bytes, identical**, then code |
| a third path also writes `0xD070` | the 113-byte configuration block at bank 14 `0x2C80` / bank 15 `0x2CBB` (identical), copied into DSP registers `0xD000`–`0xD070`, skipping `0xD059` |
| the 16-bit byte counter | XRAM `0xFF24` (hi) / `0xFF25` (lo) |
| the source address | `base + counter` (DPTR built with `ADD A,#lo` / `ADDC A,R6`) |
| flow control | status `0xD06E` bits 2/3; the DSP's ready flag is bit 0 of `0xD070` |
| setup helper | bank 15 `0xDBB3` writes `0xD020` / `0xD05B` / `0xD06D` / `0xD06F` |
| **no length limit** | the host keeps sending as long as the DSP acknowledges; the `0x7FF8` compare (`0xBE3D`/`0xBE40`) is a **stall abort** on the *"status did not change"* path, not a byte cap. **Measured:** 118 650 bytes and still going, with an always-acknowledging DSP |

The GSP's counterpart (the path we must add) lives in C63 bank 15 at `0x2F12`
and `0x3072`; it reads `XRAM 0x2603+index`, stops when `index == length`
(`XRAM 0x2704`) and writes **`0xF5`** to `0xD070` as the terminator.

**Empirical anchor:** `04_analysis_scripts/rp500_ucsim_stream.py` captures the
real stream under uCsim with a modelled DSP — the first 24 bytes at `0xD070`
are exactly the descriptor at `0x2E3B`, and everything after is code
(`05_evidence/2026-11-11_ucsim_dspstream_long.md`).

### S2 — Where user cabs live (storage)

The updater's own flash-map transaction shows the firmware flash is exactly
1 MB and is **fully overwritten** by an update. Yet the unit stores 100 user
presets (`RP500_OM_EN.txt` line 1929) — so the presets live on a **separate**
device. User cabs belong there (survives updates), not in the firmware image's
`0x5FD0` free run (which would be wiped). S2 locates that store (pre-set bulk
dump path, `SEND BLOCK` in bank 15). Gate: we know the read primitive and the
address space where cabs live.

### S3 — The gating experiment: can the RP500's DSP take a variable-length block?

Cheap, non-destructive, no UI needed:

1. **In the simulator (no hardware):** patch a copy of the image so the bank-15
   stream routine reads XRAM instead of code space and terminates with `0xF5`;
   drive it with the DSP handshake model and confirm the bytes and the
   terminator reach `0xD070` in the right order.
2. **On hardware (minimal build):** a stub that writes a 512-byte record
   (128 × int32) to `0xD070` followed by `0xF5`, triggered by the existing
   cabinet-select path for one slot. Listen and look at the output.

Gate: **the DSP renders the 512 bytes.** If it does not, the feature is
blocked in hardware and we stop there — that is a legitimate, publishable
result.

### S4 — The rest of the host work (only if S3 passes)

Receiver (`0x7A` data + `0x73` commit, Super7 unpack, XOR/`0x7F` checksum,
handshake reply) → storage (10 × 2048 B, atomic commit) → staging
(copy into XRAM, the GSP's `0x1483+` → `0x2603+` step) → the new terminated
XRAM stream → UI (cab table 28 → 38 entries, `USER 1..10`).

Gate: the unit shows `USER 1..10` and accepts a WAV through stock Jcabinet.

### S5 — Verify on hardware

Upload with the **stock Jcabinet app**, select `USER 1`, listen, power-cycle.
Gate: the IR survives a reboot.

---

## Toolchain (installed, proven)

| Tool | Version | Role |
|---|---|---|
| SDCC | 4.5.0 | mcs-51 **compiler** (`sdcc`), assembler (`sdas8051`), linker (`sdld`) |
| uCsim `s51` | 0.8.15 | 8051 **simulator** (bank-switch + DSP handshake model verified) |
| Zig | 0.17.1 | host compiler for the "compile twice" test oracle |
| `at51`/`delsum`/`biodiff` | 8051Enthusiast | 8051 RE toolbox |

Pattern: **compile twice, test once** — portable C → host build = oracle, SDCC
build = what goes into the firmware. Verified end to end with
`04_analysis_scripts/ucsim_check.py`.

The stock firmware itself runs under the simulator (3.65 billion ticks), the
bank-switch mechanics are proven (3 001 switches, 0 spurious hits; reset path
selects bank 15), and the DSP handshake is modelled in
`04_analysis_scripts/rp500_ucsim_dsp.py`.

---

## Risk register

| Risk | Mitigation |
|---|---|
| Bad image | Recoverable: bootloader fallback reported by the uploader author; never tested destructively; every build stays a minimal delta from stock |
| Bank space / reachability | `0x5FD0` free run for stubs; free run proven all-`0xFF` (24 528 bytes) |
| Atomicity failure | Free-sector write + pointer flip |
| **The DSP rejects a variable-length block** | **The one real gate** — S3 tests it before anything else is written; if it fails, the project stops with a documented negative result |
| Bank/hook mistakes | Emulator unit tests before flashing |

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

Reproduce:
```
python verify_all.py
python 04_analysis_scripts/audit_claims.py
python 04_analysis_scripts/digbin_pack.py verify 01_source_firmware/rp500V20.DigBin
python 04_analysis_scripts/patch_cab_name.py --old DIGISPKR --new CAIO4X12
python 04_analysis_scripts/patch_updater.py
```

The cab list is a 28-entry pointer table at `bank4:0x478E` pointing at 9-byte
records from `bank4:0x3486`; the record is the menu string, so one 8-byte edit
renames the cabinet. `patch_cab_name.py` refuses to run if the old name is not
unique in the image.
