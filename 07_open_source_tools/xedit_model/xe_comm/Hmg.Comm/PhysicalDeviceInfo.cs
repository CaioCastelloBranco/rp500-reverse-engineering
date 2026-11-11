using System;
using System.Collections.Generic;

namespace Hmg.Comm;

public class PhysicalDeviceInfo
{
	private IPort _port;

	private ManufacturerID _manufID;

	private ProductID _productID;

	private string _productName;

	private string _instanceName;

	private Guid _guid;

	private List<VirtualDeviceInfo> _virtualDeviceInfos;

	private bool _canRename;

	private bool _supportsGuid;

	public bool SupportsGuid => _supportsGuid;

	public bool CanRename => _canRename;

	public string InstanceName
	{
		get
		{
			return _instanceName;
		}
		set
		{
			if (!_canRename)
			{
				throw new NotSupportedException("This device does not support renaming");
			}
			_instanceName = value;
		}
	}

	public IPort Port
	{
		get
		{
			return _port;
		}
		set
		{
			_port = value;
		}
	}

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

	public string ProductName
	{
		get
		{
			return _productName;
		}
		set
		{
			_productName = value;
		}
	}

	public List<VirtualDeviceInfo> VirtualDeviceInfos => _virtualDeviceInfos;

	public Guid Guid
	{
		get
		{
			return _guid;
		}
		set
		{
			if (!_supportsGuid)
			{
				throw new NotSupportedException("The device does not support a GUID");
			}
			_guid = value;
		}
	}

	public PhysicalDeviceInfo(IPort port, ManufacturerID manufID, ProductID productID, string productName, string instanceName, bool canRename)
	{
		_port = port;
		_manufID = manufID;
		_productID = productID;
		_productName = productName;
		_instanceName = instanceName;
		_virtualDeviceInfos = new List<VirtualDeviceInfo>();
		_canRename = canRename;
		_supportsGuid = false;
	}

	public PhysicalDeviceInfo(IPort port, ManufacturerID manufID, ProductID productID, string productName, string instanceName, bool canRename, Guid guid, bool supportsGuid)
		: this(port, manufID, productID, productName, instanceName, canRename)
	{
		_guid = guid;
		_supportsGuid = supportsGuid;
	}

	public override string ToString()
	{
		if (!string.IsNullOrEmpty(_instanceName))
		{
			return _productName + " (" + _instanceName + ")";
		}
		return _productName;
	}
}
