using System.Runtime.InteropServices;

namespace Hmg.Comm;

public struct ManufacturerID
{
	public ushort ID;

	[MarshalAs(UnmanagedType.U1)]
	public bool Is2Bytes;

	public static readonly ManufacturerID DigiTech = new ManufacturerID(16, is2Bytes: true);

	public static readonly ManufacturerID Lexicon = new ManufacturerID(6, is2Bytes: false);

	public ManufacturerID(ushort id, bool is2Bytes)
	{
		ID = id;
		Is2Bytes = is2Bytes;
	}

	public ManufacturerID(byte id)
	{
		ID = id;
		Is2Bytes = false;
	}

	public static bool operator ==(ManufacturerID id1, ManufacturerID id2)
	{
		if (id1.ID == id2.ID)
		{
			return id1.Is2Bytes == id2.Is2Bytes;
		}
		return false;
	}

	public static bool operator !=(ManufacturerID id1, ManufacturerID id2)
	{
		if (id1.ID == id2.ID)
		{
			return id1.Is2Bytes != id2.Is2Bytes;
		}
		return true;
	}

	public override bool Equals(object ob)
	{
		if (ob is ManufacturerID manufacturerID)
		{
			if (ID == manufacturerID.ID)
			{
				return Is2Bytes == manufacturerID.Is2Bytes;
			}
			return false;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ID.GetHashCode() ^ Is2Bytes.GetHashCode();
	}
}
