# Agent report — DSP-facing far-call API entries, RP500 bank 15

**Date:** 2026-12-01
**Scope:** the 12 bank-15 far-call targets named by the parent task.
**Status:** static analysis only. Nothing was flashed, no device was touched.
**Tool:** Ghidra 12.2 PUBLIC, language `8051:BE:16:default`, headless.
**Private project:** `%TEMP%\opencode\agent_dspapi_proj` (project `Bank15DspApi`).
The shared project `ghidra_proj122` was not opened.

**Inputs**

| Item | Value |
|---|---|
| Bank slice | `08_ghidra_banks/rp500_v20_bank15.bin` |
| Slice SHA-256 | `a4ec35124f214463ef330241a6a1be3d92bf3b639db8cefcfdb66a0854d0c9d3` (matches Phase 1) |
| Seed file | 12 hex addresses, one per line; SHA-256 `8bbb494ce49d299db9942517150d2b3b23dd1ba83035dc1ffb5ed1a802ec64f1` |
| Seeds | `B0B2 B466 B6A9 B8E8 B9B2 BA95 BC52 BD16 BF75 9D44 D4CD D6B4` |

**Method**

```powershell
& analyzeHeadless.bat "$env:TEMP\opencode\agent_dspapi_proj" Bank15DspApi `
  -import 08_ghidra_banks\rp500_v20_bank15.bin `
  -processor 8051:BE:16:default -loader BinaryLoader -loader-baseAddr 0x0 `
  -scriptPath 04_analysis_scripts\ghidra_scripts `
  -postScript SeedBank15.java "$env:TEMP\opencode\agent_dspapi_seeds.txt"

& analyzeHeadless.bat ... -process rp500_v20_bank15.bin -noanalysis `
  -postScript DecompileAt.java B0B2 B466 B6A9 B8E8 B9B2 BA95 BC52 BD16 BF75 9D44 D4CD D6B4

& analyzeHeadless.bat ... -process rp500_v20_bank15.bin -noanalysis `
  -postScript DumpBank15.java
```

Seeding + analysis created **195 functions**. The seeder reported `SEEDED 11 skipped 1` (one address was already a function after auto-analysis). The decompile of all 12 completed. Raw logs: `%TEMP%\opencode\agent_dspapi_import.log`,
`..._decompile.log`, `..._dump.log`.

Two derived artifacts sit next to this report:

- `agent_dspapi_decompiled_c.txt` — the verbatim `DecompileAt.java` output for all 12 entries.
- `agent_dspapi_fixed_ports.tsv` — all 108 `MOVX` sites in the 12 entries whose
  DPTR is a tracked constant (the trace follows `INC DPTR`, and a write to
  `DPL`/`DPH` invalidates it). This is the corrected replacement for the
  constant-DPTR column of `2026-12-01_bank15_dsp_access.tsv`.

**Reading the C.** Ghidra's 8051 decompiler renders the firmware's 16-bit XDATA
pointer arithmetic as `CONCAT11(DAT_INTMEM_31 ± carry, DAT_INTMEM_32 + offset)`.
`DAT_INTMEM_31`/`DAT_INTMEM_32` are the high/low bytes of one INTMEM-resident
16-bit pointer (`0x31` = DPH, `0x32` = DPL). The instruction listings in
`..._dump.log` are the authority for addresses and directions; the C is quoted
only to show the shape of the logic. Snippets labelled "(core)" are lightly
edited for readability: the `CONCAT11(...)` pointer expressions are replaced by
`ptr+0xNN` and a few conditions are simplified, but no port, direction or call
was changed. Elisions are marked `...`. The unedited text is in
`%TEMP%\opencode\agent_dspapi_c_<addr>.txt`.

---

## 0. Summary

| Entry | Body | Direct fixed XDATA ports | Indirect bus traffic | Direct callees |
|---|---:|---|---|---|
| `9D44` | 455 | `R D05A` (bit 5, four poll loops) | 5-byte records at `FE4D+5*i`; `W rec.ptr+0x15`; `W rec+3/+4` | none |
| `D4CD` | 72 | `W D02A`, `W D02C` | none | none |
| `D6B4` | 66 | `W D01F`, `W FDF0` ×2, `W E200`, `W E400`, `W EE00`, `W E600`, `W FDFC`, `W E000` | none | `D1B6 DFEF CBC4 C953 0F11 0F17` |
| `B0B2` | 318 | `W FE8F`, `W FE90`, `RW FE8F`, `RW FE90`, `RW FDFC`, `W E000`, `W F4D3` | pointer +0x00/+0x05/+0x2A/+0x2F/+0x33/+0x4D/+0x4F/+0x53/+0x59 | `14B8` ×3 |
| `B466` | 286 | `W F1A4`, `R F1A4`, `W FE8F`, `W FE90`, `RW FE8F`, `RW FE90`, `RW FDFC`, `W E000`, `W F4D3` | pointer fields (same family as B0B2); table `R F1AC+cursor` | `14CE 14B8` |
| `B6A9` | 282 | `RW FE40`, `RW FE41`, `RW FE42`, `RW FE43`, `RW FE44` | table `R FE4D+5*i`; pointer +0x4C…+0x50/+0x57 | `1712 16B8` |
| `B8E8` | 202 | `R E800` ×2 | pointer +0x04/+0x06…+0x29 | none |
| `B9B2` | 227 | none | all via callees | `1783 171E 176B 9F0B 9F0D 9D44` |
| `BA95` | 218 | `R FDF5/FDF6` (8×) | INTMEM `0x1D/0x1E`; SFR `0x8E` | `188A` ×8 (pointer call) |
| `BC52` | 196 | none | pointer +0x00/+0x05/+0x3D…+0x46 | none |
| `BD16` | 209 | `W FD7A`, `W FD7B`; `R FD7C+idx` | generic-pointer store | `25DE 5508 14CE 1409` |
| `BF75` | 190 | `RW FD69/FD6A`, `RW FD72/FD73`, `RW FD6B/FD6C` | none | 7 far-call thunks + `6A43` ×2 |

