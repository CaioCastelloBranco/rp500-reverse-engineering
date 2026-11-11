using System;

namespace Hmg.Device.Library;

public class LibNodeEventArgs : EventArgs
{
	private int index;

	private LibNodeBase node;

	public int Index => index;

	public LibNodeBase Node => node;

	public LibNodeEventArgs(LibNodeBase node, int index)
	{
		this.index = index;
		this.node = node;
	}
}
