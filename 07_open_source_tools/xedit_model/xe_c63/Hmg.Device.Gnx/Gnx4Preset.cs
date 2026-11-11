using System;
using Hmg.Device.Library;
using Hmg.Effect;
using Hmg.Parameter;

namespace Hmg.Device.Gnx;

public class Gnx4Preset : GenetxPreset
{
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

	public const byte ControlSwitchAPosition = 24;

	public const byte ControlSwitchBPosition = 25;

	public const byte ControlSwitchCPosition = 26;

	public new const int MaxNameLength = 10;

	public const int NumUserAmps = 9;

	public const int NumUserCabs = 9;

	private const int userAmpStartIndex = 27;

	private const int userCabStartIndex = 23;

	private ComplexParamConverter[] ampTypeConverters;

	private ComplexParamConverter[] cabTypeConverters;

	private ModifierAssignParam[] userAssignParams;

	private ModifierAssignParam vswitchAssignParam;

	private ModifierAssignParam vswitchPedalAssignParam;

	private Param chan1AmpTypeParam;

	private Param chan2AmpTypeParam;

	private Param chan1CabTypeParam;

	private Param chan2CabTypeParam;

	public Gnx4Preset()
		: this(null)
	{
	}

	public Gnx4Preset(Gnx4Device device)
		: base(250, 10, device)
	{
		ParamConverter converter = new TablePrmConverter(new string[2] { "Off", "On" });
		ParamConverter paramConverter = new ValuePrmConverter(0f, 99f, 1f);
		ParamConverter converter2 = new ValuePrmConverter(1f, 99f, 1f);
		ParamConverter[] converters = new ParamConverter[3]
		{
			new ValuePrmConverter(0u, 99f, 1f, -1f, "", "Left ", "", "L"),
			new TablePrmConverter(99u, new string[1] { "Center" }),
			new ValuePrmConverter(100u, 1f, 99f, 1f, "", "Right ", "", "R")
		};
		ParamConverter converter3 = new TablePrmConverter(new string[3] { "Triangle", "Sine", "Square" });
		ampTypeConverters = new ComplexParamConverter[2];
		cabTypeConverters = new ComplexParamConverter[2];
		LibNodeCollection libNodeCollection = null;
		LibNodeCollection libNodeCollection2 = null;
		if (device != null)
		{
			libNodeCollection = device.UserAmpModelBankNode.Nodes;
			libNodeCollection2 = device.UserCabModelBankNode.Nodes;
		}
		else
		{
			libNodeCollection = new LibNodeCollection();
			for (int i = 0; i < 9; i++)
			{
				libNodeCollection.Add(new GenetxModelLibNode("Unknown", 10));
			}
			libNodeCollection2 = new LibNodeCollection();
			for (int j = 0; j < 9; j++)
			{
				libNodeCollection2.Add(new GenetxModelLibNode("Unknown", 10));
			}
		}
		int index = 0;
		ComplexParamItem[] array = new ComplexParamItem[37]
		{
			new ComplexParamItem(269u, "Direct"),
			new ComplexParamItem(270u, "Blackface"),
			new ComplexParamItem(271u, "Boutique"),
			new ComplexParamItem(272u, "Rectified"),
			new ComplexParamItem(273u, "Hot Rod"),
			new ComplexParamItem(274u, "Tweed"),
			new ComplexParamItem(275u, "British Combo"),
			new ComplexParamItem(276u, "Clean Tube"),
			new ComplexParamItem(277u, "British Stack"),
			new ComplexParamItem(278u, "Crunch"),
			new ComplexParamItem(279u, "Hi Gain"),
			new ComplexParamItem(280u, "Blues"),
			new ComplexParamItem(281u, "Modern Gain"),
			new ComplexParamItem(282u, "Fuzz"),
			new ComplexParamItem(298u, "Bass Man"),
			new ComplexParamItem(283u, "HiWattage"),
			new ComplexParamItem(284u, "Acoustic"),
			new ComplexParamItem(285u, "Rock Bass"),
			new ComplexParamItem(286u, "Modern Bass"),
			new ComplexParamItem(287u, "British Bass"),
			new ComplexParamItem(299u, "Solar"),
			new ComplexParamItem(300u, "Vintage"),
			new ComplexParamItem(301u, "Bomber"),
			new ComplexParamItem(302u, "Basic"),
			new ComplexParamItem(303u, "Dual Show"),
			new ComplexParamItem(304u, "BoogiMan"),
			new ComplexParamItem(305u, "Hartkey"),
			new ComplexParamItem(288u, MakeUserModelText(index, libNodeCollection[index++].Name)),
			new ComplexParamItem(289u, MakeUserModelText(index, libNodeCollection[index++].Name)),
			new ComplexParamItem(290u, MakeUserModelText(index, libNodeCollection[index++].Name)),
			new ComplexParamItem(291u, MakeUserModelText(index, libNodeCollection[index++].Name)),
			new ComplexParamItem(292u, MakeUserModelText(index, libNodeCollection[index++].Name)),
			new ComplexParamItem(293u, MakeUserModelText(index, libNodeCollection[index++].Name)),
			new ComplexParamItem(294u, MakeUserModelText(index, libNodeCollection[index++].Name)),
			new ComplexParamItem(295u, MakeUserModelText(index, libNodeCollection[index++].Name)),
			new ComplexParamItem(296u, MakeUserModelText(index, libNodeCollection[index++].Name)),
			new ComplexParamItem(297u, "Custom")
		};
		ampTypeConverters[0] = new ComplexParamConverter(array);
		ComplexParamItem[] items = (ComplexParamItem[])array.Clone();
		ampTypeConverters[1] = new ComplexParamConverter(items);
		ampTypeConverters[1].Items[ampTypeConverters[1].Items.Count - 1] = new ComplexParamItem(297u, "Custom");
		index = 0;
		ComplexParamItem[] array2 = new ComplexParamItem[33]
		{
			new ComplexParamItem(537u, "Direct"),
			new ComplexParamItem(538u, "American 2x12"),
			new ComplexParamItem(539u, "British 4x12"),
			new ComplexParamItem(540u, "Vintage 4x12"),
			new ComplexParamItem(541u, "British 2x12"),
			new ComplexParamItem(542u, "Tweed 1x12"),
			new ComplexParamItem(543u, "Blonde 2x12"),
			new ComplexParamItem(544u, "Fane 4x12"),
			new ComplexParamItem(545u, "Greenback 4x12"),
			new ComplexParamItem(546u, "Boutique 4x12"),
			new ComplexParamItem(547u, "American 4x10"),
			new ComplexParamItem(548u, "'65 1x12"),
			new ComplexParamItem(549u, "Jazz 1x15"),
			new ComplexParamItem(550u, "Bass 1x15"),
			new ComplexParamItem(551u, "Bass 4x10"),
			new ComplexParamItem(552u, "Bass 2x15"),
			new ComplexParamItem(563u, "Folded 1x18"),
			new ComplexParamItem(564u, "Hartkey 1x15"),
			new ComplexParamItem(565u, "Basic 15 + Horn"),
			new ComplexParamItem(566u, "Vintage 8x10"),
			new ComplexParamItem(567u, "Ash 4x10"),
			new ComplexParamItem(568u, "Goliath 4x10"),
			new ComplexParamItem(569u, "Hartkey 4x10"),
			new ComplexParamItem(553u, MakeUserModelText(index, libNodeCollection2[index++].Name)),
			new ComplexParamItem(554u, MakeUserModelText(index, libNodeCollection2[index++].Name)),
			new ComplexParamItem(555u, MakeUserModelText(index, libNodeCollection2[index++].Name)),
			new ComplexParamItem(556u, MakeUserModelText(index, libNodeCollection2[index++].Name)),
			new ComplexParamItem(557u, MakeUserModelText(index, libNodeCollection2[index++].Name)),
			new ComplexParamItem(558u, MakeUserModelText(index, libNodeCollection2[index++].Name)),
			new ComplexParamItem(559u, MakeUserModelText(index, libNodeCollection2[index++].Name)),
			new ComplexParamItem(560u, MakeUserModelText(index, libNodeCollection2[index++].Name)),
			new ComplexParamItem(561u, MakeUserModelText(index, libNodeCollection2[index++].Name)),
			new ComplexParamItem(562u, "Custom")
		};
		cabTypeConverters[0] = new ComplexParamConverter(array2);
		ComplexParamItem[] items2 = (ComplexParamItem[])array2.Clone();
		cabTypeConverters[1] = new ComplexParamConverter(items2);
		cabTypeConverters[1].Items[cabTypeConverters[1].Items.Count - 1] = new ComplexParamItem(562u, "Custom");
		ParamConverter converter4 = new ValuePrmConverter(-12f, 12f, 1f, "dB");
		ParamConverter converter5 = new ValuePrmConverter(50f, 300f, 1f, "Hz");
		ValuePrmConverter valuePrmConverter = new ValuePrmConverter(300f, 999f, 1f, "Hz");
		ValuePrmConverter valuePrmConverter2 = new ValuePrmConverter(valuePrmConverter.RangeMax + 1, 1f, 5f, 0.001f, "F3", "", "kHz", "k");
		ValuePrmConverter[] converters2 = new ValuePrmConverter[2] { valuePrmConverter, valuePrmConverter2 };
		ValuePrmConverter valuePrmConverter3 = new ValuePrmConverter(500f, 999f, 1f, "Hz");
		ValuePrmConverter valuePrmConverter4 = new ValuePrmConverter(valuePrmConverter3.RangeMax + 1, 1f, 8f, 0.001f, "F3", "", "kHz", "k");
		ValuePrmConverter[] converters3 = new ValuePrmConverter[2] { valuePrmConverter3, valuePrmConverter4 };
		ValuePrmConverter converter6 = new ValuePrmConverter(0u, -12f, 12f, 0.5f, "F1", "", " semitones", "");
		Param param = new Param(new ParamAddress(ParamID.PickupEnable, 2), "Pickup Enable", converter);
		base.Params.AddParam(param);
		Param param2 = new ComplexParam(new ParamAddress(ParamID.PickupType_1, 2), "Pickup Type", new ComplexParamConverter(new ComplexParamItem[2]
		{
			new ComplexParamItem(65u, "SC->Hum"),
			new ComplexParamItem(66u, "Hum->SC")
		}));
		base.Params.AddParam(param2);
		Param param3 = new Param(new ParamAddress(ParamID.WahEnable, 3), "Wah Enable", converter);
		base.Params.AddParam(param3);
		Param param4 = new ComplexParam(new ParamAddress(ParamID.WahType_1, 3), "Wah Type", new ComplexParamConverter(new ComplexParamItem[3]
		{
			new ComplexParamItem(129u, "Cry"),
			new ComplexParamItem(130u, "Boutique"),
			new ComplexParamItem(131u, "Full-range")
		}));
		base.Params.AddParam(param4);
		Param param5 = new Param(new ParamAddress(ParamID.WahPosition_0_99, 3), "Wah Position", paramConverter);
		base.Params.AddParam(param5);
		Param param6 = new Param(new ParamAddress(ParamID.CompEnable, 4), "Compressor Enable", converter);
		base.Params.AddParam(param6);
		Param param7 = new Param(new ParamAddress(ParamID.CompAttack_1, 4), "Compressor Attack", new TablePrmConverter(new string[3] { "Fast", "Medium", "Slow" }));
		base.Params.AddParam(param7);
		Param param8 = new Param(new ParamAddress(ParamID.CompRatio_1, 4), "Compressor Ratio", new TablePrmConverter(new string[12]
		{
			"1.2:1", "1.5:1", "1.8:1", "2.0:1", "2.5:1", "3:1", "4:1", "5:1", "8:1", "10:1",
			"20:1", "Inf:1"
		}));
		base.Params.AddParam(param8);
		Param param9 = new Param(new ParamAddress(ParamID.CompThresh_0_99, 4), "Compressor Threshold", paramConverter);
		base.Params.AddParam(param9);
		Param param10 = new Param(new ParamAddress(ParamID.CompGain_0_20, 4), "Compressor Gain", new ValuePrmConverter(0f, 20f, 1f, "dB"));
		base.Params.AddParam(param10);
		Param param11 = new Param(new ParamAddress(ParamID.ModPitchEnable, 5), "Wham/IPS/Mod Enable", converter);
		base.Params.AddParam(param11);
		Param param12 = new Param(new ParamAddress(ParamID.WhamAmount_2, 5), "Whammy Amount", new TablePrmConverter(new string[16]
		{
			"1 Octave Up", "2 Octaves Up", "2nd Down", "Reverse 2nd", "4th Down", "1 Octave Down", "2 Octaves Down", "Dive Bomb", "Min 3rd->Maj 3rd", "2nd-Maj 3rd",
			"3rd-4th", "4th-5th", "5th-Octave", "H Octave Up", "H Octave Down", "Octave Up->Down"
		}));
		base.Params.AddParam(param12);
		Param param13 = new Param(new ParamAddress(ParamID.WhamPedal_0_99, 5), "Whammy Pedal", paramConverter);
		base.Params.AddParam(param13);
		Param param14 = new Param(new ParamAddress(ParamID.WhamMix_0_99, 5), "Whammy Mix", paramConverter);
		base.Params.AddParam(param14);
		Param param15 = new Param(new ParamAddress(ParamID.IPSShiftAmount_1, 5), "IPS Amount", new TablePrmConverter(new string[14]
		{
			"Octave Down", "7th Down", "6th Down", "5th Down", "4th Down", "3rd Down", "2nd Down", "2nd Up", "3rd Up", "4th Up",
			"5th Up", "6th Up", "7th Up", "Octave Up"
		}));
		base.Params.AddParam(param15);
		Param param16 = new Param(new ParamAddress(ParamID.IPSScale_1, 5), "IPS Scale", new TablePrmConverter(new string[6] { "Major", "Minor", "Dorian", "Mixolydian", "Lydian", "Harm Minor" }));
		base.Params.AddParam(param16);
		Param param17 = new Param(new ParamAddress(ParamID.IPSKey_1, 5), "IPS Key", new TablePrmConverter(new string[12]
		{
			"E", " F", "Gb", " G", "Ab", " A", "Bb", " B", " C", "Db",
			" D", "Eb"
		}));
		base.Params.AddParam(param17);
		Param param18 = new Param(new ParamAddress(ParamID.IPSLevel_0_99, 5), "IPS Level", paramConverter);
		base.Params.AddParam(param18);
		Param param19 = new Param(new ParamAddress(ParamID.DetuneAmount_n24_24_x2, 5), "Detune Amount", new ValuePrmConverter(-24f, 24f, 2f, " cents"));
		base.Params.AddParam(param19);
		Param param20 = new Param(new ParamAddress(ParamID.DetuneLevel_0_99, 5), "Detune Level", paramConverter);
		base.Params.AddParam(param20);
		Param param21 = new Param(new ParamAddress(ParamID.PitchAmount_n24_24, 5), "Pitch Shift Amount", new ValuePrmConverter(-24f, 24f, 1f, " semitones"));
		base.Params.AddParam(param21);
		Param param22 = new Param(new ParamAddress(ParamID.PitchLevel_0_99, 5), "Pitch Shift Level", paramConverter);
		base.Params.AddParam(param22);
		Param param23 = new Param(new ParamAddress(ParamID.TalkerMicLevel_0_99, 5), "Talker Mic Level", paramConverter);
		base.Params.AddParam(param23);
		Param param24 = new MetaParam(new ParamAddress(ParamID.ModPitchType_1, 5), "Wham/IPS/Mod Type", new ComplexParamConverter(new ComplexParamItem[9]
		{
			new MetaParamItem(1344u, "Whammy", new ParamAddress[3] { param12.Address, param13.Address, param14.Address }),
			new MetaParamItem(1345u, "IPS", new ParamAddress[4] { param15.Address, param16.Address, param17.Address, param18.Address }),
			new MetaParamItem(1346u, "Detune", new ParamAddress[2] { param19.Address, param20.Address }),
			new MetaParamItem(1347u, "Pitch Shift", new ParamAddress[2] { param21.Address, param22.Address }),
			new MetaParamItem(1348u, "Talker 1", new ParamAddress[1] { param23.Address }),
			new MetaParamItem(1349u, "Talker 2", new ParamAddress[1] { param23.Address }),
			new MetaParamItem(1350u, "Talker 3", new ParamAddress[1] { param23.Address }),
			new MetaParamItem(1351u, "Talker 4", new ParamAddress[1] { param23.Address }),
			new MetaParamItem(1352u, "Talker 5", new ParamAddress[1] { param23.Address })
		}), base.Params);
		base.Params.AddParam(param24);
		Param param25 = new Param(new ParamAddress(ParamID.StompEnable, 6), "Stompbox Enable", converter);
		base.Params.AddParam(param25);
		Param param26 = new Param(new ParamAddress(ParamID.StompScreamerDrive_0_99, 6), "Stompbox Drive", paramConverter);
		base.Params.AddParam(param26);
		Param param27 = new Param(new ParamAddress(ParamID.StompScreamerTone_0_99, 6), "Stompbox Tone", paramConverter);
		base.Params.AddParam(param27);
		Param param28 = new Param(new ParamAddress(ParamID.StompScreamerLevel_0_99, 6), "Stompbox Level", paramConverter);
		base.Params.AddParam(param28);
		Param param29 = new Param(new ParamAddress(ParamID.StompRodentDist_0_99, 6), "Stompbox Distortion", paramConverter);
		base.Params.AddParam(param29);
		Param param30 = new Param(new ParamAddress(ParamID.StompRodentFilter_0_99, 6), "Stompbox Filter", paramConverter);
		base.Params.AddParam(param30);
		Param param31 = new Param(new ParamAddress(ParamID.StompRodentVolume_0_99, 6), "Stompbox Volume", paramConverter);
		base.Params.AddParam(param31);
		Param param32 = new Param(new ParamAddress(ParamID.StompDSDist_0_99, 6), "Stompbox Distortion", paramConverter);
		base.Params.AddParam(param32);
		Param param33 = new Param(new ParamAddress(ParamID.StompDSTone_0_99, 6), "Stompbox Tone", paramConverter);
		base.Params.AddParam(param33);
		Param param34 = new Param(new ParamAddress(ParamID.StompDSLevel_0_99, 6), "Stompbox Level", paramConverter);
		base.Params.AddParam(param34);
		Param param35 = new Param(new ParamAddress(ParamID.StompDOD250Gain_0_99, 6), "Stompbox Gain", paramConverter);
		base.Params.AddParam(param35);
		Param param36 = new Param(new ParamAddress(ParamID.StompDOD250Level_0_99, 6), "Stompbox Level", paramConverter);
		base.Params.AddParam(param36);
		Param param37 = new Param(new ParamAddress(ParamID.StompBigMPSustain_0_99, 6), "Stompbox Sustain", paramConverter);
		base.Params.AddParam(param37);
		Param param38 = new Param(new ParamAddress(ParamID.StompBigMPTone_0_99, 6), "Stompbox Tone", paramConverter);
		base.Params.AddParam(param38);
		Param param39 = new Param(new ParamAddress(ParamID.StompBigMPVolume_0_99, 6), "Stompbox Volume", paramConverter);
		base.Params.AddParam(param39);
		Param param40 = new Param(new ParamAddress(ParamID.StompGuyDrive_0_99, 6), "Stompbox Drive", paramConverter);
		base.Params.AddParam(param40);
		Param param41 = new Param(new ParamAddress(ParamID.StompGuyLevel_0_99, 6), "Stompbox Level", paramConverter);
		base.Params.AddParam(param41);
		Param param42 = new Param(new ParamAddress(ParamID.StompSparkleGain_0_99, 6), "Stompbox Gain", paramConverter);
		base.Params.AddParam(param42);
		Param param43 = new Param(new ParamAddress(ParamID.StompSparkleTone_0_99, 6), "Stompbox Tone", paramConverter);
		base.Params.AddParam(param43);
		Param param44 = new Param(new ParamAddress(ParamID.StompSparkleClean_0_99, 6), "Stompbox Clean", paramConverter);
		base.Params.AddParam(param44);
		Param param45 = new Param(new ParamAddress(ParamID.StompSparkleVolume_0_99, 6), "Stompbox Volume", paramConverter);
		base.Params.AddParam(param45);
		Param param46 = new Param(new ParamAddress(ParamID.StompGrungeGain_0_99, 6), "Stompbox Gain", paramConverter);
		base.Params.AddParam(param46);
		Param param47 = new Param(new ParamAddress(ParamID.StompGrungeButt_0_99, 6), "Stompbox Butt", paramConverter);
		base.Params.AddParam(param47);
		Param param48 = new Param(new ParamAddress(ParamID.StompGrungeFace_0_99, 6), "Stompbox Face", paramConverter);
		base.Params.AddParam(param48);
		Param param49 = new Param(new ParamAddress(ParamID.StompGrungeLoud_0_99, 6), "Stompbox Loud", paramConverter);
		base.Params.AddParam(param49);
		Param param50 = new Param(new ParamAddress(ParamID.StompFuzzFuzz_0_99, 6), "Stompbox Fuzz", paramConverter);
		base.Params.AddParam(param50);
		Param param51 = new Param(new ParamAddress(ParamID.StompFuzzVolume_0_99, 6), "Stompbox Volume", paramConverter);
		base.Params.AddParam(param51);
		Param param52 = new Param(new ParamAddress(ParamID.StompZoneDist_0_99, 6), "Stompbox Distortion", paramConverter);
		base.Params.AddParam(param52);
		Param param53 = new Param(new ParamAddress(ParamID.StompZoneMidFreq_0_99, 6), "Stompbox Mid Freq", paramConverter);
		base.Params.AddParam(param53);
		Param param54 = new Param(new ParamAddress(ParamID.StompZoneMidLevel_0_99, 6), "Stompbox Mid Level", paramConverter);
		base.Params.AddParam(param54);
		Param param55 = new Param(new ParamAddress(ParamID.StompZoneLo_0_99, 6), "Stompbox Low", paramConverter);
		base.Params.AddParam(param55);
		Param param56 = new Param(new ParamAddress(ParamID.StompZoneHi_0_99, 6), "Stompbox High", paramConverter);
		base.Params.AddParam(param56);
		Param param57 = new Param(new ParamAddress(ParamID.StompZoneLevel_0_99, 6), "Stompbox Level", paramConverter);
		base.Params.AddParam(param57);
		Param param58 = new MetaParam(new ParamAddress(ParamID.StompType_1, 6), "Stompbox Type", new ComplexParamConverter(new ComplexParamItem[10]
		{
			new MetaParamItem(1280u, "Screamer", new ParamAddress[3] { param26.Address, param27.Address, param28.Address }),
			new MetaParamItem(1281u, "Rodent", new ParamAddress[3] { param29.Address, param30.Address, param31.Address }),
			new MetaParamItem(1282u, "DS Dist", new ParamAddress[3] { param32.Address, param33.Address, param34.Address }),
			new MetaParamItem(1283u, "DOD 250", new ParamAddress[2] { param35.Address, param36.Address }),
			new MetaParamItem(1284u, "Big MP", new ParamAddress[3] { param37.Address, param38.Address, param39.Address }),
			new MetaParamItem(1285u, "Guy OD", new ParamAddress[2] { param40.Address, param41.Address }),
			new MetaParamItem(1286u, "SparkDrive", new ParamAddress[4] { param42.Address, param43.Address, param44.Address, param45.Address }),
			new MetaParamItem(1287u, "Grunge", new ParamAddress[4] { param46.Address, param47.Address, param48.Address, param49.Address }),
			new MetaParamItem(1288u, "Fuzzy", new ParamAddress[2] { param50.Address, param51.Address }),
			new MetaParamItem(1289u, "Zone", new ParamAddress[6] { param52.Address, param53.Address, param54.Address, param55.Address, param56.Address, param57.Address })
		}), base.Params);
		base.Params.AddParam(param58);
		Param param59 = new Param(new ParamAddress(ParamID.AmpChannel_12W, 7), "Amp Channel", new TablePrmConverter(new string[3] { "1", "2", "Warped" }));
		base.Params.AddParam(param59);
		Param param60 = new Param(new ParamAddress(ParamID.AmpChannelWarp_1_99, 7), "Warp", converter2);
		base.Params.AddParam(param60);
		Param param61 = new Param(new ParamAddress(ParamID.AmpChannelAmpWarp_1_99, 7), "Amp Warp", converter2);
		base.Params.AddParam(param61);
		Param param62 = new Param(new ParamAddress(ParamID.AmpChannelCabWarp_1_99, 7), "Cabinet Warp", converter2);
		base.Params.AddParam(param62);
		Param param63 = new Param(new ParamAddress(ParamID.AmpChannelFootswitchMode_1, 7), "Channel FS Mode", new TablePrmConverter(new string[4] { "Chan 1->Chan 2", "Chan 1->Warped", "Chan 2->Warped", "Ch1->Ch2->Warped" }));
		base.Params.AddParam(param63);
		chan1AmpTypeParam = new ComplexParam(new ParamAddress(ParamID.AmpType_1, 8), "Chan. 1 Amp Type", ampTypeConverters[0]);
		base.Params.AddParam(chan1AmpTypeParam);
		Param param64 = new Param(new ParamAddress(ParamID.AmpGain_0_99, 8), "Chan. 1 Amp Gain", paramConverter);
		base.Params.AddParam(param64);
		Param param65 = new Param(new ParamAddress(ParamID.AmpEqEnable, 8), "Chan. 1 EQ Enable", converter);
		base.Params.AddParam(param65);
		Param param66 = new Param(new ParamAddress(ParamID.AmpBassFreq_50h_300h, 8), "Chan. 1 Bass Freq.", converter5);
		base.Params.AddParam(param66);
		Param param67 = new Param(new ParamAddress(ParamID.AmpBassLevel_n12_12, 8), "Chan. 1 Bass Level", converter4);
		base.Params.AddParam(param67);
		Param param68 = new Param(new ParamAddress(ParamID.AmpMidFreq_300h_5k, 8), "Chan. 1 Mid Freq.", converters2);
		base.Params.AddParam(param68);
		Param param69 = new Param(new ParamAddress(ParamID.AmpMidLevel_n12_12, 8), "Chan. 1 Mid Level", converter4);
		base.Params.AddParam(param69);
		Param param70 = new Param(new ParamAddress(ParamID.AmpTrebleLevel_n12_12, 8), "Chan. 1 Treble Level", converter4);
		base.Params.AddParam(param70);
		Param param71 = new Param(new ParamAddress(ParamID.AmpTrebleFreq_500h_8k, 8), "Chan. 1 Treble Freq.", converters3);
		base.Params.AddParam(param71);
		Param param72 = new Param(new ParamAddress(ParamID.AmpPresenceLevel_n12_12, 8), "Chan. 1 Presence", converter4);
		base.Params.AddParam(param72);
		Param param73 = new Param(new ParamAddress(ParamID.AmpLevel_0_99, 8), "Chan. 1 Amp Level", paramConverter);
		base.Params.AddParam(param73);
		chan1CabTypeParam = new ComplexParam(new ParamAddress(ParamID.CabType_1, 9), "Chan. 1 Cab Type", cabTypeConverters[0]);
		base.Params.AddParam(chan1CabTypeParam);
		Param param74 = new Param(new ParamAddress(ParamID.CabTuning_n12_12, 9), "Chan. 1 Cab Tuning", converter6);
		base.Params.AddParam(param74);
		chan2AmpTypeParam = new ComplexParam(new ParamAddress(ParamID.AmpType_1, 10), "Chan. 2 Amp Type", ampTypeConverters[1]);
		base.Params.AddParam(chan2AmpTypeParam);
		Param param75 = new Param(new ParamAddress(ParamID.AmpGain_0_99, 10), "Chan. 2 Amp Gain", paramConverter);
		base.Params.AddParam(param75);
		Param param76 = new Param(new ParamAddress(ParamID.AmpEqEnable, 10), "Chan. 2 EQ Enable", converter);
		base.Params.AddParam(param76);
		Param param77 = new Param(new ParamAddress(ParamID.AmpBassFreq_50h_300h, 10), "Chan. 2 Bass Freq.", converter5);
		base.Params.AddParam(param77);
		Param param78 = new Param(new ParamAddress(ParamID.AmpBassLevel_n12_12, 10), "Chan. 2 Bass Level", converter4);
		base.Params.AddParam(param78);
		Param param79 = new Param(new ParamAddress(ParamID.AmpMidFreq_300h_5k, 10), "Chan. 2 Mid Freq.", converters2);
		base.Params.AddParam(param79);
		Param param80 = new Param(new ParamAddress(ParamID.AmpMidLevel_n12_12, 10), "Chan. 2 Mid Level", converter4);
		base.Params.AddParam(param80);
		Param param81 = new Param(new ParamAddress(ParamID.AmpTrebleLevel_n12_12, 10), "Chan. 2 Treble Level", converter4);
		base.Params.AddParam(param81);
		Param param82 = new Param(new ParamAddress(ParamID.AmpTrebleFreq_500h_8k, 10), "Chan. 2 Treble Freq.", converters3);
		base.Params.AddParam(param82);
		Param param83 = new Param(new ParamAddress(ParamID.AmpPresenceLevel_n12_12, 10), "Chan. 2 Presence", converter4);
		base.Params.AddParam(param83);
		Param param84 = new Param(new ParamAddress(ParamID.AmpLevel_0_99, 10), "Chan. 2 Amp Level", paramConverter);
		base.Params.AddParam(param84);
		chan2CabTypeParam = new ComplexParam(new ParamAddress(ParamID.CabType_1, 11), "Chan. 2 Cab Type", cabTypeConverters[1]);
		base.Params.AddParam(chan2CabTypeParam);
		Param param85 = new Param(new ParamAddress(ParamID.CabTuning_n12_12, 11), "Chan. 2 Cab Tuning", converter6);
		base.Params.AddParam(param85);
		Param param86 = new Param(new ParamAddress(ParamID.GateEnable, 12), "Gate Enable", converter);
		base.Params.AddParam(param86);
		Param param87 = new Param(new ParamAddress(ParamID.GateAttack_0_9, 12), "Gate Attack", new ValuePrmConverter(0u, 9u));
		base.Params.AddParam(param87);
		Param param88 = new Param(new ParamAddress(ParamID.GateThresh_0_99, 12), "Gate Threshold", paramConverter);
		base.Params.AddParam(param88);
		Param param89 = new Param(new ParamAddress(ParamID.GateSens_0_99, 12), "Gate Pluck Sens.", paramConverter);
		base.Params.AddParam(param89);
		Param param90 = new MetaParam(new ParamAddress(ParamID.GateType_1, 12), "Gate Type", new ComplexParamConverter(new ComplexParamItem[2]
		{
			new MetaParamItem(768u, "Silencer", new ParamAddress[2] { param87.Address, param88.Address }),
			new MetaParamItem(769u, "Pluck", new ParamAddress[3] { param87.Address, param88.Address, param89.Address })
		}), base.Params);
		base.Params.AddParam(param90);
		Param param91 = new Param(new ParamAddress(ParamID.ModPitchEnable, 14), "Mod Enable", converter);
		base.Params.AddParam(param91);
		Param param92 = new Param(new ParamAddress(ParamID.ChorusSpeed_0_99, 14), "Chorus Speed", paramConverter);
		base.Params.AddParam(param92);
		Param param93 = new Param(new ParamAddress(ParamID.ChorusDelay_1_20, 14), "Chorus Predelay", new ValuePrmConverter(1f, 20f, 1f, "ms"));
		base.Params.AddParam(param93);
		Param param94 = new Param(new ParamAddress(ParamID.ChorusDepth_0_99, 14), "Chorus Depth", paramConverter);
		base.Params.AddParam(param94);
		Param param95 = new Param(new ParamAddress(ParamID.ChorusWaveform_TSS, 14), "Chorus Waveform", converter3);
		base.Params.AddParam(param95);
		Param param96 = new Param(new ParamAddress(ParamID.ChorusBalance_n99_99, 14), "Chorus Balance", converters);
		base.Params.AddParam(param96);
		Param param97 = new Param(new ParamAddress(ParamID.ChorusLevel_0_99, 14), "Chorus Level", paramConverter);
		base.Params.AddParam(param97);
		Param param98 = new Param(new ParamAddress(ParamID.FlangerMixDeprecated_0_99, 14), "Flanger Speed", paramConverter);
		base.Params.AddParam(param98);
		Param param99 = new Param(new ParamAddress(ParamID.FlangerDepth_0_99, 14), "Flanger Depth", paramConverter);
		base.Params.AddParam(param99);
		Param param100 = new Param(new ParamAddress(ParamID.FlangerRegen_0_99, 14), "Flanger Regen", paramConverter);
		base.Params.AddParam(param100);
		Param param101 = new Param(new ParamAddress(ParamID.FlangerWaveform_TSS, 14), "Flanger Waveform", converter3);
		base.Params.AddParam(param101);
		Param param102 = new Param(new ParamAddress(ParamID.FlangerBalance_n99_99, 14), "Flanger Balance", converters);
		base.Params.AddParam(param102);
		Param param103 = new Param(new ParamAddress(ParamID.FlangerMix_0_99, 14), "Flanger Mix", paramConverter);
		base.Params.AddParam(param103);
		Param param104 = new Param(new ParamAddress(ParamID.PhaserSpeed_1_99, 14), "Phaser Speed", paramConverter);
		base.Params.AddParam(param104);
		Param param105 = new Param(new ParamAddress(ParamID.PhaserDepth_1_99, 14), "Phaser Depth", paramConverter);
		base.Params.AddParam(param105);
		Param param106 = new Param(new ParamAddress(ParamID.PhaserRegen_0_99, 14), "Phaser Regen", paramConverter);
		base.Params.AddParam(param106);
		Param param107 = new Param(new ParamAddress(ParamID.PhaserWaveform_TSS, 14), "Phaser Waveform", converter3);
		base.Params.AddParam(param107);
		Param param108 = new Param(new ParamAddress(ParamID.PhaserBalance_n99_99, 14), "Phaser Balance", converters);
		base.Params.AddParam(param108);
		Param param109 = new Param(new ParamAddress(ParamID.PhaserLevel_0_99, 14), "Phaser Level", paramConverter);
		base.Params.AddParam(param109);
		Param param110 = new Param(new ParamAddress(ParamID.TrigFlangerSpeed_0_99, 14), "Trig Flanger Speed", paramConverter);
		base.Params.AddParam(param110);
		Param param111 = new Param(new ParamAddress(ParamID.TrigFlangerSens_0_99, 14), "Trig Flanger Sens.", paramConverter);
		base.Params.AddParam(param111);
		Param param112 = new Param(new ParamAddress(ParamID.TrigFlangerLfoStart_0_99, 14), "Trig Flanger LFO Start", paramConverter);
		base.Params.AddParam(param112);
		Param param113 = new Param(new ParamAddress(ParamID.TrigFlangerMix_0_99, 14), "Trig Flanger Mix", paramConverter);
		base.Params.AddParam(param113);
		Param param114 = new Param(new ParamAddress(ParamID.TrigPhaserSpeed_0_99, 14), "Trig Phaser Speed", paramConverter);
		base.Params.AddParam(param114);
		Param param115 = new Param(new ParamAddress(ParamID.TrigPhaserSens_0_99, 14), "Trig Phaser Sens.", paramConverter);
		base.Params.AddParam(param115);
		Param param116 = new Param(new ParamAddress(ParamID.TrigPhaserLfoStart_0_99, 14), "Trig Phaser LFO Start", paramConverter);
		base.Params.AddParam(param116);
		Param param117 = new Param(new ParamAddress(ParamID.TrigPhaserMix_0_99, 14), "Trig Phaser Mix", paramConverter);
		base.Params.AddParam(param117);
		Param param118 = new Param(new ParamAddress(ParamID.TremSpeed_0_99, 14), "Tremolo Speed", paramConverter);
		base.Params.AddParam(param118);
		Param param119 = new Param(new ParamAddress(ParamID.TremDepth_0_99, 14), "Tremolo Depth", paramConverter);
		base.Params.AddParam(param119);
		Param param120 = new Param(new ParamAddress(ParamID.TremWaveform_TSS, 14), "Tremolo Waveform", converter3);
		base.Params.AddParam(param120);
		Param param121 = new Param(new ParamAddress(ParamID.PannerSpeed_0_99, 14), "Panner Speed", paramConverter);
		base.Params.AddParam(param121);
		Param param122 = new Param(new ParamAddress(ParamID.PannerDepth_0_99, 14), "Panner Depth", paramConverter);
		base.Params.AddParam(param122);
		Param param123 = new Param(new ParamAddress(ParamID.PannerWaveform_TSS, 14), "Panner Waveform", converter3);
		base.Params.AddParam(param123);
		Param param124 = new Param(new ParamAddress(ParamID.VibSpeed_0_99, 14), "Vibrato Speed", paramConverter);
		base.Params.AddParam(param124);
		Param param125 = new Param(new ParamAddress(ParamID.VibDepth_0_99, 14), "Vibrato Depth", paramConverter);
		base.Params.AddParam(param125);
		Param param126 = new Param(new ParamAddress(ParamID.VibWaveform_TSS, 14), "Vibrato Waveform", converter3);
		base.Params.AddParam(param126);
		Param param127 = new Param(new ParamAddress(ParamID.RotarySpeed_0_99, 14), "Rotary Speed", paramConverter);
		base.Params.AddParam(param127);
		Param param128 = new Param(new ParamAddress(ParamID.RotaryDepth_0_99, 14), "Rotary Depth", paramConverter);
		base.Params.AddParam(param128);
		Param param129 = new Param(new ParamAddress(ParamID.RotaryDoppler_0_99, 14), "Rotary Doppler", paramConverter);
		base.Params.AddParam(param129);
		ValuePrmConverter valuePrmConverter5 = new ValuePrmConverter(200f, 990f, 10f, "Hz");
		ValuePrmConverter valuePrmConverter6 = new ValuePrmConverter(valuePrmConverter5.RangeMax + 1, 1f, 1.5f, 0.01f, "F2", "", "kHz", "");
		Param param130 = new Param(new ParamAddress(ParamID.RotaryXoverFreq_200_1500, 14), "Rotary X-Over", new ValuePrmConverter[2] { valuePrmConverter5, valuePrmConverter6 });
		base.Params.AddParam(param130);
		Param param131 = new Param(new ParamAddress(ParamID.RotaryBalance_n99_99, 14), "Rotary Balance", converters);
		base.Params.AddParam(param131);
		Param param132 = new Param(new ParamAddress(ParamID.RotaryMix_0_99, 14), "Rotary Mix", paramConverter);
		base.Params.AddParam(param132);
		Param param133 = new Param(new ParamAddress(ParamID.AutoYaSpeed_0_99, 14), "AutoYa Speed", paramConverter);
		base.Params.AddParam(param133);
		Param param134 = new Param(new ParamAddress(ParamID.AutoYaDepth_0_99, 14), "AutoYa Depth", paramConverter);
		base.Params.AddParam(param134);
		Param param135 = new Param(new ParamAddress(ParamID.AutoYaRange_1_50, 14), "AutoYa Range", new ValuePrmConverter(1f, 50f, 1f));
		base.Params.AddParam(param135);
		Param param136 = new Param(new ParamAddress(ParamID.AutoYaBalance_n99_99, 14), "AutoYa Balance", converters);
		base.Params.AddParam(param136);
		Param param137 = new Param(new ParamAddress(ParamID.AutoYaMix_0_99, 14), "AutoYa Mix", paramConverter);
		base.Params.AddParam(param137);
		Param param138 = new Param(new ParamAddress(ParamID.YaYaPedal_0_99, 14), "YaYa Pedal", paramConverter);
		base.Params.AddParam(param138);
		Param param139 = new Param(new ParamAddress(ParamID.YaYaDepth_0_99, 14), "YaYa Depth", paramConverter);
		base.Params.AddParam(param139);
		Param param140 = new Param(new ParamAddress(ParamID.YaYaRange_1_50, 14), "YaYa Range", new ValuePrmConverter(1f, 50f, 1f));
		base.Params.AddParam(param140);
		Param param141 = new Param(new ParamAddress(ParamID.YaYaBalance_n99_99, 14), "YaYa Balance", converters);
		base.Params.AddParam(param141);
		Param param142 = new Param(new ParamAddress(ParamID.YaYaMix_0_99, 14), "YaYa Mix", paramConverter);
		base.Params.AddParam(param142);
		Param param143 = new Param(new ParamAddress(ParamID.SynthTalkAttack_0_99, 14), "SynthTalk Attack", paramConverter);
		base.Params.AddParam(param143);
		Param param144 = new Param(new ParamAddress(ParamID.SynthTalkRelease_0_Inf, 14), "SynthTalk Release", new ParamConverter[2]
		{
			paramConverter,
			new TablePrmConverter(paramConverter.RangeMax + 1, new string[1] { "Infinite" })
		});
		base.Params.AddParam(param144);
		Param param145 = new Param(new ParamAddress(ParamID.SynthTalkSensitivity_0_99, 14), "SynthTalk Sens.", paramConverter);
		base.Params.AddParam(param145);
		Param param146 = new Param(new ParamAddress(ParamID.SynthTalkVox_0_99, 14), "SynthTalk Vox", paramConverter);
		base.Params.AddParam(param146);
		Param param147 = new Param(new ParamAddress(ParamID.SynthTalkBalance_n99_99, 14), "SynthTalk Balance", converters);
		base.Params.AddParam(param147);
		Param param148 = new Param(new ParamAddress(ParamID.EnvelopeMixDeprecated_0_99, 14), "Envelope Range", paramConverter);
		base.Params.AddParam(param148);
		Param param149 = new Param(new ParamAddress(ParamID.EnvelopeSensitivity_0_99, 14), "Envelope Sens.", paramConverter);
		base.Params.AddParam(param149);
		Param param150 = new Param(new ParamAddress(ParamID.EnvelopeBalance_n99_99, 14), "Envelope Balance", converters);
		base.Params.AddParam(param150);
		Param param151 = new Param(new ParamAddress(ParamID.EnvelopeMix_0_99, 14), "Envelope Mix", paramConverter);
		base.Params.AddParam(param151);
		Param param152 = new Param(new ParamAddress(ParamID.DetuneAmount_n24_24, 14), "Detune Amount", new ValuePrmConverter(-24f, 24f, 1f, " cents"));
		base.Params.AddParam(param152);
		Param param153 = new Param(new ParamAddress(ParamID.DetuneBalance_n99_99, 14), "Detune Balance", converters);
		base.Params.AddParam(param153);
		Param param154 = new Param(new ParamAddress(ParamID.DetuneLevel_0_99, 14), "Detune Level", paramConverter);
		base.Params.AddParam(param154);
		Param param155 = new Param(new ParamAddress(ParamID.PitchAmount_n12_24, 14), "Pitch Shift Amount", new ValuePrmConverter(-12f, 24f, 1f, " semitones"));
		base.Params.AddParam(param155);
		Param param156 = new Param(new ParamAddress(ParamID.PitchBalance_n99_99, 14), "Pitch Shift Balance", converters);
		base.Params.AddParam(param156);
		Param param157 = new Param(new ParamAddress(ParamID.PitchLevel_0_99, 14), "Pitch Shift Level", paramConverter);
		base.Params.AddParam(param157);
		Param param158 = new MetaParam(new ParamAddress(ParamID.ModPitchType_1, 14), "Mod Type", new ComplexParamConverter(new ComplexParamItem[15]
		{
			new MetaParamItem(857u, "Chorus", new ParamAddress[6] { param92.Address, param94.Address, param93.Address, param95.Address, param96.Address, param97.Address }),
			new MetaParamItem(858u, "Flanger", new ParamAddress[6] { param98.Address, param99.Address, param100.Address, param101.Address, param102.Address, param103.Address }),
			new MetaParamItem(860u, "Phaser", new ParamAddress[6] { param104.Address, param105.Address, param106.Address, param107.Address, param108.Address, param109.Address }),
			new MetaParamItem(859u, "Triggered Flanger", new ParamAddress[4] { param110.Address, param111.Address, param112.Address, param113.Address }),
			new MetaParamItem(861u, "Triggered Phaser", new ParamAddress[4] { param114.Address, param115.Address, param116.Address, param117.Address }),
			new MetaParamItem(862u, "Tremolo", new ParamAddress[3] { param118.Address, param119.Address, param120.Address }),
			new MetaParamItem(863u, "Panner", new ParamAddress[3] { param121.Address, param122.Address, param123.Address }),
			new MetaParamItem(864u, "Vibrato", new ParamAddress[3] { param124.Address, param125.Address, param126.Address }),
			new MetaParamItem(865u, "Rotary", new ParamAddress[6] { param127.Address, param128.Address, param129.Address, param130.Address, param131.Address, param132.Address }),
			new MetaParamItem(866u, "Auto Ya", new ParamAddress[5] { param133.Address, param134.Address, param135.Address, param136.Address, param137.Address }),
			new MetaParamItem(867u, "Ya Ya", new ParamAddress[5] { param138.Address, param139.Address, param140.Address, param141.Address, param142.Address }),
			new MetaParamItem(868u, "Synthtalk", new ParamAddress[6] { param143.Address, param144.Address, param147.Address, param145.Address, param146.Address, param147.Address }),
			new MetaParamItem(869u, "Envelope", new ParamAddress[4] { param148.Address, param149.Address, param150.Address, param151.Address }),
			new MetaParamItem(870u, "Detune", new ParamAddress[3] { param152.Address, param153.Address, param154.Address }),
			new MetaParamItem(871u, "Pitch", new ParamAddress[3] { param155.Address, param156.Address, param157.Address })
		}), base.Params);
		base.Params.AddParam(param158);
		Param param159 = new Param(new ParamAddress(ParamID.DelayEnable, 15), "Delay Enable", converter);
		base.Params.AddParam(param159);
		Param param160 = new Param(new ParamAddress(ParamID.DelayTime_0m_2s_x1, 15), "Delay Time", new ParamConverter[2]
		{
			new ValuePrmConverter(0u, 0f, 999f, 1f, "", "", "ms", "m"),
			new ValuePrmConverter(1000u, 1f, 2f, 0.001f, "F3", "", "s", "s")
		});
		base.Params.AddParam(param160);
		Param param161 = new Param(new ParamAddress(ParamID.DelayFeedback_0_RHold, 15), "Delay Feedback", new ParamConverter[2]
		{
			paramConverter,
			new TablePrmConverter(paramConverter.RangeMax + 1, new string[1] { "Repeat Hold" })
		});
		base.Params.AddParam(param161);
		Param param162 = new Param(new ParamAddress(ParamID.DelayDuckThresh_0_Off, 15), "Delay Duck Thresh.", new ParamConverter[2]
		{
			paramConverter,
			new TablePrmConverter(100u, new string[1] { "Off" })
		});
		base.Params.AddParam(param162);
		Param param163 = new Param(new ParamAddress(ParamID.DelayDuckAtten_0_99, 15), "Delay Duck Atten.", paramConverter);
		base.Params.AddParam(param163);
		Param param164 = new Param(new ParamAddress(ParamID.DelayBalance_n99_99, 15), "Delay Balance", converters);
		base.Params.AddParam(param164);
		Param param165 = new Param(new ParamAddress(ParamID.DelaySpread_1_50m, 15), "Delay Spread", new ValuePrmConverter(1f, 50f, 1f, "ms"));
		base.Params.AddParam(param165);
		Param param166 = new Param(new ParamAddress(ParamID.DelayLevel_0_99, 15), "Delay Level", paramConverter);
		base.Params.AddParam(param166);
		ParamAddress[] controlledParams = new ParamAddress[6] { param160.Address, param161.Address, param162.Address, param163.Address, param164.Address, param166.Address };
		Param param167 = new MetaParam(new ParamAddress(ParamID.DelayType_1, 15), "Delay Type", new ComplexParamConverter(new ComplexParamItem[5]
		{
			new MetaParamItem(1027u, "Mono", controlledParams),
			new MetaParamItem(1028u, "Ping-Pong", controlledParams),
			new MetaParamItem(1029u, "Analog", controlledParams),
			new MetaParamItem(1030u, "Analog Pong", controlledParams),
			new MetaParamItem(1031u, "Spread", new ParamAddress[6] { param160.Address, param161.Address, param162.Address, param163.Address, param165.Address, param166.Address })
		}), base.Params);
		base.Params.AddParam(param167);
		Param param168 = new Param(new ParamAddress(ParamID.ReverbEnable, 16), "Reverb Enable", converter);
		base.Params.AddParam(param168);
		Param param169 = new ComplexParam(new ParamAddress(ParamID.ReverbType_1, 16), "Reverb Type", new ComplexParamConverter(new ComplexParamItem[10]
		{
			new ComplexParamItem(1107u, "Studio"),
			new ComplexParamItem(1108u, "Room"),
			new ComplexParamItem(1109u, "Club"),
			new ComplexParamItem(1110u, "Plate"),
			new ComplexParamItem(1111u, "Hall"),
			new ComplexParamItem(1112u, "Amphitheater"),
			new ComplexParamItem(1113u, "Church"),
			new ComplexParamItem(1114u, "Garage"),
			new ComplexParamItem(1115u, "Arena"),
			new ComplexParamItem(1116u, "Spring")
		}));
		base.Params.AddParam(param169);
		Param param170 = new Param(new ParamAddress(ParamID.ReverbPredly_0_15, 16), "Reverb Predelay", new ValuePrmConverter(0f, 15f, 1f));
		base.Params.AddParam(param170);
		Param param171 = new Param(new ParamAddress(ParamID.ReverbDecay_0_99, 16), "Reverb Decay", paramConverter);
		base.Params.AddParam(param171);
		Param param172 = new Param(new ParamAddress(ParamID.ReverbDamping_0_99, 16), "Reverb Damping", paramConverter);
		base.Params.AddParam(param172);
		Param param173 = new Param(new ParamAddress(ParamID.ReverbBalance_n99_99, 16), "Reverb Balance", converters);
		base.Params.AddParam(param173);
		Param param174 = new Param(new ParamAddress(ParamID.ReverbLevel_0_99, 16), "Reverb Level", paramConverter);
		base.Params.AddParam(param174);
		Param param175 = new Param(new ParamAddress(ParamID.ThruLevel_0_99, 13), "Volume Pedal Pre FX", paramConverter, active: false);
		base.Params.AddParam(param175);
		Param param176 = new Param(new ParamAddress(ParamID.ThruLevel_0_99, 17), "Volume Pedal Post FX", paramConverter, active: false);
		base.Params.AddParam(param176);
		Param param177 = new Param(new ParamAddress(ParamID.ThruLevel_0_99, 18), "Preset Level", paramConverter, active: true);
		base.Params.AddParam(param177);
		Param param178 = new Param(new ParamAddress(ParamID.NullParam), "None", new TablePrmConverter(0u, new string[2] { "", "" }), active: false);
		base.Params.AddParam(param178);
		ParamConverter paramConverter2 = new ValuePrmConverter(0u, 65535u);
		ParamConverter paramConverter3 = new ValuePrmConverter(0u, 0.05f, 0.99f, 0.01f, "F2", "", "Hz", "");
		ParamConverter paramConverter4 = new ValuePrmConverter(paramConverter3.RangeMax + 1, 1f, 10f, 0.1f, "F1", "", "Hz", "");
		ParamConverter[] converters4 = new ParamConverter[2] { paramConverter3, paramConverter4 };
		ModifierAssignParamConverter modifierAssignParamConverter = new ModifierAssignParamConverter();
		Param param179 = new Param(new ParamAddress(ParamID.Pedal1Min_1, 19), "Pedal Min 1", paramConverter2);
		base.Params.AddParam(param179);
		Param param180 = new Param(new ParamAddress(ParamID.Pedal1Max_1, 19), "Pedal Max 1", paramConverter2);
		base.Params.AddParam(param180);
		ModifierAssignParam modifierAssignParam = new ModifierAssignParam(new ParamAddress(ParamID.Pedal1Assign_1, 19), "Pedal Assign 1", modifierAssignParamConverter, param179, param180, base.Params);
		base.Params.AddParam(modifierAssignParam);
		Param param181 = new Param(new ParamAddress(ParamID.Pedal1Min_2, 19), "Pedal Min 2", paramConverter2);
		base.Params.AddParam(param181);
		Param param182 = new Param(new ParamAddress(ParamID.Pedal1Max_2, 19), "Pedal Max 2", paramConverter2);
		base.Params.AddParam(param182);
		ModifierAssignParam modifierAssignParam2 = new ModifierAssignParam(new ParamAddress(ParamID.Pedal1Assign_2, 19), "Pedal Assign 2", modifierAssignParamConverter, param181, param182, base.Params);
		base.Params.AddParam(modifierAssignParam2);
		Param param183 = new Param(new ParamAddress(ParamID.Pedal1Min_3, 19), "Pedal Min 3", paramConverter2);
		base.Params.AddParam(param183);
		Param param184 = new Param(new ParamAddress(ParamID.Pedal1Max_3, 19), "Pedal Max 3", paramConverter2);
		base.Params.AddParam(param184);
		ModifierAssignParam modifierAssignParam3 = new ModifierAssignParam(new ParamAddress(ParamID.Pedal1Assign_3, 19), "Pedal Assign 3", modifierAssignParamConverter, param183, param184, base.Params);
		base.Params.AddParam(modifierAssignParam3);
		Param param185 = new Param(new ParamAddress(ParamID.Pedal1Min_1, 20), "Wah Min", paramConverter);
		base.Params.AddParam(param185);
		Param param186 = new Param(new ParamAddress(ParamID.Pedal1Max_1, 20), "Wah Min", paramConverter);
		base.Params.AddParam(param186);
		ModifierAssignParamConverter converter7 = new ModifierAssignParamConverter(new ComplexParamItem[1]
		{
			new ComplexParamItem(param5.Address.ToPackedUint(), param5.Name)
		});
		vswitchPedalAssignParam = new ModifierAssignParam(new ParamAddress(ParamID.Pedal1Assign_1, 20), "V-Switch Pedal Assign 1", converter7, param185, param186, base.Params);
		base.Params.AddParam(vswitchPedalAssignParam);
		Param param187 = new Param(new ParamAddress(ParamID.VswitchEnable, 21), "V-Switch Enable", converter);
		base.Params.AddParam(param187);
		Param param188 = new Param(new ParamAddress(ParamID.ControlSwitchMin_1, 21), "V-Switch Min", converter);
		base.Params.AddParam(param188);
		Param param189 = new Param(new ParamAddress(ParamID.ControlSwitchMax_1, 21), "V-Switch Max", converter);
		base.Params.AddParam(param189);
		ModifierAssignParamConverter converter8 = new ModifierAssignParamConverter(new ComplexParamItem[1]
		{
			new ComplexParamItem(param3.Address.ToPackedUint(), param3.Name)
		});
		vswitchAssignParam = new ModifierAssignParam(new ParamAddress(ParamID.ControlSwitchAssign_1, 21), "V-Switch Assign 1", converter8, param188, param189, base.Params);
		base.Params.AddParam(vswitchAssignParam);
		Param param190 = new Param(new ParamAddress(ParamID.ControlSwitchType_1, 21), "V-Switch Type", new TablePrmConverter(new string[2] { "Toggle", "Momentary" }));
		base.Params.AddParam(param190);
		Param param191 = new Param(new ParamAddress(ParamID.Lfo1Min_1, 22), "LFO1 Min", paramConverter2);
		base.Params.AddParam(param191);
		Param param192 = new Param(new ParamAddress(ParamID.Lfo1Max_1, 22), "LFO1 Max", paramConverter2);
		base.Params.AddParam(param192);
		ModifierAssignParam modifierAssignParam4 = new ModifierAssignParam(new ParamAddress(ParamID.Lfo1Assign_1, 22), "LFO1 Assign", modifierAssignParamConverter, param191, param192, base.Params);
		base.Params.AddParam(modifierAssignParam4);
		Param param193 = new Param(new ParamAddress(ParamID.Lfo1Waveform_TSS, 22), "LFO1 Waveform", converter3);
		base.Params.AddParam(param193);
		Param param194 = new Param(new ParamAddress(ParamID.Lfo1Speed_05_10, 22), "LFO1 Speed", converters4);
		base.Params.AddParam(param194);
		Param param195 = new Param(new ParamAddress(ParamID.Lfo1Min_1, 23), "LFO2 Min", paramConverter2);
		base.Params.AddParam(param195);
		Param param196 = new Param(new ParamAddress(ParamID.Lfo1Max_1, 23), "LFO2 Max", paramConverter2);
		base.Params.AddParam(param196);
		ModifierAssignParam modifierAssignParam5 = new ModifierAssignParam(new ParamAddress(ParamID.Lfo1Assign_1, 23), "LFO2 Assign", modifierAssignParamConverter, param195, param196, base.Params);
		base.Params.AddParam(modifierAssignParam5);
		Param param197 = new Param(new ParamAddress(ParamID.Lfo1Waveform_TSS, 23), "LFO2 Waveform", converter3);
		base.Params.AddParam(param197);
		Param param198 = new Param(new ParamAddress(ParamID.Lfo1Speed_05_10, 23), "LFO2 Speed", converters4);
		base.Params.AddParam(param198);
		ModifierAssignParam[] array3 = CreateControlSwitchParams(24, "Control A", modifierAssignParamConverter, paramConverter2);
		ModifierAssignParam[] array4 = CreateControlSwitchParams(25, "Control B", modifierAssignParamConverter, paramConverter2);
		ModifierAssignParam[] array5 = CreateControlSwitchParams(26, "Control C", modifierAssignParamConverter, paramConverter2);
		userAssignParams = new ModifierAssignParam[16]
		{
			modifierAssignParam,
			modifierAssignParam2,
			modifierAssignParam3,
			vswitchPedalAssignParam,
			vswitchAssignParam,
			modifierAssignParam4,
			modifierAssignParam5,
			array3[0],
			array3[1],
			array3[2],
			array4[0],
			array4[1],
			array4[2],
			array5[0],
			array5[1],
			array5[2]
		};
	}

