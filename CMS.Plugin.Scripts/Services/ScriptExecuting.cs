using System;
using System.Threading.Tasks;
using CMS.Project;
using CMS.Project.Abstractions;
using CMS.Unit.Scripts.Abstractions;
using Grpc.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Syc.ScriptExecuter.Service;

namespace CMS.Plugin.Scripts.Services;

public class ScriptExecuting : Executing.ExecutingBase
{
	public ScriptExecutorProviderManager ScriptExecutorProviderManager { get; }

	public IServiceProvider Provider { get; }

	public ILogger<ScriptExecuting> Logger { get; }

	public ScriptExecuting(ScriptExecutorProviderManager scriptExecutorProviderManager, IServiceProvider provider, ILogger<ScriptExecuting> logger)
	{
		ScriptExecutorProviderManager = scriptExecutorProviderManager;
		Provider = provider;
		Logger = logger;
	}

	public override async Task<ExecutingReponse> Execute(ExecutingRequest request, ServerCallContext context)
	{
		string text = context.RequestHeaders.Get("x-project")?.Value;
		if (!string.IsNullOrEmpty(text))
		{
			IProjectContext ctx = Provider.GetRequiredService<IProjectContext>();
			CMS.Project.Project project = await Provider.GetRequiredService<IProjectStorage>().GetProjectAsync(text);
			if (project != null)
			{
				ctx.Project = project;
				Logger.LogInformation("Switched project to {id}", project.Info.Id);
			}
		}
		ScriptExecuteIdentity key = new ScriptExecuteIdentity(request.Namespace, request.Method);
		if (ScriptExecutorProviderManager.TryGetValue(key, out IScriptExecutorFactory value))
		{
			string[] value2 = await value.CreateScriptExecutor(Provider).ExecuteAsync(Provider, JsonConvert.DeserializeObject<string[]>(request.Args));
			return new ExecutingReponse
			{
				Id = request.Id,
				Namespace = request.Namespace,
				Method = request.Method,
				Result = JsonConvert.SerializeObject(value2)
			};
		}
		return new ExecutingReponse
		{
			IsNotFound = true
		};
	}
}