Only **three** entries touch the `0xD000–0xDFFF` DSP window directly (`9D44`,
`D4CD`, `D6B4`), matching the earlier count. `B0B2` and `B466` also write
`0xE000`, `D6B4` writes `0xE000/0xE200/0xE400/0xE600/0xEE00`, and `B8E8`
reads `0xE800`. The remaining six (`B6A9`, `B9B2`, `BA95`, `BC52`, `BD16`,
`BF75`) are buffer/queue/copy/parameter services whose bus traffic is indirect
or delegated to callees.

---

## 1. `0x9D44` — per-record DSP handshake / state advance

**Size** 455 bytes (`9D44–9F0A`). **Callers in bank 15:** `9F0D` (two sites),
`B9B2`. **Callees:** none.

**Direct fixed ports:** only `0xD05A`, always read. The function contains four
back-to-back poll loops on bit 5 of that byte:

```c
do { } while ((DAT_EXTMEM_d05a >> 5 & 1) == 0);
do { } while ((DAT_EXTMEM_d05a >> 5 & 1) == 1);
do { } while ((DAT_EXTMEM_d05a >> 5 & 1) == 0);
do { } while ((DAT_EXTMEM_d05a >> 5 & 1) == 1);
...
*(undefined1 *)CONCAT11(*pcVar3 - ...,bVar2 + 0x15) = 1;   /* record.ptr+0x15 = 1 */
```

**Computed traffic.** A table of 5-byte records is indexed by the low byte of the
argument (record index): `base = 0xFE4D + 5*index`. Fields used:

| Offset | Use |
|---|---|
| `+0`, `+1` | 16-bit XDATA pointer `P` |
| `+2` | state byte, values 0,1,2,4,5 observed |
| `+3` | armed/enable byte (0 = return immediately) |
| `+4` | trigger byte (0/1/2/7 observed); must equal 1 for the handshake |

State dispatch (core shape):

```c
if (base[3] == 0) return;
state = base[2];
if (state == 0)      P[0x15] = (base[4] == 1) ? 0x11 : 1;
else if (state == 1) P[0x15] = 2;
else if (state == 2) P[0x15] = 7;
else if (state == 4) P[0x15] = 5;
else if (state == 5) P[0x15] = 6;
if (base[2] == 0 && base[4] == 1) {
    /* the four D05A.5 poll loops above */
    P[0x15] = 1;
}
base[3] = 0;
base[4] = 0;
```

**Interpretation (inferred).** A per-record protocol state machine: it publishes
a state/command byte at `record.ptr+0x15` and, for an armed record in state 0,
clocks a four-edge sequence on `D05A` bit 5 and marks the record done. The
four alternating polls are a handshake/clock pattern, not a status test.

**Correction to prior evidence.** There is **no `0xD05B` access in this
function**. All four `MOV DPTR,#D05A` sites are the only fixed-DPTR loads; the
apparent `D05B` reads/writes in `2026-12-01_bank15_dsp_access.tsv` (rows
`9ED5/9ED8/9EE4/9EF7/9F07`, `dptr_set_at 9EBE`) are a stale-constant artifact:
at `9EC5` the code rebuilds DPTR from `0xFE4D + 5*index`, so those MOVX sites
are table-pointer accesses, not `D05A+1`. The Phase 1 note repeats the artifact.

---

## 2. `0xD4CD` — two-way `0x18` write to `D02A`/`D02C`

**Size** 72 bytes. **Callers/callees:** none (leaf).

**Decompiled C (core; register-save prologue, frame arithmetic simplified):**

```c
cVar1 = (char)DAT_INTMEM_38;
DAT_INTMEM_38 -= 2; *DAT_INTMEM_38 = BANK0_R4; *(cVar1-1) = BANK0_R5;
puVar2 = DAT_INTMEM_38;
DAT_INTMEM_38 -= 2; *DAT_INTMEM_38 = BANK0_R6; puVar2[-1] = BANK0_R7;
if (DAT_INTMEM_38['\x02'] == '\0') {          /* R4 == 0 */
    if (DAT_INTMEM_38['\x03'] == '\x01') {    /* R5 == 1 */
        DAT_EXTMEM_d02a = 0x18;
        DAT_EXTMEM_d02c = 0;
    }
    else if (DAT_INTMEM_38['\x03'] == '\0') { /* R5 == 0 */
        DAT_EXTMEM_d02a = 0;
        DAT_EXTMEM_d02c = 0x18;
    }
}
DAT_INTMEM_38 += 4;
```

(`0x38` is the firmware's INTMEM frame pointer; the prologue saves `R4–R7`, so
the test is on the incoming `R4`/`R5`.)

**Direct ports:** `W D02A`, `W D02C`; nothing else. `R4` must be 0 and `R5` must
be 0 or 1, otherwise the function returns without any bus access.

**Interpretation (inferred).** A two-channel selector: channel 1 (`R5=0`) gets
`D02A=0`, `D02C=0x18`; channel 0 (`R5=1`) gets the mirror image. `0x18` is an
unnamed constant; no evidence here says "volume", "mute" or "enable", so none of
those names is asserted.

---

## 3. `0xD6B4` — DSP/global initialise and hand-off (never returns)

**Size** 66 bytes (`D6B4–D6F5`). **Callers in bank 15:** none observed (reached
only through the far-call table). **Callees:** `D1B6`, `DFEF`, `CBC4`, `C953`,
`0F11`, `0F17`.

**Decompiled C (complete):**

```c
void FUN_CODE_d6b4(void)
{
  DAT_EXTMEM_d01f = 0xa0;
  DAT_EXTMEM_fdf0 = 1;
  DAT_EXTMEM_e200 = 0;
  DAT_EXTMEM_e400 = 0;
  DAT_EXTMEM_ee00 = 0;
  DAT_EXTMEM_e600 = 0;
  DAT_EXTMEM_fdfc = 0xc4;
  DAT_EXTMEM_e000 = 0xc4;
  FUN_CODE_d1b6();
  FUN_CODE_dfef(0);
  FUN_CODE_cbc4();
  FUN_CODE_c953();
  FUN_CODE_0f11();
  DAT_EXTMEM_fdf0 = 0;
  do {
    FUN_CODE_0f17();
  } while( true );
}
```

