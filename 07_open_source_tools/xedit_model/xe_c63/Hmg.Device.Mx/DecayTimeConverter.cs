using System;
using Hmg.Parameter;

namespace Hmg.Device.Mx;

public sealed class DecayTimeConverter : ParamConverter
{
	private DecayTimeCoefs _decayTimeCoefs;

	private uint _paramMin;

	private uint _paramMax;

	private int _sampleRate;

	private string _msFormat;

	private string _secFormat;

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

	public DecayTimeCoefs DecayTimeCoefs
	{
		get
		{
			return _decayTimeCoefs;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			if (_decayTimeCoefs != null)
			{
				_decayTimeCoefs.SizeChanged -= sizeChanged;
			}
			_decayTimeCoefs = value;
			value.SizeChanged += sizeChanged;
			OnMappingChanged();
		}
	}

	public DecayTimeConverter(uint paramMin, uint paramMax, int sampleRate, string msFormat, string secFormat)
	{
		_paramMin = paramMin;
		_paramMax = paramMax;
		if (sampleRate <= 0)
		{
			throw new ArgumentException("Sample rate must be > 0");
		}
		_sampleRate = sampleRate;
		_msFormat = msFormat;
		_secFormat = secFormat;
	}

	private void sizeChanged(object sender, EventArgs e)
	{
		OnMappingChanged();
	}

	public override uint ToVal(string dispText, out int conf)
	{
		throw new NotImplementedException("ToVal method is not implemented in DecayTimeConverter");
	}

	public override string ToString(uint val)
	{
		if (_decayTimeCoefs == null)
		{
			throw new InvalidOperationException("DecayTimeCoefs property must be set first");
		}
		float num = -637.5f;
		float num2 = (float)(val - _paramMin) / (float)(_paramMax - _paramMin);
		float num3 = 0.9f * num / ((float)_sampleRate * (float)Math.Log10(num2 * (_decayTimeCoefs.RtMax - _decayTimeCoefs.RtMin) + _decayTimeCoefs.RtMin));
		int num4 = (int)(((float)(int)(num3 * 1000f * 64f) * _decayTimeCoefs.Size + 32f) / 64f);
		if ((float)num4 >= 1000f)
		{
			return ((float)num4 / 1000f).ToString(_secFormat) + "s";
		}
		return num4.ToString(_msFormat) + "ms";
	}
}
