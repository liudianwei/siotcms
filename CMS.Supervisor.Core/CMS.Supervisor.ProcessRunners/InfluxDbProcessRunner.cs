using System;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using CMS.Supervisor.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CMS.Supervisor.ProcessRunners;

public class InfluxDbProcessRunner : ProcessRunner
{
	internal class CheckSetupResult
	{
		[JsonPropertyName("allowed")]
		public bool Allowed { get; set; }
	}

	internal class SetupConfig
	{
		[JsonPropertyName("bucket")]
		public string Bucket { get; set; }

		[JsonPropertyName("org")]
		public string Org { get; set; }

		[JsonPropertyName("username")]
		public string UserName { get; set; }

		[JsonPropertyName("password")]
		public string Password { get; set; }

		[JsonPropertyName("token")]
		public string Token { get; set; }
	}

	private readonly HttpClient _client;

	private readonly StartupOptions _startupOptions;

	public override string ProcessName => "influxd.exe";

	public override string ProcessFolderName => "influxdb";

	public override string ProcessTitle => "InfluxDB";

	public string Arguments => string.Empty;

	public override bool SupportCancelSignal => true;

	public InfluxDbProcessRunner(IOptions<AppOptions> options, IHttpClientFactory httpClientFactory, ILogger<InfluxDbProcessRunner> logger)
		: base(logger)
	{
		_client = httpClientFactory.CreateClient();
		_client.BaseAddress = new Uri("http://127.0.0.1:8086");
		_startupOptions = options.Value.Startup;
	}

	public void SetStartInfo(bool hidden = true)
	{
		SetStartInfo((ProcessStartInfo startInfo) =>
		{
			startInfo.UseShellExecute = false;
			startInfo.CreateNoWindow = hidden;
			startInfo.Arguments = Arguments;
		});
	}

	public override int Start(bool waitForExit = false)
	{
		int result = base.Start(waitForExit);
		WaitForReady(_startupOptions.ReadyRetryCount, _startupOptions.ReadyRestartCount);
		if (EnsureSetup())
		{
			Setup();
		}
		return result;
	}

	private void WaitForReady(int retryCount = 15, int restartCount = 1)
	{
		bool flag = false;
		for (int i = 0; i < retryCount; i++)
		{
			try
			{
				HttpResponseMessage result = _client.GetAsync("/ping").GetAwaiter().GetResult();
				if (result != null && result.IsSuccessStatusCode)
				{
					flag = true;
					break;
				}
			}
			catch
			{
			}
			Task.Delay(TimeSpan.FromSeconds(1.0)).Wait();
		}
		if (!flag)
		{
			if (restartCount <= 0)
			{
				throw new Exception("InfluxDb ping failed");
			}
			base.Stop();
			base.Start();
			restartCount--;
			WaitForReady(retryCount, restartCount);
		}
	}

	private bool EnsureSetup()
	{
		return (_client.GetFromJsonAsync<CheckSetupResult>("/api/v2/setup").GetAwaiter().GetResult() ?? throw new Exception("InfluxDb check setup failed")).Allowed;
	}

	private void Setup()
	{
		SetupConfig value = new SetupConfig
		{
			Bucket = "cms",
			Org = "cms",
			UserName = "syc",
			Password = "SYC888888",
			Token = "gvFAN5ToNJ5ZM-BZdGuiFv1SpqP2_GW5GZWWvOcolNu3iajBQldkWz9IqAr9npv7kqwWAd0jQ7chR0gKVFmBEg=="
		};
		_client.PostAsJsonAsync("/api/v2/setup", value).GetAwaiter().GetResult()
			.EnsureSuccessStatusCode();
	}
}
