using System;

namespace Hmg.Comm;

public interface IPort : IDisposable
{
	string Name { get; }

	event EventHandler<DeviceMessageEventArgs> MessageReceived;

	event EventHandler<CommInputErrorEventArgs> ErrorReported;

	void SendDeviceMessage(DeviceOutMessage msg);
}
