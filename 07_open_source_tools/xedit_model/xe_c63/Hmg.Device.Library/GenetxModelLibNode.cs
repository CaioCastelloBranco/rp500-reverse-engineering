using System;

namespace Hmg.Device.Library;

public class GenetxModelLibNode : LibNodeBase
{
	private int _maxNameLength;

	public override bool CanOpenForEditing => false;

	public override NodeType NodeType => NodeType.Module;

	public PresetLocation Location
	{
		get
		{
			BankLibNode bankLibNode = (BankLibNode)base.Parent;
			if (bankLibNode == null)
			{
				throw new NullReferenceException("Preset nodes must be parented by a bank");
			}
			return new PresetLocation(bankLibNode.Bank, (uint)base.Index);
		}
	}

	public override bool CanEditText => base.Parent.Writable;

	public override int MaxNameLength => _maxNameLength;

	public override string Text
	{
		get
		{
			if (base.Parent.NodeType == NodeType.Bank)
			{
				return base.Index + 1 + " - " + Name;
			}
			return base.Text;
		}
	}

	public GenetxModelLibNode(string name, int maxNameLength)
		: base(name)
	{
		_maxNameLength = maxNameLength;
	}

	public override TargetNodeOps GetTargetNodeOps(LibNodeBase sourceNode)
	{
		TargetNodeOps targetNodeOps = TargetNodeOps.None;
		if ((base.Parent.GetTargetNodeOps(sourceNode) & TargetNodeOps.ShuffleChildren) == TargetNodeOps.ShuffleChildren)
		{
			targetNodeOps |= TargetNodeOps.Shuffle;
		}
		if (base.Parent.Writable)
		{
			targetNodeOps |= TargetNodeOps.Replace;
		}
		return targetNodeOps;
	}

	public override SourceNodeOps GetSourceNodeOps()
	{
		if ((base.Parent.GetSourceNodeOps() & SourceNodeOps.ShuffleChildren) == SourceNodeOps.ShuffleChildren)
		{
			return SourceNodeOps.Copy | SourceNodeOps.Shuffle;
		}
		return SourceNodeOps.Copy;
	}
}
