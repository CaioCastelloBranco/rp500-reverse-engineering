namespace Hmg.Parameter;

public class ParamCollectionParamSetEventArgs : ParamSetEventArgs
{
	private Param _param;

	public Param Param => _param;

	public ParamCollectionParamSetEventArgs(Param param, bool valuechanged)
		: base(valuechanged)
	{
		_param = param;
	}
}
