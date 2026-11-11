using System;
using System.Collections.Generic;
using System.Drawing;
using Hmg.Comm;
using Hmg.Windows.Framework;

namespace Hmg.Device;

public class PhysicalDevice
{
	private List<XDevice> _virtualDevices;

	private PhysicalDeviceInfo _info;

	public List<XDevice> VirtualDevices => _virtualDevices;

	public PhysicalDeviceInfo Info => _info;

	public FirmwareVersion FirmwareVersion
	{
		get
		{
			if (_virtualDevices.Count > 0)
			{
				return _virtualDevices[0].FirmwareVersion;
			}
			throw new InvalidOperationException("Virtual device(s) must be created first");
		}
	}

	public ProtocolVersion Protocol
	{
		get
		{
			if (_virtualDevices.Count > 0)
			{
				return _virtualDevices[0].Protocol;
			}
			throw new InvalidOperationException("Virtual device(s) must be created first");
		}
	}

	public Image IconImage
	{
		get
		{
			if (_virtualDevices.Count == 0)
			{
				throw new InvalidOperationException("Physical device must contain at least one virtual device");
			}
			return _virtualDevices[0].IconImage;
		}
	}

	public event EventHandler InstanceNameChanged;

	public PhysicalDevice(PhysicalDeviceInfo info)
	{
		_virtualDevices = new List<XDevice>();
		_info = info;
	}

	public void SetInstanceName(string name)
	{
		if (_virtualDevices.Count == 0)
		{
			throw new InvalidOperationException("Virtual device(s) must be created first");
		}
		try
		{
			_virtualDevices[0].SetPhysicalDeviceInstanceName(name);
			_info.InstanceName = name;
			OnInstanceNameChanged();
		}
		catch (Exception ex)
		{
			ExceptionMessageBox.Show(ex.Message);
		}
	}

	public void OnInstanceNameChanged()
	{
		if (this.InstanceNameChanged != null)
		{
			this.InstanceNameChanged(this, EventArgs.Empty);
		}
	}

	public override string ToString()
	{
		return _info.ToString();
	}

	internal void OnBulkDumpRestored()
	{
		foreach (XDevice virtualDevice in VirtualDevices)
		{
			virtualDevice.OnBulkDumpRestored();
		}
	}
}
