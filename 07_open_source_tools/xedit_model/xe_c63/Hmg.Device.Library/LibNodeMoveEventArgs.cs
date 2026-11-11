using System;

namespace Hmg.Device.Library;

public class LibNodeMoveEventArgs : EventArgs
{
	public readonly int OldIndex;

	public readonly int NewIndex;

	public readonly LibNodeBase Node;

	public LibNodeMoveEventArgs(LibNodeBase node, int oldIndex, int newIndex)
	{
		Node = node;
		OldIndex = oldIndex;
		NewIndex = newIndex;
	}
}
