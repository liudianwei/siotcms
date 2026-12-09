using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Environment;
using CMS.Framework.Authorization;
using CMS.Framework.Variable.Protocol;
using CMS.Project.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Repository.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Core.Controllers;

/// <summary>
/// 许可
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class LicenseController : ControllerBase
{
	/// <summary>
	/// Api版本
	/// </summary>
	/// <returns></returns>
	[AllowAnonymous]
	[HttpGet("info")]
	public IActionResult GetLicenseInfo([FromServices] IServiceProvider serviceProvider, [FromServices] IProjectRunner projectRunner, [FromServices] AppEnvironment appEnvironment, [FromServices] ProtocolCache protocolCache, [FromServices] IAuthorizationInfoService authorizationInfoService, [FromServices] IEnumerable<IProjectService> proejctServices)
	{
		int usedVariables = 0;
		int usedDevices = 0;
		if (projectRunner.Current != null)
		{
			IVarTagRepository requiredService = serviceProvider.GetRequiredService<IVarTagRepository>();
			IVarTunnelRepository requiredService2 = serviceProvider.GetRequiredService<IVarTunnelRepository>();
			usedVariables = (from x in requiredService.AsQueryable()
				where (int)x.Type == 1
				select x).Count();
			List<VarTunnel> tunnels = (from x in requiredService2.AsQueryable()
				where (int)x.Type == 1
				select x).ToList();
			tunnels.ToList().ForEach((VarTunnel tunnel) =>
			{
				if (tunnel.ParentId.HasValue && tunnel.ParentId.Value > 0)
				{
					tunnels.Remove(tunnel);
				}
			});
			usedDevices = tunnels.Count;
		}
		return Ok(new
		{
			usedVariables = usedVariables,
			totalVariable = authorizationInfoService.TagLimit,
			usedDevices = usedDevices,
			totalDevices = authorizationInfoService.TunnelLimit,
			useClient = authorizationInfoService.AccessibleIps.Count,
			totalClient = authorizationInfoService.ClientLimit,
			services = (from s in authorizationInfoService.Services
				where proejctServices.Any((IProjectService p) => s.Equals(p.Key) && p.AuthRequired)
				select proejctServices.Any((IProjectService p) => s.Equals(p.Key)) ? new KeyValuePair<string, string>(s, proejctServices.First((IProjectService p) => s.Equals(p.Key)).Description) : new KeyValuePair<string, string>(s, s)).ToDictionary((KeyValuePair<string, string> k) => k.Key, (KeyValuePair<string, string> v) => v.Value),
			protocals = authorizationInfoService.Protocols.Select((string s) => AuthorizationConsts.FreeProtocols.ContainsKey(s) ? new KeyValuePair<string, string>(s, AuthorizationConsts.FreeProtocols[s]) : new KeyValuePair<string, string>(s, s)).ToDictionary((KeyValuePair<string, string> k) => k.Key, (KeyValuePair<string, string> v) => v.Value),
			components = authorizationInfoService.Components.Select((string s) => AuthorizationConsts.FreeComponents.ContainsKey(s) ? new KeyValuePair<string, string>(s, AuthorizationConsts.FreeComponents[s]) : new KeyValuePair<string, string>(s, s)).ToDictionary((KeyValuePair<string, string> k) => k.Key, (KeyValuePair<string, string> v) => v.Value)
		});
	}
}
