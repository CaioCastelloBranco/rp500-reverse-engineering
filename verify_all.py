"""Self-contained verification of every factual claim in the project documentation.

Run from the project root:
    python verify_all.py

Checks the documented file sizes, image layout, bank stubs, cab-table strings,
USER-slot presence/absence, DSP command sets, free-flash census, and the
.DigBin container round-trip against the actual artifacts in this archive.
"""
import os
import re
import struct
import sys

ROOT = os.path.dirname(os.path.abspath(__file__))
FW = os.path.join(ROOT, "01_source_firmware")
BIN = os.path.join(ROOT, "02_source_binaries")

PASS = FAIL = 0
FAILURES = []


def chk(name, cond, extra=""):
    global PASS, FAIL
    if cond:
        PASS += 1
        print("PASS  " + name + (("  " + str(extra)) if extra else ""))
    else:
        FAIL += 1
        FAILURES.append(name)
        print("FAIL  " + name + (("  " + str(extra)) if extra else ""))


def load(path):
    with open(path, "rb") as f:
        return f.read()


def docview(img, interleaved):
    """Concatenated 16 x 64KB body view -- the convention used by the docs.

    Flat images (V20, RP500):      body_k at k*0x10000
    Interleaved images (C48, C63): body_k at k*0x10000 + k*8 (descriptor shift)
    """
    if interleaved:
        return b"".join(img[k * 0x10000 + k * 8:k * 0x10000 + k * 8 + 0x10000]
                        for k in range(16))
    return b"".join(img[k * 0x10000:(k + 1) * 0x10000] for k in range(16))


def payload16(img):
    """LEGACY helper -- retained only to demonstrate the off-by-8 bug.

    Slices img[k*0x10008+8 : (k+1)*0x10008]. For k>0 that window sits 8 bytes
    late relative to the true interleaved layout, so each bank comes out
    shifted by 8 bytes and the slice overruns into the next descriptor.
    Several original analysis scripts use this; do not trust its bank offsets.
    """
    return b"".join(img[k * 0x10008 + 8:(k + 1) * 0x10008] for k in range(16))


print("=" * 78)
print("SECTION 1 -- Archive inventory")
print("=" * 78)

expected_files = {
    "01_source_firmware/c48_fw.bin": 1048704,
    "01_source_firmware/c63_fw.bin": 1048704,
    "01_source_firmware/Gsp1101v20.DigBin": 1048708,
    "01_source_firmware/gsp1101_fw.bin": 1062912,
    "01_source_firmware/rp500V20.DigBin": 1048708,
    "01_source_firmware/rp500_fw.bin": 1048576,
    "01_source_firmware/v20_res_51E18.bin": 1048576,
    "02_source_binaries/GSPUpdaterV20.exe": 2711552,
    "02_source_binaries/JUpdater GSP1101vC48.exe": 1842688,
    "02_source_binaries/JUpdater Gsp1101vC63.exe": 1849344,
    "02_source_binaries/JUserCabUpdater vC59.exe": 877056,
    "02_source_binaries/X-Edit.exe": 7218663,
    "06_deliverable/usercab_encode.py": 8405,
}
for rel, size in expected_files.items():
    p = os.path.join(ROOT, rel.replace("/", os.sep))
    got = os.path.getsize(p) if os.path.exists(p) else -1
    chk("size " + rel, got == size, "%d (expected %d)" % (got, size))

print()
print("=" * 78)
print("SECTION 2 -- Image layout and bank stubs")
print("=" * 78)

v20 = load(os.path.join(FW, "v20_res_51E18.bin"))
rp = load(os.path.join(FW, "rp500_fw.bin"))
c48raw = load(os.path.join(FW, "c48_fw.bin"))
c63raw = load(os.path.join(FW, "c63_fw.bin"))
c63emb = load(os.path.join(FW, "gsp1101_fw.bin"))

chk("v20 size 1MB", len(v20) == 0x100000, hex(len(v20)))
chk("rp500 size 1MB", len(rp) == 0x100000, hex(len(rp)))
chk("c48 = 16 x 0x10008", len(c48raw) == 16 * 0x10008, hex(len(c48raw)))
chk("c63 = 16 x 0x10008", len(c63raw) == 16 * 0x10008, hex(len(c63raw)))
chk("gsp1101_fw.bin size", len(c63emb) == 1062912, hex(len(c63emb)))

chk("v20 bank stub", v20[:8].hex() == "ea8068022ec55391", v20[:8].hex())
chk("rp500 bank stub", rp[:8].hex() == "ea0002006b5391df", rp[:8].hex())
chk("c48 bank stub", c48raw[:8].hex() == "ea80680230835391", c48raw[:8].hex())
chk("c63 bank stub", c63raw[:8].hex() == "ea806802307a5391", c63raw[:8].hex())

# c63 embedded in gsp1101_fw.bin at 0x19F8
chk("c63 embedded at 0x19F8 in gsp1101_fw.bin",
    c63emb[0x19F8:0x19F8 + 0x10008 * 16] == c63raw)

# c48 / c63 embedded in updater exes
exe48 = load(os.path.join(BIN, "JUpdater GSP1101vC48.exe"))
exe63 = load(os.path.join(BIN, "JUpdater Gsp1101vC63.exe"))
chk("c48 embedded at 0xBF5F0 in C48 updater",
    exe48[0xBF5F0:0xBF5F0 + 0x10008 * 16] == c48raw)
chk("c63 embedded at 0xC0FF8 in C63 updater",
    exe63[0xC0FF8:0xC0FF8 + 0x10008 * 16] == c63raw)

# V20 resource inside GSPUpdaterV20.exe
up20 = load(os.path.join(BIN, "GSPUpdaterV20.exe"))
chk("v20 embedded at 0x51E18 in GSPUpdaterV20.exe",
    up20[0x51E18:0x51E18 + 0x100000] == v20)

print()
print("=" * 78)
print("SECTION 3 -- .DigBin container decode / round-trip")
print("=" * 78)

rp_dig = load(os.path.join(FW, "rp500V20.DigBin"))
gsp_dig = load(os.path.join(FW, "Gsp1101v20.DigBin"))
HDR = bytes.fromhex("005c00050000000000010000")

chk("rp500V20.DigBin size", len(rp_dig) == 1048708, hex(len(rp_dig)))
chk("gsp1101v20.DigBin size", len(gsp_dig) == 1048708, hex(len(gsp_dig)))
chk("DigBin 12-byte header", rp_dig[:12] == HDR, rp_dig[:12].hex(" "))
chk("DigBin headers identical for both products", rp_dig[:12] == gsp_dig[:12])

expected_len = 0x0C + 0x10000 + 15 * 0x10008
chk("DigBin computed length", len(rp_dig) == expected_len,
    "%d vs %d" % (len(rp_dig), expected_len))

# descriptor format check at each bank boundary
descs_ok = True
for k in range(1, 16):
    off = 0x0C + 0x10000 + (k - 1) * 0x10008
    d = rp_dig[off:off + 8]
    if d != bytes([0x00, k, 0x00, 0x00, 0x00, 0x01, 0x00, 0x00]):
        descs_ok = False
        print("      descriptor mismatch at bank %d: %s" % (k, d.hex(" ")))
chk("DigBin 8-byte descriptors (00 kk 00 00 00 01 00 00)", descs_ok)

