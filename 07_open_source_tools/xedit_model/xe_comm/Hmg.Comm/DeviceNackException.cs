namespace Hmg.Comm;

public class DeviceNackException : DeviceCommException
{
	private string deviceName;

	private CommMsgID procID;

	private ErrorCode nackCode;

	public override string Message => nackCode switch
	{
		ErrorCode.ProcNotImpl => string.Format("Command {0} is not implemented by the " + deviceName, procID), 
		ErrorCode.InvalidParamID => string.Format("Command {0} specified an invalid Parameter ID for the " + deviceName, procID), 
		ErrorCode.InvalidEffectTypeID => string.Format("Command {0} specified an invalid Effect Type ID for the " + deviceName, procID), 
		ErrorCode.InvalidModifierGroupID => string.Format("Command {0} specified an invalid Modifier Group ID for the " + deviceName, procID), 
		ErrorCode.InvalidSectionID => string.Format("Command {0} specified an invalid Section ID for the " + deviceName, procID), 
		ErrorCode.InvalidIndex => string.Format("Command {0} specified an out-of-range index for the " + deviceName, procID), 
		ErrorCode.InvalidBank => string.Format("Command {0} specified an invalid bank for the " + deviceName, procID), 
		ErrorCode.ChecksumErr => $"Command {procID} contained corrupt data", 
		ErrorCode.RequestWrongSize => $"Request command {procID} specified an invalid size parameter", 
		ErrorCode.ReceiveWrongSize => $"Receive command {procID} specified an invalid size parameter", 
		ErrorCode.Overrun => $"Command {procID} caused a buffer overrun on the device", 
		ErrorCode.WrongMode => $"The device could not execute command {procID} in its current mode", 
		ErrorCode.ProcFailed => $"Command {procID} failed", 
		ErrorCode.BadData => $"Command {procID} contained invalid data", 
		_ => "", 
	};

	public ErrorCode ErrorCode => nackCode;

	public CommMsgID ProcedureID => procID;

	public DeviceNackException(string deviceName, CommMsgID id, ErrorCode nackCode)
	{
		this.deviceName = deviceName;
		procID = id;
		this.nackCode = nackCode;
	}
}
