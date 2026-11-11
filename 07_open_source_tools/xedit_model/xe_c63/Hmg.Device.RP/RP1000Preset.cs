using System;
using Hmg.Effect;
using Hmg.Parameter;

namespace Hmg.Device.RP;

public class RP1000Preset : XPreset
{
	private enum AmpMode
	{
		Internal,
		External
	}

	public new const int MaxNameLength = 16;

	public const int MaxParamCtrlLinks = 8;

	private const int MaxAssignableFootswitches = 5;

	private const int FirstAssignableFootswitchNum = 6;

	public const byte WahPosition = 3;

	public const byte CompressorPosition = 4;

	public const byte ModPitchPrePosition = 5;

	public const byte StompboxPosition = 6;

	public const byte AmpChannelPosition = 7;

	public const byte AmpAPosition = 8;

	public const byte CabAPosition = 9;

	public const byte FXLoopPosition = 10;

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

	public const byte EQAPosition = 24;

	public const byte LibCtrlPosition = 26;

	public const byte FootswitchPosition = 28;

	public const byte AmpLoopPosition = 33;

	public const byte StompLoopPosition = 34;

	private ModifierAssignParam[] _userAssignParams;

	private ModifierAssignParam[] _vswitchAssignParams;

	private ModifierAssignParam[] _vswitchPedalAssignParams;

	private RP1000Device _device;

	public override bool HasModifiers => true;

