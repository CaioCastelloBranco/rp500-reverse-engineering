using System;
using Hmg.Effect;
using Hmg.Parameter;

namespace Hmg.Device.RP;

public class RP355Preset : XPreset
{
	public new const int MaxNameLength = 10;

	public const byte PickupPosition = 2;

	public const byte WahPosition = 3;

	public const byte CompressorPosition = 4;

	public const byte ModPitchPrePosition = 5;

	public const byte StompboxPosition = 6;

	public const byte AmpChannelPosition = 7;

	public const byte AmpAPosition = 8;

	public const byte CabAPosition = 9;

	public const byte AmpBPosition = 10;

	public const byte CabBPosition = 11;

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

	public const byte EQBPosition = 25;

	public const byte LibCtrlPosition = 26;

	private ModifierAssignParam[] _userAssignParams;

	private ModifierAssignParam[] _vswitchAssignParams;

	private ModifierAssignParam[] _vswitchPedalAssignParams;

	public override bool HasModifiers => true;

	public RP355Preset()
		: base(100, 10, "http://www.digitech.com/xml/preset")
	{
		ParamConverter converter = new TablePrmConverter(new string[2] { "Off", "On" });
		ComplexParamConverter converter2 = new ComplexParamConverter(new ComplexParamItem[2]
		{
			new ComplexParamItem(1543u, "Pre"),
			new ComplexParamItem(1544u, "Post")
		});
		ParamConverter paramConverter = new ValuePrmConverter(0f, 99f, 1f);
		new ValuePrmConverter(0f, 29f, 1f);
		new ValuePrmConverter(1f, 99f, 1f);
		ParamConverter converter3 = new ValuePrmConverter(-12f, 12f, 1f, "dB");
		ParamConverter converter4 = new ValuePrmConverter(0f, 12f, 1f, "dB");
		ParamConverter converter5 = new ValuePrmConverter(300f, 5000f, 1f);
		ParamConverter converter6 = new ValuePrmConverter(500f, 8000f, 1f);
		ParamConverter converter7 = new ValuePrmConverter(0f, 49f, 1f);
		ParamConverter[] converters = new ParamConverter[3]
		{
			new ValuePrmConverter(0u, 99f, 1f, -1f, "", "Left ", "", "L"),
			new TablePrmConverter(99u, new string[1] { "Center" }),
			new ValuePrmConverter(100u, 1f, 99f, 1f, "", "Right ", "", "R")
		};
		ParamConverter converter8 = new TablePrmConverter(new string[3] { "Tri", "Sine", "Square" });
		ComplexParamItem[] items = new ComplexParamItem[19]
		{
			new ComplexParamItem(571u, "Champ® 1x8"),
			new ComplexParamItem(572u, "Deluxe® 1x12"),
			new ComplexParamItem(573u, "Deluxe Reverb 1x12"),
			new ComplexParamItem(577u, "Blonde 2x12"),
			new ComplexParamItem(576u, "Twin 2x12"),
			new ComplexParamItem(613u, "British 2x12"),
			new ComplexParamItem(579u, "Bassman® 4x10"),
			new ComplexParamItem(583u, "Slant V30 4x12"),
			new ComplexParamItem(616u, "British Green 4x12"),
			new ComplexParamItem(584u, "Fane 4x12"),
			new ComplexParamItem(614u, "British 4x12"),
			new ComplexParamItem(622u, "Vintage V30 4x12"),
			new ComplexParamItem(609u, "DigiTech® Solo 4x12"),
			new ComplexParamItem(611u, "DigiTech® Bright 2x12"),
			new ComplexParamItem(618u, "DigiTech® Metal 4x12"),
			new ComplexParamItem(619u, "DigiTech® Rock 4x12"),
			new ComplexParamItem(620u, "DigiTech® Alt 4x12"),
			new ComplexParamItem(621u, "DigiTech® Vntg 4x12"),
			new ComplexParamItem(570u, "Direct")
		};
		ComplexParamConverter converter9 = new ComplexParamConverter(items);
		Param param = new ComplexParam(new ParamAddress(ParamID.CabType_1, 9), "Cab A Type", converter9);
		base.Params.AddParam(param);
		Param param2 = new ComplexParam(new ParamAddress(ParamID.CabType_1, 11), "Cab B Type", converter9);
		base.Params.AddParam(param2);
		Param param3 = new Param(new ParamAddress(ParamID.AmpChannel_AB, 7), "Amp Channel", new TablePrmConverter(new string[2] { "A", "B" }));
		base.Params.AddParam(param3);
		Param param4 = new Param(new ParamAddress(ParamID.AmpGain_0_99, 8), "Amp A Gain", paramConverter);
		base.Params.AddParam(param4);
		Param param5 = new Param(new ParamAddress(ParamID.AmpLevel_0_99, 8), "Amp A Level", paramConverter);
		base.Params.AddParam(param5);
		Param param6 = new Param(new ParamAddress(ParamID.AmpChannelEnable, 8), "Amp A Enable", converter);
		base.Params.AddParam(param6);
		ParamAddress[] controlledParams = new ParamAddress[2] { param4.Address, param.Address };
		ParamAddress[] controlledParams2 = new ParamAddress[1] { param.Address };
		ParamAddress[] controlledParams3 = new ParamAddress[0];
		ComplexParamConverter converter10 = new ComplexParamConverter(new ComplexParamItem[35]
		{
			new MetaParamItem(307u, "'57 Tweed Champ®", controlledParams),
			new MetaParamItem(308u, "'57 Tweed Deluxe®", controlledParams),
			new MetaParamItem(309u, "'59 Tweed Bassman®", controlledParams),
			new MetaParamItem(311u, "'65 Blackface Twin", controlledParams),
			new MetaParamItem(312u, "'65 Blackface Deluxe®", controlledParams),
			new MetaParamItem(313u, "'65 Plexi JTM-45", controlledParams),
			new MetaParamItem(314u, "'68 Plexi Lead 100", controlledParams),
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
			new MetaParamItem(334u, "DigiTech® Chunk", controlledParams),
			new MetaParamItem(335u, "DigiTech® Clean", controlledParams),
			new MetaParamItem(337u, "DigiTech® High Gain", controlledParams),
			new MetaParamItem(328u, "GSP2101 Clean Tube", controlledParams),
			new MetaParamItem(329u, "GSP2101 Sat Tube", controlledParams),
			new MetaParamItem(377u, "DigiTech® Monster", controlledParams),
			new MetaParamItem(378u, "DigiTech® Tweedface", controlledParams),
			new MetaParamItem(379u, "DigiTech® Blackbass", controlledParams),
			new MetaParamItem(368u, "DigiTech® Stoner Rock", controlledParams),
			new MetaParamItem(369u, "DigiTech® Dark Metal", controlledParams),
			new MetaParamItem(383u, "DigiTech® Brown Sound", controlledParams),
			new MetaParamItem(341u, "Dread Acoustic", controlledParams3),
			new MetaParamItem(340u, "Jumbo Acoustic", controlledParams3),
			new MetaParamItem(306u, "Direct", controlledParams2)
		});
		Param param7 = new MetaParam(new ParamAddress(ParamID.AmpType_1, 8), "Amp A Type", converter10, base.Params);
		base.Params.AddParam(param7);
		Param param8 = new Param(new ParamAddress(ParamID.AmpGain_0_99, 10), "Amp B Gain", paramConverter);
		base.Params.AddParam(param8);
		Param param9 = new Param(new ParamAddress(ParamID.AmpLevel_0_99, 10), "Amp B Level", paramConverter);
		base.Params.AddParam(param9);
		Param param10 = new Param(new ParamAddress(ParamID.AmpChannelEnable, 10), "Amp B Enable", converter);
		base.Params.AddParam(param10);
		ParamAddress[] controlledParams4 = new ParamAddress[2] { param8.Address, param2.Address };
		ParamAddress[] controlledParams5 = new ParamAddress[1] { param2.Address };
		ParamAddress[] controlledParams6 = new ParamAddress[0];
		ComplexParamConverter converter11 = new ComplexParamConverter(new ComplexParamItem[35]
		{
			new MetaParamItem(307u, "'57 Tweed Champ®", controlledParams4),
			new MetaParamItem(308u, "'57 Tweed Deluxe®", controlledParams4),
			new MetaParamItem(309u, "'59 Tweed Bassman®", controlledParams4),
			new MetaParamItem(311u, "'65 Blackface Twin", controlledParams4),
			new MetaParamItem(312u, "'65 Blackface Deluxe®", controlledParams4),
			new MetaParamItem(313u, "'65 Plexi JTM-45", controlledParams4),
			new MetaParamItem(314u, "'68 Plexi Lead 100", controlledParams4),
			new MetaParamItem(315u, "'68 Marshall Jump", controlledParams4),
			new MetaParamItem(316u, "'77 Master Volume", controlledParams4),
			new MetaParamItem(317u, "'83 JCM800", controlledParams4),
			new MetaParamItem(318u, "'93 JCM900", controlledParams4),
			new MetaParamItem(322u, "'62 AC-15", controlledParams4),
			new MetaParamItem(323u, "'63 AC-30 TB", controlledParams4),
			new MetaParamItem(324u, "'69 Hiwatt 100", controlledParams4),
			new MetaParamItem(320u, "'81 Boogie Mark II", controlledParams4),
			new MetaParamItem(321u, "'01 Dual Rectifier", controlledParams4),
			new MetaParamItem(326u, "'96 Matchless HC30", controlledParams4),
			new MetaParamItem(325u, "Soldano 100", controlledParams4),
			new MetaParamItem(331u, "DigiTech® Solo", controlledParams4),
			new MetaParamItem(332u, "DigiTech® Metal", controlledParams4),
			new MetaParamItem(333u, "DigiTech® Bright", controlledParams4),
			new MetaParamItem(334u, "DigiTech® Chunk", controlledParams4),
			new MetaParamItem(335u, "DigiTech® Clean", controlledParams4),
			new MetaParamItem(337u, "DigiTech® High Gain", controlledParams4),
			new MetaParamItem(328u, "GSP2101 Clean Tube", controlledParams4),
			new MetaParamItem(329u, "GSP2101 Sat Tube", controlledParams4),
			new MetaParamItem(377u, "DigiTech® Monster", controlledParams4),
			new MetaParamItem(378u, "DigiTech® Tweedface", controlledParams4),
			new MetaParamItem(379u, "DigiTech® Blackbass", controlledParams4),
			new MetaParamItem(368u, "DigiTech® Stoner Rock", controlledParams4),
			new MetaParamItem(369u, "DigiTech® Dark Metal", controlledParams4),
			new MetaParamItem(383u, "DigiTech® Brown Sound", controlledParams4),
			new MetaParamItem(341u, "Dread Acoustic", controlledParams6),
			new MetaParamItem(340u, "Jumbo Acoustic", controlledParams6),
			new MetaParamItem(306u, "Direct", controlledParams5)
		});
		Param param11 = new MetaParam(new ParamAddress(ParamID.AmpType_1, 10), "Amp B Type", converter11, base.Params);
		base.Params.AddParam(param11);
		new ValuePrmConverter(-12f, 12f, 1f, "dB");
		new ValuePrmConverter(50f, 300f, 1f, "Hz");
		ValuePrmConverter valuePrmConverter = new ValuePrmConverter(300f, 999f, 1f, "Hz");
		ValuePrmConverter valuePrmConverter2 = new ValuePrmConverter(valuePrmConverter.RangeMax + 1, 1f, 5f, 0.001f, "F3", "", "kHz", "k");
		ValuePrmConverter valuePrmConverter3 = new ValuePrmConverter(500f, 999f, 1f, "Hz");
		ValuePrmConverter valuePrmConverter4 = new ValuePrmConverter(valuePrmConverter3.RangeMax + 1, 1f, 8f, 0.001f, "F3", "", "kHz", "k");
		Param param12 = new Param(new ParamAddress(ParamID.EQEnable_1, 24), "EQ A Enable", converter);
		base.Params.AddParam(param12);
		Param param13 = new ComplexParam(new ParamAddress(ParamID.EQType_1, 24), "EQ A Type", new ComplexParamConverter(new ComplexParamItem[4]
		{
			new ComplexParamItem(1472u, "Mid Boost"),
			new ComplexParamItem(1473u, "Scoop"),
			new ComplexParamItem(1474u, "Bright"),
			new ComplexParamItem(1475u, "Warm")
		}));
		base.Params.AddParam(param13);
		Param param14 = new Param(new ParamAddress(ParamID.EQPresence_n12_12, 24), "EQ A Presence", converter3);
		base.Params.AddParam(param14);
		Param param15 = new Param(new ParamAddress(ParamID.EQBass_n12_12, 24), "EQ A Bass", converter3);
		base.Params.AddParam(param15);
		Param param16 = new Param(new ParamAddress(ParamID.EQMidrange_n12_12, 24), "EQ A Mid", converter3);
		base.Params.AddParam(param16);
		Param param17 = new Param(new ParamAddress(ParamID.EQTreble_n12_12, 24), "EQ A Treb", converter3);
		base.Params.AddParam(param17);
		Param param18 = new Param(new ParamAddress(ParamID.EQMidFreq_300Hz_5kHz, 24), "EQ A Mid Freq", converter5);
		base.Params.AddParam(param18);
		Param param19 = new Param(new ParamAddress(ParamID.EQTrebleFreq_500Hz_8kHz, 24), "EQ A Treb Freq", converter6);
		base.Params.AddParam(param19);
		Param param20 = new Param(new ParamAddress(ParamID.EQEnable_1, 25), "EQ B Enable", converter);
		base.Params.AddParam(param20);
		Param param21 = new ComplexParam(new ParamAddress(ParamID.EQType_1, 25), "EQ B Type", new ComplexParamConverter(new ComplexParamItem[4]
		{
			new ComplexParamItem(1472u, "Mid Boost"),
			new ComplexParamItem(1473u, "Scoop"),
			new ComplexParamItem(1474u, "Bright"),
			new ComplexParamItem(1475u, "Warm")
		}));
		base.Params.AddParam(param21);
		Param param22 = new Param(new ParamAddress(ParamID.EQPresence_n12_12, 25), "EQ B Presence", converter3);
		base.Params.AddParam(param22);
		Param param23 = new Param(new ParamAddress(ParamID.EQBass_n12_12, 25), "EQ B Bass", converter3);
		base.Params.AddParam(param23);
		Param param24 = new Param(new ParamAddress(ParamID.EQMidrange_n12_12, 25), "EQ B Mid", converter3);
		base.Params.AddParam(param24);
		Param param25 = new Param(new ParamAddress(ParamID.EQTreble_n12_12, 25), "EQ B Treb", converter3);
		base.Params.AddParam(param25);
		Param param26 = new Param(new ParamAddress(ParamID.EQMidFreq_300Hz_5kHz, 25), "EQ B Mid Freq", converter5);
		base.Params.AddParam(param26);
		Param param27 = new Param(new ParamAddress(ParamID.EQTrebleFreq_500Hz_8kHz, 25), "EQ B Treb Freq", converter6);
		base.Params.AddParam(param27);
		Param param28 = new Param(new ParamAddress(ParamID.PickupEnable, 2), "Pickup Enable", converter);
		base.Params.AddParam(param28);
		Param param29 = new ComplexParam(new ParamAddress(ParamID.PickupType_1, 2), "EQ Type", new ComplexParamConverter(new ComplexParamItem[2]
		{
			new ComplexParamItem(65u, "SC>HB"),
			new ComplexParamItem(66u, "HB>SC")
		}));
		base.Params.AddParam(param29);
		Param param30 = new Param(new ParamAddress(ParamID.WahEnable, 3), "Wah Enable", converter);
		base.Params.AddParam(param30);
		Param param31 = new Param(new ParamAddress(ParamID.WahPosition_0_99, 3), "Wah Position", paramConverter);
		base.Params.AddParam(param31);
		Param param32 = new Param(new ParamAddress(ParamID.WahVolBoostLevel_0_12, 3), "Wah Vol. Boost", converter4);
		base.Params.AddParam(param32);
		Param param33 = new ComplexParam(new ParamAddress(ParamID.WahType_1, 3), "Wah Type", new ComplexParamConverter(new ComplexParamItem[3]
		{
			new ComplexParamItem(133u, "Full Range"),
			new ComplexParamItem(132u, "Cry Wah"),
			new ComplexParamItem(134u, "Clyde Wah")
		}));
		base.Params.AddParam(param33);
		Param param34 = new Param(new ParamAddress(ParamID.CompEnable, 4), "Compressor Enable", converter);
		base.Params.AddParam(param34);
		Param param35 = new Param(new ParamAddress(ParamID.CompSustain_0_99, 4), "Compressor Sustain", paramConverter);
		base.Params.AddParam(param35);
		Param param36 = new Param(new ParamAddress(ParamID.CompTone_0_99, 4), "Compressor Tone", paramConverter);
		base.Params.AddParam(param36);
		Param param37 = new Param(new ParamAddress(ParamID.CompLevel_0_99, 4), "Compressor Level", paramConverter);
		base.Params.AddParam(param37);
		Param param38 = new Param(new ParamAddress(ParamID.CompAttack_0_99, 4), "Compressor Attack", paramConverter);
		base.Params.AddParam(param38);
		Param param39 = new Param(new ParamAddress(ParamID.CompSensitivity_0_99, 4), "Compressor Sensitivity", paramConverter);
		base.Params.AddParam(param39);
		Param param40 = new Param(new ParamAddress(ParamID.CompOutput_0_99, 4), "Compressor Output", paramConverter);
		base.Params.AddParam(param40);
		Param param41 = new MetaParam(new ParamAddress(ParamID.CompType_1, 4), "Comp Type", new ComplexParamConverter(new ComplexParamItem[3]
		{
			new MetaParamItem(195u, "Digi Comp", new ParamAddress[4] { param35.Address, param36.Address, param37.Address, param38.Address }),
			new MetaParamItem(196u, "CS Comp", new ParamAddress[3] { param35.Address, param38.Address, param37.Address }),
			new MetaParamItem(197u, "Dyna Comp", new ParamAddress[2] { param39.Address, param40.Address })
		}), base.Params);
		base.Params.AddParam(param41);
		Param param42 = new Param(new ParamAddress(ParamID.ModPitchEnable, 14), "Chorus/FX Enable", converter);
		base.Params.AddParam(param42);
		Param param43 = new ComplexParam(new ParamAddress(ParamID.ModPitchPrePost_1, 14), "Mod Pre/Post", converter2);
		base.Params.AddParam(param43);
		Param param44 = new Param(new ParamAddress(ParamID.ChorusSpeed_0_99, 14), "Chorus Speed", paramConverter);
		base.Params.AddParam(param44);
		Param param45 = new Param(new ParamAddress(ParamID.ChorusDepth_0_99, 14), "Chorus Depth", paramConverter);
		base.Params.AddParam(param45);
		Param param46 = new Param(new ParamAddress(ParamID.ChorusWaveform_TSS, 14), "Chorus Waveform", converter8);
		base.Params.AddParam(param46);
		Param param47 = new Param(new ParamAddress(ParamID.ChorusLevel_0_99, 14), "Chorus Level", paramConverter);
		base.Params.AddParam(param47);
		Param param48 = new Param(new ParamAddress(ParamID.ChorusWidth_0_99, 14), "Chorus Width", paramConverter);
		base.Params.AddParam(param48);
		Param param49 = new Param(new ParamAddress(ParamID.ChorusIntensity_0_99, 14), "Chorus Intensity", paramConverter);
		base.Params.AddParam(param49);
		Param param50 = new Param(new ParamAddress(ParamID.FlangerMixDeprecated_0_99, 14), "Flanger Speed", paramConverter);
		base.Params.AddParam(param50);
		Param param51 = new Param(new ParamAddress(ParamID.FlangerDepth_0_99, 14), "Flanger Depth", paramConverter);
		base.Params.AddParam(param51);
		Param param52 = new Param(new ParamAddress(ParamID.FlangerRegen_0_99, 14), "Flanger Regen", paramConverter);
		base.Params.AddParam(param52);
		Param param53 = new Param(new ParamAddress(ParamID.FlangerWaveform_TSS, 14), "Flanger Waveform", converter8);
		base.Params.AddParam(param53);
		Param param54 = new Param(new ParamAddress(ParamID.FlangerMix_0_99, 14), "Flanger Level", paramConverter);
		base.Params.AddParam(param54);
		Param param55 = new Param(new ParamAddress(ParamID.FlangerWidth_0_99, 14), "Flanger Width", paramConverter);
		base.Params.AddParam(param55);
		Param param56 = new Param(new ParamAddress(ParamID.FlangerColor_0_99, 14), "Flanger Color", paramConverter);
		base.Params.AddParam(param56);
		Param param57 = new Param(new ParamAddress(ParamID.FlangerManual_0_99, 14), "Flanger Manual", paramConverter);
		base.Params.AddParam(param57);
		Param param58 = new Param(new ParamAddress(ParamID.FlangerRate_0_99, 14), "Flanger Rate", paramConverter);
		base.Params.AddParam(param58);
		Param param59 = new Param(new ParamAddress(ParamID.FlangerRange_0_99, 14), "Flanger Range", paramConverter);
		base.Params.AddParam(param59);
		Param param60 = new Param(new ParamAddress(ParamID.TrigFlangerSpeed_0_99, 14), "Trig Flanger Speed", paramConverter);
		base.Params.AddParam(param60);
		Param param61 = new Param(new ParamAddress(ParamID.TrigFlangerSens_0_99, 14), "Trig Flanger Sens", paramConverter);
		base.Params.AddParam(param61);
		Param param62 = new Param(new ParamAddress(ParamID.TrigFlangerLfoStart_0_99, 14), "Trig Flanger Lfo Start", paramConverter);
		base.Params.AddParam(param62);
		Param param63 = new Param(new ParamAddress(ParamID.TrigFlangerLevel_0_99, 14), "Trig Flanger Level", paramConverter);
		base.Params.AddParam(param63);
		Param param64 = new Param(new ParamAddress(ParamID.TrigPhaserSpeed_0_99, 14), "Trig Phaser Speed", paramConverter);
		base.Params.AddParam(param64);
		Param param65 = new Param(new ParamAddress(ParamID.TrigPhaserSens_0_99, 14), "Trig Phaser Sens", paramConverter);
		base.Params.AddParam(param65);
		Param param66 = new Param(new ParamAddress(ParamID.TrigPhaserLfoStart_0_99, 14), "Trig Phaser Lfo Start", paramConverter);
		base.Params.AddParam(param66);
		Param param67 = new Param(new ParamAddress(ParamID.TrigPhaserLevel_0_99, 14), "Trig Phaser Level", paramConverter);
		base.Params.AddParam(param67);
		Param param68 = new Param(new ParamAddress(ParamID.PhaserSpeed_1_99, 14), "Phaser Speed", paramConverter);
		base.Params.AddParam(param68);
		Param param69 = new Param(new ParamAddress(ParamID.PhaserDepth_1_99, 14), "Phaser Depth", paramConverter);
		base.Params.AddParam(param69);
		Param param70 = new Param(new ParamAddress(ParamID.PhaserRegen_0_99, 14), "Phaser Regen", paramConverter);
		base.Params.AddParam(param70);
		Param param71 = new Param(new ParamAddress(ParamID.PhaserWaveform_TSS, 14), "Phaser Waveform", converter8);
		base.Params.AddParam(param71);
		Param param72 = new Param(new ParamAddress(ParamID.PhaserLevel_0_99, 14), "Phaser Level", paramConverter);
		base.Params.AddParam(param72);
		Param param73 = new Param(new ParamAddress(ParamID.PhaserColor_Off_On, 14), "Phaser Color", converter);
		base.Params.AddParam(param73);
		Param param74 = new Param(new ParamAddress(ParamID.PhaserIntensity_1_4, 14), "Phaser Intensity", new ValuePrmConverter(1f, 4f, 1f));
		base.Params.AddParam(param74);
		Param param75 = new Param(new ParamAddress(ParamID.PhaserRate_0_99, 14), "Phaser Rate", paramConverter);
		base.Params.AddParam(param75);
		Param param76 = new Param(new ParamAddress(ParamID.TremSpeed_0_99, 14), "Tremolo Speed", paramConverter);
		base.Params.AddParam(param76);
		Param param77 = new Param(new ParamAddress(ParamID.TremDepth_0_99, 14), "Tremolo Depth", paramConverter);
		base.Params.AddParam(param77);
		Param param78 = new Param(new ParamAddress(ParamID.TremWaveform_TSS, 14), "Tremolo Waveform", converter8);
		base.Params.AddParam(param78);
		Param param79 = new Param(new ParamAddress(ParamID.PannerSpeed_0_99, 14), "Panner Speed", paramConverter);
		base.Params.AddParam(param79);
		Param param80 = new Param(new ParamAddress(ParamID.PannerDepth_0_99, 14), "Panner Depth", paramConverter);
		base.Params.AddParam(param80);
		Param param81 = new Param(new ParamAddress(ParamID.PannerWaveform_TSS, 14), "Panner Waveform", converter8);
		base.Params.AddParam(param81);
		Param param82 = new Param(new ParamAddress(ParamID.SynthTalkAttack_0_99, 14), "SynthTalk Attack", paramConverter);
		base.Params.AddParam(param82);
		Param param83 = new Param(new ParamAddress(ParamID.SynthTalkRelease_0_99, 14), "SynthTalk Release", paramConverter);
		base.Params.AddParam(param83);
		Param param84 = new Param(new ParamAddress(ParamID.SynthTalkSensitivity_0_99, 14), "SynthTalk Sens", paramConverter);
		base.Params.AddParam(param84);
		Param param85 = new Param(new ParamAddress(ParamID.SynthTalkVox_0_99, 14), "SynthTalk Vox", paramConverter);
		base.Params.AddParam(param85);
		Param param86 = new Param(new ParamAddress(ParamID.SynthTalkBalance_n99_99, 14), "SynthTalk Balance", converters);
		base.Params.AddParam(param86);
		Param param87 = new Param(new ParamAddress(ParamID.VibSpeed_0_99, 14), "Vibrato Speed", paramConverter);
		base.Params.AddParam(param87);
		Param param88 = new Param(new ParamAddress(ParamID.VibDepth_0_99, 14), "Vibrato Depth", paramConverter);
		base.Params.AddParam(param88);
		Param param89 = new Param(new ParamAddress(ParamID.DigiTechVibroPanSpeed_0_99, 14), "VibroPan Speed", paramConverter);
		base.Params.AddParam(param89);
		Param param90 = new Param(new ParamAddress(ParamID.DigiTechVibroPanDepth_0_99, 14), "VibroPan Depth", paramConverter);
		base.Params.AddParam(param90);
		Param param91 = new Param(new ParamAddress(ParamID.DigiTechVibroPanPhase_0_99, 14), "VibroPan Vibro/Pan", paramConverter);
		base.Params.AddParam(param91);
		Param param92 = new Param(new ParamAddress(ParamID.DigiTechVibroPanWaveForm_TSS, 14), "VibroPan Waveform", converter8);
		base.Params.AddParam(param92);
		Param param93 = new Param(new ParamAddress(ParamID.RotarySpeed_0_99, 14), "Rotary Speed", paramConverter);
		base.Params.AddParam(param93);
		Param param94 = new Param(new ParamAddress(ParamID.RotaryDepth_0_99, 14), "Rotary Intensity", paramConverter);
		base.Params.AddParam(param94);
		Param param95 = new Param(new ParamAddress(ParamID.RotaryDoppler_0_99, 14), "Rotary Doppler", paramConverter);
		base.Params.AddParam(param95);
		Param param96 = new Param(new ParamAddress(ParamID.RotaryXoverFreq_200_1500, 14), "Rotary Crossover", paramConverter);
		base.Params.AddParam(param96);
		ValuePrmConverter valuePrmConverter5 = new ValuePrmConverter(200f, 990f, 10f, "Hz");
		new ValuePrmConverter(valuePrmConverter5.RangeMax + 1, 1f, 1.5f, 0.01f, "F2", "", "kHz", "");
		Param param97 = new Param(new ParamAddress(ParamID.UnivibePedalSpeed_0_99, 14), "Unovibe Pedal Speed", paramConverter);
		base.Params.AddParam(param97);
		Param param98 = new Param(new ParamAddress(ParamID.UnivibeIntensity_0_99, 14), "Unovibe Intensity", paramConverter);
		base.Params.AddParam(param98);
		Param param99 = new Param(new ParamAddress(ParamID.UnivibeMode_1, 14), "Unovibe Chorus/Vibrato", new TablePrmConverter(0u, new string[2] { "Chorus", "Vibrato" }));
		base.Params.AddParam(param99);
		Param param100 = new Param(new ParamAddress(ParamID.UnivibeVolume_0_99, 14), "Unovibe Volume", paramConverter);
		base.Params.AddParam(param100);
		Param param101 = new Param(new ParamAddress(ParamID.AutoYaSpeed_0_99, 14), "AutoYa Speed", paramConverter);
		base.Params.AddParam(param101);
		Param param102 = new Param(new ParamAddress(ParamID.AutoYaRange_0_49, 14), "AutoYa Range", converter7);
		base.Params.AddParam(param102);
		Param param103 = new Param(new ParamAddress(ParamID.AutoYaIntensity_0_99, 14), "AutoYa Intensity", paramConverter);
		base.Params.AddParam(param103);
		Param param104 = new Param(new ParamAddress(ParamID.YaYaPedal_0_99, 14), "YaYa Pedal", paramConverter);
		base.Params.AddParam(param104);
		Param param105 = new Param(new ParamAddress(ParamID.YaYaRange_0_49, 14), "YaYa Range", converter7);
		base.Params.AddParam(param105);
		Param param106 = new Param(new ParamAddress(ParamID.YaYaIntensity_0_99, 14), "YaYa Intensity", paramConverter);
		base.Params.AddParam(param106);
		Param param107 = new Param(new ParamAddress(ParamID.EnvelopeMixDeprecated_0_99, 14), "Envelope Range", paramConverter);
		base.Params.AddParam(param107);
		Param param108 = new Param(new ParamAddress(ParamID.EnvelopeSensitivity_0_99, 14), "Envelope Sens", paramConverter);
		base.Params.AddParam(param108);
		Param param109 = new Param(new ParamAddress(ParamID.EnvelopeBlend_0_99, 14), "Envelope Blend", paramConverter);
		base.Params.AddParam(param109);
		Param param110 = new Param(new ParamAddress(ParamID.WhamAmount_2, 14), "Whammy Amount", new TablePrmConverter(new string[16]
		{
			"OctUp", "2OctUp", "2ndDn", "Rv2nd", "4thDn", "OctDn", "2OctDn", "DivBmb", "M3>Ma3", "2ndMa3",
			"3rd4th", "4th5th", "5thOct", "HOctUp", "HOctDn", "OctU>D"
		}));
		base.Params.AddParam(param110);
		Param param111 = new Param(new ParamAddress(ParamID.WhamPedal_0_99, 14), "Whammy Pedal", paramConverter);
		base.Params.AddParam(param111);
		Param param112 = new Param(new ParamAddress(ParamID.WhamMix_0_99, 14), "Whammy Mix", paramConverter);
		base.Params.AddParam(param112);
		Param param113 = new ComplexParam(new ParamAddress(ParamID.WhamPrePost_1, 14), "Mod Pre/Post", converter2);
		base.Params.AddParam(param113);
		Param param114 = new Param(new ParamAddress(ParamID.IPSShiftAmount_1, 14), "IPS Amount", new TablePrmConverter(new string[14]
		{
			"OCT DN", "7TH DN", "6TH DN", "5TH DN", "4TH DN", "3RD DN", "2ND DN", "2ND UP", "3RD UP", "4TH UP",
			"5TH UP", "6TH UP", "7TH UP", "OCT UP"
		}));
		base.Params.AddParam(param114);
		Param param115 = new Param(new ParamAddress(ParamID.IPSScale_1, 14), "IPS Scale", new TablePrmConverter(new string[6] { "MAJOR", "MINOR", "DORIAN", "MIXLYD", "LYDIAN", "HMINOR" }));
		base.Params.AddParam(param115);
		Param param116 = new Param(new ParamAddress(ParamID.IPSKey_1, 14), "IPS Key", new TablePrmConverter(new string[12]
		{
			"E", " F", "Gb", " G", "Ab", " A", "Bb", " B", " C", "Db",
			" D", "Eb"
		}));
		base.Params.AddParam(param116);
		Param param117 = new Param(new ParamAddress(ParamID.IPSLevel_0_99, 14), "IPS Level", paramConverter);
		base.Params.AddParam(param117);
		Param param118 = new Param(new ParamAddress(ParamID.DetuneAmount_n24_24, 14), "Detune Amount", new ValuePrmConverter(-24f, 24f, 1f, " cents"));
		base.Params.AddParam(param118);
		Param param119 = new Param(new ParamAddress(ParamID.DetuneLevel_0_99, 14), "Detune Level", paramConverter);
		base.Params.AddParam(param119);
		Param param120 = new Param(new ParamAddress(ParamID.PitchAmount_n12_24, 14), "Pitch Shift Amount", new ValuePrmConverter(-24f, 24f, 1f, " semitones"));
		base.Params.AddParam(param120);
		Param param121 = new Param(new ParamAddress(ParamID.PitchBalance_0_99, 14), "Pitch Shift Mix", paramConverter);
		base.Params.AddParam(param121);
		Param param122 = new Param(new ParamAddress(ParamID.PitchOctave1_0_99, 14), "Octaver Octave 1", paramConverter);
		base.Params.AddParam(param122);
		Param param123 = new Param(new ParamAddress(ParamID.PitchOctave2_0_99, 14), "Octaver Octave 2", paramConverter);
		base.Params.AddParam(param123);
		Param param124 = new Param(new ParamAddress(ParamID.PitchOctaveDryLevel_0_99, 14), "Octaver Dry Level", paramConverter);
		base.Params.AddParam(param124);
		Param param125 = new Param(new ParamAddress(ParamID.StepFilterSpeed_0_99, 14), "Step Filter Speed", paramConverter);
		base.Params.AddParam(param125);
		Param param126 = new Param(new ParamAddress(ParamID.StepFilterIntensity_0_99, 14), "Step Filter Intensity", paramConverter);
		base.Params.AddParam(param126);
		Param param127 = new MetaParam(new ParamAddress(ParamID.ModPitchType_1, 14), "Mod Type", new ComplexParamConverter(new ComplexParamItem[31]
		{
			new MetaParamItem(891u, "CE Chorus", new ParamAddress[3] { param43.Address, param44.Address, param45.Address }),
			new MetaParamItem(892u, "TC Chorus", new ParamAddress[4] { param43.Address, param44.Address, param48.Address, param49.Address }),
			new MetaParamItem(889u, "Dual Chorus", new ParamAddress[5] { param43.Address, param44.Address, param45.Address, param46.Address, param47.Address }),
			new MetaParamItem(890u, "Multi Chorus", new ParamAddress[5] { param43.Address, param44.Address, param45.Address, param46.Address, param47.Address }),
			new MetaParamItem(893u, "Flanger", new ParamAddress[6] { param43.Address, param50.Address, param51.Address, param52.Address, param54.Address, param53.Address }),
			new MetaParamItem(894u, "Trig Flanger", new ParamAddress[5] { param43.Address, param60.Address, param61.Address, param62.Address, param63.Address }),
			new MetaParamItem(895u, "MXR Flanger", new ParamAddress[5] { param43.Address, param50.Address, param55.Address, param52.Address, param57.Address }),
			new MetaParamItem(896u, "EH Flanger", new ParamAddress[4] { param43.Address, param58.Address, param59.Address, param56.Address }),
			new MetaParamItem(897u, "Phaser", new ParamAddress[6] { param43.Address, param68.Address, param69.Address, param70.Address, param72.Address, param71.Address }),
			new MetaParamItem(898u, "Trig Phaser", new ParamAddress[5] { param43.Address, param64.Address, param65.Address, param66.Address, param67.Address }),
			new MetaParamItem(899u, "MXR Phaser", new ParamAddress[3] { param43.Address, param68.Address, param74.Address }),
			new MetaParamItem(900u, "EH Phaser", new ParamAddress[3] { param43.Address, param75.Address, param73.Address }),
			new MetaParamItem(864u, "Vibrato", new ParamAddress[3] { param43.Address, param87.Address, param88.Address }),
			new MetaParamItem(865u, "Rotary", new ParamAddress[5] { param43.Address, param93.Address, param94.Address, param95.Address, param96.Address }),
			new MetaParamItem(911u, "VibroPan", new ParamAddress[5] { param43.Address, param89.Address, param90.Address, param91.Address, param92.Address }),
			new MetaParamItem(912u, "Unovibe", new ParamAddress[5] { param43.Address, param97.Address, param98.Address, param99.Address, param100.Address }),
			new MetaParamItem(862u, "Tremolo", new ParamAddress[4] { param43.Address, param76.Address, param77.Address, param78.Address }),
			new MetaParamItem(863u, "Panner", new ParamAddress[4] { param43.Address, param79.Address, param80.Address, param81.Address }),
			new MetaParamItem(904u, "Opto Tremolo", new ParamAddress[3] { param43.Address, param76.Address, param77.Address }),
			new MetaParamItem(905u, "Bias Tremolo", new ParamAddress[3] { param43.Address, param76.Address, param77.Address }),
			new MetaParamItem(906u, "Envelope", new ParamAddress[3] { param43.Address, param108.Address, param107.Address }),
			new MetaParamItem(907u, "AutoYa", new ParamAddress[4] { param43.Address, param101.Address, param103.Address, param102.Address }),
			new MetaParamItem(908u, "YaYa", new ParamAddress[4] { param43.Address, param104.Address, param106.Address, param105.Address }),
			new MetaParamItem(913u, "Synth Talk", new ParamAddress[6] { param43.Address, param82.Address, param83.Address, param85.Address, param84.Address, param86.Address }),
			new MetaParamItem(909u, "Step Filter", new ParamAddress[3] { param43.Address, param125.Address, param126.Address }),
			new MetaParamItem(910u, "FX25", new ParamAddress[4] { param43.Address, param109.Address, param108.Address, param107.Address }),
			new MetaParamItem(1344u, "Whammy", new ParamAddress[4] { param113.Address, param110.Address, param111.Address, param112.Address }),
			new MetaParamItem(1347u, "Pitch Shift", new ParamAddress[3] { param43.Address, param120.Address, param121.Address }),
			new MetaParamItem(1346u, "Detune", new ParamAddress[3] { param43.Address, param118.Address, param119.Address }),
			new MetaParamItem(1345u, "IPS", new ParamAddress[5] { param43.Address, param114.Address, param116.Address, param115.Address, param117.Address }),
			new MetaParamItem(901u, "Octaver", new ParamAddress[4] { param43.Address, param122.Address, param123.Address, param124.Address })
		}), base.Params);
		base.Params.AddParam(param127);
		Param param128 = new Param(new ParamAddress(ParamID.DelayEnable, 15), "Delay Enable", converter);
		base.Params.AddParam(param128);
		Param param129 = new Param(new ParamAddress(ParamID.DelayFeedback_0_RHold, 15), "Delay Repeats", new ParamConverter[2]
		{
			paramConverter,
			new TablePrmConverter(paramConverter.RangeMax + 1, new string[1] { "RHOLD" })
		});
		base.Params.AddParam(param129);
		Param param130 = new Param(new ParamAddress(ParamID.DelayFeedback_0_99, 15), "Delay Repeats", paramConverter);
		base.Params.AddParam(param130);
		Param param131 = new Param(new ParamAddress(ParamID.DelayDuckerThresh_0_99, 15), "Delay Duck Thresh", paramConverter);
		base.Params.AddParam(param131);
		Param param132 = new Param(new ParamAddress(ParamID.DelayLevel_0_99, 15), "Delay Level", paramConverter);
		base.Params.AddParam(param132);
		Param param133 = new Param(new ParamAddress(ParamID.DelayTime_10m_5s, 15), "Delay Time", new ParamConverter[2]
		{
			new ValuePrmConverter(0u, 10f, 990f, 10f, "", "", "ms", "m"),
			new ValuePrmConverter(99u, 1f, 5f, 0.1f, "F1", "", "s", "s")
		});
		base.Params.AddParam(param133);
		Param param134 = new Param(new ParamAddress(ParamID.DelayModDepth_0_99, 15), "Delay Depth", paramConverter);
		base.Params.AddParam(param134);
		Param param135 = new Param(new ParamAddress(ParamID.DelayDuckerLevel_0_99, 15), "Delay Duck Level", paramConverter);
		base.Params.AddParam(param135);
		Param param136 = new Param(new ParamAddress(ParamID.DelayTapeWow_0_99, 15), "Delay Tape Wow", paramConverter);
		base.Params.AddParam(param136);
		Param param137 = new Param(new ParamAddress(ParamID.DelayTapeFlutter_0_99, 15), "Delay Tape Flut", paramConverter);
		base.Params.AddParam(param137);
		Param param138 = new Param(new ParamAddress(ParamID.DelayVolume_0_99, 15), "Delay Volume", paramConverter);
		base.Params.AddParam(param138);
		Param param139 = new Param(new ParamAddress(ParamID.DelayRepeatRate_0_99, 15), "Delay Repeat Rate", paramConverter);
		base.Params.AddParam(param139);
		Param param140 = new Param(new ParamAddress(ParamID.DelayEcho_0_99, 15), "Delay Echo", paramConverter);
		base.Params.AddParam(param140);
		Param param141 = new Param(new ParamAddress(ParamID.DelayTime_0_99, 15), "Delay Time", paramConverter);
		base.Params.AddParam(param141);
		Param param142 = new Param(new ParamAddress(ParamID.DelayIntensity_0_99, 15), "Delay Intensity", paramConverter);
		base.Params.AddParam(param142);
		Param param143 = new MetaParam(new ParamAddress(ParamID.DelayType_1, 15), "Delay Type", new ComplexParamConverter(new ComplexParamItem[7]
		{
			new MetaParamItem(1046u, "Analog", new ParamAddress[3] { param133.Address, param129.Address, param132.Address }),
			new MetaParamItem(1051u, "DM-2", new ParamAddress[3] { param139.Address, param140.Address, param142.Address }),
			new MetaParamItem(1045u, "Digital", new ParamAddress[5] { param133.Address, param129.Address, param131.Address, param135.Address, param132.Address }),
			new MetaParamItem(1047u, "Modulated", new ParamAddress[4] { param133.Address, param129.Address, param134.Address, param132.Address }),
			new MetaParamItem(1048u, "Pong", new ParamAddress[5] { param133.Address, param129.Address, param131.Address, param135.Address, param132.Address }),
			new MetaParamItem(1049u, "Tape", new ParamAddress[5] { param133.Address, param129.Address, param136.Address, param137.Address, param132.Address }),
			new MetaParamItem(1050u, "EchoPlex", new ParamAddress[3] { param141.Address, param130.Address, param138.Address })
		}), base.Params);
		base.Params.AddParam(param143);
		Param param144 = new Param(new ParamAddress(ParamID.ReverbEnable, 16), "Reverb Enable", converter);
		base.Params.AddParam(param144);
		Param param145 = new Param(new ParamAddress(ParamID.ReverbPredly_0_15, 16), "Reverb Predelay", new ValuePrmConverter(0f, 15f, 1f));
		base.Params.AddParam(param145);
		Param param146 = new Param(new ParamAddress(ParamID.ReverbDecay_0_99, 16), "Reverb Decay", paramConverter);
		base.Params.AddParam(param146);
		Param param147 = new Param(new ParamAddress(ParamID.ReverbLevel_0_99, 16), "Reverb Level", paramConverter);
		base.Params.AddParam(param147);
		Param param148 = new Param(new ParamAddress(ParamID.ReverbLiveliness_0_99, 16), "Reverb Liveliness", paramConverter);
		base.Params.AddParam(param148);
		Param param149 = new MetaParam(new ParamAddress(ParamID.ReverbType_1, 16), "Reverb Type", new ComplexParamConverter(new ComplexParamItem[6]
		{
			new MetaParamItem(1146u, "Twin Reverb", new ParamAddress[1] { param147.Address }),
			new MetaParamItem(1150u, "Lexicon Ambience", new ParamAddress[4] { param145.Address, param146.Address, param148.Address, param147.Address }),
			new MetaParamItem(1149u, "Lexicon Studio", new ParamAddress[4] { param145.Address, param146.Address, param148.Address, param147.Address }),
			new MetaParamItem(1148u, "Lexicon Room", new ParamAddress[4] { param145.Address, param146.Address, param148.Address, param147.Address }),
			new MetaParamItem(1147u, "Lexicon Hall", new ParamAddress[4] { param145.Address, param146.Address, param148.Address, param147.Address }),
			new MetaParamItem(1151u, "EMT240 Plate", new ParamAddress[4] { param145.Address, param146.Address, param148.Address, param147.Address })
		}), base.Params);
		base.Params.AddParam(param149);
		Param param150 = new Param(new ParamAddress(ParamID.StompEnable, 6), "Dist Enable", converter);
		base.Params.AddParam(param150);
		Param param151 = new Param(new ParamAddress(ParamID.StompScreamerDrive_0_99, 6), "Dist Drive", paramConverter);
		base.Params.AddParam(param151);
		Param param152 = new Param(new ParamAddress(ParamID.StompScreamerTone_0_99, 6), "Dist Tone", paramConverter);
		base.Params.AddParam(param152);
		Param param153 = new Param(new ParamAddress(ParamID.StompScreamerLevel_0_99, 6), "Dist Level", paramConverter);
		base.Params.AddParam(param153);
		Param param154 = new Param(new ParamAddress(ParamID.StompScreamer808OverDrive_0_99, 6), "Dist Overdrive", paramConverter);
		base.Params.AddParam(param154);
		Param param155 = new Param(new ParamAddress(ParamID.StompScreamer808Tone_0_99, 6), "Dist Tone", paramConverter);
		base.Params.AddParam(param155);
		Param param156 = new Param(new ParamAddress(ParamID.StompScreamer808Level_0_99, 6), "Dist Level", paramConverter);
		base.Params.AddParam(param156);
		Param param157 = new Param(new ParamAddress(ParamID.StompGuyDrive_0_99, 6), "Dist Drive", paramConverter);
		base.Params.AddParam(param157);
		Param param158 = new Param(new ParamAddress(ParamID.StompGuyLevel_0_99, 6), "Dist Level", paramConverter);
		base.Params.AddParam(param158);
		Param param159 = new Param(new ParamAddress(ParamID.StompSparkleGain_0_99, 6), "Dist Gain", paramConverter);
		base.Params.AddParam(param159);
		Param param160 = new Param(new ParamAddress(ParamID.StompSparkleTone_0_99, 6), "Dist Tone", paramConverter);
		base.Params.AddParam(param160);
		Param param161 = new Param(new ParamAddress(ParamID.StompSparkleClean_0_99, 6), "Dist Clean", paramConverter);
		base.Params.AddParam(param161);
		Param param162 = new Param(new ParamAddress(ParamID.StompSparkleVolume_0_99, 6), "Dist Volume", paramConverter);
		base.Params.AddParam(param162);
		Param param163 = new Param(new ParamAddress(ParamID.StompDOD250Gain_0_99, 6), "Dist Gain", paramConverter);
		base.Params.AddParam(param163);
		Param param164 = new Param(new ParamAddress(ParamID.StompDOD250Level_0_99, 6), "Dist Level", paramConverter);
		base.Params.AddParam(param164);
		Param param165 = new Param(new ParamAddress(ParamID.StompRodentDist_0_99, 6), "Dist Distortion", paramConverter);
		base.Params.AddParam(param165);
		Param param166 = new Param(new ParamAddress(ParamID.StompRodentFilter_0_99, 6), "Dist Filter", paramConverter);
		base.Params.AddParam(param166);
		Param param167 = new Param(new ParamAddress(ParamID.StompRodentVolume_0_99, 6), "Dist Level", paramConverter);
		base.Params.AddParam(param167);
		Param param168 = new Param(new ParamAddress(ParamID.StompMXRDistortion_0_99, 6), "Dist Distortion", paramConverter);
		base.Params.AddParam(param168);
		Param param169 = new Param(new ParamAddress(ParamID.StompMXROutput_0_99, 6), "Dist Output", paramConverter);
		base.Params.AddParam(param169);
		Param param170 = new Param(new ParamAddress(ParamID.StompDSDist_0_99, 6), "Dist Distortion", paramConverter);
		base.Params.AddParam(param170);
		Param param171 = new Param(new ParamAddress(ParamID.StompDSTone_0_99, 6), "Dist Tone", paramConverter);
		base.Params.AddParam(param171);
		Param param172 = new Param(new ParamAddress(ParamID.StompDSLevel_0_99, 6), "Dist Level", paramConverter);
		base.Params.AddParam(param172);
		Param param173 = new Param(new ParamAddress(ParamID.StompGrungeGain_0_99, 6), "Dist Grunge", paramConverter);
		base.Params.AddParam(param173);
		Param param174 = new Param(new ParamAddress(ParamID.StompGrungeButt_0_99, 6), "Dist Butt", paramConverter);
		base.Params.AddParam(param174);
		Param param175 = new Param(new ParamAddress(ParamID.StompGrungeFace_0_99, 6), "Dist Face", paramConverter);
		base.Params.AddParam(param175);
		Param param176 = new Param(new ParamAddress(ParamID.StompGrungeLoud_0_99, 6), "Dist Loud", paramConverter);
		base.Params.AddParam(param176);
		Param param177 = new Param(new ParamAddress(ParamID.StompZoneDist_0_99, 6), "Dist Gain", paramConverter);
		base.Params.AddParam(param177);
		Param param178 = new Param(new ParamAddress(ParamID.StompZoneLo_0_99, 6), "Dist Low", paramConverter);
		base.Params.AddParam(param178);
		Param param179 = new Param(new ParamAddress(ParamID.StompZoneMidLevel_0_99, 6), "Dist Mid Level", paramConverter);
		base.Params.AddParam(param179);
		Param param180 = new Param(new ParamAddress(ParamID.StompZoneMidFreq_0_99, 6), "Dist Mid Freq", paramConverter);
		base.Params.AddParam(param180);
		Param param181 = new Param(new ParamAddress(ParamID.StompZoneHi_0_99, 6), "Dist High", paramConverter);
		base.Params.AddParam(param181);
		Param param182 = new Param(new ParamAddress(ParamID.StompZoneLevel_0_99, 6), "Dist Level", paramConverter);
		base.Params.AddParam(param182);
		Param param183 = new Param(new ParamAddress(ParamID.StompOctaviaDrive_0_99, 6), "Dist Drive", paramConverter);
		base.Params.AddParam(param183);
		Param param184 = new Param(new ParamAddress(ParamID.StompOctaviaVolume_0_99, 6), "Dist Volume", paramConverter);
		base.Params.AddParam(param184);
		Param param185 = new Param(new ParamAddress(ParamID.StompDigiDeathMetalMid_0_99, 6), "Dist Mid", paramConverter);
		base.Params.AddParam(param185);
		Param param186 = new Param(new ParamAddress(ParamID.StompDigiDeathMetalLow_0_99, 6), "Dist Low", paramConverter);
		base.Params.AddParam(param186);
		Param param187 = new Param(new ParamAddress(ParamID.StompDigiDeathMetalLevel_0_99, 6), "Dist Level", paramConverter);
		base.Params.AddParam(param187);
		Param param188 = new Param(new ParamAddress(ParamID.StompDigiDeathMetalHigh_0_99, 6), "Dist High", paramConverter);
		base.Params.AddParam(param188);
		Param param189 = new Param(new ParamAddress(ParamID.StompDODGonkSuck_0_99, 6), "Dist Suck", paramConverter);
		base.Params.AddParam(param189);
		Param param190 = new Param(new ParamAddress(ParamID.StompDODGonkSmear_0_99, 6), "Dist Smear", paramConverter);
		base.Params.AddParam(param190);
		Param param191 = new Param(new ParamAddress(ParamID.StompDODGonkHeave_0_99, 6), "Dist Heave", paramConverter);
		base.Params.AddParam(param191);
		Param param192 = new Param(new ParamAddress(ParamID.StompGonkulatorGunk_0_99, 6), "Dist Gunk", paramConverter);
		base.Params.AddParam(param192);
		Param param193 = new Param(new ParamAddress(ParamID.StompFuzzFuzz_0_99, 6), "Dist Fuzz", paramConverter);
		base.Params.AddParam(param193);
		Param param194 = new Param(new ParamAddress(ParamID.StompFuzzVolume_0_99, 6), "Dist Volume", paramConverter);
		base.Params.AddParam(param194);
		Param param195 = new Param(new ParamAddress(ParamID.StompBigMPSustain_0_99, 6), "Dist Sustain", paramConverter);
		base.Params.AddParam(param195);
		Param param196 = new Param(new ParamAddress(ParamID.StompBigMPTone_0_99, 6), "Dist Tone", paramConverter);
		base.Params.AddParam(param196);
		Param param197 = new Param(new ParamAddress(ParamID.StompBigMPVolume_0_99, 6), "Dist Volume", paramConverter);
		base.Params.AddParam(param197);
		Param param198 = new Param(new ParamAddress(ParamID.StompFuzltrFuzz_0_99, 6), "Dist Fuzz", paramConverter);
		base.Params.AddParam(param198);
		Param param199 = new Param(new ParamAddress(ParamID.StompFuzltrTone_0_99, 6), "Dist Tone", paramConverter);
		base.Params.AddParam(param199);
		Param param200 = new Param(new ParamAddress(ParamID.StompFuzltrLooseTight_0_1, 6), "Dist LooseTight", new TablePrmConverter(new string[2] { "Loose", "Tight" }));
		base.Params.AddParam(param200);
		Param param201 = new Param(new ParamAddress(ParamID.StompFuzltrVolume_0_99, 6), "Dist Volume", paramConverter);
		base.Params.AddParam(param201);
		Param param202 = new Param(new ParamAddress(ParamID.StompDODClassicFuzz_0_99, 6), "Dist Fuzz", paramConverter);
		base.Params.AddParam(param202);
		Param param203 = new Param(new ParamAddress(ParamID.StompDODClassicTone_0_99, 6), "Dist Tone", paramConverter);
		base.Params.AddParam(param203);
		Param param204 = new Param(new ParamAddress(ParamID.StompDODClassicVolume_0_99, 6), "Dist Volume", paramConverter);
		base.Params.AddParam(param204);
		Param param205 = new Param(new ParamAddress(ParamID.StompRedlineModODGain_0_99, 6), "Distortion Gain", paramConverter);
		base.Params.AddParam(param205);
		Param param206 = new Param(new ParamAddress(ParamID.StompRedlineModODLow_0_99, 6), "Distortion Low", paramConverter);
		base.Params.AddParam(param206);
		Param param207 = new Param(new ParamAddress(ParamID.StompRedlineModODHigh_0_99, 6), "Distortion High", paramConverter);
		base.Params.AddParam(param207);
		Param param208 = new Param(new ParamAddress(ParamID.StompRedlineModODLevel_0_99, 6), "Distortion Level", paramConverter);
		base.Params.AddParam(param208);
		Param param209 = new MetaParam(new ParamAddress(ParamID.StompType_1, 6), "Dist Type", new ComplexParamConverter(new ComplexParamItem[18]
		{
			new MetaParamItem(1280u, "Screamer", new ParamAddress[3] { param151.Address, param152.Address, param153.Address }),
			new MetaParamItem(1292u, "808", new ParamAddress[3] { param154.Address, param155.Address, param156.Address }),
			new MetaParamItem(1286u, "Spark", new ParamAddress[4] { param159.Address, param160.Address, param161.Address, param162.Address }),
			new MetaParamItem(1285u, "Guy OD", new ParamAddress[2] { param157.Address, param158.Address }),
			new MetaParamItem(1283u, "DOD 250", new ParamAddress[2] { param163.Address, param164.Address }),
			new MetaParamItem(1297u, "Redline", new ParamAddress[4] { param205.Address, param206.Address, param207.Address, param208.Address }),
			new MetaParamItem(1281u, "Rodent", new ParamAddress[3] { param165.Address, param166.Address, param167.Address }),
			new MetaParamItem(1291u, "MX Dist", new ParamAddress[2] { param168.Address, param169.Address }),
			new MetaParamItem(1282u, "DS Dist", new ParamAddress[3] { param170.Address, param171.Address, param172.Address }),
			new MetaParamItem(1287u, "Grunge", new ParamAddress[4] { param173.Address, param174.Address, param175.Address, param176.Address }),
			new MetaParamItem(1289u, "Zone", new ParamAddress[6] { param177.Address, param178.Address, param179.Address, param181.Address, param182.Address, param180.Address }),
			new MetaParamItem(1294u, "Death", new ParamAddress[4] { param186.Address, param185.Address, param188.Address, param187.Address }),
			new MetaParamItem(1293u, "Gonk", new ParamAddress[4] { param192.Address, param190.Address, param189.Address, param191.Address }),
			new MetaParamItem(1290u, "8tavia", new ParamAddress[2] { param183.Address, param184.Address }),
			new MetaParamItem(1295u, "Fuzzulator", new ParamAddress[4] { param198.Address, param199.Address, param200.Address, param201.Address }),
			new MetaParamItem(1296u, "Classic Fuzz", new ParamAddress[3] { param202.Address, param203.Address, param204.Address }),
			new MetaParamItem(1288u, "Fuzzy", new ParamAddress[2] { param193.Address, param194.Address }),
			new MetaParamItem(1284u, "Big MP", new ParamAddress[3] { param195.Address, param196.Address, param197.Address })
		}), base.Params);
		base.Params.AddParam(param209);
		Param param210 = new Param(new ParamAddress(ParamID.GateEnable, 12), "Gate Enable", converter);
		base.Params.AddParam(param210);
		Param param211 = new Param(new ParamAddress(ParamID.GateAttack_0_99, 12), "Gate Attack", paramConverter);
		base.Params.AddParam(param211);
		Param param212 = new Param(new ParamAddress(ParamID.GateThresh_0_99, 12), "Gate Threshold", paramConverter);
		base.Params.AddParam(param212);
		Param param213 = new Param(new ParamAddress(ParamID.GateSens_0_99, 12), "Gate Pluck Sens", paramConverter);
		base.Params.AddParam(param213);
		Param param214 = new Param(new ParamAddress(ParamID.GateRel_0_99, 12), "Gate Release", paramConverter);
		base.Params.AddParam(param214);
		Param param215 = new Param(new ParamAddress(ParamID.GateAttn_0_99, 12), "Gate Attenuation", paramConverter);
		base.Params.AddParam(param215);
		Param param216 = new MetaParam(new ParamAddress(ParamID.GateType_1, 12), "Gate Type", new ComplexParamConverter(new ComplexParamItem[2]
		{
			new MetaParamItem(768u, "Gate", new ParamAddress[4] { param212.Address, param211.Address, param214.Address, param215.Address }),
			new MetaParamItem(769u, "Swell", new ParamAddress[4] { param211.Address, param214.Address, param215.Address, param213.Address })
		}), base.Params);
		base.Params.AddParam(param216);
		Param param217 = new Param(new ParamAddress(ParamID.ThruLevel_0_99, 13), "Volume Pre FX", paramConverter, active: false);
		base.Params.AddParam(param217);
		Param param218 = new Param(new ParamAddress(ParamID.ThruLevel_0_99, 17), "Volume Post FX", paramConverter, active: false);
		base.Params.AddParam(param218);
		Param param219 = new Param(new ParamAddress(ParamID.ThruLevel_0_99, 18), "Preset Level", paramConverter, active: true);
		base.Params.AddParam(param219);
		Param param220 = new Param(new ParamAddress(ParamID.NullParam), "None", new TablePrmConverter(0u, new string[2] { "", "" }), active: false);
		base.Params.AddParam(param220);
		ParamConverter converter12 = new ValuePrmConverter(0u, 65535u);
		ParamConverter paramConverter2 = new ValuePrmConverter(0u, 0.05f, 0.99f, 0.01f, "F2", "", "Hz", "");
		ParamConverter paramConverter3 = new ValuePrmConverter(paramConverter2.RangeMax + 1, 1f, 10f, 0.1f, "F1", "", "Hz", "");
		ParamConverter[] converters2 = new ParamConverter[2] { paramConverter2, paramConverter3 };
		ModifierAssignParamConverter converter13 = new ModifierAssignParamConverter();
		ModifierAssignParamConverter converter14 = new ModifierAssignParamConverter();
		ModifierAssignParamConverter converter15 = new ModifierAssignParamConverter();
		Param param221 = new Param(new ParamAddress(ParamID.Lfo1Min_1, 22), "LFO1 Min", converter12);
		base.Params.AddParam(param221);
		Param param222 = new Param(new ParamAddress(ParamID.Lfo1Max_1, 22), "LFO1 Max", converter12);
		base.Params.AddParam(param222);
		ModifierAssignParam modifierAssignParam = new ModifierAssignParam(new ParamAddress(ParamID.Lfo1Assign_1, 22), "LFO1 Assign", converter13, param221, param222, base.Params);
		base.Params.AddParam(modifierAssignParam);
		Param param223 = new Param(new ParamAddress(ParamID.Lfo1Waveform_TSS, 22), "LFO1 Waveform", converter8);
		base.Params.AddParam(param223);
		Param param224 = new Param(new ParamAddress(ParamID.Lfo1Speed_05_10, 22), "LFO1 Speed", converters2);
		base.Params.AddParam(param224);
		Param param225 = new Param(new ParamAddress(ParamID.Lfo1Min_1, 23), "LFO2 Min", converter12);
		base.Params.AddParam(param225);
		Param param226 = new Param(new ParamAddress(ParamID.Lfo1Max_1, 23), "LFO2 Max", converter12);
		base.Params.AddParam(param226);
		ModifierAssignParam modifierAssignParam2 = new ModifierAssignParam(new ParamAddress(ParamID.Lfo1Assign_1, 23), "LFO2 Assign", converter14, param225, param226, base.Params);
		base.Params.AddParam(modifierAssignParam2);
		Param param227 = new Param(new ParamAddress(ParamID.Lfo1Waveform_TSS, 23), "LFO2 Waveform", converter8);
		base.Params.AddParam(param227);
		Param param228 = new Param(new ParamAddress(ParamID.Lfo1Speed_05_10, 23), "LFO2 Speed", converters2);
		base.Params.AddParam(param228);
		Param param229 = new Param(new ParamAddress(ParamID.Pedal1Min_1, 19), "Pedal Min 1", converter12);
		base.Params.AddParam(param229);
		Param param230 = new Param(new ParamAddress(ParamID.Pedal1Max_1, 19), "Pedal Max 1", converter12);
		base.Params.AddParam(param230);
		ModifierAssignParam modifierAssignParam3 = new ModifierAssignParam(new ParamAddress(ParamID.Pedal1Assign_1, 19), "Pedal Assign 1", converter15, param229, param230, base.Params);
		base.Params.AddParam(modifierAssignParam3);
		_userAssignParams = new ModifierAssignParam[3] { modifierAssignParam3, modifierAssignParam, modifierAssignParam2 };
		Param param231 = new Param(new ParamAddress(ParamID.Pedal1Min_1, 20), "Wah Min", paramConverter);
		base.Params.AddParam(param231);
		Param param232 = new Param(new ParamAddress(ParamID.Pedal1Max_1, 20), "Wah Min", paramConverter);
		base.Params.AddParam(param232);
		ModifierAssignParamConverter converter16 = new ModifierAssignParamConverter(new ComplexParamItem[1]
		{
			new ComplexParamItem(param31.Address.ToPackedUint(), param31.Name)
		});
		_vswitchPedalAssignParams = new ModifierAssignParam[1]
		{
			new ModifierAssignParam(new ParamAddress(ParamID.Pedal1Assign_1, 20), "V-Switch Pedal Assign", converter16, param231, param232, base.Params)
		};
		base.Params.AddParam(_vswitchPedalAssignParams[0]);
		Param param233 = new Param(new ParamAddress(ParamID.VswitchEnable, 21), "V-Switch Enable", converter);
		base.Params.AddParam(param233);
		Param param234 = new Param(new ParamAddress(ParamID.ControlSwitchMin_1, 21), "V-Switch Min", converter);
		base.Params.AddParam(param234);
		Param param235 = new Param(new ParamAddress(ParamID.ControlSwitchMax_1, 21), "V-Switch Max", converter);
		base.Params.AddParam(param235);
		ModifierAssignParamConverter converter17 = new ModifierAssignParamConverter(new ComplexParamItem[1]
		{
			new ComplexParamItem(param30.Address.ToPackedUint(), param30.Name)
		});
		_vswitchAssignParams = new ModifierAssignParam[1]
		{
			new ModifierAssignParam(new ParamAddress(ParamID.ControlSwitchAssign_1, 21), "V-Switch Assign", converter17, param234, param235, base.Params)
		};
		base.Params.AddParam(_vswitchAssignParams[0]);
		Param param236 = new Param(new ParamAddress(ParamID.ControlSwitchType_1, 21), "V-Switch Type", new TablePrmConverter(new string[2] { "Toggle", "Momentary" }));
		base.Params.AddParam(param236);
		Param param237 = new Param(new ParamAddress(ParamID.FxLibLvl_0_99, 26), "FxLiblvl", paramConverter);
		base.Params.AddParam(param237);
		Param param238 = new Param(new ParamAddress(ParamID.FxLibLvlMax_1, 26), "FxLibLvlMax1", paramConverter);
		base.Params.AddParam(param238);
		Param param239 = new Param(new ParamAddress(ParamID.FxLibLvlMax_2, 26), "FxLibLvlMax2", paramConverter);
		base.Params.AddParam(param239);
		Param param240 = new Param(new ParamAddress(ParamID.FxLibLvlMax_3, 26), "FxLibLvlMax3", paramConverter);
		base.Params.AddParam(param240);
		Param param241 = new ComplexParam(new ParamAddress(ParamID.ToneLib_0_29, 26), "Tone Lib Type", new ComplexParamConverter(new ComplexParamItem[31]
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
		base.Params.AddParam(param241);
		Param param242 = new ComplexParam(new ParamAddress(ParamID.FxLib_0_29, 26), "FX Lib Type", new ComplexParamConverter(new ComplexParamItem[31]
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
		base.Params.AddParam(param242);
	}

	public override ModifierAssignParam[] GetModifierAssignParams(ModifierGroupID groupID)
	{
		return groupID switch
		{
			ModifierGroupID.Common => _userAssignParams, 
			ModifierGroupID.VSwitchWahEnable => _vswitchAssignParams, 
			ModifierGroupID.VSwitchExpPedalWahPosition => _vswitchPedalAssignParams, 
			_ => throw new ArgumentException(string.Concat("Modifier group ID ", groupID, " is invalid")), 
		};
	}

	public override void SetPreConversionDefaults()
	{
		base.Params[new ParamAddress(ParamID.EQPresence_n12_12, 24)].RawValue = 12u;
		base.Params[new ParamAddress(ParamID.EQPresence_n12_12, 25)].RawValue = 12u;
		ParamAddress paramAddress = new ParamAddress(ParamID.ThruLevel_0_99, 13);
		base.Params[new ParamAddress(ParamID.Pedal1Assign_1, 19)].RawValue = paramAddress.ToPackedUint();
		base.Params[new ParamAddress(ParamID.Pedal1Max_1, 19)].RawValue = 99u;
		ParamAddress paramAddress2 = new ParamAddress(ParamID.WahEnable, 3);
		base.Params[new ParamAddress(ParamID.ControlSwitchAssign_1, 21)].RawValue = paramAddress2.ToPackedUint();
		base.Params[new ParamAddress(ParamID.ControlSwitchMax_1, 21)].RawValue = 1u;
	}
}
