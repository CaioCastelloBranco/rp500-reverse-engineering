using System.Drawing;
using System.Runtime.InteropServices;
using Hmg.Comm;
using Hmg.Parameter;

namespace Hmg.Device.RP;

public class RP1000Device : XDevice
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct SimpleParamValues
	{
		public const int On = 1;

		public const int Off = 0;
	}

	public new const int MaxPresetNameLength = 16;

	public const int MidiPresetMapCount = 128;

	public const int ControllerCount = 16;

	public const int LoopModeEffects = 0;

	public const int LoopModeExtPreOnly = 1;

	public const int LoopModeIntExtPre = 2;

	public const int GlobalCabModeLocal = 0;

	public const int GlobalCabModeGlobal = 1;

	public const int TargetInputMixer = 3;

	private const int _globalParamsCapacity = 170;

	public new static string Name => "RP1000";

	public RP1000Device(CommManager comm, PhysicalDevice parentDevice, VirtualDeviceInfo info)
		: base(comm, parentDevice, info, Name, 170, 16, new Bitmap(typeof(RP1000Device), "RPlogo.png"))
	{
	}

	protected override void CreateGlobalParams()
	{
		ParamConverter converter = new TablePrmConverter(new string[2] { "Off", "On" });
		new ValuePrmConverter(0u, 99u);
		ParamConverter converter2 = new ValuePrmConverter(-12f, 24f, 1f, "dB");
		Param param = new Param(new ParamAddress(ParamID.TunerReference_1), "Tuner Reference", new TablePrmConverter(new string[4] { "A=Gb", "A=G", "A=Ab", "A=440Hz" }));
		base.GlobalParams.AddParam(param);
		Param param2 = new Param(new ParamAddress(ParamID.UsbChan12Trim_n12_24), "USB Record Level", converter2);
		base.GlobalParams.AddParam(param2);
		UserParamConverter converter3 = new UserParamConverter(0u, 100u, UsbMixConverterCallback);
		Param param3 = new Param(new ParamAddress(ParamID.UsbMix_u50_d50), "USB Playback Mix", converter3);
		base.GlobalParams.AddParam(param3);
		Param param4 = new Param(new ParamAddress(ParamID.Pedal1Position_0_255), "Pedal Position", new ValuePrmConverter(0u, 255u));
		base.GlobalParams.AddParam(param4);
		Param param5 = new Param(new ParamAddress(ParamID.GlobalAmpBypass), "Global Amp Bypass", new TablePrmConverter(new string[2] { "Enabled", "Bypassed" }));
		base.GlobalParams.AddParam(param5);
		Param param6 = new Param(new ParamAddress(ParamID.PerformanceFSMode_1), "Footswitch Mode", new TablePrmConverter(new string[2] { "Preset", "Stompbox" }));
		base.GlobalParams.AddParam(param6);
		Param param7 = new Param(new ParamAddress(ParamID.AmpLoopJackSense), "Amp Loop Jack Sense", converter);
		base.GlobalParams.AddParam(param7);
		Param param8 = new Param(new ParamAddress(ParamID.StompLoopJackSense), "Stomp Loop Jack Sense", converter);
		base.GlobalParams.AddParam(param8);
		base.CreateGlobalParams();
	}

	public override XPreset CreatePreset(ProcedureInMessage[] msgs, ProtocolVersion protocolVersion)
	{
		XPreset xPreset = new RP1000Preset(this);
		xPreset.Load(msgs, protocolVersion);
		return xPreset;
	}

	public override XPreset CreatePreset()
	{
		return new RP1000Preset(this);
	}

	private string UsbMixConverterCallback(UserParamConverter sender, uint value)
	{
		if (value <= 50)
		{
			return value + "/50";
		}
		return "50/" + (100 - value);
	}
}
