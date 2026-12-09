using System;

namespace SYC.SIOT.Client.Http;

public class HttpSiotClientOptions
{
	public string Address { get; set; } = "http://127.0.0.1:6700";

	public SiotHttpApiVersion ApiVersion { get; set; }

	public TimeSpan Timeout { get; set; } = TimeSpan.FromMinutes(5.0);
}
