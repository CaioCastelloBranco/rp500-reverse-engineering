# RP500 / AudioDNA2 — reverse-engineering notes

Reverse-engineering record for the **DigiTech RP500** guitar processor
(firmware 2.0), plus a comparison against the **GSP1101** user-cabinet
feature. The original goal was to port the GSP1101's user-IR cabinets to the
RP500 by patching the firmware.

**Result: the host side is fully recovered; the port itself is not
demonstrated.** A custom firmware image can be built, repacked and flashed.
The audio core is a *parametric* DSP cabinet model, and the 25 factory
cabinets are stored as models, not as coefficients. Whether the AudioDNA2 can
*also* accept a raw coefficient block is the one question the project never
settled — and it is the question that decides whether the port is possible at
all.

A candidate image was flashed during the experiment. It bricked the unit's
boot path. The unit was recovered by reprogramming the firmware flash
externally. Both the failure and the recovery are documented here.

This repository is **private** and is shared selectively. It contains vendor
firmware binaries and decompiled vendor code. See *Handling* below.

---

## 1. The short version

| Question | Answer |
|---|---|
| Is the RP500 firmware modifiable? | **Yes.** Images can be built, repacked into `.DigBin`, embedded in the stock updater, and flashed over MIDI. Proven three times. |
| Is the RP500's DSP emulatable enough to test patches? | **Yes, partly.** uCsim runs the 8051 host and can inspect the DSP mailbox. It does not model the DSP audio core. |
| Can the RP500 host user IR cabinets? | **Not as shipped.** The cabinet engine is parametric. |
| Can a user IR be made to work by patching the firmware? | **Only if** the AudioDNA2 accepts a 128-tap coefficient block. No evidence that it does; strong evidence that it does not. |
| Is there a working alternative? | **Yes.** Use the RP500 as a USB audio interface with the cab sim off and run an IR loader on the host. |
| Is the hardware recoverable after a bad flash? | **Yes**, by reprogramming **U26** with an external programmer. The boot ROM is untouched by the updater. |

---

## 2. What was proven

### 2.1 Firmware pipeline (works)

- The `.DigBin` container format: `>II` records of `(address, length)` plus a
  payload, covering 16 x 64 KB = 1 MB.
- A flat 1 MB image round-trips byte-identically through the container.
- A modified image can be re-embedded into `Digitech.RP.Series.Firmware.Updater.exe`
  and flashed over the stock MIDI updater. Verified by flashing a working
  image (`updater_2.1`) and a candidate (`updater_2.2`).

### 2.2 Platform map (works)

- 16 x 64 KB flash banks; bank 15 holds the area used by the experiment.
- XDATA layout, bank switching, and the DSP mailbox addresses.
- The preset/bulk protocol: `0x39 MOVE_PRESET` framing, flash geometry opcode
  `0x78`, and the 12 `gdigi` message IDs in the dispatch table.
- Amp/cabinet pairing rules and the full amp/cab list.

### 2.3 GSP1101 user-cab format (works)

- 2048-byte record, 128 or 208 signed 32-bit **big-endian** taps, tap count in
  the header, mono/left toggle bit.
- Wire framing: handshake, `0x7A` chunked writes, `0x73` commit, Super7 packing.
- `wav_to_ir_table.py` converts a WAV to the 44.1 kHz / 128-tap table.

### 2.4 The DSP blocker (the actual result)

- The RP500 cabinet table entry is **24 bytes** and its 104-entry parameter
  table contains only `CAB_TYPE` — a selector, not a coefficient block.
- A strict scan for stored 128-tap coefficient tables across C48, C63, RP500
  and V20 found **zero** candidates. The 25 factory cabinets are parametric
  DSP models.
- The GSP1101's user-cab feature added **no new host-to-DSP command**; it rides
  an existing channel. The RP500's command set is different and its DSP has
  never been shown to accept a raw coefficient block.
- Therefore: *a DSP that only implements parametric cab models cannot render a
  user IR.* That conditional is proven. What is **not** proven is that the
  RP500's DSP is limited to parametric models — nobody has inspected its
  loaded microcode or watched the bus during a cabinet change.
- The decisive next experiment would be a **logic-analyzer capture of the DSP
  bus during a cabinet change**: one index byte means the models are
  DSP-resident and a host-side port is blocked; a multi-hundred-byte block
  means they are host-fed and a substitution is possible. This was never
  captured.

### 2.5 What this does **not** prove

- That the AudioDNA2 has no coefficient-convolution capability.
- That no firmware patch could ever feed it a coefficient block.
- That the 24-byte descriptor is the only way the host talks to the cabinet
  block.
- That the DSP microcode cannot be replaced.

Each of these would need a bus capture, a microcode dump, or the vendor
toolchain to settle. The project stopped before any of them.

---

## 3. Hardware

Board `80-0145-A`, component side.

| Ref | Part | Role |
|---|---|---|
| U25 | AudioDNA2 (DigiTech) | main DSP / CPU, external bus |
| U24 | Samsung K4S641632N | DSP SDRAM |
| U26 | **SST29AL016J70TFI02** | 2 MB parallel NOR flash, **3.3 V**, TSOP-48 — holds the firmware |
| U19 | TAS1020B | USB audio/MIDI controller |
| U10–U13 | 74HCT574 | address latches |

