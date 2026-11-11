"""
Examine how RP500 v20 added the looper feature vs v14.
This is the template for adding user cabs to RP500.
"""
import sys, os
sys.path.insert(0, 'D:/OPENCODE/RP500/04_analysis_scripts')
from d51 import disasm

FW = 'D:/OPENCODE/RP500/01_source_firmware'

v14 = open(os.path.join(FW, 'rp500_v14.bin'), 'rb').read()
v20 = open(os.path.join(FW, 'rp500_fw.bin'), 'rb').read()

print('=== RP500 Bank 4 around LOOPER strings (v14 vs v20) ===')
for label, data in [('v14', v14), ('v20', v20)]:
    bank4 = data[4*0x10000:5*0x10000]
    for off in [0x3026, 0x3ff5, 0x402d]:
        print(f'\n{label} bank4 offset {hex(off)}:')
        ctx = bank4[max(0,off-32):off+48]
        print(f'  {ctx.hex(" ")}')
        txt = ''
        for b in ctx:
            if 32 <= b < 127:
                txt += chr(b)
            else:
                if len(txt) >= 4:
                    print(f'  string: "{txt}"')
                txt = ''
        if len(txt) >= 4:
            print(f'  string: "{txt}"')

print()
print('=== RP500 Bank 5 around LOOPER/RECORD/OVERDUB (v14 vs v20) ===')
for label, data in [('v14', v14), ('v20', v20)]:
    bank5 = data[5*0x10000:6*0x10000]
    print(f'\n{label}:')
    for off in [0x38d8, 0x38fc, 0x390e]:
        ctx = bank5[max(0,off-16):off+32]
        print(f'  offset {hex(off)}: {ctx.hex(" ")}')

print()
print('=== RP500 Parameter table bank 6 at 0xC563 (v14 vs v20) ===')
for label, data in [('v14', v14), ('v20', v20)]:
    bank6 = data[6*0x10000:7*0x10000]
    table = bank6[0xC563:0xC563 + 104 * 0x12]
    print(f'\n{label} parameter table:')
    for s in [b'LOOPER', b'RECORD', b'OVERDUB', b'LOOP', b'CAB_TYPE']:
        if s in table:
            idx = table.find(s)
            entry = idx // 0x12
            entry_off = 0xC563 + entry * 0x12
            print(f'  {s.decode()} at entry {entry} (bank6 offset {hex(entry_off)})')
            entry_data = table[entry*0x12:entry*0x12+0x12]
            print(f'    entry bytes: {entry_data.hex(" ")}')

print()
print('=== RP500 DSP 0xE800 references (v14 vs v20) ===')
for label, data in [('v14', v14), ('v20', v20)]:
    sig = bytes([0x90, 0xE8, 0x00])
    print(f'\n{label}:')
    pos = 0
    count = 0
    while count < 50:
        pos = data.find(sig, pos)
        if pos < 0:
            break
        bank = pos // 0x10000
        boff = pos % 0x10000
        ctx = data[pos:pos+12]
        imm_pos = ctx.find(b'\x74', 3, 12)
        if imm_pos >= 0 and imm_pos + 1 < len(ctx):
            imm = ctx[imm_pos + 1]
            print(f'  bank {bank} off {hex(boff)}: MOV A,#${imm:02X}')
        else:
            print(f'  bank {bank} off {hex(boff)}: (no immediate found)')
        pos += 1
        count += 1
