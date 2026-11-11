using System;

namespace Hmg.Device.Library;

[Flags]
public enum SourceNodeOps
{
	None = 0,
	Cut = 1,
	Copy = 2,
	Shuffle = 4,
	ShuffleChildren = 8
}
