// XrefsTo.java - list all references to a target address (arg0, hex)
import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.symbol.Reference;
import ghidra.program.model.symbol.ReferenceIterator;

public class XrefsTo extends GhidraScript {
    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        long target = Long.parseLong(args[0], 16);
        Address t = toAddr(target);
        println("XREFS_TO " + t);
        ReferenceIterator it = currentProgram.getReferenceManager().getReferencesTo(t);
        int n = 0;
        while (it.hasNext()) {
            Reference r = it.next();
            n++;
            println("  " + r.getFromAddress() + " type=" + r.getReferenceType() + " op=" + r.getOperandIndex());
        }
        println("COUNT " + n);
    }
}
