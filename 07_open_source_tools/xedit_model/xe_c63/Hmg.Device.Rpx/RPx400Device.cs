using System.Drawing;
using Hmg.Comm;
using Hmg.Device.Library;
using Hmg.Parameter;

namespace Hmg.Device.Rpx;

public class RPx400Device : XDevice
{
	public new static string Name => "RPx400";

	public override bool SupportsPresetReorder => base.FirmwareVersion >= new FirmwareVersion(1, 1);

	public RPx400Device(CommManager comm, PhysicalDevice parentDevice, VirtualDeviceInfo info)
		: base(comm, parentDevice, info, Name, 12, 6, new Icon(typeof(RPx400Device), "Rpx400.ico").ToBitmap())
	{
		BankLibNode bankLibNode = new BankLibNode("Artist", Bank.Artist);
		base.LibraryNode.Nodes.Add(bankLibNode);
		LoadBank(bankLibNode);
	}

	protected override void CreateGlobalParams()
	{
		new TablePrmConverter(new string[2] { "Off", "On" });
		ParamConverter converter = new ValuePrmConverter(0u, 99u);
		new ValuePrmConverter(0u, 98u, 1f, 1f);
		Param param = new Param(new ParamAddress(ParamID.TunerReference_1), "Tuner Reference", new TablePrmConverter(new string[4] { "A=Gb", "A=G", "A=Ab", "A=440Hz" }));
		base.GlobalParams.AddParam(param);
		ParamConverter converter2 = new TablePrmConverter(new string[4] { "Off", "Dry", "Reverb", "Effects" });
		Param param2 = new Param(new ParamAddress(ParamID.MicRouting_1), "Mic Routing", converter2);
		base.GlobalParams.AddParam(param2);
		Param param3 = new Param(new ParamAddress(ParamID.LineRouting_1), "Line Routing", converter2);
		base.GlobalParams.AddParam(param3);
		Param param4 = new Param(new ParamAddress(ParamID.UsbChan12Routing_1), "USB 1&2 Routing", new TablePrmConverter(new string[10] { "Stereo", "Mono", "Mono + dry guitar", "Mono + mic", "Dry guitar + mic", "Dry line", "Dry guitar", "Dry mic", "Drums", "Reamp" }));
		base.GlobalParams.AddParam(param4);
		Param param5 = new Param(new ParamAddress(ParamID.UsbChan34Routing_1), "USB 3&4 Routing", new TablePrmConverter(new string[6] { "Off", "Dry guitar + dry mic", "Dry line", "Dry guitar", "Dry mic", "Drums" }));
		base.GlobalParams.AddParam(param5);
		Param param6 = new Param(new ParamAddress(ParamID.OutputRouting_1), "Playback", new TablePrmConverter(new string[6] { "Speaker comp. off", "Speaker comp. XLR", "Speaker comp. 1/4", "Speaker comp. all", "Split 1", "Split 2" }));
		base.GlobalParams.AddParam(param6);
		Param param7 = new Param(new ParamAddress(ParamID.MidiChannel_1), "MIDI Channel", new ParamConverter[2]
		{
			new ValuePrmConverter(0u, 15u, 1f, 1f),
			new TablePrmConverter(16u, new string[2] { "Omni", "Off" })
		});
		base.GlobalParams.AddParam(param7);
		ParamConverter converter3 = new ValuePrmConverter(0u, 30u, 1f, -6f, 1f, 0f, "", "", "dB", "");
		Param param8 = new Param(new ParamAddress(ParamID.UsbChan12Trim_n6_24), "USB 1&2 Trim", converter3);
		base.GlobalParams.AddParam(param8);
		Param param9 = new Param(new ParamAddress(ParamID.UsbChan34Trim_n6_24), "USB 3&4 Trim", converter3);
		base.GlobalParams.AddParam(param9);
		Param param10 = new Param(new ParamAddress(ParamID.UsbMix_u50_d50), "Playback Mix", new ParamConverter[2]
		{
			new ValuePrmConverter(0u, 49u, 1f, 0f, 1f, 0f, "", "USB ", "", ""),
			new ValuePrmConverter(50u, 100u, -1f, 100f, 1f, 0f, "", "RPx ", "", "")
		});
		base.GlobalParams.AddParam(param10);
		Param param11 = new Param(new ParamAddress(ParamID.MasterLevel_0_99), "Master Level", converter);
		base.GlobalParams.AddParam(param11);
		Param param12 = new Param(new ParamAddress(ParamID.Pedal1Position_0_255), "Pedal Position", new ValuePrmConverter(0u, 255u));
		base.GlobalParams.AddParam(param12);
		base.CreateGlobalParams();
	}

	public override XPreset CreatePreset(ProcedureInMessage[] msgs, ProtocolVersion protocolVersion)
	{
		XPreset xPreset = new Rpx400Preset();
		xPreset.Load(msgs, protocolVersion);
		return xPreset;
	}

	public override XPreset CreatePreset()
	{
		return new Rpx400Preset();
	}
}
