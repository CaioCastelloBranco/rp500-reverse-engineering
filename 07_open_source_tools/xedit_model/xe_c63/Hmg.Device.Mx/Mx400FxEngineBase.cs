using System;
using Hmg.Effect;
using Hmg.Parameter;

namespace Hmg.Device.Mx;

public abstract class Mx400FxEngineBase : IDisposable
{
	private const int _baseSampleRate = 48000;

	private const int _tempoModeValueBPM = 1;

	private DecayTimeConverter _revMidRtConverter;

	private DecayTimeConverter _springDecayConverter;

	private UserParamConverter _delayTimeCoefConverter;

	private Param _delayRangeParam;

	private Param _delayTempoShortParam;

	private Param _delayTempoLongParam;

	private Param _revMidRtParam;

	private Param _springDecayParam;

	private MetaParam _fxTypeParam;

	private ModifierAssignParam[] _modifierAssignParams;

	private Param _bypassParam;

	private byte _position;

	private UserParamConverter _timeBpmConverter2500Sec;

	private UserParamConverter _timeBpmConverter5000Sec;

	private Param _globalTempoModeParam;

	private static readonly DecayTimeCoefs SpringDecayCoefs = new DecayTimeCoefs(29f, 0.41194928f, 0.8096478f);

	public bool IsDelayActive
	{
		get
		{
			switch ((EffectType)(ushort)_fxTypeParam.RawValue)
			{
			case EffectType.DelayTypeStudio_1:
			case EffectType.DelayTypeDigital_3:
			case EffectType.DelayTypeTape_1:
			case EffectType.DelayTypePong_2:
			case EffectType.DelayTypeModulated_1:
			case EffectType.DelayTypeReverse_1:
			case EffectType.DelayTypeStudio_2:
			case EffectType.DelayTypeMono_1:
			case EffectType.DelayTypePong_3:
			case EffectType.DelayType2Tap_1:
			case EffectType.DelayTypeModulated_2:
			case EffectType.DelayTypeTape_2:
			case EffectType.DelayTypeReverse_2:
				return IsDelayTimeValid;
			default:
				return false;
			}
		}
	}

	public bool IsDelayTimeValid
	{
		get
		{
			float num = CalcDelayTime(_delayRangeParam, ActiveTempoParam);
			float num2 = ActiveTempoParam.MaxIndexedValue;
			return num <= num2;
		}
	}

	public Param ReverbMidRtParam => _revMidRtParam;

	public DecayTimeConverter ReverbMidRtConverter => _revMidRtConverter;

	public virtual ModifierAssignParam[] KnobAssignParams => _modifierAssignParams;

	protected float ActualDelayTime
	{
		get
		{
			if (ActiveTempoParam != null)
			{
				float val = CalcDelayTime(_delayRangeParam, ActiveTempoParam);
				float val2 = ActiveTempoParam.MaxIndexedValue;
				return Math.Min(val2, val);
			}
			return 0f;
		}
	}

	public bool IsTempoActive => ActiveTempoParam != null;

	public Param ActiveTempoParam
	{
		get
		{
			if (_delayTempoLongParam.Active)
			{
				return _delayTempoLongParam;
			}
			if (_delayTempoShortParam.Active)
			{
				return _delayTempoShortParam;
			}
			return null;
		}
	}

	public MetaParam FxTypeParam => _fxTypeParam;

	public byte Position => _position;

	public Param DelayRangeParam => _delayRangeParam;

	public Param BypassParam => _bypassParam;

	protected Param SpringDecayParam => _springDecayParam;

	protected Param DelayTempoShortParam => _delayTempoShortParam;

	protected Param DelayTempoLongParam => _delayTempoLongParam;

