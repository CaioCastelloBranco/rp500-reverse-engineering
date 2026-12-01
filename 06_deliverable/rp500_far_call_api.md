# RP500 far-call API and the service bank

**Status:** Phase 2/3 finding. Static analysis; nothing flashed.
**Image:** `rp500_v20.bin`. **Tool:** `04_analysis_scripts/far_call_targets.py`.

---

## 1. The thunk table

Every bank contains the **same 95 thunks**, at the same offsets
(`0x03B9`–`0x0F95`), each of the form:

```
MOV DPTR,#target
LJMP 0x0399
```

Example, bank 7:

```
0x0B4B: 90 D8 AD   MOV DPTR,#D8ADh
0x0B4E: 02 03 99   LJMP 0399h
```

## 2. The trampoline at `0x0399`

```
0x0399: E5 90      MOV A,P1          ; caller's bank
0x039B: 54 0F      ANL A,#0Fh
0x039D: C4         SWAP A
0x039E: 03         RR A              ; A = bank * 8
0x039F: C0 E0      PUSH ACC
0x03A1: 74 02      MOV A,#02h
0x03A3: C0 E0      PUSH ACC          ; return address = 0x0200 + bank*8
0x03A5: C0 82      PUSH DPL
0x03A7: C0 83      PUSH DPH
0x03A9: 02 02 78   LJMP 0278h        ; bank-select entry 15 (MOV P1,#FFh ; RET)
```

`0x0278` is the P1 select stub for **bank 15**, followed by `RET`. That `RET`
pops `DPH/DPL` and jumps to the target — so **every thunk target executes in
bank 15**. The target's own `RET` pops the pushed `0x0200 + caller_bank*8`,
which selects the caller's bank and returns to the caller.

So `0x0399` is a cross-bank call, with bank 15 as the fixed service bank:

```
caller (bank N)
  -> thunk (MOV DPTR,#target ; LJMP 0399)
  -> 0399: push 0x0200+N*8 as return, select bank 15, RET to target
  -> target runs in bank 15
  -> target RET -> bank-N select stub -> RET -> caller
```

## 3. The API surface

| Metric | Value |
|---|---:|
| Thunks per bank | **95** |
| Distinct targets | **95** |
| Banks carrying the table | all 16 |
| Target bank | **15** |

The 95 targets are the platform's far-call API. They are reached only from
*other* banks, which is why a per-bank sweep of bank 15 never sees them as call
targets: **52 of the 95 were missing from the bank-15 inventory** (only 43 were
present as functions).

**Measured fix:** seeding bank 15 with the 95 targets takes it from **444 to 496
functions** at the seed stage (+52). After the Keil symbols are applied the net
inventory gain is **+31** (465 → 496), because 21 of the targets coincide with
library offsets already created by symbol application. Both numbers measure the
same recovery; the seed-stage figure is the API's true size.

Missing targets (first 24):

```
5D42 781A 7DC4 8056 93E0 99A1 AB6C AF70 B6A9 BA95 BF75 C033
C3A1 C4E3 C58F CA56 CB4E CD20 CEBF CF22 D043 D25D D2AF D300 ...
```

This is a genuine, enumerable reachability gap — unlike `?C?ICALL2`, these
targets are constants.

## 4. Consequence for the preset chain

The earlier protocol note wrote the `MOVE_PRESET` path as
`0xABD2 → 0x0B4B → 0xD8AD` without a bank. With the trampoline decoded:

```
bank 7  0xABD2  MOVE_PRESET handler
bank 7  0x0B4B  thunk: MOV DPTR,#D8AD ; LJMP 0399
bank 15 0xD8AD  storage entry point
```

`0xD8AD` in **bank 7** is unrelated code; the driver is the bank-15 copy. Bank 15
also holds `BUSY ` (`0x520B`) and `FLERR ` (`0x524C`), consistent with a
storage/serial driver living in the service bank.

## 5. Why this matters

- Bank 15 is the **service bank**: the DSP driver (`0xB8xx`–`0xBExx`), the storage
  driver (`0xD8xx`) and 95 exported entry points.
- The API is a clean, 95-entry surface: name it once and every cross-bank call in
  every product becomes readable.
- It gives a principled seeding list for bank 15 (and for the RP1000 equivalent).

### 5.1 It is a platform API, not an RP500 one

RP1000 v1.2 has the identical structure:

| | RP500 | RP1000 |
|---|---|---|
| thunks per bank | 95 | 95 |
| thunk offsets | `0x03B9`–`0x0F95` | `0x03B9`–`0x0F77` |
| distinct targets | 95 | 95 |
| targets missing from bank-15 inventory | 52 | **52** |
| bank 15 at seed stage | 444 → 496 | 445 → **498** |

So the far-call surface is shared platform code — consistent with the Phase 3
finding that RP500/RP1000 are one codebase. The targets differ in address
because the link layout differs, but the shape and count are the same.

### 5.2 What the 95 entry points touch

With the API seeded, all 95 are present in bank 15 and can be classified from
the inventory's port data (`2026-12-01_far_call_api_targets.tsv`):

| Group | Count |
|---|---:|
| Touch the DSP window (`0xD000–0xDFFF`) | **3** |
| Write the command ports (`0xE000–0xE8FF`) | **8** |
| Carry a Keil name | 0 |
| Still missing from the map | 0 |

The DSP-facing ones:

| Target | Size | Access |
|---|---:|---|
| `0x9D44` | 455 | reads `D05A/D05B`, writes `D05B` (status/handshake) |
| `0xD4CD` | 72 | writes `D02A/D02C` |
| `0xD6B4` | 66 | writes `D01F`; command ports `E000 E200 E400 E600` |

`0xD6B4` is the DSP command/select entry: it is the function that writes
`D01F = 0xA0`, then drives `0xE200`, `0xE400` and `0xE600` — the only API entry
that touches the chip-select/control ports. That makes it the natural starting
point for naming the DSP control path from the service-bank side.

The remaining 84 entries do not touch the DSP at all: preset/UI/data services.

## 6. Reproduce

```powershell
python 04_analysis_scripts\far_call_targets.py --inventory 05_evidence\2026-12-01_rp500_inventory_122.tsv --emit-seeds seeds.txt
# or, integrated into the sweep (recommended):
python 04_analysis_scripts\bank_sweep.py --image rp500_v20.bin --banks 15 --far-call-service-bank 15
```

## 7. Next

1. ~~Seed bank 15 with the 95 targets and re-inventory~~ — done: **+52
   functions** (444 → 496).
2. Decompile the 95 entry points and name the API (the storage and DSP ones
   first).
3. Apply the same procedure to RP1000, whose thunk table should map to its own
   service bank.
4. Integrate the target list into the per-image sweep, so the service bank is
   seeded automatically.
