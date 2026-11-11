using System;

namespace Hmg.Comm;

public class CommException : ApplicationException
{
	public CommException(string errMsg)
		: base(errMsg)
	{
	}

	protected CommException()
	{
	}
}
