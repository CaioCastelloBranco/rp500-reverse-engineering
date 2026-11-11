# RP500 Storage — where the 100 user presets live (roadmap S2)

**Question:** the RP500 stores 100 user presets and 100 factory presets. A user
cab would have to live somewhere too. Where?

**Answer:** **not in the RP500's flash, not in RAM, and not in any external
data device.** By elimination the presets live **inside the AudioDNA2 DSP**, and
the natural carrier for a user IR is the **bulk preset service the RP500
already has over MIDI**.

Everything below is re-derived by
`04_analysis_scripts/rp500_memmap.py` and `04_analysis_scripts/audit_claims.py`
and is checked against the archived flash log.

---

## 1. The device's flash is 1 MB, and a firmware update rewrites all of it

The device reports its own flash geometry during the update (opcode `0x78`,
archived in `05_evidence/2026-11-10_rp500_updater_flash.log`):

```
Flash map: maxBlock=256, segments=16
  segment addr=0x00000000 size=0x00010000 (65536 bytes)
  ...
  segment addr=0x000F0000 size=0x00010000 (65536 bytes)
Data to write: 1048576 bytes across segments (image bytes: 1048576)
```

16 × 64 KB = **exactly 1 MB** — the whole device flash is firmware.

Now the important detail: **which blocks does the updater actually write?**

| | count |
|---|---|
| 256-byte blocks in a 1 MB image | 4 096 |
| blocks the log sent (`0x7A` data frames) | **4 039** |
| all-`0xFF` blocks in the patched image | 606 |
| …of those, in segment 0 (the first 64 KB) | 58 |
| …of those, in segments 1–15 | **548** |

4 096 − 4 039 = **57 blocks skipped**, and segment 0 alone contains 58 empty
blocks. So the rule is exactly:

> **The all-`0xFF` skip applies only inside segment 0. Every empty block in
> segments 1–15 is written.**

That includes **bank 1's 24 528-byte free run at `0xA030`** — the `0x5FD0`
region the roadmap had provisionally earmarked for stub code. It is *not*
persistent storage: the next firmware update writes over it.

⇒ **There is no persistent space in the RP500's firmware flash.**

## 2. There is no RAM store either

`04_analysis_scripts/rp500_memmap.py` maps every XDATA access the firmware
makes (all 16 banks, instruction-aligned):

| XDATA band | writes | reads | what it is |
|---|---|---|---|
| `0x0000`–`0xCFFF` | **3** | 0 | stray writes only |
| `0xD000`–`0xDFFF` | 7 | 57 | the **AudioDNA2** window |
| `0xE000`–`0xEFFF` | 57 | 21 | the DSP **command** ports (`0xE000`, `0xE200`, `0xE400`, `0xE600`, `0xEE00`) |
| `0xF000`–`0xFFFF` | 715 | 2 531 | the 8051's own scratch |

215 distinct written addresses in total, and **nothing** in the first 48 KB of
XRAM. The firmware also uses `MOVX @R0` / `@R1` heavily (1 679 + 1 366 writes,
833 + 1 054 reads) — but every one of those is to the low XRAM scratch area,
not to a paged device.

⇒ **The firmware keeps no persistent data of its own.**

## 3. No external data device is driven

No `MOVX` in the firmware targets a paged or aliased range; the only
external devices the 8051 talks to are the **AudioDNA2** (window `0xD000` and
the command ports) and its own program memory (the 1 MB flash, read with
`MOVC`). There is no SPI/I²C bit-banging driver and no external EEPROM.

## 4. Therefore: the presets are inside the DSP

With (1) flash fully committed to firmware, (2) no RAM store and (3) no
external device, the only place left for 100 user presets *and* 100 factory
presets is **inside the AudioDNA2 DSP**. The 8051's job is to push parameter
values to it; the DSP holds the sounds.

That is consistent with what the DSP is seen to do elsewhere: it is a **data
source**, not only a sink.

- The **GSP1101 pulls blocks out of the DSP**: `MOVX A,@DPTR` on `0xD070`,
  storing into `XRAM 0x24FE+index` (C63 bank 15 `0x2F83`–`0x2F9F`).
- The **RP500 reads `0xD070` back** in its own stream routine: bank 15
  `0xBE8F`, bank 14 `0x9A9D`.

⇒ The AudioDNA2 is a peer that hands data back. That is exactly what a
preset store needs.

## 5. The carrier for a user IR already exists

The RP500 firmware contains a **bulk preset service** — the MIDI messages the
unit uses to dump and restore its presets to a PC:

| string | where |
|---|---|
| `PRESET  `, `RESTORE   `, `RESTORED  `, `ALL DONE` | bank 15 `0x5267`, `0x525C`, `0x528B`, `0x5282` |
| `BULKERR1`, `PID %04X  `, `POS     %02X` | bank 15 `0x5279`, `0x5234`, `0x523F` |
| `FACT RST  `, `FLERR `, `BUSY `, `ERASE ` | bank 15 `0x52A8`, `0x524C`; bank 7 `0x3FBD` |

So the unit can already (a) receive a block of preset data over MIDI, (b) store
it, and (c) hand it back out. **That is the path a user IR should use** — not
a new flash slot, because there is no free flash, and not X-Edit (X-Edit has
its own table and does not reflect firmware cab names).

## 6. What this changes in the port plan

| | Before S2 | After S2 |
|---|---|---|
| Where does the 2048-byte user-cab record live? | "a flash slot beside the presets" — **wrong, there is no such slot** | **inside the DSP**, delivered over the existing bulk MIDI service |
| Storage work in S4 | write 10 × 2048 B to a flash area | receive over MIDI → hand to the DSP; the DSP keeps the slots |
| Is a new flash-write primitive needed? | assumed yes | **no** |
| What is the gate? | "can the DSP render an IR?" | **unchanged and now sharper** — the IR must go into the DSP's own memory, and the DSP must convolve with it |

## 7. What is *not* proved here (honest limits)

- The exact code that stores a preset was **not** located. "The presets live
  inside the DSP" is a **deduction** from (1)+(2)+(3) plus the DSP-is-a-source
  observation — not a direct sighting of a preset-save routine.
- The one alternative not fully excluded: the DSP window (`0xD000`–`0xDFFF`)
  could in principle alias an EEPROM behind the DSP. Nothing in the firmware
  writes a contiguous block there, so that is unlikely, but it is not excluded
  by this analysis.
- The bulk preset service's **framing** (message IDs, block size, checksum)
  has not been decoded — only its message names are known. That is the next
  piece of work, and it is directly reusable: whatever framing carries a preset
  can carry a user IR.

## 8. Next step

**Decode the bulk preset service** (message IDs `0xEA`–`0xEF` in the table at
bank 15 `0x51FA`, the masks `0x1F/0x3F/0x7F/0xFF` at `0x51F0`, and the
handlers behind `PRESET`/`RESTORE`). That yields the transport a user IR would
use — and it is *host-side only*, so it can be done entirely in the simulator
before anything is flashed.
