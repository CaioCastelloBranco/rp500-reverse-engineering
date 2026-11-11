using System;

namespace Hmg.Comm;

public static class ProductNames
{
	public static string GetName(DeviceMessageHeader header)
	{
		return GetName(header.ManufID, header.FamilyID, header.ProductID);
	}

	public static string GetName(ManufacturerID manufID, FamilyID familyID, ProductID productID)
	{
		if (manufID == ManufacturerID.DigiTech)
		{
			switch (familyID)
			{
			case FamilyID.XFloorProcessor:
				return productID switch
				{
					ProductID.Rpx400 => "RPx400", 
					ProductID.Vx400 => "Vx400", 
					ProductID.Gnx4 => "GNX4", 
					ProductID.Gnx3000 => "GNX3000", 
					_ => "Unknown Product", 
				};
			case FamilyID.RPFloorProcessor:
				return productID switch
				{
					ProductID.RP1000 => "RP1000", 
					ProductID.RP500 => "RP500", 
					ProductID.Gnx4 => "RP350", 
					ProductID.Vx400 => "RP250", 
					ProductID.Rpx400 => "RP150", 
					ProductID.RP155 => "RP155", 
					ProductID.RP255 => "RP255", 
					ProductID.RP355 => "RP355", 
					_ => "Unknown Product", 
				};
			case FamilyID.GSPRack:
			{
				ProductID productID2 = productID;
				if (productID2 == ProductID.Rpx400)
				{
					return "GSP1101";
				}
				return "Unknown Product";
			}
			default:
				return "Unknown Family";
			}
		}
		if (manufID == ManufacturerID.Lexicon)
		{
			FamilyID familyID2 = familyID;
			if (familyID2 == FamilyID.LexiconProFxProcessor)
			{
				switch (productID)
				{
				case ProductID.Rpx400:
					return "MX200";
				case ProductID.RP500:
					return "MX300";
				case ProductID.Vx400:
				case ProductID.Gnx4:
				case ProductID.Gnx3000:
					return "MX400";
				default:
					return "Unknown Product";
				}
			}
			return "Unknown Family";
		}
		throw new ArgumentException(string.Concat("Manufacturer ", manufID, " is not supported"));
	}
}
