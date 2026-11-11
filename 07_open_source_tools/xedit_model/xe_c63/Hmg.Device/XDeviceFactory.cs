using System;
using System.Reflection;
using Hmg.Comm;
using Hmg.Device.GSP;
using Hmg.Device.Gnx;
using Hmg.Device.Mx;
using Hmg.Device.RP;
using Hmg.Device.Rpx;
using Hmg.Device.Vx;

namespace Hmg.Device;

public class XDeviceFactory
{
	private struct DeviceDescriptor
	{
		private VirtualDeviceInfo _deviceInfo;

		public string _productName;

		public string _deviceName;

		public Type _deviceType;

		public string ProductName => _productName;

		public string DeviceName => _deviceName;

		public Type DeviceType => _deviceType;

		public VirtualDeviceInfo DeviceInfo => _deviceInfo;

		public DeviceDescriptor(VirtualDeviceInfo deviceInfo, string productName, string deviceName, Type deviceType)
		{
			_deviceInfo = deviceInfo;
			_productName = productName;
			_deviceName = deviceName;
			_deviceType = deviceType;
		}

		public DeviceDescriptor(VirtualDeviceInfo deviceInfo, string productName, Type deviceType)
		{
			_deviceInfo = deviceInfo;
			_productName = productName;
			_deviceName = productName;
			_deviceType = deviceType;
		}
	}

	public static PhysicalDevice CreatePhysicalDevice(PhysicalDeviceInfo info, CommManager commManager)
	{
		PhysicalDevice physicalDevice = new PhysicalDevice(info);
		foreach (VirtualDeviceInfo virtualDeviceInfo in info.VirtualDeviceInfos)
		{
			CreateVirtualDevice(virtualDeviceInfo, physicalDevice, commManager);
		}
		return physicalDevice;
	}

	public static XDevice CreateVirtualDevice(VirtualDeviceInfo info, PhysicalDevice parentDevice, CommManager commManager)
	{
		DeviceDescriptor deviceDescriptor = GetDeviceDescriptor(info);
		return CreateLogicalDevice(deviceDescriptor, parentDevice, commManager);
	}

	public static string GetProductName(VirtualDeviceInfo info)
	{
		return GetDeviceDescriptor(info).ProductName;
	}

	private static DeviceDescriptor GetDeviceDescriptor(VirtualDeviceInfo info)
	{
		if (info.MessageHeader.ManufID == ManufacturerID.DigiTech)
		{
			switch (info.MessageHeader.FamilyID)
			{
			case FamilyID.XFloorProcessor:
				return info.MessageHeader.ProductID switch
				{
					ProductID.Rpx400 => new DeviceDescriptor(info, RPx400Device.Name, typeof(RPx400Device)), 
					ProductID.Vx400 => new DeviceDescriptor(info, Vx400Device.Name, typeof(Vx400Device)), 
					ProductID.Gnx4 => new DeviceDescriptor(info, Gnx4Device.Name, typeof(Gnx4Device)), 
					ProductID.Gnx3000 => new DeviceDescriptor(info, Gnx3kDevice.Name, typeof(Gnx3kDevice)), 
					_ => throw new ArgumentException(string.Concat("Product ", info.MessageHeader.ProductID, " is not supported")), 
				};
			case FamilyID.RPFloorProcessor:
				return info.MessageHeader.ProductID switch
				{
					ProductID.RP1000 => new DeviceDescriptor(info, RP1000Device.Name, typeof(RP1000Device)), 
					ProductID.RP500 => new DeviceDescriptor(info, RP500Device.Name, typeof(RP500Device)), 
					ProductID.Gnx4 => new DeviceDescriptor(info, RP350Device.Name, typeof(RP350Device)), 
					ProductID.Vx400 => new DeviceDescriptor(info, RP250Device.Name, typeof(RP250Device)), 
					ProductID.Rpx400 => new DeviceDescriptor(info, RP150Device.Name, typeof(RP150Device)), 
					ProductID.RP355 => new DeviceDescriptor(info, RP355Device.Name, typeof(RP355Device)), 
					ProductID.RP255 => new DeviceDescriptor(info, RP255Device.Name, typeof(RP255Device)), 
					ProductID.RP155 => new DeviceDescriptor(info, RP155Device.Name, typeof(RP155Device)), 
					_ => throw new ArgumentException(string.Concat("Product ", info.MessageHeader.ProductID, " is not supported")), 
				};
			case FamilyID.GSPRack:
			{
				ProductID productID = info.MessageHeader.ProductID;
				if (productID == ProductID.Rpx400)
				{
					return new DeviceDescriptor(info, GSP1101Device.Name, typeof(GSP1101Device));
				}
				throw new ArgumentException(string.Concat("Product ", info.MessageHeader.ProductID, " is not supported"));
			}
			default:
				throw new ArgumentException(string.Concat("Family ", info.MessageHeader.FamilyID, " is not supported"));
			}
		}
		if (info.MessageHeader.ManufID == ManufacturerID.Lexicon)
		{
			FamilyID familyID = info.MessageHeader.FamilyID;
			if (familyID == FamilyID.LexiconProFxProcessor)
			{
				return info.MessageHeader.ProductID switch
				{
					ProductID.Rpx400 => new DeviceDescriptor(info, Mx200Device.Name, typeof(Mx200Device)), 
					ProductID.RP500 => new DeviceDescriptor(info, Mx300Device.Name, typeof(Mx300Device)), 
					ProductID.Vx400 => new DeviceDescriptor(info, Mx400DualStereoDevice.Name, typeof(Mx400DualStereoDevice)), 
					ProductID.Gnx4 => new DeviceDescriptor(info, Mx400StereoDevice.Name, typeof(Mx400StereoDevice)), 
					ProductID.Gnx3000 => new DeviceDescriptor(info, Mx400SurroundDevice.Name, typeof(Mx400SurroundDevice)), 
					_ => throw new ArgumentException(string.Concat("Product ", info.MessageHeader.ProductID, " is not supported")), 
				};
			}
			throw new ArgumentException(string.Concat("Family ", info.MessageHeader.FamilyID, " is not supported"));
		}
		throw new ArgumentException(string.Concat("Manufacturer ", info.MessageHeader.ManufID, " is not supported"));
	}

	private static XDevice CreateLogicalDevice(DeviceDescriptor deviceDesc, PhysicalDevice parentDevice, CommManager commManager)
	{
		try
		{
			return (XDevice)Activator.CreateInstance(deviceDesc.DeviceType, commManager, parentDevice, deviceDesc.DeviceInfo);
		}
		catch (TargetInvocationException ex)
		{
			if (ex.InnerException != null)
			{
				throw ex.InnerException;
			}
			throw ex;
		}
	}
}