**Direct ports (in order):**

1. `D01F = 0xA0`
2. `FDF0 = 1`
3. `E200 = 0`, `E400 = 0`, `EE00 = 0`, `E600 = 0`
4. `FDFC = 0xC4`, then `E000 = 0xC4`
5. `FDF0 = 0`
6. infinite `LCALL 0F17`

**Callees (first level).**

| Callee | What it does (from its own listing) |
|---|---|
| `D1B6` (84 B) | `FDFC |= 0x02` and echo to `E000`; then nine `DD14(value,index)` writes: `(0x81,2) (0x80,2) (0x30,3) (0x09,4) (0x20,5) (0x20,6) (0,7) (0,8) (0,2)`; tail-jumps `E066` |
| `DFEF` (15 B) | `R5 = (R7 ? 0x29 : 0x09); R7 = 4; LCALL DD14` |
| `CBC4` (117 B) | `IP=0; IE=0; PCON=0x80;` then `C0E6`, `CD8B`, `DFDE`, `CDF5`, `001A`, `B7C3`, `87A1`… |
| `C953` (132 B) | long init chain; ends with `FDFC |= 0x08`, echo to `E000`, then tail-jumps `0DBB` |
| `0F11` | 6-byte thunk: `MOV DPTR,#0xEBD2; LJMP 0x0301` |
| `0F17` | 6-byte thunk: `MOV DPTR,#0x67DE; LJMP 0x02DB` |

`DD14` (40 B, reached from `D1B6`/`DFEF`/`E066`) is the shared access strobe:

```asm
MOV R3,0x07            ; R3 <- caller's R7
MOV DPTR,#0xFDFC ; MOVX A,@DPTR ; ANL A,#0xFB ; MOVX @DPTR,A
MOV DPTR,#0xE000 ; MOVX @DPTR,A
MOV R7,#0x9E ; LCALL D20A
MOV R7,#0x03 ; LCALL D20A
MOV R7,#0x05 ; LCALL D20A
MOV DPTR,#0xFDFC ; MOVX A,@DPTR ; ORL A,#0x04 ; MOVX @DPTR,A
MOV DPTR,#0xE000 ; MOVX @DPTR,A
RET
```

**Interpretation (inferred).** This is the "bring the DSP up and hand the CPU to
another bank" entry, not a callable leaf: it primes `D01F`, raises `FDF0` as a
busy flag, clears the four select/control windows (`E200`, `E400`, `EE00`,
`E600`), sets `FDFC=0xC4` and mirrors it to `E000`, runs four init routines,
drops `FDF0`, then loops forever in a bank-5 call. Because it never returns, a
far-call caller that invoked it would never regain control; treat it as a mode
entry, not a subroutine.

The mirroring is exact and worth stating: **every `FDFC` change in this entry and
its callees is followed by a write of the same value to `E000`** (`C953` sets
bit 3, `D1B6` bit 1, `DD14` bit 2, this entry writes `0xC4`). That is consistent
with `E000` being the DSP-side view of the `FDFC` latch.

---

## 4. `0xB0B2` — retire/stop the stream when the time budget expires

**Size** 318 bytes (`B0B2–B1EF`). **Callers in bank 15:** `6DB2`.
**Callees:** `14B8` ×3.

**Direct ports:**

| Address | Dir | Value / operation |
|---|---|---|
| `FE8F` | W | first/high byte of `*(ptr+0x53..0x54)` |
| `FE90` | W | second/low byte of `*(ptr+0x53..0x54)` |
| `FE90` | R/W | `+= 0x80` |
| `FE8F` | R/W | `+= 0x02 + carry` (i.e. `+= 0x0280` on the pair) |
| `FE90`, `FE8F` | R | 16-bit subtract of `*(ptr+0x4F..0x50)` |
| `FDFC` | R/W | `A = (A & 0xBF)` — clears bit 6 |
| `E000` | W | the same value (`FDFC & 0xBF`) |
| `F4D3` | W | `0` |

The `FDFC`/`E000`/`F4D3` update is wrapped in a serial-interrupt critical
section: `ES = 0 … ES = 1` (bit `0xAC` = `IE.4`; the decompiler prints `ES`).

**Indirect traffic through the `0x31:0x32` pointer** (offsets shown as they
appear in the code): `+0x00` (bit 1 test), `+0x05`, `+0x2A`, `+0x2F/+0x30`
(16-bit period), `+0x33` (flag, cleared), `+0x4D/+0x4E` (16-bit, `+=1`),
`+0x4F/+0x50` (16-bit timestamp), `+0x53/+0x54` (16-bit "now"), `+0x59` (byte,
incremented when the 16-bit at `+0x4D` is zero).

**Decompiled C (core):**

```c
if (*(char *)(ptr+0x33) == '\0') {
    bVar3 = 0;
} else {
    *(ptr+0x33) = 0;
    FUN_CODE_14b8(*(ptr+0x2f), ptr+0x4f, *(ptr+0x30));   /* timestamp += period */
    if (2U - ... <= *(byte *)(ptr+0x4f))
        FUN_CODE_14b8(0xfd, ptr+0x4f, 0x80);             /* timestamp -= 0x0280 */
    FUN_CODE_14b8(0, ptr+0x4d, 1);                       /* counter += 1 */
    if (*(ptr+0x4d) == 0 && *(ptr+0x4e) == 0)
        (*(ptr+0x59))++;
    ...
    if (ptr == 0xF4A9) {                                 /* magic descriptor test */
        if (*(ptr+0x2a) != 0 && *(ptr+0x05) == 0 &&
            ((*ptr >> 1) & 1) != 1) {
            DAT_EXTMEM_fe8f = *(ptr+0x53);
            DAT_EXTMEM_fe90 = *(ptr+0x54);
            ...                                    /* conditional += 0x0280 */
            ...                                    /* -= timestamp at +0x4f */
            if ((byte)(DAT_EXTMEM_fe8f - ...) < 3) {
                ES = 0;
                DAT_EXTMEM_e000 = DAT_EXTMEM_fdfc & 0xbf;
                DAT_EXTMEM_f4d3 = 0;
                ES = 1;
                DAT_EXTMEM_fdfc = DAT_EXTMEM_e000;
            }
        }
    }
}
return bVar3;
```

