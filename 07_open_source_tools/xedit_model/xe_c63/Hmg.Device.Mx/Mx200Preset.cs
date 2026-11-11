using System;
using System.Collections;
using System.Runtime.InteropServices;
using Hmg.Effect;
using Hmg.Parameter;

namespace Hmg.Device.Mx;

public class Mx200Preset : XPreset
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private struct Mx200DecayTimeCoefs
	{
		public static readonly DecayTimeCoefs SmallHall = new DecayTimeCoefs(16f, 0.41163516f, 0.76622045f);

		public static readonly DecayTimeCoefs LargeHall = new DecayTimeCoefs(24f, 0.56517977f, 0.90928024f);

		public static readonly DecayTimeCoefs SmallPlate = new DecayTimeCoefs(12f, 0.64158803f, 0.8009919f);

		public static readonly DecayTimeCoefs LargePlate = new DecayTimeCoefs(20f, 0.5992435f, 0.88599956f);

		public static readonly DecayTimeCoefs Room = new DecayTimeCoefs(16f, 0.16944352f, 0.66386944f);

		public static readonly DecayTimeCoefs Chamber = new DecayTimeCoefs(12f, 0.2641002f, 0.7517844f);

		public static readonly DecayTimeCoefs VocalHall = new DecayTimeCoefs(24f, 0.2641002f, 0.840579f);

		public static readonly DecayTimeCoefs VocalPlate = new DecayTimeCoefs(12f, 0.60696447f, 0.8791078f);

		public static readonly DecayTimeCoefs DrumHall = new DecayTimeCoefs(24f, 0.31942815f, 0.81896496f);

		public static readonly DecayTimeCoefs DrumPlate = new DecayTimeCoefs(16f, 0.5139068f, 0.9043986f);

		public static readonly DecayTimeCoefs Ambience = new DecayTimeCoefs(8f, 0.2641002f, 0.5870938f);

		public static readonly DecayTimeCoefs Studio = new DecayTimeCoefs(12f, 0.2641002f, 0.56517977f);

		public static readonly DecayTimeCoefs Arena = new DecayTimeCoefs(24f, 0.6955055f, 0.95129746f);

		public static readonly DecayTimeCoefs Spring = new DecayTimeCoefs(29f, 0.41194928f, 0.8096478f);
	}

	private const int _tempoCoefParamUnityValue = 36;

	private const int _baseSampleRate = 48000;

	public new const int MaxNameLength = 16;

	private Param[] _proc1DynamicParams;

	private Param[] _proc2DynamicParams;

	private DecayTimeConverter _revDecayExpConverterProc1;

	private DecayTimeConverter _revDecayExpConverterProc2;

	private UserParamConverter _delayTimeCoefConverterProc1;

	private UserParamConverter _delayTimeCoefConverterProc2;

	private Hashtable _dynamicParamIndices;

	public bool IsProcessor1TempoActive => IsProcessor1DelayActive;

	public bool IsProcessor2TempoActive => IsProcessor2DelayActive;

	public bool IsProcessor1DelayActive
	{
		get
		{
			Param param = base.Params[new ParamAddress(ParamID.EffectType_1, 2)];
			return IsMx200DelayType((EffectType)param.RawValue);
		}
	}

	public bool IsProcessor2DelayActive
	{
		get
		{
			Param param = base.Params[new ParamAddress(ParamID.EffectType_1, 3)];
			return IsMx200DelayType((EffectType)param.RawValue);
		}
	}

	public bool IsProcessor1DelayTimeScalarValid
	{
		get
		{
			ParamAddress paramAddress = new ParamAddress(ParamID.DelayTimeCoef_p25_2, 2);
			Param coefParam = base.Params[paramAddress];
			Param effectParam = GetEffectParam(Mx200DynamicParamIndex.Tempo, 2);
			float num = CalcDelayTime(coefParam, effectParam);
			float num2 = effectParam.MaxIndexedValue;
			return num <= num2;
		}
	}

	public bool IsProcessor2DelayTimeScalarValid
	{
		get
		{
			ParamAddress paramAddress = new ParamAddress(ParamID.DelayTimeCoef_p25_2, 3);
			Param coefParam = base.Params[paramAddress];
			Param effectParam = GetEffectParam(Mx200DynamicParamIndex.Tempo, 3);
			float num = CalcDelayTime(coefParam, effectParam);
			float num2 = effectParam.MaxIndexedValue;
			return num <= num2;
		}
	}

	public override bool HasModifiers => false;

	private float Processor1ActualDelayTime
	{
		get
		{
			if (!IsProcessor1DelayActive)
			{
				throw new InvalidOperationException("Delay effect is not active");
			}
			ParamAddress paramAddress = new ParamAddress(ParamID.DelayTimeCoef_p25_2, 2);
			Param coefParam = base.Params[paramAddress];
			Param effectParam = GetEffectParam(Mx200DynamicParamIndex.Tempo, 2);
			float val = CalcDelayTime(coefParam, effectParam);
			float val2 = effectParam.MaxIndexedValue;
			return Math.Min(val2, val);
		}
	}

	private float Processor2ActualDelayTime
	{
		get
		{
			if (!IsProcessor2DelayActive)
			{
				throw new InvalidOperationException("Delay effect is not active");
			}
			ParamAddress paramAddress = new ParamAddress(ParamID.DelayTimeCoef_p25_2, 3);
			Param coefParam = base.Params[paramAddress];
			Param effectParam = GetEffectParam(Mx200DynamicParamIndex.Tempo, 3);
			float val = CalcDelayTime(coefParam, effectParam);
			float val2 = effectParam.MaxIndexedValue;
			return Math.Min(val2, val);
		}
	}

	public Mx200Preset()
		: base(100, 16, "http://www.lexiconpro.com/xml/preset")
	{
		_dynamicParamIndices = new Hashtable(90);
		ParamConverter paramConverter = new ValuePrmConverter(0f, 99f, 1f);
		ParamConverter converter = new TablePrmConverter(new string[2] { "Bypassed", "Enabled" });
		_revDecayExpConverterProc1 = new DecayTimeConverter(0u, 99u, 48000, "F0", "F2");
		_revDecayExpConverterProc2 = new DecayTimeConverter(0u, 99u, 48000, "F0", "F2");
		ParamConverter converter2 = new ValuePrmConverter(0f, 100f, 1f, "ms");
		ParamConverter paramConverter2 = new ValuePrmConverter(0f, 49f, 1f, "ms");
		ParamConverter paramConverter3 = new ValuePrmConverter(paramConverter2.RangeMax + 1, 50f, 100f, 2f, "", "", "ms", "");
		ParamConverter paramConverter4 = new ValuePrmConverter(paramConverter3.RangeMax + 1, 105f, 200f, 5f, "", "", "ms", "");
		ParamConverter[] converters = new ParamConverter[3] { paramConverter2, paramConverter3, paramConverter4 };
		ParamConverter converter3 = new ValuePrmConverter(200f, 800f, 10f, "ms");
		_delayTimeCoefConverterProc1 = new UserParamConverter(0u, 72u, DelayTimeCoefParam2String);
		_delayTimeCoefConverterProc2 = new UserParamConverter(0u, 72u, DelayTimeCoefParam2String);
		ParamConverter[] converters2 = new ParamConverter[2]
		{
			paramConverter,
			new TablePrmConverter(paramConverter.RangeMax + 1, new string[1] { "R-Hold" })
		};
		ParamConverter converter4 = new ValuePrmConverter(0f, 5000f, 1f);
		ParamConverter converter5 = new ValuePrmConverter(0f, 2500f, 1f);
		ParamConverter paramConverter5 = new ValuePrmConverter(-70f, 0f, 1f, "dB");
		ParamConverter converter6 = new TablePrmConverter(new string[23]
		{
			"1:12", "1:6", "1:4", "1:3", "5:12", "1:2", "7:12", "2:3", "3:4", "5:6",
			"11:12", "1:1", "12:11", "6:5", "4:3", "3:2", "12:7", "2:1", "12:5", "3:1",
			"4:1", "6:1", "12:1 "
		});
		ParamConverter converter7 = paramConverter;
		new TablePrmConverter(new string[4] { "1", "2", "4", "8" });
		ParamConverter converter8 = new ValuePrmConverter(0f, 24f, 1f, "semi");
		ParamConverter converter9 = new TablePrmConverter(new string[2] { "Down", "Up" });
		ParamConverter converter10 = new TablePrmConverter(new string[56]
		{
			"1600Hz", "1680Hz", "1760Hz", "1840Hz", "1920Hz", "2000Hz", "2100Hz", "2200Hz", "2300Hz", "2400Hz",
			"2500Hz", "2630Hz", "2760Hz", "2890Hz", "3020Hz", "3150Hz", "3320Hz", "3490Hz", "3660Hz", "3830Hz",
			"4000Hz", "4200Hz", "4400Hz", "4600Hz", "4800Hz", "5000Hz", "5260Hz", "5520Hz", "5780Hz", "6040Hz",
			"6300Hz", "6640Hz", "6980Hz", "7320Hz", "7660Hz", "8000Hz", "8400Hz", "8800Hz", "9200Hz", "9600Hz",
			"10kHz", "10.5kHz", "11kHz", "11.5kHz", "12kHz", "12.5kHz", "13.2kHz", "13.9kHz", "14.6kHz", "15.3kHz",
			"16kHz", "16.8kHz", "17.6kHz", "18.4kHz", "19.2kHz", "20kHz"
		});
		ParamConverter converter11 = new ValuePrmConverter(-24f, 24f, 1f, "cents");
		ParamConverter paramConverter6 = new TablePrmConverter(new string[12]
		{
			"1.2:1", "1.5:1", "1.8:1", "2.0:1", "2.5:1", "3:1", "4:1", "5:1", "8:1", "10:1",
			"20:1", "Inf:1"
		});
		ParamConverter converter12 = new TablePrmConverter(new string[41]
		{
			"1600Hz", "1680Hz", "1760Hz", "1840Hz", "1920Hz", "2000Hz", "2100Hz", "2200Hz", "2300Hz", "2400Hz",
			"2500Hz", "2630Hz", "2760Hz", "2890Hz", "3020Hz", "3150Hz", "3320Hz", "3490Hz", "3660Hz", "3830Hz",
			"4000Hz", "4200Hz", "4400Hz", "4600Hz", "4800Hz", "5000Hz", "5260Hz", "5520Hz", "5780Hz", "6040Hz",
			"6300Hz", "6640Hz", "6980Hz", "7320Hz", "7660Hz", "8000Hz", "8400Hz", "8800Hz", "9200Hz", "9600Hz",
			"10kHz"
		});
		ParamConverter converter13 = new TablePrmConverter(new string[6] { "1/4 Oct", "1/8 Oct", "1/12 Oct", "1/16 Oct", "1/20 Oct", "1/24 Oct" });
		ParamConverter converter14 = paramConverter5;
		ParamConverter converter15 = paramConverter6;
		ParamConverter converter16 = new ValuePrmConverter(0f, 12f, 1f, "dB");
		Param param = new Param(new ParamAddress(ParamID.EffectsConfig_1, 1), "Effects Routing", new TablePrmConverter(new string[4] { "Dual Mono", "Cascade", "Dual Stereo", "Mono Split" }));
		base.Params.AddParam(param);
		for (byte b = 2; b <= 3; b++)
		{
			ParamConverter converter17 = ((b != 2) ? _revDecayExpConverterProc2 : _revDecayExpConverterProc1);
			Param param2 = new Param(new ParamAddress(ParamID.ReverbPredly_0_100ms, b), "Pre Delay", converter2);
			base.Params.AddParam(param2);
			Param param3 = new Param(new ParamAddress(ParamID.ReverbPredly_0_200ms, b), "Pre Delay", converters);
			base.Params.AddParam(param3);
			Param param4 = new Param(new ParamAddress(ParamID.ReverbDecayExpDependent_1, b), "Decay Time", converter17);
			base.Params.AddParam(param4);
			Param param5 = new Param(new ParamAddress(ParamID.ReverbDecayLin_200_800ms, b), "Decay Time", converter3);
			base.Params.AddParam(param5);
			Param param6 = new Param(new ParamAddress(ParamID.ReverbLiveliness_0_99, b), "Liveliness", paramConverter);
			base.Params.AddParam(param6);
			Param param7 = new Param(new ParamAddress(ParamID.ReverbDiffusion_0_99, b), "Diffusion", paramConverter);
			base.Params.AddParam(param7);
			Param param8 = new Param(new ParamAddress(ParamID.ReverbBoing_0_99, b), "Boing", paramConverter);
			base.Params.AddParam(param8);
			ParamConverter converter18 = ((b != 2) ? _delayTimeCoefConverterProc2 : _delayTimeCoefConverterProc1);
			Param param9 = new Param(new ParamAddress(ParamID.DelayTapTime_0_2500ms, b), "Tempo", converter5);
			param9.ValueChanged += delayTapTime_ValueChanged;
			base.Params.AddParam(param9);
			Param param10 = new Param(new ParamAddress(ParamID.DelayTapTime_0_5s, b), "Tempo", converter4);
			param10.ValueChanged += delayTapTime_ValueChanged;
			base.Params.AddParam(param10);
			Param param11 = new Param(new ParamAddress(ParamID.DelayTimeCoef_p25_2, b), "Time Range", converter18);
			base.Params.AddParam(param11);
			Param param12 = new Param(new ParamAddress(ParamID.DelayFeedback_0_99, b), "Feedback", paramConverter);
			base.Params.AddParam(param12);
			Param param13 = new Param(new ParamAddress(ParamID.DelayFeedback_0_RHold, b), "Feedback", converters2);
			base.Params.AddParam(param13);
			Param param14 = new Param(new ParamAddress(ParamID.DelayDuckThresh_n70_0dB, b), "Duck Thresh", paramConverter5);
			base.Params.AddParam(param14);
			Param param15 = new Param(new ParamAddress(ParamID.DelaySmear_0_99, b), "Smear", paramConverter);
			base.Params.AddParam(param15);
			Param param16 = new Param(new ParamAddress(ParamID.DelayTapRatio_1x12_12x1, b), "Tap Ratio", converter6);
			base.Params.AddParam(param16);
			Param param17 = new Param(new ParamAddress(ParamID.DelayModDepth_0_99, b), "Depth", paramConverter);
			base.Params.AddParam(param17);
			Param param18 = new Param(new ParamAddress(ParamID.ChorusSpeed_0_99, b), "Speed", converter7);
			base.Params.AddParam(param18);
			Param param19 = new Param(new ParamAddress(ParamID.ChorusDepth_0_99, b), "Depth", paramConverter);
			base.Params.AddParam(param19);
			Param param20 = new Param(new ParamAddress(ParamID.ChorusVoices_0_99, b), "Voices", paramConverter);
			base.Params.AddParam(param20);
			Param param21 = new Param(new ParamAddress(ParamID.FlangerMixDeprecated_0_99, b), "Speed", paramConverter);
			base.Params.AddParam(param21);
			Param param22 = new Param(new ParamAddress(ParamID.FlangerDepth_0_99, b), "Depth", paramConverter);
			base.Params.AddParam(param22);
			Param param23 = new Param(new ParamAddress(ParamID.FlangerRegen_0_99, b), "Regen", paramConverter);
			base.Params.AddParam(param23);
			Param param24 = new Param(new ParamAddress(ParamID.PhaserSpeed_1_99, b), "Speed", paramConverter);
			base.Params.AddParam(param24);
			Param param25 = new Param(new ParamAddress(ParamID.PhaserDepth_1_99, b), "Depth", paramConverter);
			base.Params.AddParam(param25);
			Param param26 = new Param(new ParamAddress(ParamID.PhaserRegen_0_99, b), "Regen", paramConverter);
			base.Params.AddParam(param26);
			Param param27 = new Param(new ParamAddress(ParamID.TremSpeed_0_99, b), "Speed", paramConverter);
			base.Params.AddParam(param27);
			Param param28 = new Param(new ParamAddress(ParamID.TremDepth_0_99, b), "Depth", paramConverter);
			base.Params.AddParam(param28);
			Param param29 = new Param(new ParamAddress(ParamID.TremPhase_0_99, b), "Phase", paramConverter);
			base.Params.AddParam(param29);
			Param param30 = new Param(new ParamAddress(ParamID.RotarySpeed_0_99, b), "Speed", paramConverter);
			base.Params.AddParam(param30);
			Param param31 = new Param(new ParamAddress(ParamID.RotaryDoppler_0_99, b), "Doppler", paramConverter);
			base.Params.AddParam(param31);
			Param param32 = new Param(new ParamAddress(ParamID.RotarySpread_0_99, b), "Spread", paramConverter);
			base.Params.AddParam(param32);
			Param param33 = new Param(new ParamAddress(ParamID.VibSpeed_0_99, b), "Speed", paramConverter);
			base.Params.AddParam(param33);
			Param param34 = new Param(new ParamAddress(ParamID.VibDepth_0_99, b), "Depth", paramConverter);
			base.Params.AddParam(param34);
			Param param35 = new Param(new ParamAddress(ParamID.VibPhase_0_99, b), "Phase", paramConverter);
			base.Params.AddParam(param35);
			Param param36 = new Param(new ParamAddress(ParamID.PitchAmount_0_24semi, b), "Shift Amount", converter8);
			base.Params.AddParam(param36);
			Param param37 = new Param(new ParamAddress(ParamID.PitchDirection_Dn_Up, b), "Down/Up", converter9);
			base.Params.AddParam(param37);
			Param param38 = new Param(new ParamAddress(ParamID.PitchLPFreq_1600Hz_20k, b), "High Cut", converter10);
			base.Params.AddParam(param38);
			Param param39 = new Param(new ParamAddress(ParamID.DetuneAmountVoice1_n24_24, b), "Amount 1", converter11);
			base.Params.AddParam(param39);
			Param param40 = new Param(new ParamAddress(ParamID.DetuneAmountVoice2_n24_24, b), "Amount 2", converter11);
			base.Params.AddParam(param40);
			Param param41 = new Param(new ParamAddress(ParamID.DetuneSpread_0_99, b), "Spread", paramConverter);
			base.Params.AddParam(param41);
			Param param42 = new Param(new ParamAddress(ParamID.DeEsserRatio_1, b), "Ratio", paramConverter6);
			base.Params.AddParam(param42);
			Param param43 = new Param(new ParamAddress(ParamID.DeEsserFreq_1600Hz_10k, b), "Frequency", converter12);
			base.Params.AddParam(param43);
			Param param44 = new Param(new ParamAddress(ParamID.DeEsserBW_4th_24thOct, b), "Bandwidth", converter13);
			base.Params.AddParam(param44);
			Param param45 = new Param(new ParamAddress(ParamID.CompThresh_n70_0dB, b), "Threshold", converter14);
			base.Params.AddParam(param45);
			Param param46 = new Param(new ParamAddress(ParamID.CompRatio_1, b), "Ratio", converter15);
			base.Params.AddParam(param46);
			Param param47 = new Param(new ParamAddress(ParamID.CompGain_0_12dB, b), "Gain", converter16);
			base.Params.AddParam(param47);
			Param param48 = new Param(new ParamAddress(ParamID.EffectMix_1, b), "Effects Mix", paramConverter);
			base.Params.AddParam(param48);
			Param param49 = new Param(new ParamAddress(ParamID.EffectBypass_1, b), "Effects Bypass", converter);
			base.Params.AddParam(param49);
			MetaParam metaParam = new MetaParam(new ParamAddress(ParamID.EffectType_1, b), "Effect", new ComplexParamConverter(new MetaParamItem[32]
			{
				new MetaParamItem(1117u, "Small Hall", Mx200DecayTimeCoefs.SmallHall, new ParamAddress[3] { param2.Address, param4.Address, param6.Address }),
				new MetaParamItem(1118u, "Large Hall", Mx200DecayTimeCoefs.LargeHall, new ParamAddress[3] { param3.Address, param4.Address, param6.Address }),
				new MetaParamItem(1119u, "Small Plate", Mx200DecayTimeCoefs.SmallPlate, new ParamAddress[3] { param2.Address, param4.Address, param6.Address }),
				new MetaParamItem(1120u, "Large Plate", Mx200DecayTimeCoefs.LargePlate, new ParamAddress[3] { param3.Address, param4.Address, param6.Address }),
				new MetaParamItem(1122u, "Room", Mx200DecayTimeCoefs.Room, new ParamAddress[3] { param2.Address, param4.Address, param6.Address }),
				new MetaParamItem(1121u, "Chamber", Mx200DecayTimeCoefs.Chamber, new ParamAddress[3] { param2.Address, param4.Address, param6.Address }),
				new MetaParamItem(1130u, "Gated Reverb", new ParamAddress[3] { param3.Address, param5.Address, param7.Address }),
				new MetaParamItem(1131u, "Reverse Reverb", new ParamAddress[3] { param3.Address, param5.Address, param7.Address }),
				new MetaParamItem(1125u, "Vocal Hall", Mx200DecayTimeCoefs.VocalHall, new ParamAddress[3] { param3.Address, param4.Address, param6.Address }),
				new MetaParamItem(1126u, "Vocal Plate", Mx200DecayTimeCoefs.VocalPlate, new ParamAddress[3] { param3.Address, param4.Address, param6.Address }),
				new MetaParamItem(1127u, "Drum Hall", Mx200DecayTimeCoefs.DrumHall, new ParamAddress[3] { param2.Address, param4.Address, param6.Address }),
				new MetaParamItem(1128u, "Drum Plate", Mx200DecayTimeCoefs.DrumPlate, new ParamAddress[3] { param2.Address, param4.Address, param6.Address }),
				new MetaParamItem(1124u, "Ambience", Mx200DecayTimeCoefs.Ambience, new ParamAddress[3] { param2.Address, param4.Address, param6.Address }),
				new MetaParamItem(1123u, "Studio", Mx200DecayTimeCoefs.Studio, new ParamAddress[3] { param2.Address, param4.Address, param6.Address }),
				new MetaParamItem(1129u, "Arena", Mx200DecayTimeCoefs.Arena, new ParamAddress[3] { param3.Address, param4.Address, param6.Address }),
				new MetaParamItem(1132u, "Spring", Mx200DecayTimeCoefs.Spring, new ParamAddress[3] { param2.Address, param4.Address, param8.Address }),
				new MetaParamItem(1032u, "Studio Delay", new ParamAddress[4] { param11.Address, param13.Address, param14.Address, param9.Address }),
				new MetaParamItem(1033u, "Digital Delay", new ParamAddress[4] { param11.Address, param13.Address, param14.Address, param10.Address }),
				new MetaParamItem(1034u, "Tape Delay", new ParamAddress[4] { param11.Address, param12.Address, param15.Address, param10.Address }),
				new MetaParamItem(1035u, "Pong Delay", new ParamAddress[4] { param11.Address, param13.Address, param16.Address, param10.Address }),
				new MetaParamItem(1036u, "Mod Delay", new ParamAddress[4] { param11.Address, param12.Address, param17.Address, param9.Address }),
				new MetaParamItem(1037u, "Reverse Delay", new ParamAddress[4] { param11.Address, param12.Address, param15.Address, param9.Address }),
				new MetaParamItem(1408u, "De Esser", new ParamAddress[3] { param42.Address, param43.Address, param44.Address }),
				new MetaParamItem(193u, "Compressor", new ParamAddress[3] { param45.Address, param46.Address, param47.Address }),
				new MetaParamItem(872u, "Chorus", new ParamAddress[3] { param18.Address, param19.Address, param20.Address }),
				new MetaParamItem(873u, "Flanger", new ParamAddress[3] { param21.Address, param22.Address, param23.Address }),
				new MetaParamItem(874u, "Phaser", new ParamAddress[3] { param24.Address, param25.Address, param26.Address }),
				new MetaParamItem(875u, "Tremolo/Panner", new ParamAddress[3] { param27.Address, param28.Address, param29.Address }),
				new MetaParamItem(876u, "Rotary Speaker", new ParamAddress[3] { param30.Address, param31.Address, param32.Address }),
				new MetaParamItem(877u, "Vibrato", new ParamAddress[3] { param33.Address, param34.Address, param35.Address }),
				new MetaParamItem(878u, "Pitch Shifter", new ParamAddress[3] { param36.Address, param37.Address, param38.Address }),
				new MetaParamItem(879u, "Detune", new ParamAddress[3] { param39.Address, param40.Address, param41.Address })
			}), base.Params);
			base.Params.AddParam(metaParam);
			metaParam.ValueChanged += fxTypeParam_ValueChanged;
			foreach (MetaParamItem item in ((ComplexParamConverter)metaParam.Converters[0]).Items)
			{
				for (int i = 0; i < item.AssociatedParamAddresses.Count; i++)
				{
					ParamAddress paramAddress = item.AssociatedParamAddresses[i];
					Param key = base.Params[paramAddress];
					if (!_dynamicParamIndices.Contains(key))
					{
						_dynamicParamIndices.Add(key, i);
					}
				}
			}
			if (b == 2)
			{
				_proc1DynamicParams = metaParam.GetAssociatedParams();
			}
			else
			{
				_proc2DynamicParams = metaParam.GetAssociatedParams();
			}
			UpdateDynamicParams(metaParam);
		}
	}

	public Param GetEffectParam(Mx200DynamicParamIndex index, byte group)
	{
		return group switch
		{
			2 => _proc1DynamicParams[(int)index], 
			3 => _proc2DynamicParams[(int)index], 
			_ => throw new ArgumentException("Must specify processor 1 or 2"), 
		};
	}

	private bool IsMx200DelayType(EffectType fxType)
	{
		switch (fxType)
		{
		case EffectType.DelayTypeStudio_1:
		case EffectType.DelayTypeDigital_3:
		case EffectType.DelayTypeTape_1:
		case EffectType.DelayTypePong_2:
		case EffectType.DelayTypeModulated_1:
		case EffectType.DelayTypeReverse_1:
			return true;
		default:
			return false;
		}
	}

	public int GetEffectParamIndex(Param param)
	{
		return (int)_dynamicParamIndices[param];
	}

	private void UpdateDynamicParams(MetaParam fxTypeParam)
	{
		Param[] associatedParams = fxTypeParam.GetAssociatedParams();
		if (fxTypeParam.Address.Position == 2)
		{
			_proc1DynamicParams = associatedParams;
			if (fxTypeParam.SelectedItem.Tag != null)
			{
				_revDecayExpConverterProc1.DecayTimeCoefs = (DecayTimeCoefs)fxTypeParam.SelectedItem.Tag;
			}
		}
		else
		{
			_proc2DynamicParams = associatedParams;
			if (fxTypeParam.SelectedItem.Tag != null)
			{
				_revDecayExpConverterProc2.DecayTimeCoefs = (DecayTimeCoefs)fxTypeParam.SelectedItem.Tag;
			}
		}
	}

	private void fxTypeParam_ValueChanged(object sender, EventArgs e)
	{
		UpdateDynamicParams((MetaParam)sender);
	}

	private float CalcDelayTime(Param coefParam, Param tempoParam)
	{
		_ = tempoParam.MaxIndexedValue;
		float num = ((coefParam.IndexedValue > 36) ? ((float)coefParam.IndexedValue * 1f / 36f) : ((float)coefParam.IndexedValue * 0.75f / 36f + 0.25f));
		return num * (float)tempoParam.IndexedValue;
	}

	private string DelayTimeCoefParam2String(UserParamConverter converter, uint paramValue)
	{
		float num;
		if (converter == _delayTimeCoefConverterProc1)
		{
			num = Processor1ActualDelayTime;
		}
		else
		{
			if (converter != _delayTimeCoefConverterProc2)
			{
				throw new ArgumentException("Invalid parameter converter");
			}
			num = Processor2ActualDelayTime;
		}
		if (num >= 1000f)
		{
			return (num / 1000f).ToString("F3") + "s";
		}
		return num.ToString("F0") + "ms";
	}

	private void delayTapTime_ValueChanged(object sender, EventArgs e)
	{
		_delayTimeCoefConverterProc1.FireMappingChanged();
		_delayTimeCoefConverterProc2.FireMappingChanged();
	}
}
