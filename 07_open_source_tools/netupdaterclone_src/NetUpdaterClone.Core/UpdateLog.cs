using System;
using System.IO;

namespace NetUpdaterClone.Core;

public static class UpdateLog
{
	private static readonly object Lock = new object();

	public static string LogPath { get; } = Path.Combine(AppContext.BaseDirectory, "Digitech RP Series Firmware Updater.log");

	public static void Write(string message)
	{
		try
		{
			lock (Lock)
			{
				File.AppendAllText(LogPath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {message}{Environment.NewLine}");
			}
		}
		catch
		{
		}
	}

	public static string Hex(byte[] data)
	{
		if (data == null)
		{
			return "<null>";
		}
		if (data.Length > 2048)
		{
			string value = Convert.ToHexString(data, 0, 1024);
			return $"{value}... (+{data.Length - 1024} bytes)";
		}
		return Convert.ToHexString(data);
	}
}
