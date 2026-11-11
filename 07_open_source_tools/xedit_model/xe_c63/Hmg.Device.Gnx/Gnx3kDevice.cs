using System.Drawing;
using Hmg.Comm;
using Hmg.Device.Library;
using Hmg.Parameter;

namespace Hmg.Device.Gnx;

public class Gnx3kDevice : GenetxDevice
{
	public new static string Name => "GNX3000";

	public override bool SupportsPresetReorder => base.FirmwareVersion >= new FirmwareVersion(1, 1);

	public Gnx3kDevice(CommManager comm, PhysicalDevice parentDevice, VirtualDeviceInfo info)
		: base(comm, parentDevice, info, Name, 12, 10, new Icon(typeof(Gnx3kDevice), "GNX4.ico").ToBitmap(), GenetxVersion.Version2)
	{
		CreateFactory2Bank();
	}

	protected override void CreateGlobalParams()
	{
		ParamConverter converter = new TablePrmConverter(new string[2] { "Off", "On" });
		new ValuePrmConverter(0u, 99u);
		ParamConverter converter2 = new TablePrmConverter(new string[4] { "Off", "Dry", "Reverb", "Effects" });
		Param param = new Param(new ParamAddress(ParamID.TunerReference_1), "Tuner Reference", new TablePrmConverter(new string[4] { "A=Gb", "A=G", "A=Ab", "A=440Hz" }));
		base.GlobalParams.AddParam(param);
		Param param2 = new Param(new ParamAddress(ParamID.MicRouting_1), "Mic Routing", converter2);
		base.GlobalParams.AddParam(param2);
		Param param3 = new Param(new ParamAddress(ParamID.LineRouting_1), "Line Routing", converter2);
		base.GlobalParams.AddParam(param3);
		Param param4 = new Param(new ParamAddress(ParamID.UsbChan12Routing_4), "USB 1-2 Source", new TablePrmConverter(new string[13]
		{
			"Stereo Effects", "Stereo All", "Mono Effects", "Mono All", "Sum + Dry Guitar", "Sum + Mic", "Dry Guitar + Mic", "Dry Line", "Dry Guitar", "Dry Mic",
			"Stereo Drums", "Mono Drums", "Reamp"
		}));
		base.GlobalParams.AddParam(param4);
		Param param5 = new Param(new ParamAddress(ParamID.UsbChan34Routing_3), "USB 3-4 Source", new TablePrmConverter(new string[7] { "USB Off", "Dry Guitar + Mic", "Dry Line", "Dry Guitar", "Dry Mic", "Stereo Drums", "Mono Drums" }));
		base.GlobalParams.AddParam(param5);
		Param param6 = new Param(new ParamAddress(ParamID.OutputRouting_3), "Output Setup", new TablePrmConverter(new string[6] { "Stereo All", "Mono All", "Mono 1/4", "Mono XLR", "Split 1", "Split 2" }));
		base.GlobalParams.AddParam(param6);
		Param param7 = new Param(new ParamAddress(ParamID.MidiChannel_1), "MIDI Channel", new ParamConverter[2]
		{
			new ValuePrmConverter(0u, 15u, 1f, 1f),
			new TablePrmConverter(16u, new string[2] { "Omni", "Off" })
		});
		base.GlobalParams.AddParam(param7);
		ParamConverter converter3 = new ValuePrmConverter(-12f, 24f, 1f, "dB");
		Param param8 = new Param(new ParamAddress(ParamID.UsbChan12Trim_n12_24), "USB 1-2 Level", converter3);
		base.GlobalParams.AddParam(param8);
		Param param9 = new Param(new ParamAddress(ParamID.UsbChan34Trim_n12_24), "USB 3-4 Level", converter3);
		base.GlobalParams.AddParam(param9);
		Param param10 = new Param(new ParamAddress(ParamID.UsbMix_u50_d50), "USB Play Mix", new ParamConverter[2]
		{
			new ValuePrmConverter(0u, 49u, 1f, 0f, 1f, 0f, "", "USB ", "", ""),
			new ValuePrmConverter(50u, 100u, -1f, 100f, 1f, 0f, "", "GNX4 ", "", "")
		});
		base.GlobalParams.AddParam(param10);
		Param param11 = new Param(new ParamAddress(ParamID.Pedal1Position_0_255), "Pedal Position", new ValuePrmConverter(0u, 255u));
		base.GlobalParams.AddParam(param11);
		Param param12 = new Param(new ParamAddress(ParamID.FootswitchMode_1), "Footswitch Mode", new TablePrmConverter(new string[3] { "Bank", "Preset", "Effects" }));
		base.GlobalParams.AddParam(param12);
		Param param13 = new Param(new ParamAddress(ParamID.MidiMergeHwEnable_1), "MIDI Merge", converter);
		base.GlobalParams.AddParam(param13);
		Param param14 = new Param(new ParamAddress(ParamID.PresetBounce_1), "Preset Bounce", converter);
		base.GlobalParams.AddParam(param14);
		Param param15 = new Param(new ParamAddress(ParamID.VolPedalUpdate_1), "Volume Pedal Update", converter);
		base.GlobalParams.AddParam(param15);
		Param param16 = new Param(new ParamAddress(ParamID.DrumMidiTxEnable_1), "Drum MIDI Out Enable", converter);
		base.GlobalParams.AddParam(param16);
		Param param17 = new Param(new ParamAddress(ParamID.DrumKitDefaultEnable_1), "Drum Kit Default Enable", converter);
		base.GlobalParams.AddParam(param17);
		Param param18 = new Param(new ParamAddress(ParamID.HandsFreeDefault_1), "Hands-Free Default", new TablePrmConverter(new string[2] { "USB", "Compact Flash" }));
		base.GlobalParams.AddParam(param18);
		Param param19 = new Param(new ParamAddress(ParamID.SpeakerCompXLR_1), "XLR Speaker Comp.", converter);
		base.GlobalParams.AddParam(param19);
		Param param20 = new Param(new ParamAddress(ParamID.SpeakerCompLine_1), "1/4\" Speaker Comp.", converter);
		base.GlobalParams.AddParam(param20);
		base.CreateGlobalParams();
	}

	public override XPreset CreatePreset()
	{
		return new Gnx3kPreset(this);
	}

	public override XPreset CreatePreset(ProcedureInMessage[] msgs, ProtocolVersion protocolVersion)
	{
		XPreset xPreset = new Gnx3kPreset(this);
		xPreset.Load(msgs, protocolVersion);
		return xPreset;
	}

	private void CreateFactory2Bank()
	{
		base.LibraryNode.Nodes[1].Name = "Factory 1";
		BankLibNode bankLibNode = new BankLibNode("Factory 2", Bank.Factory2);
		bankLibNode.PresetNameChanged += base.BankPresetRenamed;
		LoadBank(bankLibNode);
		base.LibraryNode.Nodes.Add(bankLibNode);
	}
}
