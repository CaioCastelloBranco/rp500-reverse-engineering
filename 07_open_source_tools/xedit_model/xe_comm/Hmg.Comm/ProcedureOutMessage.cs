using System;
using System.Collections;
using System.Text;

namespace Hmg.Comm;

public class ProcedureOutMessage
{
	private CommMsgID id;

	private ArrayList data;

	public CommMsgID ID => id;

	public int DataLength => data.Count;

	public ProcedureOutMessage(CommMsgID id)
	{
		this.id = id;
		data = new ArrayList();
	}

	public ProcedureOutMessage(CommMsgID id, byte[] data)
	{
		this.id = id;
		this.data = ArrayList.Adapter(data);
	}

	public byte[] GetData()
	{
		byte[] array = new byte[data.Count];
		data.CopyTo(array);
		return array;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder(data.Count * 3);
		for (int i = 0; i < data.Count; i++)
		{
			stringBuilder.AppendFormat("{0:X}", (byte)data[i] >> 4);
			stringBuilder.AppendFormat("{0:X} ", (byte)data[i] & 0xF);
		}
		return $"CommOutMessage: {id} (ID = 0x{id:X}); data = " + stringBuilder.ToString();
	}

	public void WriteUint(uint val)
	{
		if (BitConverter.IsLittleEndian)
		{
			data.Add((byte)(val >> 24));
			data.Add((byte)(val >> 16));
			data.Add((byte)(val >> 8));
			data.Add((byte)val);
		}
		else
		{
			data.AddRange(BitConverter.GetBytes(val));
		}
	}

	public void WriteUshort(ushort val)
	{
		if (BitConverter.IsLittleEndian)
		{
			data.Add((byte)(val >> 8));
			data.Add((byte)val);
		}
		else
		{
			data.AddRange(BitConverter.GetBytes(val));
		}
	}

	public void WriteByte(byte val)
	{
		data.Add(val);
	}

	public void WriteData(byte[] data)
	{
		this.data.AddRange(data);
	}

	public void WriteBool(bool val)
	{
		data.Add(val ? 1 : 0);
	}

	public void WriteMag7Uint(uint val)
	{
		if (val < 128)
		{
			data.Add((byte)val);
			return;
		}
		byte b = (byte)(Math.Ceiling(Math.Log(val) / 5.545177444) + 0.5);
		data.Add((byte)(b | 0x80));
		for (int i = 1; i <= b; i++)
		{
			data.Add((byte)(val >> (b - i) * 8));
		}
	}

	public void WriteString(string str)
	{
		if (str != null)
		{
			ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
			data.AddRange(aSCIIEncoding.GetBytes(str));
		}
		data.Add((byte)0);
	}

	public void WriteGuid(Guid guid)
	{
		data.AddRange(guid.ToByteArray());
	}
}
