using System;

namespace Hmg.Device;

public struct PresetLocation
{
	public Bank Bank;

	public uint Index;

	public static PresetLocation EditBuffer => new PresetLocation(Bank.EditBuffer, 0);

	public PresetLocation(Bank bank, uint index)
	{
		Bank = bank;
		Index = index;
	}

	public PresetLocation(Bank bank, int index)
	{
		Bank = bank;
		if (index < 0)
		{
			throw new ArgumentOutOfRangeException("index", index, "Value must be >= 0");
		}
		Index = (uint)index;
	}

	public static bool operator ==(PresetLocation val1, PresetLocation val2)
	{
		if (val1.Bank == val2.Bank)
		{
			return val1.Index == val2.Index;
		}
		return false;
	}

	public static bool operator !=(PresetLocation val1, PresetLocation val2)
	{
		if (val1.Bank == val2.Bank)
		{
			return val1.Index != val2.Index;
		}
		return true;
	}

	public override bool Equals(object obj)
	{
		if (obj is PresetLocation presetLocation)
		{
			if (presetLocation.Bank == Bank)
			{
				return presetLocation.Index == Index;
			}
			return false;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (int)(((uint)Bank << 16) | Index);
	}
}
