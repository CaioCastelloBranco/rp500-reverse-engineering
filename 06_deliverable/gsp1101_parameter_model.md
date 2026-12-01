# GSP1101 parameter model — extracted

**Status:** Phase 4 extraction. Static; nothing flashed.
**Image:** C63, corrected extraction. **Tools:** `gsp_params.py`.
**Data:** `05_evidence/2026-12-01_gsp_params.tsv` (158 names).

---

## 1. The table

A contiguous block of uppercase, underscore-separated names in **bank 8,
`0xD800`–`0xEA00`**, in parameter order:

```
WAH_ONBY  WAH_TYPE  WAH_VOLUME  WAH_PEDAL
COMP_ONBY COMP_TYPE COMP_ATTACK COMP_TONE COMP_SUSTAIN COMP_LEVEL
STOMP_ONBY STOMP_TYPE STOMP_GAIN STOMP_LEVEL STOMP_PARAM1..4
AMP_ONBY AMP_TYPE AMP_GAIN AMP_LEVEL
CAB_TYPE
EQ_ONBY EQ_BASS EQ_MID EQ_HIGH EQ_BASS_FREQ EQ_MID_FREQ EQ_HIGH_FREQ
GATE_*  EFF_*  DEL_*  REV_*  VOLUME_*  ...
```

## 2. Categories (158 total)

| Group | Count | Notes |
|---|---:|---|
| `ASSIGNLINK` | 48 | controller assignment links (the modulation matrix) |
| `DEL` | 15 | delay |
| `EFF` | 13 | the assignable effect block |
| `STOMP` | 12 | stompbox slot |
| `EQ` | 10 | **global EQ block** |
| `REV` | 10 | reverb |
| `WAH`, `COMP`, `GATE` | 8, 7, 7 | front-end blocks |
| `AMP` | 4 | on/type/gain/level |
| `AMPEQ` | 3 | amp tone stack |
| `CAB` | **2** | **`CAB_TYPE`, `CAB_EN_XLR_LPF`** |
| LFO, links, preset, volume, misc | rest | |

## 3. The cab-EQ question, answered

The evidence is unambiguous: **the parameter model has no per-cab EQ.**

- The only cab parameters are **`CAB_TYPE`** (which model) and
  **`CAB_EN_XLR_LPF`** (a routing/LPF switch for the XLR outputs).
- Tone shaping lives in **two separate blocks**: `EQ_*` (10 parameters, with
  bass/mid/high and their frequencies) and `AMPEQ_*` (3). Both are
  chain-level, not cab-level.

So "change the EQ of a cab" means one of:

| Route | Possible? |
|---|---|
| Turn the EQ block / amp tone controls | yes — but it colours the whole chain, not the cab model |
| Patch the cab model's voicing | only if the DSP exposes it — **it is not in the host parameter model** |
| Replace the cab with a user cab | yes, if the variable-length stream works (the port) |

This matches the RP500 side, whose own eq block is likewise separate from the
fixed cab models. And it explains why the factory cabs are "parametric models
with no IRs": their voicing is inside the DSP, selected by an index, not
described by host-side parameters.

## 4. Why this matters for the port

- The user-cab feature needs a `CAB_TYPE`-style selector extended with the ten
  user slots — which is exactly the table work found in `gsp1101_cab_tables.md`.
- It tells us there are **no hidden cab-EQ parameters to replicate**; the port
  only needs to add a selectable model (the user IR) to the existing chain.
- The parameter order is the natural key for mapping OpenGSP's
  `Hmg.Device.Params` IDs onto firmware offsets — the next Phase 4 step.

## 5. Open

- The record stride around the bank-8 block (names only here; the neighbouring
  bytes likely hold type/range/default).
- Whether the RP500 shares this parameter vocabulary (the earlier project found
  partial overlaps; a table diff would settle it).

## 6. Reproduce

```powershell
python 04_analysis_scripts\gsp_params.py --image "$env:TEMP\opencode\c63_flat.bin"
```
