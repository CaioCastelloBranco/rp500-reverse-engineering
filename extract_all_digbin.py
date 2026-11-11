import os, struct

FW = 'D:/OPENCODE/RP500/01_source_firmware'

def extract_digbin(path, out_path):
    data = open(path, 'rb').read()
    header = data[:12]
    assert header == bytes.fromhex('005c00050000000000010000'), f'Bad header: {header.hex(" ")}'
    
    flat = data[0x0C:0x0C + 0x10000]
    for k in range(1, 16):
        desc_off = 0x0C + 0x10000 + (k - 1) * 0x10008
        desc = data[desc_off:desc_off + 8]
        expected = bytes([0x00, k, 0x00, 0x00, 0x00, 0x01, 0x00, 0x00])
        if desc != expected:
            print(f'  WARNING: bank {k} descriptor = {desc.hex(" ")} (expected {expected.hex(" ")})')
        body_off = desc_off + 8
        body = data[body_off:body_off + 0x10000]
        flat += body
    
    with open(out_path, 'wb') as f:
        f.write(flat)
    print(f'Extracted {out_path} ({len(flat)} bytes)')
    return flat

# RP500 versions
for ver in ['12', '14', '20']:
    digbin = os.path.join(FW, f'rp500_rp500V{ver}.DigBin')
    flat = os.path.join(FW, f'rp500_v{ver}.bin')
    if os.path.exists(digbin):
        extract_digbin(digbin, flat)

# GSP1101 versions
for ver in ['11', '12', '13', '20', 'C20']:
    digbin = os.path.join(FW, f'gsp1101_Gsp1101v{ver}.DigBin')
    flat = os.path.join(FW, f'gsp1101_v{ver}.bin')
    if os.path.exists(digbin):
        extract_digbin(digbin, flat)

# Also handle the existing c48/c63 which are interleaved (already flat-extracted)
# And the existing rp500_fw.bin (v20 flat)

print()
print('All extractions complete.')
