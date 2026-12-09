using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace CMS.Framework.Authorization.Extensions;

public static class EndpointRouteBuilderExtensions
{
	public static HubEndpointConventionBuilder MapCmsV2Authorization(this IEndpointRouteBuilder endpoints)
	{
		return endpoints.MapHub<AuthorizationHub>("/hubs/v1/cmsv2authorization");
	}
}