	private ModifierAssignParam[] CreateControlSwitchParams(byte modulePosition, string moduleName, ComplexParamConverter assignConverter, ParamConverter minMaxConverter)
	{
		Param param = new Param(new ParamAddress(ParamID.ControlSwitchMin_1, modulePosition), moduleName + " Min 1", minMaxConverter);
		base.Params.AddParam(param);
		Param param2 = new Param(new ParamAddress(ParamID.ControlSwitchMax_1, modulePosition), moduleName + " Max 1", minMaxConverter);
		base.Params.AddParam(param2);
		ModifierAssignParam modifierAssignParam = new ModifierAssignParam(new ParamAddress(ParamID.ControlSwitchAssign_1, modulePosition), moduleName + " Assign 1", assignConverter, param, param2, base.Params);
		base.Params.AddParam(modifierAssignParam);
		Param param3 = new Param(new ParamAddress(ParamID.ControlSwitchMin_2, modulePosition), moduleName + " Min 2", minMaxConverter);
		base.Params.AddParam(param3);
		Param param4 = new Param(new ParamAddress(ParamID.ControlSwitchMax_2, modulePosition), moduleName + " Max 2", minMaxConverter);
		base.Params.AddParam(param4);
		ModifierAssignParam modifierAssignParam2 = new ModifierAssignParam(new ParamAddress(ParamID.ControlSwitchAssign_2, modulePosition), moduleName + " Assign 2", assignConverter, param3, param4, base.Params);
		base.Params.AddParam(modifierAssignParam2);
		Param param5 = new Param(new ParamAddress(ParamID.ControlSwitchMin_3, modulePosition), moduleName + " Min 3", minMaxConverter);
		base.Params.AddParam(param5);
		Param param6 = new Param(new ParamAddress(ParamID.ControlSwitchMax_3, modulePosition), moduleName + " Max 3", minMaxConverter);
		base.Params.AddParam(param6);
		ModifierAssignParam modifierAssignParam3 = new ModifierAssignParam(new ParamAddress(ParamID.ControlSwitchAssign_3, modulePosition), moduleName + " Assign 3", assignConverter, param5, param6, base.Params);
		base.Params.AddParam(modifierAssignParam3);
		Param param7 = new Param(new ParamAddress(ParamID.ControlSwitchType_1, modulePosition), moduleName + " Type", new TablePrmConverter(new string[2] { "Toggle", "Momentary" }));
		base.Params.AddParam(param7);
		return new ModifierAssignParam[3] { modifierAssignParam, modifierAssignParam2, modifierAssignParam3 };
	}

