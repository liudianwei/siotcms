using System.Net.Http;
using Microsoft.Extensions.ObjectPool;

namespace CMS.Unit.Peripheral.Respository.Abstractions;

public class HttpClientInfoPool : IPooledObjectPolicy<HttpClientInfo>
{
	public static readonly HttpClientInfoPool Instance = new HttpClientInfoPool();

	public ObjectPool<HttpClientInfo> Clients { get; }

	public HttpClientInfoPool()
	{
		Clients = new DefaultObjectPoolProvider().Create(this);
	}

	public HttpClientInfo Create()
	{
		SocketsHttpHandler handler = new SocketsHttpHandler();
		return new HttpClientInfo(new HttpClient(handler), handler);
	}

	public bool Return(HttpClientInfo obj)
	{
		return true;
	}
}
