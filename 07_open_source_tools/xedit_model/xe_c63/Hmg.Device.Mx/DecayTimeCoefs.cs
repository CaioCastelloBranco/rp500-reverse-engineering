using System;
using Hmg.Parameter;

namespace Hmg.Device.Mx;

public class DecayTimeCoefs : IDisposable
{
	private float _size;

	private float _rtMinCoef;

	private float _rtMaxCoef;

	private Param _sizeParam;

	public float Size => _size;

	public float RtMin => _rtMinCoef;

	public float RtMax => _rtMaxCoef;

	public event EventHandler SizeChanged;

	public DecayTimeCoefs(float size, float rtMinCoef, float rtMaxCoef)
	{
		_size = size;
		_rtMinCoef = rtMinCoef;
		_rtMaxCoef = rtMaxCoef;
		_sizeParam = null;
	}

	public DecayTimeCoefs(Param sizeParam, float rtMin, float rtMax)
	{
		_rtMinCoef = rtMin;
		_rtMaxCoef = rtMax;
		_sizeParam = sizeParam;
		sizeParam.ValueChanged += sizeParam_ValueChanged;
		UpdateSize();
	}

	private void sizeParam_ValueChanged(object sender, EventArgs e)
	{
		UpdateSize();
		if (this.SizeChanged != null)
		{
			this.SizeChanged(this, EventArgs.Empty);
		}
	}

	private void UpdateSize()
	{
		if (!(_sizeParam.GetActiveConverter() is ValuePrmConverter valuePrmConverter))
		{
			throw new ApplicationException("Reverb Size parameter must have at least one ValueParamConverter");
		}
		_size = (float)valuePrmConverter.GetDisplayVal(_sizeParam.IndexedValue);
	}

	public void Dispose()
	{
		if (_sizeParam != null)
		{
			_sizeParam.ValueChanged -= sizeParam_ValueChanged;
		}
	}
}
