using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Hmg.Comm;
using Hmg.Parameter;

namespace Hmg.Device.Mx;

public abstract class MX400DeviceBase : XDevice
{
	public new const int MaxPresetNameLength = 16;

	public const short ArchiveSchemaVersion = 2;

	private Param _delayTimeDisplayMode;

	public new static string Name => "MX400";

	protected Param GlobalTempoDisplayModeParam => _delayTimeDisplayMode;

	public MX400DeviceBase(CommManager comm, PhysicalDevice parentDevice, VirtualDeviceInfo info, string name)
		: base(comm, parentDevice, info, name, 20, 16, new Bitmap(typeof(Mx200Device), "Mx400.png"))
	{
	}

	protected override void CreateGlobalParams()
	{
		ParamConverter converter = new TablePrmConverter(new string[2] { "Off", "On" });
		ParamConverter[] converters = new ParamConverter[2]
		{
			new ValuePrmConverter(0u, 15u, 1f, 1f),
			new TablePrmConverter(16u, new string[2] { "Omni", "Off" })
		};
		ParamConverter converter2 = new TablePrmConverter(new string[1] { "Analog Mono (L), Analog Stereo, Digital" });
		ParamConverter converter3 = new TablePrmConverter(new string[2] { "Analog Mono (L)", "Analog Stereo" });
		ParamConverter converter4 = new TablePrmConverter(new string[2] { "Processed", "Dry" });
		ParamConverter converter5 = new TablePrmConverter(new string[16]
		{
			"Bypass", "Bypass 1", "Bypass 2", "Bypass 3", "Bypass 4", "Tempo", "Tempo 1", "Tempo 2", "Tempo 3", "Tempo 4",
			"Program Up", "Program Down", "Program A Up", "Program A Down", "Program B Up", "Program B Down"
		});
		Param param = new Param(new ParamAddress(ParamID.SystemConfig_1), "System Configuration", new TablePrmConverter(new string[3] { "Dual stereo", "Stereo", "Surround" }));
		base.GlobalParams.AddParam(param);
		Param param2 = new Param(new ParamAddress(ParamID.LcdContrast_1_16), "LCD Contrast", new ValuePrmConverter(1f, 16f, 1f));
		base.GlobalParams.AddParam(param2);
		Param param3 = new Param(new ParamAddress(ParamID.ProgramAutoLoadEnable_1), "Program Auto Load", converter);
		base.GlobalParams.AddParam(param3);
		Param param4 = new Param(new ParamAddress(ParamID.OutputLevel_n10_4dBu), "Output Level", new TablePrmConverter(new string[2] { "-10dBV", "+4dBu" }));
		base.GlobalParams.AddParam(param4);
		Param param5 = new Param(new ParamAddress(ParamID.InputSelect_1_1), "Input Select 1", converter2);
		base.GlobalParams.AddParam(param5);
		Param param6 = new Param(new ParamAddress(ParamID.InputSelect_1_2), "Input Select 2", converter2);
		base.GlobalParams.AddParam(param6);
		Param param7 = new Param(new ParamAddress(ParamID.OutputSelect_1_1), "Output Select 1", converter3);
		base.GlobalParams.AddParam(param7);
		Param param8 = new Param(new ParamAddress(ParamID.OutputSelect_1_2), "Output Select 2", converter3);
		base.GlobalParams.AddParam(param8);
		Param param9 = new Param(new ParamAddress(ParamID.DigitalOutputMode_1_1), "Digital Output Mode 1", converter4);
		base.GlobalParams.AddParam(param9);
		Param param10 = new Param(new ParamAddress(ParamID.DigitalOutputMode_1_2), "Digital Output Mode 2", converter4);
		base.GlobalParams.AddParam(param10);
		Param param11 = new Param(new ParamAddress(ParamID.ClockSource_1), "Clock Source", new TablePrmConverter(new string[3] { "44.1kHz", "48kHz", "Digital" }));
		base.GlobalParams.AddParam(param11);
		Param param12 = new Param(new ParamAddress(ParamID.BypassMode_1), "Bypass Mode", new TablePrmConverter(new string[4] { "Dry", "Mute", "Input Dry", "Input Mute" }));
		base.GlobalParams.AddParam(param12);
		Param param13 = new Param(new ParamAddress(ParamID.MidiChannel_1), "MIDI Channel 1", converters);
		base.GlobalParams.AddParam(param13);
		Param param14 = new Param(new ParamAddress(ParamID.MidiChannel_1_2), "MIDI Channel 2", converters);
		base.GlobalParams.AddParam(param14);
		_delayTimeDisplayMode = new Param(new ParamAddress(ParamID.DelayTimeDisplayMode_1), "Delay Time Display", new TablePrmConverter(new string[2] { "Time", "BPM" }));
		base.GlobalParams.AddParam(_delayTimeDisplayMode);
		Param param15 = new Param(new ParamAddress(ParamID.FootswitchAMode), "Footswitch A Mode", converter5);
		base.GlobalParams.AddParam(param15);
		Param param16 = new Param(new ParamAddress(ParamID.FootswitchBMode), "Footswitch B Mode", converter5);
		base.GlobalParams.AddParam(param16);
		Param param17 = new Param(new ParamAddress(ParamID.GlobalBypass_1), "Global Bypass", new TablePrmConverter(new string[2] { "Enabled", "Bypassed" }));
		base.GlobalParams.AddParam(param17);
		Param param18 = new Param(new ParamAddress(ParamID.MidiClockSyncEnable_1), "MIDI Clock Sync", converter);
		base.GlobalParams.AddParam(param18);
		Param param19 = new Param(new ParamAddress(ParamID.MidiTempoSyncActive_1), "MIDI Tempo Sync Active", converter);
		base.GlobalParams.AddParam(param19);
		Param param20 = new Param(new ParamAddress(ParamID.MidiCCEnable_1), "MIDI CC Enable", converter);
		base.GlobalParams.AddParam(param20);
		Param param21 = new Param(new ParamAddress(ParamID.MidiPrgChangeEnable_1), "MIDI Program Change Enable", converter);
		base.GlobalParams.AddParam(param21);
		base.CreateGlobalParams();
	}

