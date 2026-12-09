using System;
using System.Net.Http;

namespace CMS.Unit.Peripheral.Respository.Abstractions;

public class HttpClientInfo : IDisposable
{
	public HttpClient Client { get; }

	public SocketsHttpHandler Handler { get; }

	public HttpClientInfo(HttpClient client, SocketsHttpHandler handler)
	{
		Client = client;
		Handler = handler;
	}

	public void Dispose()
	{
		Client.Dispose();
	}
}
