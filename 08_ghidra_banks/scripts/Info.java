// Info.java - summarize program contents
import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.listing.*;

public class Info extends GhidraScript {
    @Override
    public void run() throws Exception {
        println("PROGRAM " + currentProgram.getName());
        println("IMAGE_BASE " + currentProgram.getImageBase());
        println("LANG " + currentProgram.getLanguageID());
        for (ghidra.program.model.mem.MemoryBlock b : currentProgram.getMemory().getBlocks()) {
            println("BLOCK " + b.getName() + " " + b.getStart() + "-" + b.getEnd() + " init=" + b.isInitialized());
        }
        FunctionManager fm = currentProgram.getFunctionManager();
        int n = 0;
        for (Function f : fm.getFunctions(true)) {
            n++;
            if (n <= 80) println("FUNC " + f.getEntryPoint() + " " + f.getName() + " size=" + f.getBody().getNumAddresses());
        }
        println("FUNCTION_COUNT " + n);
        int ic = 0;
        InstructionIterator it = currentProgram.getListing().getInstructions(true);
        Address first = null, last = null;
        while (it.hasNext()) {
            Instruction i = it.next();
            if (first == null) first = i.getAddress();
            last = i.getAddress();
            ic++;
        }
        println("INSTRUCTION_COUNT " + ic + " first=" + first + " last=" + last);
    }
}
