using System;

namespace Hmg.Parameter;

public class ParamSetEventArgs : EventArgs
{
	private bool valChanged;

	public bool ValueChanged => valChanged;

	public ParamSetEventArgs(bool valChanged)
	{
		this.valChanged = valChanged;
	}
}