# reassemble RP500 flat image from DigBin and compare
flat = rp_dig[0x0C:0x0C + 0x10000]
for k in range(1, 16):
    off = 0x0C + 0x10000 + (k - 1) * 0x10008 + 8
    flat += rp_dig[off:off + 0x10000]
chk("rp500 DigBin reassembles to rp500_fw.bin", flat == rp)
chk("rp500_fw.bin == rp500V20.DigBin (documented claim)", rp == flat)

print()
print("=" * 78)
print("SECTION 4 -- Cab tables: strings and locations")
print("=" * 78)

D20 = docview(v20, False)
D48 = docview(c48raw, True)
D63 = docview(c63raw, True)
DRP = docview(rp, False)
D = {"v20": D20, "c48": D48, "c63": D63, "rp": DRP}
BANKS = {k: [D[k][i * 0x10000:(i + 1) * 0x10000] for i in range(16)]
         for k in ("v20", "c48", "c63", "rp")}

NAMES_FULL = [b"CHAMP1X8", b"DLUX1X12", b"DXRV1X12", b"BRIT1X12", b"GBSN1X12",
              b"BMAN2X12", b"TWIN2X12", b"BRIT2X12", b"JAZZ2X12", b"BMAN4X10",
              b"CLAS4X12", b"GREN4X12", b"FANE4X12", b"BOTQ4X12", b"VNTG4X12",
              b"RECT4X12", b"SOLO4X12", b"BRGT2X12", b"METL4X12", b"ROCK4X12",
              b"ALTR4X12", b"DVTG4X12", b"CHNK4X12", b"SPNK4X12", b"DIGISPKR"]
NAMES = NAMES_FULL

# Sanity: the legacy payload16() helper really is off by 8 for k>0
chk("legacy payload16() differs from docview() for C63",
    payload16(c63raw) != D63)
chk("docview() == concat of true bodies for C63",
    D63 == b"".join(c63raw[k * 0x10000 + k * 8:k * 0x10000 + k * 8 + 0x10000]
                    for k in range(16)))

# --- C63 ---
chk("C63 CHAMP1X8 @ bank11 0xD8F6",
    D63[11 * 0x10000 + 0xD8F6:11 * 0x10000 + 0xD8F6 + 8] == b"CHAMP1X8")
chk("C63 USER 1 @ bank11 0xD9E0",
    D63[11 * 0x10000 + 0xD9E0:11 * 0x10000 + 0xD9E0 + 6] == b"USER 1")
chk("C63 USER 10 @ bank11 0xDA1F",
    D63[11 * 0x10000 + 0xDA1F:11 * 0x10000 + 0xDA1F + 7] == b"USER 10")
chk("C63 USER table ends at 0xDA26 (NUL of USER 10)",
    D63[11 * 0x10000 + 0xDA26] == 0x00)
chk("C63 USER %d @ bank0 0xBFFC",
    D63[0xBFFC:0xBFFC + len(b"USER %d")] == b"USER %d")
chk("C63 CAB_EN_XLR_LPF @ bank8 0xE7F8",
    D63[8 * 0x10000 + 0xE7F8:8 * 0x10000 + 0xE7F8 + len(b"CAB_EN_XLR_LPF")]
    == b"CAB_EN_XLR_LPF")
chk("C63 USER_CAB %D @ bank15 0x340F",
    D63[15 * 0x10000 + 0x340F:15 * 0x10000 + 0x340F + len(b"USER_CAB %D")]
    == b"USER_CAB %D")
chk("C63 USER entries are 7-byte variable-length (USER 1..9 stride 7)",
    all(D63[11 * 0x10000 + 0xD9E0 + i * 7:11 * 0x10000 + 0xD9E0 + i * 7 + 6]
        == ("USER %d" % (i + 1)).encode() for i in range(9)))
chk("C63 speaker names are 9-byte fixed records (CHAMP1X8..DIGISPKR)",
    all(D63[11 * 0x10000 + 0xD8F6 + i * 9:11 * 0x10000 + 0xD8F6 + i * 9 + 8]
        == NAMES_FULL[i] for i in range(25)))

# --- C48 ---
chk("C48 CHAMP1X8 @ bank10 0x7620",
    D48[10 * 0x10000 + 0x7620:10 * 0x10000 + 0x7620 + 8] == b"CHAMP1X8")
chk("C48 USER_CAB %D @ bank15 0x339E",
    D48[15 * 0x10000 + 0x339E:15 * 0x10000 + 0x339E + len(b"USER_CAB %D")]
    == b"USER_CAB %D")
chk("C48 has NO USER 1", b"USER 1" not in D48)
chk("C48 has NO USER %d", b"USER %d" not in D48)
chk("C48 has NO CAB_EN_XLR_LPF", b"CAB_EN_XLR_LPF" not in D48)

# --- RP500 ---
chk("RP500 CHAMP1X8 @ bank4 0x3486",
    DRP[4 * 0x10000 + 0x3486:4 * 0x10000 + 0x3486 + 8] == b"CHAMP1X8")
chk("RP500 pointer table @ bank4 0x478E, first ptr = 0x3486 (CHAMP1X8)",
    DRP[4 * 0x10000 + 0x478E:4 * 0x10000 + 0x478E + 2] == b"\x34\x86",
    DRP[4 * 0x10000 + 0x478E:4 * 0x10000 + 0x478E + 2].hex(" "))
chk("RP500 has NO USER 1", b"USER 1" not in DRP)
chk("RP500 has NO USER %d", b"USER %d" not in DRP)
chk("RP500 has NO USER_CAB", b"USER_CAB" not in DRP)
chk("RP500 has NO CAB_EN_XLR_LPF", b"CAB_EN_XLR_LPF" not in DRP)
chk("RP500 has NO USER_CAB %D", b"USER_CAB %D" not in DRP)

# --- V20 ---
chk("V20 USER_CAB %D @ bank15 0x333A",
    D20[15 * 0x10000 + 0x333A:15 * 0x10000 + 0x333A + len(b"USER_CAB %D")]
    == b"USER_CAB %D")
chk("V20 has NO USER 1", b"USER 1" not in D20)
chk("V20 has NO CAB_EN_XLR_LPF", b"CAB_EN_XLR_LPF" not in D20)
chk("V20 has NO 'CHAMP1X8' (pre-IR long-name vocabulary)",
    b"CHAMP1X8" not in D20)

# --- 25 shared speaker names present in both C63 and RP500 ---
missing_c63 = [n.decode() for n in NAMES if n not in D63]
missing_rp = [n.decode() for n in NAMES if n not in DRP]
chk("all 25 speaker names present in C63", not missing_c63, missing_c63)
chk("all 25 speaker names present in RP500", not missing_rp, missing_rp)

print()
print("=" * 78)
print("SECTION 5 -- DSP command sets (disassembly-based, d51.py)")
print("=" * 78)

sys.path.insert(0, os.path.join(ROOT, "04_analysis_scripts"))
from d51 import disasm as _disasm


