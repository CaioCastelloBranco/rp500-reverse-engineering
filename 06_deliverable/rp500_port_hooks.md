# RP500 port hooks — where a second stream would attach

**Status:** engineering design derived from static analysis. Nothing flashed.
**Basis:** `rp500_dsp_driver.md`, `gsp1101_user_cab_path.md`, `rp500_far_call_api.md`.

---

## 1. The RP500's stream start points

`LCALL 0xBDE7` (bank 15) starts the 24-byte descriptor stream. Whole-image scan
finds exactly three call sites, all in bank 15:

| Site | Context |
|---|---|
| `0x8AB3` | DSP init after `LCALL 0xB7C3`, delay `D437`, ready `87A1`; followed by `SETB EA/AE/AC` and a mode setup |
| `0xCC03` | inside a DSP re-init with `CLR EA`, ready `87A1`, then `LCALL 89D2` |
| `0xCC13` | a second start immediately after another `87A1`, then `LCALL 0DD9` |

`0xCC03` and `0xCC13` are a paired sequence (start → service call → start), so the
stream is re-armed during DSP reconfiguration, not only at boot.

**The descriptor is fixed.** There is no per-cab descriptor selection: the
24-byte descriptor and the 113-byte register image each occur only in the two
driver copies, the builder is reached only from the two start-up routines, and
`CAB_TYPE` is an ordinary parameter (index 25) whose value cannot index them
(`rp500_dsp_driver.md` §4.1). The user-cab stream is therefore an **addition**
to a fixed initialisation, not a replacement for a per-cab blob.

The descriptor copier `0xB864` is called once, from `0xB7DC` (bank 15).

## 2. Where code can live

| Region | Free bytes | Reachability |
|---|---:|---|
| bank 15 `0xE095` | **0x1F69 (8,041)** | in the service bank — reachable through the `0x0399` dispatcher and by direct `LCALL` |
| bank 15 `0x2A81` | 0x1FF (511) | same |
| bank 1 `0xA030` | 0x5FD0 (24,528) | bank 1 has its own dispatcher (`0x028F`), but its only target is `0xA02A` (a 6-byte "return P1&0Fh" helper) immediately before this run; using the free run needs a new thunk or a direct bank switch |

Conclusion: put the new stream routine in **bank 15 `0xE095`**. That is the only
region that is both large and reachable from every bank through the existing
bank-15 dispatcher (`0x0399`).

## 3. What has to be added (from the GSP, not invented)

| Piece | GSP reference | RP500 equivalent needed |
|---|---|---|
| staged source | XRAM `0x1483`, count `0x14C3` | an XRAM staging area + count |
| stream buffer | XRAM `0x2603` (+3 header) | new buffer (any free XRAM) |
| index / length | `0x24FD` / `0x2704` | two new cells |
| terminator | `0xF5` to `0xD070` | same |
| consumer | interrupt, flag `0x19` | poll on `0xD06E`/`0xD070` is sufficient at first |
| selection | cab index 22 (`CAB_TYPE`), ten user slots | a slot variable + cab-table entries |

## 4. Two hook designs

**A. Append after the existing start (least invasive).**
At each of the three `LCALL 0xBDE7` sites, insert a call to the new routine in
bank 15 `0xE095`. It checks a "user cab selected" flag; if set, it streams the
staged record with length and `0xF5`; otherwise returns. The descriptor path is
untouched.

**B. Mode switch inside the pump (more invasive, fewer call sites).**
At `0xBE97`, branch on the same flag: descriptor mode reads `MOVC 0x2E3B+index`
(as today), user-cab mode reads XRAM and honours length/terminator. One edit,
but it touches the proven descriptor path.

A is recommended for the first experiment: it cannot break the factory path.

## 5. What the hook still needs from elsewhere

- **A way to put bytes in XRAM.** The RP500 has no user-cab receiver. For a bench
  test, a stub can copy a known block from code space into XRAM at boot; a full
  port needs the GSP-style `0x7A` receiver.
- **A way to select it.** A slot variable and (eventually) ten UI entries.
- **Storage** if it must survive a reboot; RAM-only audition is enough for the
  gate.

## 6. The gate is unchanged

None of this tells us whether the DSP accepts a variable-length block. The hook
exists to *run the experiment*: after the descriptor, send N bytes with `0xF5`
and observe whether the DSP keeps acknowledging. If it stops at 24, the hook is
harmless and the answer is negative.

## 7. Suggested first build

1. Routine at bank 15 `0xE095`: copy a 64-byte test block from code space to a
   free XRAM buffer, set index/length, stream it to `0xD070`, write `0xF5`.
2. Call it once, after `0x8AB3`, gated on a constant flag.
3. Observe: LCD/MIDI counter of accepted bytes, or simply whether audio changes.
4. Recover with the stock updater if anything misbehaves.

That is one small routine, one call-site edit, and no changes to the descriptor
path.
