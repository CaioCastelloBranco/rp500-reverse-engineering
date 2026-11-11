using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Hmg.Parameter;

[Serializable]
public class ValuePrmConverter : ParamConverter
{
	private uint paramMax;

	private uint paramMin;

	private string format = "";

	private string prefix = "";

	private string postfix = "";

	private string postfixUnique = "";

	private float a0 = 1f;

	private float b0;

	private float a1 = 1f;

	private float b1;

	public float A0
	{
		get
		{
			return a0;
		}
		set
		{
			a0 = value;
		}
	}

	public float B0
	{
		get
		{
			return b0;
		}
		set
		{
			b0 = value;
		}
	}

	public float A1
	{
		get
		{
			return a1;
		}
		set
		{
			a1 = value;
		}
	}

	public float B1
	{
		get
		{
			return b1;
		}
		set
		{
			b1 = value;
		}
	}

	public virtual string FormatString
	{
		get
		{
			return format;
		}
		set
		{
			format = value;
		}
	}

	public override uint RangeMax => paramMax;

	public override uint RangeMin
	{
		get
		{
			return paramMin;
		}
		set
		{
			paramMin = value;
		}
	}

	public string Prefix
	{
		set
		{
			prefix = value;
		}
	}

	public string Postfix
	{
		set
		{
			postfix = value;
		}
	}

	public ValuePrmConverter()
	{
	}

	public ValuePrmConverter(uint paramMin, uint paramMax)
	{
		this.paramMin = paramMin;
		this.paramMax = paramMax;
	}

	public ValuePrmConverter(uint paramMin, uint paramMax, string format)
	{
		this.format = format;
		this.paramMin = paramMin;
		this.paramMax = paramMax;
	}

	public ValuePrmConverter(uint paramMin, uint paramMax, string format, string prefix, string postfix, string postfixUnique)
	{
		this.format = format;
		this.paramMin = paramMin;
		this.paramMax = paramMax;
		this.prefix = prefix;
		this.postfix = postfix;
		this.postfixUnique = postfixUnique;
	}

	public ValuePrmConverter(uint paramMin, uint paramMax, float a0, float b0, float a1, float b1, string format, string prefix, string postfix, string postfixUnique)
	{
		this.format = format;
		this.paramMin = paramMin;
		this.paramMax = paramMax;
		this.prefix = prefix;
		this.postfix = postfix;
		this.postfixUnique = postfixUnique;
		this.a0 = a0;
		this.b0 = b0;
		this.a1 = a1;
		this.b1 = b1;
	}

	public ValuePrmConverter(uint paramMin, uint paramMax, float a0, float b0)
	{
		this.paramMin = paramMin;
		this.paramMax = paramMax;
		this.a0 = a0;
		this.b0 = b0;
	}

	public ValuePrmConverter(float dispMin, uint numValues)
	{
		paramMax = numValues;
		b0 = dispMin;
	}

	public ValuePrmConverter(float dispMin, float dispMax, float stepSize)
	{
		paramMax = CalcRangeMax(0u, dispMin, dispMax, stepSize);
		a0 = stepSize;
		b0 = dispMin;
	}

	public ValuePrmConverter(float dispMin, float dispMax, string format, float stepSize)
	{
		paramMax = CalcRangeMax(0u, dispMin, dispMax, stepSize);
		a0 = stepSize;
		b0 = dispMin;
		this.format = format;
	}

	public ValuePrmConverter(float dispMin, float dispMax, float stepSize, string postfix)
	{
		paramMax = CalcRangeMax(0u, dispMin, dispMax, stepSize);
		a0 = stepSize;
		b0 = dispMin;
		this.postfix = postfix;
	}

	public ValuePrmConverter(float dispMin, float dispMax, float stepSize, string postfix, string format)
	{
		paramMax = CalcRangeMax(0u, dispMin, dispMax, stepSize);
		a0 = stepSize;
		b0 = dispMin;
		this.postfix = postfix;
		this.format = format;
	}

	public ValuePrmConverter(uint paramMin, float dispMin, float dispMax, float stepSize, string format)
	{
		this.paramMin = paramMin;
		paramMax = CalcRangeMax(paramMin, dispMin, dispMax, stepSize);
		b0 = 0L - (long)paramMin;
		a1 = stepSize;
		b1 = dispMin;
		this.format = format;
	}

	public ValuePrmConverter(uint paramMin, float dispMin, float dispMax, float stepSize, string format, string prefix, string postfix, string postfixUnique)
	{
		this.paramMin = paramMin;
		paramMax = CalcRangeMax(paramMin, dispMin, dispMax, stepSize);
		b0 = 0L - (long)paramMin;
		a1 = stepSize;
		b1 = dispMin;
		this.format = format;
		this.prefix = prefix;
		this.postfix = postfix;
		this.postfixUnique = postfixUnique;
	}

	private uint CalcRangeMax(uint paramMin, float dispMin, float dispMax, float stepSize)
	{
		float num = Math.Abs((dispMin - dispMax) / stepSize);
		return paramMin + (uint)(num + 0.5f);
	}

	public override uint ToVal(string dispText, out int conf)
	{
		conf = 0;
		double num = 0.0;
		Regex regex = new Regex("([ \\d.+-]+)");
		string[] array = regex.Split(dispText.Trim());
		NumberStyles style = NumberStyles.Integer | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands;
		if (array.Length >= 3)
		{
			array[1] = Regex.Replace(array[1], "[ \t]", "");
			if (double.TryParse(array[1], style, null, out var result))
			{
				num = ((result - (double)b1) / (double)a1 - (double)b0) / (double)a0;
				if (!double.IsNaN(num) && !double.IsInfinity(num))
				{
					conf++;
					array[0] = array[0].Trim();
					array[2] = array[2].Trim();
					if (num >= (double)paramMin && num <= (double)paramMax)
					{
						conf++;
					}
					if (num > 2147483647.0)
					{
						num = paramMax;
					}
					else if (postfixUnique.Length > 0 && array[2].Length > 0)
					{
						string pattern = array[2][0].ToString();
						Match match = Regex.Match(postfixUnique, pattern, RegexOptions.IgnoreCase);
						if (match.Success)
						{
							conf += 2;
						}
					}
					if (prefix != null && string.Compare(array[0], prefix.Trim(), ignoreCase: true) == 0)
					{
						conf += 2;
					}
				}
			}
		}
		return (uint)(num + 0.5);
	}

	public double GetDisplayVal(uint val)
	{
		return ((double)a0 * (double)val + (double)b0) * (double)a1 + (double)b1;
	}

	public override string ToString(uint val)
	{
		double displayVal = GetDisplayVal(val);
		return prefix + displayVal.ToString(format) + postfix;
	}
}