	public override byte[] GetBulkDump()
	{
		Cursor.Current = Cursors.WaitCursor;
		MemoryStream memoryStream = null;
		BinaryWriter writer = null;
		try
		{
			if (base.StatusMonitor != null)
			{
				base.StatusMonitor.PushStatus("Receiving bulk message 1");
			}
			byte[] data = new byte[1];
			ProcedureOutMessage reqMsg = new ProcedureOutMessage(CommMsgID.ReqBulkDump, data);
			CommMsgID[] respIDs = new CommMsgID[9]
			{
				CommMsgID.RxBulkStart,
				CommMsgID.RxGlobalParams,
				CommMsgID.RxBankPresetNames,
				CommMsgID.RxPresetStart,
				CommMsgID.RxPresetParams,
				CommMsgID.RxObject,
				CommMsgID.RxPresetEnd,
				CommMsgID.RxTable,
				CommMsgID.RxBulkEnd
			};
			memoryStream = new MemoryStream();
			writer = new BinaryWriter(memoryStream);
			writer.Write((short)2);
			int totalMsgCount = 0;
			int receivedMsgCount = 0;
			RequestedMessageReceived rxCallback = delegate(DeviceInMessage msg, object state)
			{
				if (base.StatusMonitor != null)
				{
					base.StatusMonitor.PopStatus();
				}
				if (msg.Payload.ID == CommMsgID.RxBulkStart)
				{
					totalMsgCount = msg.Payload.ReadUshort();
					msg.Payload.ReadUint();
					if (base.ProgressMonitor != null)
					{
						base.ProgressMonitor.Max = totalMsgCount;
					}
				}
				receivedMsgCount++;
				if (base.StatusMonitor != null)
				{
					base.StatusMonitor.PushStatus("Receiving bulk message " + receivedMsgCount + " of " + totalMsgCount + "...");
				}
				if (base.ProgressMonitor != null)
				{
					base.ProgressMonitor.Position++;
				}
				writer.Write((byte)msg.Header.ProductID);
				writer.Write(msg.Header.DeviceID);
				writer.Write((byte)msg.Payload.ID);
				writer.Write(msg.Payload.DataLength);
				writer.Write(msg.Payload.Data);
			};
			VirtualDeviceInfo info = new VirtualDeviceInfo(new DeviceMessageHeader(ManufacturerID.Lexicon, FamilyID.LexiconProFxProcessor), Name, base.DeviceInfo.Port);
			base.CommManager.RequestDeviceMessages(info, reqMsg, respIDs, 5000, rxCallback, null);
		}
		finally
		{
			if (base.StatusMonitor != null)
			{
				base.StatusMonitor.PopStatus();
			}
			if (base.ProgressMonitor != null)
			{
				base.ProgressMonitor.Position = base.ProgressMonitor.Max;
			}
			if (writer != null)
			{
				writer.Close();
			}
			else
			{
				memoryStream?.Close();
			}
			Cursor.Current = Cursors.Default;
		}
		return memoryStream.ToArray();
	}

