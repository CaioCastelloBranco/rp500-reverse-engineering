#!/usr/bin/env python3
"""Enumerate the RP500 far-call API.

Every bank contains the same table of thunks:

    MOV DPTR,#target
    LJMP 0x0399

`0x0399` is a cross-bank trampoline: it pushes the **caller's** bank-select stub
(0x0200 + bank*8) as the return address, selects bank 15, and returns through
DPTR. So the thunk target always executes in **bank 15**, and RET lands on the
caller's stub, which switches back and returns to the caller.

Consequence: the 95 distinct targets are the platform's far-call API, i.e. the
service-bank entry points. They are reached only from other banks, so a per-bank
sweep of bank 15 never sees them as call targets.

Usage:
    python far_call_targets.py [--image rp500_v20.bin] [--emit-seeds out.txt]
                               [--inventory inventory.tsv]
"""
import argparse
import collections
import os
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
BANK = 0x10000
TRAMPOLINE = 0x0399


def scan(raw, nbanks):
    """Return {bank: [(thunk_offset, target), ...]}."""
    pat = bytes([0x02, TRAMPOLINE >> 8, TRAMPOLINE & 0xFF])
    out = collections.defaultdict(list)
    for k in range(nbanks):
        b = raw[k * BANK:(k + 1) * BANK]
        for j in range(3, len(b) - 2):
            if b[j:j + 3] == pat and b[j - 3] == 0x90:
                out[k].append((j - 3, (b[j - 2] << 8) | b[j - 1]))
    return out


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--image", default="rp500_v20.bin")
    ap.add_argument("--emit-seeds")
    ap.add_argument("--inventory")
    ap.add_argument("--classify-out",
                    help="write a TSV of the 95 targets with their DSP/port access")
    args = ap.parse_args()

    path = args.image if os.path.isabs(args.image) else os.path.join(
        ROOT, "01_source_firmware", args.image)
    raw = open(path, "rb").read()
    nbanks = len(raw) // BANK
    per = scan(raw, nbanks)

    targets = collections.Counter()
    for k, entries in per.items():
        for _off, t in entries:
            targets[t] += 1

    print("banks: %d" % nbanks)
    for k in sorted(per):
        print("  bank %02d: %3d thunks, offsets 0x%04X..0x%04X"
              % (k, len(per[k]), min(o for o, _ in per[k]),
                 max(o for o, _ in per[k])))
    print("distinct targets: %d" % len(targets))
    print("each target referenced by: %s"
          % sorted(set(targets.values())))

    if args.emit_seeds:
        with open(args.emit_seeds, "w", encoding="utf-8", newline="\n") as fh:
            for t in sorted(targets):
                fh.write("%04X\n" % t)
        print("wrote %d seeds to %s" % (len(targets), args.emit_seeds))

    if args.inventory and os.path.exists(args.inventory):
        known = {}
        rows = {}
        for line in open(args.inventory, encoding="utf-8").readlines()[1:]:
            p = line.rstrip("\n").split("\t")
            if p[0] == "15":
                known[p[1]] = p[2]
                rows[p[1]] = p
        missing = [t for t in targets if "%04X" % t not in known]
        print("targets already functions in bank 15: %d" % (len(targets) - len(missing)))
        print("targets NOT in the bank-15 inventory: %d" % len(missing))
        print("  " + " ".join("%04X" % t for t in sorted(missing)[:24]) +
              (" ..." if len(missing) > 24 else ""))

        if args.classify_out:
            with open(args.classify_out, "w", encoding="utf-8", newline="\n") as fh:
                fh.write("target\tname\tsize\tdsp_reads\tdsp_writes\te000_writes\tother_xdata\n")
                for t in sorted(targets):
                    key = "%04X" % t
                    r = rows.get(key)
                    if r:
                        fh.write("\t".join([key, r[2], r[3], r[11], r[12], r[13], r[14]]) + "\n")
                    else:
                        fh.write("\t".join([key, "(missing)", "", "", "", "", ""]) + "\n")
            print("wrote %s" % args.classify_out)
    return 0


if __name__ == "__main__":
    sys.exit(main())
