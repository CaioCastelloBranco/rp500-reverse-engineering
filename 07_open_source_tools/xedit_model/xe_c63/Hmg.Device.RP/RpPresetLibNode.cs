using Hmg.Device.Library;

namespace Hmg.Device.RP;

public class RpPresetLibNode : BankedPresetLibNode
{
	public override string Text
	{
		get
		{
			if (base.Parent.NodeType == NodeType.Bank)
			{
				BankLibNode parent = base.Parent;
				int num = 0;
				if (parent.Bank == Bank.Factory)
				{
					DeviceLibNode deviceLibNode = parent.Parent as DeviceLibNode;
					num = deviceLibNode.GetBankNode(Bank.User).Nodes.Count;
				}
				num += base.Index + 1;
				return num + " - " + Name;
			}
			return base.Text;
		}
	}

	public RpPresetLibNode(string name)
		: base(name)
	{
	}
}
