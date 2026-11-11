namespace Hmg.Comm;

public class ProcTimeoutException : DeviceCommException
{
	public ProcTimeoutException(string errMsg)
		: base(errMsg)
	{
	}
}
