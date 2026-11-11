using System;
using Hmg.Effect;
using Hmg.Parameter;

namespace Hmg.Device.Mx;

public abstract class Mx400PresetBase : MappedParamsPreset
{
	private MetaParam _proc1FxTypeParam;

	private MetaParam _proc2FxTypeParam;

	protected abstract Param RoutingParam { get; }

	public abstract Mx400FxEngineBase Processor1 { get; }

	public abstract Mx400FxEngineBase Processor2 { get; }

	public override bool HasModifiers => true;

	protected MetaParam Proc1FxTypeParam => _proc1FxTypeParam;

	protected MetaParam Proc2FxTypeParam => _proc2FxTypeParam;

	public Mx400PresetBase(int initialParamsCount)
		: base(initialParamsCount, 16, "http://www.lexiconpro.com/xml/preset")
	{
		_proc1FxTypeParam = new MetaParam(new ParamAddress(ParamID.EffectType_1, 2), "Effect 1", new ComplexParamConverter(new MetaParamItem[1]
		{
			new MetaParamItem(0u, "", null)
		}), base.Params);
		_proc2FxTypeParam = new MetaParam(new ParamAddress(ParamID.EffectType_1, 3), "Effect 2", new ComplexParamConverter(new MetaParamItem[1]
		{
			new MetaParamItem(0u, "", null)
		}), base.Params);
	}

	public Mx400FxEngineBase GetProcessorByPosition(byte position)
	{
		return position switch
		{
			2 => Processor1, 
			3 => Processor2, 
			_ => throw new ArgumentOutOfRangeException("Position is not a processor position"), 
		};
	}

	public override ModifierAssignParam[] GetModifierAssignParams(ModifierGroupID groupID)
	{
		switch (groupID)
		{
		case ModifierGroupID.FxEngine1:
			return Processor1.KnobAssignParams;
		case ModifierGroupID.FxEngine2:
			if (Processor2 == null)
			{
				return new ModifierAssignParam[0];
			}
			return Processor2.KnobAssignParams;
		default:
			throw new ArgumentException(string.Concat("Modifier group ID ", groupID, " is invalid"));
		}
	}

	protected override void OnDirtyChanged()
	{
		base.OnDirtyChanged();
	}
}
