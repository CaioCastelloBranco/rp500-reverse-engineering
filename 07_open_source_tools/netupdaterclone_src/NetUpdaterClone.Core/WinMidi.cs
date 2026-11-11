using System.Runtime.InteropServices;
using System.Text;

namespace NetUpdaterClone.Core;

internal static class WinMidi
{
	public const uint CALLBACK_FUNCTION = 196608u;

	public const uint CALLBACK_NULL = 0u;

	public const uint MIM_OPEN = 961u;

	public const uint MIM_CLOSE = 962u;

	public const uint MIM_DATA = 963u;

	public const uint MIM_LONGDATA = 964u;

	public const uint MIM_ERROR = 965u;

	public const uint MIM_LONGERROR = 966u;

	public const uint MIM_MOREDATA = 972u;

	public const uint MHDR_DONE = 1u;

	public const uint MHDR_PREPARED = 2u;

	public const int MIDIERR_STILLPLAYING = 65;

	[DllImport("winmm.dll", CharSet = CharSet.Unicode)]
	public static extern uint midiInGetNumDevs();

	[DllImport("winmm.dll", CharSet = CharSet.Unicode)]
	public static extern uint midiInGetDevCapsW(uint uDeviceID, ref MIDIINCAPSW pmic, uint cbmic);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode)]
	public static extern uint midiOutGetNumDevs();

	[DllImport("winmm.dll", CharSet = CharSet.Unicode)]
	public static extern uint midiOutGetDevCapsW(uint uDeviceID, ref MIDIOUTCAPSW pmoc, uint cbmoc);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode)]
	public static extern uint midiInOpen(out nint phMidiIn, uint uDeviceID, MidiInProc dwCallback, nint dwCallbackInstance, uint fdwOpen);

	[DllImport("winmm.dll")]
	public static extern uint midiInClose(nint hMidiIn);

	[DllImport("winmm.dll")]
	public static extern uint midiInStart(nint hMidiIn);

	[DllImport("winmm.dll")]
	public static extern uint midiInStop(nint hMidiIn);

	[DllImport("winmm.dll")]
	public static extern uint midiInReset(nint hMidiIn);

	[DllImport("winmm.dll")]
	public static extern uint midiInPrepareHeader(nint hMidiIn, nint lpMidiInHdr, uint uSize);

	[DllImport("winmm.dll")]
	public static extern uint midiInUnprepareHeader(nint hMidiIn, nint lpMidiInHdr, uint uSize);

	[DllImport("winmm.dll")]
	public static extern uint midiInAddBuffer(nint hMidiIn, nint lpMidiInHdr, uint uSize);

	[DllImport("winmm.dll", CharSet = CharSet.Unicode)]
	public static extern uint midiOutOpen(out nint phMidiOut, uint uDeviceID, nint dwCallback, nint dwCallbackInstance, uint fdwOpen);

	[DllImport("winmm.dll")]
	public static extern uint midiOutClose(nint hMidiOut);

	[DllImport("winmm.dll")]
	public static extern uint midiOutPrepareHeader(nint hMidiOut, nint lpMidiOutHdr, uint uSize);

	[DllImport("winmm.dll")]
	public static extern uint midiOutUnprepareHeader(nint hMidiOut, nint lpMidiOutHdr, uint uSize);

	[DllImport("winmm.dll")]
	public static extern uint midiOutLongMsg(nint hMidiOut, nint lpMidiOutHdr, uint uSize);

	public static string MidiError(uint code)
	{
		StringBuilder stringBuilder = new StringBuilder(256);
		midiOutGetErrorTextW(code, stringBuilder, (uint)stringBuilder.Capacity);
		return stringBuilder.ToString();
	}

	[DllImport("winmm.dll", CharSet = CharSet.Unicode)]
	private static extern uint midiOutGetErrorTextW(uint mmrError, StringBuilder pszText, uint cchText);
}
