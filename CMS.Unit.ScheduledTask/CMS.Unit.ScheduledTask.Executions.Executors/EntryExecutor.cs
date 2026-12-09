using System;
using System.Threading.Tasks;
using CMS.Unit.ScheduledTask.Executions.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.ScheduledTask.Executions.Executors;

public class EntryExecutor : ActionExecutorBase
{
	private readonly IServiceProvider _serviceProvider;

	private readonly ILogger<EntryExecutor> _logger;

	public EntryExecutor(IServiceProvider serviceProvider, ILogger<EntryExecutor> logger)
	{
		_serviceProvider = serviceProvider;
		_logger = logger;
	}

	protected override async Task ExecuteInternalAsync(Node node)
	{
		IActionExecutor actionExecutor;
		if (NodeType.CallBlock.ToString() == node.Class)
		{
			actionExecutor = GetCallBlockExecute(node);
		}
		else if (NodeType.IfBlock.ToString() == node.Class)
		{
			actionExecutor = _serviceProvider.GetRequiredService<IfExecutor>();
		}
		else if (NodeType.ElseIfBlock.ToString() == node.Class)
		{
			actionExecutor = _serviceProvider.GetRequiredService<WrapExecutor>();
		}
		else if (NodeType.ElseBlock.ToString() == node.Class)
		{
			actionExecutor = _serviceProvider.GetRequiredService<WrapExecutor>();
		}
		else if (NodeType.SwitchBlock.ToString() == node.Class)
		{
			actionExecutor = _serviceProvider.GetRequiredService<SwitchExecutor>();
		}
		else if (NodeType.CaseBlock.ToString() == node.Class)
		{
			actionExecutor = _serviceProvider.GetRequiredService<WrapExecutor>();
		}
		else
		{
			if (!(NodeType.DefaultBlock.ToString() == node.Class))
			{
				if (!(NodeType.CommentBlock.ToString() == node.Class))
				{
					_logger.LogWarning("The node type " + node.Class + " is not supported, will skip execution.");
				}
				return;
			}
			actionExecutor = _serviceProvider.GetRequiredService<WrapExecutor>();
		}
		this.AddChildren(actionExecutor);
		await actionExecutor.ExecuteAsync(node);
	}

	private IActionExecutor GetCallBlockExecute(Node node)
	{
		if (string.IsNullOrWhiteSpace(node.Method))
		{
			throw new ArgumentException("Method of CallBlock " + node.Id + " is required");
		}
		return node.Method switch
		{
			"setVariable" => (IActionExecutor)_serviceProvider.GetRequiredService<SetVariableExecutor>(), 
			"batchSetVariable" => _serviceProvider.GetRequiredService<SetVariablesExecutor>(), 
			"executeScript" => _serviceProvider.GetRequiredService<ExecuteScriptExecutor>(), 
			"requestApi" => _serviceProvider.GetRequiredService<RequestApiExecutor>(), 
			"sheetDataCRUDExecute" => _serviceProvider.GetRequiredService<DataCrudExecutor>(), 
			"sheetDataQueryAndPostVariable" => _serviceProvider.GetRequiredService<DataQueryExecutor>(), 
			"getVariables" => _serviceProvider.GetRequiredService<GetVariablesExecutor>(), 
			"waiting" => _serviceProvider.GetRequiredService<WaitingExecutor>(), 
			_ => _serviceProvider.GetRequiredService<NotSupportedExecutor>(), 
		};
	}

	public void Clear()
	{
		Tracks.Clear();
		Childrens.Clear();
	}
}