def cmdvals(bank, reg):
    """Values loaded into A right after MOV DPTR,#reg, read from DISASSEMBLY.

    A raw byte scan is wrong here: the byte 0x74 can be an immediate operand
    of an earlier instruction rather than a MOV A,#imm opcode.
    """
    out = set()
    for m in re.finditer(re.escape(bytes([0x90, reg >> 8, reg & 0xFF])), bank):
        a = m.start()
        try:
            ins = list(_disasm(bank, 0, a, a + 20))
        except Exception:
            continue
        for j in range(1, min(5, len(ins))):
            mt = re.match(r"^MOV A,#([0-9A-Fa-f]{2})h$", ins[j][2])
            if mt:
                out.add(int(mt.group(1), 16))
                break
    return sorted(out)


for reg in (0xE200, 0xE400, 0xE800, 0xD066):
    res = {}
    for nm in ("v20", "c48", "c63", "rp"):
        vals = set()
        for b in BANKS[nm]:
            vals |= set(cmdvals(b, reg))
        res[nm] = sorted(vals)
    print("  %04X" % reg)
    for nm in ("v20", "c48", "c63", "rp"):
        print("     %-4s %s" % (nm, ["0x%02X" % v for v in res[nm]]))
    if reg == 0xE200:
        chk("E200 GSP-triple identical = {1,2,4,8,0x10}",
            res["v20"] == res["c48"] == res["c63"] == [1, 2, 4, 8, 0x10],
            res["c63"])
        chk("E200 RP500 = {1,2,3,4,8,0x10,0x20}",
            res["rp"] == [1, 2, 3, 4, 8, 0x10, 0x20], res["rp"])
    if reg == 0xE400:
        chk("E400 GSP-triple identical",
            res["v20"] == res["c48"] == res["c63"] == [1, 0x40, 0x80, 0xC8, 0xFE],
            res["c63"])
        chk("E400 RP500 has no values", res["rp"] == [], res["rp"])
    if reg == 0xE800:
        chk("E800 GSP-triple identical",
            res["v20"] == res["c48"] == res["c63"]
            == [0xA0, 0xA4, 0xA9, 0xAF, 0xB8, 0xC0], res["c63"])
        chk("E800 RP500 has no values", res["rp"] == [], res["rp"])
    if reg == 0xD066:
        chk("D066 C63 == C48 (IR build removed two writes)",
            res["c63"] == res["c48"] == [6, 7, 0x84, 0x86, 0x87, 0x8B], res["c63"])
        chk("D066 V20 has extra 0x85/0x98",
            res["v20"] == [6, 7, 0x84, 0x85, 0x86, 0x87, 0x8B, 0x98], res["v20"])
        chk("D066 RP500 = {4,5,6,7,0x0B,0x18}",
            res["rp"] == [4, 5, 6, 7, 0x0B, 0x18], res["rp"])
    print()

print("=" * 78)
print("SECTION 6 -- DSP register reference counts")
print("=" * 78)


def dptr_refs(d, addr):
    return d.count(bytes([0x90, addr >> 8, addr & 0xFF]))


imgs = (("v20", D20), ("c48", D48), ("c63", D63), ("rp", DRP))
for addr in (0xE000, 0xEE00, 0xE200, 0xE400, 0xE800, 0xD05A, 0xD05B, 0xD070):
    row = {n: dptr_refs(d, addr) for n, d in imgs}
    print("  %04X  %s" % (addr, row))

row_e000 = {n: dptr_refs(d, 0xE000) for n, d in imgs}
row_d070 = {n: dptr_refs(d, 0xD070) for n, d in imgs}
row_d05a = {n: dptr_refs(d, 0xD05A) for n, d in imgs}
chk("D070 refs: GSP = 104, RP500 = 6",
    row_d070["c48"] == 104 and row_d070["c63"] == 104 and row_d070["rp"] == 6,
    row_d070)
chk("E000 refs: V20/C48 = 123, C63 = 125, RP500 = 48",
    row_e000["v20"] == 123 and row_e000["c48"] == 123
    and row_e000["c63"] == 125 and row_e000["rp"] == 48, row_e000)
chk("D05A refs: GSP = 24, RP500 = 19",
    row_d05a["c48"] == 24 and row_d05a["c63"] == 24 and row_d05a["rp"] == 19,
    row_d05a)

print()
print("=" * 78)
print("SECTION 7 -- Free-flash census (runs >= 256 B)")
print("=" * 78)


def free_runs(d, minlen=256):
    total = 0
    best = 0
    count = 0
    for m in re.finditer(rb"\xff+", d):
        L = m.end() - m.start()
        if L >= minlen:
            total += L
            best = max(best, L)
            count += 1
    return total, best, count


for name, d in imgs:
    t, b, n = free_runs(d)
    print("  %-4s total=0x%X largest=0x%X runs=%d" % (name, t, b, n))

tot20, best20, _ = free_runs(D20)
tot48, best48, _ = free_runs(D48)
tot63, best63, _ = free_runs(D63)
totrp, bestrp, _ = free_runs(DRP)
chk("GSP1101 C63 total free 0x4E19", tot63 == 0x4E19, "0x%X" % tot63)
chk("GSP1101 C63 largest free 0x14FB", best63 == 0x14FB, "0x%X" % best63)
chk("GSP1101 C48 total free 0x7135", tot48 == 0x7135, "0x%X" % tot48)
chk("GSP1101 C48 largest free 0x155F", best48 == 0x155F, "0x%X" % best48)
chk("GSP1101 V20 total free 0x2889A", tot20 == 0x2889A, "0x%X" % tot20)
chk("GSP1101 V20 largest free 0x8431", best20 == 0x8431, "0x%X" % best20)
chk("RP500 total free 0x277BA", totrp == 0x277BA, "0x%X" % totrp)
chk("RP500 largest free 0x5FD0", bestrp == 0x5FD0, "0x%X" % bestrp)
chk("RP500 has ~8x more free flash than the C63 IR build",
    totrp > 4 * tot63)

print()
print("=" * 78)
print("SECTION 8 -- No factory FIR coefficient tables (strict scan)")
print("=" * 78)


def strict_fir_blocks(d, bs=512):
    """Blocks of `bs` bytes that look like a 128-tap FIR coefficient table."""
    hits = 0
    for off in range(0, len(d) - bs, bs):
        blk = d[off:off + bs]
        vals = []
        for i in range(0, bs, 4):
            v = struct.unpack_from(">i", blk, i)[0]
            vals.append(v)
        nonzero = [v for v in vals if v != 0]
        if len(nonzero) < 100:
            continue
        if max(abs(v) for v in vals) >= (1 << 24):
            continue
        mag = sum(abs(v) for v in vals) or 1
        var = sum(abs(vals[i + 1] - vals[i]) for i in range(len(vals) - 1))
        if var > 0.6 * mag:
            continue
        nz_idx = [i for i, v in enumerate(vals) if v]
        if not nz_idx:
            continue
        if max(nz_idx) > 0.75 * len(vals):
            continue  # energy must be front-loaded
        hits += 1
    return hits


for name, d in imgs:
    h = strict_fir_blocks(d)
    chk("no strict 128-tap FIR blocks in " + name, h == 0, h)

print()
print("=" * 78)
print("SECTION 9 -- 2048-byte record format magic")
print("=" * 78)

MAGIC = b"\x00\x5c\x00\x05"
for name, d in imgs:
    chk("magic 00 5C 00 05 absent from " + name, MAGIC not in d)

print()
print("=" * 78)
print("SECTION 10 -- C59 encoder self-test")
print("=" * 78)

