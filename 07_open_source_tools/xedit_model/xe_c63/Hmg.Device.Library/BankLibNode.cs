using System;

namespace Hmg.Device.Library;

public class BankLibNode : LibNodeBase
{
	private Bank bank;

	private EventHandler childPresetNameChanged;

	public override NodeType NodeType => NodeType.Bank;

	public Bank Bank => bank;

	public override bool Writable
	{
		get
		{
			if (bank != Bank.User && bank != Bank.MediaCard)
			{
				return bank == Bank.EditBuffer;
			}
			return true;
		}
	}

	public event EventHandler PresetNameChanged;

	public BankLibNode(string name, Bank bank)
		: base(name)
	{
		this.bank = bank;
		CommonInit();
	}

	private void CommonInit()
	{
		base.Nodes.NodeAdded += ChildNodeAdded;
		base.Nodes.NodeRemoved += ChildNodeRemoved;
		base.Nodes.NodeSet += Nodes_NodeSet;
		childPresetNameChanged = ChildPresetNameChanged;
	}

	public string[] GetPresetLabels()
	{
		string[] array = new string[base.Nodes.Count];
		for (int i = 0; i < base.Nodes.Count; i++)
		{
			array[i] = base.Nodes[i].Text;
		}
		return array;
	}

	public string[] GetPresetNames()
	{
		string[] array = new string[base.Nodes.Count];
		for (int i = 0; i < base.Nodes.Count; i++)
		{
			array[i] = base.Nodes[i].Name;
		}
		return array;
	}

	public override TargetNodeOps GetTargetNodeOps(LibNodeBase sourceNode)
	{
		if (Writable && sourceNode != null && base.Nodes.Contains(sourceNode))
		{
			return TargetNodeOps.ShuffleChildren;
		}
		return TargetNodeOps.None;
	}

	public override SourceNodeOps GetSourceNodeOps()
	{
		if (Writable)
		{
			return SourceNodeOps.ShuffleChildren;
		}
		return SourceNodeOps.None;
	}

	private void ChildPresetNameChanged(object sender, EventArgs e)
	{
		if (this.PresetNameChanged != null)
		{
			this.PresetNameChanged(sender, e);
		}
	}

	private void ChildNodeAdded(object sender, LibNodeEventArgs args)
	{
		args.Node.NodeNameChanged += childPresetNameChanged;
	}

	private void ChildNodeRemoved(object sender, LibNodeEventArgs args)
	{
		args.Node.NodeNameChanged -= childPresetNameChanged;
	}

	private void Nodes_NodeSet(object sender, LibNodeSetEventArgs args)
	{
		args.OldNode.NodeNameChanged -= childPresetNameChanged;
		args.NewNode.NodeNameChanged += childPresetNameChanged;
	}
}
