# GSP1101 cabinet tables — extracted

**Status:** Phase 4/5 extraction. Static; nothing flashed.
**Image:** C63, corrected flat extraction. **Tool:** `gsp_cab_tables.py`.
**Data:** `05_evidence/2026-12-01_gsp_cab_tables.tsv` (98 rows).

---

## 1. Method

The cab menus are **pointer tables into string blocks**: each entry is a 16-bit
big-endian pointer to a NUL-terminated ASCII label. Three tables were found and
resolved:

| Table | Location | Entries | Content |
|---|---|---:|---|
| internal | bank 11 `0xEC25` | **44** | full internal name list, ending in `USER 1..10` |
| display subset | bank 5 `0x6FED` | 22 | factory display names only |
| display | bank 5 `0x7021` | **32** | `USER 1..10` + 22 factory display names |

## 2. The internal list (44 entries)

```
DIGI STONER, DIGI DARKMETAL, DIGI TRANSISTR, DIGI BROWN, DIGI MOSH,
DREAD ACOUSTIC, JMBO ACOUSTIC, DIRECT,
CHAMP1X8, DLUX1X12, DXRV1X12, BRIT1X12, GBSN1X12, BMAN2X12, TWIN2X12,
BRIT2X12, JAZZ2X12, BMAN4X10, CLAS4X12, GREN4X12, FANE4X12, BOTQ4X12,
VNTG4X12, RECT4X12, SOLO4X12, BRGT2X12, METL4X12, ROCK4X12, ALTR4X12,
DVTG4X12, CHNK4X12, SPNK4X12, DIGISPKR,
DIRECT, USER 1 … USER 10
```

Notes:

- The list is the **master name table**: it includes the acoustic models
  (`DREAD ACOUSTIC`, `JMBO ACOUSTIC`), the DigiTech-voiced models, `DIRECT`, the
  classic cab short names, `DIGISPKR` (the entry the earlier project renamed to
  `CAIO4X12`), a second `DIRECT`, and the ten user slots.
- This is why the earlier archive found `DIRECT`, `DREAD AC`, `JUMBO AC` in the
  RP500 manual list: the family shares the acoustic entries, not the whole list.

## 3. The display lists

`display_subset` (22) is the factory display names, in menu order:

```
CHAMP 1X8, DELUXE 1X12, DLXE RVB 1X12, BRITISH 1X12, GIBSON 1X12,
BLONDE 2X12, TWIN 2X12, BRITISH 2X12, JAZZ 2X12, BASSMAN 4X10,
BRITISH 4X12, GREENBACK 4X12, FANE 4X12, BOUTIQUE 4X12, VINTAGE 4X12,
RECTIFIED 4X12, DIGI SOLO 4X12, DIGI BRT 2X12, DIGI METAL 4X12,
DIGI ROCK 4X12, DIGI ALT 4X12, DIGI VNTG 4X12
```

`display` (32) = the ten `USER n` labels **prepended** to that same 22-entry
factory display list. That ordering — user slots first — matches the
`GLOBAL CABINET` menu strings found alongside it.

## 4. What it tells us about the feature

- The user-cab feature added **ten labelled slots** to the menu tables; it did not
  replace factory entries.
- The internal table carries the **same ten slots**, so storage, UI and DSP
  selection share one index space.
- Two `DIRECT` entries exist in the internal list (one before the cabs, one
  before the user slots), which is worth remembering when mapping indices to
  DSP selections — the display list has no `DIRECT` at all.

## 5. Why this matters for the RP500 port

The RP500 will need exactly these three table shapes:

1. an internal name table extended with `USER 1..10`,
2. a display table with user slots (likely first, as on the GSP),
3. the same 10-slot index space shared by storage, UI and the DSP selector.

That is a table edit plus the stream/storage work — not a new concept. It also
confirms the wire protocol's ten slots from the code side.

## 6. Open

- Exact index mapping between the three tables (the duplicate `DIRECT` entries
  make the internal order ambiguous at that point).
- Which table the preset cab field and the global-cab variable index into.
- Where the user-slot *storage* index is applied (the `0x50000` layout is the
  wire/protocol side; the firmware offset still needs mapping).

## 7. Reproduce

```powershell
python 04_analysis_scripts\gsp_cab_tables.py --image "$env:TEMP\opencode\c63_flat.bin"
```
