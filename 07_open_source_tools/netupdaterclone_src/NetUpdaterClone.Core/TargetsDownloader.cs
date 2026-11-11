using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace NetUpdaterClone.Core;

public static class TargetsDownloader
{
	public const string RemoteUrl = "http://www.lexiconpro.com/updater/common/config/UpdateTargets.xml";

	public const string LocalFileName = "UpdateTargets.xml";

	public static async Task<string> DownloadAsync(string localBasePath, Action<string> statusCallback, CancellationToken ct)
	{
		string text = null;
		string path = Path.Combine(localBasePath, "UpdateTargets.xml");
		if (File.Exists(path))
		{
			statusCallback?.Invoke("Reading UpdateTargets.xml from disk...");
			try
			{
				text = await File.ReadAllTextAsync(path, ct).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
				text = null;
			}
		}
		if (text == null)
		{
			text = await ReadEmbeddedAsync(statusCallback, ct).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (text == null)
		{
			string url = "http://www.lexiconpro.com/updater/common/config/UpdateTargets.xml?nocache=" + BuildNoCacheValue();
			statusCallback?.Invoke("Downloading Update Information...");
			text = await DownloadStringAsync(url, ct).ConfigureAwait(continueOnCapturedContext: false);
			if (text != null && text.TrimStart().StartsWith("<!DOCTYPE HTML", StringComparison.OrdinalIgnoreCase))
			{
				text = null;
			}
		}
		return text ?? throw new InvalidOperationException("A server connection could not be established");
	}

	private static async Task<string> ReadEmbeddedAsync(Action<string> statusCallback, CancellationToken ct)
	{
		try
		{
			Assembly assembly = typeof(TargetsDownloader).Assembly;
			string text = assembly.GetManifestResourceNames().FirstOrDefault((string n) => n.EndsWith(".UpdateTargets.xml", StringComparison.OrdinalIgnoreCase));
			if (text == null)
			{
				return null;
			}
			using Stream stream = assembly.GetManifestResourceStream(text);
			if (stream == null)
			{
				return null;
			}
			statusCallback?.Invoke("Reading embedded UpdateTargets.xml...");
			using StreamReader reader = new StreamReader(stream);
			return await reader.ReadToEndAsync(ct).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch
		{
			return null;
		}
	}

	public static string BuildNoCacheValue()
	{
		DateTime now = DateTime.Now;
		return Uri.EscapeDataString($"{now:h:mm:ss tt}".ToLowerInvariant());
	}

	public static async Task<string> DownloadStringAsync(string url, CancellationToken ct)
	{
		HttpClientHandler handler = new HttpClientHandler
		{
			AutomaticDecompression = DecompressionMethods.All,
			UseProxy = true
		};
		using HttpClient client = new HttpClient(handler);
		client.Timeout = TimeSpan.FromSeconds(30L);
		client.DefaultRequestHeaders.UserAgent.ParseAdd("juce");
		client.DefaultRequestHeaders.Accept.ParseAdd("*/*");
		client.DefaultRequestHeaders.CacheControl = new CacheControlHeaderValue
		{
			NoCache = true
		};
		using HttpResponseMessage resp = await client.GetAsync(url, ct).ConfigureAwait(continueOnCapturedContext: false);
		resp.EnsureSuccessStatusCode();
		return await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(continueOnCapturedContext: false);
	}
}
