using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace NetUpdaterClone.Core;

public static class FirmwareDownloader
{
	public static async Task<byte[]> DownloadAsync(string url, Action<string> statusCallback = null, CancellationToken ct = default(CancellationToken))
	{
		if (FirmwareResources.TryLoadByUrl(url, out var data))
		{
			statusCallback?.Invoke("Loading bundled firmware image...");
			ValidateImage(data);
			statusCallback?.Invoke("Download is complete");
			return data;
		}
		statusCallback?.Invoke("Connecting...");
		using HttpClientHandler handler = new HttpClientHandler
		{
			AutomaticDecompression = DecompressionMethods.All
		};
		using HttpClient client = new HttpClient(handler);
		client.Timeout = TimeSpan.FromSeconds(30L);
		client.DefaultRequestHeaders.UserAgent.ParseAdd("juce");
		client.DefaultRequestHeaders.Accept.ParseAdd("*/*");
		client.DefaultRequestHeaders.CacheControl = new CacheControlHeaderValue
		{
			NoCache = true
		};
		using HttpResponseMessage resp = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(continueOnCapturedContext: false);
		resp.EnsureSuccessStatusCode();
		byte[] result;
		await using (Stream stream = await resp.Content.ReadAsStreamAsync(ct).ConfigureAwait(continueOnCapturedContext: false))
		{
			using MemoryStream ms = new MemoryStream();
			byte[] buffer = new byte[1024];
			long total = 0L;
			int num;
			while ((num = await stream.ReadAsync(buffer, ct).ConfigureAwait(continueOnCapturedContext: false)) > 0)
			{
				ms.Write(buffer, 0, num);
				total += num;
				if (total < 1048576)
				{
					statusCallback?.Invoke($"Downloaded {total} bytes...");
				}
				else if (total < 10485760)
				{
					statusCallback?.Invoke($"Downloaded {total >> 10} KB...");
				}
				else
				{
					statusCallback?.Invoke($"Downloaded {(double)total / 1048576.0:0.###} MB...");
				}
			}
			statusCallback?.Invoke("Download is complete");
			byte[] array = ms.ToArray();
			ValidateImage(array);
			result = array;
		}
		return result;
	}

	private static void ValidateImage(byte[] data)
	{
		if (data.Length < 4 || BitConverter.ToUInt32(data, 0) != 83909632)
		{
			throw new InvalidOperationException("The downloaded image is corrupt or invalid");
		}
	}
}
