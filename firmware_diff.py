"""
Firmware differential analysis for RP500 / GSP1101.
Compares all available versions to isolate feature-specific changes.
"""
import os, struct, re

FW = 'D:/OPENCODE/RP500/01_source_firmware'

# All available flat firmware images
IMAGES = {
    'rp500_v12': os.path.join(FW, 'rp500_v12.bin'),
    'rp500_v14': os.path.join(FW, 'rp500_v14.bin'),
    'rp500_v20': os.path.join(FW, 'rp500_fw.bin'),  # existing v20
    'rp500_from_updater': os.path.join(FW, 'rp500_from_updater.bin'),
    'gsp1101_v11': os.path.join(FW, 'gsp1101_v11.bin'),
    'gsp1101_v12': os.path.join(FW, 'gsp1101_v12.bin'),
    'gsp1101_v13': os.path.join(FW, 'gsp1101_v13.bin'),
    'gsp1101_v20': os.path.join(FW, 'gsp1101_v20.bin'),
    'gsp1101_vC20': os.path.join(FW, 'gsp1101_vC20.bin'),
    'gsp_c48': os.path.join(FW, 'c48_fw.bin'),      # custom pre-IR (interleaved source already flat)
    'gsp_c63': os.path.join(FW, 'c63_fw.bin'),      # custom IR (interleaved source already flat)
}

# Load all images
loaded = {}
for name, path in IMAGES.items():
    if os.path.exists(path):
        loaded[name] = open(path, 'rb').read()
        print(f'Loaded {name}: {len(loaded[name])} bytes, stub={loaded[name][:8].hex(" ")}')
    else:
        print(f'MISSING: {path}')

print()

# 1. Identify rp500_from_updater version by comparing with v12/v14/v20
if 'rp500_from_updater' in loaded and 'rp500_v12' in loaded and 'rp500_v14' in loaded and 'rp500_v20' in loaded:
    upd = loaded['rp500_from_updater']
    for ver in ['rp500_v12', 'rp500_v14', 'rp500_v20']:
        diffs = sum(1 for a, b in zip(upd, loaded[ver]) if a != b)
        print(f'updater vs {ver}: {diffs} bytes differ ({diffs/len(upd)*100:.1f}%)')
    print()

# 2. Bank-by-bank diff matrix for RP500 versions
rp_versions = [k for k in loaded if k.startswith('rp500')]
print('=== RP500 version differences (bytes differing per bank pair) ===')
for i, a in enumerate(rp_versions):
    for b in rp_versions[i+1:]:
        total = 0
        per_bank = []
        for k in range(16):
            off = k * 0x10000
            da = loaded[a][off:off+0x10000]
            db = loaded[b][off:off+0x10000]
            d = sum(1 for x, y in zip(da, db) if x != y)
            per_bank.append(d)
            total += d
        print(f'{a} vs {b}: total={total} per_bank={[hex(x) for x in per_bank]}')
print()

# 3. GSP1101 version differences
gsp_versions = [k for k in loaded if k.startswith('gsp1101') or k.startswith('gsp_c')]
print('=== GSP1101 version differences ===')
for i, a in enumerate(gsp_versions):
    for b in gsp_versions[i+1:]:
        total = 0
        per_bank = []
        for k in range(16):
            off = k * 0x10000
            da = loaded[a][off:off+0x10000]
            db = loaded[b][off:off+0x10000]
            d = sum(1 for x, y in zip(da, db) if x != y)
            per_bank.append(d)
            total += d
        print(f'{a} vs {b}: total={total} per_bank={[hex(x) for x in per_bank]}')
print()

# 4. String discovery: what strings appear in each version
print('=== String presence by version ===')
test_strings = [
    b'USER 1', b'USER 2', b'USER 10', b'USER %d',
    b'USER_CAB', b'CAB_EN_XLR_LPF',
    b'LOOPER', b'LOOP', b'LOOP ON', b'LOOP OFF',
    b'STORE', b'RECORD', b'OVERDUB',
    b'CHAMP1X8', b'DIGISPKR',
    b'CAB_TYPE', b'CAB_ONBY',
    b'XLR', b'BALANCED', b'CABSIM',
]
for name in sorted(loaded):
    data = loaded[name]
    present = [s.decode() for s in test_strings if s in data]
    print(f'{name:20s}: {present}')
print()

# 5. DSP register reference counts per version
print('=== DSP register MOV DPTR references per version ===')
regs = [0xE000, 0xEE00, 0xE200, 0xE400, 0xE800, 0xD05A, 0xD05B, 0xD066, 0xD06E, 0xD070]
for name in sorted(loaded):
    data = loaded[name]
    counts = {}
    for reg in regs:
        sig = bytes([0x90, (reg >> 8) & 0xFF, reg & 0xFF])
        counts[reg] = data.count(sig)
    print(f'{name:20s}: ' + ', '.join(f'0x{r:04X}={c}' for r, c in counts.items()))
