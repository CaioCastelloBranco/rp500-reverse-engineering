using System;

namespace Hmg.Device;

public class PresetException : ApplicationException
{
	public PresetException(string message)
		: base(message)
	{
	}
}
