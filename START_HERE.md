# START HERE — “reverse all the code”

This worktree is the **next phase** of the RP500 / GSP1101 reverse-engineering
project. The full handoff is:

**`00_master/ALL_WE_KNOW.md`**

It covers the corpus, hardware, DSP interface, user-cab format, what is proven,
what is open, the toolchain, and a phase plan for reversing all the code.

One-paragraph state of play:

> The RP500 host side is fully recovered and buildable. Its DSP receives a
> 24-byte parameter descriptor, and the factory cabinets are parametric models —
> there are no factory IRs. The GSP1101’s user IR rides a separate
> variable-length XRAM stream that the RP500 firmware does not have, and that
> transport predates the feature (it is already in the oldest GSP build). The
> GSP’s two DSPs and the RP500’s one DSP are the **same `72-1002` AudioDNA2**
> part, so there is no chip-variant explanation. The remaining gate is whether
> the RP500’s DSP accepts a variable-length block and convolves — one bench
> measurement, not another disassembly. **“Not demonstrated” is the finding;
> “impossible” is not.**

Prior art worth mining: **https://opengsp.dev/** — a client-side GSP1101
editor whose JS bundle carries the MIDI message map and the X-Edit parameter
model (see §6 of the handoff). The owner says it **does not load IRs yet**;
treat its user-cab code as protocol evidence, not a working feature.
