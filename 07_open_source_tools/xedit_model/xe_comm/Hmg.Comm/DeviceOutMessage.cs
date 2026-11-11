namespace Hmg.Comm;

public class DeviceOutMessage
{
	private DeviceMessageHeader _header;

	private ProcedureOutMessage _payload;

	public DeviceMessageHeader Header => _header;

	public ProcedureOutMessage Payload => _payload;

	public DeviceOutMessage(ManufacturerID manufID, byte deviceID, FamilyID familyID, ProductID productID, ProcedureOutMessage payload)
	{
		_header = new DeviceMessageHeader(manufID, deviceID, familyID, productID);
		_payload = payload;
	}

	public DeviceOutMessage(DeviceMessageHeader header, ProcedureOutMessage payload)
	{
		_header = header;
		_payload = payload;
	}

	public override string ToString()
	{
		return "DeviceOutMessage--" + _header.ToString() + "\n" + _payload.ToString();
	}
}
