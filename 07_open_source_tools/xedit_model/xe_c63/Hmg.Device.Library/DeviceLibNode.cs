using System;

namespace Hmg.Device.Library;

public class DeviceLibNode : LibNodeBase
{
	private PresetLocation selectedPresetLocation;

	public override NodeType NodeType => NodeType.Device;

	public PresetLocation SelectedPresetLocation
	{
		get
		{
			return selectedPresetLocation;
		}
		set
		{
			GetBankNode(value.Bank).Nodes[(int)value.Index].Select();
			selectedPresetLocation = value;
		}
	}

	public DeviceLibNode(string name, PresetLocation selectedPresetLocation)
		: base(name)
	{
		this.selectedPresetLocation = selectedPresetLocation;
	}

	public BankLibNode GetBankNode(Bank bank)
	{
		foreach (BankLibNode node in base.Nodes)
		{
			if (node.Bank == bank)
			{
				return node;
			}
		}
		throw new ArgumentOutOfRangeException("bank", bank, "Unsupported bank specified");
	}

	public BankedPresetLibNode GetPresetNode(PresetLocation location)
	{
		return (BankedPresetLibNode)GetBankNode(location.Bank).Nodes[(int)location.Index];
	}

	public BankLibNode[] GetWritableBankNodes()
	{
		int num = 0;
		foreach (BankLibNode node in base.Nodes)
		{
			if (node.Writable)
			{
				num++;
			}
		}
		BankLibNode[] array = new BankLibNode[num];
		num = 0;
		foreach (BankLibNode node2 in base.Nodes)
		{
			if (node2.Writable)
			{
				array[num++] = node2;
			}
		}
		return array;
	}
}
