namespace Hmg.Comm;

public class VirtualDeviceInfo
{
	private DeviceMessageHeader _messageHeader;

	private IPort _port;

	private string _instanceName;

	public DeviceMessageHeader MessageHeader => _messageHeader;

	public string InstanceName => _instanceName;

	public IPort Port => _port;

	public VirtualDeviceInfo(DeviceMessageHeader messageHeader, string instanceName, IPort port)
	{
		_messageHeader = messageHeader;
		_instanceName = instanceName;
		_port = port;
	}
}
