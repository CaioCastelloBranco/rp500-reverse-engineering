using System.Drawing;
using Hmg.Comm;
using Hmg.Parameter;

namespace Hmg.Device.Mx;

public class Mx200Device : XDevice
{
	public new static string Name => "MX200";

	public Mx200Device(CommManager comm, PhysicalDevice parentDevice, VirtualDeviceInfo info)
		: base(comm, parentDevice, info, Name, 20, 16, new Icon(typeof(Mx200Device), "MX200.ico").ToBitmap())
	{
	}

	protected override void CreateGlobalParams()
	{
		ParamConverter converter = new TablePrmConverter(new string[2] { "On", "Off" });
		Param param = new Param(new ParamAddress(ParamID.MidiChannel_1), "MIDI Channel", new ParamConverter[2]
		{
			new ValuePrmConverter(0u, 15u, 1f, 1f),
			new TablePrmConverter(16u, new string[2] { "Omni", "Off" })
		});
		base.GlobalParams.AddParam(param);
		Param param2 = new Param(new ParamAddress(ParamID.ProgramAutoLoadEnable_1), "Auto Load", converter);
		base.GlobalParams.AddParam(param2);
		Param param3 = new Param(new ParamAddress(ParamID.InputSelect_A_D), "Input Select", new TablePrmConverter(new string[2] { "Analog", "Digital" }));
		base.GlobalParams.AddParam(param3);
		Param param4 = new Param(new ParamAddress(ParamID.DigitalDryTrackOutEnable_1), "Dry Track", converter);
		base.GlobalParams.AddParam(param4);
		Param param5 = new Param(new ParamAddress(ParamID.AuditionSampleSelect_1), "Audition Sample", new TablePrmConverter(new string[8] { "All", "1", "2", "3", "4", "5", "6", "7" }));
		base.GlobalParams.AddParam(param5);
		Param param6 = new Param(new ParamAddress(ParamID.MidiTempoSyncActive_1), "MIDI Sync", converter);
		base.GlobalParams.AddParam(param6);
		base.CreateGlobalParams();
	}

	public override XPreset CreatePreset(ProcedureInMessage[] msgs, ProtocolVersion protocolVersion)
	{
		XPreset xPreset = new Mx200Preset();
		xPreset.Load(msgs, protocolVersion);
		return xPreset;
	}

	public override XPreset CreatePreset()
	{
		return new Mx200Preset();
	}
}
