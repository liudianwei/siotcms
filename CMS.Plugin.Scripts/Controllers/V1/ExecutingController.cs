using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CMS.Plugin.Scripts.Services;
using CMS.Project;
using CMS.Unit.Scripts.Abstractions;
using Grpc.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Syc.ScriptExecuter.Service;

namespace CMS.Plugin.Scripts.Controllers.V1;

[ApiController]
[Route("api/v{version:apiVersion}/scripts/[controller]")]
[ApiVersion("1.0")]
public class ExecutingController : ControllerBase
{
	private readonly ScriptExecuterManager scriptService;

	private readonly IEnumerable<IScriptAddition> scriptAdditions;

	private readonly ILogger<ExecutingController> logger;

	public ExecutingController(ScriptExecuterManager scriptService, IEnumerable<IScriptAddition> scriptAdditions, ILogger<ExecutingController> logger)
	{
		this.scriptService = scriptService;
		this.scriptAdditions = scriptAdditions;
		this.logger = logger;
	}

	private IActionResult IdNotFound(Guid id)
	{
		return BadRequest($"Id {id} not found");
	}

	[HttpGet("commands")]
	public IActionResult Commands([FromServices] ScriptExecutorProviderManager manager)
	{
		Dictionary<string, IGrouping<string, ScriptMethodIdentity>> value = (from x in manager.Values.SelectMany((IScriptExecutorFactory x) => x.MethodIdentities)
			group x by x.Group into x
			orderby x.Key
			select x).ToDictionary((IGrouping<string, ScriptMethodIdentity> x) => x.Key);
		return Ok(value);
	}

	[HttpGet("list")]
	public async Task<IActionResult> List([FromQuery] Guid id)
	{
		ScriptInfo.ScriptInfoClient scriptInfoClient = scriptService.GetScriptInfoClient(id);
		if (scriptInfoClient == null)
		{
			return IdNotFound(id);
		}
		return Ok(await scriptInfoClient.GetListAsync(new EmptyRequest()));
	}

	[HttpGet("history")]
	public async Task<IActionResult> History([FromQuery] Guid id)
	{
		ScriptInfo.ScriptInfoClient scriptInfoClient = scriptService.GetScriptInfoClient(id);
		if (scriptInfoClient == null)
		{
			return IdNotFound(id);
		}
		return Ok(await scriptInfoClient.GetHistoryAsync(new EmptyRequest()));
	}

	[HttpGet("info/{traceId}")]
	public async Task<IActionResult> Info([FromQuery] Guid id, [FromRoute] string traceId)
	{
		ScriptInfo.ScriptInfoClient scriptInfoClient = scriptService.GetScriptInfoClient(id);
		if (scriptInfoClient == null)
		{
			return IdNotFound(id);
		}
		return Ok(await scriptInfoClient.GetInfoAsync(new GetInfoRequest
		{
			TraceId = traceId
		}));
	}

	[HttpPost("[action]/{traceId}/{wait}")]
	public async Task<IActionResult> Start(string traceId, bool wait, [FromQuery] Guid? id = null)
	{
		if (scriptService.ChannelCount == 0)
		{
			return BadRequest("No script executer");
		}
		ScriptInfo.ScriptInfoClient scriptInfoClient;
		if (id.HasValue)
		{
			scriptInfoClient = scriptService.GetScriptInfoClient(id.Value);
			if (scriptInfoClient == null)
			{
				return IdNotFound(id.Value);
			}
		}
		else
		{
			scriptInfoClient = scriptService.GetScriptInfoClient(out id);
		}
		Metadata metadata = new Metadata();
		metadata.Add("X-Project", HttpContext.Features.Get<CMS.Project.Project>()?.Info.Id ?? string.Empty);
		return Ok(await scriptInfoClient.StartAsync(new StartRequest
		{
			TraceId = traceId,
			Wait = wait
		}, metadata));
	}

	[HttpPost("[action]")]
	public async Task<IActionResult> Create([FromQuery] bool wait = true, [FromQuery] string? scriptId = null, [FromQuery] bool run = true, [FromQuery] string[]? ps = null, [FromQuery] string[]? arg = null, [FromQuery] Guid? id = null)
	{
		if (scriptService.ChannelCount == 0)
		{
			return BadRequest("No script executer");
		}
		ScriptInfo.ScriptInfoClient client = null;
		if (id.HasValue)
		{
			client = scriptService.GetScriptInfoClient(id.Value);
			if (client == null)
			{
				return IdNotFound(id.Value);
			}
		}
		else
		{
			client = scriptService.GetScriptInfoClient(out id);
		}
		string script = await new StreamReader(Request.Body).ReadToEndAsync();
		foreach (IScriptAddition item in scriptAdditions.Where((IScriptAddition x) => x.SendScripter))
		{
			script = item.Modify(script);
		}
		CreateRequest req = new CreateRequest
		{
			Run = run,
			Script = script,
			Wait = wait,
			ScriptId = scriptId
		};
		if (arg != null && arg.Length != 0)
		{
			req.Arguments.AddRange(arg);
		}
		if (ps != null && ps.Length != 0)
		{
			req.PackageSource.AddRange(ps);
		}
		Metadata metadata = new Metadata();
		CMS.Project.Project project = HttpContext.Features.Get<CMS.Project.Project>();
		metadata.Add("X-Project", project?.Info.Id ?? string.Empty);
		JsonResponse res = null;
		if (wait)
		{
			res = await client.CreateAsync(req, metadata);
		}
		else
		{
			Task.Factory.StartNew((Func<Task>)(async () =>
			{
				try
				{
					await client.CreateAsync(req, metadata);
				}
				catch (Exception exception)
				{
					logger.LogError(exception, "Fail to execute script");
					throw;
				}
			}));
		}
		return Ok(new { res, id });
	}
}
