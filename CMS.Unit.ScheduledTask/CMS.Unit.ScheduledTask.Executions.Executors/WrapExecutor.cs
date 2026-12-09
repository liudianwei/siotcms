using System.Threading.Tasks;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.ScheduledTask.Executions.Models;

namespace CMS.Unit.ScheduledTask.Executions.Executors;

public class WrapExecutor : FolderExecutor
{
	public WrapExecutor(EntryExecutor entryExecutor, IExpressionExecutor expressionExecutor)
		: base(entryExecutor, expressionExecutor)
	{
	}

	protected override async Task ExecuteInternalAsync(Node node)
	{
		foreach (Node child in node.Children)
		{
			await EntryExecutor.ExecuteAsync(child);
		}
	}
}
