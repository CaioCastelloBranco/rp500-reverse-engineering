using System;

namespace Hmg.Device.Library;

[Flags]
public enum TargetNodeOps
{
	None = 0,
	Replace = 1,
	AppendChild = 2,
	Shuffle = 4,
	ShuffleChildren = 8
}
