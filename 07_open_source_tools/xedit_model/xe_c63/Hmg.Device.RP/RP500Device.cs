using System.Drawing;
using Hmg.Comm;
using Hmg.Parameter;

namespace Hmg.Device.RP;

public class RP500Device : XDevice
{
	public new const int MaxPresetNameLength = 10;

	public new static string Name => "RP500";

	public RP500Device(CommManager comm, PhysicalDevice parentDevice, VirtualDeviceInfo info)
		: base(comm, parentDevice, info, Name, 20, 16, new Bitmap(typeof(RP500Device), "RPlogo.png"))
	{
	}

	protected override void CreateGlobalParams()
	{
		new TablePrmConverter(new string[2] { "Off", "On" });
		new ValuePrmConverter(0u, 99u);
		Param param = new Param(new ParamAddress(ParamID.TunerReference_1), "Tuner Reference", new TablePrmConverter(new string[4] { "A=Gb", "A=G", "A=Ab", "A=440Hz" }));
		base.GlobalParams.AddParam(param);
		Param param2 = new Param(new ParamAddress(ParamID.Pedal1Position_0_255), "Pedal Position", new ValuePrmConverter(0u, 255u));
		base.GlobalParams.AddParam(param2);
		ParamConverter converter = new ValuePrmConverter(-12f, 24f, 1f, "dB");
		Param param3 = new Param(new ParamAddress(ParamID.UsbChan12Trim_n12_24), "USB 1-2 Level", converter);
		base.GlobalParams.AddParam(param3);
		Param param4 = new Param(new ParamAddress(ParamID.UsbMix_u50_d50), "USB Play Mix", new ParamConverter[2]
		{
			new ValuePrmConverter(0u, 49u, 1f, 0f, 1f, 0f, "", "", "", ""),
			new ValuePrmConverter(50u, 100u, -1f, 100f, 1f, 0f, "", "", "", "")
		});
		base.GlobalParams.AddParam(param4);
		Param param5 = new Param(new ParamAddress(ParamID.GlobalAmpBypass), "Global Amp Bypass", new TablePrmConverter(new string[2] { "Enabled", "Bypassed" }));
		base.GlobalParams.AddParam(param5);
		Param param6 = new Param(new ParamAddress(ParamID.PerformanceFSMode_1), "Footswitch Mode", new TablePrmConverter(new string[2] { "Preset", "Stompbox" }));
		base.GlobalParams.AddParam(param6);
		base.CreateGlobalParams();
	}

	public override XPreset CreatePreset(ProcedureInMessage[] msgs, ProtocolVersion protocolVersion)
	{
		XPreset xPreset = new RP500Preset();
		xPreset.Load(msgs, protocolVersion);
		return xPreset;
	}

	public override XPreset CreatePreset()
	{
		return new RP500Preset();
	}
}
