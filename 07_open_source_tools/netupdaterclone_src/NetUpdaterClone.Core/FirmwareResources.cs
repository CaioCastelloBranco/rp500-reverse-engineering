using System;
using System.IO;

namespace NetUpdaterClone.Core;

public static class FirmwareResources
{
	private static readonly Lazy<string[]> ResourceNames = new Lazy<string[]>(() => typeof(FirmwareResources).Assembly.GetManifestResourceNames());

	public static bool TryLoadByUrl(string imageUrl, out byte[] data)
	{
		data = null;
		try
		{
			string fileName = Path.GetFileName(new Uri(imageUrl).AbsolutePath);
			if (string.IsNullOrEmpty(fileName))
			{
				return false;
			}
			string value = "." + fileName;
			string[] value2 = ResourceNames.Value;
			foreach (string text in value2)
			{
				if (!text.EndsWith(value, StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				using Stream stream = typeof(FirmwareResources).Assembly.GetManifestResourceStream(text);
				if (stream == null)
				{
					continue;
				}
				using MemoryStream memoryStream = new MemoryStream();
				stream.CopyTo(memoryStream);
				data = memoryStream.ToArray();
				return true;
			}
		}
		catch
		{
			data = null;
		}
		return false;
	}
}
