using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace NetUpdaterClone.Core;

public sealed class MidiTargetDevice : IDisposable
{
	public const int IdentityTimeoutMs = 500;

	public const int VersionTimeoutMs = 1000;

	public const int QuickTimeoutMs = 8000;

	public const int ShortTimeoutMs = 1000;

	public ProductInfo Product;

	public int InPortIndex = -1;

	public int OutPortIndex = -1;

	public string DisplayId = "";

	public string CurrentVersion = "";

	public bool InUpdateMode;

	private byte _sessionByte = 127;

	private nint _hMidiIn;

	private nint _hMidiOut;

	private MidiInProc _inProc;

	private GCHandle _inProcHandle;

	private readonly object _rxLock = new object();

	private byte[] _rxData;

	private readonly AutoResetEvent _rxEvent = new AutoResetEvent(initialState: false);

	private const int RxBufferSize = 4096;

	private byte[] _rxBuffer;

	private GCHandle _rxBufferHandle;

	private nint _rxHdrPtr;

	private volatile bool _closing;

	private bool _disposed;

	private byte ProductByte => (byte)(InUpdateMode ? Product.UpdateProductId : Product.ProductId);

	public MidiTargetDevice(ProductInfo product, int inPort, int outPort)
	{
		Product = product;
		InPortIndex = inPort;
		OutPortIndex = outPort;
	}

	public void OpenMidi()
	{
		CloseMidi();
		_closing = false;
		UpdateLog.Write($"OpenMidi: in={InPortIndex} out={OutPortIndex} product={Product.Name} family=0x{Product.FamilyId:X2} productId=0x{Product.ProductId:X2} updateProductId=0x{Product.UpdateProductId:X2} brand={Product.BrandId}");
		_inProc = OnMidiInMessage;
		_inProcHandle = GCHandle.Alloc(_inProc);
		try
		{
			uint num = WinMidi.midiInOpen(out _hMidiIn, (uint)InPortIndex, _inProc, GCHandle.ToIntPtr(_inProcHandle), 196608u);
			if (num != 0)
			{
				throw new CommHostException("midiInOpen failed: " + WinMidi.MidiError(num), 0);
			}
			_rxBuffer = new byte[4096];
			_rxBufferHandle = GCHandle.Alloc(_rxBuffer, GCHandleType.Pinned);
			_rxHdrPtr = Marshal.AllocHGlobal(Marshal.SizeOf<MIDIHDR>());
			MIDIHDR structure = new MIDIHDR
			{
				lpData = _rxBufferHandle.AddrOfPinnedObject(),
				dwBufferLength = (uint)_rxBuffer.Length
			};
			structure.Init();
			Marshal.StructureToPtr(structure, _rxHdrPtr, fDeleteOld: false);
			if (WinMidi.midiInPrepareHeader(_hMidiIn, _rxHdrPtr, (uint)Marshal.SizeOf<MIDIHDR>()) != 0)
			{
				throw new CommHostException("midiInPrepareHeader failed", 0);
			}
			if (WinMidi.midiInAddBuffer(_hMidiIn, _rxHdrPtr, (uint)Marshal.SizeOf<MIDIHDR>()) != 0)
			{
				throw new CommHostException("midiInAddBuffer failed", 0);
			}
			if (WinMidi.midiInStart(_hMidiIn) != 0)
			{
				throw new CommHostException("midiInStart failed", 0);
			}
			num = WinMidi.midiOutOpen(out _hMidiOut, (uint)OutPortIndex, IntPtr.Zero, IntPtr.Zero, 0u);
			if (num != 0)
			{
				throw new CommHostException("midiOutOpen failed: " + WinMidi.MidiError(num), 0);
			}
		}
		catch
		{
			CloseMidi();
			throw;
		}
	}

