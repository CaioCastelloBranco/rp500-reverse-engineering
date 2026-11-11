# 07_open_source_tools — Third-party tools and reconstructed source

Everything in this folder is either open source, or a tool-assisted
reconstruction of the updater's source. Nothing here was written by us except
the notes; each entry states its origin, version and licence.

| Entry | What | Version | Origin | Licence |
|---|---|---|---|---|
| `gdigi/` | Linux DigiTech editor — full RP500 SysEx protocol reference (`gdigi.c`, `gdigi.h`, `effects.h`) | — | `desowin/gdigi` | GPL-3.0 |
| `at51/` | 8051 firmware RE toolkit: `stat` (code/data map), `base` (load address), `libfind`, `kinit` | 1.1.1 | `8051Enthusiast/at51` | MIT |
| `delsum/` | Checksum toolbox: `check` / `part` / `reverse` | 1.0.0 | `8051Enthusiast/delsum` | MIT |
| `biodiff/` | Sequence-alignment hex diff for firmware images | 1.2.1 | `8051Enthusiast/biodiff` | MIT |
| `ilspycmd/` | .NET decompiler used to recover the updater's source (includes `Mono.Cecil.dll`) | 9.1.0.7988 | `icsharpcode/ILSpy` (NuGet) | MIT |
| `netupdaterclone_src/` | **Reconstructed source of the firmware updater** (see its own README) | asm 1.0.0.0 | decompiled from `02_source_binaries/Digitech.RP.Series.Firmware.Updater.exe` | — |

## Binary hashes (archived copies)

```
at51.exe      a3288ad17b2987560f4f965b6f40532b802c16d3b785c7cc9c5dec56016d6e98
delsum.exe    de9bcb681ca657e577fd3f49124f169d82ad146637715b82b95017a912de3a15
biodiff.exe   58e5cfb54c6db147651b13d5d70cda585a170801ceb950f2bc97f4a964aca085
```

## Installing them again

All three 8051 tools are also in winget:

```
winget install 8051Enthusiast.at51      # (not published; use the release zip)
winget install 8051Enthusiast.biodiff
```

The archived `at51.exe`, `delsum.exe` and `biodiff.exe` are the official
Windows release binaries and need no installation.

`ilspycmd` is run from the folder directly:

```
dotnet 07_open_source_tools/ilspycmd/ilspycmd.dll -p -o <outdir> <assembly.dll>
```

It needs a .NET runtime (8.0 is enough); it was fetched from
`https://www.nuget.org/api/v2/package/ilspycmd/9.1.0.7988`.

## Why the 8051 toolkit mattered

`at51 stat` produced the **bank map** in one command: it classifies every
512-byte block of a bank as code / mixed / data. Combined with a plain byte
comparison across the 16 banks it showed that all banks share an identical
0x2C80-byte prefix, which is where the bank-select table lives. See
`06_deliverable/rp500_bank_map.md` and `04_analysis_scripts/bank_map.py`.
