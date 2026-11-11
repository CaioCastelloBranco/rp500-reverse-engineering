# RP500 User-Cab Firmware — Findings

**Objective:** Can the GSP1101 user-cabinet (IR) feature be ported to the DigiTech
RP500?

**Answer (re-verified 2026-11-11):** The *mechanism* is portable and every byte
of the host-side protocol is recovered — but **the port is not the one-byte
source swap it was previously described as.** Re-verification of the RP500
image against the GSP images shows:

> The RP500's DSP link carries only a **fixed 24-byte parameter block** read
> from code space. The GSP1101's user-cabinet feature runs on a **completely
> separate, variable-length, XRAM-sourced DSP stream** that the RP500 firmware
> does not have. The RP500 therefore needs that path **added**, not patched.

Everything below is re-derived from the artifacts by
`04_analysis_scripts/audit_claims.py` (106/106) and `verify_all.py` (253/253);
nothing is carried over from memory.

---

## 1. What the feature is

The GSP1101 accepts a user IR (WAV) over USB-MIDI with the **stock Jcabinet
protocol**, stores up to ten of them, lists them as `USER 1..10` in the cabinet
menu and plays them through the DSP. The IR is **mono** — the downloader takes
the **first 128 samples of the left channel** and applies them to **both
outputs** (GSP1101 C54 release notes, lines 303–310).

The stored record is **2048 bytes** (`usercab_encode.py`):

| Offset | Size | Content |
|---|---|---|
| `0x000` | 4 | `00 5C 00 05` header |
| `0x004` | 8 | `00 05`, slot×8, `00 00 00 08 00` |
| `0x00C` | 4 | sample count, BE32 (0x80 = 128) |
| `0x010` | 512 | **128 × signed 32-bit BE coefficients** |
| `0x7E7` | 23 | filename, NUL padded |
| tail | 2 | slot, flag (flag = audition/store) |

---

## 2. Findings

