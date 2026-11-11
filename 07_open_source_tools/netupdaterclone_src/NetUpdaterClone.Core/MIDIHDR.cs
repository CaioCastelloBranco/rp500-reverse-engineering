using System.Runtime.InteropServices;

namespace NetUpdaterClone.Core;

internal struct MIDIHDR
{
	public nint lpData;

	public uint dwBufferLength;

	public uint dwBytesRecorded;

	public nint dwUser;

	public uint dwFlags;

	public nint lpNext;

	public nint reserved;

	public uint dwOffset;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public nint[] dwReserved;

	public void Init()
	{
		dwReserved = new nint[4];
	}
}
