using System;

namespace NetUpdaterClone.Core;

public class CommException : Exception
{
	public CommException(string message)
		: base(message)
	{
	}
}
