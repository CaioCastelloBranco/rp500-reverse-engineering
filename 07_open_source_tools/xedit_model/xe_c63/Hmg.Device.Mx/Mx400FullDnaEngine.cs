using Hmg.Parameter;

namespace Hmg.Device.Mx;

internal class Mx400FullDnaEngine : Mx400FxEngineBase
{
	public Mx400FullDnaEngine(MetaParam fxTypeParam, byte position, ParamCollection prms, Param globalTempoModeParam)
		: base(fxTypeParam, position, prms, globalTempoModeParam)
	{
		ParamConverter paramConverter = new ValuePrmConverter(0f, 99f, 1f);
		ParamConverter converter = new ValuePrmConverter(0f, 100f, 1f, "%");
		ParamConverter converter2 = new ValuePrmConverter(-70f, 0f, 1f, "dB");
		ParamConverter[] converters = new ParamConverter[3]
		{
			new ValuePrmConverter(0u, 99f, 1f, -1f, "", "L ", "", "L"),
			new TablePrmConverter(99u, new string[1] { "0" }),
			new ValuePrmConverter(100u, 1f, 99f, 1f, "", "R ", "", "R")
		};
		ParamConverter converter3 = new TablePrmConverter(new string[32]
		{
			"Off", "20Hz", "25Hz", "31.5Hz", "40Hz", "50Hz", "63Hz", "80Hz", "100Hz", "125Hz",
			"160Hz", "200Hz", "250Hz", "315Hz", "400Hz", "500Hz", "630Hz", "800Hz", "1.00kHz", "1.25kHz",
			"1.60kHz", "2.00kHz", "2.50kHz", "3.15kHz", "4.00kHz", "5.00kHz", "6.30kHz", "8.00kHz", "10.0kHz", "12.5kHz",
			"16.0kHz", "20.0kHz"
		});
		ParamConverter converter4 = new TablePrmConverter(new string[12]
		{
			"1.2:1", "1.5:1", "1.8:1", "2.0:1", "2.5:1", "3:1", "4:1", "5:1", "8:1", "10:1",
			"20:1", "Inf:1"
		});
		ParamConverter converter5 = new ValuePrmConverter(0f, 1000f, 1f, "ms");
		ParamConverter converter6 = new TablePrmConverter(new string[14]
		{
			"1.00kHz", "1.25kHz", "1.60kHz", "2.00kHz", "2.50kHz", "3.15kHz", "4.00kHz", "5.00kHz", "6.30kHz", "8.00kHz",
			"10.0kHz", "12.5kHz", "16.0kHz", "20.0kHz"
		});
		ParamConverter converter7 = new TablePrmConverter(new string[14]
		{
			"100Hz", "125Hz", "160Hz", "200Hz", "250Hz", "315Hz", "400Hz", "500Hz", "630Hz", "800Hz",
			"1.00kHz", "1.25kHz", "1.60kHz", "2.00kHz"
		});
		ParamConverter converter8 = new TablePrmConverter(new string[10] { "0.2 X", "0.4 X", "0.6 X", "0.8 X", "1.0 X", "1.2 X", "1.5 X", "2.0 X", "3.0 X", "4.0 X" });
		ParamConverter converter9 = new ValuePrmConverter(200f, 800f, 10f, "ms");
		Param param = new Param(new ParamAddress(ParamID.ReverbPredly_0_100ms, position), "Pre Delay", new ValuePrmConverter(0f, 100f, 1f, "ms"));
		prms[param.Address] = param;
		Param param2 = new Param(new ParamAddress(ParamID.ReverbPredly_0_200ms_lin, position), "Pre Delay", new ValuePrmConverter(0f, 200f, 1f, "ms"));
		prms[param2.Address] = param2;
		Param param3 = new Param(new ParamAddress(ParamID.ReverbSize_8_20m, position), "Size", new ParamConverter[2]
		{
			new ValuePrmConverter(8f, 9f, 1f, "m"),
			new ValuePrmConverter(2u, 10f, 20f, 2f, "F0", "", "m", "")
		});
		prms[param3.Address] = param3;
		Param param4 = new Param(new ParamAddress(ParamID.ReverbSize_16_36m, position), "Size", new ParamConverter[2]
		{
			new ValuePrmConverter(16f, 18f, 2f, "m"),
			new ValuePrmConverter(2u, 20f, 36f, 4f, "F0", "", "m", "")
		});
		prms[param4.Address] = param4;
		Param param5 = new Param(new ParamAddress(ParamID.ReverbSize_10_24m, position), "Size", new ParamConverter[2]
		{
			new ValuePrmConverter(10f, 18f, 2f, "m"),
			new ValuePrmConverter(5u, 20f, 24f, 4f, "F0", "", "m", "")
		});
		prms[param5.Address] = param5;
		Param param6 = new Param(new ParamAddress(ParamID.ReverbSize_4_20m, position), "Size", new ParamConverter[2]
		{
			new ValuePrmConverter(4f, 9f, 1f, "m"),
			new ValuePrmConverter(6u, 10f, 20f, 2f, "F0", "", "m", "")
		});
		prms[param6.Address] = param6;
		Param param7 = new Param(new ParamAddress(ParamID.ReverbSize_4_16m, position), "Size", new ParamConverter[2]
		{
			new ValuePrmConverter(4f, 9f, 1f, "m"),
			new ValuePrmConverter(6u, 10f, 16f, 2f, "F0", "", "m", "")
		});
		prms[param7.Address] = param7;
		Param param8 = new Param(new ParamAddress(ParamID.ReverbDecayLin_200_800ms, position), "Decay", converter9);
		prms[param8.Address] = param8;
		Param param9 = new Param(new ParamAddress(ParamID.ReverbShape_1_64, position), "Shape", new ValuePrmConverter(1f, 64f, 1f));
		prms[param9.Address] = param9;
		Param param10 = new Param(new ParamAddress(ParamID.ReverbSpread_0_99, position), "Spread", paramConverter);
		prms[param10.Address] = param10;
		Param param11 = new Param(new ParamAddress(ParamID.ReverbRtHiCut_1k_20k, position), "RT HC", converter6);
		prms[param11.Address] = param11;
		Param param12 = new Param(new ParamAddress(ParamID.ReverbHiCut_1k_20k, position), "High Cut", converter6);
		prms[param12.Address] = param12;
		Param param13 = new Param(new ParamAddress(ParamID.ReverbDiffusion_0_99, position), "Diffusion", paramConverter);
		prms[param13.Address] = param13;
		Param param14 = new Param(new ParamAddress(ParamID.ReverbBassBoost_p2_4, position), "Bass Bst", converter8);
		prms[param14.Address] = param14;
		Param param15 = new Param(new ParamAddress(ParamID.ReverbBassFreq_100h_2k, position), "Bass Freq", converter7);
		prms[param15.Address] = param15;
		Param param16 = new Param(new ParamAddress(ParamID.ReverbErTime_1_150ms, position), "ER Time", new ValuePrmConverter(1f, 150f, 1f, "ms"));
		prms[param16.Address] = param16;
		Param param17 = new Param(new ParamAddress(ParamID.ReverbErTime_1_100ms, position), "ER Time", new ValuePrmConverter(1f, 100f, 1f, "ms"));
		prms[param17.Address] = param17;
		Param param18 = new Param(new ParamAddress(ParamID.ReverbErLevel_0_99, position), "ER Level", paramConverter);
		prms[param18.Address] = param18;
		Param param19 = new Param(new ParamAddress(ParamID.ReverbFbDelay_1_150ms, position), "Fback Dly", new ValuePrmConverter(1f, 150f, 1f, "ms"));
		prms[param19.Address] = param19;
		Param param20 = new Param(new ParamAddress(ParamID.ReverbFbLevel_n99_99, position), "Fback Lvl", new ValuePrmConverter(-99f, 99f, 1f));
		prms[param20.Address] = param20;
		Param param21 = new Param(new ParamAddress(ParamID.ReverbBoing_0_99, position), "Boing", paramConverter);
		prms[param21.Address] = param21;
		new TablePrmConverter(paramConverter.RangeMax + 1, new string[1] { "R-Hold" });
		Param param22 = new Param(new ParamAddress(ParamID.DelayFeedback_0_RHold, position), "Feedback", new ParamConverter[2]
		{
			paramConverter,
			new TablePrmConverter(paramConverter.RangeMax + 1, new string[1] { "R-Hold" })
		});
		prms[param22.Address] = param22;
		Param param23 = new Param(new ParamAddress(ParamID.DelayHpfFreq_Off_20h_20k, position), "High Pass", converter3);
		prms[param23.Address] = param23;
		Param param24 = new Param(new ParamAddress(ParamID.DelayLpfFreq_20h_20k_Off, position), "Low Pass", new TablePrmConverter(new string[32]
		{
			"20Hz", "25Hz", "31.5Hz", "40Hz", "50Hz", "63Hz", "80Hz", "100Hz", "125Hz", "160Hz",
			"200Hz", "250Hz", "315Hz", "400Hz", "500Hz", "630Hz", "800Hz", "1.00kHz", "1.25kHz", "1.60kHz",
			"2.00kHz", "2.50kHz", "3.15kHz", "4.00kHz", "5.00kHz", "6.30kHz", "8.00kHz", "10.0kHz", "12.5kHz", "16.0kHz",
			"20.0kHz", "Off"
		}));
		prms[param24.Address] = param24;
		Param param25 = new Param(new ParamAddress(ParamID.DelayDuckLevel_n18_0dB, position), "Duck Lvl", new ValuePrmConverter(-18f, 0f, 1f, "dB"));
		prms[param25.Address] = param25;
		Param param26 = new Param(new ParamAddress(ParamID.DelayDuckThresh_n70_0dB, position), "Duck Thrs", converter2);
		prms[param26.Address] = param26;
		Param param27 = new Param(new ParamAddress(ParamID.DelayPan_L99_R99, position), "Pan", converters);
		prms[param27.Address] = param27;
		Param param28 = new Param(new ParamAddress(ParamID.DelayTapRatio_1x12_12x1, position), "Tap Ratio", new TablePrmConverter(new string[23]
		{
			"1:12", "1:6", "1:4", "1:3", "5:12", "1:2", "7:12", "2:3", "3:4", "5:6",
			"11:12", "1:1", "12:11", "6:5", "4:3", "3:2", "12:7", "2:1", "12:5", "3:1",
			"4:1", "6:1", "12:1 "
		}));
		prms[param28.Address] = param28;
		Param param29 = new Param(new ParamAddress(ParamID.DelayTapSwap_LR_RL, position), "Tap Swap", new TablePrmConverter(new string[2] { "L>R", "R>L" }));
		prms[param29.Address] = param29;
		Param param30 = new Param(new ParamAddress(ParamID.DelayTap1Pos_0_100p, position), "Tap 1", converter);
		prms[param30.Address] = param30;
		Param param31 = new Param(new ParamAddress(ParamID.DelayTap1Level_0_99, position), "Level 1", paramConverter);
		prms[param31.Address] = param31;
		Param param32 = new Param(new ParamAddress(ParamID.DelayTap1Pan_n99_99, position), "Pan 1", converters);
		prms[param32.Address] = param32;
		Param param33 = new Param(new ParamAddress(ParamID.DelayTap2Pos_0_100p, position), "Tap 2", converter);
		prms[param33.Address] = param33;
		Param param34 = new Param(new ParamAddress(ParamID.DelayTap2Level_0_99, position), "Level 2", paramConverter);
		prms[param34.Address] = param34;
		Param param35 = new Param(new ParamAddress(ParamID.DelayTap2Pan_n99_99, position), "Pan 2", converters);
		prms[param35.Address] = param35;
		Param param36 = new Param(new ParamAddress(ParamID.DelayModDepth_0_99, position), "Mod Dpth", paramConverter);
		prms[param36.Address] = param36;
		Param param37 = new Param(new ParamAddress(ParamID.DelaySmear_0_99, position), "Smear", paramConverter);
		prms[param37.Address] = param37;
		Param param38 = new Param(new ParamAddress(ParamID.DelaySubtype_Dig_Tape, position), "Dly Type", new TablePrmConverter(new string[2] { "Digital", "Tape" }));
		prms[param38.Address] = param38;
		ParamConverter paramConverter2 = new ValuePrmConverter(0.05f, 0.99f, 0.01f, "Hz", "F2");
		ParamConverter paramConverter3 = new ValuePrmConverter(paramConverter2.RangeMax + 1, 1f, 16f, 0.1f, "F1", "", "Hz", "");
		ParamConverter[] converters2 = new ParamConverter[2] { paramConverter2, paramConverter3 };
		ParamConverter converter10 = new ValuePrmConverter(-99f, 99f, 1f);
		ParamConverter converter11 = new TablePrmConverter(new string[4] { "Tri", "Sine", "Step Tri", "Random" });
		ParamConverter converter12 = new TablePrmConverter(new string[2] { "Tri", "Sine" });
		ParamConverter converter13 = new ValuePrmConverter(0f, 180f, 2f, "°");
		Param param39 = new Param(new ParamAddress(ParamID.ChorusSpeed_p05_16h, position), "Speed", converters2);
		prms[param39.Address] = param39;
		Param param40 = new Param(new ParamAddress(ParamID.ChorusDepth_0_99, position), "Depth", paramConverter);
		prms[param40.Address] = param40;
		Param param41 = new Param(new ParamAddress(ParamID.ChorusVoices_0_99, position), "Voices", paramConverter);
		prms[param41.Address] = param41;
		Param param42 = new Param(new ParamAddress(ParamID.ChorusDiffusion_0_99, position), "Diffusion", paramConverter);
		prms[param42.Address] = param42;
		Param param43 = new Param(new ParamAddress(ParamID.ChorusHpfFreq_Off_20h_20k, position), "High Pass", converter3);
		prms[param43.Address] = param43;
		Param param44 = new Param(new ParamAddress(ParamID.ChorusWaveform_TS, position), "Waveform", converter12);
		prms[param44.Address] = param44;
		Param param45 = new Param(new ParamAddress(ParamID.FlangerSpeed_p05_16h, position), "Speed", converters2);
		prms[param45.Address] = param45;
		Param param46 = new Param(new ParamAddress(ParamID.FlangerDepth_0_99, position), "Depth", paramConverter);
		prms[param46.Address] = param46;
		Param param47 = new Param(new ParamAddress(ParamID.FlangerRegen_n99_99, position), "Regen", converter10);
		prms[param47.Address] = param47;
		Param param48 = new Param(new ParamAddress(ParamID.FlangerPredelay_0_20ms, position), "Pre Delay", new ValuePrmConverter(0f, 20f, 0.1f, "ms", "F1"));
		prms[param48.Address] = param48;
		Param param49 = new Param(new ParamAddress(ParamID.FlangerWaveform_TSSR, position), "Waveform", converter11);
		prms[param49.Address] = param49;
		Param param50 = new Param(new ParamAddress(ParamID.FlangerPhase_0_180d, position), "Phase", converter13);
		prms[param50.Address] = param50;
		Param param51 = new Param(new ParamAddress(ParamID.PhaserSpeed_p05_16h, position), "Speed", converters2);
		prms[param51.Address] = param51;
		Param param52 = new Param(new ParamAddress(ParamID.PhaserDepth_1_99, position), "Depth", paramConverter);
		prms[param52.Address] = param52;
		Param param53 = new Param(new ParamAddress(ParamID.PhaserRegen_n99_99, position), "Regen", converter10);
		prms[param53.Address] = param53;
		Param param54 = new Param(new ParamAddress(ParamID.PhaserStages_4_12, position), "Stages", new ValuePrmConverter(4f, 12f, 4f));
		prms[param54.Address] = param54;
		Param param55 = new Param(new ParamAddress(ParamID.PhaserWaveform_TSSR, position), "Waveform", converter11);
		prms[param55.Address] = param55;
		Param param56 = new Param(new ParamAddress(ParamID.TremSpeed_p05_16h, position), "Speed", converters2);
		prms[param56.Address] = param56;
		Param param57 = new Param(new ParamAddress(ParamID.TremDepth_0_99, position), "Depth", paramConverter);
		prms[param57.Address] = param57;
		Param param58 = new Param(new ParamAddress(ParamID.TremPhase_0_180d, position), "Phase", converter13);
		prms[param58.Address] = param58;
		Param param59 = new Param(new ParamAddress(ParamID.TremWaveform_TSSR, position), "Waveform", converter11);
		prms[param59.Address] = param59;
		ParamConverter paramConverter4 = new TablePrmConverter(new string[1] { "Stop" });
		ParamConverter paramConverter5 = new ValuePrmConverter(paramConverter4.RangeMax + 1, 0.05f, 0.99f, 0.01f, "F2", "", "Hz", "");
		ParamConverter paramConverter6 = new ValuePrmConverter(paramConverter5.RangeMax + 1, 1f, 8f, 0.1f, "F1", "", "Hz", "");
		ParamConverter[] converters3 = new ParamConverter[3] { paramConverter4, paramConverter5, paramConverter6 };
		ParamConverter paramConverter7 = new ValuePrmConverter(0.05f, 0.99f, 0.01f, "Hz", "F2");
		ParamConverter paramConverter8 = new ValuePrmConverter(paramConverter7.RangeMax + 1, 1f, 8f, 0.1f, "F1", "", "Hz", "");
		ParamConverter[] converters4 = new ParamConverter[2] { paramConverter7, paramConverter8 };
		Param param60 = new Param(new ParamAddress(ParamID.RotarySpeed_S_F, position), "Speed", new TablePrmConverter(new string[2] { "Slow", "Fast" }));
		prms[param60.Address] = param60;
		Param param61 = new Param(new ParamAddress(ParamID.RotarySpread_0_99, position), "Spread", new ValuePrmConverter(0f, 99f, 1f));
		prms[param61.Address] = param61;
		Param param62 = new Param(new ParamAddress(ParamID.RotaryDrive_0_99, position), "Drive", paramConverter);
		prms[param62.Address] = param62;
		Param param63 = new Param(new ParamAddress(ParamID.RotaryRotorSpeedMin_Stop_8h, position), "Rotor Min", converters3);
		prms[param63.Address] = param63;
		Param param64 = new Param(new ParamAddress(ParamID.RotaryRotorSpeedMax_p05_8h, position), "Rotor Max", converters4);
		prms[param64.Address] = param64;
		Param param65 = new Param(new ParamAddress(ParamID.RotaryHornSpeedMin_Stop_8h, position), "Horn Min", converters3);
		prms[param65.Address] = param65;
		Param param66 = new Param(new ParamAddress(ParamID.RotaryHornSpeedMax_p05_8h, position), "Horn Max", converters4);
		prms[param66.Address] = param66;
		Param param67 = new Param(new ParamAddress(ParamID.RotaryDoppler_0_99, position), "Doppler", paramConverter);
		prms[param67.Address] = param67;
		Param param68 = new Param(new ParamAddress(ParamID.VibSpeed_p05_16h, position), "Speed", converters2);
		prms[param68.Address] = param68;
		Param param69 = new Param(new ParamAddress(ParamID.VibDepth_0_99, position), "Depth", paramConverter);
		prms[param69.Address] = param69;
		Param param70 = new Param(new ParamAddress(ParamID.VibPhase_0_180d, position), "Phase", converter13);
		prms[param70.Address] = param70;
		Param param71 = new Param(new ParamAddress(ParamID.VibWaveform_TS, position), "Waveform", converter12);
		prms[param71.Address] = param71;
		ParamConverter converter14 = new ValuePrmConverter(-24f, 24f, 1f, "semi");
		Param param72 = new Param(new ParamAddress(ParamID.PitchAmountV1_n24_24, position), "Shift 1", converter14);
		prms[param72.Address] = param72;
		Param param73 = new Param(new ParamAddress(ParamID.PitchDelayV1_0_1000ms, position), "Delay 1", converter5);
		prms[param73.Address] = param73;
		Param param74 = new Param(new ParamAddress(ParamID.PitchFeedbackV1_0_99, position), "Fback 1", paramConverter);
		prms[param74.Address] = param74;
		Param param75 = new Param(new ParamAddress(ParamID.PitchPanV1_0_99, position), "Pan 1", converters);
		prms[param75.Address] = param75;
		Param param76 = new Param(new ParamAddress(ParamID.PitchAmountV2_n24_24, position), "Shift 2", converter14);
		prms[param76.Address] = param76;
		Param param77 = new Param(new ParamAddress(ParamID.PitchDelayV2_0_1000ms, position), "Delay 2", converter5);
		prms[param77.Address] = param77;
		Param param78 = new Param(new ParamAddress(ParamID.PitchFeedbackV2_0_99, position), "Fback 2", paramConverter);
		prms[param78.Address] = param78;
		Param param79 = new Param(new ParamAddress(ParamID.PitchPanV2_0_99, position), "Pan 2", converters);
		prms[param79.Address] = param79;
		ParamConverter converter15 = new ValuePrmConverter(-100f, 100f, 1f, "cents");
		Param param80 = new Param(new ParamAddress(ParamID.DetuneAmountV1_n100_100c, position), "Shift 1", converter15);
		prms[param80.Address] = param80;
		Param param81 = new Param(new ParamAddress(ParamID.DetuneDelayV1_0_1000ms, position), "Delay 1", converter5);
		prms[param81.Address] = param81;
		Param param82 = new Param(new ParamAddress(ParamID.DetuneFeedbackV1_0_99, position), "Fback 1", paramConverter);
		prms[param82.Address] = param82;
		Param param83 = new Param(new ParamAddress(ParamID.DetunePanV1_0_99, position), "Pan 1", converters);
		prms[param83.Address] = param83;
		Param param84 = new Param(new ParamAddress(ParamID.DetuneAmountV2_n100_100c, position), "Shift 2", converter15);
		prms[param84.Address] = param84;
		Param param85 = new Param(new ParamAddress(ParamID.DetuneDelayV2_0_1000ms, position), "Delay 2", converter5);
		prms[param85.Address] = param85;
		Param param86 = new Param(new ParamAddress(ParamID.DetuneFeedbackV2_0_99, position), "Fback 2", paramConverter);
		prms[param86.Address] = param86;
		Param param87 = new Param(new ParamAddress(ParamID.DetunePanV2_0_99, position), "Pan 2", converters);
		prms[param87.Address] = param87;
		Param param88 = new Param(new ParamAddress(ParamID.DeEsserRatio_1, position), "Ratio", converter4);
		prms[param88.Address] = param88;
		Param param89 = new Param(new ParamAddress(ParamID.DeEsserFreq_1600Hz_10k, position), "Freq", new TablePrmConverter(new string[41]
		{
			"1.60kHz", "1.68kHz", "1.76kHz", "1.84kHz", "1.92kHz", "2.00kHz", "2.10kHz", "2.20kHz", "2.30kHz", "2.40kHz",
			"2.50kHz", "2.63kHz", "2.76kHz", "2.89kHz", "3.02kHz", "3.15kHz", "3.32kHz", "3.49kHz", "3.66kHz", "3.83kHz",
			"4.00kHz", "4.20kHz", "4.40kHz", "4.60kHz", "4.80kHz", "5.00kHz", "5.26kHz", "5.52kHz", "5.78kHz", "6.04kHz",
			"6.30kHz", "6.64kHz", "6.98kHz", "7.32kHz", "7.66kHz", "8.00kHz", "8.40kHz", "8.80kHz", "9.20kHz", "9.60kHz",
			"10.0kHz"
		}));
		prms[param89.Address] = param89;
		Param param90 = new Param(new ParamAddress(ParamID.DeEsserBW_4th_24thOct, position), "Bandwidth", new TablePrmConverter(new string[6] { "1/4 oct", "1/8 oct", "1/12 oct", "1/16 oct", "1/20 oct", "1/24 oct" }));
		prms[param90.Address] = param90;
		Param param91 = new Param(new ParamAddress(ParamID.CompThresh_n70_0dB, position), "Threshold", converter2);
		prms[param91.Address] = param91;
		Param param92 = new Param(new ParamAddress(ParamID.CompRatio_1, position), "Ratio", converter4);
		prms[param92.Address] = param92;
		Param param93 = new Param(new ParamAddress(ParamID.CompGain_0_12dB, position), "Gain", new ValuePrmConverter(0f, 12f, 1f, "dB"));
		prms[param93.Address] = param93;
		Param param94 = new Param(new ParamAddress(ParamID.CompAttack_p1_200ms, position), "Attack", new ParamConverter[2]
		{
			new ValuePrmConverter(0.1f, 0.9f, 0.1f, "ms", "F1"),
			new ValuePrmConverter(9u, 1f, 200f, 1f, "F0", "", "ms", "")
		});
		prms[param94.Address] = param94;
		Param param95 = new Param(new ParamAddress(ParamID.CompRelease_360dBs_5dBs, position), "Release", new TablePrmConverter(new string[12]
		{
			"360dB/s", "190dB/s", "100dB/s", "72dB/s", "54dB/s", "43dB/s", "34dB/s", "25dB/s", "18dB/s", "13.5dB/s",
			"9dB/s", "5dB/s"
		}));
		prms[param95.Address] = param95;
		Param param96 = new Param(new ParamAddress(ParamID.CompKnee_S_H, position), "Knee", new TablePrmConverter(new string[2] { "Soft", "Hard" }));
		prms[param96.Address] = param96;
		DecayTimeCoefs tag = new DecayTimeCoefs(param3, 0.44f, 0.85f);
		DecayTimeCoefs tag2 = new DecayTimeCoefs(param4, 0.44f, 0.95f);
		DecayTimeCoefs tag3 = new DecayTimeCoefs(param5, 0.5f, 0.85f);
		DecayTimeCoefs tag4 = new DecayTimeCoefs(param3, 0.44f, 0.85f);
		DecayTimeCoefs tag5 = new DecayTimeCoefs(param3, 0.44f, 0.9f);
		DecayTimeCoefs tag6 = new DecayTimeCoefs(param4, 0.44f, 0.95f);
		DecayTimeCoefs tag7 = new DecayTimeCoefs(param5, 0.5f, 0.85f);
		DecayTimeCoefs tag8 = new DecayTimeCoefs(param3, 0.44f, 0.92f);
		DecayTimeCoefs tag9 = new DecayTimeCoefs(param6, 0.3f, 0.9f);
		DecayTimeCoefs tag10 = new DecayTimeCoefs(8f, 0.05f, 0.9f);
		fxTypeParam.Converters.Clear();
		fxTypeParam.Converters.Add(new ComplexParamConverter(new MetaParamItem[31]
		{
			new MetaParamItem(1134u, "Small Hall", tag, new ParamAddress[12]
			{
				param.Address,
				base.ReverbMidRtParam.Address,
				param3.Address,
				param9.Address,
				param10.Address,
				param11.Address,
				param12.Address,
				param15.Address,
				param14.Address,
				param13.Address,
				param16.Address,
				param18.Address
			}),
			new MetaParamItem(1133u, "Large Hall", tag2, new ParamAddress[12]
			{
				param2.Address,
				base.ReverbMidRtParam.Address,
				param4.Address,
				param9.Address,
				param10.Address,
				param11.Address,
				param12.Address,
				param15.Address,
				param14.Address,
				param13.Address,
				param16.Address,
				param18.Address
			}),
			new MetaParamItem(1135u, "Drum Hall", tag3, new ParamAddress[12]
			{
				param.Address,
				base.ReverbMidRtParam.Address,
				param5.Address,
				param9.Address,
				param10.Address,
				param11.Address,
				param12.Address,
				param15.Address,
				param14.Address,
				param13.Address,
				param16.Address,
				param18.Address
			}),
			new MetaParamItem(1136u, "Vocal Hall", tag4, new ParamAddress[12]
			{
				param2.Address,
				base.ReverbMidRtParam.Address,
				param3.Address,
				param9.Address,
				param10.Address,
				param11.Address,
				param12.Address,
				param15.Address,
				param14.Address,
				param13.Address,
				param16.Address,
				param18.Address
			}),
			new MetaParamItem(1138u, "Small Plate", tag5, new ParamAddress[12]
			{
				param.Address,
				base.ReverbMidRtParam.Address,
				param3.Address,
				param9.Address,
				param10.Address,
				param11.Address,
				param12.Address,
				param15.Address,
				param14.Address,
				param13.Address,
				param19.Address,
				param20.Address
			}),
			new MetaParamItem(1137u, "Large Plate", tag6, new ParamAddress[12]
			{
				param2.Address,
				base.ReverbMidRtParam.Address,
				param4.Address,
				param9.Address,
				param10.Address,
				param11.Address,
				param12.Address,
				param15.Address,
				param14.Address,
				param13.Address,
				param19.Address,
				param20.Address
			}),
			new MetaParamItem(1139u, "Drum Plate", tag7, new ParamAddress[12]
			{
				param.Address,
				base.ReverbMidRtParam.Address,
				param5.Address,
				param9.Address,
				param10.Address,
				param11.Address,
				param12.Address,
				param15.Address,
				param14.Address,
				param13.Address,
				param19.Address,
				param20.Address
			}),
			new MetaParamItem(1140u, "Vocal Plate", tag8, new ParamAddress[12]
			{
				param2.Address,
				base.ReverbMidRtParam.Address,
				param3.Address,
				param9.Address,
				param10.Address,
				param11.Address,
				param12.Address,
				param15.Address,
				param14.Address,
				param13.Address,
				param19.Address,
				param20.Address
			}),
			new MetaParamItem(1141u, "Chamber", tag9, new ParamAddress[12]
			{
				param.Address,
				base.ReverbMidRtParam.Address,
				param6.Address,
				param9.Address,
				param10.Address,
				param11.Address,
				param12.Address,
				param15.Address,
				param14.Address,
				param13.Address,
				param17.Address,
				param18.Address
			}),
			new MetaParamItem(1142u, "Room", tag10, new ParamAddress[9]
			{
				param.Address,
				base.ReverbMidRtParam.Address,
				param13.Address,
				param9.Address,
				param10.Address,
				param11.Address,
				param12.Address,
				param17.Address,
				param18.Address
			}),
			new MetaParamItem(1143u, "Ambience", new ParamAddress[7] { param.Address, param7.Address, param13.Address, param9.Address, param10.Address, param11.Address, param12.Address }),
			new MetaParamItem(1130u, "Gated Reverb", new ParamAddress[3] { param2.Address, param8.Address, param13.Address }),
			new MetaParamItem(1131u, "Reverse Reverb", new ParamAddress[3] { param2.Address, param8.Address, param13.Address }),
			new MetaParamItem(1132u, "Spring", new ParamAddress[3]
			{
				param.Address,
				base.SpringDecayParam.Address,
				param21.Address
			}),
			new MetaParamItem(1038u, "Studio Delay", new ParamAddress[7]
			{
				base.DelayTempoShortParam.Address,
				base.DelayRangeParam.Address,
				param22.Address,
				param23.Address,
				param24.Address,
				param25.Address,
				param26.Address
			}),
			new MetaParamItem(1039u, "Mono Delay", new ParamAddress[8]
			{
				base.DelayTempoLongParam.Address,
				base.DelayRangeParam.Address,
				param22.Address,
				param23.Address,
				param24.Address,
				param25.Address,
				param26.Address,
				param27.Address
			}),
			new MetaParamItem(1040u, "Pong Delay", new ParamAddress[9]
			{
				base.DelayTempoLongParam.Address,
				base.DelayRangeParam.Address,
				param22.Address,
				param23.Address,
				param24.Address,
				param25.Address,
				param26.Address,
				param28.Address,
				param29.Address
			}),
			new MetaParamItem(1041u, "2-Tap Delay", new ParamAddress[10]
			{
				base.DelayTempoShortParam.Address,
				base.DelayRangeParam.Address,
				param22.Address,
				param30.Address,
				param31.Address,
				param32.Address,
				param33.Address,
				param34.Address,
				param35.Address,
				param38.Address
			}),
			new MetaParamItem(1042u, "Mod Delay", new ParamAddress[6]
			{
				base.DelayTempoShortParam.Address,
				base.DelayRangeParam.Address,
				param22.Address,
				param23.Address,
				param24.Address,
				param36.Address
			}),
			new MetaParamItem(1043u, "Tape Delay", new ParamAddress[5]
			{
				base.DelayTempoLongParam.Address,
				base.DelayRangeParam.Address,
				param22.Address,
				param27.Address,
				param37.Address
			}),
			new MetaParamItem(1044u, "Reverse Delay", new ParamAddress[5]
			{
				base.DelayTempoShortParam.Address,
				base.DelayRangeParam.Address,
				param22.Address,
				param27.Address,
				param37.Address
			}),
			new MetaParamItem(881u, "Chorus", new ParamAddress[6] { param39.Address, param40.Address, param41.Address, param44.Address, param42.Address, param43.Address }),
			new MetaParamItem(882u, "Flanger", new ParamAddress[6] { param45.Address, param46.Address, param47.Address, param49.Address, param48.Address, param50.Address }),
			new MetaParamItem(883u, "Phaser", new ParamAddress[5] { param51.Address, param52.Address, param53.Address, param55.Address, param54.Address }),
			new MetaParamItem(884u, "Tremolo/Pan", new ParamAddress[4] { param56.Address, param57.Address, param58.Address, param59.Address }),
			new MetaParamItem(885u, "Rotary", new ParamAddress[8] { param60.Address, param61.Address, param62.Address, param63.Address, param64.Address, param65.Address, param66.Address, param67.Address }),
			new MetaParamItem(886u, "Vibrato", new ParamAddress[4] { param68.Address, param69.Address, param70.Address, param71.Address }),
			new MetaParamItem(887u, "Pitch Shift", new ParamAddress[8] { param72.Address, param73.Address, param74.Address, param76.Address, param77.Address, param78.Address, param75.Address, param79.Address }),
			new MetaParamItem(888u, "Detune", new ParamAddress[8] { param80.Address, param81.Address, param82.Address, param84.Address, param85.Address, param86.Address, param83.Address, param87.Address }),
			new MetaParamItem(1408u, "De Esser", new ParamAddress[3] { param88.Address, param89.Address, param90.Address }),
			new MetaParamItem(194u, "Compressor", new ParamAddress[6] { param92.Address, param91.Address, param93.Address, param94.Address, param95.Address, param96.Address })
		}));
		UpdateMidRtConverter();
	}
}