| # | Finding | Evidence |
|---|---|---|
| 1 | The RP500 writes the DSP data port `0xD070` from **two code-sourced stream sites** — bank 14 at `0x9ABA`, bank 15 at `0xBEAC` — both `MOVC A,@A+DPTR`. It has **zero** XRAM-sourced streams. | `audit_claims.py` §1 |
| 2 | Those streams read a **24-byte block** at `0x2DC2` (bank 14) / `0x2E3B` (bank 15), **identical in both banks**, and the block is **immediately followed by executable code** (`0x2DDA` / `0x2E53` = `E6` = `MOV A,@R0`, the head of a function). | `audit_claims.py` §2 |
| 3 | ⇒ The RP500's streamed block is a cabinet-independent **DSP parameter descriptor**, not an impulse response. **There are no factory cabinet IRs anywhere in this product family** — the factory cabinets are **parametric DSP models** (a strict scan for 128-tap coefficient blocks finds **zero** in the RP500, the GSP C48/C63 and the GSP V20 images), so an IR is a thing that only exists in the **user-cabinet feature**, which the GSP1101 added in firmware C54. The RP500 manual never mentions impulse responses. | `README_FIRST.md` (strict FIR-block scan); `audit_claims.py` §2 |
| 3b | A **third** path also reaches `0xD070`: a **113-byte DSP configuration block** (bank 14 at `0x2C80`, bank 15 at `0x2CBB` — **byte-for-byte identical**) copied one byte at a time into DSP registers `0xD000`–`0xD070`, skipping `0xD059`. Its last byte lands on `0xD070`. | `audit_claims.py` §1b |
| 4 | The GSP1101 has a **second, variable-length DSP path**: 32 XRAM-sourced stores (2 per bank × 16 banks), base `0x2445+index` (C48) / `0x2603+index` (C63), bounded by a length cell (XRAM `0x2546` / `0x2704`) and **terminated with `0xF5`** written to `0xD070`. | `audit_claims.py` §3 |
| 5 | The GSP's user IR is **staged in XRAM** before it is streamed: a copy routine (C63 bank 15 `0xD7D1`) moves `XRAM 0x1483+index` → `XRAM 0x2603+index`, count in `XRAM 0x14C3`. | `audit_claims.py` §3 |
| 6 | The GSP also has the **same two code-space streams** as the RP500 (banks 14/15), with a **16-byte** block that **shares 8 bytes** with the RP500's 24-byte block — i.e. the same platform routine, a different parameter descriptor. | `audit_claims.py` §3 |
| 7 | The RP500 and the GSP use the **same host↔DSP handshake registers**: **23 addresses are common to all three images** (RP500 v2.0, GSP C48, GSP C63) — the 13 DSP-window registers `0xD01E/1F/20, 0xD034, 0xD050, 0xD05A/5B, 0xD066/69/6D/6E/6F, 0xD070` and the command ports `0xE000/0xE200/0xE400/0xE800`. Same chip family ⇒ the variable-length path is very likely present in the RP500's DSP — **but that is a hypothesis, not a measurement.** | static analysis |
| 8 | The RP1000 V12 runs the **same loader** (same two code-space streams, same bases `0x2DC2`/`0x2E3B`, same DSP port counts) — a shared AudioDNA2 platform routine, not an RP500 quirk. | `audit_claims.py` §5 |
| 9 | The host has **no length limit** on the DSP stream. The `0x7FF8` compare (bank 15 `0xBE3D`/`0xBE40`) sits on the *"the DSP status did **not** change"* path, so it is a **stall abort** (≈256 consecutive polls with an unchanged status, once the byte counter's high byte reaches `0x7F`/`0x80`), not a length cap. *(This corrects the earlier "cap 0x7FF8 bytes" wording.)* | `audit_claims.py` §4 |
| 9b | **Measured, not inferred:** with a DSP model that always acknowledges, the firmware pushed **118 650 bytes** at `0xD070` and was still going — the first 24 are the descriptor, everything after is **code**. A real DSP must terminate the transfer by ceasing to acknowledge; the RP500 sends no terminator and no length. | `05_evidence/2026-11-11_ucsim_dspstream_long.md`, `rp500_ucsim_stream.py` |
| 10 | The **upload protocol** is fully recovered: `0x7A` data + `0x73` commit, Super7 packing, XOR/`0x7F` checksum; commit **flag = audition/store**; **gain = dB at upload**; **10 slots**; the upload targets the **selected slot**. | `usercab_encode.py`, C63 release notes |
| 11 | The **build works on hardware**: patched image flashed via updater rev 2.1, cab 24 renamed, unit boots. | `05_evidence/2026-11-10_rp500_updater_flash.log` |

---

## 3. What changed on re-verification (important)

The earlier draft of this file described the port as a **source swap**: change
`MOVC A,@A+DPTR` to `MOVX A,@DPTR` in the RP500's stream so it reads the
stored user record instead of code space. **That is wrong**, and the audit
proves why:

| | RP500 | GSP1101 |
|---|---|---|
| code-space streams to `0xD070` | 2 (24-byte parameter descriptor) | 2 (16-byte parameter descriptor) |
| other writes to `0xD070` | 1 (the 113-byte configuration block) | many |
| **variable-length XRAM streams** | **0** | **32** (the user-IR path) |
| terminator `0xF5` | never written | yes |

The RP500's 24-byte block is a *parameter descriptor*, identical for every
cabinet, and the emulator confirms byte-for-byte that it is what reaches the
DSP. Swapping its source would not deliver a user IR; it would deliver
different 24 bytes. The GSP's user IR travels on the **other** path.

**Corrected port shape:** *add* a GSP-style terminated XRAM stream to the
RP500, stage the 2048-byte record into XRAM, and select it for `USER 1..10`.

---

## 4. The port (corrected spec)

| Piece | What | Size | Risk |
|---|---|---|---|
| **Receiver** | `0x7A` data + `0x73` commit, Super7 unpack, XOR/`0x7F` checksum, handshake reply; writes the 2048-byte record into the staging area | one 8051 stub | low — protocol fully recovered |
| **Storage** | 10 slots × 2048 B + atomic commit (write → verify → flip) | 20 KB | low |
| **Staging** | copy the selected record into XRAM (the GSP does `XRAM 0x1483+` → `XRAM 0x2603+`) | ~30 B | low |
| **DSP stream** | **new**: XRAM → `0xD070`, length-bounded, terminated with `0xF5`, status-polled at `0xD06E` — a port of the GSP's pull routine, one copy in the replicated prefix | ~80 B | **medium — the DSP must accept it** |
| **UI** | cab table 28 → 38 entries, `USER 1..10` | table + menu branch | medium |

**Storage location:** the RP500's firmware flash is exactly 1 MB and fully
overwritten by an update, yet the unit stores 100 user presets → presets live
on a **separate device**. User cabs belong there (survives updates), not in
the firmware's `0x5FD0` free run (which would be wiped). The free run stays as
staging space for stub code.

**The gate:** everything above is host-side work we can do. What it cannot do
is make the RP500's AudioDNA2 *render* a user IR. Now that we know there are
no factory IRs, that means something sharper: the factory cabinets are
**parametric models** (an index into the DSP), while a user IR is a
**different kind of data** that needs the DSP's convolution path — "a DSP that
only implements parametric cab models cannot render a user IR". The RP500's
firmware never asks its DSP for one, so we cannot read the capability off the
image — it has to be **measured** (see §7).

---

## 5. What we will NOT attempt

- New DSP commands or register-level changes — the register map is shared with
  the GSP; the path we need is one the GSP already uses
- Stereo user IRs — the manual specifies left channel only, applied to both
  outputs
- A GSP-identical UI — the RP500's cab list is 8-character names
- Any destructive experiment on the unit (bootloader fallback is reported, not
  tested)

---

## 6. Recheck of assumptions (all verified by test)

| Assumption | Test | Verdict |
|---|---|---|
| The `0x5FD0` free run is genuinely unused | dumped bank 1 `0xA030`..`0xA030+0x5FD0`: **24 528 bytes, 0 non-`0xFF` bytes**; ends exactly at the bank boundary | **HOLDS** |
| Firmware flash = exactly 1 MB, fully overwritten by update | updater `0x78` flash-map transaction: **16 segments × 0x10000**, write covered all | **HOLDS** |
| The RP500's DSP stream is code-sourced | 2 stores to `0xD070`, nearest preceding load is `MOVC` in both cases | **HOLDS** |
| The GSP's IR path is XRAM-sourced | 32 stores whose nearest preceding load is `MOVX`; one base + index each | **HOLDS** |
| The RP500's streamed block is not an IR | 24 bytes, identical in both cabinet banks, followed by code | **HOLDS** |
| Prefix identical in all 16 banks; same address = different code per bank | asserted by `verify_all.py`; bank 14 vs bank 15 at `0x80D2` disassemble differently | **HOLDS** |
| GSP's XRAM path predates the user-cab feature | C48 (no user cabs) already has 32 XRAM-sourced streams | **HOLDS** |
| The `0x5FD0` free run is **not** persistent storage | the updater's all-`0xFF` skip applies only to segment 0; **all 548** empty blocks in segments 1–15 (including bank 1's `0xA030` free run) are written on every update | **HOLDS** |
| The RP500 has **no MOVX-visible store** | 215 distinct written XDATA addresses, all in the DSP window / DSP command ports / 8051 scratch; **3** stray writes below `0xD000` | **HOLDS** |
| "…therefore the presets are in the AudioDNA2" | — | **REVISED** — a bit-banged serial device is invisible to the XDATA map; see the next row |
| The RP500 speaks the **gdigi/HMG preset protocol** | its MIDI dispatch table (bank 7 `0x699E`) carries **all 12** of gdigi's preset message IDs, with handlers at `0x6Axx` | **HOLDS** (machine-checked) |
| "Save preset" = **`MOVE_PRESET` (0x39)** | payload `<srcBank> <srcIndex> <dstBank> <dstIndex> <name>\0 <flags>`; gdigi stores edit buffer (`4`,0) → user (`1`,x) | **HOLDS** |
| The platform has **several preset back-ends** | gdigi: `SYSTEM 0`, `USER 1`, `ARTIST 2`, `MEDIA_CARD 3`, `EDIT_BUFFER 4`, `FACTORY2 5`, `EXTERNAL 6`; the firmware branches on the bank in `MOVE_PRESET` | **HOLDS** |
| The RP500's DSP can accept a user IR | **not tested** — the RP500 firmware never uses a variable-length path | **OPEN** |

