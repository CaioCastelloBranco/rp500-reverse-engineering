using System;
using System.Text;
using System.Xml;

namespace Hmg.Device.Library;

public class BankedPresetLibNode : LibNodeBase
{
	private object cachedData;

	public PresetLocation Location => new PresetLocation(Parent.Bank, (uint)base.Index);

	public override NodeType NodeType => NodeType.Preset;

	public override bool CanOpenForEditing => true;

	public override bool CanEditText => Parent.Writable;

	public override int MaxNameLength => Root.MaxPresetNameLength;

	public override string Text
	{
		get
		{
			if (Parent.NodeType == NodeType.Bank)
			{
				return base.Index + 1 + " - " + Name;
			}
			return base.Text;
		}
	}

	protected new BankLibNode Parent => (BankLibNode)base.Parent;

	public override string DataFormatName => Root.PresetClipboardFormat;

	public BankedPresetLibNode(string name)
		: base(name)
	{
	}

	public BankedPresetLibNode(BankedPresetLibNode sourceNode)
	{
		CopyFrom(sourceNode);
	}

	public override void CopyFrom(LibNodeBase node)
	{
		base.CopyFrom(node);
		cachedData = ((BankedPresetLibNode)node).cachedData;
	}

	public override TargetNodeOps GetTargetNodeOps(LibNodeBase sourceNode)
	{
		TargetNodeOps targetNodeOps = TargetNodeOps.None;
		if ((Parent.GetTargetNodeOps(sourceNode) & TargetNodeOps.ShuffleChildren) == TargetNodeOps.ShuffleChildren)
		{
			targetNodeOps |= TargetNodeOps.Shuffle;
		}
		if (Parent.Writable)
		{
			targetNodeOps |= TargetNodeOps.Replace;
		}
		return targetNodeOps;
	}

	public override SourceNodeOps GetSourceNodeOps()
	{
		if ((Parent.GetSourceNodeOps() & SourceNodeOps.ShuffleChildren) == SourceNodeOps.ShuffleChildren)
		{
			return (SourceNodeOps)((Root.DeviceSupportsPresetReorder ? 4 : 0) | (Root.DeviceSupportsPresetCopy ? 2 : 0));
		}
		return SourceNodeOps.Copy;
	}

	public override object GetNodeData()
	{
		if (cachedData != null)
		{
			return cachedData;
		}
		if (Root != null)
		{
			StringBuilder stringBuilder = new StringBuilder(8000);
			using XmlWriter xmlWriter = XmlWriter.Create(stringBuilder);
			Root.GetDevicePreset(Location).Save(xmlWriter);
			xmlWriter.Flush();
			return stringBuilder.ToString();
		}
		throw new InvalidOperationException("Node data is unavailable.  The node has no context.");
	}

	public override void SetNodeData(object data)
	{
		string xmlFragment = (string)data;
		XPreset xPreset = Root.CreatePreset();
		using XmlReader reader = new XmlTextReader(xmlFragment, XmlNodeType.Document, null);
		xPreset.Load(reader);
		Root.SetDevicePreset(xPreset, Location);
	}
}