	public Mx400FxEngineBase(MetaParam fxTypeParam, byte position, ParamCollection prms, Param globalTempoModeParam)
	{
		_globalTempoModeParam = globalTempoModeParam;
		globalTempoModeParam.ValueChanged += globalTempoModeParam_ValueChanged;
		_position = position;
		_fxTypeParam = fxTypeParam;
		fxTypeParam.ValueChanged += fxTypeParam_ValueChanged;
		prms[fxTypeParam.Address] = fxTypeParam;
		_delayTimeCoefConverter = new UserParamConverter(0u, 72u, DelayTimeCoefParam2String);
		_revMidRtConverter = new DecayTimeConverter(0u, 99u, 48000, "F0", "F3");
		_revMidRtParam = new Param(new ParamAddress(ParamID.ReverbDecayExpDependent_1, position), "Mid RT", _revMidRtConverter);
		prms[_revMidRtParam.Address] = _revMidRtParam;
		_delayRangeParam = new Param(new ParamAddress(ParamID.DelayTimeCoef_p25_2, position), "Time", _delayTimeCoefConverter);
		prms[_delayRangeParam.Address] = _delayRangeParam;
		_springDecayConverter = new DecayTimeConverter(0u, 99u, 48000, "F0", "F3");
		_springDecayConverter.DecayTimeCoefs = SpringDecayCoefs;
		_springDecayParam = new Param(new ParamAddress(ParamID.ReverbDecayExpDependent_2, position), "Decay", _springDecayConverter);
		prms[_springDecayParam.Address] = _springDecayParam;
		_timeBpmConverter2500Sec = new UserParamConverter(0u, 2500u, convertTempoToString);
		_timeBpmConverter5000Sec = new UserParamConverter(0u, 5000u, convertTempoToString);
		_delayTempoShortParam = new Param(new ParamAddress(ParamID.DelayTapTime_0_2500ms, position), "Tempo", _timeBpmConverter2500Sec);
		prms[_delayTempoShortParam.Address] = _delayTempoShortParam;
		_delayTempoShortParam.ValueChanged += delayTempo_ValueChanged;
		_delayTempoLongParam = new Param(new ParamAddress(ParamID.DelayTapTime_0_5s, position), "Tempo", _timeBpmConverter5000Sec);
		prms[_delayTempoLongParam.Address] = _delayTempoLongParam;
		_delayTempoLongParam.ValueChanged += delayTempo_ValueChanged;
		_bypassParam = new Param(new ParamAddress(ParamID.EffectBypass_1, position), "Bypass", new TablePrmConverter(new string[2] { "Enabled", "Bypassed" }));
		prms[_bypassParam.Address] = _bypassParam;
		ModifierAssignParamConverter converter = new ModifierAssignParamConverter();
		ModifierAssignParam modifierAssignParam = new ModifierAssignParam(new ParamAddress(ParamID.EditKnob1Assign_1, position), "Knob 1 Assign", converter, prms);
		prms[modifierAssignParam.Address] = modifierAssignParam;
		ModifierAssignParam modifierAssignParam2 = new ModifierAssignParam(new ParamAddress(ParamID.EditKnob2Assign_1, position), "Knob 2 Assign", converter, prms);
		prms[modifierAssignParam2.Address] = modifierAssignParam2;
		ModifierAssignParam modifierAssignParam3 = new ModifierAssignParam(new ParamAddress(ParamID.EditKnob3Assign_1, position), "Knob 3 Assign", converter, prms);
		prms[modifierAssignParam3.Address] = modifierAssignParam3;
		_modifierAssignParams = new ModifierAssignParam[3] { modifierAssignParam, modifierAssignParam2, modifierAssignParam3 };
	}

	private void delayTempo_ValueChanged(object sender, EventArgs e)
	{
		_delayTimeCoefConverter.FireMappingChanged();
	}

	private string DelayTimeCoefParam2String(UserParamConverter converter, uint paramValue)
	{
		float actualDelayTime = ActualDelayTime;
		if (actualDelayTime >= 1000f)
		{
			return (actualDelayTime / 1000f).ToString("F3") + "s";
		}
		return actualDelayTime.ToString("F0") + "ms";
	}

	private float CalcDelayTime(Param coefParam, Param tempoParam)
	{
		_ = tempoParam.MaxIndexedValue;
		float num = ((coefParam.IndexedValue > 36) ? ((float)coefParam.IndexedValue * 1f / 36f) : ((float)coefParam.IndexedValue * 0.75f / 36f + 0.25f));
		return num * (float)tempoParam.IndexedValue;
	}

	private void fxTypeParam_ValueChanged(object sender, EventArgs e)
	{
		UpdateMidRtConverter();
	}

	protected void UpdateMidRtConverter()
	{
		if (_fxTypeParam.SelectedItem.Tag != null)
		{
			ReverbMidRtConverter.DecayTimeCoefs = (DecayTimeCoefs)_fxTypeParam.SelectedItem.Tag;
		}
	}

	public void Dispose()
	{
		_fxTypeParam.ValueChanged -= fxTypeParam_ValueChanged;
		_globalTempoModeParam.ValueChanged -= globalTempoModeParam_ValueChanged;
	}

	private void globalTempoModeParam_ValueChanged(object sender, EventArgs e)
	{
		_timeBpmConverter2500Sec.FireMappingChanged();
		_timeBpmConverter5000Sec.FireMappingChanged();
	}

	private string convertTempoToString(UserParamConverter converter, uint paramValue)
	{
		if (_globalTempoModeParam.IndexedValue == 1)
		{
			if (paramValue == 0)
			{
				return "Inf";
			}
			if (paramValue <= 6)
			{
				return 60f / (float)paramValue + "kbpm";
			}
			if (paramValue <= 60)
			{
				return (int)(60000f / (float)paramValue) + "bpm";
			}
			if (paramValue <= 600)
			{
				return ((float)(int)(600000f / (float)paramValue) / 10f).ToString("F1") + "bpm";
			}
			return ((float)(int)(6000000f / (float)paramValue) / 100f).ToString("F2") + "bpm";
		}
		if (paramValue < 1000)
		{
			return paramValue + "ms";
		}
		return ((float)paramValue / 1000f).ToString("F3") + "s";
	}
}
