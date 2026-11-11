import struct

# Compare the extracted firmware with existing
extracted = open('D:/OPENCODE/RP500/01_source_firmware/rp500_from_updater.bin','rb').read()
existing = open('D:/OPENCODE/RP500/01_source_firmware/rp500_fw.bin','rb').read()

print('=== Extracted firmware analysis ===')
print(f'Size: {len(extracted)} bytes')
print(f'First 8 bytes (bank stub): {extracted[:8].hex(" ")}')
print(f'Existing stub: {existing[:8].hex(" ")}')

# Check bank stubs for all 16 banks
print()
print('Bank stubs (first 8 bytes of each 64KB bank):')
for k in range(16):
    off = k * 0x10000
    stub = extracted[off:off+8]
    print(f'  Bank {k}: {stub.hex(" ")}')

print()
print('Existing rp500_fw.bin bank stubs:')
for k in range(16):
    off = k * 0x10000
    stub = existing[off:off+8]
    print(f'  Bank {k}: {stub.hex(" ")}')

# Find differences per bank
print()
print('Differences per bank:')
for k in range(16):
    off = k * 0x10000
    e = extracted[off:off+0x10000]
    x = existing[off:off+0x10000]
    diffs = sum(1 for a,b in zip(e,x) if a != b)
    print(f'  Bank {k}: {diffs} bytes differ')
