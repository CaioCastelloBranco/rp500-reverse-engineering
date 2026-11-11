import re

extracted = open('D:/OPENCODE/RP500/01_source_firmware/rp500_from_updater.bin','rb').read()
existing_v20 = open('D:/OPENCODE/RP500/01_source_firmware/rp500_fw.bin','rb').read()

def find_version_strings(data, label):
    print(f'=== {label} ===')
    strings = re.findall(rb'[\x20-\x7e]{6,}', data)
    version_like = []
    for s in strings:
        try:
            txt = s.decode('ascii')
        except:
            continue
        if any(c.isdigit() for c in txt) and ('V' in txt or 'v' in txt or 'ver' in txt.lower() or '1.' in txt or '2.' in txt):
            version_like.append(txt)
    for s in sorted(set(version_like))[:40]:
        print(f'  {s}')
    print()

find_version_strings(extracted, 'extracted (embedded from updater)')
find_version_strings(existing_v20, 'existing v20')