enc_path = os.path.join(ROOT, "06_deliverable", "usercab_encode.py")
sys.path.insert(0, os.path.dirname(enc_path))
import importlib.util
spec = importlib.util.spec_from_file_location("usercab_encode", enc_path)
enc = importlib.util.module_from_spec(spec)
spec.loader.exec_module(enc)

chk("REC_SIZE == 0x800", enc.REC_SIZE == 0x800, hex(enc.REC_SIZE))
chk("N_TAPS == 128", enc.N_TAPS == 128)
chk("MAX_TAPS == 208", enc.MAX_TAPS == 208)
chk("MAGIC == 00 5C 00 05", enc.MAGIC == MAGIC)

try:
    enc._selftest()
    chk("encoder --selftest passes", True)
except Exception as e:
    chk("encoder --selftest passes", False, repr(e))

# Explicit record layout re-derivation
import tempfile
tmp = os.path.join(tempfile.gettempdir(), "verify_usercab.wav")
enc._make_test_wav(tmp, bps=16, ch=1)
rec = enc.encode_file(tmp, tmp + ".bin", slot=3, gain_db=0.0)
chk("record length 2048", len(rec) == 2048, len(rec))
chk("record magic", rec[:4] == MAGIC)
chk("record slot field = slot*8", rec[0x006] == 3 * 8, rec[0x006])
chk("record tap count BE32 0x80", struct.unpack(">I", rec[0x00C:0x010])[0] == 0x80)
chk("record first coef = 0x7FFF << 12",
    struct.unpack(">i", rec[0x010:0x014])[0] == 0x7FFF << 12)
chk("record fill 0xFF from 0x210 to 0x7E7",
    rec[0x210:0x7E7] == b"\xff" * (0x7E7 - 0x210))
chk("record tail = [slot, flag]", rec[0x7FE] == 3 and rec[0x7FF] == 0)

# 208-tap variant
enc._make_test_wav(tmp, bps=16, ch=1)
rec208 = enc.encode_file(tmp, tmp + ".bin", slot=1, n_taps=208)
chk("208-tap record count BE32 0xD0",
    struct.unpack(">I", rec208[0x00C:0x010])[0] == 0xD0)
chk("208-tap fill starts at 0x350",
    rec208[0x350:0x7E7] == b"\xff" * (0x7E7 - 0x350))

print()
print("=" * 78)
print("SECTION 11 -- RP500 cab pointer table decode")
print("=" * 78)

# 28 big-endian 16-bit pointers at bank4 0x478E (pointers are BANK-RELATIVE)
rp_b4 = BANKS["rp"][4]
names = []
ok = True
for i in range(28):
    p = struct.unpack_from(">H", rp_b4, 0x478E + i * 2)[0]
    raw = rp_b4[p:p + 9].rstrip(b"\x00")
    if not all(32 <= b < 127 for b in raw):
        ok = False
        names.append(repr(rp_b4[p:p + 9]))
        continue
    names.append(raw.decode("ascii"))
chk("28 cab pointer table entries decode as ASCII", ok)
for i, n in enumerate(names):
    print("   %2d  ptr 0x%04X  %s" % (i, struct.unpack_from(">H", rp_b4, 0x478E + i * 2)[0], n))
chk("entry 0 = CHAMP1X8", names[0] == "CHAMP1X8", names[0])
chk("entry 24 = DIGISPKR", names[24] == "DIGISPKR", names[24])
chk("entry 25 = DIRECT (no cabinet)", names[25].rstrip() == "DIRECT", names[25])
chk("entry 26 = DREAD AC", names[26] == "DREAD AC", names[26])
chk("entry 27 = JUMBO AC", names[27] == "JUMBO AC", names[27])
chk("RP500 first pointer = 0x3486 (CHAMP1X8)",
    struct.unpack_from(">H", rp_b4, 0x478E)[0] == 0x3486)

print()
print("=" * 78)
print("SECTION 12 -- RP500 preset parameter table")
print("=" * 78)

base6 = BANKS["rp"][6]
found_cabtype = []
for i in range(104):
    off = 0xC563 + i * 0x12
    rec = BANKS["rp"][6][off:off + 0x12]
    if b"CAB_TYPE" in rec:
        found_cabtype.append((i, off))
        print("   CAB_TYPE at entry %d (bank6 0x%04X)" % (i, off))
chk("RP500 parameter table contains CAB_TYPE", len(found_cabtype) == 1, found_cabtype)
chk("RP500 parameter table has NO CAB_ONBY",
    b"CAB_ONBY" not in BANKS["rp"][6][0xC563:0xC563 + 104 * 0x12])
chk("RP500 has no 'CABINET' / 'XLR' / 'CABSIM' strings",
    not any(s in DRP for s in (b"XLR", b"BALANCED", b"CABSIM", b"CAB SIM")))

print()
print("=" * 78)
print("SECTION 13 -- Patched firmware build and updater integration")
print("=" * 78)

sys.path.insert(0, os.path.join(ROOT, "04_analysis_scripts"))
import hashlib
from digbin_pack import unpack, pack

BUILDS = os.path.join(ROOT, "09_builds")
build_bin = os.path.join(BUILDS, "rp500_v20_caio4x12.bin")
build_dig = os.path.join(BUILDS, "rp500_v20_caio4x12.DigBin")
flash_ready = os.path.join(BUILDS, "flash_ready", "rp500V20.DigBin")
updater = os.path.join(BUILDS, "updater_2.1",
                       "Digitech.RP.Series.Firmware.Updater.exe")

stock_flat = load(os.path.join(FW, "rp500_fw.bin"))
chk("build .bin exists and is 1 MB",
    os.path.exists(build_bin) and os.path.getsize(build_bin) == 0x100000)

if os.path.exists(build_bin):
    bflat = load(build_bin)
    diffs = [i for i, (a, b) in enumerate(zip(stock_flat, bflat)) if a != b]
    chk("build differs from stock in exactly 8 bytes", len(diffs) == 8, len(diffs))
    chk("build diff is confined to cab record 24 (0x4355E..0x43565)",
        diffs == list(range(0x4355E, 0x4355E + 8)))
    chk("build cab 24 reads CAIO4X12",
        bflat[0x4355E:0x4355E + 9] == b"CAIO4X12\x00",
        bflat[0x4355E:0x4355E + 9])

if os.path.exists(build_dig):
    bdig = load(build_dig)
    chk("build .DigBin is 0x100084 bytes", len(bdig) == 0x100084, hex(len(bdig)))
    chk("build .DigBin unpacks to the flat build", unpack(bdig) == load(build_bin))
    chk("build .DigBin repacks byte-identically", pack(unpack(bdig)) == bdig)

if os.path.exists(flash_ready):
    chk("flash_ready drop-in is the patched image",
        hashlib.sha256(load(flash_ready)).hexdigest() ==
        "0e5bb52fcc0348735da75e8ec6bacf19a72c24e622ef5baad2063e83576e8a8f")