	public override void SendBulkDump(byte[] bulkData)
	{
		Cursor.Current = Cursors.WaitCursor;
		MemoryStream memoryStream = null;
		BinaryReader binaryReader = null;
		try
		{
			memoryStream = new MemoryStream(bulkData);
			binaryReader = new BinaryReader(memoryStream);
			short num = binaryReader.ReadInt16();
			if (num != 2)
			{
				throw new ApplicationException("Wrong file format");
			}
			int num2 = 0;
			while (memoryStream.Position < memoryStream.Length)
			{
				binaryReader.ReadByte();
				binaryReader.ReadByte();
				binaryReader.ReadByte();
				int num3 = binaryReader.ReadInt32();
				memoryStream.Position += num3;
				num2++;
			}
			if (base.ProgressMonitor != null)
			{
				base.ProgressMonitor.Max = num2;
			}
			memoryStream.Position = 2L;
			VirtualDeviceInfo virtualDeviceInfo = new VirtualDeviceInfo(new DeviceMessageHeader(ManufacturerID.Lexicon, FamilyID.LexiconProFxProcessor), Name, base.DeviceInfo.Port);
			for (int i = 0; i < num2; i++)
			{
				virtualDeviceInfo.MessageHeader.ProductID = (ProductID)binaryReader.ReadByte();
				virtualDeviceInfo.MessageHeader.DeviceID = binaryReader.ReadByte();
				CommMsgID id = (CommMsgID)binaryReader.ReadByte();
				int num3 = binaryReader.ReadInt32();
				byte[] data = binaryReader.ReadBytes(num3);
				ProcedureOutMessage outMsg = new ProcedureOutMessage(id, data);
				if (i < num2)
				{
					base.CommManager.SendAndReceiveOneDeviceMessage(virtualDeviceInfo, outMsg, CommMsgID.Ack, 2000, "Sending bulk message " + (i + 1) + " of " + num2 + "...", null);
				}
				else
				{
					base.CommManager.SendAndReceiveOneDeviceMessage(base.DeviceInfo, outMsg, CommMsgID.Ack, 30000, "Sending bulk message " + (i + 1) + " of " + num2 + "...", "Waiting for presets to be stored...");
				}
				if (base.ProgressMonitor != null)
				{
					base.ProgressMonitor.Position++;
				}
			}
			if (base.ParentDevice != null)
			{
				base.ParentDevice.OnBulkDumpRestored();
			}
			OnBulkDumpRestored();
		}
		finally
		{
			if (binaryReader != null)
			{
				binaryReader.Close();
			}
			else
			{
				memoryStream?.Close();
			}
			if (base.ProgressMonitor != null)
			{
				base.ProgressMonitor.Position = base.ProgressMonitor.Max;
			}
		}
	}
}
