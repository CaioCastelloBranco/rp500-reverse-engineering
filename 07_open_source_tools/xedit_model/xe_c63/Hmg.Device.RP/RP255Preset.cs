using System;
using Hmg.Effect;
using Hmg.Parameter;

namespace Hmg.Device.RP;

public class RP255Preset : XPreset
{
	public new const int MaxNameLength = 10;

	private const uint chorusModTypeRawValue = 891u;

	private const uint defaultChorusSpeedRawValue = 15u;

	private const uint defaultChorusDepthRawValue = 70u;

	private const uint screamerStompTypeRawValue = 1280u;

	private const uint defaultStompDriveRawValue = 50u;

	private const uint defaultStompToneRawValue = 70u;

	private const uint defaultStompLevelRawValue = 65u;

	private const uint digiCompTypeRawValue = 195u;

	private const uint defaultCompSustainRawValue = 50u;

	private const uint defaultCompToneRawValue = 50u;

	private const uint defaultCompAttackLevelRawValue = 0u;

	private const uint defaultCompLevelRawValue = 70u;

	private const uint analogDelayTypeRawValue = 1046u;

	private const uint defaultDelayTimeRawValue = 33u;

	private const uint defaultDelayRepeatsRawValue = 25u;

	private const uint defaultDelayLevelRawValue = 35u;

	private const uint defaultPresenceRawValue = 12u;

	private const uint defaultPedalMaxRawValue = 99u;

	private const int defaultVswitchMaxRawValue = 1;

	public const byte PickupPosition = 2;

	public const byte WahPosition = 3;

	public const byte CompressorPosition = 4;

	public const byte ModPitchPrePosition = 5;

	public const byte StompboxPosition = 6;

	public const byte AmpChannelPosition = 7;

	public const byte Amp1Position = 8;

	public const byte Cab1Position = 9;

	public const byte Amp2Position = 10;

	public const byte Cab2Position = 11;

	public const byte GatePosition = 12;

	public const byte PreFxThruPosition = 13;

	public const byte ModPitchPostPosition = 14;

	public const byte DelayPosition = 15;

	public const byte ReverbPosition = 16;

	public const byte PostFxThruPosition = 17;

	public const byte PresetThruPosition = 18;

	public const byte ExpPedalPosition = 19;

	public const byte VSwitchExpPedalPosition = 20;

	public const byte VSwitchPosition = 21;

	public const byte Lfo1Position = 22;

	public const byte Lfo2Position = 23;

	public const byte EQPosition = 24;

	public const byte LibCtrlPosition = 25;

	private static readonly ParamAddress defaultPedalAssignRawValue = new ParamAddress(ParamID.ThruLevel_0_99, 13);

	private ModifierAssignParam pedalAssignParam;

	private ModifierAssignParam vswitchAssignParam;

	private ModifierAssignParam vswitchPedalAssignParam;

	public override bool HasModifiers => true;

