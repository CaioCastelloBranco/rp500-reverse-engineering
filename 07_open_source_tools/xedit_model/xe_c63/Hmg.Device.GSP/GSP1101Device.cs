using System;
using System.Drawing;
using Hmg.Comm;
using Hmg.Parameter;

namespace Hmg.Device.GSP;

public class GSP1101Device : XDevice
{
	public new const int MaxPresetNameLength = 16;

	public const int MidiPresetMapCount = 128;

	public const int ControllerCount = 16;

	public const int MidiOutPresetMapCount = 198;

	public const int LoopModeEffects = 0;

	public const int LoopModeExtPreOnly = 1;

	public const int LoopModeIntExtPre = 2;

	public const int GlobalCabModeLocal = 0;

	public const int GlobalCabModeGlobal = 1;

	public const int TargetInputMixer = 3;

	private const int _globalParamsCapacity = 170;

	public new static string Name => "GSP1101";

	public GSP1101Device(CommManager comm, PhysicalDevice parentDevice, VirtualDeviceInfo info)
		: base(comm, parentDevice, info, Name, 170, 16, new Bitmap(typeof(GSP1101Device), "GSPicon.png"))
	{
	}

	protected override void CreateGlobalParams()
	{
		ParamConverter converter = new TablePrmConverter(new string[2] { "Off", "On" });
		ParamConverter converter2 = new ValuePrmConverter(0u, 99u);
		ParamConverter converter3 = new ValuePrmConverter(-12f, 24f, 1f, "dB");
		Param param = new Param(new ParamAddress(ParamID.TunerReference_1), "Tuner Reference", new TablePrmConverter(new string[4] { "A=Gb", "A=G", "A=Ab", "A=440Hz" }));
		base.GlobalParams.AddParam(param);
		Param param2 = new Param(new ParamAddress(ParamID.UsbChan12Trim_n12_24), "USB Record Level", converter3);
		base.GlobalParams.AddParam(param2);
		UserParamConverter converter4 = new UserParamConverter(0u, 100u, UsbMixConverterCallback);
		Param param3 = new Param(new ParamAddress(ParamID.UsbMix_u50_d50), "USB Playback Mix", converter4);
		base.GlobalParams.AddParam(param3);
		Param param4 = new Param(new ParamAddress(ParamID.FXLoopMode_1), "Loop Mode", new TablePrmConverter(new string[3] { "Effects Loop", "External Preamp Only", "Internal/External Preamp" }));
		base.GlobalParams.AddParam(param4);
		Param param5 = new Param(new ParamAddress(ParamID.GlobalEQEnable_1), "Global EQ Enable", converter);
		base.GlobalParams.AddParam(param5);
		ParamConverter converter5 = new ValuePrmConverter(-12f, 12f, 1f, "dB");
		Param param6 = new Param(new ParamAddress(ParamID.GlobalEq100HzGain_n12_12dB), "EQ 100Hz Gain", converter5);
		base.GlobalParams.AddParam(param6);
		Param param7 = new Param(new ParamAddress(ParamID.GlobalEq400HzGain_n12_12dB), "EQ 400Hz Gain", converter5);
		base.GlobalParams.AddParam(param7);
		Param param8 = new Param(new ParamAddress(ParamID.GlobalEq800HzGain_n12_12dB), "EQ 800Hz Gain", converter5);
		base.GlobalParams.AddParam(param8);
		Param param9 = new Param(new ParamAddress(ParamID.GlobalEq1250HzGain_n12_12dB), "EQ 1.25kHz Gain", converter5);
		base.GlobalParams.AddParam(param9);
		Param param10 = new Param(new ParamAddress(ParamID.GlobalEq2000HzGain_n12_12dB), "EQ 2kHz Gain", converter5);
		base.GlobalParams.AddParam(param10);
		Param param11 = new Param(new ParamAddress(ParamID.GlobalEq4000HzGain_n12_12dB), "EQ 4kHz Gain", converter5);
		base.GlobalParams.AddParam(param11);
		Param param12 = new Param(new ParamAddress(ParamID.GlobalEq6300HzGain_n12_12dB), "EQ 6.3kHz Gain", converter5);
		base.GlobalParams.AddParam(param12);
		Param param13 = new Param(new ParamAddress(ParamID.Pedal1Position_0_255), "Pedal Position", new ValuePrmConverter(0u, 255u));
		base.GlobalParams.AddParam(param13);
		Param param14 = new Param(new ParamAddress(ParamID.MidiPrgSendEnable_1), "Midi Program Send Enable", converter);
		base.GlobalParams.AddParam(param14);
		Param param15 = new Param(new ParamAddress(ParamID.LcdContrast_1_16), "LcdContrast", new ValuePrmConverter(0u, 15u));
		base.GlobalParams.AddParam(param15);
		ParamConverter paramConverter = new TablePrmConverter(new string[5] { "None", "Expression Pedal", "FC Pedal 1", "FC Pedal 2", "FC Footswitch" });
		ParamConverter paramConverter2 = new ValuePrmConverter(paramConverter.RangeMax + 1, 0f, 127f, 1f, "F0", "MIDI CC ", "", "");
		for (byte b = 0; b < 16; b++)
		{
			Param param16 = new Param(new ParamAddress(ParamID.GlobalControllerMap_1, b), "Controller " + (b + 1), new ParamConverter[2] { paramConverter, paramConverter2 });
			base.GlobalParams.AddParam(param16);
		}
		ParamConverter paramConverter3 = new ValuePrmConverter(0u, 1f, 99f, 1f, "F0", "User ", "", "");
		ParamConverter paramConverter4 = new ValuePrmConverter(paramConverter3.RangeMax + 1, 1f, 99f, 1f, "F0", "Factory ", "", "");
		ParamConverter[] converters = new ParamConverter[2] { paramConverter3, paramConverter4 };
		for (byte b = 0; b < 128; b++)
		{
			Param param17 = new Param(new ParamAddress(ParamID.MidiPresetMap_1, b), "MIDI Preset Map" + (b + 1), converters);
			base.GlobalParams.AddParam(param17);
		}
		Param param18 = new Param(new ParamAddress(ParamID.MidiClockSyncEnable_1), "MIDI Tempo Sync Enable", converter);
		base.GlobalParams.AddParam(param18);
		Param param19 = new Param(new ParamAddress(ParamID.MidiChannel_1), "MIDI Channel", new ParamConverter[2]
		{
			new ValuePrmConverter(0u, 15u, 1f, 1f),
			new TablePrmConverter(16u, new string[2] { "Omni", "Off" })
		});
		base.GlobalParams.AddParam(param19);
		Param param20 = new Param(new ParamAddress(ParamID.MidiMergeHwEnable_1), "MIDI Merge", converter);
		base.GlobalParams.AddParam(param20);
		Param param21 = new Param(new ParamAddress(ParamID.ProgramAutoLoadEnable_1), "Program Auto Load", converter);
		base.GlobalParams.AddParam(param21);
		ParamConverter converter6 = new ValuePrmConverter(0u, 1f, 198f, 1f, "F0", "User ", "", "");
		for (byte b = 0; b < 198; b++)
		{
			Param param22 = new Param(new ParamAddress(ParamID.MidiOutPrgMapPid, b), "MIDI Out Preset Map" + (b + 1), converter6);
			base.GlobalParams.AddParam(param22);
		}
		Param param23 = new Param(new ParamAddress(ParamID.GlobalCabinetMode_1), "Cabinet Mode", converter);
		base.GlobalParams.AddParam(param23);
		Param param24 = new Param(new ParamAddress(ParamID.LineOutCabinetSoundEnable_1), "Line Out Cabinet Sound Enable", converter);
		base.GlobalParams.AddParam(param24);
		ComplexParamItem[] items = new ComplexParamItem[36]
		{
			new ComplexParamItem(571u, "Champ® 1x8"),
			new ComplexParamItem(572u, "Deluxe® 1x12"),
			new ComplexParamItem(573u, "Deluxe® Reverb 1x12"),
			new ComplexParamItem(623u, "British 1x12"),
			new ComplexParamItem(624u, "GA 1x12"),
			new ComplexParamItem(577u, "Blonde 2x12"),
			new ComplexParamItem(576u, "Twin 2x12"),
			new ComplexParamItem(613u, "British 2x12"),
			new ComplexParamItem(626u, "Jazz 2x12"),
			new ComplexParamItem(579u, "Bassman® 4x10"),
			new ComplexParamItem(614u, "British 4x12"),
			new ComplexParamItem(616u, "Greenback 4x12"),
			new ComplexParamItem(584u, "Fane 4x12"),
			new ComplexParamItem(583u, "Boutique 4x12"),
			new ComplexParamItem(622u, "Vintage 4x12"),
			new ComplexParamItem(625u, "Recto 4x12"),
			new ComplexParamItem(609u, "DigiTech® Solo 4x12"),
			new ComplexParamItem(611u, "DigiTech® Bright 2x12"),
			new ComplexParamItem(618u, "DigiTech® Metal 4x12"),
			new ComplexParamItem(619u, "DigiTech® Rock 4x12"),
			new ComplexParamItem(620u, "DigiTech® Alt 4x12"),
			new ComplexParamItem(621u, "DigiTech® Vintage 4x12"),
			new ComplexParamItem(612u, "DigiTech® Chunk 4x12"),
			new ComplexParamItem(608u, "DigiTech® Spank 2x12"),
			new ComplexParamItem(585u, "DigiTech® Spkr Comp"),
			new ComplexParamItem(570u, "Direct"),
			new ComplexParamItem(596u, "User Cab 1"),
			new ComplexParamItem(597u, "User Cab 2"),
			new ComplexParamItem(598u, "User Cab 3"),
			new ComplexParamItem(599u, "User Cab 4"),
			new ComplexParamItem(600u, "User Cab 5"),
			new ComplexParamItem(601u, "User Cab 6"),
			new ComplexParamItem(602u, "User Cab 7"),
			new ComplexParamItem(603u, "User Cab 8"),
			new ComplexParamItem(604u, "User Cab 9"),
			new ComplexParamItem(736u, "User Cab 10")
		};
		ComplexParamConverter converter7 = new ComplexParamConverter(items);
		Param param25 = new ComplexParam(new ParamAddress(ParamID.GlobalCabinetType_1), "Global Cabinet Type", converter7);
		base.GlobalParams.AddParam(param25);
		Param param26 = new Param(new ParamAddress(ParamID.UsbPbkQtrEnable_1), "USB Playback on Line Outs Enable", converter);
		base.GlobalParams.AddParam(param26);
		Param param27 = new Param(new ParamAddress(ParamID.UsbPbkXLREnable_1), "USB Playback on XLR Outs Enable", converter);
		base.GlobalParams.AddParam(param27);
		Param param28 = new Param(new ParamAddress(ParamID.XLRMode_M_S), "XLR Output Mode", new TablePrmConverter(new string[2] { "Mono", "Stereo" }));
		base.GlobalParams.AddParam(param28);
		Param param29 = new Param(new ParamAddress(ParamID.XLRLevel_0_2), "XLR Level", new TablePrmConverter(new string[3] { "+4dBu", "-10dbV", "Variable" }));
		base.GlobalParams.AddParam(param29);
		Param param30 = new Param(new ParamAddress(ParamID.GlobalWiringCfg_0_6), "Wiring Configuration", new ValuePrmConverter(0u, 6u));
		base.GlobalParams.AddParam(param30);
		ComplexParamConverter ampInputTargetAmpConverter = new ComplexParamConverter(new ComplexParamItem[10]
		{
			new ComplexParamItem(2112u, "None"),
			new ComplexParamItem(2114u, "Amer Tube Combo"),
			new ComplexParamItem(2115u, "Amer SS Combo"),
			new ComplexParamItem(2116u, "Amer Tube Stack"),
			new ComplexParamItem(2117u, "Amer SS Stack"),
			new ComplexParamItem(2120u, "Brit Tube Combo"),
			new ComplexParamItem(2122u, "Brit Class A Combo"),
			new ComplexParamItem(2121u, "Brit SS Combo"),
			new ComplexParamItem(2118u, "Brit Tube Stack"),
			new ComplexParamItem(2119u, "British SS Stack")
		});
		ComplexParamConverter powerAmpInputTargetAmpConverter = new ComplexParamConverter(new ComplexParamItem[3]
		{
			new ComplexParamItem(2112u, "None"),
			new ComplexParamItem(2123u, "Solid State Power"),
			new ComplexParamItem(2124u, "Tube Power")
		});
		ComplexParamConverter mixerInputTargetAmpConverter = new ComplexParamConverter(new ComplexParamItem[1]
		{
			new ComplexParamItem(2113u, "(Mixer)")
		});
		Param targetAmpType_1 = new ComplexParam(new ParamAddress(ParamID.TargetSystemType_1), "Target Amp Type", ampInputTargetAmpConverter);
		base.GlobalParams.AddParam(targetAmpType_1);
		Param targetInputType_1 = new Param(new ParamAddress(ParamID.TargetInputType_1), "Target Input Type", new TablePrmConverter(new string[4] { "Amp In", "Amp Loop Return", "Power Amp", "Mixer" }));
		base.GlobalParams.AddParam(targetInputType_1);
		EventHandler value = delegate
		{
			targetAmpType_1.Converters.Clear();
			switch (targetInputType_1.IndexedValue)
			{
			case 0u:
			case 1u:
				targetAmpType_1.Converters.Add(ampInputTargetAmpConverter);
				break;
			case 2u:
				targetAmpType_1.Converters.Add(powerAmpInputTargetAmpConverter);
				break;
			case 3u:
				targetAmpType_1.Converters.Add(mixerInputTargetAmpConverter);
				break;
			}
		};
		targetInputType_1.ValueChanged += value;
		ParamConverter converter8 = new TablePrmConverter(new string[2] { "Normal", "Reverse" });
		ParamConverter converter9 = new TablePrmConverter(new string[3] { "Linear", "Square", "1-Square" });
		ParamConverter converter10 = new ValuePrmConverter(0u, 128u);
		ParamConverter converter11 = new ValuePrmConverter(0u, 255u);
		Param param31 = new Param(new ParamAddress(ParamID.BpmDispEnable_1), "Display BPM Enable", converter);
		base.GlobalParams.AddParam(param31);
		Param param32 = new Param(new ParamAddress(ParamID.MidiCcRcvSync_129), "CC TEMPO", converter10);
		base.GlobalParams.AddParam(param32);
		Param param33 = new Param(new ParamAddress(ParamID.MidiCcRcvTuner_129), "CC TUNER", converter10);
		base.GlobalParams.AddParam(param33);
		Param param34 = new Param(new ParamAddress(ParamID.FcMode_1), "FC Switch Mode", converter);
		base.GlobalParams.AddParam(param34);
		Param param35 = new Param(new ParamAddress(ParamID.FcPrgBounce_1), "FC Bounce Back", converter);
		base.GlobalParams.AddParam(param35);
		Param param36 = new Param(new ParamAddress(ParamID.EnableVolumeUpdate_1), "Volume Update Enable", converter);
		base.GlobalParams.AddParam(param36);
		Param param37 = new Param(new ParamAddress(ParamID.ExtPdlPolarity_1), "Ext Pdl Polarity", converter8);
		base.GlobalParams.AddParam(param37);
		Param param38 = new Param(new ParamAddress(ParamID.FcExtPdlPolarity_1), "FC Ext Pdl Polarity", converter8);
		base.GlobalParams.AddParam(param38);
		Param param39 = new Param(new ParamAddress(ParamID.ExtPdlCurve_2), "Ext Pdl Curve", converter9);
		base.GlobalParams.AddParam(param39);
		Param param40 = new Param(new ParamAddress(ParamID.FcCcSendPdl1_129), "FC Pdl CC Send", converter10);
		base.GlobalParams.AddParam(param40);
		Param param41 = new Param(new ParamAddress(ParamID.FcCcSendPdl2_129), "FC Ext Pdl CC Send", converter10);
		base.GlobalParams.AddParam(param41);
		Param param42 = new Param(new ParamAddress(ParamID.FcCcSendFsw_129), "FC FSw CC Send", converter10);
		base.GlobalParams.AddParam(param42);
		Param param43 = new Param(new ParamAddress(ParamID.NgIpsDetectorPosition_1), "GATE/IPS Detection Input", converter);
		base.GlobalParams.AddParam(param43);
		Param param44 = new Param(new ParamAddress(ParamID.MidiCcRcvType_1), "Type of Rcv MIDI CC", converter);
		base.GlobalParams.AddParam(param44);
		Param param45 = new Param(new ParamAddress(ParamID.FcCcSendFsw_129, 106), "FC FSW6 CC Send", converter10);
		base.GlobalParams.AddParam(param45);
		Param param46 = new Param(new ParamAddress(ParamID.FcCcSendFsw_129, 107), "FC FSW7 CC Send", converter10);
		base.GlobalParams.AddParam(param46);
		Param param47 = new Param(new ParamAddress(ParamID.FcCcSendFsw_129, 108), "FC FSW8 CC Send", converter10);
		base.GlobalParams.AddParam(param47);
		Param param48 = new Param(new ParamAddress(ParamID.FcCcSendFsw_129, 109), "FC FSW9 CC Send", converter10);
		base.GlobalParams.AddParam(param48);
		Param param49 = new Param(new ParamAddress(ParamID.FcCcSendFsw_129, 120), "FC ToeSW CC Send", converter10);
		base.GlobalParams.AddParam(param49);
		Param param50 = new Param(new ParamAddress(ParamID.FcCcSendFsw_129, 121), "EXT Left CC Send", converter10);
		base.GlobalParams.AddParam(param50);
		Param param51 = new Param(new ParamAddress(ParamID.FcCcSendFsw_129, 122), "EXT Mid CC Send", converter10);
		base.GlobalParams.AddParam(param51);
		Param param52 = new Param(new ParamAddress(ParamID.FcCcSendFsw_129, 123), "EXT Right CC Send", converter10);
		base.GlobalParams.AddParam(param52);
		Param param53 = new Param(new ParamAddress(ParamID.GlDlyRvbInpMute_1), "Delay Reverb Input Mute", converter);
		base.GlobalParams.AddParam(param53);
		Param param54 = new Param(new ParamAddress(ParamID.SkipFactory_1), "Control2 Skips Factory presets", converter);
		base.GlobalParams.AddParam(param54);
		Param param55 = new Param(new ParamAddress(ParamID.CcSendExtPdl_129), "Control2 Skips Factory presets", converter10);
		base.GlobalParams.AddParam(param55);
		Param param56 = new Param(new ParamAddress(ParamID.FcCcSendFswX_256), "Control2 Skips Factory presets", converter11);
		base.GlobalParams.AddParam(param56);
		Param param57 = new Param(new ParamAddress(ParamID.FcMomentaryFswX_256), "Control2 Skips Factory presets", converter11);
		base.GlobalParams.AddParam(param57);
		Param param58 = new Param(new ParamAddress(ParamID.XLRLevel_0_99), "XLR Output Level 2", converter2);
		base.GlobalParams.AddParam(param58);
		Param param59 = new Param(new ParamAddress(ParamID.PerformanceFSMode_1), "Disable Tuner Volume Update", converter);
		base.GlobalParams.AddParam(param59);
		Param param60 = new Param(new ParamAddress(ParamID.EnInpMeter_1), "Enable Input Meter", converter);
		base.GlobalParams.AddParam(param60);
		Param param61 = new Param(new ParamAddress(ParamID.EnBypBounce_1), "Enable Bypass Bounce to Preset 99", converter);
		base.GlobalParams.AddParam(param61);
		Param param62 = new Param(new ParamAddress(ParamID.FcPrgBounceBanks_1), "FC Bounce Back between banks", converter);
		base.GlobalParams.AddParam(param62);
		Param param63 = new Param(new ParamAddress(ParamID.FcSwapRows_1), "FC swap rows", converter);
		base.GlobalParams.AddParam(param63);
		Param param64 = new Param(new ParamAddress(ParamID.MidiCcToUsb_1), "FC CCs to USB", converter);
		base.GlobalParams.AddParam(param64);
		Param param65 = new Param(new ParamAddress(ParamID.FastPedals_1), "Select Fast Link", converter);
		base.GlobalParams.AddParam(param65);
		base.CreateGlobalParams();
	}

	public override XPreset CreatePreset(ProcedureInMessage[] msgs, ProtocolVersion protocolVersion)
	{
		XPreset xPreset = new GSP1101Preset(this);
		xPreset.Load(msgs, protocolVersion);
		return xPreset;
	}

	public override XPreset CreatePreset()
	{
		return new GSP1101Preset(this);
	}

	private string UsbMixConverterCallback(UserParamConverter sender, uint value)
	{
		if (value <= 50)
		{
			return value + "/50%";
		}
		return "50/" + (100 - value) + "%";
	}
}
