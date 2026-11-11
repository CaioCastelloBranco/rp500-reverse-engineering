using System;

namespace Hmg.Parameter;

[Serializable]
public class ComplexParam : Param
{
	public ComplexParamItem SelectedItem => GetItem(IndexedValue);

	public ComplexParam(ParamAddress address, string name, ComplexParamConverter converter, bool active)
		: base(address, name, converter, active)
	{
		if (converter != null)
		{
			SetRawValueInternal(IndexedToRawValue(0u));
		}
	}

	public ComplexParam(ParamAddress address, string name, ComplexParamConverter converter)
		: this(address, name, converter, active: true)
	{
	}

	protected override uint RawToIndexedValue(uint rawVal)
	{
		return (uint)((ComplexParamConverter)base.Converters[0]).LookupIndex(rawVal);
	}

	protected override uint IndexedToRawValue(uint indexedVal)
	{
		return GetItem(indexedVal)?.ID ?? 0;
	}

	public override bool IsValidRawValue(uint value)
	{
		if (base.Converters.Count > 0)
		{
			return ((ComplexParamConverter)base.Converters[0]).IsValidItemID(value);
		}
		return false;
	}

	protected ComplexParamItem GetItem(uint indexedValue)
	{
		if (base.Converters == null || base.Converters.Count == 0)
		{
			return null;
		}
		TablePrmConverter.ParamEntryCollection items = ((ComplexParamConverter)base.Converters[0]).Items;
		if (items.Count == 0)
		{
			return null;
		}
		return (ComplexParamItem)items[(int)indexedValue];
	}
}
