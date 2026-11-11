"""
Targeted differential analysis:
1. RP500 v14 vs v20 = looper feature added (template for "how to add a feature")
2. GSP C48 vs C63 = IR feature added (the reference we want to port)
Compare the two to find common patterns.
"""
import os, re

FW = 'D:/OPENCODE/RP500/01_source_firmware'

def load_flat(path):
    """Load a flat 1MB image."""
    return open(path, 'rb').read()

def load_interleaved(path):
    """Load an interleaved GSP image (c48/c63 format: 0x10008 per bank)."""
    data = open(path, 'rb').read()
    flat = b''
    for k in range(16):
        body = data[k * 0x10000 + k * 8 : k * 0x10000 + k * 8 + 0x10000]
        flat += body
    return flat

# Load all images
images = {}
images['rp500_v14'] = load_flat(os.path.join(FW, 'rp500_v14.bin'))
images['rp500_v20'] = load_flat(os.path.join(FW, 'rp500_fw.bin'))
images['gsp_c48'] = load_interleaved(os.path.join(FW, 'c48_fw.bin'))
images['gsp_c63'] = load_interleaved(os.path.join(FW, 'c63_fw.bin'))

print('=== RP500 v14 vs v20: Looper feature diff ===')
a = images['rp500_v14']
b = images['rp500_v20']
total_diff = 0
for k in range(16):
    off = k * 0x10000
    da = a[off:off+0x10000]
    db = b[off:off+0x10000]
    diffs = [(i, da[i], db[i]) for i in range(0x10000) if da[i] != db[i]]
    if diffs:
        total_diff += len(diffs)
        # Find contiguous regions
        regions = []
        start = diffs[0][0]
        prev = diffs[0][0]
        for idx, _, _ in diffs[1:]:
            if idx == prev + 1:
                prev = idx
            else:
                regions.append((start, prev))
                start = idx
                prev = idx
        regions.append((start, prev))
        print(f'  Bank {k}: {len(diffs)} bytes differ, {len(regions)} regions')
        for rs, re_ in regions[:5]:
            print(f'    {hex(rs)}-{hex(re_)} ({re_-rs+1} bytes)')
print(f'  Total: {total_diff} bytes differ')

print()
print('=== GSP C48 vs C63: IR feature diff ===')
a = images['gsp_c48']
b = images['gsp_c63']
total_diff = 0
for k in range(16):
    off = k * 0x10000
    da = a[off:off+0x10000]
    db = b[off:off+0x10000]
    diffs = [(i, da[i], db[i]) for i in range(0x10000) if da[i] != db[i]]
    if diffs:
        total_diff += len(diffs)
        regions = []
        start = diffs[0][0]
        prev = diffs[0][0]
        for idx, _, _ in diffs[1:]:
            if idx == prev + 1:
                prev = idx
            else:
                regions.append((start, prev))
                start = idx
                prev = idx
        regions.append((start, prev))
        print(f'  Bank {k}: {len(diffs)} bytes differ, {len(regions)} regions')
        for rs, re_ in regions[:5]:
            print(f'    {hex(rs)}-{hex(re_)} ({re_-rs+1} bytes)')
print(f'  Total: {total_diff} bytes differ')

print()
print('=== New strings in RP500 v20 (not in v14) ===')
for s in [b'LOOPER', b'RECORD', b'OVERDUB', b'LOOP ON', b'LOOP OFF']:
    in14 = s in images['rp500_v14']
    in20 = s in images['rp500_v20']
    print(f'  {s.decode()}: v14={in14} v20={in20}')
    if in20 and not in14:
        # Find all locations
        for m in re.finditer(re.escape(s), images['rp500_v20']):
            print(f'    at file offset {hex(m.start())} (bank {m.start() // 0x10000}, off {hex(m.start() % 0x10000)})')

print()
print('=== New strings in GSP C63 (not in C48) ===')
for s in [b'USER 1', b'USER 10', b'USER %d', b'CAB_EN_XLR_LPF']:
    in48 = s in images['gsp_c48']
    in63 = s in images['gsp_c63']
    print(f'  {s.decode()}: C48={in48} C63={in63}')
    if in63 and not in48:
        for m in re.finditer(re.escape(s), images['gsp_c63']):
            print(f'    at file offset {hex(m.start())} (bank {m.start() // 0x10000}, off {hex(m.start() % 0x10000)})')
