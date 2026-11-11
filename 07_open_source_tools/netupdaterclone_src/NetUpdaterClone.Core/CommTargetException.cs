namespace NetUpdaterClone.Core;

public class CommTargetException : CommException
{
	public int ErrorCode0;

	public int ErrorCode1;

	public CommTargetException(int code0, int code1)
		: base($"Device error 0x{code0:X2} (detail 0x{code1:X2})")
	{
		ErrorCode0 = code0;
		ErrorCode1 = code1;
	}
}
