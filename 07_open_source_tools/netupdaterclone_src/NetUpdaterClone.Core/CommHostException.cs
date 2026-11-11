namespace NetUpdaterClone.Core;

public class CommHostException : CommException
{
	public int Code;

	public CommHostException(string message, int code)
		: base(message)
	{
		Code = code;
	}
}