	public void CloseMidi()
	{
		bool flag = !_closing;
		if (flag)
		{
			UpdateLog.Write("CloseMidi begin");
		}
		_closing = true;
		nint hMidiIn = _hMidiIn;
		_hMidiIn = IntPtr.Zero;
		if (hMidiIn != IntPtr.Zero)
		{
			try
			{
				WinMidi.midiInReset(hMidiIn);
			}
			catch (Exception ex)
			{
				UpdateLog.Write("midiInReset error: " + ex.Message);
			}
			try
			{
				WinMidi.midiInStop(hMidiIn);
			}
			catch (Exception ex2)
			{
				UpdateLog.Write("midiInStop error: " + ex2.Message);
			}
			if (_rxHdrPtr != IntPtr.Zero)
			{
				try
				{
					WinMidi.midiInUnprepareHeader(hMidiIn, _rxHdrPtr, (uint)Marshal.SizeOf<MIDIHDR>());
				}
				catch (Exception ex3)
				{
					UpdateLog.Write("midiInUnprepareHeader error: " + ex3.Message);
				}
				try
				{
					Marshal.FreeHGlobal(_rxHdrPtr);
				}
				catch
				{
				}
				_rxHdrPtr = IntPtr.Zero;
			}
			try
			{
				WinMidi.midiInClose(hMidiIn);
			}
			catch (Exception ex4)
			{
				UpdateLog.Write("midiInClose error: " + ex4.Message);
			}
		}
		if (_rxBufferHandle.IsAllocated)
		{
			try
			{
				_rxBufferHandle.Free();
			}
			catch
			{
			}
		}
		_rxBuffer = null;
		if (_inProcHandle.IsAllocated)
		{
			try
			{
				_inProcHandle.Free();
			}
			catch
			{
			}
		}
		nint hMidiOut = _hMidiOut;
		_hMidiOut = IntPtr.Zero;
		if (hMidiOut != IntPtr.Zero)
		{
			try
			{
				WinMidi.midiOutClose(hMidiOut);
			}
			catch (Exception ex5)
			{
				UpdateLog.Write("midiOutClose error: " + ex5.Message);
			}
		}
		lock (_rxLock)
		{
			_rxData = null;
		}
		if (flag)
		{
			UpdateLog.Write("CloseMidi end");
		}
	}

	private void OnMidiInMessage(nint hMidiIn, uint msg, nint instance, nint param1, nint param2)
	{
		try
		{
			if (_closing || msg != 964 || param1 == IntPtr.Zero || _rxBuffer == null)
			{
				return;
			}
			nint num = Marshal.ReadIntPtr(param1, (int)Marshal.OffsetOf<MIDIHDR>("lpData"));
			int num2 = Marshal.ReadInt32(param1, (int)Marshal.OffsetOf<MIDIHDR>("dwBytesRecorded"));
			if (num != IntPtr.Zero && num2 > 0)
			{
				byte[] array = new byte[num2];
				Marshal.Copy(num, array, 0, num2);
				byte[] data = ((array.Length <= 64) ? array : array.Take(64).ToArray());
				UpdateLog.Write($"RX callback: {num2} bytes {UpdateLog.Hex(data)}{((array.Length > 64) ? "..." : "")}");
				if (num2 > 1)
				{
					lock (_rxLock)
					{
						_rxData = array;
					}
					_rxEvent.Set();
				}
			}
			if (!_closing && hMidiIn != IntPtr.Zero)
			{
				WinMidi.midiInAddBuffer(hMidiIn, param1, (uint)Marshal.SizeOf<MIDIHDR>());
			}
		}
		catch (Exception ex)
		{
			UpdateLog.Write("RX callback error: " + ex.GetType().Name + ": " + ex.Message);
		}
	}

	private void SendSysex(byte[] data)
	{
		UpdateLog.Write("TX: " + UpdateLog.Hex(data));
		nint num = Marshal.AllocHGlobal(data.Length);
		nint num2 = Marshal.AllocHGlobal(Marshal.SizeOf<MIDIHDR>());
		int ofs = (int)Marshal.OffsetOf<MIDIHDR>("dwFlags");
		try
		{
			Marshal.Copy(data, 0, num, data.Length);
			MIDIHDR structure = new MIDIHDR
			{
				lpData = num,
				dwBufferLength = (uint)data.Length
			};
			structure.Init();
			Marshal.StructureToPtr(structure, num2, fDeleteOld: false);
			if (WinMidi.midiOutPrepareHeader(_hMidiOut, num2, (uint)Marshal.SizeOf<MIDIHDR>()) != 0)
			{
				throw new CommHostException("midiOutPrepareHeader failed", 0);
			}
			try
			{
				if (WinMidi.midiOutLongMsg(_hMidiOut, num2, (uint)Marshal.SizeOf<MIDIHDR>()) != 0)
				{
					throw new CommHostException("midiOutLongMsg failed", 0);
				}
				Stopwatch stopwatch = Stopwatch.StartNew();
				while (((ulong)Marshal.ReadInt32(num2, ofs) & 1uL) == 0L)
				{
					if (stopwatch.ElapsedMilliseconds > 10000)
					{
						throw new CommHostException("midiOut timeout waiting for MHDR_DONE", 0);
					}
					Thread.Sleep(1);
				}
			}
			finally
			{
				for (int i = 0; i < 500; i++)
				{
					uint num3 = WinMidi.midiOutUnprepareHeader(_hMidiOut, num2, (uint)Marshal.SizeOf<MIDIHDR>());
					if (num3 != 0 && num3 == 65)
					{
						Thread.Sleep(2);
						continue;
					}
					break;
				}
			}
		}
		finally
		{
			Marshal.FreeHGlobal(num2);
			Marshal.FreeHGlobal(num);
		}
	}

