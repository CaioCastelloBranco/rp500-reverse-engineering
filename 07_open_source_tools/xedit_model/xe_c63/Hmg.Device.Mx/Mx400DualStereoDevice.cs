using Hmg.Comm;

namespace Hmg.Device.Mx;

public class Mx400DualStereoDevice : MX400DeviceBase
{
	public new static string Name => "MX400 - Dual Stereo";

	public Mx400DualStereoDevice(CommManager comm, PhysicalDevice parentDevice, VirtualDeviceInfo info)
		: base(comm, parentDevice, info, Name)
	{
	}

	public override XPreset CreatePreset(ProcedureInMessage[] msgs, ProtocolVersion protocolVersion)
	{
		XPreset xPreset = new Mx400DualStereoPreset(base.GlobalTempoDisplayModeParam);
		xPreset.Load(msgs, protocolVersion);
		return xPreset;
	}

	public override XPreset CreatePreset()
	{
		return new Mx400DualStereoPreset(base.GlobalTempoDisplayModeParam);
	}
}
