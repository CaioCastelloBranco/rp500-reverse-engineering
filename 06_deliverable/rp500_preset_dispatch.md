# RP500 preset / MIDI message dispatch

**Status:** Phase 2 subsystem page. Static analysis; nothing flashed.
**Image:** `rp500_v20.bin`, bank 7. **Tools:** `d51` (byte-level; no Ghidra needed).
**Behavioural detail:** `rp500_preset_protocol.md` (gdigi cross-check, payloads).

---

## 1. The dispatch table

Located at **bank 7 `0x699E`**, 3-byte entries of `(message_id, 0x6A, handler_lo)`,
ending with `7F 00 00`:

```
0x699E: 11 6A 7B   -> id 0x11, handler 0x6A7B
0x69A1: 18 6A 80
...
```

There are **25 entries** (the earlier protocol note listed 21; the full table
also carries `0x73`, `0x74`, `0x7A`, `0x7E`).

| Message | Thunk | First action |
|---:|---|---|
| `0x11` | `0x6A7B` | `LCALL 0xE284` |
| `0x18` | `0x6A80` | `LCALL 0xB4BB` |
| `0x19` | `0x6A85` | `LCALL 0xE243` |
| `0x1B` | `0x6A76` | `LCALL 0xACF9` |
| `0x20` | `0x6A16` | `LCALL 0xCA93` |
| `0x21` | `0x6A93` | inline (`MOV @R0,#0FFh` — "unsupported") |
| `0x22` | `0x6A1B` | `LCALL 0xC2BB` |
| `0x28` | `0x6A20` | `LCALL 0x9F00` |
| `0x29` | `0x6A4E` | `LCALL 0xE3BA` |
| `0x2A` | `0x6A53` | `LCALL 0xC9FF` |
| `0x2B` | `0x6A58` | `LCALL 0xBCA7` |
| `0x2C` | `0x6A5D` | `LCALL 0xB80C` |
| `0x2D` | `0x6A62` | `LCALL 0x8BCD` |
| **`0x39`** | **`0x6A67`** | **`LCALL 0xABD2` — `MOVE_PRESET`** |
| `0x3A` | `0x6A0C` | `LCALL 0xDDAD` |
| `0x40` | `0x6A11` | `LCALL 0x0D79` |
| `0x41` | `0x6A93` | inline (unsupported) |
| `0x51` | `0x6A8A` | `LCALL 0xEBB8` |
| `0x55` | `0x6A2A` | inline (`MOV A,32h ; ADD A,#…`) |
| `0x71` | `0x6A49` | `LCALL 0xE69E` |
| `0x72` | `0x6A3A` | `LCALL 0xA328` |
| `0x73` | `0x6A3F` | `LCALL 0xEA25` |
| `0x74` | `0x6A44` | `ACALL …` (inline) |
| `0x7A` | `0x6A93` | inline (unsupported) |
| `0x7E` | `0x6A93` | inline (unsupported) |

The common exit is `0x6A8D` (`MOV R0,38h ; MOV @R0,R7 ; SJMP 0x6A9D`), and the
"unsupported" handler stores `0xFF` at the same scratch cell
(`0x6A93: A8 38 76 FF`).

**Cross-product warning.** The GSP user-cab upload uses opcodes `0x7A` (data) and
`0x73` (commit). On the RP500, `0x7A` is mapped to the *unsupported* stub, and
`0x73` is a mode selector (payload values 4 and 12 call `0x0D91`/`0x0D8B`), not
a store/commit. The opcode numbers collide; the handlers do not. A user-cab
receiver on the RP500 cannot reuse either path as-is.

## 2. `MOVE_PRESET` (`0x39`)

```
0x6A67: 12 AB D2   LCALL 0xABD2
0x6A6A: 80 21      SJMP 0x6A8D
```

`0xABD2` is the handler that reaches the bank-15 **DSP-mailbox command emitter**
through `0x0B4B` → `0xD8AD`. `0xD8AD` is *not* a storage driver: it pushes
`0x10/0x5E/0x05/[arg]` through `B8C6/B8E3/B8E8` (`E800` ring). The behaviour (payload layout
`<srcBank><srcIndex><dstBank><dstIndex><name>\0<flags>`, branch on the bank
code) is in `rp500_preset_protocol.md` §"MOVE_PRESET".

So the code map is:

```
MIDI frame -> dispatch 0x699E -> thunk 0x6A67 -> 0xABD2 (MOVE_PRESET)
                                                  -> 0x0B4B
                                                  -> 0xD8AD (DSP mailbox command)
```

## 3. What this settles

- The RP500's MIDI dispatch is a plain 25-entry table at a fixed address, not a
  computed jump table: every handler is directly callable.
- The gdigi preset IDs used by the earlier protocol analysis are all present
  (`0x11, 0x18, 0x19, 0x1B, 0x20, 0x21, 0x22, 0x28, 0x29, 0x2A, 0x2B, 0x2C,
  0x2D, 0x39, 0x3A, 0x40, 0x41, 0x51, 0x55, 0x71, 0x72, 0x73, 0x74, 0x7A,
  0x7E`), with four more than the earlier note recorded.
- `MOVE_PRESET` is the "save preset" path, confirming the earlier conclusion
  that saving is a preset move, not a separate message.

## 4. Reproduce

```python
d = open("08_ghidra_banks/rp500_v20_bank07.bin", "rb").read()
off = 0x699E
while d[off + 1] == 0x6A:
    print("%02X -> %04X" % (d[off], (d[off+1] << 8) | d[off+2]))
    off += 3
```