---

## 7. Remaining unknowns (in priority order)

| # | Question |
|---|---|
| S2 | ~~**Where do user cabs live on the RP500?**~~ — **PARTLY CLOSED** (`06_deliverable/rp500_storage.md`): not in the firmware flash (1 MB, fully rewritten) and not in XRAM (no store). The **protocol** is closed (`rp500_preset_protocol.md`); the **physical store** is still open — the leading candidate is a serial (SPI/I²C) device, which the XDATA map cannot see. |
| S2b | ~~Decode the bulk preset service~~ — **CLOSED** (`rp500_preset_protocol.md`): the RP500's dispatch table matches gdigi's IDs 12/12; `MOVE_PRESET` (0x39) framing recovered; banks mapped. |
| S2c | **Find the serial store** — follow the `MOVE_PRESET` user branch (bank 7 `0xABD2` → `0x0B4B` → `0xD8AD`) to the routine that emits `ERASE `/`FLERR `, and identify the device and its layout. |
| S3 | **Can the RP500's AudioDNA2 take and render a user IR?** — the single gating question. Simulator first (patched stream routine: XRAM source, `0xF5` terminator, DSP handshake model), then a minimal hardware build that sends a 512-byte record and produces audible output. |
| S4 | Which bank/dispatcher entry selects the stream? — the bank-select picks the stream routine; the exact branch inside the `0x80xx` handler is still to be pinned (the RP1000 cross-check is available). |
