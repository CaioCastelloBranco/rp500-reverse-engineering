import re

data = open('D:/OPENCODE/RP500/02_source_binaries/Digitech.RP.Series.Firmware.Updater.exe','rb').read()

# Find XML content - look for the start
# We found XML at 0x5191b, let's extract a large chunk
xml_start = 0x5191b
xml_chunk = data[xml_start:xml_start + 200000]
xml_text = xml_chunk.decode('ascii', errors='replace')

# Find all .DigBin references
digbin_refs = re.findall(rb'[^\s"\'<>]*\.DigBin', data[xml_start:xml_start + 500000])
print('=== .DigBin references ===')
for ref in sorted(set(digbin_refs)):
    print(f'  {ref.decode("ascii", errors="replace")}')

# Find all firmware paths
fw_paths = re.findall(rb'firmware/[^\s"\'<>]+', data[xml_start:xml_start + 500000])
print()
print('=== Firmware paths ===')
for path in sorted(set(fw_paths)):
    print(f'  {path.decode("ascii", errors="replace")}')

# Find version strings
versions = re.findall(rb'V\d+\.\d+', data[xml_start:xml_start + 500000])
print()
print('=== Version strings ===')
for v in sorted(set(versions)):
    print(f'  {v.decode("ascii", errors="replace")}')

# Find product names
products = re.findall(rb'(?:Product|Family|Model)[^\s"\'<>]*=[^\s"\'<>]*[^\s"\'<>]*', data[xml_start:xml_start + 500000])
print()
print('=== Product/family attributes ===')
for p in sorted(set(products))[:20]:
    print(f'  {p.decode("ascii", errors="replace")}')

# Print first 3000 chars of XML
print()
print('=== First 3000 chars of XML ===')
print(xml_text[:3000])
