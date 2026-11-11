namespace Hmg.Comm;

public class DeviceInMessage
{
	private DeviceMessageHeader _header;

	private ProcedureInMessage _payload;

	public DeviceMessageHeader Header => _header;

	public ProcedureInMessage Payload => _payload;

	public DeviceInMessage(DeviceMessageHeader header, ProcedureInMessage payload)
	{
		_header = header;
		_payload = payload;
	}

	public override string ToString()
	{
		return "DeviceInMessage--" + _header.ToString() + "\n" + _payload.ToString();
	}
}
