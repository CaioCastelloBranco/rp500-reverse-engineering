using Hmg.Comm;

namespace Hmg.Device.Mx;

public class Mx400SurroundDevice : MX400DeviceBase
{
	public new static string Name => "MX400 - Surround";

	public Mx400SurroundDevice(CommManager comm, PhysicalDevice parentDevice, VirtualDeviceInfo info)
		: base(comm, parentDevice, info, Name)
	{
	}

	public override XPreset CreatePreset(ProcedureInMessage[] msgs, ProtocolVersion protocolVersion)
	{
		XPreset xPreset = new Mx400SurroundPreset(base.GlobalTempoDisplayModeParam);
		xPreset.Load(msgs, protocolVersion);
		return xPreset;
	}

	public override XPreset CreatePreset()
	{
		return new Mx400SurroundPreset(base.GlobalTempoDisplayModeParam);
	}
}
