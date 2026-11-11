using System.Drawing;
using Hmg.Comm;
using Hmg.Parameter;

namespace Hmg.Device.Mx;

public class Mx300Device : XDevice
{
	public new const int MaxPresetNameLength = 16;

	public const short ArchiveSchemaVersion = 2;

	private Param _delayTimeDisplayMode;

	public new static string Name => "MX300";

	protected Param GlobalTempoDisplayModeParam => _delayTimeDisplayMode;

	public Mx300Device(CommManager comm, PhysicalDevice parentDevice, VirtualDeviceInfo info)
		: base(comm, parentDevice, info, Name, 17, 16, new Bitmap(typeof(Mx300Device), "Mx400.png"))
	{
	}

	protected override void CreateGlobalParams()
	{
		ParamConverter converter = new TablePrmConverter(new string[2] { "Off", "On" });
		ParamConverter[] converters = new ParamConverter[2]
		{
			new ValuePrmConverter(0u, 15u, 1f, 1f),
			new TablePrmConverter(16u, new string[2] { "Omni", "Off" })
		};
		ParamConverter converter2 = new TablePrmConverter(new string[1] { "Analog Mono (L), Analog Stereo, Digital" });
		ParamConverter converter3 = new TablePrmConverter(new string[2] { "Analog Mono (L)", "Analog Stereo" });
		ParamConverter converter4 = new TablePrmConverter(new string[2] { "Processed", "Dry" });
		ParamConverter converter5 = new TablePrmConverter(new string[12]
		{
			"Bypass", "Bypass 1", "Bypass 2", "Tempo", "Tempo 1", "Tempo 2", "Program Up", "Program Down", "Program A Up", "Program A Down",
			"Program B Up", "Program B Down"
		});
		Param param = new Param(new ParamAddress(ParamID.LcdContrast_1_16), "LCD Contrast", new ValuePrmConverter(1f, 16f, 1f));
		base.GlobalParams.AddParam(param);
		Param param2 = new Param(new ParamAddress(ParamID.ProgramAutoLoadEnable_1), "Program Auto Load", converter);
		base.GlobalParams.AddParam(param2);
		Param param3 = new Param(new ParamAddress(ParamID.OutputLevel_n10_4dBu), "Output Level", new TablePrmConverter(new string[2] { "-10dBV", "+4dBu" }));
		base.GlobalParams.AddParam(param3);
		Param param4 = new Param(new ParamAddress(ParamID.InputSelect_1_1), "Input Select", converter2);
		base.GlobalParams.AddParam(param4);
		Param param5 = new Param(new ParamAddress(ParamID.OutputSelect_1_1), "Output Select", converter3);
		base.GlobalParams.AddParam(param5);
		Param param6 = new Param(new ParamAddress(ParamID.DigitalOutputMode_1_1), "Digital Output Mode", converter4);
		base.GlobalParams.AddParam(param6);
		Param param7 = new Param(new ParamAddress(ParamID.ClockSource_1), "Clock Source", new TablePrmConverter(new string[3] { "44.1kHz", "48kHz", "Digital" }));
		base.GlobalParams.AddParam(param7);
		Param param8 = new Param(new ParamAddress(ParamID.BypassMode_1), "Bypass Mode", new TablePrmConverter(new string[4] { "Dry", "Mute", "Input Dry", "Input Mute" }));
		base.GlobalParams.AddParam(param8);
		Param param9 = new Param(new ParamAddress(ParamID.MidiChannel_1), "MIDI Channel", converters);
		base.GlobalParams.AddParam(param9);
		_delayTimeDisplayMode = new Param(new ParamAddress(ParamID.DelayTimeDisplayMode_1), "Delay Time Display", new TablePrmConverter(new string[2] { "Time", "BPM" }));
		base.GlobalParams.AddParam(_delayTimeDisplayMode);
		Param param10 = new Param(new ParamAddress(ParamID.FootswitchAMode), "Footswitch A Mode", converter5);
		base.GlobalParams.AddParam(param10);
		Param param11 = new Param(new ParamAddress(ParamID.FootswitchBMode), "Footswitch B Mode", converter5);
		base.GlobalParams.AddParam(param11);
		Param param12 = new Param(new ParamAddress(ParamID.GlobalBypass_1), "Global Bypass", new TablePrmConverter(new string[2] { "Enabled", "Bypassed" }));
		base.GlobalParams.AddParam(param12);
		Param param13 = new Param(new ParamAddress(ParamID.MidiClockSyncEnable_1), "MIDI Clock Sync", converter);
		base.GlobalParams.AddParam(param13);
		Param param14 = new Param(new ParamAddress(ParamID.MidiTempoSyncActive_1), "MIDI Tempo Sync Active", converter);
		base.GlobalParams.AddParam(param14);
		Param param15 = new Param(new ParamAddress(ParamID.MidiCCEnable_1), "MIDI CC Enable", converter);
		base.GlobalParams.AddParam(param15);
		Param param16 = new Param(new ParamAddress(ParamID.MidiPrgChangeEnable_1), "MIDI Program Change Enable", converter);
		base.GlobalParams.AddParam(param16);
		base.CreateGlobalParams();
	}

	public override XPreset CreatePreset(ProcedureInMessage[] msgs, ProtocolVersion protocolVersion)
	{
		XPreset xPreset = new Mx300Preset(GlobalTempoDisplayModeParam);
		xPreset.Load(msgs, protocolVersion);
		return xPreset;
	}

	public override XPreset CreatePreset()
	{
		return new Mx300Preset(GlobalTempoDisplayModeParam);
	}
}
