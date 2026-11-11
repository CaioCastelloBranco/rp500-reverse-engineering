using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace Hmg.Comm;

public class DigiComm : IPort, IDisposable
{
	[StructLayout(LayoutKind.Sequential)]
	private class ExtDeviceMessageHeader : DeviceMessageHeader
	{
		public CommMsgID _procedureID;

		public CommMsgID ProcedureID => _procedureID;

		public static ExtDeviceMessageHeader FromDeviceMessage(DeviceOutMessage msg)
		{
			return new ExtDeviceMessageHeader(msg);
		}

		private ExtDeviceMessageHeader(DeviceOutMessage msg)
			: base(msg.Header)
		{
			_procedureID = msg.Payload.ID;
		}
	}

	private delegate bool CommInputCallbackInt(int portIdx, ExtDeviceMessageHeader header, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 3)] byte[] data, int dataLength);

	private delegate void CommErrorCallbackInt(int portIdx, [MarshalAs(UnmanagedType.LPStr)] string errMsg);

	private IntPtr _hAdapter;

	private string _name;

	private object _syncRoot;

	private CommInputCallbackInt msgReceived;

	private CommErrorCallbackInt errReported;

	public static string[] InPortNames
	{
		get
		{
			lock (typeof(DigiComm))
			{
				int numInPorts = GetNumInPorts();
				string[] array = new string[numInPorts];
				for (int i = 0; i < numInPorts; i++)
				{
					array[i] = GetInPortName(i);
				}
				return array;
			}
		}
	}

	public static string[] OutPortNames
	{
		get
		{
			lock (typeof(DigiComm))
			{
				int numOutPorts = GetNumOutPorts();
				string[] array = new string[numOutPorts];
				for (int i = 0; i < numOutPorts; i++)
				{
					array[i] = GetOutPortName(i);
				}
				return array;
			}
		}
	}

	public string Name => _name;

	public event EventHandler<DeviceMessageEventArgs> MessageReceived;

	public event EventHandler<CommInputErrorEventArgs> ErrorReported;

	[DllImport("DigiComm.dll", CharSet = CharSet.Ansi)]
	private static extern void ReenumPorts();

	[DllImport("DigiComm.dll", CharSet = CharSet.Ansi)]
	private static extern int GetNumInPorts();

	[DllImport("DigiComm.dll", CharSet = CharSet.Ansi)]
	private static extern void GetInPortName(int portIdx, StringBuilder name, int cap);

	[DllImport("DigiComm.dll", CharSet = CharSet.Ansi)]
	private static extern bool IsInPortOpen(int portIdx);

	[DllImport("DigiComm.dll", CharSet = CharSet.Ansi)]
	private static extern int GetNumOutPorts();

	[DllImport("DigiComm.dll", CharSet = CharSet.Ansi)]
	private static extern void GetOutPortName(int portIdx, StringBuilder name, int cap);

	[DllImport("DigiComm.dll", CharSet = CharSet.Ansi)]
	private static extern bool IsOutPortOpen(int portIdx);

	[DllImport("DigiComm.dll", CharSet = CharSet.Ansi)]
	private static extern IntPtr CreateIoAdapter(int inPortIdx, int outPortIdx);

	[DllImport("DigiComm.dll", CharSet = CharSet.Ansi)]
	private static extern bool DestroyIoAdapter(IntPtr hAdapter);

	[DllImport("DigiComm.dll", CharSet = CharSet.Ansi)]
	private static extern bool SendDeviceMsg(IntPtr hAdapter, ExtDeviceMessageHeader header, byte[] data, int dataLength, StringBuilder errMsg, int maxErrText);

	[DllImport("DigiComm.dll", CharSet = CharSet.Ansi, EntryPoint = "SetInputCallback")]
	private static extern void SetInputCallbackInt(IntPtr hAdapter, [MarshalAs(UnmanagedType.FunctionPtr)] CommInputCallbackInt callback);

	[DllImport("DigiComm.dll", CharSet = CharSet.Ansi)]
	private static extern void SetErrorCallback(IntPtr hAdapter, [MarshalAs(UnmanagedType.FunctionPtr)] CommErrorCallbackInt callback);

	[DllImport("DigiComm.dll", CharSet = CharSet.Ansi)]
	private static extern void SetManufID(int manufID, bool is2Bytes);

	public static DigiComm[] CreatePorts(string[] basePortNames)
	{
		int numInPorts = GetNumInPorts();
		int numOutPorts = GetNumOutPorts();
		List<DigiComm> list = new List<DigiComm>(Math.Min(numInPorts, numOutPorts));
		Regex regex = new Regex("\\((\\d+)\\)$");
		for (int i = 0; i < numInPorts; i++)
		{
			string inPortName = GetInPortName(i);
			foreach (string text in basePortNames)
			{
				if (!inPortName.Contains(text) || IsInPortOpen(i))
				{
					continue;
				}
				string text2 = null;
				Match match = regex.Match(inPortName);
				if (match.Success)
				{
					text2 = match.Groups[1].Value;
				}
				for (int k = 0; k < numOutPorts; k++)
				{
					string text3 = null;
					string outPortName = GetOutPortName(k);
					string text4 = text;
					if (!outPortName.Contains(text) || IsOutPortOpen(k))
					{
						continue;
					}
					Match match2 = regex.Match(outPortName);
					if (match2.Success)
					{
						text3 = match2.Groups[1].Value;
					}
					if (!(text3 != text2))
					{
						if (text2 != null)
						{
							text4 = text4 + " (" + text2 + ")";
						}
						try
						{
							DigiComm item = new DigiComm(i, k, text4);
							list.Add(item);
						}
						catch (CommMediaException)
						{
							continue;
						}
						break;
					}
				}
			}
		}
		return list.ToArray();
	}

	private DigiComm(int inPort, int outPort, string compositePortName)
	{
		_syncRoot = new object();
		_name = compositePortName;
		_hAdapter = CreateIoAdapter(inPort, outPort);
		if (_hAdapter == IntPtr.Zero)
		{
			throw new CommMediaException(CommMediaException.Cause.PortInUse);
		}
		errReported = OnErrorReported;
		SetErrorCallback(_hAdapter, errReported);
		msgReceived = OnMsgReceivedInt;
		SetInputCallbackInt(_hAdapter, msgReceived);
	}

	~DigiComm()
	{
		try
		{
			Close();
		}
		catch (CommMediaException)
		{
		}
	}

	void IDisposable.Dispose()
	{
		Close();
	}

	public void Close()
	{
		if (_hAdapter != IntPtr.Zero)
		{
			DestroyIoAdapter(_hAdapter);
			_hAdapter = IntPtr.Zero;
		}
		GC.SuppressFinalize(this);
	}

	public static void ReenumeratePorts()
	{
		lock (typeof(DigiComm))
		{
			ReenumPorts();
		}
	}

	private static string GetInPortName(int index)
	{
		lock (typeof(DigiComm))
		{
			StringBuilder stringBuilder = new StringBuilder(128);
			GetInPortName(index, stringBuilder, stringBuilder.Capacity);
			return stringBuilder.ToString();
		}
	}

	private static string GetOutPortName(int index)
	{
		lock (typeof(DigiComm))
		{
			StringBuilder stringBuilder = new StringBuilder(128);
			GetOutPortName(index, stringBuilder, stringBuilder.Capacity);
			return stringBuilder.ToString();
		}
	}

	public void SendDeviceMessage(DeviceOutMessage msg)
	{
		lock (_syncRoot)
		{
			if (_hAdapter == IntPtr.Zero)
			{
				throw new InvalidOperationException("Port is closed");
			}
			StringBuilder stringBuilder = new StringBuilder(128);
			ExtDeviceMessageHeader header = ExtDeviceMessageHeader.FromDeviceMessage(msg);
			if (!SendDeviceMsg(_hAdapter, header, msg.Payload.GetData(), msg.Payload.DataLength, stringBuilder, stringBuilder.Capacity))
			{
				throw new CommMediaException(stringBuilder.ToString());
			}
		}
	}

	private bool OnMsgReceivedInt(int portIndex, ExtDeviceMessageHeader header, byte[] data, int dataLength)
	{
		DeviceInMessage msg = new DeviceInMessage(header, new ProcedureInMessage(header.ProcedureID, data));
		return OnMsgReceived(msg);
	}

	protected virtual void OnErrorReported(int portIndex, string errMsg)
	{
		if (this.ErrorReported != null)
		{
			this.ErrorReported(this, new CommInputErrorEventArgs(errMsg));
		}
	}

	protected virtual bool OnMsgReceived(DeviceInMessage msg)
	{
		if (this.MessageReceived != null)
		{
			DeviceMessageEventArgs e = new DeviceMessageEventArgs(msg);
			this.MessageReceived(this, e);
			return e.Handled;
		}
		return false;
	}
}
