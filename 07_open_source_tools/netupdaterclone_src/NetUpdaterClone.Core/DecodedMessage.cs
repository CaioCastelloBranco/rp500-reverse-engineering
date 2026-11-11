using System;

namespace NetUpdaterClone.Core;

public sealed class DecodedMessage
{
	public byte Cmd;

	public byte SessionByte;

	public byte FamilyId;

	public byte ProductId;

	public byte[] Payload;

	public int Pos;

	public int Remaining => Payload.Length - Pos;

	public DecodedMessage(byte cmd, byte session, byte family, byte product, byte[] payload)
	{
		Cmd = cmd;
		SessionByte = session;
		FamilyId = family;
		ProductId = product;
		Payload = payload;
	}

	public byte ReadByte()
	{
		if (Pos >= Payload.Length)
		{
			throw new InvalidOperationException("MIDI sysex message too short");
		}
		return Payload[Pos++];
	}

	public int ReadWordBE()
	{
		byte num = ReadByte();
		byte b = ReadByte();
		return (num << 8) | b;
	}

	public int ReadDwordBE()
	{
		byte num = ReadByte();
		byte b = ReadByte();
		byte b2 = ReadByte();
		byte b3 = ReadByte();
		return (num << 24) | (b << 16) | (b2 << 8) | b3;
	}
}
