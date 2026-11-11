using System;

namespace Hmg.Device;

public class PresetEventArgs : EventArgs
{
	private PresetLocation _location;

	public PresetLocation Location => _location;

	public PresetEventArgs(PresetLocation location)
	{
		_location = location;
	}
}
