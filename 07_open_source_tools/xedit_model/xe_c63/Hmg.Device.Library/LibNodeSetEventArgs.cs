using System;

namespace Hmg.Device.Library;

public class LibNodeSetEventArgs : EventArgs
{
	private int index;

	private LibNodeBase oldNode;

	private LibNodeBase newNode;

	public int Index => index;

	public LibNodeBase OldNode => oldNode;

	public LibNodeBase NewNode => newNode;

	public LibNodeSetEventArgs(LibNodeBase oldNode, LibNodeBase newNode, int index)
	{
		this.index = index;
		this.oldNode = oldNode;
		this.newNode = newNode;
	}
}
