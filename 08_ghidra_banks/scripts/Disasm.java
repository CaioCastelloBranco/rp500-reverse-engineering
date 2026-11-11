// Disasm.java - force 8051 disassembly from a seed address and report.
// Ghidra's 8051 auto-analysis does not disassemble a raw binary on import,
// so the projects in this archive are seeded explicitly.
//
// usage: Disasm.java <seed-hex> [more-seed-hex ...]
import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.FunctionManager;
import ghidra.program.model.listing.Instruction;
import ghidra.program.model.listing.InstructionIterator;
import ghidra.program.model.symbol.SourceType;

public class Disasm extends GhidraScript {
    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        println("PROGRAM " + currentProgram.getName());
        for (String s : args) {
            long v = Long.parseLong(s, 16);
            Address a = toAddr(v);
            println("DISASSEMBLE from " + a);
            disassemble(a);
        }
        FunctionManager fm = currentProgram.getFunctionManager();
        println("FUNCTION_COUNT " + fm.getFunctionCount());
        InstructionIterator it = currentProgram.getListing().getInstructions(true);
        int n = 0;
        Address first = null, last = null;
        while (it.hasNext()) {
            Instruction i = it.next();
            if (first == null) first = i.getAddress();
            last = i.getAddress();
            n++;
        }
        println("INSTRUCTION_COUNT " + n + " first=" + first + " last=" + last);
        int shown = 0;
        for (Function f : fm.getFunctions(true)) {
            if (shown++ < 40) {
                println("FUNC " + f.getEntryPoint() + " size=" + f.getBody().getNumAddresses()
                        + " name=" + f.getName());
            }
        }
    }
}
