using System;

namespace Hmg.Comm;

public class CommInputErrorEventArgs : EventArgs
{
	private bool _handled;

	private string _errorMessage;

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

	public string ErrorMessage => _errorMessage;

	public CommInputErrorEventArgs(string errorMessage)
	{
		_errorMessage = errorMessage;
	}
}
