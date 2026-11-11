using System;
using System.Text;

namespace Hmg.Comm;

public class ProcedureInMessage
{
	private CommMsgID id;

	private byte[] data;

	private int readPos;

	public CommMsgID ID => id;

	public int ReadPosition
	{
		get
		{
			return readPos;
		}
		set
		{
			if (value >= data.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			readPos = value;
		}
	}

	public int DataLength => data.Length;

	public byte[] Data => data;

	public ProcedureInMessage(CommMsgID id, byte[] data)
	{
		this.id = id;
		this.data = data;
		readPos = 0;
	}

	public ProcedureInMessage(CommMsgID id)
	{
		this.id = id;
		data = null;
		readPos = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder(data.Length * 3);
		for (int i = 0; i < data.Length; i++)
		{
			stringBuilder.AppendFormat("{0:X}", data[i] >> 4);
			stringBuilder.AppendFormat("{0:X} ", data[i] & 0xF);
		}
		return $"CommInMessage: {id} (ID = 0x{id:X}); data = " + stringBuilder.ToString();
	}

	public uint ReadUint()
	{
		if (readPos + 4 <= data.Length)
		{
			uint num = (uint)(data[readPos++] << 24);
			num |= (uint)(data[readPos++] << 16);
			num |= (uint)(data[readPos++] << 8);
			return num | data[readPos++];
		}
		throw new CommTransportException("An attempt was made to read past the end of a message");
	}

	public ushort ReadUshort()
	{
		try
		{
			ushort num = (ushort)(data[readPos++] << 8);
			return (ushort)(num | data[readPos++]);
		}
		catch (IndexOutOfRangeException)
		{
			throw new CommTransportException("An attempt was made to read past the end of a message");
		}
	}

	public byte ReadByte()
	{
		try
		{
			return data[readPos++];
		}
		catch (IndexOutOfRangeException)
		{
			throw new CommTransportException("An attempt was made to read past the end of a message");
		}
	}

	public bool ReadBool()
	{
		return ReadByte() > 0;
	}

	public uint ReadMag7Uint()
	{
		uint num = 0u;
		try
		{
			byte b = data[readPos++];
			if (b < 128)
			{
				return b;
			}
			b &= 0x7F;
			if (b > 0 && b <= 4)
			{
				for (int num2 = b - 1; num2 >= 0; num2--)
				{
					num |= (uint)(data[readPos++] << num2 * 8);
				}
				return num;
			}
			throw new CommTransportException("A message contains invalid Mag7 data");
		}
		catch (IndexOutOfRangeException)
		{
			throw new CommTransportException("An attempt was made to read past the end of a message");
		}
	}

	public string ReadString()
	{
		try
		{
			ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
			int num = readPos;
			while (readPos < data.Length && data[readPos] != 0)
			{
				readPos++;
			}
			string result = new string(aSCIIEncoding.GetChars(data, num, readPos - num));
			readPos++;
			return result;
		}
		catch (IndexOutOfRangeException)
		{
			throw new CommTransportException("An attempt was made to read past the end of a message");
		}
	}

	public Guid ReadGuid()
	{
		try
		{
			byte[] array = new byte[16];
			for (int i = 0; i < 16; i++)
			{
				array[i] = data[readPos];
				readPos++;
			}
			return new Guid(array);
		}
		catch (IndexOutOfRangeException)
		{
			throw new CommTransportException("An attempt was made to read past the end of a message");
		}
	}
}