(`0xF4A9` is tested by comparing `0x32` with `0xA9` and `0x31` with `0xF4`, i.e.
the 16-bit pointer value itself. The decompiler renders the two `FDFC`/`E000`
stores in the opposite order; the assembly at `B1DD–B1E7` reads `FDFC`, ANDs
`0xBF`, writes `FDFC`, then writes `E000` with the same accumulator.)

**Interpretation (inferred).** A block-retire routine: if the record's flag is
set, clear it, advance its periodic timestamp and sequence counter, and—only for
the special descriptor `0xF4A9` and only when the elapsed-time difference is
within the window (constant `0x0230`; `0x0280` is the wrap/bias)—clear `FDFC`
bit 6, mirror it to `E000` and clear `F4D3` under `ES=0`. The thresholds
`0x0230`/`0x0280` are load-bearing constants but their unit (ticks, ms) is not
established here.

---

## 5. `0xB466` — advance a parameter cursor, publish to `F1A4`

**Size** 286 bytes (`B466–B583`). **Callers in bank 15:** `6DB2`, `853E`.
**Callees:** `14CE`, `14B8`.

**Direct ports:**

| Address | Dir | Value / operation |
|---|---|---|
| `F1A4` | W | table byte at `0xF1AC + cursor` |
| `F1A4` | R | returned in `R7` |
| `FE8F`, `FE90` | W | first(high)/second(low) byte of `*(ptr+0x53..0x54)` |
| `FE90` | R/W | `+= 0x80` |
| `FE8F` | R/W | `+= 0x02 + carry` |
| `FE90`, `FE8F` | R | 16-bit subtract of `*(ptr+0x4F..0x50)` |
| `FDFC` | R/W | clear bit 6 |
| `E000` | W | same value |
| `F4D3` | W | `0` |

**Computed traffic:** `R 0xF1AC + cursor`, with the cursor taken from the
big-endian 16-bit field at `ptr+0x31..0x32` *before* it is post-incremented. The
cursor wraps at `0x0280` (`14B8(0xFD,0x80)` = subtract `0x0280`), so the table is
`0xF1AC..0xF42B` (640 bytes).

**Decompiled C (core):**

```c
pcVar6 = ptr+0x31;
if (pcVar6[1] == BANK0_R7 && *pcVar6 == BANK0_R6)   /* cursor == R6:R7 */
    return *pcVar6;
cVar4 = FUN_CODE_14ce(0, ptr+0x31, *(ptr+0x2c), *(ptr+0x2d)); /* post-inc */
DAT_EXTMEM_f1a4 = *(char *)(0xF1AC + (cVar4 << 8 | B));       /* table byte */
if (2U - ... <= *(byte *)(ptr+0x31))
    FUN_CODE_14b8(0xfd, ptr+0x31, 0x80);                      /* -= 0x0280 */
if (ptr == 0xF4A9 && *(ptr+0x2a) != 0 && *(ptr+0x05) == 0 &&
    ((*ptr >> 1) & 1) != 1) {
    ...                                                       /* same FDFC tail */
}
return DAT_EXTMEM_f1a4;
```

**Interpretation (inferred).** The "next parameter" entry of the same family as
`B0B2`: it advances a 640-byte ring cursor at `ptr+0x31`, copies one byte from the
`0xF1AC` table into the DSP window byte `0xF1A4`, wraps the cursor at `0x0280`,
and shares `B0B2`'s conditional stream-stop tail. If the requested cursor equals
the current one it returns immediately without touching the bus.

**Correction to prior evidence.** The TSV rows `B4C0 F1A5`, `B4F6 F1A5`,
`B507 F1A5`, `B510 F1A5`, `B51F F1A5`, `B522 F1A6` are stale-constant
artifacts. At `B4B2`/`B4F2`/`B50A` the code rebuilds DPTR from the `0x31:0x32`
pointer; the only real `F1A4` accesses are the write at `B4B1` and the read at
`B581`.

---

## 6. `0xB6A9` — pack a 32-bit field and run a bit-7 mailbox handshake

**Size** 282 bytes. **Callers in bank 15:** none observed. **Callees:**
`1712` (load 4 bytes from `@R0` into `R4–R7`), `16B8` (shift `R4–R7` right by
`R0` bits).

**Direct ports:** the five-byte window `FE40–FE44`:

| Address | Use |
|---|---|
| `FE40`,`FE41` | 16-bit timeout counter (zeroed, incremented, compared with `0xC800`) |
| `FE42` | temporary, then the expected bit-7 state |
| `FE43`,`FE44` | 16-bit pointer loaded from the record table |
| `FE4D + 5*i` | record table read |

**Computed traffic:** the 16-bit pointer from `0xFE4D + 5*record_index` is used
with offsets `+0x4C`, `+0x4D`, `+0x4E`, `+0x4F`, `+0x50`, `+0x57`.

**Decompiled C (core):**