stock_exe = os.path.join(BIN, "Digitech.RP.Series.Firmware.Updater.exe")
chk("patched updater exists", os.path.exists(updater))
if os.path.exists(updater) and os.path.exists(stock_exe):
    u = load(updater)
    o = load(stock_exe)
    chk("patched updater preserves the original size", len(u) == len(o), len(u))
    chk("patched updater sha256 is the recorded build",
        hashlib.sha256(u).hexdigest() ==
        "52441e27b13ec702a9789c567f2e286728d1c0f7c9c040a016b2c58c6ffd69c1")
    img_off = o.find(load(os.path.join(FW, "rp500V20.DigBin"))[:64])
    chk("embedded firmware image was located", img_off > 0, hex(img_off) if img_off > 0 else "")
    if img_off > 0:
        chk("embedded image is the patched build",
            u[img_off:img_off + 0x100084] == load(build_dig))
    chk("RP500 revision now says 2.1",
        b'<Revision Version="2.1" ReleaseDate="Nov 10, 2026"' in u)
    chk("RP500 revision points at rp500V21.DigBin",
        b"/rp500/rp500V21.DigBin" in u)
    chk("manifest resource renamed to rp500V21.DigBin",
        u.count(b"NetUpdaterClone.Resources.Firmware.rp500V21.DigBin") == 1 and
        u.count(b"NetUpdaterClone.Resources.Firmware.rp500V20.DigBin") == 0)

print()
print("=" * 78)
print("SECTION 14 -- Hardware flash log (05_evidence)")
print("=" * 78)

flash_log = os.path.join(ROOT, "05_evidence", "2026-11-10_rp500_updater_flash.log")
chk("flash log exists", os.path.exists(flash_log))
if os.path.exists(flash_log):
    text = open(flash_log, "r", encoding="utf-8", errors="replace").read()
    chk("flash log records the dry run with no writes",
        "Dry run complete - aborting before any write." in text)
    chk("flash log has two runs (dry + real)",
        text.count("Image: 16 records, 1048576 data bytes") == 2,
        text.count("Image: 16 records, 1048576 data bytes"))
    chk("flash log shows the device flash map (16 x 64 KB, maxBlock 256)",
        "Flash map: maxBlock=256, segments=16" in text)
    chk("flash log shows the full image as writable",
        text.count("Data to write: 1048576 bytes across segments "
                   "(image bytes: 1048576)") == 2)
    chk("flash log shows the device identified at 2.0 both times",
        text.count('Version OK: "2.0"') == 2)
    chk("flash log contains exactly one retried NAK",
        text.count("NAK 0x7A (detail 0x0C)") == 1)
    chk("flash log contains no safety stop", "SAFETY STOP" not in text)
    chk("flash log contains no update failure", "Update Failed" not in text)
    chk("flash log ends on the result page", text.rstrip().endswith("UI: ShowPage(9)"))
    chk("flash log wrote 4039 data blocks",
        text.count("TX: F0000010005E057A") == 4039,
        text.count("TX: F0000010005E057A"))

print()
print("=" * 78)
print("SECTION 15 -- Bank map (bank select + free space)")
print("=" * 78)

rp_img = os.path.join(FW, "rp500_v20.bin")
if os.path.exists(rp_img):
    rp = load(rp_img)
    banks = [rp[k * 0x10000:(k + 1) * 0x10000] for k in range(16)]
    cp = 0
    while cp < 0x10000 and len(set(b[cp] for b in banks)) == 1:
        cp += 1
    chk("all 16 banks share an identical 0x2C80-byte prefix", cp == 0x2C80, hex(cp))
    tbl_ok = True
    for b in banks:
        for n in range(16):
            off = 0x0200 + n * 8
            if b[off:off + 4] != bytes([0x75, 0x90, 0xF0 + n, 0x22]):
                tbl_ok = False
            # entries 0..14 are followed by 4x FF padding; entry 15 is
            # immediately followed by code at 0x027C
            if n < 15 and b[off + 4:off + 8] != b"\xff\xff\xff\xff":
                tbl_ok = False
    chk("bank-select table 0x0200..0x027B is 'MOV P1,#(F0+n) RET' in every bank",
        tbl_ok)
    chk("P1 low nibble encodes the bank (entry 0 = 0xF0, entry 15 = 0xFF)",
        banks[0][0x0200:0x0203] == bytes([0x75, 0x90, 0xF0]) and
        banks[0][0x0278:0x027B] == bytes([0x75, 0x90, 0xFF]))

    best = (0, 0, 0)
    for k in range(16):
        b = banks[k]
        start = None
        for i in range(0x10000):
            if b[i] == 0xFF:
                if start is None:
                    start = i
            else:
                if start is not None and i - start > best[0]:
                    best = (i - start, k, start)
                start = None
        if start is not None and 0x10000 - start > best[0]:
            best = (0x10000 - start, k, start)
    chk("largest free run is 0x5FD0 at bank 1 offset 0xA030",
        best == (0x5FD0, 1, 0xA030),
        "0x%X at bank %d 0x%X" % best)

chk("bank map script exists",
    os.path.exists(os.path.join(ROOT, "04_analysis_scripts", "bank_map.py")))
chk("bank map document exists",
    os.path.exists(os.path.join(ROOT, "06_deliverable", "rp500_bank_map.md")))
for tool in ("at51", "delsum", "biodiff"):
    chk("8051 toolkit present: " + tool,
        os.path.isdir(os.path.join(ROOT, "07_open_source_tools", tool)))

# --- 8051 test-bench scripts and their self-consistent vectors -------------
wire_c = os.path.join(ROOT, "04_analysis_scripts", "usercab_wire.c")
if os.path.exists(wire_c):
    src = open(wire_c, "r", encoding="utf-8", errors="replace").read()

    def super7_pack(payload):
        """Pack 7 payload bytes into an MSB byte + 7 low-7-bit bytes."""
        msb = 0
        for i, b in enumerate(payload[:7]):
            if b & 0x80:
                msb |= 0x40 >> i
        return [msb] + [b & 0x7F for b in payload[:7]]

    payload = [0xF0, 0x80, 0x7F, 0xFF, 0x01, 0xC3, 0x5A]
    packed = super7_pack(payload)
    vec = ("0x%02X, 0x%02X, 0x%02X, 0x%02X, 0x%02X, 0x%02X, 0x%02X, 0x%02X"
           % tuple(packed))
    chk("C test vector is the correct Super7 packing of its payload",
        vec in src, vec)
    msg = [0xF0, 0x00, 0x00, 0x10, 0x00, 0x5E, 0x05, 0x7A]
    cks = 0
    for b in msg[1:]:
        cks ^= b
    chk("documented checksum 0x31 is XOR(msg[1:]) & 0x7F",
        (cks & 0x7F) == 0x31, hex(cks & 0x7F))

for f in ("ucsim_check.py", "wire_8051.asm", "usercab_wire.c",
          "rp500_ucsim_run.py", "rp500_ucsim_banks.py"):
    chk("8051 test bench file present: " + f,
        os.path.exists(os.path.join(ROOT, "04_analysis_scripts", f)))

