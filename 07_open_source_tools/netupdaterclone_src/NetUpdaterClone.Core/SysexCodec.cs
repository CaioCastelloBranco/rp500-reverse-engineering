using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace NetUpdaterClone.Core;

public static class SysexCodec
{
	public static byte[] HeaderFor(int brand)
	{
		if (brand == 2)
		{
			return new byte[4] { 240, 0, 0, 16 };
		}
		return new byte[2] { 240, 6 };
	}

	public static byte[] Build(int brand, byte sessionByte, byte familyId, byte productId, byte cmd, byte[] payload)
	{
		byte[] source = HeaderFor(brand);
		List<byte> list = new List<byte> { 240 };
		list.AddRange(source.Skip(1));
		list.Add(sessionByte);
		list.Add(familyId);
		list.Add(productId);
		list.Add(cmd);
		if (payload != null && payload.Length != 0)
		{
			list.AddRange(Pack(payload));
		}
		byte[] data = list.ToArray();
		list.Add((byte)Checksum(data));
		list.Add(247);
		return list.ToArray();
	}

	public static int Checksum(byte[] data)
	{
		int num = 0;
		for (int i = 1; i < data.Length; i++)
		{
			num ^= data[i];
		}
		return num & 0x7F;
	}

	public static byte[] Pack(byte[] data)
	{
		List<byte> list = new List<byte>(data.Length + data.Length / 7 + 1);
		int index = 0;
		for (int i = 0; i < data.Length; i++)
		{
			int num = i % 7;
			if (num == 0)
			{
				index = list.Count;
				list.Add(0);
			}
			if ((data[i] & 0x80) != 0)
			{
				list[index] |= (byte)(64 >> num);
			}
			list.Add((byte)(data[i] & 0x7F));
		}
		return list.ToArray();
	}

	public static byte[] Unpack(byte[] data, int offset, int count)
	{
		using MemoryStream memoryStream = new MemoryStream();
		int num = 0;
		int num2 = 0;
		for (int i = offset; i < offset + count; i++)
		{
			byte b = data[i];
			if (num2 == 0)
			{
				num = b;
				num2 = 1;
			}
			else
			{
				byte value = (byte)(((num << num2) & 0x80) | (b & 0x7F));
				memoryStream.WriteByte(value);
				num2 = (num2 + 1) % 8;
			}
		}
		return memoryStream.ToArray();
	}

	public static DecodedMessage Decode(byte[] data)
	{
		if (data == null || data.Length < 4)
		{
			throw new InvalidOperationException("MIDI sysex message too short");
		}
		int num = 0;
		foreach (byte b in data)
		{
			num ^= b;
		}
		if (num != 7)
		{
			throw new InvalidOperationException("Sysex checksum mismatch");
		}
		int num2 = ((data.Length > 3 && data[1] == 0) ? 4 : 2);
		if (data.Length < num2 + 4 + 2)
		{
			throw new InvalidOperationException("MIDI sysex message too short");
		}
		byte session = data[num2];
		byte family = data[num2 + 1];
		byte product = data[num2 + 2];
		byte cmd = data[num2 + 3];
		int num3 = num2 + 4;
		int num4 = data.Length - 2;
		byte[] payload = ((num4 <= num3) ? Array.Empty<byte>() : Unpack(data, num3, num4 - num3));
		return new DecodedMessage(cmd, session, family, product, payload);
	}
}
