using System;
using System.Runtime.InteropServices;
using Hmg.Parameter;

namespace Hmg.Device.Mx;

internal class Mx400HalfDnaEngine : Mx400FxEngineBase
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private struct RtCoefs
	{
		public static readonly DecayTimeCoefs SmallHall = new DecayTimeCoefs(16f, 0.44241855f, 0.7829788f);

		public static readonly DecayTimeCoefs LargeHall = new DecayTimeCoefs(24f, 0.59199965f, 0.9163335f);

		public static readonly DecayTimeCoefs SmallPlate = new DecayTimeCoefs(12f, 0.6651455f, 0.8155645f);

		public static readonly DecayTimeCoefs LargePlate = new DecayTimeCoefs(20f, 0.6247023f, 0.89475584f);

		public static readonly DecayTimeCoefs Room = new DecayTimeCoefs(16f, 0.19573417f, 0.68633866f);

		public static readonly DecayTimeCoefs Chamber = new DecayTimeCoefs(12f, 0.29427272f, 0.76941514f);

		public static readonly DecayTimeCoefs VocalHall = new DecayTimeCoefs(24f, 0.29427272f, 0.8525238f);

		public static readonly DecayTimeCoefs VocalPlate = new DecayTimeCoefs(12f, 0.63209337f, 0.8883594f);

		public static readonly DecayTimeCoefs DrumHall = new DecayTimeCoefs(24f, 0.35046354f, 0.8323625f);

		public static readonly DecayTimeCoefs DrumPlate = new DecayTimeCoefs(16f, 0.5424691f, 0.9118127f);

		public static readonly DecayTimeCoefs Ambience = new DecayTimeCoefs(8f, 0.29427272f, 0.61305577f);

		public static readonly DecayTimeCoefs Studio = new DecayTimeCoefs(12f, 0.29427272f, 0.59199965f);

		public static readonly DecayTimeCoefs Arena = new DecayTimeCoefs(24f, 0.7163308f, 0.9551644f);
	}

	private UserParamConverter _delayTimeCoefConverter;

	public override ModifierAssignParam[] KnobAssignParams => new ModifierAssignParam[0];

	public Mx400HalfDnaEngine(MetaParam fxTypeParam, byte position, ParamCollection prms, Param globalTempoModeParam)
		: base(fxTypeParam, position, prms, globalTempoModeParam)
	{
		ParamConverter paramConverter = new ValuePrmConverter(0f, 99f, 1f);
		ParamConverter converter = new ValuePrmConverter(0f, 100f, 1f, "ms");
		ParamConverter paramConverter2 = new ValuePrmConverter(0f, 49f, 1f, "ms");
		ParamConverter paramConverter3 = new ValuePrmConverter(paramConverter2.RangeMax + 1, 50f, 100f, 2f, "", "", "ms", "");
		ParamConverter paramConverter4 = new ValuePrmConverter(paramConverter3.RangeMax + 1, 105f, 200f, 5f, "", "", "ms", "");
		ParamConverter converter2 = new ValuePrmConverter(200f, 800f, 10f, "ms");
		_delayTimeCoefConverter = new UserParamConverter(0u, 72u, DelayTimeParam2String);
		ParamConverter[] converters = new ParamConverter[2]
		{
			paramConverter,
			new TablePrmConverter(paramConverter.RangeMax + 1, new string[1] { "R-Hold" })
		};
		new ValuePrmConverter(0f, 5000f, 1f);
		new ValuePrmConverter(0f, 2500f, 1f);
		ParamConverter paramConverter5 = new ValuePrmConverter(-70f, 0f, 1f, "dB");
		ParamConverter converter3 = new TablePrmConverter(new string[23]
		{
			"1:12", "1:6", "1:4", "1:3", "5:12", "1:2", "7:12", "2:3", "3:4", "5:6",
			"11:12", "1:1", "12:11", "6:5", "4:3", "3:2", "12:7", "2:1", "12:5", "3:1",
			"4:1", "6:1", "12:1 "
		});
		ParamConverter converter4 = paramConverter;
		new TablePrmConverter(new string[4] { "1", "2", "4", "8" });
		ParamConverter converter5 = new ValuePrmConverter(0f, 24f, 1f, "semi");
		ParamConverter converter6 = new TablePrmConverter(new string[2] { "Down", "Up" });
		ParamConverter converter7 = new TablePrmConverter(new string[56]
		{
			"1.60kHz", "1.68kHz", "1.76kHz", "1.84kHz", "1.92kHz", "2.00kHz", "2.10kHz", "2.20kHz", "2.30kHz", "2.40kHz",
			"2.50kHz", "2.63kHz", "2.76kHz", "2.89kHz", "3.02kHz", "3.15kHz", "3.32kHz", "3.49kHz", "3.66kHz", "3.83kHz",
			"4.00kHz", "4.20kHz", "4.40kHz", "4.60kHz", "4.80kHz", "5.00kHz", "5.26kHz", "5.52kHz", "5.78kHz", "6.04kHz",
			"6.30kHz", "6.64kHz", "6.98kHz", "7.32kHz", "7.66kHz", "8.00kHz", "8.40kHz", "8.80kHz", "9.20kHz", "9.60kHz",
			"10.0kHz", "10.5kHz", "11.0kHz", "11.5kHz", "12.0kHz", "12.5kHz", "13.2kHz", "13.9kHz", "14.6kHz", "15.3kHz",
			"16.0kHz", "16.8kHz", "17.6kHz", "18.4kHz", "19.2kHz", "20.0kHz"
		});
		ParamConverter converter8 = new ValuePrmConverter(-100f, 100f, 1f, "cents");
		ParamConverter paramConverter6 = new TablePrmConverter(new string[12]
		{
			"1.2:1", "1.5:1", "1.8:1", "2.0:1", "2.5:1", "3:1", "4:1", "5:1", "8:1", "10:1",
			"20:1", "Inf:1"
		});
		ParamConverter converter9 = new TablePrmConverter(new string[41]
		{
			"1.60kHz", "1.68kHz", "1.76kHz", "1.84kHz", "1.92kHz", "2.00kHz", "2.10kHz", "2.20kHz", "2.30kHz", "2.40kHz",
			"2.50kHz", "2.63kHz", "2.76kHz", "2.89kHz", "3.02kHz", "3.15kHz", "3.32kHz", "3.49kHz", "3.66kHz", "3.83kHz",
			"4.00kHz", "4.20kHz", "4.40kHz", "4.60kHz", "4.80kHz", "5.00kHz", "5.26kHz", "5.52kHz", "5.78kHz", "6.04kHz",
			"6.30kHz", "6.64kHz", "6.98kHz", "7.32kHz", "7.66kHz", "8.00kHz", "8.40kHz", "8.80kHz", "9.20kHz", "9.60kHz",
			"10.0kHz"
		});
		ParamConverter converter10 = new TablePrmConverter(new string[6] { "1/4 Oct", "1/8 Oct", "1/12 Oct", "1/16 Oct", "1/20 Oct", "1/24 Oct" });
		ParamConverter converter11 = paramConverter5;
		ParamConverter converter12 = paramConverter6;
		ParamConverter converter13 = new ValuePrmConverter(0f, 12f, 1f, "dB");
		Param param = new Param(new ParamAddress(ParamID.ReverbPredly_0_100ms, position), "Pre Delay", converter);
		prms[param.Address] = param;
		Param param2 = new Param(new ParamAddress(ParamID.ReverbPredly_0_200ms_lin, position), "Pre Delay", new ValuePrmConverter(0f, 200f, 1f, "ms"));
		prms[param2.Address] = param2;
		Param param3 = new Param(new ParamAddress(ParamID.ReverbDecayLin_200_800ms, position), "Decay", converter2);
		prms[param3.Address] = param3;
		Param param4 = new Param(new ParamAddress(ParamID.ReverbLiveliness_0_99, position), "Liveliness", paramConverter);
		prms[param4.Address] = param4;
		Param param5 = new Param(new ParamAddress(ParamID.ReverbDiffusion_0_99, position), "Diffusion", paramConverter);
		prms[param5.Address] = param5;
		Param param6 = new Param(new ParamAddress(ParamID.ReverbBoing_0_99, position), "Boing", paramConverter);
		prms[param6.Address] = param6;
		Param param7 = new Param(new ParamAddress(ParamID.DelayFeedback_0_RHold, position), "Feedback", converters);
		prms[param7.Address] = param7;
		Param param8 = new Param(new ParamAddress(ParamID.DelayDuckThresh_n70_0dB, position), "Duck Thrs", paramConverter5);
		prms[param8.Address] = param8;
		Param param9 = new Param(new ParamAddress(ParamID.DelaySmear_0_99, position), "Smear", paramConverter);
		prms[param9.Address] = param9;
		Param param10 = new Param(new ParamAddress(ParamID.DelayTapRatio_1x12_12x1, position), "Tap Ratio", converter3);
		prms[param10.Address] = param10;
		Param param11 = new Param(new ParamAddress(ParamID.DelayModDepth_0_99, position), "Depth", paramConverter);
		prms[param11.Address] = param11;
		Param param12 = new Param(new ParamAddress(ParamID.ChorusSpeed_0_99, position), "Speed", converter4);
		prms[param12.Address] = param12;
		Param param13 = new Param(new ParamAddress(ParamID.ChorusDepth_0_99, position), "Depth", paramConverter);
		prms[param13.Address] = param13;
		Param param14 = new Param(new ParamAddress(ParamID.ChorusVoices_0_99, position), "Voices", paramConverter);
		prms[param14.Address] = param14;
		Param param15 = new Param(new ParamAddress(ParamID.FlangerMixDeprecated_0_99, position), "Speed", paramConverter);
		prms[param15.Address] = param15;
		Param param16 = new Param(new ParamAddress(ParamID.FlangerDepth_0_99, position), "Depth", paramConverter);
		prms[param16.Address] = param16;
		Param param17 = new Param(new ParamAddress(ParamID.FlangerRegen_0_99, position), "Regen", paramConverter);
		prms[param17.Address] = param17;
		Param param18 = new Param(new ParamAddress(ParamID.PhaserSpeed_1_99, position), "Speed", paramConverter);
		prms[param18.Address] = param18;
		Param param19 = new Param(new ParamAddress(ParamID.PhaserDepth_1_99, position), "Depth", paramConverter);
		prms[param19.Address] = param19;
		Param param20 = new Param(new ParamAddress(ParamID.PhaserRegen_0_99, position), "Regen", paramConverter);
		prms[param20.Address] = param20;
		Param param21 = new Param(new ParamAddress(ParamID.TremSpeed_0_99, position), "Speed", paramConverter);
		prms[param21.Address] = param21;
		Param param22 = new Param(new ParamAddress(ParamID.TremDepth_0_99, position), "Depth", paramConverter);
		prms[param22.Address] = param22;
		Param param23 = new Param(new ParamAddress(ParamID.TremPhase_0_99, position), "Phase", paramConverter);
		prms[param23.Address] = param23;
		Param param24 = new Param(new ParamAddress(ParamID.RotarySpeed_0_99, position), "Speed", paramConverter);
		prms[param24.Address] = param24;
		Param param25 = new Param(new ParamAddress(ParamID.RotaryDoppler_0_99, position), "Doppler", paramConverter);
		prms[param25.Address] = param25;
		Param param26 = new Param(new ParamAddress(ParamID.RotarySpread_0_99, position), "Spread", paramConverter);
		prms[param26.Address] = param26;
		Param param27 = new Param(new ParamAddress(ParamID.VibSpeed_0_99, position), "Speed", paramConverter);
		prms[param27.Address] = param27;
		Param param28 = new Param(new ParamAddress(ParamID.VibDepth_0_99, position), "Depth", paramConverter);
		prms[param28.Address] = param28;
		Param param29 = new Param(new ParamAddress(ParamID.VibPhase_0_99, position), "Phase", paramConverter);
		prms[param29.Address] = param29;
		Param param30 = new Param(new ParamAddress(ParamID.PitchAmount_0_24semi, position), "Shift", converter5);
		prms[param30.Address] = param30;
		Param param31 = new Param(new ParamAddress(ParamID.PitchDirection_Dn_Up, position), "Down/Up", converter6);
		prms[param31.Address] = param31;
		Param param32 = new Param(new ParamAddress(ParamID.PitchLPFreq_1600Hz_20k, position), "High Cut", converter7);
		prms[param32.Address] = param32;
		Param param33 = new Param(new ParamAddress(ParamID.DetuneAmountV1_n100_100c, position), "Shift 1", converter8);
		prms[param33.Address] = param33;
		Param param34 = new Param(new ParamAddress(ParamID.DetuneAmountV2_n100_100c, position), "Shift 2", converter8);
		prms[param34.Address] = param34;
		Param param35 = new Param(new ParamAddress(ParamID.DetuneSpread_0_99, position), "Spread", paramConverter);
		prms[param35.Address] = param35;
		Param param36 = new Param(new ParamAddress(ParamID.DeEsserRatio_1, position), "Ratio", paramConverter6);
		prms[param36.Address] = param36;
		Param param37 = new Param(new ParamAddress(ParamID.DeEsserFreq_1600Hz_10k, position), "Freq", converter9);
		prms[param37.Address] = param37;
		Param param38 = new Param(new ParamAddress(ParamID.DeEsserBW_4th_24thOct, position), "Bandwidth", converter10);
		prms[param38.Address] = param38;
		Param param39 = new Param(new ParamAddress(ParamID.CompThresh_n70_0dB, position), "Threshold", converter11);
		prms[param39.Address] = param39;
		Param param40 = new Param(new ParamAddress(ParamID.CompRatio_1, position), "Ratio", converter12);
		prms[param40.Address] = param40;
		Param param41 = new Param(new ParamAddress(ParamID.CompGain_0_12dB, position), "Gain", converter13);
		prms[param41.Address] = param41;
		fxTypeParam.Converters.Clear();
		fxTypeParam.Converters.Add(new ComplexParamConverter(new MetaParamItem[32]
		{
			new MetaParamItem(1117u, "Small Hall", RtCoefs.SmallHall, new ParamAddress[3]
			{
				param.Address,
				base.ReverbMidRtParam.Address,
				param4.Address
			}),
			new MetaParamItem(1118u, "Large Hall", RtCoefs.LargeHall, new ParamAddress[3]
			{
				param2.Address,
				base.ReverbMidRtParam.Address,
				param4.Address
			}),
			new MetaParamItem(1119u, "Small Plate", RtCoefs.SmallPlate, new ParamAddress[3]
			{
				param.Address,
				base.ReverbMidRtParam.Address,
				param4.Address
			}),
			new MetaParamItem(1120u, "Large Plate", RtCoefs.LargePlate, new ParamAddress[3]
			{
				param2.Address,
				base.ReverbMidRtParam.Address,
				param4.Address
			}),
			new MetaParamItem(1121u, "Chamber", RtCoefs.Chamber, new ParamAddress[3]
			{
				param.Address,
				base.ReverbMidRtParam.Address,
				param4.Address
			}),
			new MetaParamItem(1122u, "Room", RtCoefs.Room, new ParamAddress[3]
			{
				param.Address,
				base.ReverbMidRtParam.Address,
				param4.Address
			}),
			new MetaParamItem(1123u, "Studio", RtCoefs.Studio, new ParamAddress[3]
			{
				param.Address,
				base.ReverbMidRtParam.Address,
				param4.Address
			}),
			new MetaParamItem(1124u, "Ambience", RtCoefs.Ambience, new ParamAddress[3]
			{
				param.Address,
				base.ReverbMidRtParam.Address,
				param4.Address
			}),
			new MetaParamItem(1125u, "Vocal Hall", RtCoefs.VocalHall, new ParamAddress[3]
			{
				param2.Address,
				base.ReverbMidRtParam.Address,
				param4.Address
			}),
			new MetaParamItem(1126u, "Vocal Plate", RtCoefs.VocalPlate, new ParamAddress[3]
			{
				param2.Address,
				base.ReverbMidRtParam.Address,
				param4.Address
			}),
			new MetaParamItem(1127u, "Drum Hall", RtCoefs.DrumHall, new ParamAddress[3]
			{
				param.Address,
				base.ReverbMidRtParam.Address,
				param4.Address
			}),
			new MetaParamItem(1128u, "Drum Plate", RtCoefs.DrumPlate, new ParamAddress[3]
			{
				param.Address,
				base.ReverbMidRtParam.Address,
				param4.Address
			}),
			new MetaParamItem(1129u, "Arena", RtCoefs.Arena, new ParamAddress[3]
			{
				param2.Address,
				base.ReverbMidRtParam.Address,
				param4.Address
			}),
			new MetaParamItem(1130u, "Gated Reverb", new ParamAddress[3] { param2.Address, param3.Address, param5.Address }),
			new MetaParamItem(1131u, "Reverse Reverb", new ParamAddress[3] { param2.Address, param3.Address, param5.Address }),
			new MetaParamItem(1132u, "Spring", new ParamAddress[3]
			{
				param.Address,
				base.SpringDecayParam.Address,
				param6.Address
			}),
			new MetaParamItem(1032u, "Studio Delay", new ParamAddress[4]
			{
				base.DelayTempoShortParam.Address,
				base.DelayRangeParam.Address,
				param7.Address,
				param8.Address
			}),
			new MetaParamItem(1033u, "Mono Delay", new ParamAddress[4]
			{
				base.DelayTempoLongParam.Address,
				base.DelayRangeParam.Address,
				param7.Address,
				param8.Address
			}),
			new MetaParamItem(1034u, "Tape Delay", new ParamAddress[4]
			{
				base.DelayTempoLongParam.Address,
				base.DelayRangeParam.Address,
				param7.Address,
				param9.Address
			}),
			new MetaParamItem(1035u, "Pong Delay", new ParamAddress[4]
			{
				base.DelayTempoLongParam.Address,
				base.DelayRangeParam.Address,
				param7.Address,
				param10.Address
			}),
			new MetaParamItem(1036u, "Mod Delay", new ParamAddress[4]
			{
				base.DelayTempoShortParam.Address,
				base.DelayRangeParam.Address,
				param7.Address,
				param11.Address
			}),
			new MetaParamItem(1037u, "Reverse Delay", new ParamAddress[4]
			{
				base.DelayTempoShortParam.Address,
				base.DelayRangeParam.Address,
				param7.Address,
				param9.Address
			}),
			new MetaParamItem(872u, "Chorus", new ParamAddress[3] { param12.Address, param13.Address, param14.Address }),
			new MetaParamItem(873u, "Flanger", new ParamAddress[3] { param15.Address, param16.Address, param17.Address }),
			new MetaParamItem(874u, "Phaser", new ParamAddress[3] { param18.Address, param19.Address, param20.Address }),
			new MetaParamItem(875u, "Tremolo/Pan", new ParamAddress[3] { param21.Address, param22.Address, param23.Address }),
			new MetaParamItem(876u, "Rotary Speaker", new ParamAddress[3] { param24.Address, param25.Address, param26.Address }),
			new MetaParamItem(877u, "Vibrato", new ParamAddress[3] { param27.Address, param28.Address, param29.Address }),
			new MetaParamItem(878u, "Pitch Shift", new ParamAddress[3] { param30.Address, param31.Address, param32.Address }),
			new MetaParamItem(879u, "Detune", new ParamAddress[3] { param33.Address, param34.Address, param35.Address }),
			new MetaParamItem(1408u, "De Esser", new ParamAddress[3] { param36.Address, param37.Address, param38.Address }),
			new MetaParamItem(193u, "Compressor", new ParamAddress[3] { param39.Address, param40.Address, param41.Address })
		}));
		fxTypeParam.ValueChanged += fxTypeParam_ValueChanged;
		UpdateMidRtConverter();
		ModifierAssignParam[] knobAssignParams = base.KnobAssignParams;
		foreach (Param param42 in knobAssignParams)
		{
			param42.Active = false;
		}
	}

	private string DelayTimeParam2String(UserParamConverter converter, uint paramValue)
	{
		return "N/A";
	}

	private void delayTapTime_ValueChanged(object sender, EventArgs e)
	{
		_delayTimeCoefConverter.FireMappingChanged();
	}

	private void fxTypeParam_ValueChanged(object sender, EventArgs e)
	{
		_ = (MetaParam)sender;
	}
}