```c
DAT_EXTMEM_fe40 = 0;
DAT_EXTMEM_fe41 = 0;
pcVar4 = (char *)(0xFE4D + *frame * 5);
DAT_EXTMEM_fe43 = *pcVar4;
DAT_EXTMEM_fe44 = pcVar4[1];
FUN_CODE_1712(frame+1); FUN_CODE_16b8(0x18);  *(ptr+0x4c) = S>>24;
FUN_CODE_1712(frame+1); FUN_CODE_16b8(0x10);  *(ptr+0x4d) = S>>16;
FUN_CODE_1712(frame+1); FUN_CODE_16b8(0x08);  *(ptr+0x4e) = S>>8;
FUN_CODE_1712(frame+1);                       *(ptr+0x4f) = S;
if (ET0 == 0) {                                /* bit 0xA9 = IE.1 */
    DAT_EXTMEM_fe42 = *(ptr+0x50) ^ 0x80;
    *(ptr+0x50) = DAT_EXTMEM_fe42;
} else {
    ET0 = 0;
    DAT_EXTMEM_fe42 = *(ptr+0x50) ^ 0x80;
    *(ptr+0x50) = DAT_EXTMEM_fe42;
    ET0 = 1;
}
DAT_EXTMEM_fe42 &= 0x80;
do {
    if (DAT_EXTMEM_fe42 == (*(ptr+0x57) & 0x80)) break;
    DAT_EXTMEM_fe41++;
    if (DAT_EXTMEM_fe41 == 0) DAT_EXTMEM_fe40++;
} while (u16(FE40:FE41) < 0xC800);
```

**Interpretation (inferred).** A DSP parameter packer: it takes a 5-byte record
descriptor from `0xFE4D + 5*i`, extracts four bytes of a caller-supplied 32-bit
value by shifting `R4–R7` by 24/16/8/0 bits, stores them at `ptr+0x4C…+0x4F`,
then toggles bit 7 of `ptr+0x50` and waits for bit 7 of `ptr+0x57` to match. The
wait is bounded by a 16-bit `0xC800` count. The bit-7 toggle/echo is a standard
mailbox handshake; the `ET0` clear/restore is a critical-section guard.

---

## 7. `0xB8E8` — enqueue one byte into a 32-byte ring with XOR checksum

**Size** 202 bytes. **Callers in bank 15:** `A895`, `C8CD`, `B8C6`, plus
`thunk_FUN_CODE_b8e8`. **Callees:** none.

**Direct ports:** `R E800` at two sites. The read is used only as
`if (E800 bit 7 clear) TI = 1; else FIFLG1.0 = 1;` (`TI` = `SCON.1`, bit
`0x99`; `FIFLG1` = SFR `0xC1`, named by the 8051 pspec).

**Indirect traffic through `0x31:0x32`:** `+0x04` (non-zero gate), `+0x06…+0x25`
(32-byte ring), `+0x26` (fill count; the wait condition treats `0x1F` as full),
`+0x27` (head, masked `0x1F`), `+0x29` (XOR checksum).

**Decompiled C (core):**

```c
while (*(ptr+0x26) == '\x1f') {                  /* ring full: wait */
    if (*(ptr+4) != '\0') {
        if (ptr == 0xF4A9) {
            if (-1 < DAT_EXTMEM_e800) TI = 1;    /* bit 7 clear */
        } else {
            FIFLG_1 = 1;
        }
    }
}
EA = 0;
*(ptr+0x29) ^= byte;                             /* update XOR checksum */
bVar1 = *(ptr+0x27);
*(ptr+0x27) = bVar1 + 1;
*(ptr+0x06 + bVar1) = byte;                      /* store in ring */
*(ptr+0x27) &= 0x1f;
(*(ptr+0x26))++;                                 /* fill count */
if (*(ptr+4) != '\0') { ... same E800/TI/FIFLG1 kick ... }
EA = 1;
```

**Interpretation (inferred).** A producer-side ring enqueue: 32 slots at
`ptr+0x06`, head/checksum/count maintained, `EA` cleared around the update. When
the ring is full it forces an interrupt to drain it: for the `0xF4A9` stream
descriptor it samples `E800` bit 7 and sets `SCON.TI`, otherwise it sets
`FIFLG1.0`. Setting `TI` from software is the usual way to invoke the serial ISR
on demand; that is an inference from the bit identity, not from observed
runtime behaviour.

---

## 8. `0xB9B2` — parameter-selector dispatcher into the DSP mailbox

**Size** 227 bytes. **Callers in bank 15:** `C445`. **Callees:** `1783`,
`171E`, `176B`, `9F0B`, `9F0D`, `9D44`. **No fixed port of its own.**

**Selector logic.** The 16-bit argument `R6:R7` is tested against `0x20` and
`0x40`, and separately for bit 15 set:

- `>= 0x8000` (bit 15 set): push a zero dword.
- `< 0x20`: push the dword at `0x517F + 4*sel` (`LCALL 171E`), then `9F0B`.
- `0x20 … 0x3F`: push a zero dword, `9F0B`, then push the dword at
  `0x50FF + 4*sel` (`171E`). For `sel=0x20` that is `0x517F`; the two forms
  address the same contiguous 32-entry table, indexed by `sel & 0x1F`.
- `0x40 … 0x7FFF`: push a zero dword, `9F0B`, push a zero dword.

Then, for every path:

```asm
MOV R5,#0x21
LCALL 0x9F0D
MOV R7,#0x0
LCALL 0x9D44
```

`1783` is not an ordinary subroutine: it pops its own return address into DPTR,
copies four bytes from there to `@R0`, then `MOV A,#4; JMP @A+DPTR`. The four
`NOP` bytes after each `LCALL 1783` are inline data (here `00 00 00 00`), so
every `1783` call pushes a zero dword.

**Decompiled C (tail):**

```c
LAB_CODE_ba86:
  FUN_CODE_9f0d(0x21);
  FUN_CODE_9d44(0);
```

**Interpretation (inferred).** An API selector: the 16-bit argument chooses a
4-byte parameter record (or a zero record) from the code table at `0x517F`
(32 entries), which is pushed onto the firmware's software stack and then handed
to `9F0D` (the `0xFE4D`-record mailbox writer) and `9D44` (the `D05A`
handshake/state advance). `9F0B` and `9F0D` are two entry points into the same
body (`9F0B` just sets `R5=0x20` before falling through). All DSP-side port
traffic therefore happens in the callees; the exact stack slot used by each
pushed dword was not needed here and is not claimed.

---

## 9. `0xBA95` — command sweep through the `0xFDF5` function pointer

**Size** 218 bytes. **Callers:** none in bank 15. **Callees:** `188A` ×8.

