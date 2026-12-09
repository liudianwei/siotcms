using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http.Connections;

namespace CMS.Framework.AspNetCore.Models.SignalR;

public class SignalREntrity
{
	public Type HubType { get; }

	public string Route { get; }

	public Action<HttpConnectionDispatcherOptions>? ConfigureOptions { get; set; }

	public Action<HubEndpointConventionBuilder>? HubBuilderAction { get; set; }

	public SignalREntrity(Type hubType, string route)
	{
		HubType = hubType ?? throw new ArgumentNullException("hubType");
		Route = route ?? throw new ArgumentNullException(route);
	}
}
