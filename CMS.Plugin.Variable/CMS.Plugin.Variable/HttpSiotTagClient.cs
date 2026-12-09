using SYC.SIOT.Client;
using SYC.SIOT.Client.Http;
using SYC.SIOT.Client.Http.RequestProvider;

namespace CMS.Plugin.Variable;

public class HttpSiotTagClient : HttpSiotClient
{
	public HttpSiotTagClient(SiotHttpApiVersion version, IHttpRequestProvider requestProvider, ISiotClientLogger logger)
		: base(version, requestProvider, logger)
	{
	}
}