	public override ModifierAssignParam[] GetModifierAssignParams(ModifierGroupID groupID)
	{
		return groupID switch
		{
			ModifierGroupID.Common => userAssignParams, 
			ModifierGroupID.VSwitchWahEnable => new ModifierAssignParam[1] { vswitchAssignParam }, 
			ModifierGroupID.VSwitchExpPedalWahPosition => new ModifierAssignParam[1] { vswitchPedalAssignParam }, 
			_ => throw new ArgumentException(string.Concat("Modifier group ID ", groupID, " is invalid")), 
		};
	}

	public override Param GetGenetxModelTypeParam(GenetxModelType modelType, PrimaryAmpChannel channel)
	{
		if (modelType == GenetxModelType.Amp)
		{
			if (channel == PrimaryAmpChannel.Channel1)
			{
				return chan1AmpTypeParam;
			}
			return chan2AmpTypeParam;
		}
		if (channel == PrimaryAmpChannel.Channel1)
		{
			return chan1CabTypeParam;
		}
		return chan2CabTypeParam;
	}

	public override void OnCustomModelLoaded(GenetxModel model, bool imported)
	{
		Param param = ((model.Channel == SecondaryAmpChannel.CustomChannel1 || model.Channel == SecondaryAmpChannel.Channel1) ? ((model.ModelType != GenetxModelType.Amp) ? chan1CabTypeParam : chan1AmpTypeParam) : ((model.ModelType != GenetxModelType.Amp) ? chan2CabTypeParam : chan2AmpTypeParam));
		ComplexParamConverter complexParamConverter = (ComplexParamConverter)param.Converters[0];
		int index = complexParamConverter.Items.Count - 1;
		ReplaceComplexConverterItem(complexParamConverter, index, "Custom: " + model.Name);
	}

	private string MakeUserModelText(int index, string name)
	{
		return "User " + (index + 1) + ": " + name;
	}

	protected override void OnGlobalUserModelNameChanged(GenetxModelType modelType, int index, string name)
	{
		string text = MakeUserModelText(index, name);
		if (modelType == GenetxModelType.Amp)
		{
			ReplaceComplexConverterItem(ampTypeConverters[0], 27 + index, text);
			ReplaceComplexConverterItem(ampTypeConverters[1], 27 + index, text);
		}
		else
		{
			ReplaceComplexConverterItem(cabTypeConverters[0], 23 + index, text);
			ReplaceComplexConverterItem(cabTypeConverters[1], 23 + index, text);
		}
	}

	protected void ReplaceComplexConverterItem(ComplexParamConverter converter, int index, string text)
	{
		ComplexParamItem complexParamItem = (ComplexParamItem)converter.Items[index];
		ComplexParamItem value = new ComplexParamItem(complexParamItem.ID, text);
		converter.Items[index] = value;
	}
}
