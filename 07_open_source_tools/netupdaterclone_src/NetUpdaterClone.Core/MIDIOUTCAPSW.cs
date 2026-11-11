using System.Runtime.InteropServices;

namespace NetUpdaterClone.Core;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
internal struct MIDIOUTCAPSW
{
	public ushort wMid;

	public ushort wPid;

	public uint vDriverVersion;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
	public string szPname;

	public ushort wTechnology;

	public ushort wVoices;

	public ushort wNotes;

	public ushort wChannelMask;

	public uint dwSupport;
}
