using System;

namespace Hmg.Device;

public class PresetMoveEventArgs : EventArgs
{
	public PresetLocation Source;

	public PresetLocation Destination;

	public PresetMoveEventArgs(PresetLocation source, PresetLocation destination)
	{
		Source = source;
		Destination = destination;
	}
}
