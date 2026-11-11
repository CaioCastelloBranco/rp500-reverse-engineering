using System;

namespace Hmg.Parameter;

public class UserParamConverter : ParamConverter
{
	private uint _paramMin;

	private uint _paramMax;

	public ParamToStringCallback ParamToString;

	public StringToParamCallback StringToParam;

	public override uint RangeMax => _paramMax;

	public override uint RangeMin
	{
		get
		{
			return _paramMin;
		}
		set
		{
			_paramMin = value;
		}
	}

	public UserParamConverter(uint paramMin, uint paramMax, ParamToStringCallback paramToString)
		: this(paramMin, paramMax, paramToString, null)
	{
	}

	public UserParamConverter(uint paramMin, uint paramMax, ParamToStringCallback paramToString, StringToParamCallback stringToParam)
	{
		if (paramToString == null)
		{
			throw new ArgumentNullException("paramToString");
		}
		ParamToString = paramToString;
		StringToParam = stringToParam;
		_paramMin = paramMin;
		_paramMax = paramMax;
	}

	public override uint ToVal(string dispText, out int conf)
	{
		if (StringToParam != null)
		{
			return StringToParam(this, dispText, out conf);
		}
		throw new NullReferenceException("The StringToParam callback delegate has not been assigned");
	}

	public override string ToString(uint val)
	{
		if (ParamToString != null)
		{
			return ParamToString(this, val);
		}
		throw new NullReferenceException("The ParamToString callback delegate has not been assigned");
	}

	public void FireMappingChanged()
	{
		OnMappingChanged();
	}
}
