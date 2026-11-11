using System;
using System.Runtime.InteropServices;
using Hmg.Effect;
using Hmg.Parameter;

namespace Hmg.Device.Mx;

public class Mx400DualStereoPreset : Mx400PresetBase
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct PluginParamIDs
	{
		public const int Routing = 0;

		public const int Mix1 = 1;

		public const int Mix2 = 2;

		public const int Effect1Type = 3;

		public const int Effect1FirstDynamic = 4;

		public const int Effect1LastDynamic = 15;

		public const int Effect1Tempo = 16;

		public const int Effect1Bypass = 17;

		public const int Effect2Type = 18;

		public const int Effect2FirstDynamic = 19;

		public const int Effect2LastDynamic = 22;

		public const int Effect2Tempo = 23;

		public const int Effect2Bypass = 24;

		public const int LastAutomated = 24;

		public const int Effect1Knob1Asssign = 25;

		public const int Effect1Knob2Asssign = 26;

		public const int Effect1Knob3Asssign = 27;

		public const int Last = 27;
	}

	private const int _singleProcRoutingParamValue = 4;

	private Mx400FxEngineBase _engine1;

	private Mx400FxEngineBase _engine2;

	private Param _mix1Param;

	private Param _mix2Param;

	private Param _fxRoutingParam;

	private int _prevProc1ParamValue;

	private Param _globalTempoModeParam;

	protected override Param RoutingParam => _fxRoutingParam;

	public override Mx400FxEngineBase Processor1 => _engine1;

	public override Mx400FxEngineBase Processor2
	{
		get
		{
			if (_fxRoutingParam.IndexedValue == 4)
			{
				return null;
			}
			return _engine2;
		}
	}

	public override ModifierGroupID[] ActiveModifierGroups
	{
		get
		{
			if (Processor2 == null)
			{
				return new ModifierGroupID[1] { ModifierGroupID.FxEngine1 };
			}
			return new ModifierGroupID[0];
		}
	}

	public override int MappedParamCount => 28;

	public Mx400DualStereoPreset(Param globalTempoModeParam)
		: base(120)
	{
		_globalTempoModeParam = globalTempoModeParam;
		_prevProc1ParamValue = -1;
		_fxRoutingParam = new ComplexParam(new ParamAddress(ParamID.EffectsConfig_2, 1), "Effects Routing", new ComplexParamConverter(new ComplexParamItem[5]
		{
			new ComplexParamItem(EffectType.FxConfigDualMono, "Dual Mono"),
			new ComplexParamItem(EffectType.FxConfigCascade, "Cascade"),
			new ComplexParamItem(EffectType.FxConfigDualStereo, "Parallel"),
			new ComplexParamItem(EffectType.FxConfigMonoSplit, "Mono Split"),
			new ComplexParamItem(EffectType.FxConfigStereo, "Stereo")
		}));
		base.Params.AddParam(_fxRoutingParam);
		_fxRoutingParam.ValueChanged += _fxRoutingParam_ValueChanged;
		_engine1 = new Mx400HalfDnaEngine(base.Proc1FxTypeParam, 2, base.Params, globalTempoModeParam);
		_engine2 = new Mx400HalfDnaEngine(base.Proc2FxTypeParam, 3, base.Params, globalTempoModeParam);
		ParamConverter converter = new ValuePrmConverter(0u, 99u);
		_mix1Param = new Param(new ParamAddress(ParamID.EffectMix_1, 2), "Mix 1", converter);
		base.Params.AddParam(_mix1Param);
		_mix2Param = new Param(new ParamAddress(ParamID.EffectMix_1, 3), "Mix 2", converter);
		base.Params.AddParam(_mix2Param);
	}

	public override int GetMappedParamIndex(Param param)
	{
		try
		{
			switch (param.Address.Position)
			{
			case 1:
				if (param == RoutingParam)
				{
					return 0;
				}
				break;
			case 2:
			{
				if (param == _mix1Param)
				{
					return 1;
				}
				if (param == _engine1.FxTypeParam)
				{
					return 3;
				}
				if (param == _engine1.ActiveTempoParam)
				{
					return 16;
				}
				if (param == _engine1.BypassParam)
				{
					return 17;
				}
				if (_engine1.KnobAssignParams.Length == 3)
				{
					if (param == _engine1.KnobAssignParams[0])
					{
						return 25;
					}
					if (param == _engine1.KnobAssignParams[1])
					{
						return 26;
					}
					if (param == _engine1.KnobAssignParams[2])
					{
						return 27;
					}
				}
				for (int j = 0; j < base.Proc1FxTypeParam.AssociatedParamCount; j++)
				{
					if (base.Proc1FxTypeParam.GetAssociatedParam(j) == param)
					{
						return 4 + j;
					}
				}
				break;
			}
			case 3:
			{
				if (param == _mix2Param)
				{
					return 2;
				}
				if (param == _engine2.FxTypeParam)
				{
					return 18;
				}
				if (param == _engine2.ActiveTempoParam)
				{
					return 23;
				}
				if (param == _engine2.BypassParam)
				{
					return 24;
				}
				for (int i = 0; i < base.Proc2FxTypeParam.AssociatedParamCount; i++)
				{
					if (base.Proc2FxTypeParam.GetAssociatedParam(i) == param)
					{
						return 19 + i;
					}
				}
				break;
			}
			}
		}
		catch (Exception)
		{
		}
		return -1;
	}

	public override Param GetMappedParam(int paramIndex)
	{
		switch (paramIndex)
		{
		case 0:
			return _fxRoutingParam;
		case 1:
			return _mix1Param;
		case 2:
			return _mix2Param;
		case 3:
			return _engine1.FxTypeParam;
		case 16:
			return _engine1.ActiveTempoParam;
		case 17:
			return _engine1.BypassParam;
		case 18:
			return _engine2.FxTypeParam;
		case 23:
			return _engine2.ActiveTempoParam;
		case 24:
			return _engine2.BypassParam;
		case 25:
			if (_engine1.KnobAssignParams.Length == 3)
			{
				return _engine1.KnobAssignParams[0];
			}
			break;
		case 26:
			if (_engine1.KnobAssignParams.Length == 3)
			{
				return _engine1.KnobAssignParams[1];
			}
			break;
		case 27:
			if (_engine1.KnobAssignParams.Length == 3)
			{
				return _engine1.KnobAssignParams[2];
			}
			break;
		default:
			if (paramIndex >= 4 && paramIndex <= 15)
			{
				int num = paramIndex - 4;
				if (num < _engine1.FxTypeParam.AssociatedParamCount)
				{
					return _engine1.FxTypeParam.GetAssociatedParam(num);
				}
				return null;
			}
			if (paramIndex >= 19 && paramIndex <= 22)
			{
				int num2 = paramIndex - 19;
				if (num2 < _engine2.FxTypeParam.AssociatedParamCount)
				{
					return _engine2.FxTypeParam.GetAssociatedParam(num2);
				}
				return null;
			}
			throw new ArgumentOutOfRangeException("paramIndex");
		}
		return null;
	}

	private void _fxRoutingParam_ValueChanged(object sender, EventArgs e)
	{
		OnRoutingChanged();
	}

	private void OnRoutingChanged()
	{
		if (_prevProc1ParamValue >= 4 || _fxRoutingParam.IndexedValue >= 4)
		{
			base.Proc1FxTypeParam.Converters.Clear();
			_engine1.Dispose();
			base.Params.DeactivateByPosition(2);
			base.Proc1FxTypeParam.Active = true;
			_mix1Param.Active = true;
			if (_fxRoutingParam.IndexedValue == 4)
			{
				_engine1 = new Mx400FullDnaEngine(base.Proc1FxTypeParam, 2, base.Params, _globalTempoModeParam);
				base.Params.DeactivateByPosition(3);
			}
			else
			{
				_engine1 = new Mx400HalfDnaEngine(base.Proc1FxTypeParam, 2, base.Params, _globalTempoModeParam);
				_mix2Param.Active = true;
				_engine2.BypassParam.Active = true;
				_engine2.FxTypeParam.Active = true;
			}
			_prevProc1ParamValue = (int)_fxRoutingParam.IndexedValue;
		}
	}
}