	public RP1000Preset(RP1000Device device)
		: base(260, 16, "http://www.digitech.com/xml/preset")
	{
		_device = device;
		ParamConverter converter = new TablePrmConverter(new string[2] { "Off", "On" });
		ParamConverter converter2 = new TablePrmConverter(new string[2] { "Odd", "Even" });
		ParamConverter converter3 = new TablePrmConverter(new string[2] { "HP", "LP" });
		ComplexParamConverter converter4 = new ComplexParamConverter(new ComplexParamItem[2]
		{
			new ComplexParamItem(1543u, "Pre"),
			new ComplexParamItem(1544u, "Post")
		});
		ComplexParamConverter converter5 = new ComplexParamConverter(new ComplexParamItem[5]
		{
			new ComplexParamItem(2180u, "3  "),
			new ComplexParamItem(2179u, "Eighth"),
			new ComplexParamItem(2178u, "Dotted Eighth"),
			new ComplexParamItem(2177u, "Quarter"),
			new ComplexParamItem(2176u, "Half")
		});
		ParamConverter paramConverter = new ValuePrmConverter(0f, 99f, 1f);
		new ValuePrmConverter(0f, 29f, 1f);
		new ValuePrmConverter(1f, 99f, 1f);
		ParamConverter converter6 = new ValuePrmConverter(1f, 100f, 1f);
		ParamConverter converter7 = new ValuePrmConverter(-12f, 12f, 1f, "dB");
		ParamConverter converter8 = new ValuePrmConverter(0f, 12f, 1f, "dB");
		new ValuePrmConverter(300f, 5000f, 1f);
		new ValuePrmConverter(500f, 8000f, 1f);
		ParamConverter converter9 = new ValuePrmConverter(0f, 49f, 1f);
		new TablePrmConverter(new string[8] { "CC1", "CC2", "CC3", "CC4", "CC5", "CC6", "CC7", "CC8" });
		ParamConverter[] converters = new ParamConverter[3]
		{
			new ValuePrmConverter(0u, 99f, 1f, -1f, "", "Left", "", "L"),
			new TablePrmConverter(99u, new string[1] { "Center" }),
			new ValuePrmConverter(100u, 1f, 99f, 1f, "", "Right", "", "R")
		};
		ParamConverter converter10 = new TablePrmConverter(new string[3] { "Triangle", "Sine", "Square" });
		ComplexParamItem[] items = new ComplexParamItem[27]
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
			new ComplexParamItem(627u, "JBL Lansing 2x15"),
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
			new ComplexParamItem(570u, "Direct")
		};
		ComplexParamConverter converter11 = new ComplexParamConverter(items);
		Param param = new ComplexParam(new ParamAddress(ParamID.CabType_1, 9), "Cab Type", converter11);
		base.Params.AddParam(param);
		Param param2 = new Param(new ParamAddress(ParamID.AmpGain_0_99, 8), "Amp Gain", paramConverter);
		base.Params.AddParam(param2);
		Param param3 = new Param(new ParamAddress(ParamID.AmpLevel_0_99, 8), "Amp Level", paramConverter);
		base.Params.AddParam(param3);
		Param param4 = new Param(new ParamAddress(ParamID.AmpBass_1_10, 8), "Amp Bass", new ValuePrmConverter(1f, 10f, "F1", 0.1f));
		base.Params.AddParam(param4);
		Param param5 = new Param(new ParamAddress(ParamID.AmpMid_1_10, 8), "Amp Mid", new ValuePrmConverter(1f, 10f, "F1", 0.1f));
		base.Params.AddParam(param5);
		Param param6 = new Param(new ParamAddress(ParamID.AmpTreble_1_10, 8), "Amp Treble", new ValuePrmConverter(1f, 10f, "F1", 0.1f));
		base.Params.AddParam(param6);
		ParamAddress[] controlledParams = new ParamAddress[2] { param3.Address, param.Address };
		ParamAddress[] controlledParams2 = new ParamAddress[4] { param3.Address, param4.Address, param5.Address, param6.Address };
		ParamAddress[] controlledParams3 = new ParamAddress[6] { param2.Address, param3.Address, param4.Address, param5.Address, param6.Address, param.Address };
		ComplexParamConverter converter12 = new ComplexParamConverter(new ComplexParamItem[55]
		{
			new MetaParamItem(307u, "'57 Tweed Champ®", controlledParams3),
			new MetaParamItem(308u, "'57 Tweed Deluxe®", controlledParams3),
			new MetaParamItem(309u, "'59 Tweed Bassman®", controlledParams3),
			new MetaParamItem(310u, "'62 Brown Bassman®", controlledParams3),
			new MetaParamItem(311u, "'65 Blackface Twin", controlledParams3),
			new MetaParamItem(312u, "'65 Blackface Deluxe®", controlledParams3),
			new MetaParamItem(313u, "'65 Plexi JTM-45", controlledParams3),
			new MetaParamItem(314u, "'68 Plexi Lead", controlledParams3),
			new MetaParamItem(315u, "'68 Plexi Jump Panel", controlledParams3),
			new MetaParamItem(316u, "'77 Master Volume", controlledParams3),
			new MetaParamItem(317u, "'83 JCM800", controlledParams3),
			new MetaParamItem(318u, "'93 JCM900", controlledParams3),
			new MetaParamItem(319u, "'01 JCM2000", controlledParams3),
			new MetaParamItem(322u, "'62 AC-15", controlledParams3),
			new MetaParamItem(323u, "'63 AC-30 TB", controlledParams3),
			new MetaParamItem(324u, "'69 Hiwatt 100", controlledParams3),
			new MetaParamItem(320u, "'81 Boogie Mark IIC", controlledParams3),
			new MetaParamItem(371u, "'93 Boogie Mark IV", controlledParams3),
			new MetaParamItem(321u, "'01 Dual Rectifier™", controlledParams3),
			new MetaParamItem(370u, "'02 Triple Rectifier™", controlledParams3),
			new MetaParamItem(386u, "'86 .22 Caliber", controlledParams3),
			new MetaParamItem(327u, "'99 Legacy VL-100", controlledParams3),
			new MetaParamItem(326u, "'96 Matchless HC30", controlledParams3),
			new MetaParamItem(385u, "'95 Matchless Chieftain", controlledParams3),
			new MetaParamItem(325u, "'88 Soldano 100", controlledParams3),
			new MetaParamItem(381u, "'69 Supergroup", controlledParams3),
			new MetaParamItem(380u, "'60 GA-40", controlledParams3),
			new MetaParamItem(372u, "'73 OR-120", controlledParams3),
			new MetaParamItem(373u, "'02 PV 5150® II", controlledParams3),
			new MetaParamItem(374u, "'89 RG100", controlledParams3),
			new MetaParamItem(375u, "'84 JC-120 Jazz", controlledParams3),
			new MetaParamItem(376u, "'67 Solar 100", controlledParams3),
			new MetaParamItem(331u, "DigiTech® Solo", controlledParams3),
			new MetaParamItem(332u, "DigiTech® Metal", controlledParams3),
			new MetaParamItem(333u, "DigiTech® Bright Clean", controlledParams3),
			new MetaParamItem(334u, "DigiTech® Chunk", controlledParams3),
			new MetaParamItem(335u, "DigiTech® Clean Tube", controlledParams3),
			new MetaParamItem(337u, "DigiTech® High Gain", controlledParams3),
			new MetaParamItem(338u, "DigiTech® Blues", controlledParams3),
			new MetaParamItem(339u, "DigiTech® Fuzz", controlledParams3),
			new MetaParamItem(330u, "DigiTech® Spank", controlledParams3),
			new MetaParamItem(328u, "RP2101 Clean Tube", controlledParams3),
			new MetaParamItem(329u, "RP2101 Sat Tube", controlledParams3),
			new MetaParamItem(336u, "DigiTech® Crunch", controlledParams3),
			new MetaParamItem(377u, "DigiTech® Monster", controlledParams3),
			new MetaParamItem(378u, "DigiTech® Tweedface", controlledParams3),
			new MetaParamItem(379u, "DigiTech® Blackbass", controlledParams3),
			new MetaParamItem(368u, "DigiTech® Stoner Rock", controlledParams3),
			new MetaParamItem(369u, "DigiTech® Dark Metal", controlledParams3),
			new MetaParamItem(382u, "DigiTech® Transistor", controlledParams3),
			new MetaParamItem(383u, "DigiTech® Brown Sound", controlledParams3),
			new MetaParamItem(384u, "DigiTech® Mosh", controlledParams3),
			new MetaParamItem(341u, "Dread Acoustic", controlledParams2),
			new MetaParamItem(340u, "Jumbo Acoustic", controlledParams2),
			new MetaParamItem(306u, "Direct", controlledParams)
		});
		Param param7 = new MetaParam(new ParamAddress(ParamID.AmpType_1, 8), "Amp Type", converter12, base.Params);
		base.Params.AddParam(param7);
		Param param8 = new Param(new ParamAddress(ParamID.EQEnable_1, 24), "EQ Enable", converter);
		base.Params.AddParam(param8);
		new ValuePrmConverter(-12f, 12f, 1f, "dB");
		new ValuePrmConverter(50f, 300f, 1f, "Hz");
		ValuePrmConverter valuePrmConverter = new ValuePrmConverter(300f, 999f, 1f, "Hz");
		ValuePrmConverter valuePrmConverter2 = new ValuePrmConverter(valuePrmConverter.RangeMax + 1, 1f, 5f, 0.001f, "F3", "", "kHz", "k");
		ValuePrmConverter valuePrmConverter3 = new ValuePrmConverter(500f, 999f, 1f, "Hz");
		ValuePrmConverter valuePrmConverter4 = new ValuePrmConverter(valuePrmConverter3.RangeMax + 1, 1f, 8f, 0.001f, "F3", "", "kHz", "k");
		ParamConverter converter13 = new TablePrmConverter(new string[3] { "Wide", "Medium", "Narrow" });
		Param param9 = new Param(new ParamAddress(ParamID.EQLowBandwidth_W_M_N, 24), "EQ Low Bandwidth", converter13);
		base.Params.AddParam(param9);
		Param param10 = new Param(new ParamAddress(ParamID.EQMidBandwidth_W_M_N, 24), "EQ Mid Bandwidth", converter13);
		base.Params.AddParam(param10);
		Param param11 = new Param(new ParamAddress(ParamID.EQHighBandwidth_W_M_N, 24), "EQ High Bandwidth", converter13);
		base.Params.AddParam(param11);
		Param param12 = new Param(new ParamAddress(ParamID.EQLowFreq_60_500Hz, 24), "EQ Low Freq", new TablePrmConverter(new string[38]
		{
			"60Hz", "63Hz", "67Hz", "71Hz", "75Hz", "80Hz", "85Hz", "90Hz", "95Hz", "100Hz",
			"106Hz", "112Hz", "118Hz", "125Hz", "132Hz", "140Hz", "150Hz", "160Hz", "170Hz", "180Hz",
			"190Hz", "200Hz", "212Hz", "224Hz", "236Hz", "250Hz", "265Hz", "280Hz", "300Hz", "315Hz",
			"335Hz", "355Hz", "375Hz", "400Hz", "425Hz", "450Hz", "475Hz", "500Hz"
		}));
		base.Params.AddParam(param12);
		Param param13 = new Param(new ParamAddress(ParamID.EQMidFreq_300_4000Hz, 24), "EQ Mid Freq", new TablePrmConverter(new string[46]
		{
			"300Hz", "315Hz", "335Hz", "355Hz", "375Hz", "400Hz", "425Hz", "450Hz", "475Hz", "500Hz",
			"530Hz", "560Hz", "600Hz", "630Hz", "670Hz", "710Hz", "750Hz", "800Hz", "850Hz", "900Hz",
			"950Hz", "1kHz", "1.06kHz", "1.12kHz", "1.18kHz", "1.25kHz", "1.32kHz", "1.4kHz", "1.5kHz", "1.6kHz",
			"1.7kHz", "1.8kHz", "1.9kHz", "2kHz", "2.12kHz", "2.24kHz", "2.36kHz", "2.5kHz", "2.65kHz", "2.8kHz",
			"3kHz", "3.15kHz", "3.35kHz", "3.55kHz", "3.75kHz", "4kHz"
		}));
		base.Params.AddParam(param13);
		Param param14 = new Param(new ParamAddress(ParamID.EQHighFreq_2000_8000Hz, 24), "EQ High Freq", new TablePrmConverter(new string[25]
		{
			"2kHz", "2.12kHz", "2.24kHz", "2.36kHz", "2.5kHz", "2.65kHz", "2.8kHz", "3kHz", "3.15kHz", "3.35kHz",
			"3.55kHz", "3.75kHz", "4kHz", "4.25kHz", "4.5kHz", "4.75kHz", "5kHz", "5.3kHz", "5.6kHz", "6kHz",
			"6.3kHz", "6.7kHz", "7.1kHz", "7.5kHz", "8kHz"
		}));
		base.Params.AddParam(param14);
		Param param15 = new Param(new ParamAddress(ParamID.EQBass_n12_12, 24), "EQ Low Level", converter7);
		base.Params.AddParam(param15);
		Param param16 = new Param(new ParamAddress(ParamID.EQMidrange_n12_12, 24), "EQ Mid Level", converter7);
		base.Params.AddParam(param16);
		Param param17 = new Param(new ParamAddress(ParamID.EQTreble_n12_12, 24), "EQ High Level", converter7);
		base.Params.AddParam(param17);
		Param param18 = new Param(new ParamAddress(ParamID.WahEnable, 3), "Wah Enable", converter);
		base.Params.AddParam(param18);
		Param param19 = new Param(new ParamAddress(ParamID.WahPosition_0_99, 3), "Wah Pedal", paramConverter);
		base.Params.AddParam(param19);
		Param param20 = new Param(new ParamAddress(ParamID.WahVolBoostLevel_0_12, 3), "Wah Level", converter8);
		base.Params.AddParam(param20);
		Param param21 = new ComplexParam(new ParamAddress(ParamID.WahType_1, 3), "Wah Type", new ComplexParamConverter(new ComplexParamItem[3]
		{
			new ComplexParamItem(132u, "Cry Wah"),
			new ComplexParamItem(134u, "Clyde Wah"),
			new ComplexParamItem(133u, "Full Range")
		}));
		base.Params.AddParam(param21);
		Param param22 = new Param(new ParamAddress(ParamID.CompEnable, 4), "Compressor Enable", converter);
		base.Params.AddParam(param22);
		Param param23 = new Param(new ParamAddress(ParamID.CompSustain_0_99, 4), "Compressor Sustain", paramConverter);
		base.Params.AddParam(param23);
		Param param24 = new Param(new ParamAddress(ParamID.CompTone_0_99, 4), "Compressor Tone", paramConverter);
		base.Params.AddParam(param24);
		Param param25 = new Param(new ParamAddress(ParamID.CompLevel_0_99, 4), "Compressor Level", paramConverter);
		base.Params.AddParam(param25);
		Param param26 = new Param(new ParamAddress(ParamID.CompAttack_0_99, 4), "Compressor Attack", paramConverter);
		base.Params.AddParam(param26);
		Param param27 = new Param(new ParamAddress(ParamID.CompSensitivity_0_99, 4), "Compressor Sensitivity", paramConverter);
		base.Params.AddParam(param27);
		Param param28 = new Param(new ParamAddress(ParamID.CompOutput_0_99, 4), "Compressor Output", paramConverter);
		base.Params.AddParam(param28);
		Param param29 = new MetaParam(new ParamAddress(ParamID.CompType_1, 4), "Comp Type", new ComplexParamConverter(new ComplexParamItem[3]
		{
			new MetaParamItem(195u, "Digi Comp", new ParamAddress[4] { param23.Address, param24.Address, param25.Address, param26.Address }),
			new MetaParamItem(196u, "CS Comp", new ParamAddress[3] { param23.Address, param26.Address, param25.Address }),
			new MetaParamItem(197u, "Dyna Comp", new ParamAddress[2] { param27.Address, param28.Address })
		}), base.Params);
		base.Params.AddParam(param29);
		Param param30 = new Param(new ParamAddress(ParamID.ModPitchEnable, 14), "Chorus/FX Enable", converter);
		base.Params.AddParam(param30);
		Param param31 = new ComplexParam(new ParamAddress(ParamID.ModPitchPrePost_1, 14), "Chorus/FX Position", converter4);
		base.Params.AddParam(param31);
		Param param32 = new Param(new ParamAddress(ParamID.ChorusSpeed_0_99, 14), "Chorus Speed", paramConverter);
		base.Params.AddParam(param32);
		Param param33 = new Param(new ParamAddress(ParamID.ChorusRate_0_99, 14), "Chorus Rate", paramConverter);
		base.Params.AddParam(param33);
		Param param34 = new Param(new ParamAddress(ParamID.ChorusDepth_0_99, 14), "Chorus Depth", paramConverter);
		base.Params.AddParam(param34);
		Param param35 = new Param(new ParamAddress(ParamID.ChorusWaveform_TSS, 14), "Chorus Waveform", converter10);
		base.Params.AddParam(param35);
		Param param36 = new Param(new ParamAddress(ParamID.ChorusLevel_0_99, 14), "Chorus Level", paramConverter);
		base.Params.AddParam(param36);
		Param param37 = new Param(new ParamAddress(ParamID.ChorusWidth_0_99, 14), "Chorus Width", paramConverter);
		base.Params.AddParam(param37);
		Param param38 = new Param(new ParamAddress(ParamID.ChorusIntensity_0_99, 14), "Chorus Intensity", paramConverter);
		base.Params.AddParam(param38);
		Param param39 = new Param(new ParamAddress(ParamID.FlangerMixDeprecated_0_99, 14), "Flanger Speed", paramConverter);
		base.Params.AddParam(param39);
		Param param40 = new Param(new ParamAddress(ParamID.FlangerDepth_0_99, 14), "Flanger Depth", paramConverter);
		base.Params.AddParam(param40);
		Param param41 = new Param(new ParamAddress(ParamID.FlangerRegen_0_99, 14), "Flanger Regen", paramConverter);
		base.Params.AddParam(param41);
		Param param42 = new Param(new ParamAddress(ParamID.FlangerWaveform_TSS, 14), "Flanger Waveform", converter10);
		base.Params.AddParam(param42);
		Param param43 = new Param(new ParamAddress(ParamID.FlangerMix_0_99, 14), "Flanger Level", paramConverter);
		base.Params.AddParam(param43);
		Param param44 = new Param(new ParamAddress(ParamID.FlangerWidth_0_99, 14), "Flanger Width", paramConverter);
		base.Params.AddParam(param44);
		Param param45 = new Param(new ParamAddress(ParamID.FlangerColor_0_99, 14), "Flanger Color", paramConverter);
		base.Params.AddParam(param45);
		Param param46 = new Param(new ParamAddress(ParamID.FlangerManual_0_99, 14), "Flanger Manual", paramConverter);
		base.Params.AddParam(param46);
		Param param47 = new Param(new ParamAddress(ParamID.FlangerRate_0_99, 14), "Flanger Rate", paramConverter);
		base.Params.AddParam(param47);
		Param param48 = new Param(new ParamAddress(ParamID.FlangerRange_0_99, 14), "Flanger Range", paramConverter);
		base.Params.AddParam(param48);
		Param param49 = new Param(new ParamAddress(ParamID.FlangerEnhance_0_99, 14), "Flanger Enhance", paramConverter);
		base.Params.AddParam(param49);
		Param param50 = new Param(new ParamAddress(ParamID.FlangerHarmonics_Odd_Even, 14), "Flanger Harmonics", converter2);
		base.Params.AddParam(param50);
		Param param51 = new Param(new ParamAddress(ParamID.FlangerFrequency_0_99, 14), "Flanger Frequency", paramConverter);
		base.Params.AddParam(param51);
		Param param52 = new Param(new ParamAddress(ParamID.TrigFlangerSpeed_0_99, 14), "Trig Flanger Speed", paramConverter);
		base.Params.AddParam(param52);
		Param param53 = new Param(new ParamAddress(ParamID.TrigFlangerSens_0_99, 14), "Trig Flanger Sens", paramConverter);
		base.Params.AddParam(param53);
		Param param54 = new Param(new ParamAddress(ParamID.TrigFlangerLfoStart_0_99, 14), "Trig Flanger Lfo Start", paramConverter);
		base.Params.AddParam(param54);
		Param param55 = new Param(new ParamAddress(ParamID.TrigFlangerLevel_0_99, 14), "Trig Flanger Level", paramConverter);
		base.Params.AddParam(param55);
		Param param56 = new Param(new ParamAddress(ParamID.TrigPhaserSpeed_0_99, 14), "Trig Phaser Speed", paramConverter);
		base.Params.AddParam(param56);
		Param param57 = new Param(new ParamAddress(ParamID.TrigPhaserSens_0_99, 14), "Trig Phaser Sens", paramConverter);
		base.Params.AddParam(param57);
		Param param58 = new Param(new ParamAddress(ParamID.TrigPhaserLfoStart_0_99, 14), "Trig Phaser Lfo Start", paramConverter);
		base.Params.AddParam(param58);
		Param param59 = new Param(new ParamAddress(ParamID.TrigPhaserLevel_0_99, 14), "Trig Phaser Level", paramConverter);
		base.Params.AddParam(param59);
		Param param60 = new Param(new ParamAddress(ParamID.PhaserSpeed_1_99, 14), "Phaser Speed", paramConverter);
		base.Params.AddParam(param60);
		Param param61 = new Param(new ParamAddress(ParamID.PhaserDepth_1_99, 14), "Phaser Depth", paramConverter);
		base.Params.AddParam(param61);
		Param param62 = new Param(new ParamAddress(ParamID.PhaserRegen_0_99, 14), "Phaser Regen", paramConverter);
		base.Params.AddParam(param62);
		Param param63 = new Param(new ParamAddress(ParamID.PhaserWaveform_TSS, 14), "Phaser Waveform", converter10);
		base.Params.AddParam(param63);
		Param param64 = new Param(new ParamAddress(ParamID.PhaserLevel_0_99, 14), "Phaser Level", paramConverter);
		base.Params.AddParam(param64);
		Param param65 = new Param(new ParamAddress(ParamID.PhaserColor_Off_On, 14), "Phaser Color", converter);
		base.Params.AddParam(param65);
		Param param66 = new Param(new ParamAddress(ParamID.PhaserIntensity_1_4, 14), "Phaser Intensity", new ValuePrmConverter(1f, 4f, 1f));
		base.Params.AddParam(param66);
		Param param67 = new Param(new ParamAddress(ParamID.PhaserRate_0_99, 14), "Phaser Rate", paramConverter);
		base.Params.AddParam(param67);
		Param param68 = new Param(new ParamAddress(ParamID.TremSpeed_0_99, 14), "Tremolo Speed", paramConverter);
		base.Params.AddParam(param68);
		Param param69 = new Param(new ParamAddress(ParamID.TremDepth_0_99, 14), "Tremolo Depth", paramConverter);
		base.Params.AddParam(param69);
		Param param70 = new Param(new ParamAddress(ParamID.TremWaveform_TSS, 14), "Tremolo Waveform", converter10);
		base.Params.AddParam(param70);
		Param param71 = new Param(new ParamAddress(ParamID.PannerSpeed_0_99, 14), "Panner Speed", paramConverter);
		base.Params.AddParam(param71);
		Param param72 = new Param(new ParamAddress(ParamID.PannerDepth_0_99, 14), "Panner Depth", paramConverter);
		base.Params.AddParam(param72);
		Param param73 = new Param(new ParamAddress(ParamID.PannerWaveform_TSS, 14), "Panner Waveform", converter10);
		base.Params.AddParam(param73);
		Param param74 = new Param(new ParamAddress(ParamID.SynthTalkAttack_0_99, 14), "SynthTalk Attack", paramConverter);
		base.Params.AddParam(param74);
		Param param75 = new Param(new ParamAddress(ParamID.SynthTalkRelease_0_99, 14), "SynthTalk Release", paramConverter);
		base.Params.AddParam(param75);
		Param param76 = new Param(new ParamAddress(ParamID.SynthTalkSensitivity_0_99, 14), "SynthTalk Sens", paramConverter);
		base.Params.AddParam(param76);
		Param param77 = new Param(new ParamAddress(ParamID.SynthTalkVox_0_99, 14), "SynthTalk Vox", paramConverter);
		base.Params.AddParam(param77);
		Param param78 = new Param(new ParamAddress(ParamID.SynthTalkBalance_n99_99, 14), "SynthTalk Balance", converters);
		base.Params.AddParam(param78);
		Param param79 = new Param(new ParamAddress(ParamID.VibSpeed_0_99, 14), "Vibrato Speed", paramConverter);
		base.Params.AddParam(param79);
		Param param80 = new Param(new ParamAddress(ParamID.VibDepth_0_99, 14), "Vibrato Depth", paramConverter);
		base.Params.AddParam(param80);
		Param param81 = new Param(new ParamAddress(ParamID.DigiTechVibroPanSpeed_0_99, 14), "VibroPan Speed", paramConverter);
		base.Params.AddParam(param81);
		Param param82 = new Param(new ParamAddress(ParamID.DigiTechVibroPanDepth_0_99, 14), "VibroPan Depth", paramConverter);
		base.Params.AddParam(param82);
		Param param83 = new Param(new ParamAddress(ParamID.DigiTechVibroPanPhase_0_99, 14), "VibroPan Vibro/Pan", paramConverter);
		base.Params.AddParam(param83);
		Param param84 = new Param(new ParamAddress(ParamID.DigiTechVibroPanWaveForm_TSS, 14), "VibroPan Waveform", converter10);
		base.Params.AddParam(param84);
		Param param85 = new Param(new ParamAddress(ParamID.RotarySpeed_0_99, 14), "Rotary Speed", paramConverter);
		base.Params.AddParam(param85);
		Param param86 = new Param(new ParamAddress(ParamID.RotaryDepth_0_99, 14), "Rotary Intensity", paramConverter);
		base.Params.AddParam(param86);
		Param param87 = new Param(new ParamAddress(ParamID.RotaryDoppler_0_99, 14), "Rotary Doppler", paramConverter);
		base.Params.AddParam(param87);
		Param param88 = new Param(new ParamAddress(ParamID.RotaryXoverFreq_200_1500, 14), "Rotary Crossover", paramConverter);
		base.Params.AddParam(param88);
		ValuePrmConverter valuePrmConverter5 = new ValuePrmConverter(200f, 990f, 10f, "Hz");
		new ValuePrmConverter(valuePrmConverter5.RangeMax + 1, 1f, 1.5f, 0.01f, "F2", "", "kHz", "");
		Param param89 = new Param(new ParamAddress(ParamID.UnivibePedalSpeed_0_99, 14), "Unovibe Pedal Speed", paramConverter);
		base.Params.AddParam(param89);
		Param param90 = new Param(new ParamAddress(ParamID.UnivibeIntensity_0_99, 14), "Unovibe Intensity", paramConverter);
		base.Params.AddParam(param90);
		Param param91 = new Param(new ParamAddress(ParamID.UnivibeMode_1, 14), "Unovibe Chorus/Vibrato", new TablePrmConverter(0u, new string[2] { "Chorus", "Vibrato" }));
		base.Params.AddParam(param91);
		Param param92 = new Param(new ParamAddress(ParamID.UnivibeVolume_0_99, 14), "Unovibe Volume", paramConverter);
		base.Params.AddParam(param92);
		Param param93 = new Param(new ParamAddress(ParamID.AutoYaSpeed_0_99, 14), "AutoYa Speed", paramConverter);
		base.Params.AddParam(param93);
		Param param94 = new Param(new ParamAddress(ParamID.AutoYaRange_0_49, 14), "AutoYa Range", converter9);
		base.Params.AddParam(param94);
		Param param95 = new Param(new ParamAddress(ParamID.AutoYaIntensity_0_99, 14), "AutoYa Intensity", paramConverter);
		base.Params.AddParam(param95);
		Param param96 = new Param(new ParamAddress(ParamID.YaYaPedal_0_99, 14), "YaYa Pedal", paramConverter);
		base.Params.AddParam(param96);
		Param param97 = new Param(new ParamAddress(ParamID.YaYaRange_0_49, 14), "YaYa Range", converter9);
		base.Params.AddParam(param97);
		Param param98 = new Param(new ParamAddress(ParamID.YaYaIntensity_0_99, 14), "YaYa Intensity", paramConverter);
		base.Params.AddParam(param98);
		Param param99 = new Param(new ParamAddress(ParamID.EnvelopeMixDeprecated_0_99, 14), "Envelope Range", paramConverter);
		base.Params.AddParam(param99);
		Param param100 = new Param(new ParamAddress(ParamID.EnvelopeSensitivity_0_99, 14), "Envelope Sensitivity", paramConverter);
		base.Params.AddParam(param100);
		Param param101 = new Param(new ParamAddress(ParamID.EnvelopeBlend_0_99, 14), "Envelope Blend", paramConverter);
		base.Params.AddParam(param101);
		Param param102 = new Param(new ParamAddress(ParamID.WhamAmount_2, 14), "Whammy Amount", new TablePrmConverter(new string[16]
		{
			"OctUp", "2OctUp", "2ndDn", "Rv2nd", "4thDn", "OctDn", "2OctDn", "DivBmb", "M3>Ma3", "2ndMa3",
			"3rd4th", "4th5th", "5thOct", "HOctUp", "HOctDn", "OctU>D"
		}));
		base.Params.AddParam(param102);
		Param param103 = new Param(new ParamAddress(ParamID.WhamPedal_0_99, 14), "Whammy Pedal", paramConverter);
		base.Params.AddParam(param103);
		Param param104 = new Param(new ParamAddress(ParamID.WhamMix_0_99, 14), "Whammy Mix", paramConverter);
		base.Params.AddParam(param104);
		Param param105 = new ComplexParam(new ParamAddress(ParamID.WhamPrePost_1, 14), "Mod Pre/Post", converter4);
		base.Params.AddParam(param105);
		Param param106 = new Param(new ParamAddress(ParamID.IPSShiftAmount_1, 14), "Harmony Amount", new TablePrmConverter(new string[14]
		{
			"Oct Dn", "7th Dn", "6th Dn", "5th Dn", "4th Dn", "3rd Dn", "2nd Dn", "2nd Up", "3rd Up", "4th Up",
			"5th Up", "6th Up", "7th Up", "Oct Up"
		}));
		base.Params.AddParam(param106);
		Param param107 = new Param(new ParamAddress(ParamID.IPSScale_1, 14), "Harmony Scale", new TablePrmConverter(new string[6] { "Major", "Minor", "Dorian", "Mixlyd", "Lydian", "HMinor" }));
		base.Params.AddParam(param107);
		Param param108 = new Param(new ParamAddress(ParamID.IPSKey_1, 14), "Harmony Key", new TablePrmConverter(new string[12]
		{
			"E", " F", "Gb", " G", "Ab", " A", "Bb", " B", " C", "Db",
			" D", "Eb"
		}));
		base.Params.AddParam(param108);
		Param param109 = new Param(new ParamAddress(ParamID.IPSLevel_0_99, 14), "Harmony Level", paramConverter);
		base.Params.AddParam(param109);
		Param param110 = new Param(new ParamAddress(ParamID.DetuneAmount_n24_24, 14), "Detune Amount", new ValuePrmConverter(-24f, 24f, 1f, " cent"));
		base.Params.AddParam(param110);
		Param param111 = new Param(new ParamAddress(ParamID.DetuneLevel_0_99, 14), "Detune Level", paramConverter);
		base.Params.AddParam(param111);
		Param param112 = new Param(new ParamAddress(ParamID.PitchAmount_n12_24, 14), "Pitch Shift Amount", new ValuePrmConverter(-24f, 24f, 1f, " semitones"));
		base.Params.AddParam(param112);
		Param param113 = new Param(new ParamAddress(ParamID.PitchBalance_0_99, 14), "Pitch Shift Mix", paramConverter);
		base.Params.AddParam(param113);
		Param param114 = new Param(new ParamAddress(ParamID.PitchOctave1_0_99, 14), "Octaver Octave 1", paramConverter);
		base.Params.AddParam(param114);
		Param param115 = new Param(new ParamAddress(ParamID.PitchOctave2_0_99, 14), "Octaver Octave 2", paramConverter);
		base.Params.AddParam(param115);
		Param param116 = new Param(new ParamAddress(ParamID.PitchOctaveDryLevel_0_99, 14), "Octaver Dry Level", paramConverter);
		base.Params.AddParam(param116);
		Param param117 = new Param(new ParamAddress(ParamID.StepFilterSpeed_0_99, 14), "Step Filter Speed", paramConverter);
		base.Params.AddParam(param117);
		Param param118 = new Param(new ParamAddress(ParamID.StepFilterIntensity_0_99, 14), "Step Filter Intensity", paramConverter);
		base.Params.AddParam(param118);
		Param param119 = new Param(new ParamAddress(ParamID.SampleHoldSpeed_0_99, 14), "Sample Hold Speed", paramConverter);
		base.Params.AddParam(param119);
		Param param120 = new Param(new ParamAddress(ParamID.SampleHoldIntensity_0_99, 14), "Sample Hold Intensity", paramConverter);
		base.Params.AddParam(param120);
		Param param121 = new MetaParam(new ParamAddress(ParamID.ModPitchType_1, 14), "Mod Type", new ComplexParamConverter(new ComplexParamItem[38]
		{
			new MetaParamItem(891u, "CE Chorus", new ParamAddress[3] { param31.Address, param32.Address, param34.Address }),
			new MetaParamItem(892u, "TC Chorus", new ParamAddress[4] { param31.Address, param32.Address, param37.Address, param38.Address }),
			new MetaParamItem(889u, "Chorus", new ParamAddress[5] { param31.Address, param32.Address, param34.Address, param35.Address, param36.Address }),
			new MetaParamItem(914u, "Glisten Chorus", new ParamAddress[4] { param31.Address, param32.Address, param34.Address, param36.Address }),
			new MetaParamItem(890u, "Multi Chorus", new ParamAddress[5] { param31.Address, param32.Address, param34.Address, param35.Address, param36.Address }),
			new MetaParamItem(918u, "VooDoo Chorus", new ParamAddress[3] { param31.Address, param32.Address, param38.Address }),
			new MetaParamItem(919u, "Small Clone Chorus", new ParamAddress[3] { param31.Address, param33.Address, param34.Address }),
			new MetaParamItem(893u, "Flanger", new ParamAddress[6] { param31.Address, param39.Address, param40.Address, param41.Address, param43.Address, param42.Address }),
			new MetaParamItem(894u, "Trig Flanger", new ParamAddress[5] { param31.Address, param52.Address, param53.Address, param54.Address, param55.Address }),
			new MetaParamItem(920u, "Filter Flange", new ParamAddress[5] { param31.Address, param39.Address, param40.Address, param41.Address, param51.Address }),
			new MetaParamItem(895u, "MXR Flanger", new ParamAddress[5] { param31.Address, param39.Address, param44.Address, param41.Address, param46.Address }),
			new MetaParamItem(896u, "EH Flanger", new ParamAddress[4] { param31.Address, param47.Address, param48.Address, param45.Address }),
			new MetaParamItem(915u, "AD Flanger", new ParamAddress[6] { param31.Address, param39.Address, param49.Address, param48.Address, param46.Address, param50.Address }),
			new MetaParamItem(897u, "Phaser", new ParamAddress[6] { param31.Address, param60.Address, param61.Address, param62.Address, param64.Address, param63.Address }),
			new MetaParamItem(898u, "Trig Phaser", new ParamAddress[5] { param31.Address, param56.Address, param57.Address, param58.Address, param59.Address }),
			new MetaParamItem(899u, "MXR Phaser", new ParamAddress[3] { param31.Address, param60.Address, param66.Address }),
			new MetaParamItem(900u, "EH Phaser", new ParamAddress[3] { param31.Address, param67.Address, param65.Address }),
			new MetaParamItem(864u, "Vibrato", new ParamAddress[3] { param31.Address, param79.Address, param80.Address }),
			new MetaParamItem(865u, "Rotary", new ParamAddress[5] { param31.Address, param85.Address, param86.Address, param87.Address, param88.Address }),
			new MetaParamItem(911u, "VibroPan", new ParamAddress[5] { param31.Address, param81.Address, param82.Address, param83.Address, param84.Address }),
			new MetaParamItem(912u, "Unovibe", new ParamAddress[5] { param31.Address, param89.Address, param90.Address, param91.Address, param92.Address }),
			new MetaParamItem(862u, "Tremolo", new ParamAddress[4] { param31.Address, param68.Address, param69.Address, param70.Address }),
			new MetaParamItem(916u, "ScatterTrem", new ParamAddress[3] { param31.Address, param68.Address, param69.Address }),
			new MetaParamItem(904u, "Opto Tremolo", new ParamAddress[3] { param31.Address, param68.Address, param69.Address }),
			new MetaParamItem(905u, "Bias Tremolo", new ParamAddress[3] { param31.Address, param68.Address, param69.Address }),
			new MetaParamItem(863u, "Panner", new ParamAddress[4] { param31.Address, param71.Address, param72.Address, param73.Address }),
			new MetaParamItem(906u, "Envelope", new ParamAddress[3] { param31.Address, param100.Address, param99.Address }),
			new MetaParamItem(910u, "FX25", new ParamAddress[4] { param31.Address, param101.Address, param100.Address, param99.Address }),
			new MetaParamItem(907u, "AutoYa", new ParamAddress[4] { param31.Address, param93.Address, param95.Address, param94.Address }),
			new MetaParamItem(908u, "YaYa", new ParamAddress[4] { param31.Address, param96.Address, param98.Address, param97.Address }),
			new MetaParamItem(913u, "Synth Talk", new ParamAddress[6] { param31.Address, param74.Address, param75.Address, param77.Address, param76.Address, param78.Address }),
			new MetaParamItem(909u, "Step Filter", new ParamAddress[3] { param31.Address, param117.Address, param118.Address }),
			new MetaParamItem(917u, "Sample/Hold", new ParamAddress[3] { param31.Address, param119.Address, param120.Address }),
			new MetaParamItem(1344u, "Whammy", new ParamAddress[4] { param105.Address, param102.Address, param103.Address, param104.Address }),
			new MetaParamItem(1347u, "Pitch Shift", new ParamAddress[3] { param31.Address, param112.Address, param113.Address }),
			new MetaParamItem(1346u, "Detune", new ParamAddress[3] { param31.Address, param110.Address, param111.Address }),
			new MetaParamItem(1345u, "Harmony Pitch", new ParamAddress[5] { param31.Address, param106.Address, param108.Address, param107.Address, param109.Address }),
			new MetaParamItem(901u, "Octaver", new ParamAddress[4] { param31.Address, param114.Address, param115.Address, param116.Address })
		}), base.Params);
		base.Params.AddParam(param121);
		Param param122 = new Param(new ParamAddress(ParamID.DelayEnable, 15), "Delay Enable", converter);
		base.Params.AddParam(param122);
		Param param123 = new Param(new ParamAddress(ParamID.DelayFeedback_0_RHold, 15), "Delay Repeats", new ParamConverter[2]
		{
			paramConverter,
			new TablePrmConverter(paramConverter.RangeMax + 1, new string[1] { "RHOLD" })
		});
		base.Params.AddParam(param123);
		Param param124 = new Param(new ParamAddress(ParamID.DelayFeedback_0_99, 15), "Delay Repeats", paramConverter);
		base.Params.AddParam(param124);
		Param param125 = new Param(new ParamAddress(ParamID.DelayDuckerThresh_0_99, 15), "Delay Duck Thresh", paramConverter);
		base.Params.AddParam(param125);
		Param param126 = new Param(new ParamAddress(ParamID.DelayLevel_0_99, 15), "Delay Level", paramConverter);
		base.Params.AddParam(param126);
		Param param127 = new Param(new ParamAddress(ParamID.DelayModDepth_0_99, 15), "Delay Depth", paramConverter);
		base.Params.AddParam(param127);
		Param param128 = new Param(new ParamAddress(ParamID.DelayMix_0_99, 15), "Delay Mix", paramConverter);
		base.Params.AddParam(param128);
		Param param129 = new Param(new ParamAddress(ParamID.DelayDuckerLevel_0_99, 15), "Delay Duck Level", paramConverter);
		base.Params.AddParam(param129);
		Param param130 = new Param(new ParamAddress(ParamID.DelayTapeWow_0_99, 15), "Delay Tape Wow", paramConverter);
		base.Params.AddParam(param130);
		Param param131 = new Param(new ParamAddress(ParamID.DelayTapeFlutter_0_99, 15), "Delay Tape Flutter", paramConverter);
		base.Params.AddParam(param131);
		Param param132 = new Param(new ParamAddress(ParamID.DelayVolume_0_99, 15), "Delay Volume", paramConverter);
		base.Params.AddParam(param132);
		Param param133 = new Param(new ParamAddress(ParamID.DelayTime_24ms_310ms, 15), "Delay Repeat Rate", new ValuePrmConverter(24f, 310f, 1f, "ms"));
		base.Params.AddParam(param133);
		Param param134 = new Param(new ParamAddress(ParamID.DelayEcho_0_99, 15), "Delay Echo", paramConverter);
		base.Params.AddParam(param134);
		Param param135 = new Param(new ParamAddress(ParamID.DelayTime_110ms_870ms, 15), "Delay Time", new ValuePrmConverter(110f, 870f, 1f, "ms"));
		base.Params.AddParam(param135);
		Param param136 = new Param(new ParamAddress(ParamID.DelayTime_150ms_4800ms, 15), "Delay Time", new ParamConverter[2]
		{
			new ValuePrmConverter(0u, 150f, 999f, 1f, "", "", "ms", "m"),
			new ValuePrmConverter(850u, 1f, 4.8f, 0.001f, "F3", "", "s", "s")
		});
		base.Params.AddParam(param136);
		Param param137 = new Param(new ParamAddress(ParamID.DelayIntensity_0_99, 15), "Delay Intensity", paramConverter);
		base.Params.AddParam(param137);
		Param param138 = new Param(new ParamAddress(ParamID.DelayTapTime_0_5s, 15), "Delay Tap Time", new ParamConverter[2]
		{
			new ValuePrmConverter(0u, 0f, 999f, 1f, "", "", "ms", "m"),
			new ValuePrmConverter(1000u, 1f, 5f, 0.001f, "F3", "", "s", "s")
		});
		base.Params.AddParam(param138);
		Param param139 = new Param(new ParamAddress(ParamID.DelayTapTime_10m_5s, 15), "Delay Tap Time", new ParamConverter[2]
		{
			new ValuePrmConverter(0u, 10f, 999f, 1f, "", "", "ms", "m"),
			new ValuePrmConverter(990u, 1f, 5f, 0.001f, "F2", "", "s", "s")
		});
		base.Params.AddParam(param139);
		Param param140 = new Param(new ParamAddress(ParamID.DelayTapRatio_1_100, 15), "Delay Tap Ratio", converter6);
		base.Params.AddParam(param140);
		Param param141 = new ComplexParam(new ParamAddress(ParamID.DelayTempoDivision, 15), "Delay Tempo Division", converter5);
		base.Params.AddParam(param141);
		Param param142 = new MetaParam(new ParamAddress(ParamID.DelayType_1, 15), "Delay Type", new ComplexParamConverter(new ComplexParamItem[10]
		{
			new MetaParamItem(1053u, "Analog", new ParamAddress[4] { param138.Address, param123.Address, param126.Address, param141.Address }),
			new MetaParamItem(1058u, "DM-2", new ParamAddress[4] { param133.Address, param134.Address, param137.Address, param141.Address }),
			new MetaParamItem(1052u, "Digital", new ParamAddress[6] { param138.Address, param123.Address, param125.Address, param129.Address, param126.Address, param141.Address }),
			new MetaParamItem(1054u, "Modulated", new ParamAddress[5] { param139.Address, param123.Address, param127.Address, param126.Address, param141.Address }),
			new MetaParamItem(1055u, "Pong", new ParamAddress[6] { param138.Address, param123.Address, param125.Address, param129.Address, param126.Address, param141.Address }),
			new MetaParamItem(1056u, "Tape", new ParamAddress[6] { param139.Address, param123.Address, param130.Address, param131.Address, param126.Address, param141.Address }),
			new MetaParamItem(1057u, "EchoPlex", new ParamAddress[4] { param135.Address, param124.Address, param132.Address, param141.Address }),
			new MetaParamItem(1064u, "Reverse", new ParamAddress[4] { param136.Address, param123.Address, param128.Address, param141.Address }),
			new MetaParamItem(1065u, "Lo Fi", new ParamAddress[4] { param138.Address, param124.Address, param126.Address, param141.Address }),
			new MetaParamItem(1066u, "2 Tap", new ParamAddress[5] { param138.Address, param123.Address, param126.Address, param140.Address, param141.Address })
		}), base.Params);
		base.Params.AddParam(param142);
		Param param143 = new Param(new ParamAddress(ParamID.ReverbEnable, 16), "Reverb Enable", converter);
		base.Params.AddParam(param143);
		Param param144 = new Param(new ParamAddress(ParamID.ReverbPredly_0_15, 16), "Reverb Predelay", new ValuePrmConverter(0f, 150f, 10f, "ms"));
		base.Params.AddParam(param144);
		Param param145 = new Param(new ParamAddress(ParamID.ReverbDecay_0_99, 16), "Reverb Decay", paramConverter);
		base.Params.AddParam(param145);
		Param param146 = new Param(new ParamAddress(ParamID.ReverbLevel_0_99, 16), "Reverb Level", paramConverter);
		base.Params.AddParam(param146);
		Param param147 = new Param(new ParamAddress(ParamID.ReverbLiveliness_0_99, 16), "Reverb Liveliness", paramConverter);
		base.Params.AddParam(param147);
		Param param148 = new MetaParam(new ParamAddress(ParamID.ReverbType_1, 16), "Reverb Type", new ComplexParamConverter(new ComplexParamItem[6]
		{
			new MetaParamItem(1146u, "Twin Reverb", new ParamAddress[1] { param146.Address }),
			new MetaParamItem(1150u, "Lexicon Ambience", new ParamAddress[4] { param144.Address, param145.Address, param147.Address, param146.Address }),
			new MetaParamItem(1149u, "Lexicon Studio", new ParamAddress[4] { param144.Address, param145.Address, param147.Address, param146.Address }),
			new MetaParamItem(1148u, "Lexicon Room", new ParamAddress[4] { param144.Address, param145.Address, param147.Address, param146.Address }),
			new MetaParamItem(1147u, "Lexicon Hall", new ParamAddress[4] { param144.Address, param145.Address, param147.Address, param146.Address }),
			new MetaParamItem(1151u, "EMT240 Plate", new ParamAddress[4] { param144.Address, param145.Address, param147.Address, param146.Address })
		}), base.Params);
		base.Params.AddParam(param148);
		Param param149 = new Param(new ParamAddress(ParamID.StompEnable, 6), "Distortion Enable", converter);
		base.Params.AddParam(param149);
		Param param150 = new Param(new ParamAddress(ParamID.StompScreamerDrive_0_99, 6), "Distortion Drive", paramConverter);
		base.Params.AddParam(param150);
		Param param151 = new Param(new ParamAddress(ParamID.StompScreamerTone_0_99, 6), "Distortion Tone", paramConverter);
		base.Params.AddParam(param151);
		Param param152 = new Param(new ParamAddress(ParamID.StompScreamerLevel_0_99, 6), "Distortion Level", paramConverter);
		base.Params.AddParam(param152);
		Param param153 = new Param(new ParamAddress(ParamID.StompScreamer808OverDrive_0_99, 6), "Distortion Overdrive", paramConverter);
		base.Params.AddParam(param153);
		Param param154 = new Param(new ParamAddress(ParamID.StompScreamer808Tone_0_99, 6), "Distortion Tone", paramConverter);
		base.Params.AddParam(param154);
		Param param155 = new Param(new ParamAddress(ParamID.StompScreamer808Level_0_99, 6), "Distortion Level", paramConverter);
		base.Params.AddParam(param155);
		Param param156 = new Param(new ParamAddress(ParamID.StompGuyDrive_0_99, 6), "Distortion Drive", paramConverter);
		base.Params.AddParam(param156);
		Param param157 = new Param(new ParamAddress(ParamID.StompGuyLevel_0_99, 6), "Distortion Level", paramConverter);
		base.Params.AddParam(param157);
		Param param158 = new Param(new ParamAddress(ParamID.StompSparkleGain_0_99, 6), "Distortion Gain", paramConverter);
		base.Params.AddParam(param158);
		Param param159 = new Param(new ParamAddress(ParamID.StompSparkleTone_0_99, 6), "Distortion Tone", paramConverter);
		base.Params.AddParam(param159);
		Param param160 = new Param(new ParamAddress(ParamID.StompSparkleClean_0_99, 6), "Distortion Clean", paramConverter);
		base.Params.AddParam(param160);
		Param param161 = new Param(new ParamAddress(ParamID.StompSparkleVolume_0_99, 6), "Distortion Volume", paramConverter);
		base.Params.AddParam(param161);
		Param param162 = new Param(new ParamAddress(ParamID.StompDOD250Gain_0_99, 6), "Distortion Gain", paramConverter);
		base.Params.AddParam(param162);
		Param param163 = new Param(new ParamAddress(ParamID.StompDOD250Level_0_99, 6), "Distortion Level", paramConverter);
		base.Params.AddParam(param163);
		Param param164 = new Param(new ParamAddress(ParamID.StompRodentDist_0_99, 6), "Distortion Distortion", paramConverter);
		base.Params.AddParam(param164);
		Param param165 = new Param(new ParamAddress(ParamID.StompRodentFilter_0_99, 6), "Distortion Filter", paramConverter);
		base.Params.AddParam(param165);
		Param param166 = new Param(new ParamAddress(ParamID.StompRodentVolume_0_99, 6), "Distortion Level", paramConverter);
		base.Params.AddParam(param166);
		Param param167 = new Param(new ParamAddress(ParamID.StompMXRDistortion_0_99, 6), "Distortion Distortion", paramConverter);
		base.Params.AddParam(param167);
		Param param168 = new Param(new ParamAddress(ParamID.StompMXROutput_0_99, 6), "Distortion Output", paramConverter);
		base.Params.AddParam(param168);
		Param param169 = new Param(new ParamAddress(ParamID.StompDSDist_0_99, 6), "Distortion Gain", paramConverter);
		base.Params.AddParam(param169);
		Param param170 = new Param(new ParamAddress(ParamID.StompDSTone_0_99, 6), "Distortion Tone", paramConverter);
		base.Params.AddParam(param170);
		Param param171 = new Param(new ParamAddress(ParamID.StompDSLevel_0_99, 6), "Distortion Level", paramConverter);
		base.Params.AddParam(param171);
		Param param172 = new Param(new ParamAddress(ParamID.StompGrungeGain_0_99, 6), "Distortion Grunge", paramConverter);
		base.Params.AddParam(param172);
		Param param173 = new Param(new ParamAddress(ParamID.StompGrungeButt_0_99, 6), "Distortion Butt", paramConverter);
		base.Params.AddParam(param173);
		Param param174 = new Param(new ParamAddress(ParamID.StompGrungeFace_0_99, 6), "Distortion Face", paramConverter);
		base.Params.AddParam(param174);
		Param param175 = new Param(new ParamAddress(ParamID.StompGrungeLoud_0_99, 6), "Distortion Loud", paramConverter);
		base.Params.AddParam(param175);
		Param param176 = new Param(new ParamAddress(ParamID.StompZoneDist_0_99, 6), "Distortion Gain", paramConverter);
		base.Params.AddParam(param176);
		Param param177 = new Param(new ParamAddress(ParamID.StompZoneLo_0_99, 6), "Distortion Low", paramConverter);
		base.Params.AddParam(param177);
		Param param178 = new Param(new ParamAddress(ParamID.StompZoneMidLevel_0_99, 6), "Distortion Mid", paramConverter);
		base.Params.AddParam(param178);
		Param param179 = new Param(new ParamAddress(ParamID.StompZoneMidFreq_0_99, 6), "Distortion Mid Freq", paramConverter);
		base.Params.AddParam(param179);
		Param param180 = new Param(new ParamAddress(ParamID.StompZoneHi_0_99, 6), "Distortion High", paramConverter);
		base.Params.AddParam(param180);
		Param param181 = new Param(new ParamAddress(ParamID.StompZoneLevel_0_99, 6), "Distortion Level", paramConverter);
		base.Params.AddParam(param181);
		Param param182 = new Param(new ParamAddress(ParamID.StompOctaviaDrive_0_99, 6), "Distortion Drive", paramConverter);
		base.Params.AddParam(param182);
		Param param183 = new Param(new ParamAddress(ParamID.StompOctaviaVolume_0_99, 6), "Distortion Volume", paramConverter);
		base.Params.AddParam(param183);
		Param param184 = new Param(new ParamAddress(ParamID.StompDigiDeathMetalMid_0_99, 6), "Distortion Mid", paramConverter);
		base.Params.AddParam(param184);
		Param param185 = new Param(new ParamAddress(ParamID.StompDigiDeathMetalLow_0_99, 6), "Distortion Low", paramConverter);
		base.Params.AddParam(param185);
		Param param186 = new Param(new ParamAddress(ParamID.StompDigiDeathMetalLevel_0_99, 6), "Distortion Level", paramConverter);
		base.Params.AddParam(param186);
		Param param187 = new Param(new ParamAddress(ParamID.StompDigiDeathMetalHigh_0_99, 6), "Distortion High", paramConverter);
		base.Params.AddParam(param187);
		Param param188 = new Param(new ParamAddress(ParamID.StompDODGonkSuck_0_99, 6), "Distortion Suck", paramConverter);
		base.Params.AddParam(param188);
		Param param189 = new Param(new ParamAddress(ParamID.StompDODGonkSmear_0_99, 6), "Distortion Smear", paramConverter);
		base.Params.AddParam(param189);
		Param param190 = new Param(new ParamAddress(ParamID.StompDODGonkHeave_0_99, 6), "Distortion Heave", paramConverter);
		base.Params.AddParam(param190);
		Param param191 = new Param(new ParamAddress(ParamID.StompGonkulatorGunk_0_99, 6), "Distortion Gunk", paramConverter);
		base.Params.AddParam(param191);
		Param param192 = new Param(new ParamAddress(ParamID.StompFuzzFuzz_0_99, 6), "Distortion Fuzz", paramConverter);
		base.Params.AddParam(param192);
		Param param193 = new Param(new ParamAddress(ParamID.StompFuzzVolume_0_99, 6), "Distortion Volume", paramConverter);
		base.Params.AddParam(param193);
		Param param194 = new Param(new ParamAddress(ParamID.StompBigMPSustain_0_99, 6), "Distortion Sustain", paramConverter);
		base.Params.AddParam(param194);
		Param param195 = new Param(new ParamAddress(ParamID.StompBigMPTone_0_99, 6), "Distortion Tone", paramConverter);
		base.Params.AddParam(param195);
		Param param196 = new Param(new ParamAddress(ParamID.StompBigMPVolume_0_99, 6), "Distortion Volume", paramConverter);
		base.Params.AddParam(param196);
		Param param197 = new Param(new ParamAddress(ParamID.StompFuzltrFuzz_0_99, 6), "Distortion Fuzz", paramConverter);
		base.Params.AddParam(param197);
		Param param198 = new Param(new ParamAddress(ParamID.StompFuzltrTone_0_99, 6), "Distortion Tone", paramConverter);
		base.Params.AddParam(param198);
		Param param199 = new Param(new ParamAddress(ParamID.StompFuzltrLooseTight_0_1, 6), "Distortion LooseTight", new TablePrmConverter(new string[2] { "Loose", "Tight" }));
		base.Params.AddParam(param199);
		Param param200 = new Param(new ParamAddress(ParamID.StompFuzltrVolume_0_99, 6), "Distortion Volume", paramConverter);
		base.Params.AddParam(param200);
		Param param201 = new Param(new ParamAddress(ParamID.StompDODClassicFuzz_0_99, 6), "Distortion Fuzz", paramConverter);
		base.Params.AddParam(param201);
		Param param202 = new Param(new ParamAddress(ParamID.StompDODClassicTone_0_99, 6), "Distortion Tone", paramConverter);
		base.Params.AddParam(param202);
		Param param203 = new Param(new ParamAddress(ParamID.StompDODClassicVolume_0_99, 6), "Distortion Volume", paramConverter);
		base.Params.AddParam(param203);
		Param param204 = new Param(new ParamAddress(ParamID.StompRedlineModODGain_0_99, 6), "Distortion Gain", paramConverter);
		base.Params.AddParam(param204);
		Param param205 = new Param(new ParamAddress(ParamID.StompRedlineModODLow_0_99, 6), "Distortion Low", paramConverter);
		base.Params.AddParam(param205);
		Param param206 = new Param(new ParamAddress(ParamID.StompRedlineModODHigh_0_99, 6), "Distortion High", paramConverter);
		base.Params.AddParam(param206);
		Param param207 = new Param(new ParamAddress(ParamID.StompRedlineModODLevel_0_99, 6), "Distortion Level", paramConverter);
		base.Params.AddParam(param207);
		Param param208 = new Param(new ParamAddress(ParamID.StompAmpDriverModODGain_0_99, 6), "Distortion Gain", paramConverter);
		base.Params.AddParam(param208);
		Param param209 = new Param(new ParamAddress(ParamID.StompAmpDriverModODMid_0_99, 6), "Distortion Midboost", paramConverter);
		base.Params.AddParam(param209);
		Param param210 = new Param(new ParamAddress(ParamID.StompAmpDriverModODLevel_0_99, 6), "Distortion Level", paramConverter);
		base.Params.AddParam(param210);
		Param param211 = new Param(new ParamAddress(ParamID.StompOD1odrvOverdrive_0_99, 6), "Distortion Overdrive", paramConverter);
		base.Params.AddParam(param211);
		Param param212 = new Param(new ParamAddress(ParamID.StompOD1odrvLevel_0_99, 6), "Distortion Level", paramConverter);
		base.Params.AddParam(param212);
		Param param213 = new Param(new ParamAddress(ParamID.StompOcdOdrvModODDrive_0_99, 6), "Distortion Drive", paramConverter);
		base.Params.AddParam(param213);
		Param param214 = new Param(new ParamAddress(ParamID.StompOcdOdrvModODHpLp_1_0, 6), "Distortion HP/LP", converter3);
		base.Params.AddParam(param214);
		Param param215 = new Param(new ParamAddress(ParamID.StompOcdOdrvModODTone_0_99, 6), "Distortion Tone", paramConverter);
		base.Params.AddParam(param215);
		Param param216 = new Param(new ParamAddress(ParamID.StompOcdOdrvModODVolume_0_99, 6), "Distortion Volume", paramConverter);
		base.Params.AddParam(param216);
		Param param217 = new Param(new ParamAddress(ParamID.StompTS9ModDrive_0_99, 6), "Distortion Drive", paramConverter);
		base.Params.AddParam(param217);
		Param param218 = new Param(new ParamAddress(ParamID.StompTS9ModLevel_0_99, 6), "Distortion Level", paramConverter);
		base.Params.AddParam(param218);
		Param param219 = new Param(new ParamAddress(ParamID.StompTS9ModTone_0_99, 6), "Distortion Tone", paramConverter);
		base.Params.AddParam(param219);
		Param param220 = new Param(new ParamAddress(ParamID.StompSD1odrvDrive_0_99, 6), "Distortion Drive", paramConverter);
		base.Params.AddParam(param220);
		Param param221 = new Param(new ParamAddress(ParamID.StompSD1odrvTone_0_99, 6), "Distortion HP/LP", paramConverter);
		base.Params.AddParam(param221);
		Param param222 = new Param(new ParamAddress(ParamID.StompSD1odrvLevel_0_99, 6), "Distortion Tone", paramConverter);
		base.Params.AddParam(param222);
		Param param223 = new MetaParam(new ParamAddress(ParamID.StompType_1, 6), "Distortion Type", new ComplexParamConverter(new ComplexParamItem[23]
		{
			new MetaParamItem(1280u, "Screamer", new ParamAddress[3] { param150.Address, param151.Address, param152.Address }),
			new MetaParamItem(1292u, "808", new ParamAddress[3] { param153.Address, param154.Address, param155.Address }),
			new MetaParamItem(1301u, "TS Mod", new ParamAddress[3] { param217.Address, param219.Address, param218.Address }),
			new MetaParamItem(1302u, "SD Overdrive", new ParamAddress[3] { param220.Address, param221.Address, param222.Address }),
			new MetaParamItem(1299u, "OD Overdrive", new ParamAddress[2] { param211.Address, param212.Address }),
			new MetaParamItem(1286u, "Sparkdrive", new ParamAddress[4] { param158.Address, param159.Address, param160.Address, param161.Address }),
			new MetaParamItem(1285u, "Guy Overdrive", new ParamAddress[2] { param156.Address, param157.Address }),
			new MetaParamItem(1283u, "DOD 250", new ParamAddress[2] { param162.Address, param163.Address }),
			new MetaParamItem(1297u, "Redline", new ParamAddress[4] { param204.Address, param205.Address, param206.Address, param207.Address }),
			new MetaParamItem(1298u, "Amp Driver", new ParamAddress[3] { param208.Address, param209.Address, param210.Address }),
			new MetaParamItem(1300u, "OC Drive", new ParamAddress[4] { param213.Address, param215.Address, param214.Address, param216.Address }),
			new MetaParamItem(1281u, "Rodent", new ParamAddress[3] { param164.Address, param165.Address, param166.Address }),
			new MetaParamItem(1291u, "MX Distortion", new ParamAddress[2] { param167.Address, param168.Address }),
			new MetaParamItem(1282u, "DS Distortion", new ParamAddress[3] { param169.Address, param170.Address, param171.Address }),
			new MetaParamItem(1287u, "Grunge", new ParamAddress[4] { param172.Address, param173.Address, param174.Address, param175.Address }),
			new MetaParamItem(1289u, "Zone", new ParamAddress[6] { param176.Address, param177.Address, param178.Address, param180.Address, param181.Address, param179.Address }),
			new MetaParamItem(1294u, "Death Metal", new ParamAddress[4] { param185.Address, param184.Address, param187.Address, param186.Address }),
			new MetaParamItem(1293u, "Gonkulator", new ParamAddress[4] { param191.Address, param189.Address, param188.Address, param190.Address }),
			new MetaParamItem(1290u, "8tavia", new ParamAddress[2] { param182.Address, param183.Address }),
			new MetaParamItem(1295u, "Fuzzlator", new ParamAddress[4] { param197.Address, param198.Address, param199.Address, param200.Address }),
			new MetaParamItem(1296u, "Classic Fuzz", new ParamAddress[3] { param201.Address, param202.Address, param203.Address }),
			new MetaParamItem(1288u, "Fuzzy Face", new ParamAddress[2] { param192.Address, param193.Address }),
			new MetaParamItem(1284u, "Big Pi", new ParamAddress[3] { param194.Address, param195.Address, param196.Address })
		}), base.Params);
		base.Params.AddParam(param223);
		Param param224 = new Param(new ParamAddress(ParamID.GateEnable, 12), "Gate Enable", converter);
		base.Params.AddParam(param224);
		Param param225 = new Param(new ParamAddress(ParamID.GateAttack_0_99, 12), "Gate Attack", paramConverter);
		base.Params.AddParam(param225);
		Param param226 = new Param(new ParamAddress(ParamID.GateThresh_0_99, 12), "Gate Threshold", paramConverter);
		base.Params.AddParam(param226);
		Param param227 = new Param(new ParamAddress(ParamID.GateSens_0_99, 12), "Gate Pluck Sens", paramConverter);
		base.Params.AddParam(param227);
		Param param228 = new Param(new ParamAddress(ParamID.GateRel_0_99, 12), "Gate Release", paramConverter);
		base.Params.AddParam(param228);
		Param param229 = new Param(new ParamAddress(ParamID.GateAttn_0_99, 12), "Gate Attenuation", paramConverter);
		base.Params.AddParam(param229);
		Param param230 = new MetaParam(new ParamAddress(ParamID.GateType_1, 12), "Gate Type", new ComplexParamConverter(new ComplexParamItem[2]
		{
			new MetaParamItem(768u, "Gate", new ParamAddress[4] { param226.Address, param225.Address, param228.Address, param229.Address }),
			new MetaParamItem(769u, "Swell", new ParamAddress[4] { param225.Address, param228.Address, param229.Address, param227.Address })
		}), base.Params);
		base.Params.AddParam(param230);
		Param param231 = new Param(new ParamAddress(ParamID.ThruLevel_0_99, 13), "Volume Pre FX", paramConverter, active: false);
		base.Params.AddParam(param231);
		Param param232 = new Param(new ParamAddress(ParamID.ThruLevel_0_99, 17), "Volume Post FX", paramConverter, active: false);
		base.Params.AddParam(param232);
		Param param233 = new Param(new ParamAddress(ParamID.ThruLevel_0_99, 18), "Preset Level", paramConverter, active: true);
		base.Params.AddParam(param233);
		Param param234 = new Param(new ParamAddress(ParamID.NullParam), "None", new TablePrmConverter(0u, new string[2] { "", "" }), active: false);
		base.Params.AddParam(param234);
		ParamConverter converter14 = new ValuePrmConverter(0u, 65535u);
		ParamConverter paramConverter2 = new ValuePrmConverter(0u, 0.05f, 0.99f, 0.01f, "F2", "", "Hz", "");
		ParamConverter paramConverter3 = new ValuePrmConverter(paramConverter2.RangeMax + 1, 1f, 10f, 0.1f, "F1", "", "Hz", "");
		ParamConverter[] converters2 = new ParamConverter[2] { paramConverter2, paramConverter3 };
		ModifierAssignParamConverter converter15 = new ModifierAssignParamConverter();
		ModifierAssignParamConverter converter16 = new ModifierAssignParamConverter();
		ModifierAssignParamConverter converter17 = new ModifierAssignParamConverter();
		Param param235 = new Param(new ParamAddress(ParamID.Lfo1Min_1, 22), "LFO1 Min", converter14);
		base.Params.AddParam(param235);
		Param param236 = new Param(new ParamAddress(ParamID.Lfo1Max_1, 22), "LFO1 Max", converter14);
		base.Params.AddParam(param236);
		ModifierAssignParam modifierAssignParam = new ModifierAssignParam(new ParamAddress(ParamID.Lfo1Assign_1, 22), "LFO1 Assign", converter15, param235, param236, base.Params);
		base.Params.AddParam(modifierAssignParam);
		Param param237 = new Param(new ParamAddress(ParamID.Lfo1Waveform_TSS, 22), "LFO1 Waveform", converter10);
		base.Params.AddParam(param237);
		Param param238 = new Param(new ParamAddress(ParamID.Lfo1Speed_05_10, 22), "LFO1 Speed", converters2);
		base.Params.AddParam(param238);
		Param param239 = new Param(new ParamAddress(ParamID.Lfo1Min_1, 23), "LFO2 Min", converter14);
		base.Params.AddParam(param239);
		Param param240 = new Param(new ParamAddress(ParamID.Lfo1Max_1, 23), "LFO2 Max", converter14);
		base.Params.AddParam(param240);
		ModifierAssignParam modifierAssignParam2 = new ModifierAssignParam(new ParamAddress(ParamID.Lfo1Assign_1, 23), "LFO2 Assign", converter16, param239, param240, base.Params);
		base.Params.AddParam(modifierAssignParam2);
		Param param241 = new Param(new ParamAddress(ParamID.Lfo1Waveform_TSS, 23), "LFO2 Waveform", converter10);
		base.Params.AddParam(param241);
		Param param242 = new Param(new ParamAddress(ParamID.Lfo1Speed_05_10, 23), "LFO2 Speed", converters2);
		base.Params.AddParam(param242);
		Param param243 = new Param(new ParamAddress(ParamID.Pedal1Min_1, 19), "Pedal Min 1", converter14);
		base.Params.AddParam(param243);
		Param param244 = new Param(new ParamAddress(ParamID.Pedal1Max_1, 19), "Pedal Max 1", converter14);
		base.Params.AddParam(param244);
		ModifierAssignParam modifierAssignParam3 = new ModifierAssignParam(new ParamAddress(ParamID.Pedal1Assign_1, 19), "Pedal Assign 1", converter17, param243, param244, base.Params);
		base.Params.AddParam(modifierAssignParam3);
		Param[] array = new Param[5];
		Param[] array2 = new Param[5];
		ModifierAssignParam[] array3 = new ModifierAssignParam[5];
		int num = 0;
		byte b = 28;
		while (num < 5)
		{
			array[num] = new Param(new ParamAddress(ParamID.ControlSwitchMin_1, b), "Footswitch " + (num + 6) + " Min", converter14);
			base.Params.AddParam(array[num]);
			array2[num] = new Param(new ParamAddress(ParamID.ControlSwitchMax_1, b), "Footswitch " + (num + 6) + " Max", converter14);
			base.Params.AddParam(array2[num]);
			ModifierAssignParamConverter converter18 = new ModifierAssignParamConverter();
			array3[num] = new ModifierAssignParam(new ParamAddress(ParamID.ControlSwitchAssign_1, b), "Footswitch " + (num + 6) + " Param", converter18, array[num], array2[num], base.Params);
			base.Params.AddParam(array3[num]);
			num++;
			b++;
		}
		_userAssignParams = new ModifierAssignParam[8]
		{
			modifierAssignParam3,
			modifierAssignParam,
			modifierAssignParam2,
			array3[0],
			array3[1],
			array3[2],
			array3[3],
			array3[4]
		};
		Param param245 = new Param(new ParamAddress(ParamID.Pedal1Min_1, 20), "Wah Min", paramConverter);
		base.Params.AddParam(param245);
		Param param246 = new Param(new ParamAddress(ParamID.Pedal1Max_1, 20), "Wah Min", paramConverter);
		base.Params.AddParam(param246);
		ModifierAssignParamConverter converter19 = new ModifierAssignParamConverter(new ComplexParamItem[1]
		{
			new ComplexParamItem(param19.Address.ToPackedUint(), param19.Name)
		});
		_vswitchPedalAssignParams = new ModifierAssignParam[1]
		{
			new ModifierAssignParam(new ParamAddress(ParamID.Pedal1Assign_1, 20), "V-Switch Pedal Assign", converter19, param245, param246, base.Params)
		};
		base.Params.AddParam(_vswitchPedalAssignParams[0]);
		Param param247 = new Param(new ParamAddress(ParamID.VswitchEnable, 21), "V-Switch Enable", converter);
		base.Params.AddParam(param247);
		Param param248 = new Param(new ParamAddress(ParamID.ControlSwitchMin_1, 21), "V-Switch Min", converter);
		base.Params.AddParam(param248);
		Param param249 = new Param(new ParamAddress(ParamID.ControlSwitchMax_1, 21), "V-Switch Max", converter);
		base.Params.AddParam(param249);
		ModifierAssignParamConverter converter20 = new ModifierAssignParamConverter(new ComplexParamItem[1]
		{
			new ComplexParamItem(param18.Address.ToPackedUint(), param18.Name)
		});
		_vswitchAssignParams = new ModifierAssignParam[1]
		{
			new ModifierAssignParam(new ParamAddress(ParamID.ControlSwitchAssign_1, 21), "V-Switch Assign", converter20, param248, param249, base.Params)
		};
		base.Params.AddParam(_vswitchAssignParams[0]);
		Param param250 = new Param(new ParamAddress(ParamID.ControlSwitchType_1, 21), "V-Switch Type", new TablePrmConverter(new string[2] { "Toggle", "Momentary" }));
		base.Params.AddParam(param250);
		Param param251 = new Param(new ParamAddress(ParamID.FXLoopEnable_1, 34), "Stomp Loop Enable", converter);
		base.Params.AddParam(param251);
		Param param252 = new Param(new ParamAddress(ParamID.AmpLoopEnable_1, 33), "Amp Loop Enable", converter);
		base.Params.AddParam(param252);
		Param param253 = new ComplexParam(new ParamAddress(ParamID.WhamPrePost_1, 34), "Stomp Loop Position", converter4);
		base.Params.AddParam(param253);
		Param param254 = new Param(new ParamAddress(ParamID.FxLibLvl_0_99, 26), "Effects Level", paramConverter);
		base.Params.AddParam(param254);
		Param param255 = new Param(new ParamAddress(ParamID.FxLibLvlMax_1, 26), "Effects Level Max 1", paramConverter);
		base.Params.AddParam(param255);
		Param param256 = new Param(new ParamAddress(ParamID.FxLibLvlMax_2, 26), "Effects Level Max 2", paramConverter);
		base.Params.AddParam(param256);
		Param param257 = new Param(new ParamAddress(ParamID.FxLibLvlMax_3, 26), "Effects Level Max 3", paramConverter);
		base.Params.AddParam(param257);
		Param param258 = new ComplexParam(new ParamAddress(ParamID.ToneLib_0_29, 26), "Tone Library Type", new ComplexParamConverter(new ComplexParamItem[41]
		{
			new ComplexParamItem(1793u, "Overdrive"),
			new ComplexParamItem(1819u, "Distortion"),
			new ComplexParamItem(1823u, "Hot Rat"),
			new ComplexParamItem(1826u, "Sustainer"),
			new ComplexParamItem(1827u, "Fuzzoh"),
			new ComplexParamItem(1828u, "Overeasy"),
			new ComplexParamItem(1830u, "Dirty Tubes"),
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
			new ComplexParamItem(1820u, "Scooped"),
			new ComplexParamItem(1821u, "Punchy"),
			new ComplexParamItem(1822u, "Bright Clean"),
			new ComplexParamItem(1824u, "Big Punch"),
			new ComplexParamItem(1825u, "Super Gain"),
			new ComplexParamItem(1829u, "Grinder"),
			new ComplexParamItem(1831u, "Bad Boy"),
			new ComplexParamItem(1832u, "Legacy Lead"),
			new ComplexParamItem(1792u, "Custom")
		}));
		base.Params.AddParam(param258);
		Param param259 = new ComplexParam(new ParamAddress(ParamID.FxLib_0_29, 26), "Effects Library Type", new ComplexParamConverter(new ComplexParamItem[41]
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
			new ComplexParamItem(1887u, "Envelope Reverb"),
			new ComplexParamItem(1888u, "Vibro Delay"),
			new ComplexParamItem(1889u, "Rotary Delay Spring"),
			new ComplexParamItem(1890u, "Slow Sweep"),
			new ComplexParamItem(1891u, "Vibro Pan"),
			new ComplexParamItem(1892u, "Vibe Delay"),
			new ComplexParamItem(1893u, "Octave Room"),
			new ComplexParamItem(1894u, "A Major"),
			new ComplexParamItem(1895u, "Triplet Delay"),
			new ComplexParamItem(1896u, "Spacious"),
			new ComplexParamItem(1856u, "Custom")
		}));
		base.Params.AddParam(param259);
	}

	public override ModifierAssignParam[] GetModifierAssignParams(ModifierGroupID groupID)
	{
		if (groupID == ModifierGroupID.Common)
		{
			return _userAssignParams;
		}
		throw new ArgumentException(string.Concat("Modifier group ID ", groupID, " is invalid"));
	}

	public override void SetPreConversionDefaults()
	{
		base.Params[new ParamAddress(ParamID.EQPresence_n12_12, 24)].RawValue = 12u;
		ParamAddress paramAddress = new ParamAddress(ParamID.ThruLevel_0_99, 13);
		base.Params[new ParamAddress(ParamID.Pedal1Assign_1, 19)].RawValue = paramAddress.ToPackedUint();
		base.Params[new ParamAddress(ParamID.Pedal1Max_1, 19)].RawValue = 99u;
		ParamAddress paramAddress2 = new ParamAddress(ParamID.WahEnable, 3);
		base.Params[new ParamAddress(ParamID.ControlSwitchAssign_1, 21)].RawValue = paramAddress2.ToPackedUint();
		base.Params[new ParamAddress(ParamID.ControlSwitchMax_1, 21)].RawValue = 1u;
	}
}
