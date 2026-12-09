using System;
using Microsoft.Extensions.DependencyInjection;
using Structing.Core;
using Structing.Core.Annotations;

namespace CMS.Framework.AspNetCore.Annotations;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false, Inherited = false)]
public sealed class EnableCacheProxyAttribute : ServiceRegisterAttribute
{
	public Type? ServiceType { get; set; }

	public ServiceLifetime Lifetime { get; set; } = ServiceLifetime.Scoped;

	public override void Register(IRegisteContext context, Type type)
	{
		context.Services.AddProxy(ServiceType ?? type, Lifetime);
	}
}
