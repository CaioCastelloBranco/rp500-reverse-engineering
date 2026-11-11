using System.Runtime.InteropServices;

namespace Hmg.Comm;

[StructLayout(LayoutKind.Explicit)]
public class DeviceMessageHeader
{
	public const byte DeviceIdAll = 127;

	public const byte DeviceIdAllNoMerge = 126;

	[FieldOffset(0)]
	private ManufacturerID _manufID;

	[FieldOffset(3)]
	private byte _deviceID;

	[FieldOffset(4)]
	private FamilyID _familyID;

	[FieldOffset(5)]
	private ProductID _productID;

	public ManufacturerID ManufID
	{
		get
		{
			return _manufID;
		}
		set
		{
			_manufID = value;
		}
	}

	public byte DeviceID
	{
		get
		{
			return _deviceID;
		}
		set
		{
			_deviceID = value;
		}
	}

	public FamilyID FamilyID
	{
		get
		{
			return _familyID;
		}
		set
		{
			_familyID = value;
		}
	}

	public ProductID ProductID
	{
		get
		{
			return _productID;
		}
		set
		{
			_productID = value;
		}
	}

	public DeviceMessageHeader(ManufacturerID manufID, byte deviceID, FamilyID familyID, ProductID productID)
	{
		_manufID = manufID;
		_deviceID = deviceID;
		_familyID = familyID;
		_productID = productID;
	}

	public DeviceMessageHeader(ManufacturerID manufID, FamilyID familyID, ProductID productID)
		: this(manufID, 127, familyID, productID)
	{
	}

	public DeviceMessageHeader(ManufacturerID manufID, FamilyID familyID)
		: this(manufID, 127, familyID, ProductID.Any)
	{
	}

	public DeviceMessageHeader(ManufacturerID manufID)
		: this(manufID, 127, FamilyID.Any, ProductID.Any)
	{
	}

	public DeviceMessageHeader(DeviceMessageHeader header)
	{
		_manufID = header._manufID;
		_deviceID = header._deviceID;
		_familyID = header._familyID;
		_productID = header._productID;
	}

	public bool MatchesInputHeader(DeviceMessageHeader header)
	{
		if (header.ManufID == ManufID && (header.DeviceID == DeviceID || header.DeviceID >= 126 || DeviceID >= 126) && (header.ProductID == ProductID || header.ProductID == ProductID.Any || ProductID == ProductID.Any))
		{
			if (header.FamilyID != FamilyID && header.FamilyID != FamilyID.Any)
			{
				return FamilyID == FamilyID.Any;
			}
			return true;
		}
		return false;
	}

	public override string ToString()
	{
		return $"Header: ManufID=0x{_manufID.ID:X}, DeviceID=0x{_deviceID:X}, FamilyID=0x{_familyID:X}, ProductID=0x{_productID:X}";
	}
}
