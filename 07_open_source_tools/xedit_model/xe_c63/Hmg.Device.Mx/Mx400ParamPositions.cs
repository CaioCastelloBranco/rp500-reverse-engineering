using System.Runtime.InteropServices;

namespace Hmg.Device.Mx;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct Mx400ParamPositions
{
	public const byte Global = 0;

	public const byte Preset = 1;

	public const byte Processor1 = 2;

	public const byte Processor2 = 3;
}
