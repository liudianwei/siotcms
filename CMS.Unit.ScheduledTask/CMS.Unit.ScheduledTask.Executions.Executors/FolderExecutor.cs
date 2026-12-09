using CMS.Unit.RuntimeValue.Abstractions;

namespace CMS.Unit.ScheduledTask.Executions.Executors;

public abstract class FolderExecutor : ActionExecutorBase
{
	protected readonly EntryExecutor EntryExecutor;

	protected readonly IExpressionExecutor ExpressionExecutor;

	protected FolderExecutor(EntryExecutor entryExecutor, IExpressionExecutor expressionExecutor)
	{
		EntryExecutor = entryExecutor;
		this.AddChildren(EntryExecutor);
		ExpressionExecutor = expressionExecutor;
	}
}
