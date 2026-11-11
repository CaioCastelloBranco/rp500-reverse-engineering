using System;
using System.Collections.Generic;

namespace NetUpdaterClone.Core;

public sealed class DigBinImage
{
	public sealed class Record
	{
		public uint Address;

		public byte[] Data;

		public uint Size => (uint)Data.Length;
	}

	public const uint Magic = 83909632u;

	public List<Record> Records = new List<Record>();

	private static uint ReadBe32(byte[] b, int off)
	{
		return (uint)((b[off] << 24) | (b[off + 1] << 16) | (b[off + 2] << 8) | b[off + 3]);
	}

	public static DigBinImage Parse(byte[] fileData)
	{
		if (fileData == null || fileData.Length < 4)
		{
			throw new InvalidOperationException("Unexpected end of file encoutered");
		}
		if (BitConverter.ToUInt32(fileData, 0) != 83909632)
		{
			throw new InvalidOperationException("Invalid firmware image");
		}
		DigBinImage digBinImage = new DigBinImage();
		int num = 4;
		while (num < fileData.Length)
		{
			if (num + 8 > fileData.Length)
			{
				throw new InvalidOperationException("Unexpected end of file encoutered");
			}
			uint address = ReadBe32(fileData, num);
			uint num2 = ReadBe32(fileData, num + 4);
			num += 8;
			if (num + num2 > fileData.Length)
			{
				throw new InvalidOperationException("Unexpected end of file encoutered");
			}
			byte[] array = new byte[num2];
			Array.Copy(fileData, num, array, 0L, num2);
			num += (int)num2;
			digBinImage.Records.Add(new Record
			{
				Address = address,
				Data = array
			});
		}
		return digBinImage;
	}

	public byte[] ReadBlock(ref uint address, uint maxBlockSize)
	{
		Record record = null;
		foreach (Record record3 in Records)
		{
			if (address >= record3.Address && address < record3.Address + record3.Size)
			{
				record = record3;
				break;
			}
		}
		if (record == null)
		{
			Record record2 = null;
			foreach (Record record4 in Records)
			{
				if (record4.Address > address && (record2 == null || record4.Address < record2.Address))
				{
					record2 = record4;
				}
			}
			address = (uint)(((int?)record2?.Address) ?? (-1));
			return null;
		}
		uint num = address - record.Address;
		int num2 = (int)Math.Min(maxBlockSize, record.Size - num);
		byte[] array = new byte[num2];
		Array.Copy(record.Data, num, array, 0L, num2);
		address += (uint)num2;
		return array;
	}

	public long Coverage(uint segmentAddr, uint segmentSize)
	{
		long num = 0L;
		long val = (long)segmentAddr + (long)segmentSize;
		foreach (Record record in Records)
		{
			long num2 = Math.Min((long)record.Address + (long)record.Size, val) - Math.Max((long)record.Address, (long)segmentAddr);
			if (num2 > 0)
			{
				num += num2;
			}
		}
		return num;
	}
}
