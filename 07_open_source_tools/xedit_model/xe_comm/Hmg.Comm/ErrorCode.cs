namespace Hmg.Comm;

public enum ErrorCode : byte
{
	ProcNotImpl,
	InvalidParamID,
	InvalidEffectTypeID,
	InvalidModifierGroupID,
	InvalidSectionID,
	InvalidIndex,
	InvalidBank,
	ChecksumErr,
	RequestWrongSize,
	ReceiveWrongSize,
	Overrun,
	WrongMode,
	ProcFailed,
	BadData
}
