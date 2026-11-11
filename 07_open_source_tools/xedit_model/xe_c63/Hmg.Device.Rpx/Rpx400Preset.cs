using System;
using Hmg.Effect;
using Hmg.Parameter;

namespace Hmg.Device.Rpx;

public class Rpx400Preset : XPreset
{
	public new const int MaxNameLength = 6;

	private ModifierAssignParam[] assignParams;

	public override bool HasModifiers => true;

	public Rpx400Preset()
		: base(120, 6, "http://www.digitech.com")
	{
		ParamConverter converter = new TablePrmConverter(new string[2] { "Off", "On" });
		ParamConverter converter2 = new ValuePrmConverter(0u, 99u);
		ParamConverter paramConverter = new ValuePrmConverter(0u, 98u, 1f, 1f);
		ParamConverter converter3 = new ValuePrmConverter(0u, 24u, 1f, -12f, 1f, 0f, "", "", "dB", "");
		ComplexParamConverter converter4 = new ComplexParamConverter(new ComplexParamItem[13]
		{
			new ComplexParamItem(256u, "Direct"),
			new ComplexParamItem(257u, "Blackface"),
			new ComplexParamItem(258u, "Boutique"),
			new ComplexParamItem(259u, "Rectifier"),
			new ComplexParamItem(260u, "Hotrod"),
			new ComplexParamItem(261u, "Tweed"),
			new ComplexParamItem(262u, "Clean1"),
			new ComplexParamItem(263u, "Clean2"),
			new ComplexParamItem(264u, "Stack"),
			new ComplexParamItem(265u, "Crunch"),
			new ComplexParamItem(266u, "HiGain"),
			new ComplexParamItem(267u, "Fuzz"),
			new ComplexParamItem(268u, "Acoustic")
		});
		ComplexParamConverter converter5 = new ComplexParamConverter(new ComplexParamItem[25]
		{
			new ComplexParamItem(512u, "No Cabinet"),
			new ComplexParamItem(513u, "1x12 1"),
			new ComplexParamItem(514u, "1x12 2"),
			new ComplexParamItem(515u, "1x12 3"),
			new ComplexParamItem(516u, "1x12 4"),
			new ComplexParamItem(517u, "2x12 Open 1"),
			new ComplexParamItem(518u, "2x12 Open 2"),
			new ComplexParamItem(519u, "2x12 Open 3"),
			new ComplexParamItem(520u, "2x12 Open 4"),
			new ComplexParamItem(521u, "2x12 Closed 1"),
			new ComplexParamItem(522u, "2x12 Closed 2"),
			new ComplexParamItem(523u, "2x12 Closed 3"),
			new ComplexParamItem(524u, "2x12 Closed 4"),
			new ComplexParamItem(525u, "4x12 Vintage 1"),
			new ComplexParamItem(526u, "4x12 Vintage 2"),
			new ComplexParamItem(527u, "4x12 Vintage 3"),
			new ComplexParamItem(528u, "4x12 Vintage 4"),
			new ComplexParamItem(529u, "4x12 British 1"),
			new ComplexParamItem(530u, "4x12 British 2"),
			new ComplexParamItem(531u, "4x12 British 3"),
			new ComplexParamItem(532u, "4x12 British 4"),
			new ComplexParamItem(533u, "4x12 Greenback 1"),
			new ComplexParamItem(534u, "4x12 Greenback 2"),
			new ComplexParamItem(535u, "4x12 Greenback 3"),
			new ComplexParamItem(536u, "4x12 Greenback 4")
		});
		Param param = new Param(new ParamAddress(ParamID.PickupEnable), "Pickup Enable", converter);
		base.Params.AddParam(param);
		Param param2 = new ComplexParam(new ParamAddress(ParamID.PickupType_1), "Pickup Type", new ComplexParamConverter(new ComplexParamItem[2]
		{
			new ComplexParamItem(65u, "SC->Hum"),
			new ComplexParamItem(66u, "Hum->SC")
		}));
		base.Params.AddParam(param2);
		Param param3 = new Param(new ParamAddress(ParamID.WahEnable), "Wah Enable", converter);
		base.Params.AddParam(param3);
		Param param4 = new ComplexParam(new ParamAddress(ParamID.WahType_1), "Wah Type", new ComplexParamConverter(new ComplexParamItem[3]
		{
			new ComplexParamItem(129u, "Cry"),
			new ComplexParamItem(130u, "Boutique"),
			new ComplexParamItem(131u, "Full-range")
		}));
		base.Params.AddParam(param4);
		Param param5 = new Param(new ParamAddress(ParamID.WahMin_1_99), "Wah Min", paramConverter);
		base.Params.AddParam(param5);
		Param param6 = new Param(new ParamAddress(ParamID.WahMax_1_99), "Wah Max", paramConverter);
		base.Params.AddParam(param6);
		Param param7 = new Param(new ParamAddress(ParamID.WahPosition_0_99), "Wah Position", converter2);
		base.Params.AddParam(param7);
		Param param8 = new Param(new ParamAddress(ParamID.CompEnable), "Compressor Enable", converter);
		base.Params.AddParam(param8);
		Param param9 = new Param(new ParamAddress(ParamID.CompAttack_1), "Compressor Attack", new TablePrmConverter(new string[3] { "Fast", "Medium", "Slow" }));
		base.Params.AddParam(param9);
		Param param10 = new Param(new ParamAddress(ParamID.CompRatio_1), "Compressor Ratio", new TablePrmConverter(new string[12]
		{
			"1.2:1", "1.5:1", "1.8:1", "2.0:1", "2.5:1", "3:1", "4:1", "5:1", "8:1", "10:1",
			"20:1", "Inf:1"
		}));
		base.Params.AddParam(param10);
		Param param11 = new Param(new ParamAddress(ParamID.CompThresh_1_99), "Compressor Threshold", paramConverter);
		base.Params.AddParam(param11);
		Param param12 = new Param(new ParamAddress(ParamID.CompGain_0_6), "Compressor Gain", new ValuePrmConverter(0u, 6u));
		base.Params.AddParam(param12);
		Param param13 = new ComplexParam(new ParamAddress(ParamID.AChanAmpType_1), "Channel A Amp Type", converter4);
		base.Params.AddParam(param13);
		Param param14 = new Param(new ParamAddress(ParamID.AChanAmpGain_0_99), "Channel A Amp Gain", converter2);
		base.Params.AddParam(param14);
		Param param15 = new Param(new ParamAddress(ParamID.AChanAmpLevel_1_99), "Channel A Amp Level", paramConverter);
		base.Params.AddParam(param15);
		Param param16 = new ComplexParam(new ParamAddress(ParamID.AChanCabType_1), "Channel A Cabinet Type", converter5);
		base.Params.AddParam(param16);
		Param param17 = new Param(new ParamAddress(ParamID.AChanEqEnable), "Channel A EQ Enable", converter);
		base.Params.AddParam(param17);
		Param param18 = new Param(new ParamAddress(ParamID.AChanEqBassLevel_n12_12), "Channel A EQ Bass Level", converter3);
		base.Params.AddParam(param18);
		Param param19 = new Param(new ParamAddress(ParamID.AChanEqMidFreq1_500h_3k), "Channel A EQ Mid Freq.", new ValuePrmConverter[2]
		{
			new ValuePrmConverter(0u, 4u, 100f, 500f, 1f, 0f, "F", "", "Hz", ""),
			new ValuePrmConverter(5u, 25u, 1f, -5f, 0.1f, 1f, "F", "", "kHz", "")
		});
		base.Params.AddParam(param19);
		Param param20 = new Param(new ParamAddress(ParamID.AChanEqMidLevel1_n12_12), "Channel A EQ Mid Level", converter3);
		base.Params.AddParam(param20);
		Param param21 = new Param(new ParamAddress(ParamID.AChanEqTrebleLevel_n12_12), "Channel A EQ Treble Level", converter3);
		base.Params.AddParam(param21);
		Param param22 = new ComplexParam(new ParamAddress(ParamID.BChanAmpType_1), "Channel B Amp Type", converter4);
		base.Params.AddParam(param22);
		Param param23 = new Param(new ParamAddress(ParamID.BChanAmpGain_0_99), "Channel B Amp Gain", converter2);
		base.Params.AddParam(param23);
		Param param24 = new Param(new ParamAddress(ParamID.BChanAmpLevel_1_99), "Channel B Amp Level", paramConverter);
		base.Params.AddParam(param24);
		Param param25 = new ComplexParam(new ParamAddress(ParamID.BChanCabType_1), "Channel B Cabinet Type", converter5);
		base.Params.AddParam(param25);
		Param param26 = new Param(new ParamAddress(ParamID.BChanEqEnable), "Channel B EQ Enable", converter);
		base.Params.AddParam(param26);
		Param param27 = new Param(new ParamAddress(ParamID.BChanEqBassLevel_n12_12), "Channel B EQ Bass Level", converter3);
		base.Params.AddParam(param27);
		Param param28 = new Param(new ParamAddress(ParamID.BChanEqMidFreq1_500h_3k), "Channel B EQ Mid Freq.", new ValuePrmConverter[2]
		{
			new ValuePrmConverter(0u, 4u, 100f, 500f, 1f, 0f, "F", "", "Hz", ""),
			new ValuePrmConverter(5u, 25u, 1f, -5f, 0.1f, 1f, "F", "", "kHz", "")
		});
		base.Params.AddParam(param28);
		Param param29 = new Param(new ParamAddress(ParamID.BChanEqMidLevel1_n12_12), "Channel B EQ Mid Level", converter3);
		base.Params.AddParam(param29);
		Param param30 = new Param(new ParamAddress(ParamID.BChanEqTrebleLevel_n12_12), "Channel B EQ Treble Level", converter3);
		base.Params.AddParam(param30);
		Param param31 = new Param(new ParamAddress(ParamID.AmpChannel_AB), "Amp Channel", new TablePrmConverter(new string[2] { "A", "B" }));
		base.Params.AddParam(param31);
		Param param32 = new Param(new ParamAddress(ParamID.AmpChannelGain_0_99), "Amp Gain", converter2, active: false);
		base.Params.AddParam(param32);
		Param param33 = new Param(new ParamAddress(ParamID.AmpChannelLevel_0_99), "Amp Level", paramConverter, active: false);
		base.Params.AddParam(param33);
		Param param34 = new Param(new ParamAddress(ParamID.GateEnable), "Gate Enable", converter);
		base.Params.AddParam(param34);
		Param param35 = new Param(new ParamAddress(ParamID.GateAttack_0_9), "Gate Attack", new ValuePrmConverter(0u, 9u));
		base.Params.AddParam(param35);
		Param param36 = new Param(new ParamAddress(ParamID.GateThresh_1_40), "Gate Threshold", new ValuePrmConverter(0u, 39u, 1f, 1f));
		base.Params.AddParam(param36);
		Param param37 = new Param(new ParamAddress(ParamID.GateSens_1_99), "Gate Pluck Sens.", paramConverter);
		base.Params.AddParam(param37);
		Param param38 = new MetaParam(new ParamAddress(ParamID.GateType_1), "Gate Type", new ComplexParamConverter(new ComplexParamItem[2]
		{
			new MetaParamItem(768u, "Silencer", new ParamAddress[2] { param35.Address, param36.Address }),
			new MetaParamItem(769u, "Pluck", new ParamAddress[3] { param35.Address, param36.Address, param37.Address })
		}), base.Params);
		base.Params.AddParam(param38);
		Param param39 = new Param(new ParamAddress(ParamID.ModPitchEnable), "Mod Enable", converter);
		base.Params.AddParam(param39);
		Param param40 = new Param(new ParamAddress(ParamID.ChorusSpeed_1_99), "Chorus Speed", paramConverter);
		base.Params.AddParam(param40);
		Param param41 = new Param(new ParamAddress(ParamID.ChorusDepth_1_99), "Chorus Depth", paramConverter);
		base.Params.AddParam(param41);
		Param param42 = new Param(new ParamAddress(ParamID.ChorusLevel_0_99), "Chorus Level", converter2);
		base.Params.AddParam(param42);
		Param param43 = new Param(new ParamAddress(ParamID.FlangerSpeed_1_99), "Flanger Speed", paramConverter);
		base.Params.AddParam(param43);
		Param param44 = new Param(new ParamAddress(ParamID.FlangerDepth_1_99), "Flanger Depth", paramConverter);
		base.Params.AddParam(param44);
		Param param45 = new Param(new ParamAddress(ParamID.FlangerRegen_1_99), "Flanger Regen", paramConverter);
		base.Params.AddParam(param45);
		Param param46 = new Param(new ParamAddress(ParamID.FlangerMix_0_99), "Flanger Level", converter2);
		base.Params.AddParam(param46);
		Param param47 = new Param(new ParamAddress(ParamID.TrigFlangerSpeed_1_99), "Trig Flanger Speed", paramConverter);
		base.Params.AddParam(param47);
		Param param48 = new Param(new ParamAddress(ParamID.TrigFlangerSens_1_99), "Trig Flanger Sens.", paramConverter);
		base.Params.AddParam(param48);
		Param param49 = new Param(new ParamAddress(ParamID.TrigFlangerLfoStart_0_99), "Trig Flanger LFO Start", converter2);
		base.Params.AddParam(param49);
		Param param50 = new Param(new ParamAddress(ParamID.TrigFlangerMix_0_99), "Trig Flanger Level", converter2);
		base.Params.AddParam(param50);
		Param param51 = new Param(new ParamAddress(ParamID.PhaserSpeed_1_99), "Phaser Speed", paramConverter);
		base.Params.AddParam(param51);
		Param param52 = new Param(new ParamAddress(ParamID.PhaserDepth_1_99), "Phaser Depth", paramConverter);
		base.Params.AddParam(param52);
		Param param53 = new Param(new ParamAddress(ParamID.PhaserRegen_1_99), "Phaser Regen", paramConverter);
		base.Params.AddParam(param53);
		Param param54 = new Param(new ParamAddress(ParamID.PhaserLevel_0_99), "Phaser Level", converter2);
		base.Params.AddParam(param54);
		Param param55 = new Param(new ParamAddress(ParamID.TrigPhaserSpeed_1_99), "Trig Phaser Speed", paramConverter);
		base.Params.AddParam(param55);
		Param param56 = new Param(new ParamAddress(ParamID.TrigPhaserSens_1_99), "Trig Phaser Sens.", paramConverter);
		base.Params.AddParam(param56);
		Param param57 = new Param(new ParamAddress(ParamID.TrigPhaserLfoStart_0_99), "Trig Phaser LFO Start", converter2);
		base.Params.AddParam(param57);
		Param param58 = new Param(new ParamAddress(ParamID.TrigPhaserMix_0_99), "Trig Phaser Level", converter2);
		base.Params.AddParam(param58);
		Param param59 = new Param(new ParamAddress(ParamID.TremSpeed_1_99), "Tremolo Speed", paramConverter);
		base.Params.AddParam(param59);
		Param param60 = new Param(new ParamAddress(ParamID.TremDepth_0_99), "Tremolo Depth", converter2);
		base.Params.AddParam(param60);
		Param param61 = new Param(new ParamAddress(ParamID.PannerSpeed_1_99), "Panner Speed", paramConverter);
		base.Params.AddParam(param61);
		Param param62 = new Param(new ParamAddress(ParamID.PannerDepth_0_99), "Panner Depth", converter2);
		base.Params.AddParam(param62);
		Param param63 = new Param(new ParamAddress(ParamID.VibSpeed_1_99), "Vibrato Speed", paramConverter);
		base.Params.AddParam(param63);
		Param param64 = new Param(new ParamAddress(ParamID.VibDepth_1_99), "Vibrato Depth", paramConverter);
		base.Params.AddParam(param64);
		Param param65 = new Param(new ParamAddress(ParamID.RotarySpeed_0_99), "Rotary Speed", converter2);
		base.Params.AddParam(param65);
		Param param66 = new Param(new ParamAddress(ParamID.RotaryDepth_0_99), "Rotary Depth", converter2);
		base.Params.AddParam(param66);
		Param param67 = new Param(new ParamAddress(ParamID.RotaryDoppler_1_99), "Rotary Doppler", paramConverter);
		base.Params.AddParam(param67);
		Param param68 = new Param(new ParamAddress(ParamID.RotaryMix_0_99), "Rotary Level", converter2);
		base.Params.AddParam(param68);
		Param param69 = new Param(new ParamAddress(ParamID.YaYaPedal_0_99), "YaYa Pedal", converter2);
		base.Params.AddParam(param69);
		Param param70 = new Param(new ParamAddress(ParamID.YaYaDepth_1_99), "YaYa Depth", paramConverter);
		base.Params.AddParam(param70);
		Param param71 = new Param(new ParamAddress(ParamID.YaYaRange_1_50), "YaYa Range", new ValuePrmConverter(0u, 49u, 1f, 1f));
		base.Params.AddParam(param71);
		Param param72 = new Param(new ParamAddress(ParamID.YaYaMix_0_99), "YaYa Level", converter2);
		base.Params.AddParam(param72);
		Param param73 = new Param(new ParamAddress(ParamID.AutoYaSpeed_1_99), "AutoYa Speed", paramConverter);
		base.Params.AddParam(param73);
		Param param74 = new Param(new ParamAddress(ParamID.AutoYaDepth_1_99), "AutoYa Depth", paramConverter);
		base.Params.AddParam(param74);
		Param param75 = new Param(new ParamAddress(ParamID.AutoYaRange_1_50), "AutoYa Range", new ValuePrmConverter(0u, 49u, 1f, 1f));
		base.Params.AddParam(param75);
		Param param76 = new Param(new ParamAddress(ParamID.AutoYaMix_0_99), "AutoYa Level", converter2);
		base.Params.AddParam(param76);
		Param param77 = new Param(new ParamAddress(ParamID.SynthTalkAttack_1_99), "SynthTalk Attack", paramConverter);
		base.Params.AddParam(param77);
		Param param78 = new Param(new ParamAddress(ParamID.SynthTalkRelease_1_Inf), "SynthTalk Release", new ParamConverter[2]
		{
			paramConverter,
			new TablePrmConverter(99u, new string[1] { "Infinite" })
		});
		base.Params.AddParam(param78);
		Param param79 = new Param(new ParamAddress(ParamID.SynthTalkSensitivity_1_99), "SynthTalk Sens.", paramConverter);
		base.Params.AddParam(param79);
		Param param80 = new Param(new ParamAddress(ParamID.SynthTalkVox_0_99), "SynthTalk Vox", converter2);
		base.Params.AddParam(param80);
		Param param81 = new Param(new ParamAddress(ParamID.EnvelopeRange_1_99), "Envelope Range", paramConverter);
		base.Params.AddParam(param81);
		Param param82 = new Param(new ParamAddress(ParamID.EnvelopeSensitivity_1_99), "Envelope Sens.", paramConverter);
		base.Params.AddParam(param82);
		Param param83 = new Param(new ParamAddress(ParamID.EnvelopeMix_0_99), "Envelope Level", converter2);
		base.Params.AddParam(param83);
		Param param84 = new Param(new ParamAddress(ParamID.DetuneAmount_n18_18), "Detune Amount", new ValuePrmConverter(0u, 36u, 1f, -18f));
		base.Params.AddParam(param84);
		Param param85 = new Param(new ParamAddress(ParamID.DetuneLevel_0_99), "Detune Level", converter2);
		base.Params.AddParam(param85);
		Param param86 = new Param(new ParamAddress(ParamID.PitchAmount_n12_24), "Pitch Shift Amount", new ValuePrmConverter(0u, 36u, 1f, -12f));
		base.Params.AddParam(param86);
		Param param87 = new Param(new ParamAddress(ParamID.PitchLevel_0_99), "Pitch Shift Level", converter2);
		base.Params.AddParam(param87);
		Param param88 = new Param(new ParamAddress(ParamID.WhamAmount_1), "Whammy Amount", new TablePrmConverter(new string[15]
		{
			"1 Octave Up", "2 Octaves Up", "2nd Down", "Reverse 2nd", "4th Down", "1 Octave Down", "2 Octaves Down", "Dive Bomb", "Min 3rd->Maj 3rd", "2nd-Maj 3rd",
			"3rd-4th", "4th-5th", "5th-Octave", "H Octave Up", "H Octave Down"
		}));
		base.Params.AddParam(param88);
		Param param89 = new Param(new ParamAddress(ParamID.WhamPedal_0_99), "Whammy Pedal", converter2);
		base.Params.AddParam(param89);
		Param param90 = new Param(new ParamAddress(ParamID.WhamMix_0_99), "Whammy Level", converter2);
		base.Params.AddParam(param90);
		Param param91 = new MetaParam(new ParamAddress(ParamID.ModPitchType_1), "Mod Type", new ComplexParamConverter(new ComplexParamItem[16]
		{
			new MetaParamItem(833u, "Chorus", new ParamAddress[3] { param40.Address, param41.Address, param42.Address }),
			new MetaParamItem(834u, "Flanger", new ParamAddress[4] { param43.Address, param44.Address, param45.Address, param46.Address }),
			new MetaParamItem(835u, "Triggered Flanger", new ParamAddress[4] { param47.Address, param48.Address, param49.Address, param50.Address }),
			new MetaParamItem(836u, "Phaser", new ParamAddress[4] { param51.Address, param52.Address, param53.Address, param54.Address }),
			new MetaParamItem(837u, "Triggered Phaser", new ParamAddress[4] { param55.Address, param56.Address, param57.Address, param58.Address }),
			new MetaParamItem(838u, "Tremolo", new ParamAddress[2] { param59.Address, param60.Address }),
			new MetaParamItem(839u, "Panner", new ParamAddress[2] { param61.Address, param62.Address }),
			new MetaParamItem(840u, "Vibrato", new ParamAddress[2] { param63.Address, param64.Address }),
			new MetaParamItem(841u, "Rotary", new ParamAddress[4] { param65.Address, param66.Address, param67.Address, param68.Address }),
			new MetaParamItem(842u, "Ya Ya", new ParamAddress[4] { param69.Address, param70.Address, param71.Address, param72.Address }),
			new MetaParamItem(843u, "Auto Ya", new ParamAddress[4] { param73.Address, param74.Address, param75.Address, param76.Address }),
			new MetaParamItem(844u, "Synthtalk", new ParamAddress[4] { param77.Address, param78.Address, param79.Address, param80.Address }),
			new MetaParamItem(845u, "Envelope", new ParamAddress[3] { param81.Address, param82.Address, param83.Address }),
			new MetaParamItem(846u, "Detune", new ParamAddress[2] { param84.Address, param85.Address }),
			new MetaParamItem(847u, "Pitch", new ParamAddress[2] { param86.Address, param87.Address }),
			new MetaParamItem(848u, "Whammy", new ParamAddress[3] { param88.Address, param89.Address, param90.Address })
		}), base.Params);
		base.Params.AddParam(param91);
		Param param92 = new Param(new ParamAddress(ParamID.DelayEnable), "Delay Enable", converter);
		base.Params.AddParam(param92);
		Param param93 = new ComplexParam(new ParamAddress(ParamID.DelayType_1), "Delay Type", new ComplexParamConverter(new ComplexParamItem[3]
		{
			new ComplexParamItem(1024u, "Digital"),
			new ComplexParamItem(1025u, "Analog"),
			new ComplexParamItem(1026u, "Ping-pong")
		}));
		base.Params.AddParam(param93);
		Param param94 = new Param(new ParamAddress(ParamID.DelayTime_10m_2s), "Delay Time", new ParamConverter[2]
		{
			new ValuePrmConverter(0u, 98u, 10f, 10f, 1f, 0f, "", "", "ms", "m"),
			new ValuePrmConverter(99u, 109u, 1f, -99f, 0.1f, 1f, "F1", "", "sec", "s")
		});
		base.Params.AddParam(param94);
		Param param95 = new Param(new ParamAddress(ParamID.DelayFeedback_1_RHold), "Delay Feedback", new ParamConverter[2]
		{
			paramConverter,
			new TablePrmConverter(99u, new string[1] { "Rpt-Hold" })
		});
		base.Params.AddParam(param95);
		Param param96 = new Param(new ParamAddress(ParamID.DelayLevel_0_99), "Delay Level", converter2);
		base.Params.AddParam(param96);
		Param param97 = new Param(new ParamAddress(ParamID.ReverbEnable), "Reverb Enable", converter);
		base.Params.AddParam(param97);
		Param param98 = new ComplexParam(new ParamAddress(ParamID.ReverbType_1), "Reverb Type", new ComplexParamConverter(new ComplexParamItem[10]
		{
			new ComplexParamItem(1089u, "Studio"),
			new ComplexParamItem(1090u, "Room"),
			new ComplexParamItem(1091u, "Club"),
			new ComplexParamItem(1092u, "Plate"),
			new ComplexParamItem(1093u, "Hall"),
			new ComplexParamItem(1094u, "Ampitheater"),
			new ComplexParamItem(1095u, "Church"),
			new ComplexParamItem(1096u, "Garage"),
			new ComplexParamItem(1097u, "Arena"),
			new ComplexParamItem(1098u, "Spring")
		}));
		base.Params.AddParam(param98);
		Param param99 = new Param(new ParamAddress(ParamID.ReverbPredly_0_15), "Reverb Predelay", new ValuePrmConverter(0u, 15u));
		base.Params.AddParam(param99);
		Param param100 = new Param(new ParamAddress(ParamID.ReverbDecay_1_99), "Reverb Decay", paramConverter);
		base.Params.AddParam(param100);
		Param param101 = new Param(new ParamAddress(ParamID.ReverbDamping_0_99), "Reverb Damping", converter2);
		base.Params.AddParam(param101);
		Param param102 = new Param(new ParamAddress(ParamID.ReverbLevel_0_99), "Reverb Level", converter2);
		base.Params.AddParam(param102);
		Param param103 = new Param(new ParamAddress(ParamID.PreEffectsLevel_0_99), "Pre Level", converter2, active: false);
		base.Params.AddParam(param103);
		Param param104 = new Param(new ParamAddress(ParamID.PostEffectsLevel_0_99), "Post Level", converter2, active: false);
		base.Params.AddParam(param104);
		Param param105 = new Param(new ParamAddress(ParamID.NullParam), "None", new TablePrmConverter(0u, new string[2] { "", "" }), active: false);
		base.Params.AddParam(param105);
		ParamConverter converter6 = new ValuePrmConverter(0u, 65535u);
		ModifierAssignParamConverter converter7 = new ModifierAssignParamConverter();
		Param param106 = new Param(new ParamAddress(ParamID.Pedal1Min_1), "Pedal Min", converter6);
		base.Params.AddParam(param106);
		Param param107 = new Param(new ParamAddress(ParamID.Pedal1Max_1), "Pedal Max", converter6);
		base.Params.AddParam(param107);
		ModifierAssignParam modifierAssignParam = new ModifierAssignParam(new ParamAddress(ParamID.Pedal1Assign_1), "Pedal Assign", converter7, param106, param107, base.Params);
		base.Params.AddParam(modifierAssignParam);
		Param param108 = new Param(new ParamAddress(ParamID.Lfo1Min_1), "LFO1 Min", converter6);
		base.Params.AddParam(param108);
		Param param109 = new Param(new ParamAddress(ParamID.Lfo1Max_1), "LFO1 Max", converter6);
		base.Params.AddParam(param109);
		ModifierAssignParam modifierAssignParam2 = new ModifierAssignParam(new ParamAddress(ParamID.Lfo1Assign_1), "LFO1 Assign", converter7, param108, param109, base.Params);
		base.Params.AddParam(modifierAssignParam2);
		Param param110 = new Param(new ParamAddress(ParamID.Lfo1Speed_1_99), "LFO1 Speed", paramConverter);
		base.Params.AddParam(param110);
		Param param111 = new Param(new ParamAddress(ParamID.Lfo2Min_1), "LFO2 Min", converter6);
		base.Params.AddParam(param111);
		Param param112 = new Param(new ParamAddress(ParamID.Lfo2Max_1), "LFO2 Max", converter6);
		base.Params.AddParam(param112);
		ModifierAssignParam modifierAssignParam3 = new ModifierAssignParam(new ParamAddress(ParamID.Lfo2Assign_1), "LFO2 Assign", converter7, param111, param112, base.Params);
		base.Params.AddParam(modifierAssignParam3);
		Param param113 = new Param(new ParamAddress(ParamID.Lfo2Speed_1_99), "LFO2 Speed", paramConverter);
		base.Params.AddParam(param113);
		assignParams = new ModifierAssignParam[3] { modifierAssignParam, modifierAssignParam2, modifierAssignParam3 };
	}

	public override ModifierAssignParam[] GetModifierAssignParams(ModifierGroupID groupID)
	{
		if (groupID != ModifierGroupID.Common)
		{
			throw new ArgumentException(string.Concat("Modifier group ID ", groupID, " is invalid"));
		}
		return assignParams;
	}
}