	private byte[] BuildMessage(byte cmd, byte[] payload = null)
	{
		return SysexCodec.Build(Product.BrandId, _sessionByte, (byte)Product.FamilyId, ProductByte, cmd, payload);
	}

	private DecodedMessage Transact(byte cmd, byte[] payload, byte expectedCmd, int timeoutMs)
	{
		lock (_rxLock)
		{
			_rxData = null;
		}
		SendSysex(BuildMessage(cmd, payload));
		if (!_rxEvent.WaitOne(timeoutMs))
		{
			UpdateLog.Write($"RX: TIMEOUT after {timeoutMs} ms (expected cmd 0x{expectedCmd:X2})");
			throw new CommHostException("Timeout waiting for device response", 0);
		}
		byte[] rxData;
		lock (_rxLock)
		{
			rxData = _rxData;
		}
		UpdateLog.Write("RX: " + UpdateLog.Hex(rxData));
		DecodedMessage decodedMessage;
		try
		{
			decodedMessage = SysexCodec.Decode(rxData);
		}
		catch (InvalidOperationException ex)
		{
			UpdateLog.Write("RX decode failed: " + ex.Message);
			throw new CommHostException("Bad sysex response", 1);
		}
		if (decodedMessage.Cmd == expectedCmd)
		{
			if (decodedMessage.Cmd == 126)
			{
				return null;
			}
			return decodedMessage;
		}
		if (decodedMessage.Cmd == 127)
		{
			int num = ((decodedMessage.Remaining >= 1) ? decodedMessage.ReadByte() : 0);
			int num2 = ((decodedMessage.Remaining >= 1) ? decodedMessage.ReadByte() : 0);
			UpdateLog.Write($"RX: NAK 0x{num:X2} (detail 0x{num2:X2})");
			throw new CommTargetException(num, num2);
		}
		throw new CommHostException($"Unexpected response command 0x{decodedMessage.Cmd:X2}", 2);
	}

	public bool Identify()
	{
		UpdateLog.Write($"Identify start: {Product.Name} (session byte 0x{_sessionByte:X2})");
		OpenMidi();
		try
		{
			IdentifyInner();
			UpdateLog.Write($"Identity OK: sessionByte=0x{_sessionByte:X2} updateMode={InUpdateMode} id=\"{DisplayId}\"");
			if (!InUpdateMode)
			{
				QueryVersion();
				UpdateLog.Write("Version OK: \"" + CurrentVersion + "\"");
			}
			return true;
		}
		finally
		{
			CloseMidi();
		}
	}

	private void IdentifyInner()
	{
		try
		{
			DoIdentityQuery();
		}
		catch (CommHostException ex) when (ex.Code == 0)
		{
			if (Product.UpdateProductId == Product.ProductId)
			{
				throw;
			}
			byte[] source = SysexCodec.HeaderFor(Product.BrandId);
			List<byte> list = new List<byte> { 240 };
			list.AddRange(source.Skip(1));
			list.Add(_sessionByte);
			list.Add((byte)Product.UpdateProductId);
			list.Add((byte)Product.ProductId);
			list.Add(1);
			list.AddRange(SysexCodec.Pack(new byte[3] { 127, 127, 127 }));
			byte[] data = list.ToArray();
			list.Add((byte)SysexCodec.Checksum(data));
			list.Add(247);
			DecodedMessage msg = TransactRaw(list.ToArray(), 2, 500);
			ParseIdentityResponse(msg);
		}
	}

