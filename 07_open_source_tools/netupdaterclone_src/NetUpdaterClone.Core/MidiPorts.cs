using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace NetUpdaterClone.Core;

public static class MidiPorts
{
	public static List<string> InputNames()
	{
		List<string> list = new List<string>();
		uint num = WinMidi.midiInGetNumDevs();
		for (uint num2 = 0u; num2 < num; num2++)
		{
			MIDIINCAPSW pmic = default(MIDIINCAPSW);
			if (WinMidi.midiInGetDevCapsW(num2, ref pmic, (uint)Marshal.SizeOf<MIDIINCAPSW>()) == 0)
			{
				list.Add(pmic.szPname);
			}
		}
		return list;
	}

	public static List<string> OutputNames()
	{
		List<string> list = new List<string>();
		uint num = WinMidi.midiOutGetNumDevs();
		for (uint num2 = 0u; num2 < num; num2++)
		{
			MIDIOUTCAPSW pmoc = default(MIDIOUTCAPSW);
			if (WinMidi.midiOutGetDevCapsW(num2, ref pmoc, (uint)Marshal.SizeOf<MIDIOUTCAPSW>()) == 0)
			{
				list.Add(pmoc.szPname);
			}
		}
		return list;
	}

	public static int IndexOfName(List<string> names, string wanted)
	{
		if (string.IsNullOrEmpty(wanted))
		{
			return -1;
		}
		for (int i = 0; i < names.Count; i++)
		{
			if (names[i].IndexOf(wanted, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return i;
			}
		}
		return -1;
	}
}
