using Microsoft.AspNetCore.Authentication;

namespace CMS.Supervisor.Api;

public static class HashBearerExtensions
{
	public static AuthenticationBuilder AddHashBearer(this AuthenticationBuilder builder)
	{
		builder.AddScheme<HashBearerOptions, HashBearerHandler>("Bearer", (HashBearerOptions _) =>
		{
		});
		return builder;
	}
}