	public RP255Preset()
		: base(168, 10, "http://www.digitech.com/xml/preset")
	{
		ParamConverter converter = new TablePrmConverter(new string[2] { "Off", "On" });
		new TablePrmConverter(new string[2] { "Post", "Pre" });
		ParamConverter paramConverter = new ValuePrmConverter(0f, 99f, 1f);
		new ValuePrmConverter(0f, 29f, 1f);
		new ValuePrmConverter(1f, 99f, 1f);
		ParamConverter converter2 = new ValuePrmConverter(-12f, 12f, 1f, "dB");
		ParamConverter converter3 = new ValuePrmConverter(0f, 12f, 1f, "dB");
		ParamConverter converter4 = new ValuePrmConverter(300f, 5000f, 1f);
		ParamConverter converter5 = new ValuePrmConverter(500f, 8000f, 1f);
		ParamConverter converter6 = new ValuePrmConverter(0f, 49f, 1f);
		new ValuePrmConverter(0u, 99f, 1f, -1f, "", "Left ", "", "L");
		new TablePrmConverter(99u, new string[1] { "Center" });
		new ValuePrmConverter(100u, 1f, 99f, 1f, "", "Right ", "", "R");
		ParamConverter converter7 = new TablePrmConverter(new string[3] { "Tri", "Sine", "Square" });
		ComplexParamItem[] items = new ComplexParamItem[15]
		{
			new ComplexParamItem(571u, "Champ® 1x8"),
			new ComplexParamItem(572u, "Deluxe® 1x12"),
			new ComplexParamItem(576u, "Twin 2x12"),
			new ComplexParamItem(613u, "British 2x12"),
			new ComplexParamItem(579u, "Bassman® 4x10"),
			new ComplexParamItem(614u, "British 4x12"),
			new ComplexParamItem(616u, "British Green 4x12"),
			new ComplexParamItem(622u, "Vintage V30 4x12"),
			new ComplexParamItem(609u, "DigiTech® Solo 4x12"),
			new ComplexParamItem(611u, "DigiTech® Bright 2x12"),
			new ComplexParamItem(618u, "DigiTech® Metal 4x12"),
			new ComplexParamItem(619u, "DigiTech® Rock 4x12"),
			new ComplexParamItem(620u, "DigiTech® Alt 4x12"),
			new ComplexParamItem(621u, "DigiTech® Vntg 4x12"),
			new ComplexParamItem(570u, "Direct")
		};
		ComplexParamConverter converter8 = new ComplexParamConverter(items);
		Param param = new ComplexParam(new ParamAddress(ParamID.CabType_1, 9), "Amp Cab Type", converter8);
		base.Params.AddParam(param);
		Param param2 = new Param(new ParamAddress(ParamID.AmpChannelEnable, 8), "Amp Channel Enable", converter);
		base.Params.AddParam(param2);
		Param param3 = new Param(new ParamAddress(ParamID.AmpGain_0_99, 8), "Amp Gain", paramConverter);
		base.Params.AddParam(param3);
		Param param4 = new Param(new ParamAddress(ParamID.AmpLevel_0_99, 8), "Amp Level", paramConverter);
		base.Params.AddParam(param4);
		ParamAddress[] controlledParams = new ParamAddress[2] { param3.Address, param.Address };
		ParamAddress[] controlledParams2 = new ParamAddress[1] { param.Address };
		ParamAddress[] controlledParams3 = new ParamAddress[0];
		ComplexParamConverter converter9 = new ComplexParamConverter(new ComplexParamItem[25]
		{
			new MetaParamItem(307u, "'57 Tweed Champ®", controlledParams),
			new MetaParamItem(308u, "'57 Tweed Deluxe®", controlledParams),
			new MetaParamItem(309u, "'59 Tweed Bassman®", controlledParams),
			new MetaParamItem(311u, "'65 Blackface Twin", controlledParams),
			new MetaParamItem(312u, "'65 Blackface Deluxe®", controlledParams),
			new MetaParamItem(313u, "'65 Plexi JTM-45", controlledParams),
			new MetaParamItem(314u, "'68 Super Lead Plexi", controlledParams),
			new MetaParamItem(315u, "'68 Marshall Jump", controlledParams),
			new MetaParamItem(316u, "'77 Master Volume", controlledParams),
			new MetaParamItem(317u, "'83 JCM800", controlledParams),
			new MetaParamItem(318u, "'93 JCM900", controlledParams),
			new MetaParamItem(322u, "'62 AC-15", controlledParams),
			new MetaParamItem(323u, "'63 AC-30 TB", controlledParams),
			new MetaParamItem(324u, "'69 Hiwatt 100", controlledParams),
			new MetaParamItem(320u, "'81 Boogie Mark II", controlledParams),
			new MetaParamItem(321u, "'01 Dual Rectifier", controlledParams),
			new MetaParamItem(326u, "'96 Matchless HC30", controlledParams),
			new MetaParamItem(325u, "Soldano 100", controlledParams),
			new MetaParamItem(331u, "DigiTech® Solo", controlledParams),
			new MetaParamItem(332u, "DigiTech® Metal", controlledParams),
			new MetaParamItem(333u, "DigiTech® Bright", controlledParams),
			new MetaParamItem(335u, "DigiTech® Clean", controlledParams),
			new MetaParamItem(337u, "DigiTech® High Gain", controlledParams),
			new MetaParamItem(341u, "Dread Acoustic", controlledParams3),
			new MetaParamItem(306u, "Direct", controlledParams2)
		});
		Param param5 = new MetaParam(new ParamAddress(ParamID.AmpType_1, 8), "Amp Type", converter9, base.Params);
		base.Params.AddParam(param5);
		new ValuePrmConverter(-12f, 12f, 1f, "dB");
		new ValuePrmConverter(50f, 300f, 1f, "Hz");
		ValuePrmConverter valuePrmConverter = new ValuePrmConverter(300f, 999f, 1f, "Hz");
		ValuePrmConverter valuePrmConverter2 = new ValuePrmConverter(valuePrmConverter.RangeMax + 1, 1f, 5f, 0.001f, "F3", "", "kHz", "k");
		ValuePrmConverter valuePrmConverter3 = new ValuePrmConverter(500f, 999f, 1f, "Hz");
		ValuePrmConverter valuePrmConverter4 = new ValuePrmConverter(valuePrmConverter3.RangeMax + 1, 1f, 8f, 0.001f, "F3", "", "kHz", "k");
		Param param6 = new Param(new ParamAddress(ParamID.EQEnable_1, 24), "EQ Enable", converter);
		base.Params.AddParam(param6);
		Param param7 = new ComplexParam(new ParamAddress(ParamID.EQType_1, 24), "EQ Type", new ComplexParamConverter(new ComplexParamItem[4]
		{
			new ComplexParamItem(1472u, "Mid Boost"),
			new ComplexParamItem(1473u, "Scoop"),
			new ComplexParamItem(1474u, "Bright"),
			new ComplexParamItem(1475u, "Warm")
		}));
		base.Params.AddParam(param7);
		Param param8 = new Param(new ParamAddress(ParamID.EQBass_n12_12, 24), "EQ Bass", converter2);
		base.Params.AddParam(param8);
		Param param9 = new Param(new ParamAddress(ParamID.EQMidrange_n12_12, 24), "EQ Mid", converter2);
		base.Params.AddParam(param9);
		Param param10 = new Param(new ParamAddress(ParamID.EQTreble_n12_12, 24), "EQ Treb", converter2);
		base.Params.AddParam(param10);
		Param param11 = new Param(new ParamAddress(ParamID.EQMidFreq_300Hz_5kHz, 24), "EQ Mid Freq", converter4);
		base.Params.AddParam(param11);
		Param param12 = new Param(new ParamAddress(ParamID.EQTrebleFreq_500Hz_8kHz, 24), "EQ Treb Freq", converter5);
		base.Params.AddParam(param12);
		Param param13 = new Param(new ParamAddress(ParamID.PickupEnable, 2), "Pickup Enable", converter);
		base.Params.AddParam(param13);
		Param param14 = new ComplexParam(new ParamAddress(ParamID.PickupType_1, 2), "EQ Type", new ComplexParamConverter(new ComplexParamItem[2]
		{
			new ComplexParamItem(65u, "SC>HB"),
			new ComplexParamItem(66u, "HB>SC")
		}));
		base.Params.AddParam(param14);
		Param param15 = new Param(new ParamAddress(ParamID.WahEnable, 3), "Wah Enable", converter);
		base.Params.AddParam(param15);
		Param param16 = new Param(new ParamAddress(ParamID.WahPosition_0_99, 3), "Wah Position", paramConverter);
		base.Params.AddParam(param16);
		Param param17 = new Param(new ParamAddress(ParamID.WahVolBoostLevel_0_12, 3), "Wah Vol. Boost", converter3);
		base.Params.AddParam(param17);
		Param param18 = new ComplexParam(new ParamAddress(ParamID.WahType_1, 3), "Wah Type", new ComplexParamConverter(new ComplexParamItem[3]
		{
			new ComplexParamItem(133u, "Full Range"),
			new ComplexParamItem(132u, "Cry Wah"),
			new ComplexParamItem(134u, "Clyde Wah")
		}));
		base.Params.AddParam(param18);
		Param param19 = new Param(new ParamAddress(ParamID.CompEnable, 4), "Compressor Enable", converter);
		base.Params.AddParam(param19);
		Param param20 = new Param(new ParamAddress(ParamID.CompSustain_0_99, 4), "Compressor Sustain", paramConverter);
		base.Params.AddParam(param20);
		Param param21 = new Param(new ParamAddress(ParamID.CompTone_0_99, 4), "Compressor Tone", paramConverter);
		base.Params.AddParam(param21);
		Param param22 = new Param(new ParamAddress(ParamID.CompLevel_0_99, 4), "Compressor Level", paramConverter);
		base.Params.AddParam(param22);
		Param param23 = new Param(new ParamAddress(ParamID.CompAttack_0_99, 4), "Compressor Attack", paramConverter);
		base.Params.AddParam(param23);
		Param param24 = new MetaParam(new ParamAddress(ParamID.CompType_1, 4), "Comp Type", new ComplexParamConverter(new ComplexParamItem[2]
		{
			new MetaParamItem(195u, "Digi Comp", new ParamAddress[4] { param20.Address, param21.Address, param22.Address, param23.Address }),
			new MetaParamItem(196u, "CS Comp", new ParamAddress[3] { param20.Address, param23.Address, param22.Address })
		}), base.Params);
		base.Params.AddParam(param24);
		Param param25 = new Param(new ParamAddress(ParamID.WhamAmount_2, 14), "Whammy Amount", new TablePrmConverter(new string[16]
		{
			"OctUp", "2OctUp", "2ndDn", "Rv2nd", "4thDn", "OctDn", "2OctDn", "DivBmb", "M3>Ma3", "2ndMa3",
			"3rd4th", "4th5th", "5thOct", "HOctUp", "HOctDn", "OctU>D"
		}));
		base.Params.AddParam(param25);
		Param param26 = new Param(new ParamAddress(ParamID.WhamPedal_0_99, 14), "Whammy Pedal", paramConverter);
		base.Params.AddParam(param26);
		Param param27 = new Param(new ParamAddress(ParamID.WhamMix_0_99, 14), "Whammy Mix", paramConverter);
		base.Params.AddParam(param27);
		Param param28 = new ComplexParam(new ParamAddress(ParamID.WhamPrePost_1, 14), "Mod Pre/Post", new ComplexParamConverter(new ComplexParamItem[1]
		{
			new ComplexParamItem(EffectType.FxRoutingPre, "Pre")
		}));
		base.Params.AddParam(param28);
		Param param29 = new Param(new ParamAddress(ParamID.IPSShiftAmount_1, 14), "IPS Amount", new TablePrmConverter(new string[14]
		{
			"OCT DN", "7TH DN", "6TH DN", "5TH DN", "4TH DN", "3RD DN", "2ND DN", "2ND UP", "3RD UP", "4TH UP",
			"5TH UP", "6TH UP", "7TH UP", "OCT UP"
		}));
		base.Params.AddParam(param29);
		Param param30 = new Param(new ParamAddress(ParamID.IPSScale_1, 14), "IPS Scale", new TablePrmConverter(new string[6] { "MAJOR", "MINOR", "DORIAN", "MIXLYD", "LYDIAN", "HMINOR" }));
		base.Params.AddParam(param30);
		Param param31 = new Param(new ParamAddress(ParamID.IPSKey_1, 14), "IPS Key", new TablePrmConverter(new string[12]
		{
			"E", " F", "Gb", " G", "Ab", " A", "Bb", " B", " C", "Db",
			" D", "Eb"
		}));
		base.Params.AddParam(param31);
		Param param32 = new Param(new ParamAddress(ParamID.IPSLevel_0_99, 14), "IPS Level", paramConverter);
		base.Params.AddParam(param32);
		Param param33 = new Param(new ParamAddress(ParamID.DetuneAmount_n24_24, 14), "Detune Amount", new ValuePrmConverter(-24f, 24f, 1f, ""));
		base.Params.AddParam(param33);
		Param param34 = new Param(new ParamAddress(ParamID.DetuneLevel_0_99, 14), "Detune Level", paramConverter);
		base.Params.AddParam(param34);
		Param param35 = new Param(new ParamAddress(ParamID.PitchAmount_n12_24, 14), "Pitch Shift Amount", new ValuePrmConverter(-24f, 24f, 1f, ""));
		base.Params.AddParam(param35);
		Param param36 = new Param(new ParamAddress(ParamID.PitchBalance_0_99, 14), "Pitch Shift Mix", paramConverter);
		base.Params.AddParam(param36);
		Param param37 = new Param(new ParamAddress(ParamID.ModPitchEnable, 14), "Chorus/FX Enable", converter);
		base.Params.AddParam(param37);
		Param param38 = new ComplexParam(new ParamAddress(ParamID.ModPitchPrePost_1, 14), "Mod Pre/Post", new ComplexParamConverter(new ComplexParamItem[1]
		{
			new ComplexParamItem(EffectType.FxRoutingPost, "Post")
		}));
		base.Params.AddParam(param38);
		Param param39 = new Param(new ParamAddress(ParamID.ChorusSpeed_0_99, 14), "Chorus Speed", paramConverter);
		base.Params.AddParam(param39);
		Param param40 = new Param(new ParamAddress(ParamID.ChorusDepth_0_99, 14), "Chorus Depth", paramConverter);
		base.Params.AddParam(param40);
		Param param41 = new Param(new ParamAddress(ParamID.ChorusWaveform_TSS, 14), "Chorus Waveform", converter7);
		base.Params.AddParam(param41);
		Param param42 = new Param(new ParamAddress(ParamID.ChorusLevel_0_99, 14), "Chorus Level", paramConverter);
		base.Params.AddParam(param42);
		Param param43 = new Param(new ParamAddress(ParamID.FlangerMixDeprecated_0_99, 14), "Flanger Speed", paramConverter);
		base.Params.AddParam(param43);
		Param param44 = new Param(new ParamAddress(ParamID.FlangerDepth_0_99, 14), "Flanger Depth", paramConverter);
		base.Params.AddParam(param44);
		Param param45 = new Param(new ParamAddress(ParamID.FlangerRegen_0_99, 14), "Flanger Regen", paramConverter);
		base.Params.AddParam(param45);
		Param param46 = new Param(new ParamAddress(ParamID.FlangerWaveform_TSS, 14), "Flanger Waveform", converter7);
		base.Params.AddParam(param46);
		Param param47 = new Param(new ParamAddress(ParamID.FlangerMix_0_99, 14), "Flanger Level", paramConverter);
		base.Params.AddParam(param47);
		Param param48 = new Param(new ParamAddress(ParamID.FlangerWidth_0_99, 14), "Flanger Width", paramConverter);
		base.Params.AddParam(param48);
		Param param49 = new Param(new ParamAddress(ParamID.FlangerManual_0_99, 14), "Flanger Manual", paramConverter);
		base.Params.AddParam(param49);
		Param param50 = new Param(new ParamAddress(ParamID.PhaserSpeed_1_99, 14), "Phaser Speed", paramConverter);
		base.Params.AddParam(param50);
		Param param51 = new Param(new ParamAddress(ParamID.PhaserDepth_1_99, 14), "Phaser Depth", paramConverter);
		base.Params.AddParam(param51);
		Param param52 = new Param(new ParamAddress(ParamID.PhaserRegen_0_99, 14), "Phaser Regen", paramConverter);
		base.Params.AddParam(param52);
		Param param53 = new Param(new ParamAddress(ParamID.PhaserWaveform_TSS, 14), "Phaser Waveform", converter7);
		base.Params.AddParam(param53);
		Param param54 = new Param(new ParamAddress(ParamID.PhaserLevel_0_99, 14), "Phaser Level", paramConverter);
		base.Params.AddParam(param54);
		Param param55 = new Param(new ParamAddress(ParamID.TremSpeed_0_99, 14), "Tremolo Speed", paramConverter);
		base.Params.AddParam(param55);
		Param param56 = new Param(new ParamAddress(ParamID.TremDepth_0_99, 14), "Tremolo Depth", paramConverter);
		base.Params.AddParam(param56);
		Param param57 = new Param(new ParamAddress(ParamID.TremWaveform_TSS, 14), "Tremolo Waveform", converter7);
		base.Params.AddParam(param57);
		Param param58 = new Param(new ParamAddress(ParamID.PannerSpeed_0_99, 14), "Panner Speed", paramConverter);
		base.Params.AddParam(param58);
		Param param59 = new Param(new ParamAddress(ParamID.PannerDepth_0_99, 14), "Panner Depth", paramConverter);
		base.Params.AddParam(param59);
		Param param60 = new Param(new ParamAddress(ParamID.PannerWaveform_TSS, 14), "Panner Waveform", converter7);
		base.Params.AddParam(param60);
		Param param61 = new Param(new ParamAddress(ParamID.VibSpeed_0_99, 14), "Vibrato Speed", paramConverter);
		base.Params.AddParam(param61);
		Param param62 = new Param(new ParamAddress(ParamID.VibDepth_0_99, 14), "Vibrato Depth", paramConverter);
		base.Params.AddParam(param62);
		Param param63 = new Param(new ParamAddress(ParamID.DigiTechVibroPanSpeed_0_99, 14), "VibroPan Speed", paramConverter);
		base.Params.AddParam(param63);
		Param param64 = new Param(new ParamAddress(ParamID.DigiTechVibroPanDepth_0_99, 14), "VibroPan Depth", paramConverter);
		base.Params.AddParam(param64);
		Param param65 = new Param(new ParamAddress(ParamID.DigiTechVibroPanPhase_0_99, 14), "VibroPan VibratoPan", paramConverter);
		base.Params.AddParam(param65);
		Param param66 = new Param(new ParamAddress(ParamID.DigiTechVibroPanWaveForm_TSS, 14), "VibroPan Waveform", converter7);
		base.Params.AddParam(param66);
		Param param67 = new Param(new ParamAddress(ParamID.RotarySpeed_0_99, 14), "Rotary Speed", paramConverter);
		base.Params.AddParam(param67);
		Param param68 = new Param(new ParamAddress(ParamID.RotaryDepth_0_99, 14), "Rotary Intensity", paramConverter);
		base.Params.AddParam(param68);
		Param param69 = new Param(new ParamAddress(ParamID.RotaryDoppler_0_99, 14), "Rotary Doppler", paramConverter);
		base.Params.AddParam(param69);
		Param param70 = new Param(new ParamAddress(ParamID.RotaryXoverFreq_200_1500, 14), "Rotary Crossover", paramConverter);
		base.Params.AddParam(param70);
		ValuePrmConverter valuePrmConverter5 = new ValuePrmConverter(200f, 990f, 10f, "Hz");
		new ValuePrmConverter(valuePrmConverter5.RangeMax + 1, 1f, 1.5f, 0.01f, "F2", "", "kHz", "");
		Param param71 = new Param(new ParamAddress(ParamID.AutoYaSpeed_0_99, 14), "AutoYa Speed", paramConverter);
		base.Params.AddParam(param71);
		Param param72 = new Param(new ParamAddress(ParamID.AutoYaRange_0_49, 14), "AutoYa Range", converter6);
		base.Params.AddParam(param72);
		Param param73 = new Param(new ParamAddress(ParamID.AutoYaIntensity_0_99, 14), "AutoYa Intensity", paramConverter);
		base.Params.AddParam(param73);
		Param param74 = new Param(new ParamAddress(ParamID.YaYaPedal_0_99, 14), "YaYa Pedal", paramConverter);
		base.Params.AddParam(param74);
		Param param75 = new Param(new ParamAddress(ParamID.YaYaRange_0_49, 14), "YaYa Range", converter6);
		base.Params.AddParam(param75);
		Param param76 = new Param(new ParamAddress(ParamID.YaYaIntensity_0_99, 14), "YaYa Intensity", paramConverter);
		base.Params.AddParam(param76);
		Param param77 = new Param(new ParamAddress(ParamID.EnvelopeMixDeprecated_0_99, 14), "Envelope Range", paramConverter);
		base.Params.AddParam(param77);
		Param param78 = new Param(new ParamAddress(ParamID.EnvelopeSensitivity_0_99, 14), "Envelope Sens.", paramConverter);
		base.Params.AddParam(param78);
		Param param79 = new Param(new ParamAddress(ParamID.StepFilterSpeed_0_99, 14), "Step Filter Speed", paramConverter);
		base.Params.AddParam(param79);
		Param param80 = new Param(new ParamAddress(ParamID.StepFilterIntensity_0_99, 14), "Step Filter Intensity", paramConverter);
		base.Params.AddParam(param80);
		Param param81 = new MetaParam(new ParamAddress(ParamID.ModPitchType_1, 14), "Mod Type", new ComplexParamConverter(new ComplexParamItem[19]
		{
			new MetaParamItem(891u, "CE Chorus", new ParamAddress[3] { param38.Address, param39.Address, param40.Address }),
			new MetaParamItem(889u, "Dual Chorus", new ParamAddress[5] { param38.Address, param39.Address, param40.Address, param41.Address, param42.Address }),
			new MetaParamItem(890u, "Multi Chorus", new ParamAddress[5] { param38.Address, param39.Address, param40.Address, param41.Address, param42.Address }),
			new MetaParamItem(893u, "Flanger", new ParamAddress[6] { param38.Address, param43.Address, param44.Address, param45.Address, param47.Address, param46.Address }),
			new MetaParamItem(895u, "MXR Flanger", new ParamAddress[5] { param38.Address, param43.Address, param45.Address, param49.Address, param48.Address }),
			new MetaParamItem(897u, "Phaser", new ParamAddress[6] { param38.Address, param50.Address, param51.Address, param52.Address, param53.Address, param54.Address }),
			new MetaParamItem(864u, "Vibrato", new ParamAddress[3] { param38.Address, param61.Address, param62.Address }),
			new MetaParamItem(865u, "Rotary", new ParamAddress[5] { param38.Address, param67.Address, param68.Address, param69.Address, param70.Address }),
			new MetaParamItem(911u, "VibroPan", new ParamAddress[5] { param38.Address, param64.Address, param65.Address, param66.Address, param63.Address }),
			new MetaParamItem(862u, "Tremolo", new ParamAddress[4] { param38.Address, param55.Address, param56.Address, param57.Address }),
			new MetaParamItem(863u, "Panner", new ParamAddress[4] { param38.Address, param58.Address, param59.Address, param60.Address }),
			new MetaParamItem(906u, "Envelope", new ParamAddress[3] { param38.Address, param77.Address, param78.Address }),
			new MetaParamItem(907u, "AutoYa", new ParamAddress[4] { param38.Address, param71.Address, param72.Address, param73.Address }),
			new MetaParamItem(908u, "YaYa", new ParamAddress[4] { param38.Address, param74.Address, param76.Address, param75.Address }),
			new MetaParamItem(909u, "Step Filter", new ParamAddress[3] { param38.Address, param79.Address, param80.Address }),
			new MetaParamItem(1344u, "Whammy", new ParamAddress[4] { param28.Address, param25.Address, param26.Address, param27.Address }),
			new MetaParamItem(1347u, "Pitch Shift", new ParamAddress[3] { param38.Address, param35.Address, param36.Address }),
			new MetaParamItem(1346u, "Detune", new ParamAddress[3] { param38.Address, param33.Address, param34.Address }),
			new MetaParamItem(1345u, "IPS", new ParamAddress[5] { param38.Address, param29.Address, param30.Address, param31.Address, param32.Address })
		}), base.Params);
		base.Params.AddParam(param81);
		Param param82 = new Param(new ParamAddress(ParamID.DelayEnable, 15), "Delay Enable", converter);
		base.Params.AddParam(param82);
		Param param83 = new Param(new ParamAddress(ParamID.DelayFeedback_0_RHold, 15), "Delay Repeats", new ParamConverter[2]
		{
			paramConverter,
			new TablePrmConverter(paramConverter.RangeMax + 1, new string[1] { "R Hold" })
		});
		base.Params.AddParam(param83);
		Param param84 = new Param(new ParamAddress(ParamID.DelayDuckerThresh_0_99, 15), "Delay Duck Thresh", paramConverter);
		base.Params.AddParam(param84);
		Param param85 = new Param(new ParamAddress(ParamID.DelayLevel_0_99, 15), "Delay Level", paramConverter);
		base.Params.AddParam(param85);
		Param param86 = new Param(new ParamAddress(ParamID.DelayTime_10m_5s, 15), "Delay Time", new ParamConverter[2]
		{
			new ValuePrmConverter(0u, 10f, 990f, 10f, "", "", "ms", "m"),
			new ValuePrmConverter(99u, 1f, 5f, 0.1f, "F1", "", "s", "s")
		});
		base.Params.AddParam(param86);
		Param param87 = new Param(new ParamAddress(ParamID.DelayModDepth_0_99, 15), "Delay Mod Depth", paramConverter);
		base.Params.AddParam(param87);
		Param param88 = new Param(new ParamAddress(ParamID.DelayDuckerLevel_0_99, 15), "Delay Duck Level", paramConverter);
		base.Params.AddParam(param88);
		Param param89 = new Param(new ParamAddress(ParamID.DelayTapeWow_0_99, 15), "Delay Tape Wow", paramConverter);
		base.Params.AddParam(param89);
		Param param90 = new Param(new ParamAddress(ParamID.DelayTapeFlutter_0_99, 15), "Delay Tape Flut", paramConverter);
		base.Params.AddParam(param90);
		Param param91 = new MetaParam(new ParamAddress(ParamID.DelayType_1, 15), "Delay Type", new ComplexParamConverter(new ComplexParamItem[5]
		{
			new MetaParamItem(1046u, "Analog", new ParamAddress[3] { param86.Address, param83.Address, param85.Address }),
			new MetaParamItem(1045u, "Digital", new ParamAddress[5] { param86.Address, param83.Address, param85.Address, param88.Address, param84.Address }),
			new MetaParamItem(1047u, "Modulated", new ParamAddress[4] { param86.Address, param83.Address, param85.Address, param87.Address }),
			new MetaParamItem(1048u, "Pong", new ParamAddress[5] { param86.Address, param83.Address, param85.Address, param84.Address, param88.Address }),
			new MetaParamItem(1049u, "Tape", new ParamAddress[5] { param86.Address, param83.Address, param85.Address, param89.Address, param90.Address })
		}), base.Params);
		base.Params.AddParam(param91);
		Param param92 = new Param(new ParamAddress(ParamID.ReverbEnable, 16), "Reverb Enable", converter);
		base.Params.AddParam(param92);
		Param param93 = new Param(new ParamAddress(ParamID.ReverbPredly_0_15, 16), "Reverb Predelay", new ValuePrmConverter(0f, 15f, 1f));
		base.Params.AddParam(param93);
		Param param94 = new Param(new ParamAddress(ParamID.ReverbDecay_0_99, 16), "Reverb Decay", paramConverter);
		base.Params.AddParam(param94);
		Param param95 = new Param(new ParamAddress(ParamID.ReverbLevel_0_99, 16), "Reverb Level", paramConverter);
		base.Params.AddParam(param95);
		Param param96 = new Param(new ParamAddress(ParamID.ReverbLiveliness_0_99, 16), "Reverb Liveliness", paramConverter);
		base.Params.AddParam(param96);
		Param param97 = new MetaParam(new ParamAddress(ParamID.ReverbType_1, 16), "Reverb Type", new ComplexParamConverter(new ComplexParamItem[6]
		{
			new MetaParamItem(1146u, "Twin Reverb", new ParamAddress[1] { param95.Address }),
			new MetaParamItem(1150u, "Lexicon Ambience", new ParamAddress[4] { param94.Address, param96.Address, param95.Address, param93.Address }),
			new MetaParamItem(1149u, "Lexicon Studio", new ParamAddress[4] { param94.Address, param96.Address, param95.Address, param93.Address }),
			new MetaParamItem(1148u, "Lexicon Room", new ParamAddress[4] { param94.Address, param96.Address, param95.Address, param93.Address }),
			new MetaParamItem(1147u, "Lexicon Hall", new ParamAddress[4] { param94.Address, param96.Address, param95.Address, param93.Address }),
			new MetaParamItem(1151u, "EMT240 Plate", new ParamAddress[4] { param94.Address, param96.Address, param95.Address, param93.Address })
		}), base.Params);
		base.Params.AddParam(param97);
		Param param98 = new Param(new ParamAddress(ParamID.StompEnable, 6), "Dist Enable", converter);
		base.Params.AddParam(param98);
		Param param99 = new Param(new ParamAddress(ParamID.StompScreamerDrive_0_99, 6), "Dist Drive", paramConverter);
		base.Params.AddParam(param99);
		Param param100 = new Param(new ParamAddress(ParamID.StompScreamerTone_0_99, 6), "Dist Tone", paramConverter);
		base.Params.AddParam(param100);
		Param param101 = new Param(new ParamAddress(ParamID.StompScreamerLevel_0_99, 6), "Dist Level", paramConverter);
		base.Params.AddParam(param101);
		Param param102 = new Param(new ParamAddress(ParamID.StompScreamer808OverDrive_0_99, 6), "Dist Overdrive", paramConverter);
		base.Params.AddParam(param102);
		Param param103 = new Param(new ParamAddress(ParamID.StompScreamer808Tone_0_99, 6), "Dist Tone", paramConverter);
		base.Params.AddParam(param103);
		Param param104 = new Param(new ParamAddress(ParamID.StompScreamer808Level_0_99, 6), "Dist Level", paramConverter);
		base.Params.AddParam(param104);
		Param param105 = new Param(new ParamAddress(ParamID.StompGuyDrive_0_99, 6), "Dist Drive", paramConverter);
		base.Params.AddParam(param105);
		Param param106 = new Param(new ParamAddress(ParamID.StompGuyLevel_0_99, 6), "Dist Level", paramConverter);
		base.Params.AddParam(param106);
		Param param107 = new Param(new ParamAddress(ParamID.StompDOD250Gain_0_99, 6), "Dist Gain", paramConverter);
		base.Params.AddParam(param107);
		Param param108 = new Param(new ParamAddress(ParamID.StompDOD250Level_0_99, 6), "Dist Level", paramConverter);
		base.Params.AddParam(param108);
		Param param109 = new Param(new ParamAddress(ParamID.StompRodentDist_0_99, 6), "Dist Distortion", paramConverter);
		base.Params.AddParam(param109);
		Param param110 = new Param(new ParamAddress(ParamID.StompRodentFilter_0_99, 6), "Dist Filter", paramConverter);
		base.Params.AddParam(param110);
		Param param111 = new Param(new ParamAddress(ParamID.StompRodentVolume_0_99, 6), "Dist Volume", paramConverter);
		base.Params.AddParam(param111);
		Param param112 = new Param(new ParamAddress(ParamID.StompMXRDistortion_0_99, 6), "Dist Distortion", paramConverter);
		base.Params.AddParam(param112);
		Param param113 = new Param(new ParamAddress(ParamID.StompMXROutput_0_99, 6), "Dist Output", paramConverter);
		base.Params.AddParam(param113);
		Param param114 = new Param(new ParamAddress(ParamID.StompDSDist_0_99, 6), "Dist Distortion", paramConverter);
		base.Params.AddParam(param114);
		Param param115 = new Param(new ParamAddress(ParamID.StompDSTone_0_99, 6), "Dist Tone", paramConverter);
		base.Params.AddParam(param115);
		Param param116 = new Param(new ParamAddress(ParamID.StompDSLevel_0_99, 6), "Dist Level", paramConverter);
		base.Params.AddParam(param116);
		Param param117 = new Param(new ParamAddress(ParamID.StompGrungeGain_0_99, 6), "Dist Gain", paramConverter);
		base.Params.AddParam(param117);
		Param param118 = new Param(new ParamAddress(ParamID.StompGrungeButt_0_99, 6), "Dist Butt", paramConverter);
		base.Params.AddParam(param118);
		Param param119 = new Param(new ParamAddress(ParamID.StompGrungeFace_0_99, 6), "Dist Face", paramConverter);
		base.Params.AddParam(param119);
		Param param120 = new Param(new ParamAddress(ParamID.StompGrungeLoud_0_99, 6), "Dist Loud", paramConverter);
		base.Params.AddParam(param120);
		Param param121 = new Param(new ParamAddress(ParamID.StompZoneDist_0_99, 6), "Dist Gain", paramConverter);
		base.Params.AddParam(param121);
		Param param122 = new Param(new ParamAddress(ParamID.StompZoneMidFreq_0_99, 6), "Dist Mid Freq", paramConverter);
		base.Params.AddParam(param122);
		Param param123 = new Param(new ParamAddress(ParamID.StompZoneMidLevel_0_99, 6), "Dist Mid Level", paramConverter);
		base.Params.AddParam(param123);
		Param param124 = new Param(new ParamAddress(ParamID.StompZoneLo_0_99, 6), "Dist Low", paramConverter);
		base.Params.AddParam(param124);
		Param param125 = new Param(new ParamAddress(ParamID.StompZoneHi_0_99, 6), "Dist High", paramConverter);
		base.Params.AddParam(param125);
		Param param126 = new Param(new ParamAddress(ParamID.StompZoneLevel_0_99, 6), "Dist Level", paramConverter);
		base.Params.AddParam(param126);
		Param param127 = new Param(new ParamAddress(ParamID.StompDigiDeathMetalMid_0_99, 6), "Dist Mid", paramConverter);
		base.Params.AddParam(param127);
		Param param128 = new Param(new ParamAddress(ParamID.StompDigiDeathMetalLow_0_99, 6), "Dist Low", paramConverter);
		base.Params.AddParam(param128);
		Param param129 = new Param(new ParamAddress(ParamID.StompDigiDeathMetalLevel_0_99, 6), "Dist Level", paramConverter);
		base.Params.AddParam(param129);
		Param param130 = new Param(new ParamAddress(ParamID.StompDigiDeathMetalHigh_0_99, 6), "Dist High", paramConverter);
		base.Params.AddParam(param130);
		Param param131 = new Param(new ParamAddress(ParamID.StompDODGonkSuck_0_99, 6), "Dist Suck", paramConverter);
		base.Params.AddParam(param131);
		Param param132 = new Param(new ParamAddress(ParamID.StompDODGonkSmear_0_99, 6), "Dist Smear", paramConverter);
		base.Params.AddParam(param132);
		Param param133 = new Param(new ParamAddress(ParamID.StompDODGonkHeave_0_99, 6), "Dist Heave", paramConverter);
		base.Params.AddParam(param133);
		Param param134 = new Param(new ParamAddress(ParamID.StompGonkulatorGunk_0_99, 6), "Dist Gunk", paramConverter);
		base.Params.AddParam(param134);
		Param param135 = new Param(new ParamAddress(ParamID.StompFuzzFuzz_0_99, 6), "Dist Fuzz", paramConverter);
		base.Params.AddParam(param135);
		Param param136 = new Param(new ParamAddress(ParamID.StompFuzzVolume_0_99, 6), "Dist Volume", paramConverter);
		base.Params.AddParam(param136);
		Param param137 = new Param(new ParamAddress(ParamID.StompBigMPSustain_0_99, 6), "Dist Sustain", paramConverter);
		base.Params.AddParam(param137);
		Param param138 = new Param(new ParamAddress(ParamID.StompBigMPTone_0_99, 6), "Dist Tone", paramConverter);
		base.Params.AddParam(param138);
		Param param139 = new Param(new ParamAddress(ParamID.StompBigMPVolume_0_99, 6), "Dist Volume", paramConverter);
		base.Params.AddParam(param139);
		Param param140 = new MetaParam(new ParamAddress(ParamID.StompType_1, 6), "Dist Type", new ComplexParamConverter(new ComplexParamItem[13]
		{
			new MetaParamItem(1280u, "Screamer", new ParamAddress[3] { param99.Address, param100.Address, param101.Address }),
			new MetaParamItem(1292u, "808", new ParamAddress[3] { param102.Address, param103.Address, param104.Address }),
			new MetaParamItem(1285u, "Guy OD", new ParamAddress[2] { param105.Address, param106.Address }),
			new MetaParamItem(1283u, "DOD 250", new ParamAddress[2] { param107.Address, param108.Address }),
			new MetaParamItem(1281u, "Rodent", new ParamAddress[3] { param109.Address, param110.Address, param111.Address }),
			new MetaParamItem(1291u, "MX Dist", new ParamAddress[2] { param112.Address, param113.Address }),
			new MetaParamItem(1282u, "DS Dist", new ParamAddress[3] { param114.Address, param115.Address, param116.Address }),
			new MetaParamItem(1287u, "Grunge", new ParamAddress[4] { param117.Address, param118.Address, param119.Address, param120.Address }),
			new MetaParamItem(1289u, "Zone", new ParamAddress[6] { param121.Address, param122.Address, param123.Address, param124.Address, param125.Address, param126.Address }),
			new MetaParamItem(1294u, "Death", new ParamAddress[4] { param127.Address, param128.Address, param129.Address, param130.Address }),
			new MetaParamItem(1293u, "Gonk", new ParamAddress[4] { param131.Address, param132.Address, param133.Address, param134.Address }),
			new MetaParamItem(1288u, "Fuzzy", new ParamAddress[2] { param135.Address, param136.Address }),
			new MetaParamItem(1284u, "Big MP", new ParamAddress[3] { param137.Address, param138.Address, param139.Address })
		}), base.Params);
		base.Params.AddParam(param140);
		Param param141 = new Param(new ParamAddress(ParamID.GateEnable, 12), "Gate Enable", converter);
		base.Params.AddParam(param141);
		Param param142 = new Param(new ParamAddress(ParamID.GateAttack_0_99, 12), "Gate Attack", paramConverter);
		base.Params.AddParam(param142);
		Param param143 = new Param(new ParamAddress(ParamID.GateThresh_0_99, 12), "Gate Threshold", paramConverter);
		base.Params.AddParam(param143);
		Param param144 = new Param(new ParamAddress(ParamID.GateSens_0_99, 12), "Gate Pluck Sens", paramConverter);
		base.Params.AddParam(param144);
		Param param145 = new Param(new ParamAddress(ParamID.GateRel_0_99, 12), "Gate Release", paramConverter);
		base.Params.AddParam(param145);
		Param param146 = new Param(new ParamAddress(ParamID.GateAttn_0_99, 12), "Gate Attenuation", paramConverter);
		base.Params.AddParam(param146);
		Param param147 = new MetaParam(new ParamAddress(ParamID.GateType_1, 12), "Gate Type", new ComplexParamConverter(new ComplexParamItem[2]
		{
			new MetaParamItem(768u, "Gate", new ParamAddress[4] { param142.Address, param143.Address, param145.Address, param146.Address }),
			new MetaParamItem(769u, "Swell", new ParamAddress[4] { param142.Address, param146.Address, param145.Address, param144.Address })
		}), base.Params);
		base.Params.AddParam(param147);
		Param param148 = new Param(new ParamAddress(ParamID.ThruLevel_0_99, 13), "Volume Pre FX", paramConverter, active: false);
		base.Params.AddParam(param148);
		Param param149 = new Param(new ParamAddress(ParamID.ThruLevel_0_99, 17), "Volume Post FX", paramConverter, active: false);
		base.Params.AddParam(param149);
		Param param150 = new Param(new ParamAddress(ParamID.ThruLevel_0_99, 18), "Preset Level", paramConverter, active: true);
		base.Params.AddParam(param150);
		Param param151 = new Param(new ParamAddress(ParamID.NullParam), "None", new TablePrmConverter(0u, new string[2] { "", "" }), active: false);
		base.Params.AddParam(param151);
		ParamConverter converter10 = new ValuePrmConverter(0u, 65535u);
		ParamConverter paramConverter2 = new ValuePrmConverter(0u, 0.05f, 0.99f, 0.01f, "F2", "", "Hz", "");
		ParamConverter paramConverter3 = new ValuePrmConverter(paramConverter2.RangeMax + 1, 1f, 10f, 0.1f, "F1", "", "Hz", "");
		ModifierAssignParamConverter converter11 = new ModifierAssignParamConverter();
		Param param152 = new Param(new ParamAddress(ParamID.Pedal1Min_1, 19), "Pedal Min 1", converter10);
		base.Params.AddParam(param152);
		Param param153 = new Param(new ParamAddress(ParamID.Pedal1Max_1, 19), "Pedal Max 1", converter10);
		base.Params.AddParam(param153);
		pedalAssignParam = new ModifierAssignParam(new ParamAddress(ParamID.Pedal1Assign_1, 19), "Pedal Assign 1", converter11, param152, param153, base.Params);
		base.Params.AddParam(pedalAssignParam);
		Param param154 = new Param(new ParamAddress(ParamID.Pedal1Min_1, 20), "Wah Min", paramConverter);
		base.Params.AddParam(param154);
		Param param155 = new Param(new ParamAddress(ParamID.Pedal1Max_1, 20), "Wah Min", paramConverter);
		base.Params.AddParam(param155);
		ModifierAssignParamConverter converter12 = new ModifierAssignParamConverter(new ComplexParamItem[1]
		{
			new ComplexParamItem(param16.Address.ToPackedUint(), param16.Name)
		});
		vswitchPedalAssignParam = new ModifierAssignParam(new ParamAddress(ParamID.Pedal1Assign_1, 20), "V-Switch Pedal Assign", converter12, param154, param155, base.Params);
		base.Params.AddParam(vswitchPedalAssignParam);
		Param param156 = new Param(new ParamAddress(ParamID.VswitchEnable, 21), "V-Switch Enable", converter);
		base.Params.AddParam(param156);
		Param param157 = new Param(new ParamAddress(ParamID.ControlSwitchMin_1, 21), "V-Switch Min", converter);
		base.Params.AddParam(param157);
		Param param158 = new Param(new ParamAddress(ParamID.ControlSwitchMax_1, 21), "V-Switch Max", converter);
		base.Params.AddParam(param158);
		ModifierAssignParamConverter converter13 = new ModifierAssignParamConverter(new ComplexParamItem[1]
		{
			new ComplexParamItem(param15.Address.ToPackedUint(), param15.Name)
		});
		vswitchAssignParam = new ModifierAssignParam(new ParamAddress(ParamID.ControlSwitchAssign_1, 21), "V-Switch Assign", converter13, param157, param158, base.Params);
		base.Params.AddParam(vswitchAssignParam);
		Param param159 = new Param(new ParamAddress(ParamID.ControlSwitchType_1, 21), "V-Switch Type", new TablePrmConverter(new string[2] { "Toggle", "Momentary" }));
		base.Params.AddParam(param159);
		Param param160 = new Param(new ParamAddress(ParamID.FxLibLvl_0_99, 25), "FxLiblvl", paramConverter);
		base.Params.AddParam(param160);
		Param param161 = new Param(new ParamAddress(ParamID.FxLibLvlMax_1, 25), "FxLibLvlMax1", paramConverter);
		base.Params.AddParam(param161);
		Param param162 = new Param(new ParamAddress(ParamID.FxLibLvlMax_2, 25), "FxLibLvlMax2", paramConverter);
		base.Params.AddParam(param162);
		Param param163 = new Param(new ParamAddress(ParamID.FxLibLvlMax_3, 25), "FxLibLvlMax3", paramConverter);
		base.Params.AddParam(param163);
		Param param164 = new ComplexParam(new ParamAddress(ParamID.ToneLib_0_29, 25), "Tone Lib Type", new ComplexParamConverter(new ComplexParamItem[31]
		{
			new ComplexParamItem(1793u, "Overdrive"),
			new ComplexParamItem(1794u, "Rock 1"),
			new ComplexParamItem(1795u, "Rock 2"),
			new ComplexParamItem(1796u, "Blues 1"),
			new ComplexParamItem(1797u, "Blues 2"),
			new ComplexParamItem(1798u, "Metal 1"),
			new ComplexParamItem(1799u, "Metal 2"),
			new ComplexParamItem(1800u, "Country 1"),
			new ComplexParamItem(1801u, "Country 2"),
			new ComplexParamItem(1802u, "Warm Drive"),
			new ComplexParamItem(1803u, "Crunch"),
			new ComplexParamItem(1804u, "Texas Tone"),
			new ComplexParamItem(1805u, "Rockabilly"),
			new ComplexParamItem(1806u, "Solo 1"),
			new ComplexParamItem(1807u, "Solo 2"),
			new ComplexParamItem(1808u, "Rock Wah"),
			new ComplexParamItem(1809u, "Chunky"),
			new ComplexParamItem(1810u, "Smooth"),
			new ComplexParamItem(1811u, "Heavy"),
			new ComplexParamItem(1812u, "Clean 1"),
			new ComplexParamItem(1813u, "Clean 2"),
			new ComplexParamItem(1814u, "British 1"),
			new ComplexParamItem(1815u, "British 2"),
			new ComplexParamItem(1816u, "American 1"),
			new ComplexParamItem(1817u, "American 2"),
			new ComplexParamItem(1818u, "Tube Drive"),
			new ComplexParamItem(1819u, "Distortion"),
			new ComplexParamItem(1820u, "Scooped"),
			new ComplexParamItem(1821u, "Punchy"),
			new ComplexParamItem(1822u, "Bright Clean"),
			new ComplexParamItem(1792u, "Custom")
		}));
		base.Params.AddParam(param164);
		Param param165 = new ComplexParam(new ParamAddress(ParamID.FxLib_0_29, 25), "FX Lib Type", new ComplexParamConverter(new ComplexParamItem[31]
		{
			new ComplexParamItem(1857u, "Chorus"),
			new ComplexParamItem(1858u, "Phaser"),
			new ComplexParamItem(1859u, "Flanger"),
			new ComplexParamItem(1860u, "Pitch"),
			new ComplexParamItem(1861u, "Tremolo"),
			new ComplexParamItem(1862u, "Rotary"),
			new ComplexParamItem(1863u, "Envelope Filter"),
			new ComplexParamItem(1864u, "Digital Delay"),
			new ComplexParamItem(1865u, "Analog Delay"),
			new ComplexParamItem(1866u, "Pong Delay"),
			new ComplexParamItem(1867u, "Mod Delay"),
			new ComplexParamItem(1868u, "Tape Delay"),
			new ComplexParamItem(1869u, "Hall Reverb"),
			new ComplexParamItem(1870u, "Plate Reverb"),
			new ComplexParamItem(1871u, "Spring Reverb"),
			new ComplexParamItem(1872u, "Chorus + Digital Delay"),
			new ComplexParamItem(1873u, "Chorus + Delay + Reverb"),
			new ComplexParamItem(1874u, "Flanger + Analog Delay"),
			new ComplexParamItem(1875u, "Phaser + Tape Delay"),
			new ComplexParamItem(1876u, "Phaser + Mod Delay"),
			new ComplexParamItem(1877u, "Phaser + Room Reverb"),
			new ComplexParamItem(1878u, "Digital Delay + Hall Reverb"),
			new ComplexParamItem(1879u, "Analog Delay + Spring"),
			new ComplexParamItem(1880u, "Chorus + Hall Reverb"),
			new ComplexParamItem(1881u, "Pong Delay + Hall Reverb"),
			new ComplexParamItem(1882u, "Tape Delay + Spring Reverb"),
			new ComplexParamItem(1883u, "Tremolo + Tape Delay"),
			new ComplexParamItem(1884u, "Pitch + Digital Delay"),
			new ComplexParamItem(1885u, "Mod Delay + Plate Reverb"),
			new ComplexParamItem(1886u, "Rotary + Tape Delay"),
			new ComplexParamItem(1856u, "Custom")
		}));
		base.Params.AddParam(param165);
	}

