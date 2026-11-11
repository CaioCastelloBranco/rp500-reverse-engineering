"""
Split flat 1MB DigiTech images into per-bank 64 KB files for Ghidra import.
8051 code space is 16-bit, so each bank is imported as its own program at base 0.
"""
import os

FW = 'D:/OPENCODE/RP500/01_source_firmware'
OUT = 'D:/OPENCODE/RP500/08_ghidra_banks'
os.makedirs(OUT, exist_ok=True)

TARGETS = {
    'rp500_v20': os.path.join(FW, 'rp500_fw.bin'),
    'rp500_v14': os.path.join(FW, 'rp500_v14.bin'),
    'rp500_v12': os.path.join(FW, 'rp500_v12.bin'),
    'gsp_c48': os.path.join(FW, 'c48_fw.bin'),      # interleaved
    'gsp_c63': os.path.join(FW, 'c63_fw.bin'),      # interleaved
}

def load_flat(path):
    data = open(path, 'rb').read()
    if len(data) == 1048576:
        return data
    # interleaved: 16 * (8-byte desc + 64KB)
    flat = b''.join(data[k * 0x10008 + 8: k * 0x10008 + 8 + 0x10000] for k in range(16))
    return flat

for name, path in TARGETS.items():
    if not os.path.exists(path):
        print(f'MISSING {path}')
        continue
    flat = load_flat(path)
    assert len(flat) == 0x100000, (name, len(flat))
    banks = [(15,), (0,), (6,)]  # loader, reset/init, param tables
    for (k,) in banks:
        body = flat[k * 0x10000:(k + 1) * 0x10000]
        out = os.path.join(OUT, f'{name}_bank{k:02d}.bin')
        open(out, 'wb').write(body)
        print(f'{out}  ({len(body)} bytes)')