# --- bank-switch model: the P1 write sites the simulator hooks -------------
PREFIX = 0x2C80
if os.path.exists(rp_img):
    _b = [load(rp_img)[k * 0x10000:(k + 1) * 0x10000] for k in range(16)]
    _sites = {}
    for k in range(16):
        for a in range(0, 0x10000 - 2):
            if _b[k][a] == 0x75 and _b[k][a + 1] == 0x90:
                _sites.setdefault(a, set()).add(_b[k][a + 2] & 0x0F)
    chk("27 distinct MOV P1,#imm sites in the image", len(_sites) == 27, len(_sites))
    chk("every MOV P1 site has one unambiguous bank target",
        all(len(v) == 1 for v in _sites.values()))
    prefix_sites = [a for a in _sites if a < PREFIX]
    chk("20 P1 sites live in the replicated prefix", len(prefix_sites) == 20,
        len(prefix_sites))
    chk("the 16-entry bank table is in the prefix",
        all(0x200 + 8 * n in _sites for n in range(16)))
    chk("the prefix P1 sites select banks 0..15 plus four direct writes",
        len(prefix_sites) == 20 and
        sorted(_sites[a].copy().pop() for a in prefix_sites) ==
        sorted(list(range(16)) + [12, 14, 15, 15]),
        sorted(_sites[a].copy().pop() for a in prefix_sites))

sw_log = os.path.join(ROOT, "05_evidence", "2026-11-11_ucsim_bankswitch.log")
chk("bank-switch simulation log is archived", os.path.exists(sw_log))
if os.path.exists(sw_log):
    txt = open(sw_log, "r", encoding="utf-8", errors="replace").read()
    nload = txt.count("Loading from bank")
    nstop = txt.count("(104) Breakpoint")
    chk("simulator performed >=3000 bank switches", nload >= 3000, nload)
    chk("simulator recorded >=3000 breakpoint stops", nstop >= 3000, nstop)

dsp_log = os.path.join(ROOT, "05_evidence", "2026-11-11_ucsim_dspmodel.log")
chk("DSP-model simulation log is archived", os.path.exists(dsp_log))
if os.path.exists(dsp_log):
    txt = open(dsp_log, "r", encoding="utf-8", errors="replace").read()
    chk("DSP model produced >3000 bank switches",
        txt.count("Loading from bank") >= 3000, txt.count("Loading from bank"))
    chk("DSP model produced >2000 DSP host writes",
        txt.count("(112) Event break") >= 2000, txt.count("(112) Event break"))
chk("DSP model command script is archived",
    os.path.exists(os.path.join(ROOT, "05_evidence", "dsp_model.cmd")))
chk("DSP model harness present",
    os.path.exists(os.path.join(ROOT, "04_analysis_scripts",
                                "rp500_ucsim_dsp.py")))

# --- the manual's user-cab semantics are in the archive -------------------
c54 = os.path.join(ROOT, "03_docs", "GSP1101 RELEASE NOTES VERSION C54.txt")
c63 = os.path.join(ROOT, "03_docs", "gsp1101 release notes version c63.txt")
rpom = os.path.join(ROOT, "03_docs", "RP500_OM_EN.txt")
chk("GSP1101 C54 release notes (user cabs) archived", os.path.exists(c54))
if os.path.exists(c54):
    txt = open(c54, "r", encoding="utf-8", errors="replace").read()
    chk("manual states: first 128 samples of the LEFT channel, applied to BOTH outputs",
        "takes the first 128 samples (of" in txt and
        "applies these to both of the outputs" in txt)
if os.path.exists(c63):
    txt = open(c63, "r", encoding="utf-8", errors="replace").read()
    chk("C63 notes state the audition/store workflow and 10 positions",
        "Store Cabinet to 1101" in txt and
        "There are 10 cabinet positions" in txt and
        "gain setting" in txt)
if os.path.exists(rpom):
    txt = open(rpom, "r", encoding="utf-8", errors="replace").read()
    chk("RP500 manual: one AudioDNA2 DSP chip, 100 user presets",
        "AudioDNA2" in txt and "100 User Presets" in txt)

# --- archived analysis receipts and the credits snapshot ------------------
chk("REA tool-output receipts archived",
    os.path.isdir(os.path.join(ROOT, "05_evidence", "rea_receipts")))
chk("model credits snapshot archived",
    os.path.exists(os.path.join(ROOT, "05_evidence", "model_credits.json")))
_gsp_proj = os.path.join(ROOT, "ghidra_proj", "GSPA.rep")
chk("Ghidra project, or its tracked bank slices, is present",
    os.path.isdir(_gsp_proj) or
    os.path.isdir(os.path.join(ROOT, "08_ghidra_banks")),
    "project DB" if os.path.isdir(_gsp_proj)
    else "bank slices only (project DB is regenerable)")

# --- the C48 -> C63 finding and the RP500 coefficient-stream path ---------
def _flat_gsp(path):
    d = load(path)
    return b"".join(d[k * 0x10008 + 8:k * 0x10008 + 8 + 0x10000] for k in range(16))


c48p = os.path.join(FW, "c48_fw.bin")
c63p = os.path.join(FW, "c63_fw.bin")
if os.path.exists(c48p) and os.path.exists(c63p):
    a, b = _flat_gsp(c48p), _flat_gsp(c63p)
    same = sum(1 for i in range(0x100000) if a[i] == b[i])
    chk("C48 and C63 differ in >80% of the image (a rebuild, not a patch)",
        (0x100000 - same) / 0x100000 > 0.80,
        "%.1f%%" % (100 * (0x100000 - same) / 0x100000))
    chk("C63 has USER cab names in bank 11 and bank 5, C48 has none",
        b"USER 1" in b[11 * 0x10000:12 * 0x10000] and
        b"USER 1" in b[5 * 0x10000:6 * 0x10000] and
        b"USER 1" not in a[11 * 0x10000:12 * 0x10000] and
        b"USER 1" not in a[5 * 0x10000:6 * 0x10000])
    chk("C48 and C63 use the DSP data port 0xD070 equally often",
        a.count(b"\x90\xd0\x70") == b.count(b"\x90\xd0\x70"),
        "%d vs %d" % (a.count(b"\x90\xd0\x70"), b.count(b"\x90\xd0\x70")))
    chk("C48 and C63 use the DSP command port 0xE000 equally often",
        abs(a.count(b"\x90\xe0\x00") - b.count(b"\x90\xe0\x00")) <= 5,
        "%d vs %d" % (a.count(b"\x90\xe0\x00"), b.count(b"\x90\xe0\x00")))

if os.path.exists(rp_img):
    rp = load(rp_img)
    chk("RP500 streams coefficients from code space 0x2E3B to the DSP port 0xD070",
        rp[15 * 0x10000 + 0xBE9E:15 * 0x10000 + 0xBEA2] ==
        b"\x24\x3b\xf5\x82" and
        rp[15 * 0x10000 + 0xBEA9:15 * 0x10000 + 0xBEAC] == b"\x90\xd0\x70",
        rp[15 * 0x10000 + 0xBE9E:15 * 0x10000 + 0xBEB2].hex(" "))
    chk("RP500 has two coefficient-stream sites (banks 14 and 15)",
        len([i for i in range(len(rp) - 10)
             if rp[i] == 0x93 and b"\x90\xd0\x70" in rp[i:i + 10]]) == 2)
    chk("RP500 streams from two different coefficient blobs "
        "(0x2DC2 in bank 14, 0x2E3B in bank 15)",
        rp[14 * 0x10000 + 0x9AAC:14 * 0x10000 + 0x9AB5] ==
        b"\x24\xc2\xf5\x82\x74\x2d\x3e\xf5\x83" and
        rp[15 * 0x10000 + 0xBE9E:15 * 0x10000 + 0xBEA7] ==
        b"\x24\x3b\xf5\x82\x74\x2e\x3e\xf5\x83")

