using System;
using Hmg.Effect;
using Hmg.Parameter;

namespace Hmg.Device.Vx;

public class Vx400Preset : XPreset
{
	public new const int MaxNameLength = 6;

	private ModifierAssignParam[] assignParams;

	public override bool HasModifiers => true;

	public Vx400Preset()
		: base(100, 6, "http://www.digitech.com")
	{
		ParamConverter converter = new TablePrmConverter(new string[2] { "Off", "On" });
		ParamConverter converter2 = new ValuePrmConverter(0u, 99u);
		ParamConverter paramConverter = new ValuePrmConverter(0u, 98u, 1f, 1f);
		ParamConverter converter3 = new ValuePrmConverter(0u, 49u, 1f, 1f);
		ParamConverter converter4 = new ValuePrmConverter(0u, 39u, 1f, 1f);
		ParamConverter converter5 = new ValuePrmConverter(0u, 24u, 1f, -12f, 1f, 0f, "", "", "dB", "");
		Param param = new Param(new ParamAddress(ParamID.CompEnable), "Compressor Enable", converter);
		base.Params.AddParam(param);
		Param param2 = new Param(new ParamAddress(ParamID.CompAmount_1_20), "Compressor Type", new ValuePrmConverter(0u, 19u, 1f, 1f));
		base.Params.AddParam(param2);
		Param param3 = new Param(new ParamAddress(ParamID.CompGain_0_10), "Compressor Gain", new ValuePrmConverter(0u, 10u));
		base.Params.AddParam(param3);
		Param param4 = new Param(new ParamAddress(ParamID.AChanEqBassLevel_n12_12), "EQ Bass Level", converter5);
		base.Params.AddParam(param4);
		Param param5 = new Param(new ParamAddress(ParamID.AChanEqMidFreq_100h_4k), "EQ Mid Freq.", new ValuePrmConverter[2]
		{
			new ValuePrmConverter(0u, 23u, 38.61386f, 100f, 1f, 0f, "F0", "", "Hz", ""),
			new ValuePrmConverter(24u, 101u, 1f, -24f, 0.03861386f, 1.0267326f, "F3", "", "kHz", "")
		});
		base.Params.AddParam(param5);
		Param param6 = new Param(new ParamAddress(ParamID.AChanEqMidLevel1_n12_12), "EQ Mid Level", converter5);
		base.Params.AddParam(param6);
		Param param7 = new Param(new ParamAddress(ParamID.AChanEqTrebleLevel_n12_12), "EQ Treble Level", converter5);
		base.Params.AddParam(param7);
		Param param8 = new Param(new ParamAddress(ParamID.MicPreVoiceEnable), "Mic Pre/Voice Enable", converter);
		base.Params.AddParam(param8);
		Param param9 = new Param(new ParamAddress(ParamID.MicPreGain_0_15), "Mic Pre Gain", new ValuePrmConverter(0u, 15u));
		base.Params.AddParam(param9);
		Param param10 = new Param(new ParamAddress(ParamID.MicPreGain_0_50), "Mic Pre Gain", new ValuePrmConverter(0u, 50u));
		base.Params.AddParam(param10);
		Param param11 = new Param(new ParamAddress(ParamID.MicPreDeEss_1_50), "Mic Pre De-ess", converter3);
		base.Params.AddParam(param11);
		Param param12 = new Param(new ParamAddress(ParamID.MicPreLevel_0_99), "Mic Pre Level", converter2);
		base.Params.AddParam(param12);
		Param param13 = new Param(new ParamAddress(ParamID.MicPreBypassLevel_0_99), "Mic Pre Bypass Level", converter2);
		base.Params.AddParam(param13);
		Param param14 = new Param(new ParamAddress(ParamID.VoiceLevel_0_99), "Voice Level", converter2);
		base.Params.AddParam(param14);
		Param param15 = new Param(new ParamAddress(ParamID.VoiceBypassLevel_0_99), "Voice Bypass Level", converter2);
		base.Params.AddParam(param15);
		Param param16 = new Param(new ParamAddress(ParamID.VoiceBreath_1_20), "Voice Breath", new ValuePrmConverter(0u, 19u, 1f, 1f));
		base.Params.AddParam(param16);
		Param param17 = new Param(new ParamAddress(ParamID.VoiceSize_1_60), "Voice Size", new ValuePrmConverter(0u, 59u, 1f, 1f));
		base.Params.AddParam(param17);
		Param param18 = new Param(new ParamAddress(ParamID.VoiceSize_1_30), "Voice Size", new ValuePrmConverter(0u, 29u, 1f, 1f));
		base.Params.AddParam(param18);
		Param param19 = new Param(new ParamAddress(ParamID.VoiceGrowl_1_40), "Voice Growl", converter4);
		base.Params.AddParam(param19);
		Param param20 = new Param(new ParamAddress(ParamID.VoiceRange_1_10), "Voice Range", new ValuePrmConverter(0u, 9u, 1f, 1f));
		base.Params.AddParam(param20);
		Param param21 = new Param(new ParamAddress(ParamID.VoiceDrive_0_50), "Voice Drive", new ValuePrmConverter(0u, 50u));
		base.Params.AddParam(param21);
		Param param22 = new Param(new ParamAddress(ParamID.VoiceSubFreq_1_18), "Voice Sub Freq.", new ValuePrmConverter(0u, 17u, 1f, 1f));
		base.Params.AddParam(param22);
		Param param23 = new Param(new ParamAddress(ParamID.VoiceSubFreq_1_35), "Voice Sub Freq.", new ValuePrmConverter(0u, 34u, 1f, 1f));
		base.Params.AddParam(param23);
		Param param24 = new Param(new ParamAddress(ParamID.VoiceEdge_1_50), "Voice Edge", converter3);
		base.Params.AddParam(param24);
		Param param25 = new Param(new ParamAddress(ParamID.VoiceRange_1_50), "Voice Range", converter3);
		base.Params.AddParam(param25);
		Param param26 = new Param(new ParamAddress(ParamID.VoiceRate_1_40), "Voice Rate", converter4);
		base.Params.AddParam(param26);
		Param param27 = new Param(new ParamAddress(ParamID.VoiceIntensity_1_50), "Voice Intensity", converter3);
		base.Params.AddParam(param27);
		Param param28 = new Param(new ParamAddress(ParamID.VoiceSibilance_1_50), "Voice Sibilance", converter3);
		base.Params.AddParam(param28);
		Param param29 = new MetaParam(new ParamAddress(ParamID.MicPreVoiceType_1), "Mic Pre/Voice Type", new ComplexParamConverter(new ComplexParamItem[13]
		{
			new MetaParamItem(1152u, "Direct", new ParamAddress[2] { param12.Address, param13.Address }),
			new MetaParamItem(1154u, "Tube Pre", new ParamAddress[4] { param9.Address, param11.Address, param12.Address, param13.Address }),
			new MetaParamItem(1155u, "Overdrive", new ParamAddress[4] { param10.Address, param11.Address, param12.Address, param13.Address }),
			new MetaParamItem(1156u, "Grunge", new ParamAddress[4] { param10.Address, param11.Address, param12.Address, param13.Address }),
			new MetaParamItem(1217u, "Dark Side", new ParamAddress[3] { param16.Address, param14.Address, param15.Address }),
			new MetaParamItem(1218u, "Monster", new ParamAddress[4] { param17.Address, param19.Address, param14.Address, param15.Address }),
			new MetaParamItem(1219u, "Chipmunk", new ParamAddress[3] { param18.Address, param14.Address, param15.Address }),
			new MetaParamItem(1220u, "Lunar", new ParamAddress[3] { param20.Address, param14.Address, param15.Address }),
			new MetaParamItem(1221u, "Lo-Fi", new ParamAddress[4] { param21.Address, param22.Address, param14.Address, param15.Address }),
			new MetaParamItem(1222u, "Robot", new ParamAddress[4] { param25.Address, param24.Address, param14.Address, param15.Address }),
			new MetaParamItem(1223u, "Wizard", new ParamAddress[3] { param25.Address, param14.Address, param15.Address }),
			new MetaParamItem(1224u, "Alien", new ParamAddress[4] { param26.Address, param27.Address, param14.Address, param15.Address }),
			new MetaParamItem(1225u, "Phone", new ParamAddress[4] { param23.Address, param28.Address, param14.Address, param15.Address })
		}), base.Params);
		base.Params.AddParam(param29);
		Param param30 = new Param(new ParamAddress(ParamID.MicModelEnable), "Mic Model Enable", converter);
		base.Params.AddParam(param30);
		Param param31 = new Param(new ParamAddress(ParamID.MicModelSource_1), "Source Mic", new TablePrmConverter(new string[2] { "Condenser", "Dynamic" }));
		base.Params.AddParam(param31);
		Param param32 = new Param(new ParamAddress(ParamID.MicModelTarget_1), "Mic Model", new TablePrmConverter(new string[16]
		{
			"Gold Grill", "Big 87", "Tube", "Pencil", "58 Dynamic", "Ribbon", "Bullet", "Brawny", "Neu Man 149", "Lawless",
			"Silver Grill", "Senn Dynamic", "AT Condenser", "Neu Man 184", "Shep's 21", "Kiss 'Em"
		}));
		base.Params.AddParam(param32);
		Param param33 = new Param(new ParamAddress(ParamID.GateEnable), "Gate Enable", converter);
		base.Params.AddParam(param33);
		Param param34 = new Param(new ParamAddress(ParamID.GateThresh_1_99), "Gate Threshold", paramConverter);
		base.Params.AddParam(param34);
		Param param35 = new Param(new ParamAddress(ParamID.ModPitchEnable), "Mod Enable", converter);
		base.Params.AddParam(param35);
		Param param36 = new Param(new ParamAddress(ParamID.ChorusSpeed_1_99), "Chorus Speed", paramConverter);
		base.Params.AddParam(param36);
		Param param37 = new Param(new ParamAddress(ParamID.ChorusDepth_1_99), "Chorus Depth", paramConverter);
		base.Params.AddParam(param37);
		Param param38 = new Param(new ParamAddress(ParamID.ChorusLevel_0_99), "Chorus Level", converter2);
		base.Params.AddParam(param38);
		Param param39 = new Param(new ParamAddress(ParamID.FlangerSpeed_1_99), "Flanger Speed", paramConverter);
		base.Params.AddParam(param39);
		Param param40 = new Param(new ParamAddress(ParamID.FlangerDepth_1_99), "Flanger Depth", paramConverter);
		base.Params.AddParam(param40);
		Param param41 = new Param(new ParamAddress(ParamID.FlangerMixDeprecated_0_99), "Flanger Mix", converter2);
		base.Params.AddParam(param41);
		Param param42 = new Param(new ParamAddress(ParamID.PhaserSpeed_1_99), "Phaser Speed", paramConverter);
		base.Params.AddParam(param42);
		Param param43 = new Param(new ParamAddress(ParamID.PhaserDepth_1_99), "Phaser Depth", paramConverter);
		base.Params.AddParam(param43);
		Param param44 = new Param(new ParamAddress(ParamID.PhaserLevel_0_99), "Phaser Level", converter2);
		base.Params.AddParam(param44);
		Param param45 = new Param(new ParamAddress(ParamID.TremSpeed_1_99), "Tremolo Speed", paramConverter);
		base.Params.AddParam(param45);
		Param param46 = new Param(new ParamAddress(ParamID.TremDepth_0_99), "Tremolo Depth", converter2);
		base.Params.AddParam(param46);
		Param param47 = new Param(new ParamAddress(ParamID.VibSpeed_1_99), "Vibrato Speed", paramConverter);
		base.Params.AddParam(param47);
		Param param48 = new Param(new ParamAddress(ParamID.VibDepth_1_99), "Vibrato Depth", paramConverter);
		base.Params.AddParam(param48);
		Param param49 = new Param(new ParamAddress(ParamID.StrobeSpeed_1_99), "Strobe Speed", paramConverter);
		base.Params.AddParam(param49);
		Param param50 = new Param(new ParamAddress(ParamID.StrobeDepth_0_99), "Strobe Depth", converter2);
		base.Params.AddParam(param50);
		Param param51 = new Param(new ParamAddress(ParamID.DoublerLevel_0_99), "Doubler Level", converter2);
		base.Params.AddParam(param51);
		Param param52 = new Param(new ParamAddress(ParamID.EnvelopeRange_1_99), "Envelope Range", paramConverter);
		base.Params.AddParam(param52);
		Param param53 = new Param(new ParamAddress(ParamID.EnvelopeSensitivity_1_99), "Envelope Sens.", paramConverter);
		base.Params.AddParam(param53);
		Param param54 = new Param(new ParamAddress(ParamID.EnvelopeMixDeprecated_0_99), "Envelope Mix", converter2);
		base.Params.AddParam(param54);
		Param param55 = new Param(new ParamAddress(ParamID.PixelatorAmount_1_50), "Pixelator Amount", new ValuePrmConverter(0u, 49u, 1f, 1f));
		base.Params.AddParam(param55);
		Param param56 = new Param(new ParamAddress(ParamID.PixelatorEdge_0_99), "Pixelator Edge", converter2);
		base.Params.AddParam(param56);
		Param param57 = new Param(new ParamAddress(ParamID.PixelatorMix_0_99), "Pixelator Mix", converter2);
		base.Params.AddParam(param57);
		Param param58 = new Param(new ParamAddress(ParamID.DetuneAmount_n24_24), "Detune Amount", new ValuePrmConverter(0u, 48u, 1f, -24f));
		base.Params.AddParam(param58);
		Param param59 = new Param(new ParamAddress(ParamID.DetuneLevel_0_99), "Detune Level", converter2);
		base.Params.AddParam(param59);
		Param param60 = new Param(new ParamAddress(ParamID.PitchAmount_n24_24), "Pitch Shift Amount", new ValuePrmConverter(0u, 48u, 1f, -24f));
		base.Params.AddParam(param60);
		Param param61 = new Param(new ParamAddress(ParamID.PitchLevel_0_99), "Pitch Shift Level", converter2);
		base.Params.AddParam(param61);
		Param param62 = new Param(new ParamAddress(ParamID.WhamAmount_2), "Whammy Type", new TablePrmConverter(new string[16]
		{
			"1 Octave Up", "2 Octaves Up", "2nd Down", "Reverse 2nd", "4th Down", "1 Octave Down", "2 Octaves Down", "Dive Bomb", "Min 3rd->Maj 3rd", "2nd-Maj 3rd",
			"3rd-4th", "4th-5th", "5th-Octave", "H Octave Up", "H Octave Down", "Oct Up->Down"
		}));
		base.Params.AddParam(param62);
		Param param63 = new Param(new ParamAddress(ParamID.WhamPedal_0_99), "Whammy Amount", converter2);
		base.Params.AddParam(param63);
		Param param64 = new Param(new ParamAddress(ParamID.WhamMix_0_99), "Whammy Level", converter2);
		base.Params.AddParam(param64);
		Param param65 = new MetaParam(new ParamAddress(ParamID.ModPitchType_1), "Mod Type", new ComplexParamConverter(new ComplexParamItem[12]
		{
			new MetaParamItem(833u, "Chorus", new ParamAddress[3] { param36.Address, param37.Address, param38.Address }),
			new MetaParamItem(849u, "Flanger", new ParamAddress[3] { param39.Address, param40.Address, param41.Address }),
			new MetaParamItem(850u, "Phaser", new ParamAddress[3] { param42.Address, param43.Address, param44.Address }),
			new MetaParamItem(838u, "Tremolo", new ParamAddress[2] { param45.Address, param46.Address }),
			new MetaParamItem(840u, "Vibrato", new ParamAddress[2] { param47.Address, param48.Address }),
			new MetaParamItem(851u, "Strobe", new ParamAddress[2] { param49.Address, param50.Address }),
			new MetaParamItem(852u, "Doubler", new ParamAddress[1] { param51.Address }),
			new MetaParamItem(845u, "Envelope", new ParamAddress[3] { param52.Address, param53.Address, param54.Address }),
			new MetaParamItem(853u, "Pixelator", new ParamAddress[3] { param55.Address, param56.Address, param57.Address }),
			new MetaParamItem(854u, "Detune", new ParamAddress[2] { param58.Address, param59.Address }),
			new MetaParamItem(855u, "Pitch", new ParamAddress[2] { param60.Address, param61.Address }),
			new MetaParamItem(856u, "Whammy", new ParamAddress[3] { param62.Address, param63.Address, param64.Address })
		}), base.Params);
		base.Params.AddParam(param65);
		Param param66 = new Param(new ParamAddress(ParamID.DelayEnable), "Delay Enable", converter);
		base.Params.AddParam(param66);
		Param param67 = new ComplexParam(new ParamAddress(ParamID.DelayType_1), "Delay Type", new ComplexParamConverter(new ComplexParamItem[3]
		{
			new ComplexParamItem(1024u, "Digital"),
			new ComplexParamItem(1025u, "Analog"),
			new ComplexParamItem(1026u, "Ping-pong")
		}));
		base.Params.AddParam(param67);
		Param param68 = new Param(new ParamAddress(ParamID.DelayTime_10m_2s), "Delay Time", new ParamConverter[2]
		{
			new ValuePrmConverter(0u, 98u, 10f, 10f, 1f, 0f, "", "", "ms", "m"),
			new ValuePrmConverter(99u, 109u, 1f, -99f, 0.1f, 1f, "F1", "", "sec", "s")
		});
		base.Params.AddParam(param68);
		Param param69 = new Param(new ParamAddress(ParamID.DelayFeedback_1_RHold), "Delay Feedback", new ParamConverter[2]
		{
			paramConverter,
			new TablePrmConverter(99u, new string[1] { "Rpt-Hold" })
		});
		base.Params.AddParam(param69);
		Param param70 = new Param(new ParamAddress(ParamID.DelayLevel_0_99), "Delay Out Level", converter2);
		base.Params.AddParam(param70);
		Param param71 = new Param(new ParamAddress(ParamID.DelayInputLevel_0_99), "Delay In Level", converter2, active: false);
		base.Params.AddParam(param71);
		Param param72 = new Param(new ParamAddress(ParamID.ReverbEnable), "Reverb Enable", converter);
		base.Params.AddParam(param72);
		Param param73 = new ComplexParam(new ParamAddress(ParamID.ReverbType_1), "Reverb Type", new ComplexParamConverter(new ComplexParamItem[8]
		{
			new ComplexParamItem(1099u, "Hall"),
			new ComplexParamItem(1100u, "Plate"),
			new ComplexParamItem(1101u, "Room"),
			new ComplexParamItem(1102u, "Chamber"),
			new ComplexParamItem(1103u, "Garage"),
			new ComplexParamItem(1104u, "Church"),
			new ComplexParamItem(1105u, "Arena"),
			new ComplexParamItem(1106u, "Space")
		}));
		base.Params.AddParam(param73);
		Param param74 = new Param(new ParamAddress(ParamID.ReverbDecay_1_99), "Reverb Decay", paramConverter);
		base.Params.AddParam(param74);
		Param param75 = new Param(new ParamAddress(ParamID.ReverbDamping_0_99), "Reverb Damping", converter2);
		base.Params.AddParam(param75);
		Param param76 = new Param(new ParamAddress(ParamID.ReverbLevel_0_99), "Reverb Out Level", converter2);
		base.Params.AddParam(param76);
		Param param77 = new Param(new ParamAddress(ParamID.ReverbInputLevel_0_99), "Reverb In Level", converter2, active: false);
		base.Params.AddParam(param77);
		Param param78 = new Param(new ParamAddress(ParamID.PreEffectsLevel_0_99), "Pre Level", converter2, active: false);
		base.Params.AddParam(param78);
		Param param79 = new Param(new ParamAddress(ParamID.PostEffectsLevel_0_99), "Post Level", converter2, active: false);
		base.Params.AddParam(param79);
		Param param80 = new Param(new ParamAddress(ParamID.NullParam), "None", new TablePrmConverter(0u, new string[2] { "", "" }), active: false);
		base.Params.AddParam(param80);
		ParamConverter converter6 = new ValuePrmConverter(0u, 65535u);
		ModifierAssignParamConverter converter7 = new ModifierAssignParamConverter();
		Param param81 = new Param(new ParamAddress(ParamID.Pedal1Min_1), "Pedal Min 1", converter6);
		base.Params.AddParam(param81);
		Param param82 = new Param(new ParamAddress(ParamID.Pedal1Max_1), "Pedal Max 1", converter6);
		base.Params.AddParam(param82);
		ModifierAssignParam modifierAssignParam = new ModifierAssignParam(new ParamAddress(ParamID.Pedal1Assign_1), "Pedal Assign 1", converter7, param81, param82, base.Params);
		base.Params.AddParam(modifierAssignParam);
		Param param83 = new Param(new ParamAddress(ParamID.Pedal1Min_2), "Pedal Min 2", converter6);
		base.Params.AddParam(param83);
		Param param84 = new Param(new ParamAddress(ParamID.Pedal1Max_2), "Pedal Max 2", converter6);
		base.Params.AddParam(param84);
		ModifierAssignParam modifierAssignParam2 = new ModifierAssignParam(new ParamAddress(ParamID.Pedal1Assign_2), "Pedal Assign 2", converter7, param83, param84, base.Params);
		base.Params.AddParam(modifierAssignParam2);
		Param param85 = new Param(new ParamAddress(ParamID.Pedal1Min_3), "Pedal Min 3", converter6);
		base.Params.AddParam(param85);
		Param param86 = new Param(new ParamAddress(ParamID.Pedal1Max_3), "Pedal Max 3", converter6);
		base.Params.AddParam(param86);
		ModifierAssignParam modifierAssignParam3 = new ModifierAssignParam(new ParamAddress(ParamID.Pedal1Assign_3), "Pedal Assign 3", converter7, param85, param86, base.Params);
		base.Params.AddParam(modifierAssignParam3);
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
