using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.DataPipline;
using CMS.Framework.Exceptions;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.ScheduledTask.Abstractions;
using CMS.Unit.ScheduledTask.Executions.Models;

namespace CMS.Unit.ScheduledTask.Executions.Executors;

public class IfExecutor : FolderExecutor
{
	public IfExecutor(EntryExecutor entryExecutor, IExpressionExecutor expressionExecutor)
		: base(entryExecutor, expressionExecutor)
	{
	}

	protected override async Task ExecuteInternalAsync(Node node)
	{
		ActionExecutorTrack track = AppendNewTrack("[判断]", 1);
		string expression = node.Expression;
		if (string.IsNullOrWhiteSpace(expression))
		{
			track.SetTitle("[判断]");
			throw new CMSArgumentException("Expression of IfBlock " + node.Id + " is required");
		}
		track.SetTitle("[判断]" + expression);
		(object, Dictionary<string, object>) tuple = await ExpressionExecutor.ExecuteAndReturnInfoAsync(expression);
		track.SetInput(new
		{
			表达式 = expression,
			参数 = SerializeObject(tuple.Item2)
		}).SetOutput(new
		{
			匹配结果 = ObjectConverter.ToBool(tuple.Item1)
		}).End();
		if (ObjectConverter.ToBool(tuple.Item1))
		{
			foreach (Node child in node.Children)
			{
				await EntryExecutor.ExecuteAsync(child);
			}
			return;
		}
		if (node.ElseIfList != null && node.ElseIfList.Count > 0)
		{
			foreach (Node elseIf in node.ElseIfList)
			{
				string expression2 = elseIf.Expression;
				if (string.IsNullOrWhiteSpace(expression2))
				{
					continue;
				}
				track = AppendNewTrack("[判断]" + expression2, 1);
				(object, Dictionary<string, object>) tuple2 = await ExpressionExecutor.ExecuteAndReturnInfoAsync(expression2);
				track.SetInput(new
				{
					表达式 = expression,
					参数 = SerializeObject(tuple2.Item2)
				}).SetOutput(new
				{
					匹配结果 = ObjectConverter.ToBool(tuple2.Item1)
				}).End();
				if (!ObjectConverter.ToBool(tuple2.Item1))
				{
					continue;
				}
				foreach (Node child2 in elseIf.Children)
				{
					await EntryExecutor.ExecuteAsync(child2);
				}
				return;
			}
		}
		if (node.Else == null)
		{
			return;
		}
		AppendNewTrack("[判断]其他", 1);
		foreach (Node child3 in node.Else.Children)
		{
			await EntryExecutor.ExecuteAsync(child3);
		}
	}
}
