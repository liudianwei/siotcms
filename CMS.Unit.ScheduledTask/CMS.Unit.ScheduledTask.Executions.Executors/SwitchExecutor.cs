using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.DataPipline;
using CMS.Framework.Exceptions;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.ScheduledTask.Abstractions;
using CMS.Unit.ScheduledTask.Executions.Models;

namespace CMS.Unit.ScheduledTask.Executions.Executors;

public class SwitchExecutor : FolderExecutor
{
	public SwitchExecutor(EntryExecutor entryExecutor, IExpressionExecutor expressionExecutor)
		: base(entryExecutor, expressionExecutor)
	{
	}

	protected override async Task ExecuteInternalAsync(Node node)
	{
		string expression = node.Expression;
		if (string.IsNullOrWhiteSpace(expression))
		{
			AppendNewTrack("[判断]", 1);
			throw new CMSArgumentException("Expression of SwitchBlock " + node.Id + " is required");
		}
		(object, Dictionary<string, object>) result = ExpressionExecutor.ExecuteAndReturnInfoAsync(expression).GetAwaiter().GetResult();
		string text = ObjectConverter.ToString(result.Item1);
		if (node.CaseList != null)
		{
			foreach (Node @case in node.CaseList)
			{
				string expression2 = @case.Expression;
				if (string.IsNullOrWhiteSpace(expression2))
				{
					AppendNewTrack("[判断]", 1);
					continue;
				}
				ActionExecutorTrack actionExecutorTrack = AppendNewTrack("[判断]" + expression + "的值为" + expression2);
				(object, Dictionary<string, object>) result2 = ExpressionExecutor.ExecuteAndReturnInfoAsync(expression2).GetAwaiter().GetResult();
				string text2 = ObjectConverter.ToString(result2.Item1);
				actionExecutorTrack.SetInput(new
				{
					表达式 = expression,
					参数 = SerializeObject(result.Item2),
					表达式结果 = result.Item1,
					值表达式 = expression2,
					值参数 = SerializeObject(result2.Item2),
					值表达式结果 = result2.Item1
				}).SetOutput(new
				{
					匹配结果 = ((text == text2) ? "matched_case" : "no_match")
				});
				if (!(text == text2))
				{
					continue;
				}
				foreach (Node child in @case.Children)
				{
					await EntryExecutor.ExecuteAsync(child);
				}
				return;
			}
		}
		if (node.Default == null)
		{
			return;
		}
		AppendNewTrack("[判断]" + expression + "为其他值", 1).SetInput(new
		{
			表达式 = expression,
			参数 = SerializeObject(result.Item2),
			表达式结果 = result.Item1
		}).SetOutput(new
		{
			匹配结果 = "matched_default"
		});
		foreach (Node child2 in node.Default.Children)
		{
			await EntryExecutor.ExecuteAsync(child2);
		}
	}
}
