using Hmg.Parameter;

namespace Hmg.Device;

public abstract class MappedParamsPreset : XPreset
{
	public abstract int MappedParamCount { get; }

	public MappedParamsPreset(int paramsHashSize, int maxNameLength, string xmlNamespaceUri)
		: base(paramsHashSize, maxNameLength, xmlNamespaceUri)
	{
	}

	public abstract Param GetMappedParam(int paramIndex);

	public abstract int GetMappedParamIndex(Param param);
}