	private void DoIdentityQuery()
	{
		DecodedMessage msg = Transact(1, new byte[3] { 127, 127, 127 }, 2, 500);
		ParseIdentityResponse(msg);
	}

	private void ParseIdentityResponse(DecodedMessage msg)
	{
		_sessionByte = msg.ReadByte();
		msg.ReadByte();
		msg.ReadByte();
		byte b = msg.ReadByte();
		InUpdateMode = b != 0;
		if (msg.Remaining > 1)
		{
			msg.ReadByte();
			ReadString(msg);
			string displayId = ReadString(msg);
			DisplayId = displayId;
		}
	}

	private void QueryVersion()
	{
		DecodedMessage decodedMessage = Transact(8, null, 9, 1000);
		byte b = decodedMessage.ReadByte();
		byte b2 = decodedMessage.ReadByte();
		int num = (b2 >> 4) * 10 + (b2 & 0xF);
		int num2 = b;
		if (b == 0)
		{
			num2 = b2 >> 4;
			num = (b2 & 0xF) * 10;
		}
		if (num2 <= 9)
		{
			int num3 = ((num % 10 == 0) ? 1 : 2);
			CurrentVersion = ((double)num2 + (double)num / 10.0).ToString("F" + num3, CultureInfo.InvariantCulture);
		}
		else
		{
			CurrentVersion = $"{num2:X}{b2}";
		}
	}

	private static string ReadString(DecodedMessage msg)
	{
		List<byte> list = new List<byte>();
		while (msg.Remaining > 0)
		{
			byte b = msg.ReadByte();
			if (b == 0)
			{
				break;
			}
			list.Add(b);
		}
		return Encoding.UTF8.GetString(list.ToArray());
	}

	public bool PerformUpdate(byte[] imageData, Action<string> statusCallback = null, Action<double> progressCallback = null, CancellationToken ct = default(CancellationToken), bool dryRun = false)
	{
		ct.ThrowIfCancellationRequested();
		DigBinImage digBinImage = DigBinImage.Parse(imageData);
		long value = digBinImage.Records.Sum((DigBinImage.Record r) => r.Size);
		UpdateLog.Write($"Image: {digBinImage.Records.Count} records, {value} data bytes" + (dryRun ? " (DRY RUN - no data will be written)" : ""));
		OpenMidi();
		try
		{
			statusCallback?.Invoke("Initializing the device...");
			if (!InUpdateMode)
			{
				try
				{
					Transact(113, null, 126, 8000);
				}
				catch (CommHostException)
				{
					InUpdateMode = true;
				}
			}
			ct.ThrowIfCancellationRequested();
			if (Product.BrandId == 2 && Product.FamilyId == 92 && Product.ProductId == 4)
			{
				CloseMidi();
				OpenMidi();
			}
			Transact(123, new byte[1], 126, 1000);
			DecodedMessage decodedMessage = Transact(120, null, 121, 1000);
			decodedMessage.ReadByte();
			int num = decodedMessage.ReadWordBE();
			byte b = decodedMessage.ReadByte();
			List<(uint, uint)> list = new List<(uint, uint)>();
			for (int num2 = 0; num2 < b; num2++)
			{
				uint item = (uint)decodedMessage.ReadDwordBE();
				uint item2 = (uint)decodedMessage.ReadDwordBE();
				list.Add((item, item2));
			}
			UpdateLog.Write($"Flash map: maxBlock={num}, segments={b}");
			foreach (var (value2, value3) in list)
			{
				UpdateLog.Write($"  segment addr=0x{value2:X8} size=0x{value3:X8} ({value3} bytes)");
			}
			long num3 = 0L;
			foreach (var item5 in list)
			{
				uint item3 = item5.Item1;
				uint item4 = item5.Item2;
				num3 += digBinImage.Coverage(item3, item4);
			}
			UpdateLog.Write($"Data to write: {num3} bytes across segments (image bytes: {value})");
			if (dryRun)
			{
				statusCallback?.Invoke("DRY RUN OK: handshake and flash map verified, no data written. Power-cycle the device to return to normal operation.");
				UpdateLog.Write("Dry run complete - aborting before any write.");
				return false;
			}
			long num4 = 0L;
			foreach (var (num5, num6) in list)
			{
				ct.ThrowIfCancellationRequested();
				EraseIfMx200(num5);
				uint address = num5;
				long num7 = (long)num5 + (long)num6;
				while (address < num7 && address != uint.MaxValue)
				{
					ct.ThrowIfCancellationRequested();
					uint num8 = address;
					byte[] array = digBinImage.ReadBlock(ref address, (uint)num);
					if (array != null)
					{
						if (array.Length > num || array.Length > 65535)
						{
							throw new InvalidOperationException($"SAFETY STOP: block length {array.Length} exceeds device max {num} - aborting before write");
						}
						if (num8 < num5 || num8 >= num7)
						{
							throw new InvalidOperationException($"SAFETY STOP: block address 0x{num8:X8} outside device-declared segment [0x{num5:X8}, 0x{num7:X8}) - aborting before write");
						}
						if (!array.All((byte b2) => b2 == byte.MaxValue) || num6 <= num5)
						{
							SendDataBlock(num8, array);
						}
						num4 += array.Length;
						progressCallback?.Invoke((num3 > 0) ? ((double)num4 / (double)num3) : 0.0);
						statusCallback?.Invoke($"Writing at address: 0x{num8:X}");
					}
				}
			}
			statusCallback?.Invoke("Update is complete");
			return true;
		}
		finally
		{
			CloseMidi();
		}
	}

