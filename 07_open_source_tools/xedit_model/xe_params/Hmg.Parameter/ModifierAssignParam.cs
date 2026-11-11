using System;

namespace Hmg.Parameter;

public class ModifierAssignParam : ComplexParam
{
	private Param minParam;

	private Param maxParam;

	private ParamCollection linkableParams;

	private Param linkedParam;

	private bool isInvalidState;

	public override uint RawValue
	{
		get
		{
			return base.RawValue;
		}
		set
		{
			bool flag = isInvalidState;
			base.RawValue = value;
			if (flag)
			{
				OnValueChanged();
			}
		}
	}

	public override string ValueString
	{
		get
		{
			if (isInvalidState)
			{
				ParamAddress paramAddress = ParamAddress.FromPackedUint(RawValue);
				Param param = linkableParams.TryGetParam(paramAddress);
				if (param != null)
				{
					return linkableParams[paramAddress].Name;
				}
				return "<linked param not found>";
			}
			return base.ValueString;
		}
		set
		{
			base.ValueString = value;
		}
	}

	public ModifierAssignParam(ParamAddress address, string name, ComplexParamConverter converter, Param minParam, Param maxParam, ParamCollection linkableParams)
		: base(address, name, converter)
	{
		base.Converters.MappingChanged += Converters_MappingChanged;
		this.minParam = minParam;
		this.maxParam = maxParam;
		this.linkableParams = linkableParams;
	}

	public ModifierAssignParam(ParamAddress address, string name, ComplexParamConverter converter, ParamCollection linkableParams)
		: base(address, name, converter)
	{
		base.Converters.MappingChanged += Converters_MappingChanged;
		this.linkableParams = linkableParams;
	}

	protected override void OnValueChanged()
	{
		ParamAddress paramAddress = ParamAddress.FromPackedUint(RawValue);
		linkedParam = linkableParams.GetParam(paramAddress);
		if (minParam != null)
		{
			linkedParam.Converters.CopyTo(minParam.Converters);
		}
		if (maxParam != null)
		{
			linkedParam.Converters.CopyTo(maxParam.Converters);
		}
		base.OnValueChanged();
	}

	protected override uint RawToIndexedValue(uint rawVal)
	{
		if (base.Converters.Count > 0)
		{
			int num = ((ModifierAssignParamConverter)base.Converters[0]).LookupIndex(rawVal);
			if (num >= 0)
			{
				isInvalidState = false;
				return (uint)num;
			}
		}
		isInvalidState = true;
		return 0u;
	}

	protected override uint IndexedToRawValue(uint indexedVal)
	{
		if (isInvalidState)
		{
			return RawValue;
		}
		return base.IndexedToRawValue(indexedVal);
	}

	private void Converters_MappingChanged(object sender, EventArgs e)
	{
		if (base.Converters.Count > 0)
		{
			SetRawValueInternal(RawValue);
		}
	}
}
