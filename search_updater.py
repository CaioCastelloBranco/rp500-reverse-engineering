import os

data = open('D:/OPENCODE/RP500/02_source_binaries/Digitech.RP.Series.Firmware.Updater.exe','rb').read()
print('File size:', len(data))

def find(label, sig):
    pos = data.find(sig)
    if pos >= 0:
        print(f'{label}: found at {hex(pos)}')
        # show context
        ctx = data[max(0,pos-8):pos+16]
        print(f'   context: {ctx.hex(" ")}')
    else:
        print(f'{label}: NOT FOUND')

# .DigBin header
find('.DigBin header', bytes.fromhex('005c00050000000000010000'))

# Bank stubs
find('RP500 stub', bytes.fromhex('ea0002006b5391df'))
find('GSP stub V20', bytes.fromhex('ea8068022ec55391'))
find('GSP stub C48', bytes.fromhex('ea80680230835391'))
find('GSP stub C63', bytes.fromhex('ea806802307a5391'))

# Strings
find('UpdateTargets', b'UpdateTargets')
find('.DigBin ext', b'.DigBin')
find('http://', b'http://')
find('https://', b'https://')
find('rp500 lower', b'rp500')
find('RP500 upper', b'RP500')
find('gsp1101', b'gsp1101')
find('GSP1101', b'GSP1101')

# Look for 0xFF-free runs that could be embedded firmware
# Firmware images are ~1MB, mostly code with some 0xFF padding
print()
print('=== Large 0xFF-free regions (potential embedded firmware) ===')
i = 0
while i < len(data):
    if data[i] != 0xFF:
        start = i
        while i < len(data) and data[i] != 0xFF:
            i += 1
        length = i - start
        if length > 100000:
            print(f'  {hex(start)} - {hex(i)} size={hex(length)} ({length} bytes)')
    else:
        i += 1
