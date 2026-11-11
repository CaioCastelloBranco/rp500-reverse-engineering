using System;
using System.Xml.Serialization;

namespace Hmg.Parameter;

public abstract class ParamConverter
{
	[XmlIgnore]
	public abstract uint RangeMax { get; }

	[XmlElement]
	public abstract uint RangeMin { get; set; }

	public event EventHandler MappingChanged;

	public abstract uint ToVal(string dispText, out int conf);

	public abstract string ToString(uint val);

	protected virtual void OnMappingChanged()
	{
		if (this.MappingChanged != null)
		{
			this.MappingChanged(this, EventArgs.Empty);
		}
	}
}
