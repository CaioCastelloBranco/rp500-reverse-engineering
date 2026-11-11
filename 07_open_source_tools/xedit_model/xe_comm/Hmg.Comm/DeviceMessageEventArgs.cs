using System;

namespace Hmg.Comm;

public class DeviceMessageEventArgs : EventArgs
{
	private DeviceInMessage _message;

	private bool _handled;

	public DeviceInMessage Message => _message;

	public bool Handled
	{
		get
		{
			return _handled;
		}
		set
		{
			_handled = value;
		}
	}

	public DeviceMessageEventArgs(DeviceInMessage message)
	{
		_message = message;
	}
}
