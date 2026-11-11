# CHECKPOINT — 2026-11-11 — S3b host logic PASS, paused before hardware

**Status:** the host half of the cabinet-conditional user-IR experiment is
built and proved in uCsim. No hardware was touched for this build. Tests are
held on request; this file records the exact stopping point.

---

## 1. What is proved

| Item | Result |
|---|---|
| The RP500 always writes the paired cab when the amp changes | user-confirmed; the cab can only be changed after the amp |
| `GSP2101 Clean Tube` (amp 328) and `GSP2101 Sat Tube` (329) force **CAIO4X12** | cab index 24, cab ID **585** |
| The gate's stock path | sends the exact **24-byte descriptor**, no terminator, counter `0x0018`, 2 passes |
| The gate's IR path (test gate) | sends **512 bytes of the IR table in order, then `0xF5`**, counter `0x0200`, 2 passes |
| Boot cannot fire | the edit buffer at `0xF6AA` is zero at the boot stream |
| The DSP block | **still unmeasured** — uCsim's model always acknowledges |

Last full run: **`S3b host-logic: PASS`**. Before the final documentation edit,
the gates were `verify_all.py` 253/253, `audit_claims.py` 115/115,
`audit_software_probe.py` 31/31.

---

## 2. The build (candidate image layout)

Bank 15 hooks:

| Address | Stock | Patch |
|---|---|---|
| `0xBE97` byte-send entry | `MOV DPTR,#FF24` | `LJMP 0xE095` |
| `0xBE9E` source-base computation | `ADD A,#3B; MOV 82h,A; MOV A,#2E; ADDC A,R6; MOV 83h,A` | `LJMP 0xE800` + 6×`FF` |

Bank 15 free run:

| Address | Size | What |
|---|---|---|
| `0xE095` | 140 B | **production gate** — scans `0xF6AA`, chooses stock vs IR, terminates |
| `0xE800` | 26 B | source-base block — reads the RAM source cell |
| `0xE200` | 512 B | IR table (test pattern in this build) |

Free XRAM state cells:

| Cell | Meaning |
|---|---|
| `0xF8E0/1` | source base (lo/hi) |
| `0xF8E2/3` | length (lo/hi) |
| `0xF8E4` | terminator flag |

The production gate (`s3b_gate.asm`) contains the **real scan** for
`00 02 49` (585) in the 100 3-byte cells at `0xF6AA`. The test gate
(`s3b_gate_test.asm`, 71 B) hard-codes the IR cells and is **simulator-only**.

---

## 3. Files

| File | Role |
|---|---|
| `04_analysis_scripts/s3b_gate.asm` | production gate (140 B) |
| `04_analysis_scripts/s3b_gate_test.asm` | simulator-only test gate (71 B) |
| `04_analysis_scripts/s3b_source.asm` | source block (26 B) |
| `04_analysis_scripts/s3b_cab_trigger.py` | assembles, patches, runs both uCsim cases |
| `05_evidence/2026-11-11_s3b_cab_trigger.md` | design + measured results |
| `05_evidence/2026-11-11_amp_cab_pairs.md` | full amp/cab lists, behaviour, locked acoustic pair |
| `04_analysis_scripts/editbuf_probe.py` | uCsim edit-buffer dump (boot = zero) |
| `04_analysis_scripts/audit_software_probe.py` | 31 independent software checks |
| `06_deliverable/FINDINGS.md` | §9–§11 |
| `06_deliverable/rp500_preset_protocol.md` | `0xF912` correction |

---

## 4. Exact stopping point

**Stopped after:** the uCsim PASS for both cases.
**Not started:** the hardware candidate image, the IR encoding for the first
hardware run, and the flash/restore cycle.

### Test results (last run)

| Case | At `0xD070` | First payload | Terminator | Counter | Passes |
|---|---|---|---|---|---|
| production gate, no cab value | 48 B | exact 24-byte descriptor | absent | `0x0018` | 2 |
| test gate, IR source | 1026 B | 512-byte table, in order | `0xF5` at 513 | `0x0200` | 2 |

Reproduce later with:

```
python 04_analysis_scripts/s3b_cab_trigger.py --runs 16000
```

---

## 5. What is *not* tested (the honest limits)

1. **The real scan.** The uCsim boot stream runs before any cab write, so the
   edit buffer is zero. The test gate proves the IR path; only the hardware can
   prove that the amp change leaves `585` at `0xF6AA`.
2. **The DSP.** uCsim's DSP model always acknowledges. Whether the AudioDNA2
   **renders** the 512-byte block is the actual S3b gate.
3. **The real IR.** The current table is a test pattern. A hardware candidate
   needs zeros, a unit impulse, or a real 128/208-tap IR.
4. **The cab value format.** The scan looks for the 3-byte value `00 02 49`
   (585). If the device stores the cab **index 24** instead, the scan will not
   match; the hardware test will show a silent no-fire, not a failure.

---

## 6. Exact next step (when we resume)

1. **Choose the first IR:** zeros (dry/silent), a unit impulse (flat), or a
   real WAV. 128 taps = 512 bytes (the S3a-proven length); 208 taps = 832
   bytes (the loader's **mono** path). The loader has a **`mono/left toggle`**:
   mono → 208, otherwise 128 with the mono/left signal duplicated. The archive
   encoder currently hard-codes 128 and reads the left channel only.
2. **Build the hardware candidate** with the production gate and the chosen
   IR. Keep the stock image; validate the stock path in uCsim first.
3. **Flash** via the same updater, select `GSP2101 Clean Tube`, listen.
4. **Interpret:**
   * no fire → the cab value is not at `0xF6AA` as 585; next trace the
     `0x2D`/DSP cab path. No risk.
   * fires, cab sounds dry/changes → the DSP accepted and rendered the block.
   * fires, no change → the DSP received it but did not render it (the gate).
5. **Restore** the stock image through the same updater.

---

## 7. Safety rules still in force

- No flash write in the experiment: the IR table is in **code space**; the
  only persistent change is the firmware image, restored by the same updater.
- Boot cannot fire: the edit buffer is zero at boot.
- The failure mode is contained to the **amp change** (not boot).
- Do not flash without the user's explicit go-ahead.
- Never test bootloader recovery destructively.

---

## 8. Git

This checkpoint and the S3b build are committed together. The previous commit
is `194aa92` (full amp/cab lists and the locked acoustic pair). The S3b run
result is in `05_evidence/2026-11-11_s3b_cab_trigger.md`.
