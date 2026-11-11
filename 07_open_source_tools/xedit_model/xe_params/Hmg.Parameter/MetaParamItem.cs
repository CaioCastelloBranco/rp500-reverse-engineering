using System.Collections.Generic;

namespace Hmg.Parameter;

public class MetaParamItem : ComplexParamItem
{
	private List<ParamAddress> controlledParams;

	public List<ParamAddress> AssociatedParamAddresses => controlledParams;

	public MetaParamItem(uint id, string name, ParamAddress[] controlledParams)
		: base(id, name)
	{
		if (controlledParams != null)
		{
			this.controlledParams = new List<ParamAddress>(controlledParams);
		}
		else
		{
			this.controlledParams = new List<ParamAddress>();
		}
	}

	public MetaParamItem(uint id, string name, object tag, ParamAddress[] controlledParams)
		: base(id, name, tag)
	{
		this.controlledParams = new List<ParamAddress>(controlledParams);
	}
}
