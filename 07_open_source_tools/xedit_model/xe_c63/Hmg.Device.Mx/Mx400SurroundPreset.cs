using System;
using System.Runtime.InteropServices;
using Hmg.Effect;
using Hmg.Parameter;

namespace Hmg.Device.Mx;

public class Mx400SurroundPreset : Mx400PresetBase
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct PluginParamIDs
	{
		public const int Routing = 0;

		public const int MixFront = 1;

		public const int MixRear = 2;

		public const int Effect1FirstDynamic = 3;

		public const int Effect1LastDynamic = 14;

		public const int Effect1Bypass = 15;

		public const int LastAutomated = 15;

		public const int Effect1Knob1Asssign = 16;

		public const int Effect1Knob2Asssign = 17;

		public const int Effect1Knob3Asssign = 18;

		public const int Last = 18;
	}

	private const int _4x4RoutingParamVal = 1;

	private Mx400DualDnaEngine _engine1;

	private Param _fxRoutingParam;

	private Param _mixFrontParam;

	private Param _mixRearParam;

	protected override Param RoutingParam => _fxRoutingParam;

	public override Mx400FxEngineBase Processor1 => _engine1;

	public override Mx400FxEngineBase Processor2
	{
		get
		{
			throw new ApplicationException("Surround presets use only one processor");
		}
	}

	public override ModifierGroupID[] ActiveModifierGroups => new ModifierGroupID[1] { ModifierGroupID.FxEngine1 };

	public override int MappedParamCount => 19;

	public Mx400SurroundPreset(Param globalTempoModeParam)
		: base(30)
	{
		_fxRoutingParam = new ComplexParam(new ParamAddress(ParamID.EffectsConfig_2, 1), "Effects Routing", new ComplexParamConverter(new ComplexParamItem[2]
		{
			new ComplexParamItem(1541u, "2-In, 4-Out"),
			new ComplexParamItem(1542u, "4-In, 4-Out")
		}));
		base.Params.AddParam(_fxRoutingParam);
		_fxRoutingParam.ValueChanged += _fxRoutingParam_ValueChanged;
		_engine1 = new Mx400DualDnaEngine(base.Proc1FxTypeParam, 2, base.Params, globalTempoModeParam);
		ParamConverter converter = new ValuePrmConverter(0u, 99u);
		_mixFrontParam = new Param(new ParamAddress(ParamID.EffectMixFront_1, 2), "Mix Front", converter);
		base.Params.AddParam(_mixFrontParam);
		_mixRearParam = new Param(new ParamAddress(ParamID.EffectMixRear_1, 2), "Mix Rear", converter);
		base.Params.AddParam(_mixRearParam);
		UpdateRoutingDependencies();
	}

	private void _fxRoutingParam_ValueChanged(object sender, EventArgs e)
	{
		UpdateRoutingDependencies();
	}

	private void UpdateRoutingDependencies()
	{
		_mixRearParam.Active = _fxRoutingParam.IndexedValue == 1;
	}

	public override int GetMappedParamIndex(Param param)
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
			if (param == _mixFrontParam)
			{
				return 1;
			}
			if (param == _engine1.BypassParam)
			{
				return 15;
			}
			if (param == _engine1.KnobAssignParams[0])
			{
				return 16;
			}
			if (param == _engine1.KnobAssignParams[1])
			{
				return 17;
			}
			if (param == _engine1.KnobAssignParams[2])
			{
				return 18;
			}
			for (int i = 0; i < base.Proc1FxTypeParam.AssociatedParamCount; i++)
			{
				if (base.Proc1FxTypeParam.GetAssociatedParam(i) == param)
				{
					return 3 + i;
				}
			}
			break;
		}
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
			return _mixFrontParam;
		case 2:
			return _mixRearParam;
		case 15:
			return _engine1.BypassParam;
		case 16:
			return _engine1.KnobAssignParams[0];
		case 17:
			return _engine1.KnobAssignParams[1];
		case 18:
			return _engine1.KnobAssignParams[2];
		default:
			if (paramIndex >= 3 && paramIndex <= 14)
			{
				int num = paramIndex - 3;
				if (num < _engine1.FxTypeParam.AssociatedParamCount)
				{
					return _engine1.FxTypeParam.GetAssociatedParam(num);
				}
				return null;
			}
			throw new ArgumentOutOfRangeException("paramIndex");
		}
	}
}
