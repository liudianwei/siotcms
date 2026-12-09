using System;
using System.Threading.Tasks;
using CMS.Plugin.Scripts.Services;
using Grpc.Net.Client;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Scripts.Controllers.V1;

[ApiController]
[Route("api/v{version:apiVersion}/scripts/[controller]")]
[ApiVersion("1.0")]
public class DiscoverController : ControllerBase
{
	private readonly ScriptExecuterManager scriptExecuterManager;

	public DiscoverController(ScriptExecuterManager scriptExecuterManager)
	{
		this.scriptExecuterManager = scriptExecuterManager;
	}

	[HttpPost("[action]")]
	public async Task<IActionResult> Regist([FromForm] string uri)
	{
		return Ok((await scriptExecuterManager.ConnectAsync(new Uri(uri), new GrpcChannelOptions())).ToString());
	}

	[HttpGet("[action]")]
	public IActionResult Ping([FromQuery] string id)
	{
		bool flag = scriptExecuterManager.Exists(Guid.Parse(id));
		return Ok(flag);
	}

	[HttpGet("[action]")]
	public IActionResult All()
	{
		return Ok(scriptExecuterManager.Ids);
	}
}
