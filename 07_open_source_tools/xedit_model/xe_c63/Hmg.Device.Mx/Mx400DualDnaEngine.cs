using Hmg.Parameter;

namespace Hmg.Device.Mx;

internal class Mx400DualDnaEngine : Mx400FxEngineBase
{
	private const float _rtMinCoef = 0.3f;

	private const float _rtMaxCoef = 0.95f;

	public Mx400DualDnaEngine(MetaParam fxTypeParam, byte position, ParamCollection prms, Param globalTempoModeParam)
		: base(fxTypeParam, position, prms, globalTempoModeParam)
	{
		ParamConverter converter = new ValuePrmConverter(0f, 99f, 1f);
		ParamConverter converter2 = new TablePrmConverter(new string[14]
		{
			"1.00kHz", "1.25kHz", "1.60kHz", "2.00kHz", "2.50kHz", "3.15kHz", "4.00kHz", "5.00kHz", "6.30kHz", "8.00kHz",
			"10.0kHz", "12.5kHz", "16.0kHz", "20.0kHz"
		});
		ParamConverter converter3 = new TablePrmConverter(new string[14]
		{
			"100Hz", "125Hz", "160Hz", "200Hz", "250Hz", "315Hz", "400Hz", "500Hz", "630Hz", "800Hz",
			"1.00kHz", "1.25kHz", "1.60kHz", "2.00kHz"
		});
		ParamConverter converter4 = new TablePrmConverter(new string[10] { "0.2 X", "0.4 X", "0.6 X", "0.8 X", "1.0 X", "1.2 X", "1.5 X", "2.0 X", "3.0 X", "4.0 X" });
		Param param = new Param(new ParamAddress(ParamID.ReverbPredly_0_200ms_lin, position), "Pre Delay", new ValuePrmConverter(0f, 200f, 1f, "ms"));
		prms.AddParam(param);
		Param param2 = new Param(new ParamAddress(ParamID.ReverbSize_4_40m, position), "Size", new ParamConverter[3]
		{
			new ValuePrmConverter(4f, 9f, 1f, "m"),
			new ValuePrmConverter(6u, 10f, 18f, 2f, "F0", "", "m", ""),
			new ValuePrmConverter(11u, 20f, 40f, 4f, "F0", "", "m", "")
		});
		prms.AddParam(param2);
		DecayTimeCoefs tag = new DecayTimeCoefs(param2, 0.3f, 0.95f);
		Param param3 = new Param(new ParamAddress(ParamID.ReverbShape_1_64, position), "Shape", new ValuePrmConverter(1f, 64f, 1f));
		prms.AddParam(param3);
		Param param4 = new Param(new ParamAddress(ParamID.ReverbSpread_0_99, position), "Spread", converter);
		prms.AddParam(param4);
		Param param5 = new Param(new ParamAddress(ParamID.ReverbRtHiCut_1k_20k, position), "RT HC", converter2);
		prms.AddParam(param5);
		Param param6 = new Param(new ParamAddress(ParamID.ReverbHiCut_1k_20k, position), "High Cut", converter2);
		prms.AddParam(param6);
		Param param7 = new Param(new ParamAddress(ParamID.ReverbDiffusion_0_99, position), "Diffusion", converter);
		prms.AddParam(param7);
		Param param8 = new Param(new ParamAddress(ParamID.ReverbBassBoost_p2_4, position), "Bass Bst", converter4);
		prms.AddParam(param8);
		Param param9 = new Param(new ParamAddress(ParamID.ReverbBassFreq_100h_2k, position), "Bass Freq", converter3);
		prms.AddParam(param9);
		Param param10 = new Param(new ParamAddress(ParamID.ReverbErTime_1_150ms, position), "ER Time", new ValuePrmConverter(1f, 150f, 1f, "ms"));
		prms.AddParam(param10);
		Param param11 = new Param(new ParamAddress(ParamID.ReverbErLevel_0_99, position), "ER Level", converter);
		prms.AddParam(param11);
		fxTypeParam.Converters.Clear();
		fxTypeParam.Converters.Add(new ComplexParamConverter(new MetaParamItem[1]
		{
			new MetaParamItem(1144u, "Surround Hall", tag, new ParamAddress[12]
			{
				param.Address,
				base.ReverbMidRtParam.Address,
				param2.Address,
				param3.Address,
				param4.Address,
				param5.Address,
				param6.Address,
				param9.Address,
				param8.Address,
				param7.Address,
				param10.Address,
				param11.Address
			})
		}));
		UpdateMidRtConverter();
		base.DelayRangeParam.Active = false;
		base.DelayTempoLongParam.Active = false;
		base.DelayTempoShortParam.Active = false;
		base.SpringDecayParam.Active = false;
	}
}