	private static byte[] BuildBlockPayload(uint addr, byte[] block)
	{
		byte[] array = new byte[6 + block.Length];
		array[0] = (byte)(addr >> 24);
		array[1] = (byte)(addr >> 16);
		array[2] = (byte)(addr >> 8);
		array[3] = (byte)addr;
		array[4] = (byte)(block.Length >> 8);
		array[5] = (byte)block.Length;
		Array.Copy(block, 0, array, 6, block.Length);
		return array;
	}

	private void SendDataBlock(uint addr, byte[] block)
	{
		byte[] payload = BuildBlockPayload(addr, block);
		int num = 0;
		while (true)
		{
			try
			{
				Transact(122, payload, 126, 8000);
				break;
			}
			catch (CommTargetException ex) when (ex.ErrorCode1 == 12 && num < 2)
			{
			}
			num++;
		}
	}

	private void EraseIfMx200(uint segmentAddr)
	{
		if (segmentAddr == 0 && Product.BrandId == 1 && Product.FamilyId == 26 && Product.ProductId == 1)
		{
			uint[] array = new uint[4] { 32768u, 24576u, 16384u, 0u };
			foreach (uint num in array)
			{
				Transact(123, new byte[1], 126, 1000);
				byte[] payload = new byte[7]
				{
					(byte)(num >> 24),
					(byte)(num >> 16),
					(byte)(num >> 8),
					(byte)num,
					0,
					1,
					255
				};
				Transact(122, payload, 126, 8000);
			}
		}
	}

	private DecodedMessage TransactRaw(byte[] rawMessage, byte expectedCmd, int timeoutMs)
	{
		lock (_rxLock)
		{
			_rxData = null;
		}
		SendSysex(rawMessage);
		if (!_rxEvent.WaitOne(timeoutMs))
		{
			throw new CommHostException("Timeout waiting for device response", 0);
		}
		byte[] rxData;
		lock (_rxLock)
		{
			rxData = _rxData;
		}
		DecodedMessage decodedMessage = SysexCodec.Decode(rxData);
		if (decodedMessage.Cmd == expectedCmd && decodedMessage.Cmd != 126)
		{
			return decodedMessage;
		}
		if (decodedMessage.Cmd == 127)
		{
			int code = ((decodedMessage.Remaining >= 1) ? decodedMessage.ReadByte() : 0);
			int code2 = ((decodedMessage.Remaining >= 1) ? decodedMessage.ReadByte() : 0);
			throw new CommTargetException(code, code2);
		}
		throw new CommHostException($"Unexpected response command 0x{decodedMessage.Cmd:X2}", 2);
	}

	public string FormatDisplayString()
	{
		string displayId = DisplayId;
		bool flag = !string.IsNullOrEmpty(displayId);
		if (InUpdateMode)
		{
			if (!flag)
			{
				return Product.Name + " (waiting for update)";
			}
			return Product.Name + " \"" + displayId + "\" (waiting for update)";
		}
		if (!flag)
		{
			return Product.Name + " (at version " + CurrentVersion + ")";
		}
		return $"{Product.Name} \"{displayId}\" (at version {CurrentVersion})";
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			CloseMidi();
		}
	}
}
