using System;

namespace Hmg.Device.Library;

public class LibNodeReplacedEventArgs : EventArgs
{
	private object sourceData;

	private LibNodeBase replacementNode;

	private LibNodeBase originalNode;

	public object SourceData => sourceData;

	public LibNodeBase ReplacementNode => replacementNode;

	public LibNodeBase OriginalNode => originalNode;

	public LibNodeReplacedEventArgs(object sourceData, LibNodeBase replacementNode, LibNodeBase originalNode)
	{
		this.sourceData = sourceData;
		this.replacementNode = replacementNode;
		this.originalNode = originalNode;
	}
}
