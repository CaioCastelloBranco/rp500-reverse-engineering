namespace Hmg.Parameter;

public class ModifierAssignParamConverter : ComplexParamConverter
{
	public ModifierAssignParamConverter()
	{
	}

	public ModifierAssignParamConverter(ComplexParamItem[] items)
		: base(items)
	{
	}

	public override int LookupIndex(uint id)
	{
		if (base.ItemHash != null && base.ItemHash.Contains(id))
		{
			return base.LookupIndex(id);
		}
		return -1;
	}
}
