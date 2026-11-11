import os, struct

data = open('D:/OPENCODE/RP500/02_source_binaries/Digitech.RP.Series.Firmware.Updater.exe','rb').read()

# 1. Extract .DigBin at 0x164f0c
digbin_off = 0x164f0c
print(f'=== .DigBin at {hex(digbin_off)} ===')
header = data[digbin_off:digbin_off+12]
print(f'Header: {header.hex(" ")}')

# .DigBin format: 12-byte header + bank0 (64KB) + 15 * (8-byte desc + 64KB body)
# Total = 0x0C + 0x10000 + 15 * 0x10008 = 0x100084
digbin_size = 0x0C + 0x10000 + 15 * 0x10008
print(f'Expected size: {hex(digbin_size)} ({digbin_size} bytes)')

# Check if we have enough data
if digbin_off + digbin_size <= len(data):
    digbin_data = data[digbin_off:digbin_off+digbin_size]
    
    # Reassemble flat image
    flat = digbin_data[0x0C:0x0C + 0x10000]
    for k in range(1, 16):
        desc_off = 0x0C + 0x10000 + (k - 1) * 0x10008
        desc = digbin_data[desc_off:desc_off + 8]
        body_off = desc_off + 8
        body = digbin_data[body_off:body_off + 0x10000]
        flat += body
    
    out_path = 'D:/OPENCODE/RP500/01_source_firmware/rp500_from_updater.bin'
    with open(out_path, 'wb') as f:
        f.write(flat)
    print(f'Extracted flat image: {out_path} ({len(flat)} bytes)')
    
    # Compare with existing rp500_fw.bin
    existing = open('D:/OPENCODE/RP500/01_source_firmware/rp500_fw.bin','rb').read()
    if flat == existing:
        print('IDENTICAL to existing rp500_fw.bin')
    else:
        diffs = sum(1 for a,b in zip(flat, existing) if a != b)
        print(f'DIFFERS from existing rp500_fw.bin: {diffs} bytes differ')
        print(f'Existing size: {len(existing)}, Extracted size: {len(flat)}')
else:
    print('Not enough data for full .DigBin!')

print()
print('=== XML strings around firmware URLs ===')
# Find XML content
xml_start = data.find(b'<?xml')
if xml_start < 0:
    # try finding <UpdateTargets
    xml_start = data.find(b'<UpdateTargets')
print(f'XML start: {hex(xml_start)}')

# Extract a chunk of XML
if xml_start >= 0:
    xml_chunk = data[xml_start:xml_start + 50000]
    # Find all .DigBin references
    import re
    digbin_refs = re.findall(rb'[^\s"\'<>]*\.DigBin', xml_chunk)
    for ref in digbin_refs:
        print(f'  {ref.decode("ascii", errors="replace")}')
    
    # Find all URLs
    urls = re.findall(rb'https?://[^\s"\'<>]+', xml_chunk)
    for url in urls[:20]:
        print(f'  URL: {url.decode("ascii", errors="replace")}')
