namespace Hmg.Device.Library;

public interface ILibrary
{
	bool DeviceSupportsPresetCopy { get; }

	bool DeviceSupportsPresetReorder { get; }

	int MaxPresetNameLength { get; }

	string PresetClipboardFormat { get; }

	XPreset CreatePreset();

	void OpenDevicePreset(PresetLocation location);

	void OpenPreset(XPreset preset);

	void SelectDevicePreset(PresetLocation location);

	void SelectPreset(XPreset preset);

	XPreset GetDevicePreset(PresetLocation location);

	void SetDevicePreset(XPreset preset, PresetLocation location);
}
