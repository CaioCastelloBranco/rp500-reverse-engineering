using System.Runtime.InteropServices;

namespace Hmg.Parameter;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct ParamIDBounds
{
	public const ushort PresetLo = 0;

	public const ushort PresetHi = 12287;

	public const ushort GlobalLo = 12288;

	public const ushort GlobalHi = 16383;
}
