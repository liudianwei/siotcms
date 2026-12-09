using System;
using System.Threading.Tasks;

namespace SYC.SIOT.Client.Http.RequestProvider;

public interface IHttpRequestProvider
{
	Task<string> PostAsync(string uri, string content, Guid? traceId = null);

	Task<string> PostAsync(string uri, string content, string traceId);
}