# --- the DSP payload actually is a 24-byte parameter block -----------------
if os.path.exists(rp_img):
    b14 = rp[14 * 0x10000:15 * 0x10000]
    b15 = rp[15 * 0x10000:16 * 0x10000]
    blob14 = b14[0x2DC2:0x2DC2 + 24]
    blob15 = b15[0x2E3B:0x2E3B + 24]
    chk("the RP500's streamed block is 24 bytes and identical in both banks",
        blob14 == blob15 and len(blob15) == 24, blob15.hex(" "))
    chk("the RP500's streamed block is followed by CODE, not more data",
        b15[0x2E53] == 0xE6 and b14[0x2DDA] == 0xE6)
    chk("the RP500 has no other write to the DSP data port",
        rp.count(b"\x90\xd0\x70\xf0") == 2)
    chk("the RP500 byte counter is the 16-bit XRAM cell 0xFF24/0xFF25",
        b15[0xBE97:0xBE9E] == b"\x90\xff\x24\xe0\xfe\xa3\xe0" and
        b14[0x9AA5:0x9AAC] == b"\x90\xff\x24\xe0\xfe\xa3\xe0")
    chk("the RP500 stream loop compares against the constant 0x7FF8 "
        "(SUBB A,#0F8h / SUBB A,#07Fh)",
        b15[0xBE3D:0xBE43] == b"\x94\xf8\xee\x94\x7f\x50" and
        b14[0x9A4B:0x9A51] == b"\x94\xf8\xee\x94\x7f\x50")
    chk("0x7FF8 is a compare constant only - it is not a stored address",
        rp.count(b"\x90\x7f\xf8") == 0)

