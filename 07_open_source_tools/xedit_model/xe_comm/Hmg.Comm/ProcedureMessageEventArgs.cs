using System;

namespace Hmg.Comm;

public class ProcedureMessageEventArgs : EventArgs
{
	private ProcedureInMessage _message;

	private bool _handled;

	public ProcedureInMessage Message => _message;

	public bool Handled
	{
		get
		{
			return _handled;
		}
		set
		{
			_handled = value;
		}
	}

	public ProcedureMessageEventArgs(ProcedureInMessage message)
	{
		_message = message;
	}
}