**Direct ports:** `R FDF5`, `R FDF6` — the two bytes are always loaded as a
16-bit pointer immediately before each call. **INTMEM:** writes `0x1D`, `0x1E`.
**SFR `0x8E`:** read, `(x & 0xF8) | 0x02`, later `x & 0xF8` (unnamed in the pspec).

**Decompiled C (core; `CONCAT11(FDF5,FDF6)` written as `*(u16*)0xFDF5`):**

```c
char FUN_CODE_ba95(void)
{
  DAT_INTMEM_38 -= 1; *DAT_INTMEM_38 = BANK0_R7;
  BANK3_R5 = 0; BANK3_R6 = 0;
  bVar3 = *DAT_INTMEM_38 | 0xe0;
  cVar4 = bVar3 + 0x10;
  if (((bVar3 < 0xf0) << 7) < 0) {
    bVar1 = DAT_SFR_8e;
    DAT_SFR_8e = bVar1 & 0xf8 | 2;
    if ((bVar3 ^ 0xe0) == 0) {
      BANK3_R5 = 0x20; BANK3_R6 = 0;
      FUN_CODE_188a(*(u16*)0xFDF5, 0x20, 0, 0xe0);
      FUN_CODE_188a(*(u16*)0xFDF5, 0x40, 0, 0xe0);
      FUN_CODE_188a(*(u16*)0xFDF5, 0x60, 0, 0xe0);
      FUN_CODE_188a(*(u16*)0xFDF5, 0x80, 0, 0xe0);
      FUN_CODE_188a(*(u16*)0xFDF5, 0xa0, 0, 0xe0);
      FUN_CODE_188a(*(u16*)0xFDF5, 0xc0, 0, 0xe0);
      uVar5 = *(u16*)0xFDF5; uVar2 = 0xe0; bVar3 = 0xe0;
    } else {
      bVar3 = *DAT_INTMEM_38 | 0xe0;
      uVar5 = *(u16*)0xFDF5; uVar2 = 0;
    }
    cVar4 = FUN_CODE_188a(uVar5, uVar2, 0, bVar3);
    DAT_SFR_8e = DAT_SFR_8e & 0xf8;
  }
  DAT_INTMEM_38 += 1;
  return cVar4;
}
```

`188A` is `CLR A; JMP @A+DPTR`, i.e. "call the code at DPTR with A=0"; the
pointer is re-read from `FDF5` before each call, so the callee may change it.

**Interpretation (inferred).** A dispatcher that invokes a replaceable handler
through the 16-bit pointer stored at `0xFDF5`. It accepts only `R7 <= 0x0F`
(`R7|0xE0 < 0xF0`); a larger value returns `0x90`. `R7==0` produces a fixed
sweep of six sub-codes `0x20,0x40,…,0xC0` plus a final `0xE0`; any other value
produces one call with `sub = R7|0xE0`. The `0x8E` SFR low bits are set during
the sweep and cleared afterwards, consistent with some access/clock gate; no
name for it is asserted.

---

## 10. `0xBC52` — two parallel 4-deep command queues

**Size** 196 bytes. **Callers/callees:** none (leaf). **No fixed port.**

**Indirect traffic through `0x31:0x32`:** `+0x00` (bit 5 gate), `+0x05`,
`+0x3D…+0x40`, `+0x41…+0x44`, `+0x45` (head, masked `3`), `+0x46`.

**Decompiled C (core):**

```c
if ((*ptr >> 5 & 1) == 1) {                       /* bit 5 of the first byte */
    bVar1 = *(ptr+0x45);                          /* head */
    *(ptr + 0x3D + bVar1) = frame[1];             /* R7 */
    bVar1 = *(ptr+0x45);
    *(ptr + 0x41 + bVar1) = frame[0];             /* R5 */
    (*(ptr+0x45))++;
    *(ptr+0x45) &= 3;
    if (*(ptr+0x46) == BANK0_R7 && *(ptr+0x05) == 0)
        *(ptr+0x05) = 2;
}
```

**Interpretation (inferred).** A producer that appends a two-byte command at one
index into two 4-entry arrays (`R7` → `+0x3D`, `R5` → `+0x41`), with a shared
2-bit head. The write is gated on bit 5 of the descriptor's first byte.
The `+0x46 == R7 && +0x05 == 0 → +0x05 = 2` side effect looks like arming a
consumer when the queued byte matches a marker, but that is only the literal
comparison.

---

## 11. `0xBD16` — block move from the `FD7C` window through a generic pointer

**Size** 209 bytes. **Callers in bank 15:** `91E5`. **Callees:** `25DE`, `5508`,
`14CE`, `1409`.

**Direct ports:** `W FD7A`, `W FD7B` (16-bit cursor zeroed), `R 0xFD7C + cursor`
(computed). `0xFD8D` is loaded into DPTR only as a 16-bit *constant* for
comparison; it is never dereferenced, so it is not a port access.

**Decompiled C (core):**

```c
if (!(param_1 == 1 && frame[8] == 0x8D && frame[7] == 0xFD))
    FUN_CODE_25de(frame[9], frame[8], 0xFD, 0x8D);
FUN_CODE_5508(frame[2], frame[1], SP);
if (!(param_1 == 1 && frame[5] == 0x7C && frame[4] == 0xFD)) {
    DAT_EXTMEM_fd7a = 0;
    DAT_EXTMEM_fd7b = 0;
    do {
        bVar4 = 1;
        cVar5 = FUN_CODE_14ce(0, 0xFD7A);          /* post-increment cursor */
        ... frame[5]++; ...                        /* destination pointer++ */
        cVar6 = FUN_CODE_1409(*(0xFD7C + old_cursor), length-1);
    } while (cVar6 != 0);
}
```

`1409` is a generic-pointer store: `R3==1` → `MOVX @DPTR,A`; `R3==0xFE` →
`MOVX @R1,A`; otherwise `MOV @R1,A`. `14CE` post-increments the big-endian
16-bit counter at DPTR and returns the old value (`A`=high, `B`=low).

