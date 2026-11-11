using System;
using Hmg.Effect;

namespace Hmg.Parameter;

[Serializable]
public class ComplexParamItem
{
	private string name;

	private uint id;

	private object tag;

	public uint ID => id;

	public object Tag => tag;

	public ComplexParamItem(EffectType typeID, string name)
	{
		id = (uint)typeID;
		this.name = name;
	}

	public ComplexParamItem(uint id, string name)
	{
		this.id = id;
		this.name = name;
	}

	public ComplexParamItem(uint id, string name, object tag)
	{
		this.id = id;
		this.name = name;
		this.tag = tag;
	}

	public override string ToString()
	{
		return name;
	}
}
