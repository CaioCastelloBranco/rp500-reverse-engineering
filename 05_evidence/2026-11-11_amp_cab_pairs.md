# RP500 amp → cab pairing (user-observed, 2026-11-11)

The RP500 **always** assigns a cabinet when an amp is selected. The user can
change the cab **after** the amp, but the next amp change overwrites it. It is
not possible to choose a cab before an amp. This is a **MetaParam**
relationship in the model: the amp is `AmpType_1 = 2496` (position 8), the cab
is `CabType_1 = 2560` (position 9), and the cab is one of the amp's
**controlled parameters** (`RP500Preset.cs`, the `MetaParam` at line 195 and
`controlledParams3`).

The pairing is **RP500-specific** (each unit has its own amp/effect list), so
it must be taken from the RP500 device/manual, not from the GSP or RP1000.

## Observed pairs

Cab indices/IDs below are from the RP500 cab table (X-Edit / firmware agree on
the first 26; the firmware adds `DREAD AC` 607 and `JUMBO AC` 606).

| Amp (0-based index) | Amp ID | Cab | Cab index | Cab ID |
|---:|---:|---|---:|---:|
| 0 `'57 Tweed Champ` | 307 | Champ 1x8 | 0 | 571 |
| 1 `'57 Tweed Deluxe` | 308 | Deluxe 1x12 | 1 | 572 |
| 2 `'59 Tweed Bassman` | 309 | Bassman 4x10 | 9 | 579 |
| 3 `'62 Brown Bassman` | 310 | Blonde 2x12 | 5 | 577 |
| 4 `'65 Blackface Twin` | 311 | Twin 2x12 | 6 | 576 |
| 5 `'65 Blackface Deluxe` | 312 | Deluxe Reverb 1x12 | 2 | 573 |
| 6 `'65 Plexi JTM-45` (firmware `45 JTM`) | 313 | Greenback 4x12 | 11 | 616 |
| 7 `'68 Plexi Lead` | 314 | Vintage 4x12 | 14 | 622 |
| 8 `'68 Plexi Jump Panel` | 315 | Greenback 4x12 | 11 | 616 |
| 18 `'01 Dual Rectifier` | 321 | Vintage 4x12 | 14 | 622 |
| 24 `'60 GA-40` | 380 | GA 1x12 | 4 | 624 |
| 27 `'89 RG100` | 374 | Vintage 4x12 | 14 | 622 |
| 38 `DigiTech Spank` | 330 | DigiTech Spank 2x12 | 23 | 608 |
| **39 `GSP2101 Clean Tube`** | **328** | **CAIO4X12** | **24** | **585** |
| **40 `GSP2101 Sat Tube`** | **329** | **CAIO4X12** | **24** | **585** |
| 46 `DigiTech Dark Metal` | 369 | Recto 4x12 | 15 | 625 |

The user notes the order is the same as the manual/device/code; the pairs
above are the ones observed directly on the patched unit. The full table is
**many-to-one** (53 amps, 28 cabs).

## Why this matters for the experiment

- The pairing is not a contiguous byte/word/pointer table in the RP500 or C63
  image: the exact first-nine sequence was searched as 8-bit indices, 16-bit
  IDs (BE/LE), cab-name pointers and 3-byte `ampID+cabIdx` records - no match.
  It is therefore code or an encoded table (or lives in the amp-model data).
- **We do not need the full table.** **GSP2101 Clean Tube** and **GSP2101 Sat
  Tube** both select **CAIO4X12 (cab 24, ID 585)**. Selecting one of those amps
  is a deliberate, repeatable, non-boot event that **guarantees** the cab
  write - exactly the trigger option B needs.
- Because the cab can be changed after the amp, the gate should key on the
  **cab value** (`585`), not the amp value. Then:
  - amp change to GSP2101 Clean/Sat -> cab 585 -> fire;
  - manual cab selection to CAIO4X12 -> cab 585 -> fire;
  - any other cab -> no fire.
- At boot the edit-buffer table at `0xF6AA` is **zero** (measured in uCsim),
  so a gate that reads it cannot fire at boot.

## The remaining unknown

The **edit-buffer index** for the cab is not yet pinned. The name table puts
`CAB_TYPE` at index 26, but the preset descriptor order may be different: the
descriptor walker at bank 7 `0xD8B9` reads a 45-entry pointer table at
**XRAM `0xF912 + 2*i`** (corrected from the earlier `0xF9F2`; the walker
doubles the index with `ADD A,ACC`). The first hardware-safe build can scan
the 100 3-byte cells at `0xF6AA` for the 3-byte value `00 02 49` (585),
instead of assuming index 26. A false positive is unlikely (585 is large);
the gate can be narrowed once the unit confirms.

## 208 vs 128 taps (loader)

The C59 loader has a **`mono/left toggle`**; its code clamps to `0x80` (128)
or `0xD0` (208). This is consistent with the user's note: mono -> 208 taps;
otherwise 128, with the mono/left signal duplicated. The archive's
`usercab_encode.py` currently **hard-codes 128** and reads the **left channel
only**, so it does not yet implement the stereo path. A mono WAV and a stereo
WAV should be run through the converter before the encoder is changed.
