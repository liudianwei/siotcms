using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMS.Plugin.Scripts.Services;
using CMS.Project;
using CMS.Project.Abstractions;
using CMS.Unit.Scripts.Abstractions;
using CMS.Unit.Scripts.Models;
using Grpc.Core;
using MediatR;
using Microsoft.Extensions.Logging;
using Syc.ScriptExecuter.Service;

namespace CMS.Plugin.Scripts.Handlers;

/// <summary>
/// 脚本执行请求处理器
/// </summary>
public class ScriptExecutionHandler : IRequestHandler<ScriptExecutionRequest, ScriptExecutionResponse>
{
	private readonly ScriptExecuterManager scriptService;

	private readonly IEnumerable<IScriptAddition> scriptAdditions;

	private readonly IProjectAccessor projectAccessor;

	private readonly ILogger<ScriptExecutionHandler> logger;

	public ScriptExecutionHandler(ScriptExecuterManager scriptService, IEnumerable<IScriptAddition> scriptAdditions, ILogger<ScriptExecutionHandler> logger, IProjectAccessor projectAccessor)
	{
		this.scriptService = scriptService;
		this.scriptAdditions = scriptAdditions;
		this.logger = logger;
		this.projectAccessor = projectAccessor;
	}

	public async Task<ScriptExecutionResponse> Handle(ScriptExecutionRequest request, CancellationToken cancellationToken)
	{
		try
		{
			if (scriptService.ChannelCount == 0)
			{
				return new ScriptExecutionResponse
				{
					Success = false,
					ErrorMessage = "No script executer available"
				};
			}
			ScriptInfo.ScriptInfoClient client = null;
			Guid? executerId = request.ExecuterId;
			if (executerId.HasValue)
			{
				client = scriptService.GetScriptInfoClient(executerId.Value);
				if (client == null)
				{
					return new ScriptExecutionResponse
					{
						Success = false,
						ErrorMessage = $"Script executer with id {executerId} not found"
					};
				}
			}
			else
			{
				client = scriptService.GetScriptInfoClient(out executerId);
			}
			string script = request.Script;
			foreach (IScriptAddition item in scriptAdditions.Where((IScriptAddition x) => x.SendScripter))
			{
				script = item.Modify(script);
			}
			CreateRequest createRequest = new CreateRequest
			{
				Run = request.Run,
				Script = script,
				Wait = request.Wait,
				ScriptId = request.ScriptId
			};
			string[]? arguments = request.Arguments;
			if (arguments != null && arguments.Length != 0)
			{
				createRequest.Arguments.AddRange(request.Arguments);
			}
			string[]? packageSources = request.PackageSources;
			if (packageSources != null && packageSources.Length != 0)
			{
				createRequest.PackageSource.AddRange(request.PackageSources);
			}
			Metadata metadata = new Metadata();
			CMS.Project.Project project = await projectAccessor.GetProjectAsync();
			metadata.Add("X-Project", project?.Info.Id ?? string.Empty);
			JsonResponse result = null;
			if (request.Wait)
			{
				ScriptInfo.ScriptInfoClient scriptInfoClient = client;
				CreateRequest request2 = createRequest;
				Metadata headers = metadata;
				CancellationToken cancellationToken2 = cancellationToken;
				result = await scriptInfoClient.CreateAsync(request2, headers, null, cancellationToken2);
			}
			else
			{
				Task.Factory.StartNew((Func<Task>)(async () =>
				{
					try
					{
						ScriptInfo.ScriptInfoClient scriptInfoClient2 = client;
						CreateRequest request3 = createRequest;
						Metadata headers2 = metadata;
						CancellationToken cancellationToken3 = cancellationToken;
						await scriptInfoClient2.CreateAsync(request3, headers2, null, cancellationToken3);
					}
					catch (Exception exception)
					{
						logger.LogError(exception, "Failed to execute script asynchronously");
					}
				}), cancellationToken);
			}
			return new ScriptExecutionResponse
			{
				ExecuterId = executerId.Value,
				Result = result,
				Success = true
			};
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "Error occurred while executing script");
			return new ScriptExecutionResponse
			{
				Success = false,
				ErrorMessage = ex.Message
			};
		}
	}
}
