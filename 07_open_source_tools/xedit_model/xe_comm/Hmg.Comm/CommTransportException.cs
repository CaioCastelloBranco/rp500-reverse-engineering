using System;

namespace Hmg.Comm;

public class CommTransportException : Exception
{
	private string msg;

	public override string Message => msg;

	public CommTransportException(string commErrMsg)
	{
		msg = commErrMsg;
	}
}