	public override ModifierAssignParam[] GetModifierAssignParams(ModifierGroupID groupID)
	{
		return groupID switch
		{
			ModifierGroupID.Common => new ModifierAssignParam[1] { pedalAssignParam }, 
			ModifierGroupID.VSwitchWahEnable => new ModifierAssignParam[1] { vswitchAssignParam }, 
			ModifierGroupID.VSwitchExpPedalWahPosition => new ModifierAssignParam[1] { vswitchPedalAssignParam }, 
			_ => throw new ArgumentException(string.Concat("Modifier group ID ", groupID, " is invalid")), 
		};
	}

	public override void SetPreConversionDefaults()
	{
		base.Params[new ParamAddress(ParamID.ModPitchType_1, 14)].RawValue = 891u;
		base.Params[new ParamAddress(ParamID.ChorusSpeed_0_99, 14)].RawValue = 15u;
		base.Params[new ParamAddress(ParamID.ChorusDepth_0_99, 14)].RawValue = 70u;
		base.Params[new ParamAddress(ParamID.StompType_1, 6)].RawValue = 1280u;
		base.Params[new ParamAddress(ParamID.StompScreamerTone_0_99, 6)].RawValue = 50u;
		base.Params[new ParamAddress(ParamID.StompScreamerDrive_0_99, 6)].RawValue = 70u;
		base.Params[new ParamAddress(ParamID.StompScreamerLevel_0_99, 6)].RawValue = 65u;
		base.Params[new ParamAddress(ParamID.CompType_1, 4)].RawValue = 195u;
		base.Params[new ParamAddress(ParamID.CompSustain_0_99, 4)].RawValue = 50u;
		base.Params[new ParamAddress(ParamID.CompTone_0_99, 4)].RawValue = 50u;
		base.Params[new ParamAddress(ParamID.CompAttack_0_99, 4)].RawValue = 0u;
		base.Params[new ParamAddress(ParamID.CompLevel_0_99, 4)].RawValue = 70u;
		base.Params[new ParamAddress(ParamID.DelayType_1, 15)].RawValue = 1046u;
		base.Params[new ParamAddress(ParamID.DelayTime_10m_5s, 15)].RawValue = 33u;
		base.Params[new ParamAddress(ParamID.DelayFeedback_0_RHold, 15)].RawValue = 25u;
		base.Params[new ParamAddress(ParamID.DelayLevel_0_99, 15)].RawValue = 35u;
		base.Params[new ParamAddress(ParamID.Pedal1Assign_1, 19)].RawValue = defaultPedalAssignRawValue.ToPackedUint();
		base.Params[new ParamAddress(ParamID.Pedal1Max_1, 19)].RawValue = 99u;
		ParamAddress paramAddress = new ParamAddress(ParamID.WahEnable, 3);
		base.Params[new ParamAddress(ParamID.ControlSwitchAssign_1, 21)].RawValue = paramAddress.ToPackedUint();
		base.Params[new ParamAddress(ParamID.ControlSwitchMax_1, 21)].RawValue = 1u;
	}

	public override bool CanIgnoreMissingConversionParam(Param sourceParam)
	{
		if (sourceParam.Address.ID == ParamID.EQPresence_n12_12 && sourceParam.RawValue == 12)
		{
			return true;
		}
		return false;
	}
}