Photos: `05_evidence/board/`.

**Important:** the `FFFF:FFFE` DFU device that appears when the unit fails to
boot is the **TAS1020B's ROM bootloader**, and its only target ("EEPROM") is
the TAS1020B's own I2C configuration EEPROM. It is **not** the firmware flash.
Writing to it cannot repair the unit. See `04_analysis_scripts/usbdesc/`.

---

## 4. The failure and the recovery

**What happened.** The candidate gate scanned the boot-time DSP stream for
cabinet ID `585` (`CAIO4X12`) and injected a 512-byte impulse record in place
of the stock 24-byte descriptor. Cabinet `585` is a *stock* cabinet ID used by
factory presets, so the gate armed during normal boot. The DSP stream
desynchronised and the unit powered down after the splash screen. A factory
reset did not help, because the factory preset re-armed the gate.

**Why it was not recoverable in software.** The failure prevents boot, which
prevents the MIDI updater from running. The DFU device is unrelated (above).
The only route was external programming of U26.

**Recovery.** Read U26, erase, write the stock 1 MB image at `0x000000`,
verify, reinstall. Briefs: `09_builds/recovery_stock_1mb/`
(`TECHNICIAN_BRIEF.md`, `BRIEF_TECNICO_pt-BR.md`).

**The lesson.** The worst case was priced as "reflash stock with the updater."
That was wrong: the failure mode removed the updater. Before flashing anything,
the recovery path must not depend on the firmware booting.

---

## 5. Repository map

| Path | Contents |
|---|---|
| `00_master/` | project state, audit guide, credits, toolchain notes |
| `01_source_firmware/` | stock flat image and `.DigBin` container |
| `02_source_binaries/` | vendor tools and updaters used as input |
| `03_docs/` | manuals and datasheets |
| `04_analysis_scripts/` | 8051 disassembler, bank tools, uCsim harness, gate, IR converter, USB/DFU probes |
| `05_evidence/` | logs, board photos, REA receipts |
| `06_deliverable/` | the written findings (start with `FINDINGS.md`) |
| `07_open_source_tools/` | decompiled models of the vendor editors and the updater |
| `08_ghidra_banks/` | per-bank firmware slices for Ghidra |
| `09_builds/` | flashable images, updaters, recovery package |
| `ghidra_proj/` | Ghidra project |

Key documents:

- `06_deliverable/FINDINGS.md` — the main record.
- `06_deliverable/gsp1101_to_rp500_feasibility.md` — the feasibility analysis
  and the DSP blocker, with the evidence for each claim.
- `06_deliverable/rp500_bank_map.md` — flash and XDATA map.
- `06_deliverable/rp500_preset_protocol.md` — the MIDI/bulk protocol.
- `06_deliverable/rp500_storage.md` — where presets live.

Key images:

| File | SHA-256 |
|---|---|
| `01_source_firmware/rp500_v20.bin` | `718fda7de9206838d5e4945d7cff0c890c3573dc68c81142df23f7dab765fa11` |
| `01_source_firmware/rp500V20.DigBin` | `01d94790963a8c282fb25b322da5247b0b4b8d9b6063132b52bcf3894820a070` |
| `09_builds/rp500_v20_s3b_impulse.DigBin` | `be9676…` (the bricking candidate — do not flash) |

---

## 6. Toolchain

Python 3 (standard library only, except where noted), plus:

- `ucsim` (SDCC's 8051 simulator) for the host-side tests.
- Ghidra for the static analysis.
- `dfu-util` / `zadig` only for the TAS1020B probe.
- ILSpy (`ilspycmd`) for the updater decompilation.

Start at `00_master/README_FIRST.md` and `00_master/TOOLCHAIN.md`.

---

## 7. Handling

This repository contains:

- vendor firmware images (`.bin`, `.DigBin`) and updater executables;
- decompiled vendor code in `07_open_source_tools/`;
- vendor manuals in `03_docs/`.

Keep it private. Do not make it public and do not redistribute the firmware or
the vendor binaries. The analysis, the tooling and the write-ups are the part
worth sharing with other owners and researchers; the vendor artifacts are
reference material only.

Do **not** flash `09_builds/rp500_v20_s3b_impulse.DigBin` or
`09_builds/updater_2.2/` to a working unit. It is kept as the record of the
failed experiment.

---

## 8. Resumo em português

Objetivo: portar as caixas de usuário (IRs) do GSP1101 para o RP500 via
firmware. **Resultado: não é possível apenas com patch de firmware.** O lado
host está todo documentado e é possível gerar e gravar uma imagem modificada,
mas o motor de caixas do RP500 é um modelo paramétrico no DSP, não um
convoluidor de coeficientes. Sem a microcódigo/toolchain do AudioDNA2, não há
como renderizar um IR arbitrário. A alternativa prática é usar o RP500 como
interface de áudio USB com a simulação de caixa desligada e um carregador de IR
no computador.

Durante o experimento a unidade foi brickada e recuperada regravando o flash
**U26** (`SST29AL016J`, TSOP-48, 3,3 V) com um gravador externo. O dispositivo
DFU `FFFF:FFFE` é o bootloader do **TAS1020B** e não tem relação com o firmware.
