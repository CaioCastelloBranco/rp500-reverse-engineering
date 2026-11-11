namespace Hmg.Comm;

public enum DeviceChangeNotifyCode : byte
{
	PresetLoad,
	PresetStore,
	PresetLinkablesChange,
	PresetMoved,
	ObjectMoved,
	ObjectRenamed,
	MediaCardPresentChanged,
	AllGlobalsChanged,
	PresetIndexTableChanged,
	PresetRenamed
}