**Interpretation (inferred).** A byte-wise block move out of the XDATA window at
`0xFD7C`, with the read cursor at `0xFD7A/0xFD7B` and the destination carried as
a Keil generic pointer. The two address comparisons (`0x01FD8D` and `0x01FD7C`)
select a bulk path (`25DE`/`5508`) instead of the byte loop. Nothing in this
function addresses the DSP window directly; `FD7C` is a firmware staging area
whose purpose is not established here.

---

## 12. `0xBF75` — DSP parameter write through cross-bank callbacks

**Size** 190 bytes (`BF75–C032`; the older TSV says 139 — its boundary stopped at
`C000`, but `C000` is a second frame adjustment in the same routine, not a new
function). **Callers:** none in bank 15. **Callees:** `051B`, `0515`, `0B7B`,
`04D9`, `0B81`, `0B5D`, `0B57`, `6A43` ×2.

**Direct ports:** three 16-bit cells in the `FD` window:

| Cell | Direction | Sequence |
|---|---|---|
| `FD69/FD6A` | W then R | argument pair → stored → read back |
| `FD72/FD73` | W then R | result of `0B7B` → reused by `0B81`/`0B5D` |
| `FD6B/FD6C` | W then R | result of `0B81` → sign-extended for `6A43` |

**Decompiled C (core; argument shuffling simplified):**

```c
cVar2 = R6; cVar3 = R7;
FUN_CODE_051b();
DAT_EXTMEM_fd69 = cVar2; DAT_EXTMEM_fd6a = cVar3;
FUN_CODE_0515();
cVar2 = DAT_EXTMEM_fd69; cVar3 = DAT_EXTMEM_fd6a;
FUN_CODE_0b7b();
DAT_EXTMEM_fd72 = cVar2; DAT_EXTMEM_fd73 = cVar3;
FUN_CODE_04d9();
FUN_CODE_0b81(0,0, frame[3], frame[4]);
DAT_EXTMEM_fd6b = cVar2; DAT_EXTMEM_fd6c = cVar3;
FUN_CODE_0b5d(cVar2,cVar3, DAT_EXTMEM_fd72, DAT_EXTMEM_fd73);
FUN_CODE_0b57(frame[1], frame[2]);
FUN_CODE_6a43(0,0,0, frame[2]);
FUN_CODE_6a43(DAT_EXTMEM_fd6b >> 7, DAT_EXTMEM_fd6b >> 7, DAT_EXTMEM_fd6c);
```

**Callee identities.** The first seven callees are 6-byte thunks from the
replicated far-call table, and they do **not** all go to bank 15:

| Thunk | Loads DPTR | Ends with | Target page (see §13) |
|---|---|---|---|
| `04D9` | `0xE42F` | `LJMP 0x02DB` | P1=0xF5 → page 5 |
| `0515` | `0xE5EC` | `LJMP 0x02DB` | page 5 |
| `051B` | `0xE978` | `LJMP 0x0301` | P1=0xF7 → page 7 |
| `0B57` | `0xEA83` | `LJMP 0x0301` | page 7 |
| `0B5D` | `0xDB46` | `LJMP 0x02DB` | page 5 |
| `0B7B` | `0xE6D6` | `LJMP 0x02DB` | page 5 |
| `0B81` | `0xCAE5` | `LJMP 0x02DB` | page 5 |

`6A43` (879 B) is a direct bank-15 call; it uses `0xFCBF` and a large set of
15xx/16xx helpers. Its role is not characterized further here.

**Interpretation (inferred).** A parameter/service transaction that keeps its
working state in three `FD`-window 16-bit cells and drives seven cross-bank
services in a fixed order, then calls the bank-15 helper `6A43` twice (the second
time with the sign-extended `FD6B/FD6C` value). The exact meaning of each
callback is not derivable from this function alone; the sequence is stable and
reproducible, which is the defensible statement.

---

## 13. Cross-check: the thunk table is not all bank 15

The project note `06_deliverable/rp500_far_call_api.md` says every thunk is
`MOV DPTR,#target ; LJMP 0x0399` and every target therefore runs in bank 15.
The bank-15 slice shows that this does not hold as stated: the replicated
6-byte thunk block also contains `LJMP 0x02DB` and `LJMP 0x0301` forms.

- `0x0399` ends at `0x0278` (`MOV P1,#0xFF; RET`) → page 15.
- `0x02DB` ends at `0x0228` (`MOV P1,#0xF5; RET`) → page 5 by the same decode.
- `0x0301` ends at `0x0238` (`MOV P1,#0xF7; RET`) → page 7.

Byte-identical copies of the mixed thunks exist in banks 0–7:

```
offset 0x04D9: 90 E4 2F 02 02 DB   (all banks 0..7)
offset 0x0515: 90 E5 EC 02 02 DB
offset 0x051B: 90 E9 78 02 03 01
offset 0x0B4B: 90 D8 AD 02 03 99   (the example in the note)
offset 0x0B7B: 90 E6 D6 02 02 DB
offset 0x0F11: 90 EB D2 02 03 01
offset 0x0F17: 90 67 DE 02 02 DB
```

So the thunk block mixes calls into pages 5, 7 and 15; `far_call_targets.py`
(which scans only for `02 03 99`) enumerates only the `0x0399` subset, i.e. the
bank-15 targets. This does not change the per-entry facts above, but the "target
bank = 15" sentence should be scoped to the `0x0399` subset.
**Marked as derived**: the page number comes from the low nibble of P1, using the
decode established in the same note; the bytes themselves are verified.

---

## 14. Corrections / cautions for the parent

1. **Stale DPTR rows.** `2026-12-01_bank15_dsp_access.tsv` carries the last
   *constant* DPTR forward across code that rebuilds DPTR from `0x31:0x32` or
   from a table. Verified mis-attributions:
   - `9D44`: no `D05B` access at all (only `D05A`, four polls of bit 5).
   - `B0B2`: `FE91` is never accessed (the `B1AB`/`FE91` row is the pointer
     field `+0x50`).
   - `B466`: only `F1A4` is real; the `F1A5`/`F1A6` rows are pointer/table
     accesses.
   - `BF75`: `FD69/FD72/FD6B` are correct; the code does rebuild DPTR between
     them, so the TSV's order should not be read as a single linear stream.