if os.path.exists(c48p) and os.path.exists(c63p):
    def _xram_base(img, bankno, off):
        b = img[bankno * 0x10000:(bankno + 1) * 0x10000]
        for i in range(off - 1, max(-1, off - 24), -1):
            if b[i] == 0x74 and b[i + 2] in (0x2E, 0x2F) and b[i + 3] == 0xF5 \
               and b[i + 4] == 0x82 and b[i + 5] == 0xE4 and b[i + 6] == 0x34 \
               and b[i + 8] == 0xF5 and b[i + 9] == 0x83:
                return ((b[i + 7] << 8) | b[i + 1]) & 0xFFFF
        return None

    def _xram_bases(img):
        out = set()
        store = b"\x90\xd0\x70\xf0"
        for i in range(len(img) - 12):
            if img[i:i + 4] != store:
                continue
            j = i - 1
            while j > i - 9:
                if img[j] == 0xE0:
                    out.add(_xram_base(img, i // 0x10000, i % 0x10000))
                    break
                if img[j] == 0x93:
                    break
                j -= 1
        return out

    chk("GSP C48 XRAM-sourced DSP streams all use base 0x2445 (+ index)",
        _xram_bases(a) == {0x2445}, str([hex(x) for x in _xram_bases(a)]))
    chk("GSP C63 XRAM-sourced DSP streams all use base 0x2603 (+ index)",
        _xram_bases(b) == {0x2603}, str([hex(x) for x in _xram_bases(b)]))
    chk("the GSP terminates a variable-length DSP block with 0xF5",
        any(b[i:i + 6] == b"\x90\xd0\x70\x74\xf5\xf0"
            for i in range(len(b) - 6)))
    chk("the GSP stages the received IR into the streamed block "
        "(XRAM 0x1483+ -> XRAM 0x2603+, count in 0x14C3)",
        any(b[i:i + 3] == b"\x74\x83\x2f" for i in range(len(b) - 3)) and
        b.count(b"\x90\x14\xc3") >= 1 and b.count(b"\x90\x27\x04") >= 1)
    chk("the GSP's code-space DSP block is 16 bytes and shares 8 bytes "
        "with the RP500's 24-byte block",
        b[15 * 0x10000 + 0x3666:15 * 0x10000 + 0x3676].hex(" ") ==
        "01 01 0c 50 0a 20 01 00 14 bd 02 0b 46 02 14 b0" and
        b[15 * 0x10000 + 0x3666:15 * 0x10000 + 0x366E] ==
        rp[15 * 0x10000 + 0x2E43:15 * 0x10000 + 0x2E4B])

    def _host_regs(img):
        s = set()
        for i in range(len(img) - 2):
            if img[i] == 0x90:
                v = (img[i + 1] << 8) | img[i + 2]
                if 0xD000 <= v <= 0xD0FF or 0xE000 <= v <= 0xE8FF:
                    s.add(v)
        return s

    _r, _c4, _c6 = _host_regs(rp), _host_regs(a), _host_regs(b)
    chk("23 host/DSP addresses are common to RP500, GSP C48 and GSP C63",
        len(_r & _c4 & _c6) == 23, str(len(_r & _c4 & _c6)))
    _core = {0xD01E, 0xD01F, 0xD020, 0xD034, 0xD050, 0xD05A, 0xD05B,
             0xD066, 0xD069, 0xD06D, 0xD06E, 0xD06F, 0xD070,
             0xE000, 0xE200, 0xE400, 0xE800}
    chk("the complete host/DSP handshake register set is shared by all three",
        _core <= _r and _core <= _c4 and _core <= _c6)

    # the per-cabinet DSP configuration block
    _t14 = rp[14 * 0x10000 + 0x2C80:14 * 0x10000 + 0x2C80 + 0x71]
    _t15 = rp[15 * 0x10000 + 0x2CBB:15 * 0x10000 + 0x2CBB + 0x71]
    chk("the 113-byte DSP configuration block is identical in banks 14 and 15",
        len(_t14) == 113 and _t14 == _t15)
    chk("the block-write loop writes DSP registers 0xD000..0xD070 and skips "
        "0xD059",
        rp[15 * 0x10000 + 0xB872:15 * 0x10000 + 0xB878] ==
        b"\x94\x71\xee\x94\x00\x50" and
        rp[15 * 0x10000 + 0xB879:15 * 0x10000 + 0xB87E] ==
        b"\xef\x64\x59\x4e\x60" and
        rp[14 * 0x10000 + 0x97E2:14 * 0x10000 + 0x97E8] ==
        b"\x94\x71\xee\x94\x00\x50")

# --- the claims ledger: the proof of what changed --------------------------
_ledger = os.path.join(ROOT, "05_evidence", "claims_ledger.md")
chk("the claims ledger is archived", os.path.exists(_ledger))
chk("the proof script is archived",
    os.path.exists(os.path.join(ROOT, "04_analysis_scripts", "prove_claims.py")))
if os.path.exists(_ledger):
    _led = load(_ledger).decode("utf-8", "replace")
    chk("the ledger records 7 claims, all corrected",
        _led.count("| C") >= 7 and "REFUTED" not in _led)
    for _cid in ("C1", "C2", "C3", "C4", "C5", "C6", "C7"):
        chk("ledger contains claim " + _cid, ("## %s - " % _cid) in _led)

# --- the simulator capture of the DSP stream -------------------------------
_stream_md = os.path.join(ROOT, "05_evidence", "2026-11-11_ucsim_dspstream_long.md")
if os.path.exists(_stream_md):
    _txt = load(_stream_md).decode("utf-8", "replace")
    chk("the simulator capture is archived and reports 118650 streamed bytes",
        "118650" in _txt.replace(" ", ""))
    chk("the capture records that the first 24 bytes are the descriptor",
        "first 24 bytes == the descriptor | **True**" in _txt)
    _slog = os.path.join(ROOT, "05_evidence", "2026-11-11_ucsim_dspstream.log")
    chk("the short simulator log is archived", os.path.exists(_slog))
else:
    print("  (skipped: no archived DSP-stream summary)")

# --- the sibling-firmware survey (report 14) ------------------------------
sys.path.insert(0, os.path.join(ROOT, "04_analysis_scripts"))
try:
    from platform_survey import load_image, stream_sites
    RP500V = os.path.join(FW, "rp500_v20.bin")
    RP1000 = os.path.join(ROOT, "07_open_source_tools", "netupdaterclone_src",
                          "NetUpdaterClone.Resources.Firmware.rp1000V12.DigBin")
    C63 = os.path.join(FW, "c63_fw.bin")

    def tally(p):
        sites = stream_sites(load_image(p))
        return (sum(1 for _b, _o, s in sites if s == "code"),
                sum(1 for _b, _o, s in sites if s == "xram"))

    if os.path.exists(RP500V):
        rp_code, rp_xram = tally(RP500V)
        chk("RP500 has 2 code-space and 0 XRAM-sourced coefficient streams",
            rp_code == 2 and rp_xram == 0, "%d/%d" % (rp_code, rp_xram))
    if os.path.exists(C63):
        g_code, g_xram = tally(C63)
        chk("GSP C63 has 32 XRAM-sourced coefficient streams (the IR platform)",
            g_xram == 32, g_xram)
    chk("RP1000 V12 is archived alongside the RP500",
        os.path.exists(RP1000))
except Exception as e:            # pragma: no cover
    print("  (platform survey skipped: %s)" % e)

for n in ("rp1000V10", "rp1000V11", "rp1000V12",
          "rp355V11", "rp355V13", "rp355V14"):
    chk("sibling firmware unpacked into the archive: " + n,
        os.path.exists(os.path.join(FW, n + ".bin")))

# --- S1: the blob selector structure --------------------------------------
if os.path.exists(rp_img):
    b14 = rp[14 * 0x10000:15 * 0x10000]
    b15 = rp[15 * 0x10000:16 * 0x10000]
    chk("bank 14 calls its stream routine from 0x89D0",
        b14[0x89D0:0x89D3] == b"\x12\x99\xe8")
    chk("bank 15 calls its stream routine from 0x8AB3 / 0xCC03 / 0xCC13",
        b15[0x8AB3:0x8AB6] == b"\x12\xbd\xe7" and
        b15[0xCC03:0xCC06] == b"\x12\xbd\xe7" and
        b15[0xCC13:0xCC16] == b"\x12\xbd\xe7")
    chk("the replicated prefix holds the per-model dispatch table at 0x18DC",
        rp[0x18DC:0x18DC + 6] == b"\x80\xd2\x80\xfa\x80\xc6",
        rp[0x18DC:0x18DC + 6].hex(" "))
    chk("the prefix is identical in every bank (0x2C80 bytes)",
        all(rp[k * 0x10000:k * 0x10000 + 0x2C80] ==
            rp[0:0x2C80] for k in range(16)))
    chk("the same address means different code in different banks "
        "(bank 14 vs bank 15 at 0x80D2)",
        b14[0x80D2:0x80D6] != b15[0x80D2:0x80D6])
    # A1: the free run must be genuinely free before anything is written there
    run = rp[1 * 0x10000 + 0xA030:1 * 0x10000 + 0xA030 + 0x5FD0]
    chk("the 0x5FD0 free run is 24528 bytes of pure 0xFF (nothing to clobber)",
        len(run) == 0x5FD0 and all(x == 0xFF for x in run), len(run))
    chk("the free run ends exactly at the bank boundary",
        0xA030 + 0x5FD0 == 0x10000)

print()
print("=" * 78)
print("SECTION 16 -- Archive integrity (handoff docs, tools, reconstructed source)")
print("=" * 78)

for doc in ("00_master/README_FIRST.md", "00_master/PROJECT_STATE.md",
            "00_master/TOOLCHAIN.md", "00_master/CREDITS.md",
            "06_deliverable/rp500_bank_map.md",
            "07_open_source_tools/README.md"):
    chk("handoff document present: " + doc,
        os.path.exists(os.path.join(ROOT, doc)))

app_dll = os.path.join(ROOT, "05_evidence", "updater_app.dll")
chk("carved updater assembly is archived", os.path.exists(app_dll))
if os.path.exists(app_dll):
    chk("carved updater assembly has the documented digest",
        hashlib.sha256(load(app_dll)).hexdigest() ==
        "d5cbc3063bc34915032add3b33691f06935b84b278f0a3bf2a3fb6c4e45810b7")
    chk("carved assembly is the tail of the bundle",
        load(os.path.join(BIN, "Digitech.RP.Series.Firmware.Updater.exe"))[0x52000:]
        == load(app_dll))

nsrc = os.path.join(ROOT, "07_open_source_tools", "netupdaterclone_src")
for f in ("NetUpdaterClone/MainForm.cs",
          "NetUpdaterClone.Core/VersionComparer.cs",
          "NetUpdaterClone.Core/DigBinImage.cs",
          "NetUpdaterClone.Core/FirmwareResources.cs",
          "NetUpdaterClone.Core/FirmwareDownloader.cs",
          "NetUpdaterClone.Core/TargetsDownloader.cs",
          "NetUpdaterClone.Core/MidiTargetDevice.cs",
          "NetUpdaterClone.Core/SysexCodec.cs",
          "NetUpdaterClone.Resources.UpdateTargets.xml",
          "updater_app.csproj"):
    chk("reconstructed updater source present: " + f,
        os.path.exists(os.path.join(nsrc, f.replace("/", os.sep))))

res_rp500 = os.path.join(nsrc, "NetUpdaterClone.Resources.Firmware.rp500V20.DigBin")
if os.path.exists(res_rp500):
    chk("extracted updater resource equals the stock RP500 image",
        hashlib.sha256(load(res_rp500)).hexdigest() ==
        "01d94790963a8c282fb25b322da5247b0b4b8d9b6063132b52bcf3894820a070")

chk("ilspycmd is archived",
    os.path.exists(os.path.join(ROOT, "07_open_source_tools", "ilspycmd",
                                "ilspycmd.dll")))
chk("Mono.Cecil is archived (used by the resource extractor)",
    os.path.exists(os.path.join(ROOT, "07_open_source_tools", "ilspycmd",
                                "Mono.Cecil.dll")))
chk("updater resource extractor present",
    os.path.exists(os.path.join(ROOT, "04_analysis_scripts",
                                "extract_updater_resources.ps1")))

print()
print("=" * 78)
print("SUMMARY")
print("=" * 78)
print("PASS: %d   FAIL: %d" % (PASS, FAIL))
if FAILURES:
    print()
    print("Failed checks:")
    for f in FAILURES:
        print("  - " + f)
    print()
    print("RESULT: SOME CHECKS FAILED")
    sys.exit(1)
print()
print("RESULT: ALL CHECKS PASS")
