using System;

namespace Hmg.Parameter;

public struct ParamAddress : IComparable
{
	public ParamID ID;

	public byte Position;

	public static readonly byte PositionUnused;

	public static ParamAddress Null => new ParamAddress(ParamID.NullParam);

	public bool IsGlobalParam
	{
		get
		{
			if ((int)ID >= 12288)
			{
				return (int)ID <= 16383;
			}
			return false;
		}
	}

	public bool IsPresetParam
	{
		get
		{
			if ((int)ID >= 0)
			{
				return (int)ID <= 12287;
			}
			return false;
		}
	}

	public bool IsTypeParam => (int)ID % 64 == 0;

	public ParamAddress(ParamID id)
	{
		ID = id;
		Position = PositionUnused;
	}

	public ParamAddress(ParamID id, byte position)
	{
		ID = id;
		Position = position;
	}

	public static ParamAddress FromPackedUint(uint idPositionPair)
	{
		ParamAddress result = default(ParamAddress);
		result.ID = (ParamID)idPositionPair;
		result.Position = (byte)(idPositionPair >> 16);
		return result;
	}

	public uint ToPackedUint()
	{
		return (uint)ID | (uint)(Position << 16);
	}

	public static bool operator ==(ParamAddress addr1, ParamAddress addr2)
	{
		if (addr1.ID == addr2.ID)
		{
			return addr1.Position == addr2.Position;
		}
		return false;
	}

	public static bool operator !=(ParamAddress addr1, ParamAddress addr2)
	{
		if (addr1.ID == addr2.ID)
		{
			return addr1.Position != addr2.Position;
		}
		return true;
	}

	public override bool Equals(object ob)
	{
		if (ob is ParamAddress paramAddress)
		{
			if (ID == paramAddress.ID)
			{
				return Position == paramAddress.Position;
			}
			return false;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (Position << 16) | (int)ID;
	}

	public override string ToString()
	{
		string text = ((!Enum.IsDefined(typeof(ParamID), ID)) ? ("0x" + ID.ToString("X")) : ID.ToString());
		return "ID = " + text + ", Position = " + Position;
	}

	public int CompareTo(object obj)
	{
		ParamAddress paramAddress = (ParamAddress)obj;
		if (Position > paramAddress.Position)
		{
			return 1;
		}
		if (Position < paramAddress.Position)
		{
			return -1;
		}
		if (IsTypeParam && !paramAddress.IsTypeParam)
		{
			return -1;
		}
		if (!IsTypeParam && paramAddress.IsTypeParam)
		{
			return 1;
		}
		if ((int)ID > (int)paramAddress.ID)
		{
			return 1;
		}
		if ((int)ID < (int)paramAddress.ID)
		{
			return -1;
		}
		return 0;
	}
}