2. **Boundary drift.** `BF75` is 190 bytes here vs 139 in the TSV; `C000` is a
   second frame adjustment (`DEC 0x38`), not a new function.
3. **Function count.** This run has 195 functions because only 12 seeds were
   used. The 95-target seeding reported in Phase 2 produces more; the per-entry
   facts here do not depend on the total.
4. **No names invented.** `D01F`, `D02A`, `D02C`, `D05A`, `E200`, `E400`,
   `EE00`, `E600`, `E800`, `F1A4`, `FDF0`, `FDF5`, `F4D3`, `FE40–FE44`,
   `FE8F/FE90` are reported by address only. The only named bits are the ones
   the 8051 pspec itself supplies: `TI` (`SCON.1`), `EA` (`IE.7`), `ES`
   (`IE.4`), `ET0` (`IE.1`), `FIFLG1` (`SFR 0xC1`).

---

## 15. What is proven / what is inferred

### Proven by this run (instruction level, re-readable from `..._dump.log`)

- All 12 addresses decompile; sizes and entry/exit addresses are as listed.
- The exact fixed-address `MOVX` sequence of every entry (tables in §1–§12).
- `9D44`'s only fixed DSP-window access is a read of `0xD05A`; bit 5 is polled
  four times in alternating directions. `0xD05B` is never accessed.
- `D4CD` can write `D02A`/`D02C` only for `R4=0, R5∈{0,1}`; every other input
  returns without a bus access.
- `D6B4` writes `D01F=0xA0`, `FDF0=1`, `E200=E400=EE00=E600=0`, `FDFC=0xC4`,
  `E000=0xC4`, `FDF0=0`, and ends in an unbounded loop of `LCALL 0F17`.
- `B0B2` clears `FDFC` bit 6 (`ANL 0xBF`), writes the same value to `E000`,
  writes `F4D3=0`, with `ES` cleared/restored. `B466` does the same tail and
  writes/reads `F1A4`.
- `B6A9` toggles bit 7 of `ptr+0x50` and polls bit 7 of `ptr+0x57` with a
  16-bit `0xC800` bound, saving/restoring `ET0`.
- `B8E8` maintains a 32-slot ring (`+0x06…+0x25`), head `+0x27` masked `0x1F`,
  count `+0x26`, XOR checksum `+0x29`, with `EA` cleared around the update; it
  reads `E800` and sets `SCON.TI` or `FIFLG1.0`.
- `B9B2` has no `MOVX` of its own; it calls `1783/171E/176B/9F0B/9F0D/9D44`.
  The four `NOP` bytes after each `LCALL 1783` are inline data.
- `BA95` reads the 16-bit pointer at `FDF5/FDF6` before each of its eight calls,
  writes INTMEM `0x1D/0x1E`, and read-modify-writes SFR `0x8E`.
- `BC52` writes two separate bytes (`R5`, `R7`) into two 4-entry arrays at
  `+0x3D` and `+0x41`, sharing a 2-bit head at `+0x45`.
- `BD16` zeroes `FD7A/FD7B`, reads `0xFD7C+cursor`, and moves bytes through the
  generic-pointer store `1409`; `0xFD8D` is only a comparison constant.
- `BF75`'s seven small callees are 6-byte thunks with the targets and
  trampolines listed in §12; the thunk bytes are byte-identical across banks 0–7.
- Ghidra's 195-function program was built from the 12 seeds plus propagation;
  the analysis log reports `SEEDED 11 skipped 1 failed 0`.

### Inferred (plausible mechanism, explicitly not proven)

- `0x31:0x32` is a 16-bit XDATA pointer passed between banks in INTMEM, and the
  offsets `+0x00…+0x59` refer to one descriptor/record family. The pointer
  arithmetic is proven; the "descriptor" naming is not.
- `0xFE4D + 5*i` is a table of 5-byte records `{ptr16, state, armed, trigger}`.
  Field *uses* are proven; field *names* are descriptive only.
- `9D44`'s four `D05A.5` polls are a clock/handshake, not a status test.
- `B8E8`'s `TI`/`FIFLG1` kicks are intended to force an interrupt that drains
  the ring; the ring mechanics are proven, the ISR coupling is not.
- `D4CD`'s `0x18` is an "enable/select" value for one of two channels. The
  write pattern is proven; the meaning of `0x18` is not.
- `D6B4` is an initialise-and-hand-off entry (never returns). The never-returns
  property is proven; "initialise the DSP" is interpretation.
- `B0B2`'s `0x0230`/`0x0280` constants implement a time-budget/wrap check. The
  arithmetic is proven; tick units and scheduling semantics are not.
- `14B8`/`14CE` implement big-endian 16-bit add / post-increment on the pair at
  DPTR. The byte order follows from the carry order in the listing.
- `E000` mirrors the `FDFC` latch. The mirroring is proven for every site listed;
  the direction of the mirror (which one the DSP samples) is not.
- The page number of each far-call thunk (5, 7, 15) follows from the P1 low
  nibble as decoded in the prior deliverable; the thunk bytes are proven.

### Explicitly not claimed

- No function names beyond `FUN_CODE_xxxx` and no register names beyond the
  pspec-supplied bits.
- No claim that `D02A/D02C/D05A/D01F/E200/E400/EE00/E600` are volume, mute,
  clock, reset, chip-select or anything else.
- No claim about runtime behaviour, timing, or that any path was executed; this
  is static analysis of the shipped bank slice.
- No claim that the 12 entries are all "DSP-facing" in the same sense: only
  `9D44`, `D4CD`, `D6B4` touch the DSP window; `B0B2`, `B466`, `D6B4` write
  `0xE000` (and `D6B4` the `E2xx/E4xx/EExx/E6xx` cells), and `B8E8` reads
  `0xE800`. `B9B2`, `BA95`, `BC52`, `BD16`, `BF75` are buffer/queue/copy
  services that reach the DSP only through callees or pointer fields.
