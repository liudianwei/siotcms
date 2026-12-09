using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.RuntimeValue.Abstractions;

public static class VariableDataCachePoolExtensions
{
	public static IVariableDataCache? TryGetDataCacheForClientId(this IVariableDataCachePool pool)
	{
		string text = pool.TryGetClientId();
		if (!string.IsNullOrWhiteSpace(text))
		{
			return pool.GetDataCache(text);
		}
		return null;
	}

	public static string? TryGetClientId(this IVariableDataCachePool pool)
	{
		IHttpContextAccessor requiredService = pool.ServiceScope.ServiceProvider.GetRequiredService<IHttpContextAccessor>();
		if (requiredService.HttpContext != null && requiredService.HttpContext.Request.Cookies.TryGetValue("clientId", out string value) && !string.IsNullOrWhiteSpace(value))
		{
			return value;
		}
		return null;
	}
}
