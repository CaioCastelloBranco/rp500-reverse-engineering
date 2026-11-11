namespace Hmg.Comm;

public class DeviceCommException : CommException
{
	public DeviceCommException(string errMsg)
		: base(errMsg)
	{
	}

	protected DeviceCommException()
	{
	}
}
